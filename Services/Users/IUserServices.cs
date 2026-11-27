using EpiApp.Models;

namespace EpiApp.Services.Users
{
    /// <summary>
    /// Autenticação pelo mesmo processo do EpiPortal:
    /// EpiApiAuthorization (login e troca de senha) e EpiApiLandingPage (e-mail de "Esqueci minha senha").
    /// </summary>
    public interface IUserServices
    {
        /// <summary>POST User/Authorization</summary>
        Task<LoginResult> Autorizacao(LoginData user);

        /// <summary>POST User/AlterarSenha: troca obrigatória (senha provisória ou vencida) ou voluntária</summary>
        Task<ApiResult> AlterarSenha(string email, string senhaAtual, string novaSenha);

        /// <summary>POST Senha/SolicitarRedefinicao: envia o link de redefinição para o e-mail</summary>
        Task<ApiResult> SolicitarRedefinicaoSenha(string email);
    }

}
