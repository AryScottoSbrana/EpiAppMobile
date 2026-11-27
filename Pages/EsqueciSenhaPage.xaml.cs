using EpiApp.Services.Users;

namespace EpiApp.Pages;

/// <summary>
/// "Esqueci minha senha" (POST Senha/SolicitarRedefinicao da EpiApiLandingPage), como no EpiPortal:
/// a API envia por e-mail o link para criar uma nova senha.
/// </summary>
public partial class EsqueciSenhaPage : ContentPage
{
    private readonly IUserServices _userService;

    public EsqueciSenhaPage(IUserServices userService, string? email = null)
    {
        _userService = userService;
        InitializeComponent();
        txtEmail.Text = email?.Trim();
    }

    private async void OnEnviar(object sender, EventArgs e)
    {
        string email = txtEmail.Text?.Trim() ?? "";
        if (string.IsNullOrEmpty(email) || !email.Contains('@'))
        {
            await DisplayAlert("Redefinir senha", "Informe um e-mail válido.", "OK");
            return;
        }

        btnEnviar.IsEnabled = false;
        try
        {
            var resultado = await _userService.SolicitarRedefinicaoSenha(email);

            if (!resultado.Sucesso)
            {
                await DisplayAlert("Não foi possível enviar o link", resultado.Mensagem, "OK");
                return;
            }

            // Confirmação de envio (mesma mensagem exista ou não o e-mail)
            lblEnviado.Text = resultado.Mensagem;
            pnlFormulario.IsVisible = false;
            pnlEnviado.IsVisible = true;
        }
        finally
        {
            btnEnviar.IsEnabled = true;
        }
    }

    private async void OnVoltar(object sender, TappedEventArgs e)
    {
        await Navigation.PopAsync();
    }
}
