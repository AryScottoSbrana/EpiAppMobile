namespace EpiApp.Services
{
    public class GlobalSettings
    {

        /// <summary>
        /// EpiApiAuthorization: login, troca e redefinição de senha (mesmo serviço usado pelo EpiPortal).
        /// Para testar com a API local, use "https://localhost:7059/" (Windows) ou "https://10.0.2.2:7059/" (emulador Android).
        /// </summary>
        public const string AuthorizationBaseUrl = "https://apis.alpinoepi.com.br/authorization/";

        /// <summary>EpiApiLandingPage: envio do e-mail de "Esqueci minha senha".</summary>
        public const string LandingPageBaseUrl = "https://apis.alpinoepi.com.br/landingpage/";

        /// <summary>API de dados do app (colaboradores, EPIs). Não faz parte do novo processo de login.</summary>
        //public const string DefaultEndpoint = "https://www.synthesis.com.br/EpiApi/";
        public const string DefaultEndpoint = "https://localhost:7059/";

        public string UserEndpoint { get; set; }

        /// <summary>Rotas "User/..." da EpiApiAuthorization</summary>
        public string AuthorizationEndpoint { get; set; }

        /// <summary>Rotas "Senha/..." da EpiApiLandingPage</summary>
        public string PasswordResetEndpoint { get; set; }

        public static GlobalSettings Instance { get; } = new GlobalSettings();

        public GlobalSettings()
        {
            UserEndpoint = $"{DefaultEndpoint}user/";
            AuthorizationEndpoint = $"{AuthorizationBaseUrl}User/";
            PasswordResetEndpoint = $"{LandingPageBaseUrl}Senha/";
        }

    }

}
