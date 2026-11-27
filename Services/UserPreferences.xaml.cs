using EpiApp.Models;
using EpiApp.Services.Users;

namespace EpiApp.Services;

/// <summary>Aba "Perfil": dados do usuário logado, troca de senha e saída</summary>
public partial class UserPreferences : ContentPage
{
	public UserPreferences()
	{
		InitializeComponent();

        IEnumerator<string> enumerator = GlobalEnumerator.Instance.GetEnumerator();

        enumerator.MoveNext();
        this.txtVersao.Text = enumerator.Current;

        enumerator.MoveNext();
        this.txtVersaoData.Text = enumerator.Current;

    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        var usuario = SessaoUsuario.Atual;
        lblIniciais.Text = usuario?.Iniciais ?? "?";
        lblNome.Text = usuario?.NmUsuario ?? "Usuário";
        lblEmail.Text = usuario?.DsEmail ?? "";
        lblPerfil.Text = usuario?.NmPerfil ?? "";
        lblFuncao.Text = string.IsNullOrWhiteSpace(usuario?.DsFuncao) ? "Não informada" : usuario!.DsFuncao;
        lblValidadeSenha.Text = usuario?.DtValidadeSenha is DateTime validade
            ? validade.ToString("dd/MM/yyyy")
            : "Sem data de vencimento";
    }

    private async void OnTrocarSenha(object sender, EventArgs e)
    {
        var email = SessaoUsuario.Atual?.DsEmail;
        if (string.IsNullOrEmpty(email))
            return;

        await Navigation.PushAsync(new TrocarSenhaPage(ServiceHelper.Get<IUserServices>(), email, motivo: null));
    }

    private async void OnSair(object sender, EventArgs e)
    {
        bool confirmar = await DisplayAlert("Sair", "Deseja encerrar a sessão?", "Sair", "Cancelar");
        if (confirmar)
            App.Sair();
    }

}
