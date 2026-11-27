using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace EpiApp.Services.RequestProvider
{
    public class RequestProvider : IRequestProvider
    {

        private readonly Lazy<HttpClient> _httpClient =
            new(() =>
            {
                var httpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
                httpClient.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
                return httpClient;
            });

        public async Task<TSend> PostAsync<TSend>(string uri, TSend data, string token = "")
        {

            var httpClient = GetOrCreateHttpClient(token);

            var body = new StringContent(JsonSerializer.Serialize(data), null, "application/json");

            var response = await httpClient.PostAsync(uri, body).ConfigureAwait(false);
            var mensagem = response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode)
            {
                var mensagemErro = await response.Content.ReadAsStringAsync();
            }

            var result = await response.Content.ReadFromJsonAsync<TSend>();

            return result;

        }

        public async Task<HttpResponseMessage> PostResponseAsync<TSend>(string uri, TSend data, string token = "")
        {
            var httpClient = GetOrCreateHttpClient(token);
            var body = new StringContent(JsonSerializer.Serialize(data), null, "application/json");
            return await httpClient.PostAsync(uri, body).ConfigureAwait(false);
        }

        private HttpClient GetOrCreateHttpClient(string token)
        {

            var httpClient = _httpClient.Value;
            httpClient.DefaultRequestHeaders.Clear();
            httpClient.DefaultRequestHeaders.Authorization =
                !string.IsNullOrEmpty(token) ?
                new System.Net.Http.Headers.AuthenticationHeaderValue(token) :
                null;

            return httpClient;

        }

    }

}
