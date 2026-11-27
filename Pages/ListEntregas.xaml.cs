using System.Globalization;
using EpiApp.Models;
using EpiApp.Models.ViewModel;

namespace EpiApp.Pages;

/// <summary>Aba "Entregas": colaboradores com EPIs a entregar → Entrega → Protocolo</summary>
public partial class ListEntregas : ContentPage
{

    private readonly ColaboradoresViewModel _viewModel;

    public ListEntregas()
    {

        InitializeComponent();

        _viewModel = new ColaboradoresViewModel();
        BindingContext = _viewModel;

        lblData.Text = "Entregas de " + DateTime.Today.ToString("dd/MM/yyyy", new CultureInfo("pt-BR"));

        GlobalVariables.currentScreen = 2;

    }

    private async void OnAtualizar(object sender, EventArgs e)
    {
        await _viewModel.CarregarColaboradoresAsync();
        refresh.IsRefreshing = false;
    }

    private async void ItemClicked(object sender, SelectedItemChangedEventArgs e)
    {
        if (e.SelectedItem is Colaborador item)
        {
            // Limpa a seleção para permitir abrir o mesmo colaborador de novo
            if (sender is ListView lista)
                lista.SelectedItem = null;

            await Navigation.PushAsync(new Entrega(item));
        }
    }

}
