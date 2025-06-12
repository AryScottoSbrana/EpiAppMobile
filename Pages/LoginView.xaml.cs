using EpiApp.Models;
using EpiApp.Services.Users;

namespace EpiApp.Pages;

public partial class LoginView : ContentPage
{

    public readonly IUserServices _userService;

    private string Versao = "";
    private string VersaoData = "";

    public LoginView(IUserServices userService)
	{

        _userService = userService;

        InitializeComponent();

        IEnumerator<string> enumerator = GlobalEnumerator.Instance.GetEnumerator();

        enumerator.MoveNext();
        Versao = enumerator.Current;

        enumerator.MoveNext();
        VersaoData = enumerator.Current;

    }

    public async void OnLoginButton(object sender, EventArgs e)
    {

        //  Consiste Informação dos Campos
        if (String.IsNullOrEmpty(txtEmail.Text))
        {
            await DisplayAlert("EPI", "Informe seu Email", "OK");
            return;
        }

        if (String.IsNullOrEmpty(txtSenha.Text))
        {
            await DisplayAlert("EPI", "Informe sua Senha de Acesso", "OK");
            return;
        }

        var login = new LoginData();
        login.Ds_Email = txtEmail.Text;
        login.Ds_Senha = txtSenha.Text;

        var loginResult = await _userService.Autorizacao(login);

        if (loginResult.Ds_Email.ToUpper().Contains("ERROR"))
        {
            string message = loginResult.Ds_Email.ToUpper().Replace("ERROR: ", "");
            await DisplayAlert("EPI", message, "OK");
            return;
        }

        await Navigation.PushAsync(new ListMateriais());

    }

    public void OnEsqueciSenha(object sender, EventArgs e)
    {
        Navigation.PushAsync(new UserPreferences());
    }

}