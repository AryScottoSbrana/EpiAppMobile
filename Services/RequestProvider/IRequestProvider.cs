namespace EpiApp.Services.RequestProvider
{
    public interface IRequestProvider
    {
        Task<TSend> PostAsync<TSend>(string uri, TSend data, string token = "");

        /// <summary>Envia o POST e devolve a resposta HTTP sem interpretar, para quem precisa tratar os erros.</summary>
        Task<HttpResponseMessage> PostResponseAsync<TSend>(string uri, TSend data, string token = "");
    }

}
