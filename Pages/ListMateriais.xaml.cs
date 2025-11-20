using System.Collections.ObjectModel;
using EpiApp.Models;
using EpiApp.Services.Materials;
using EpiApp.Services.Users;

namespace EpiApp.Pages;

public partial class ListMateriais : ContentPage
{

    public readonly IMaterialServices _materialService;
    public ObservableCollection<Material> lista { get; set; } = [];

    private readonly IUserServices _userService;

    public ListMateriais()
	{
	
        InitializeComponent();

        Load_Items();

        BindingContext = this;

        GlobalVariables.currentScreen = 1;

    }

    public async void Load_Items()
    {

        List<Material> lstMaterial = await _materialService.GetShipmentDate(txtDataEntrega.Date.ToString());

        /*foreach(Material item in lstMaterial)
        {
            new Material { Ds_Material = item.Ds_Material, Ds_Especificacao = item.Ds_Especificacao, Qt_Entrega = item.Qt_Entrega, Nm_Imagem = item.Nm_Imagem };
        }*/

    }

    public void OnClickMenu(object sender, EventArgs e)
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