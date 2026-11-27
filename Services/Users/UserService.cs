using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using EpiApp.Models;
using EpiApp.Services.RequestProvider;

namespace EpiApp.Services.Users
{
    public class UserService(IRequestProvider requestProvider) : IUserServices
    {

        private readonly IRequestProvider _requestProvider = requestProvider;

        public async Task<LoginResult> Autorizacao(LoginData user)
        {
            var uri = GlobalSettings.Instance.AuthorizationEndpoint + "Authorization";

            var (response, falhaConexao) = await Enviar(uri, new { dsEmail = user.DsEmail.Trim(), dsSenha = user.DsSenha });
            if (response == null)
                return LoginResult.Falha(falhaConexao!);

            using (response)
            {
                if (!response.IsSuccessStatusCode)
                    return LoginResult.Falha(await MensagemErro(response));

                try
                {
                    var dados = await response.Content.ReadFromJsonAsync<RespostaLogin>();
                    if (dados == null || string.IsNullOrEmpty(dados.DsEmail))
                        return LoginResult.Falha("Resposta inválida do servidor.");

                    return new LoginResult
                    {
                        Sucesso = true,
                        TrocarSenha = dados.TrocarSenha,
                        MotivoTrocarSenha = dados.MotivoTrocarSenha,
                        Usuario = new UsuarioLogado
                        {
                            IdCliente = dados.IdCliente,
                            IdUsuario = dados.IdUsuario,
                            NmUsuario = dados.NmUsuario,
                            DsEmail = dados.DsEmail,
                            DsFuncao = dados.DsFuncao,
                            CdPerfil = dados.CdPerfil,
                            IdDeposito = dados.IdDeposito,
                            DtValidadeSenha = dados.DtValidadeSenha
                        }
                    };
                }
                catch (JsonException)
                {
                    return LoginResult.Falha("Resposta inválida do servidor.");
                }
            }
        }

        public async Task<ApiResult> AlterarSenha(string email, string senhaAtual, string novaSenha)
        {
            var uri = GlobalSettings.Instance.AuthorizationEndpoint + "AlterarSenha";
            return await EnviarComMensagem(uri,
                new { dsEmail = email.Trim(), dsSenhaAtual = senhaAtual, dsNovaSenha = novaSenha },
                "Senha alterada com sucesso.");
        }

        public async Task<ApiResult> SolicitarRedefinicaoSenha(string email)
        {
            var uri = GlobalSettings.Instance.PasswordResetEndpoint + "SolicitarRedefinicao";
            // A API responde a mesma mensagem exista ou não o e-mail (não revela e-mails cadastrados)
            return await EnviarComMensagem(uri,
                new { email = email.Trim() },
                "Se o e-mail estiver cadastrado, você receberá em instantes um link para criar uma nova senha.");
        }

        // ---------------------------------------------------------------------

        /// <summary>POST que devolve { sucesso, mensagem }: sucesso usa a mensagem da API (ou a padrão)</summary>
        private async Task<ApiResult> EnviarComMensagem(string uri, object dados, string mensagemSucessoPadrao)
        {
            var (response, falhaConexao) = await Enviar(uri, dados);
            if (response == null)
                return ApiResult.Falha(falhaConexao!);

            using (response)
            {
                if (!response.IsSuccessStatusCode)
                    return ApiResult.Falha(await MensagemErro(response));

                var mensagem = await LerMensagem(response);
                return ApiResult.Ok(string.IsNullOrWhiteSpace(mensagem) ? mensagemSucessoPadrao : mensagem);
            }
        }

        /// <summary>Envia o POST; em falha de rede devolve a mensagem para o usuário em vez da resposta</summary>
        private async Task<(HttpResponseMessage? Response, string? FalhaConexao)> Enviar(string uri, object dados)
        {
            try
            {
                return (await _requestProvider.PostResponseAsync(uri, dados), null);
            }
            catch (TaskCanceledException)
            {
                return (null, "O servidor demorou para responder. Tente novamente.");
            }
            catch (HttpRequestException)
            {
                return (null, "Não foi possível conectar ao servidor. Verifique sua conexão com a internet e tente novamente.");
            }
        }

        /// <summary>Mensagem de erro da API ({ sucesso, mensagem }) ou, sem ela, uma mensagem pelo código HTTP</summary>
        private static async Task<string> MensagemErro(HttpResponseMessage response)
        {
            var mensagem = await LerMensagem(response);
            if (!string.IsNullOrWhiteSpace(mensagem))
                return mensagem;

            return response.StatusCode switch
            {
                HttpStatusCode.BadRequest => "Preencha corretamente os campos e tente novamente.",
                HttpStatusCode.Unauthorized => "E-mail ou senha inválidos.",
                HttpStatusCode.Forbidden => "Acesso não permitido para este usuário.",
                HttpStatusCode.NotFound => "Serviço de autenticação não encontrado no servidor.",
                HttpStatusCode.TooManyRequests => "Muitas tentativas. Aguarde um minuto e tente novamente.",
                _ => $"Erro no servidor ({(int)response.StatusCode}). Tente novamente mais tarde."
            };
        }

        private static async Task<string?> LerMensagem(HttpResponseMessage response)
        {
            try
            {
                var corpo = await response.Content.ReadFromJsonAsync<RespostaMensagem>();
                return corpo?.Mensagem;
            }
            catch (Exception)
            {
                return null; // corpo vazio ou fora do formato esperado
            }
        }

        private sealed class RespostaLogin
        {
            public int IdCliente { get; set; }
            public int IdUsuario { get; set; }
            public string? NmUsuario { get; set; }
            public string? DsEmail { get; set; }
            public string? DsFuncao { get; set; }
            public string? CdPerfil { get; set; }
            public int? IdDeposito { get; set; }
            public DateTime? DtValidadeSenha { get; set; }
            public bool TrocarSenha { get; set; }
            public string? MotivoTrocarSenha { get; set; }
        }

        private sealed class RespostaMensagem
        {
            public string? Mensagem { get; set; }
        }

    }

}
