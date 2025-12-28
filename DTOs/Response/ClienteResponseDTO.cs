using Core.Models;

namespace Core.Response.DTO
{
    public class ClienteResponseDTO
    {

        public int IdCliente { get; private set; }
        public string NmCliente { get; private set; } = string.Empty;
        public string TelefoneCliente { get; private set; }
        public string EmailCliente { get; private set; }
        public bool Ativo { get; private set; }
        public string TipoPessoa { get; private set; }
        public string DocumentoCliente { get; private set; }

        public ClienteResponseDTO(Cliente cliente)
        {
            IdCliente = cliente.IdCliente;
            NmCliente = cliente.NmCliente;
            TelefoneCliente = cliente.TelefoneCliente.ToString();
            DocumentoCliente = cliente.DocumentoCliente.ToString();
            TipoPessoa = cliente.DocumentoCliente.TipoPessoa.ToString();
            EmailCliente = cliente.EmailCliente.ToString();
            Ativo = cliente.Ativo;

        }
        
    }
}