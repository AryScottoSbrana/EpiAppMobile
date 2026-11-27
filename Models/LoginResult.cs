namespace EpiApp.Models
{
    /// <summary>
    /// Resultado de uma chamada às APIs de autenticação. Em caso de falha, Mensagem traz o motivo
    /// (vindo da API no formato { sucesso, mensagem } ou de erro de conexão).
    /// </summary>
    public class ApiResult
    {
        public bool Sucesso { get; init; }
        public string Mensagem { get; init; } = "";

        public static ApiResult Ok(string mensagem = "") => new() { Sucesso = true, Mensagem = mensagem };
        public static ApiResult Falha(string mensagem) => new() { Sucesso = false, Mensagem = mensagem };
    }

    /// <summary>Resultado do login (POST User/Authorization da EpiApiAuthorization)</summary>
    public class LoginResult
    {
        public bool Sucesso { get; init; }
        public string Mensagem { get; init; } = "";
        public UsuarioLogado? Usuario { get; init; }

        /// <summary>Senha provisória (primeiro acesso) ou vencida: a troca é obrigatória antes de entrar.</summary>
        public bool TrocarSenha { get; init; }

        /// <summary>"SenhaProvisoria", "SenhaVencida" ou null</summary>
        public string? MotivoTrocarSenha { get; init; }

        public static LoginResult Falha(string mensagem) => new() { Sucesso = false, Mensagem = mensagem };
    }
}
