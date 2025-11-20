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
    public class ColaboradoresViewModel : INotifyPropertyChanged
    {

        public ObservableCollection<Colaborador> Colaboradores { get; set; }

        public ColaboradoresViewModel()
        {
            Colaboradores = new ObservableCollection<Colaborador>();
            _ = CarregarColaboradoresAsync();

        }

        private async Task CarregarColaboradoresAsync()
        {
            var httpClient = new HttpClient();

            var response = await httpClient.PostAsync(GlobalSettings.Instance.UserEndpoint + "Colaboradores/", new StringContent(""));

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var colaboradores = JsonConvert.DeserializeObject<List<Colaborador>>(json);

                foreach (var item in colaboradores)
                {
                    Colaboradores.Add(new Colaborador
                    {
                        IdColaborador = item.IdColaborador,
                        NmColaborador = item.NmColaborador,
                        DsCargo = item.DsCargo,
                        NmDepartamento = item.NmDepartamento,
                        CodigoColaborador = item.CodigoColaborador,
                        DtUltimaEntrega = item.DtUltimaEntrega,
                        QtEpisObrigatorios = item.QtEpisObrigatorios,
                        DsStatus = item.DsStatus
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
