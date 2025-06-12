using System.Collections.ObjectModel;
using EpiApp.Models;
using EpiApp.Services.Users;

namespace EpiApp.Pages;

public partial class ListEntregas : ContentPage
{

    public readonly IUserServices _userService;
    public ObservableCollection<Destinatario> lista { get; set; } = [];

    public ListEntregas()
    {

        InitializeComponent();

        Load_Items();

        BindingContext = this;

        GlobalVariables.currentScreen = 2;

    }

    public void Load_Items()
    {

        lista =
            [
                new Destinatario { Nome = "Deodoro da Fonseca", Depto = "Mecânico", Fone = "Fone: 1111", Imagem = "deodoro.webp", Itens="1" },
                new Destinatario { Nome = "Prudente de Moraes", Depto = "Segurança", Fone = "Fone: 2222", Imagem = "prudente.webp", Itens="2" },
                new Destinatario { Nome = "Rodrigues Alves", Depto = "Analista", Fone = "Fone: 3333", Imagem = "rodrigues.webp", Itens="3" },
                new Destinatario { Nome = "Nilo Procópio Peçanha", Depto = "Estoquista", Fone = "Fone: 4444", Imagem = "nilo.webp", Itens="4" },
                new Destinatario { Nome = "Floriano Peixoto", Depto = "Expedidor", Fone = "Fone: 5555", Imagem = "floriano.webp", Itens="5" },
                new Destinatario { Nome = "Campos Salles", Depto = "Manobrista", Fone = "Fone: 5555", Imagem = "campos.webp", Itens="6" },
                new Destinatario { Nome = "Afonso Pena", Depto = "Equilibrista", Fone = "Fone: 5555", Imagem = "afonso.webp", Itens="7" },
                new Destinatario { Nome = "Washington Luís", Depto = "Lavagem Janelas", Fone = "Fone: 5555", Imagem = "washington.webp", Itens="8" },
                new Destinatario { Nome = "Epitácio Pessoa", Depto = "Soldador", Fone = "Fone: 5555", Imagem = "epitacio.webp", Itens="9" },
                new Destinatario { Nome = "Wenceslau Brás", Depto = "Empilhadeirista", Fone = "Fone: 5555", Imagem = "wenceslau.webp", Itens="1" },
                new Destinatario { Nome = "Arthur Bernardes", Depto = "Bombeiro", Fone = "Fone: 5555", Imagem = "arthur.webp", Itens="3" },
                new Destinatario { Nome = "Delfim Moreira", Depto = "Motorista Ambulância", Fone = "Fone: 5555", Imagem = "delfim.webp", Itens="5" },
                new Destinatario { Nome = "Hermes da Fonseca", Depto = "Segurança", Fone = "Fone: 5555", Imagem = "hermes.webp", Itens="7" },
                new Destinatario { Nome = "Getúlio Vargas", Depto = "Segurança", Fone = "Fone: 5555", Imagem = "getulio.webp", Itens="9" },
                new Destinatario { Nome = "Jânio da Silva Quadros", Depto = "Segurança", Fone = "Fone: 5555", Imagem = "janio.webp", Itens="2" },
                new Destinatario { Nome = "Nereu Ramos", Depto = "Segurança", Fone = "Fone: 5555", Imagem = "nereu.webp", Itens="4" },
                new Destinatario { Nome = "Café Filho", Depto = "Segurança", Fone = "Fone: 5555", Imagem = "cafe.webp", Itens="6" },
                new Destinatario { Nome = "Eurico Gaspar Dutra", Depto = "Segurança", Fone = "Fone: 5555", Imagem = "eurico.webp", Itens="8" },
                new Destinatario { Nome = "Juscelino Kubitschek", Depto = "Segurança", Fone = "Fone: 5555", Imagem = "juscelino.webp", Itens="1" },
                new Destinatario { Nome = "Carlos Luz", Depto = "Segurança", Fone = "Fone: 5555", Imagem = "carlos.webp", Itens="2" },
                new Destinatario { Nome = "João Goulart", Depto = "Segurança", Fone = "Fone: 5555", Imagem = "joao.webp", Itens="4" },
                new Destinatario { Nome = "Fernando Collor", Depto = "Segurança", Fone = "Fone: 5555", Imagem = "fernando.webp", Itens="1" }
            ];

    }

    private void ItemClicked(object sender, SelectedItemChangedEventArgs e)
    {
        Navigation.PushAsync(new Entrega());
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