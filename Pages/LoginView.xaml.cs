using EpiApp.Models;
using EpiApp.Services.Users;

namespace EpiApp.Pages;

/// <summary>
/// Login pelo mesmo processo do EpiPortal (EpiApiAuthorization):
/// senha provisória ou vencida leva à troca obrigatória; "Esqueci minha senha" envia o link por e-mail.
/// </summary>
public partial class LoginView : ContentPage
{

    public readonly IUserServices _userService;

    // Sem o serviço (página criada com "new" pelo menu), usa o registrado no MauiProgram
    public LoginView(IUserServices? userService = null)
	{

        _userService = userService ?? ServiceHelper.Get<IUserServices>();

        InitializeComponent();

        IEnumerator<string> enumerator = GlobalEnumerator.Instance.GetEnumerator();

        enumerator.MoveNext();
        txtVersao.Text = enumerator.Current;

        enumerator.MoveNext();
        txtVersaoData.Text = enumerator.Current;

        // Voltar ao login encerra a sessão anterior
        SessaoUsuario.Encerrar();

    }

    /// <summary>Usado após a troca de senha: e-mail preenchido e senha em branco para entrar com a nova senha</summary>
    public void PrepararNovoLogin(string email)
    {
        txtEmail.Text = email;
        txtSenha.Text = string.Empty;
    }

    public async void OnLoginButton(object sender, EventArgs e)
    {

        //  Consiste Informação dos Campos
        if (string.IsNullOrWhiteSpace(txtEmail.Text))
        {
            await DisplayAlert("ALPINO", "Informe seu e-mail.", "OK");
            return;
        }

        if (string.IsNullOrEmpty(txtSenha.Text))
        {
            await DisplayAlert("ALPINO", "Informe sua senha de acesso.", "OK");
            return;
        }

        var login = new LoginData
        {
            DsEmail = txtEmail.Text.Trim(),
            DsSenha = txtSenha.Text
        };

        // Evita duplo clique enquanto o login está em andamento
        var botao = sender as Button;
        if (botao != null) botao.IsEnabled = false;

        LoginResult loginResult;
        try
        {
            loginResult = await _userService.Autorizacao(login);
        }
        finally
        {
            if (botao != null) botao.IsEnabled = true;
        }

        if (!loginResult.Sucesso)
        {
            await DisplayAlert("Não foi possível entrar", loginResult.Mensagem, "OK");
            return;
        }

        // Senha provisória (primeiro acesso) ou vencida: troca obrigatória antes de entrar, como no EpiPortal
        if (loginResult.TrocarSenha)
        {
            await Navigation.PushAsync(new TrocarSenhaPage(_userService, login.DsEmail, loginResult.MotivoTrocarSenha, this));
            return;
        }

        SessaoUsuario.Iniciar(loginResult.Usuario!);
        txtSenha.Text = string.Empty;

        // Abre a navegação principal (abas); o login sai da pilha
        App.EntrarNoApp();

    }

    public async void OnEsqueciSenha(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new EsqueciSenhaPage(_userService, txtEmail.Text));
    }

}
