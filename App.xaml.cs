using EpiApp.Models;

namespace EpiApp
{
    /// <summary>
    /// Fluxo de telas: o login fica fora da Shell (NavigationPage própria, com trocar senha e esqueci senha).
    /// Após o login, a janela passa a mostrar a AppShell (abas + menu); "Sair" volta ao login.
    /// Assim o botão voltar do aparelho não retorna à tela de login depois de entrar.
    /// </summary>
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            // O app segue o Design System ALPINO, que é escuro
            UserAppTheme = AppTheme.Dark;
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(CriarTelaLogin());
        }

        private static Page CriarTelaLogin() => new NavigationPage(ServiceHelper.Get<LoginView>());

        private static void TrocarTelaPrincipal(Page pagina)
        {
            var janela = Current?.Windows.FirstOrDefault();
            if (janela != null)
                janela.Page = pagina;
        }

        /// <summary>Chamado após o login: abre a navegação principal (abas)</summary>
        public static void EntrarNoApp() => TrocarTelaPrincipal(new AppShell());

        /// <summary>Encerra a sessão e volta ao login</summary>
        public static void Sair()
        {
            SessaoUsuario.Encerrar();
            TrocarTelaPrincipal(CriarTelaLogin());
        }
    }
}
