using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;
using EpiApp.Models;
using Font = Microsoft.Maui.Font;

namespace EpiApp
{
    public partial class AppShell : Shell
    {
        private readonly string _versao = "";

        public AppShell()
        {
            InitializeComponent();

            // Usuário logado no cabeçalho do menu
            var usuario = SessaoUsuario.Atual;
            lblNomeUsuario.Text = usuario?.NmUsuario ?? "Usuário";
            lblEmailUsuario.Text = usuario?.DsEmail ?? "";
            lblPerfilUsuario.Text = usuario?.NmPerfil ?? "";

            IEnumerator<string> enumerator = GlobalEnumerator.Instance.GetEnumerator();
            enumerator.MoveNext();
            _versao = enumerator.Current;
            enumerator.MoveNext();
            lblVersao.Text = $"{_versao} · {enumerator.Current}";
        }

        /// <summary>Muda para uma das abas (rotas: inicio, entregas, epis, pendencias, perfil)</summary>
        public static void IrParaAba(string rota)
        {
            if (Current?.CurrentItem is not ShellItem item)
                return;

            var aba = item.Items.FirstOrDefault(a => a.Route == rota);
            if (aba != null)
                item.CurrentItem = aba;
        }

        private async void OnSair(object sender, EventArgs e)
        {
            FlyoutIsPresented = false;

            bool confirmar = await DisplayAlert("Sair", "Deseja encerrar a sessão?", "Sair", "Cancelar");
            if (confirmar)
                App.Sair();
        }

        private async void OnSobre(object sender, EventArgs e)
        {
            FlyoutIsPresented = false;
            await DisplayAlert("ALPINO · Gestão de EPI",
                $"{lblVersao.Text}\n\nNascida da perícia. Feita para prevenir.", "OK");
        }

        public static async Task DisplaySnackbarAsync(string message)
        {
            CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();

            var snackbarOptions = new SnackbarOptions
            {
                BackgroundColor = Color.FromArgb("#F7323F"),
                TextColor = Colors.White,
                ActionButtonTextColor = Color.FromArgb("#F4FF00"),
                CornerRadius = new CornerRadius(12),
                Font = Font.SystemFontOfSize(16),
                ActionButtonFont = Font.SystemFontOfSize(14)
            };

            var snackbar = Snackbar.Make(message, visualOptions: snackbarOptions);

            await snackbar.Show(cancellationTokenSource.Token);
        }

        public static async Task DisplayToastAsync(string message)
        {
            // Toast is currently not working in MCT on Windows
            if (OperatingSystem.IsWindows())
                return;

            var toast = Toast.Make(message, textSize: 18);

            var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5));
            await toast.Show(cts.Token);
        }
    }
}
