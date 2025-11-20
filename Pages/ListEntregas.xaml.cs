using System.Collections.ObjectModel;
using EpiApp.Models;
using EpiApp.Models.ViewModel;
using EpiApp.Services.Users;

namespace EpiApp.Pages;

public partial class ListEntregas : ContentPage
{

    public readonly IUserServices _userService;
    public ObservableCollection<Colaborador> lista { get; set; } = [];

    public ListEntregas()
    {

        InitializeComponent();
        BindingContext = new ColaboradoresViewModel();

        GlobalVariables.currentScreen = 2;

    }

    private void ItemClicked(object sender, SelectedItemChangedEventArgs e)
    {
        if (e.SelectedItem is Colaborador item)
        {
            Navigation.PushAsync(new Entrega(item));
        }
    }

    private void OnClickMenu(object sender, EventArgs e)
    {

        var botao = sender as ImageButton;
        if (botao == null)
        {
            return;
        }

        switch (botao.AutomationId)
        {
            case "usuario":
                _ = Navigation.PushAsync(new UserPreferences());
                break;
            case "home":
                _ = Navigation.PushAsync(new LoginView(_userService));
                break;
            case "entregas":
                _ = Navigation.PushAsync(new ListEntregas());
                break;
            case "materiais":
                _ = Navigation.PushAsync(new ListMateriais());
                break;
            case "confirma":
                var tela = Shell.Current.CurrentPage;
                var nomeTela = tela?.Title;
                if (nomeTela == "Entregas")
                {
                    _ = Navigation.PushAsync(new ListMateriais());
                }
                else
                {
                    _ = Navigation.PushAsync(new ListEntregas());
                }
                break;
        }

    }
}