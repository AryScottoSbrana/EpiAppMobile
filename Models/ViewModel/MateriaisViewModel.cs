using System.Text.Json;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EpiApp.Models.ViewModel
{

    public class MateriaisViewModel : INotifyPropertyChanged
    {

        public int IdColaborador { get; set; }
        public string Nome { get; set; }
        public string Depto { get; set; }
        public string Cargo { get; set; }
        public string QtdEpis { get; set; }
        public string Imagem { get; set; }

        public ObservableCollection<Material> Materiais { get; set; }

        public MateriaisViewModel(int Id)
        {

            Materiais = new ObservableCollection<Material>();
            _ = CarregarMateriaisAsync(Id);

        }

        private async Task CarregarMateriaisAsync(int Id)
        {

            var httpClient = new HttpClient();
            var idJson = System.Text.Json.JsonSerializer.Serialize(Id);
            var content = new StringContent(idJson, Encoding.UTF8, "application/json");

            var response = await httpClient.PostAsync(GlobalSettings.Instance.UserEndpoint + "Epis/", content);

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var epis = JsonConvert.DeserializeObject<List<Material>>(json);

                foreach (var item in epis)
                {
                    Materiais.Add(new Material
                    {
                        NmEpi = item.NmEpi,
                        NmCategoria = item.NmCategoria,
                        NrCa = item.NrCa
                    });
                }
            }
            else
            {
                // Tratar erro
            }

        }

        public event PropertyChangedEventHandler PropertyChanged;

    }

}
