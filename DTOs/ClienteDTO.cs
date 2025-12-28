using Core.Models;

namespace Core.DTOs
{
    public record ClienteDTO(string NmCliente, string Email, string NrTelefone, string? CPF, string? CNPJ);
}