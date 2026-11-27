using EpiApp.Services.Users;

namespace EpiApp.Pages;

/// <summary>
/// Troca de senha (POST User/AlterarSenha da EpiApiAuthorization).
/// Obrigatória no primeiro acesso (senha provisória) e quando a senha vence, como no EpiPortal.
/// </summary>
public partial class TrocarSenhaPage : ContentPage
{
    private readonly IUserServices _userService;
    private readonly LoginView? _login;

    public TrocarSenhaPage(IUserServices userService, string email, string? motivo, LoginView? login = null)
    {
        _userService = userService;
        _login = login;

        InitializeComponent();

        txtEmail.Text = email;

        // Textos conforme o motivo informado pela API no login (mesmos do EpiPortal)
        (lblTitulo.Text, lblSubtitulo.Text, lblSenhaAtual.Text) = motivo switch
        {
            "SenhaProvisoria" => ("Crie sua senha",
                                  "Primeiro acesso: troque a senha provisória recebida no e-mail de boas-vindas.",
                                  "Senha provisória"),
            "SenhaVencida" => ("Sua senha venceu",
                               "Por segurança, crie uma nova senha para continuar acessando a plataforma.",
                               "Senha atual"),
            _ => ("Trocar senha",
                  "Informe a senha atual e escolha uma nova senha.",
                  "Senha atual")
        };
    }

    private async void OnSalvar(object sender, EventArgs e)
    {
        string senhaAtual = txtSenhaAtual.Text ?? "";
        string novaSenha = txtNovaSenha.Text ?? "";

        if (string.IsNullOrEmpty(senhaAtual) || string.IsNullOrEmpty(novaSenha))
        {
            await DisplayAlert("Trocar senha", "Preencha a senha atual e a nova senha.", "OK");
            return;
        }

        // Mesma regra da API (SenhaHelper.ValidarPolitica), conferida antes para evitar uma tentativa
        string? erro = ValidarPolitica(novaSenha);
        if (erro != null)
        {
            await DisplayAlert("Trocar senha", erro, "OK");
            return;
        }

        if (novaSenha != txtConfirmacao.Text)
        {
            await DisplayAlert("Trocar senha", "A confirmação não confere com a nova senha.", "OK");
            return;
        }

        if (novaSenha == senhaAtual)
        {
            await DisplayAlert("Trocar senha", "A nova senha deve ser diferente da senha atual.", "OK");
            return;
        }

        btnSalvar.IsEnabled = false;
        try
        {
            var resultado = await _userService.AlterarSenha(txtEmail.Text, senhaAtual, novaSenha);

            if (!resultado.Sucesso)
            {
                await DisplayAlert("Não foi possível alterar a senha", resultado.Mensagem, "OK");
                return;
            }

            if (_login != null)
            {
                // Troca obrigatória no login: volta ao login com o e-mail preenchido, como no EpiPortal
                await DisplayAlert("Senha alterada", "Senha alterada com sucesso. Entre com a nova senha.", "OK");
                _login.PrepararNovoLogin(txtEmail.Text);
            }
            else
            {
                // Troca pelo Perfil: o usuário continua logado
                await DisplayAlert("Senha alterada", "Senha alterada com sucesso.", "OK");
            }

            await Navigation.PopAsync();
        }
        finally
        {
            btnSalvar.IsEnabled = true;
        }
    }

    private async void OnCancelar(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

    private static string? ValidarPolitica(string senha)
    {
        if (senha.Length < 8)
            return "A senha deve ter no mínimo 8 caracteres.";

        if (!senha.Any(char.IsUpper) || !senha.Any(char.IsLower) || !senha.Any(char.IsDigit))
            return "A senha deve conter letras maiúsculas, minúsculas e números.";

        return null;
    }
}
