using System.Collections.ObjectModel;
using EpiApp.Models;
using EpiApp.Services.Materials;

namespace EpiApp.Pages;

/// <summary>Aba "EPIs": EPIs separados para entrega na data escolhida</summary>
public partial class ListMateriais : ContentPage
{

    private readonly IMaterialServices _materialService;
    private bool _carregou;

    public ObservableCollection<Material> lista { get; } = [];

    public DateTime DataSelecionada { get; set; } = DateTime.Today;

    private string _mensagem = "";
    /// <summary>Texto do estado da lista (carregando, vazia ou erro); vazio quando há itens</summary>
    public string Mensagem
    {
        get => _mensagem;
        set { _mensagem = value; OnPropertyChanged(); OnPropertyChanged(nameof(TemMensagem)); }
    }

    public bool TemMensagem => !string.IsNullOrEmpty(Mensagem);

    public ListMateriais()
	{

        // Antes o serviço nunca era atribuído e a tela fechava o app ao abrir
        _materialService = ServiceHelper.Get<IMaterialServices>();

        InitializeComponent();

        BindingContext = this;

        GlobalVariables.currentScreen = 1;

    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (!_carregou)
        {
            _carregou = true;
            await CarregarItens();
        }
    }

    private async Task CarregarItens()
    {
        Mensagem = "Carregando EPIs...";

        try
        {
            var itens = await _materialService.GetShipmentDate(DataSelecionada.ToString());

            lista.Clear();
            foreach (var item in itens ?? [])
                lista.Add(item);

            Mensagem = lista.Count == 0 ? "Nenhum EPI separado para esta data." : "";
        }
        catch (Exception)
        {
            lista.Clear();
            Mensagem = "Não foi possível conectar ao servidor de dados. Verifique a conexão e tente novamente.";
        }
    }

    private async void OnDataSelecionada(object sender, DateChangedEventArgs e)
    {
        DataSelecionada = e.NewDate;
        await CarregarItens();
    }

    private async void OnAtualizar(object sender, EventArgs e)
    {
        await CarregarItens();
        refresh.IsRefreshing = false;
    }

}
