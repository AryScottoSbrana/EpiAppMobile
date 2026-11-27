namespace EpiApp.Models
{
    /// <summary>
    /// Dados do usuário devolvidos pelo login da EpiApiAuthorization.
    /// Os dados de conexão com o banco do cliente (servidor, usuário e senha do banco), que a API
    /// também devolve, não são guardados no app de propósito: o celular não acessa o banco diretamente.
    /// </summary>
    public class UsuarioLogado
    {
        public int IdCliente { get; set; }
        public int IdUsuario { get; set; }
        public string? NmUsuario { get; set; }
        public string? DsEmail { get; set; }
        public string? DsFuncao { get; set; }

        /// <summary>A = Administrador, G = Gestor, O = Operador, V = Visualizador</summary>
        public string? CdPerfil { get; set; }

        public int? IdDeposito { get; set; }
        public DateTime? DtValidadeSenha { get; set; }

        /// <summary>Nome do perfil para exibição (mesma regra do EpiPortal)</summary>
        public string NmPerfil => CdPerfil switch
        {
            "A" => "Administrador",
            "G" => "Gestor",
            "O" => "Operador",
            "V" => "Visualizador",
            _ => string.IsNullOrWhiteSpace(DsFuncao) ? "Usuário" : DsFuncao!
        };

        /// <summary>Iniciais para o avatar (ex.: "Paulo Leite" → "PL")</summary>
        public string Iniciais
        {
            get
            {
                var partes = (NmUsuario ?? DsEmail ?? "?").Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (partes.Length == 0) return "?";
                string ini = partes[0][..1] + (partes.Length > 1 ? partes[^1][..1] : "");
                return ini.ToUpperInvariant();
            }
        }
    }

    /// <summary>Usuário da sessão atual do app (preenchido após o login)</summary>
    public static class SessaoUsuario
    {
        public static UsuarioLogado? Atual { get; private set; }

        public static void Iniciar(UsuarioLogado usuario) => Atual = usuario;

        public static void Encerrar() => Atual = null;
    }
}
