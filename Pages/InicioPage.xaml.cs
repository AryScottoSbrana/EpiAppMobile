using System.Globalization;
using EpiApp.Models;

namespace EpiApp.Pages;

public partial class InicioPage : ContentPage
{
    public InicioPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        var cultura = new CultureInfo("pt-BR");
        lblData.Text = DateTime.Now.ToString("dddd, dd 'de' MMMM", cultura);

        var usuario = SessaoUsuario.Atual;
        string primeiroNome = usuario?.NmUsuario?.Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? "";

        lblSaudacao.Text = string.IsNullOrEmpty(primeiroNome) ? "Olá!" : $"Olá, {primeiroNome}!";
        lblNome.Text = usuario?.NmUsuario ?? "Usuário";
        lblFuncao.Text = usuario == null ? "" : $"{usuario.NmPerfil}{(string.IsNullOrWhiteSpace(usuario.DsFuncao) ? "" : " · " + usuario.DsFuncao)}";
        lblIniciais.Text = usuario?.Iniciais ?? "?";
    }

    private void OnAtalho(object sender, TappedEventArgs e)
    {
        if (e.Parameter is string rota)
            AppShell.IrParaAba(rota);
    }
}
