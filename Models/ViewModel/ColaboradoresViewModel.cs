using Newtonsoft.Json;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace EpiApp.Models.ViewModel
{
    public class ColaboradoresViewModel : INotifyPropertyChanged
    {

        public ObservableCollection<Colaborador> Colaboradores { get; set; }

        private string _mensagem = "Carregando colaboradores...";
        /// <summary>Texto do estado da lista (carregando, vazia ou erro); vazio quando há itens</summary>
        public string Mensagem
        {
            get => _mensagem;
            private set { _mensagem = value; OnPropertyChanged(); OnPropertyChanged(nameof(TemMensagem)); }
        }

        public bool TemMensagem => !string.IsNullOrEmpty(Mensagem);

        public ColaboradoresViewModel()
        {
            Colaboradores = new ObservableCollection<Colaborador>();
            _ = CarregarColaboradoresAsync();

        }

        public async Task CarregarColaboradoresAsync()
        {
            Mensagem = "Carregando colaboradores...";

            try
            {
                using var httpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };

                var response = await httpClient.PostAsync(GlobalSettings.Instance.UserEndpoint + "Colaboradores/", new StringContent(""));

                if (!response.IsSuccessStatusCode)
                {
                    Mensagem = $"Não foi possível carregar os colaboradores (erro {(int)response.StatusCode}).";
                    return;
                }

                var json = await response.Content.ReadAsStringAsync();
                var colaboradores = JsonConvert.DeserializeObject<List<Colaborador>>(json) ?? [];

                Colaboradores.Clear();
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

                Mensagem = Colaboradores.Count == 0 ? "Nenhum colaborador com entrega pendente." : "";
            }
            catch (Exception)
            {
                Mensagem = "Não foi possível conectar ao servidor de dados. Verifique a conexão e tente novamente.";
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged([CallerMemberName] string? nome = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nome));

    }
}
