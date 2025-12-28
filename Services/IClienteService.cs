using Core.DTOs;
using Core.Models;
using Core.Response.DTO;

namespace Core.Service
{
    public interface IClienteService
    {
        Task<ClienteResponseDTO> CadastrarCliente(ClienteDTO dto);
        Task<ClienteResponseDTO> AlteraEmailCliente(int idCliente, string email);
        Task<List<ClienteResponseDTO>> ListClientes();
        Task<ClienteResponseDTO> InativarCliente(int idCliente);
    }
}