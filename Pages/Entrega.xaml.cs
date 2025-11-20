using System.Collections.ObjectModel;
using EpiApp.Models;
using EpiApp.Models.ViewModel;

namespace EpiApp.Pages;

public partial class Entrega : ContentPage
{

    public ObservableCollection<Material> material { get; set; }

    public int Id { get; set; }
    public string Nome { get; set; }
    public string Depto { get; set; }
    public string Cargo { get; set; }
    public string QtdEpis { get; set; }
    public string Imagem { get; set; }


    public Entrega(Colaborador destinatario)
    {

        InitializeComponent();

        var viewModel = new MateriaisViewModel(destinatario.IdColaborador)
        {
            Nome = destinatario.NmColaborador,
            Depto = destinatario.NmDepartamento,
            Cargo = destinatario.DsCargo,
            QtdEpis = destinatario.QtEpisObrigatorios
        };

        BindingContext = viewModel;

        //BindingContext = new MateriaisViewModel(destinatario.IdColaborador);

        GlobalVariables.currentScreen = 3;

    }

    public void Entregar(object sender, EventArgs e)
    {
        Navigation.PushAsync(new Protocolo());
    }

}