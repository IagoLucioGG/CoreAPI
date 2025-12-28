using System.Security.Cryptography.X509Certificates;
using Core.Data;
using Core.DTOs;
using Core.Exceptions;
using Core.Models;
using Core.Response.DTO;
using Microsoft.EntityFrameworkCore;

namespace Core.Service
{
    public class ClienteService : IClienteService
    {
        private readonly AppDbContext _context;

        public ClienteService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ClienteResponseDTO> CadastrarCliente(ClienteDTO dto)
        {
            
            var novoEmail = new Email(dto.Email);
            var novoTelefone = new Telefone(dto.NrTelefone);
            var novoDocumento = new Documento(dto.CPF, dto.CNPJ);
            var clienteNovo = new Cliente(dto.NmCliente, novoEmail, novoTelefone, novoDocumento);

            var clienteExistente = await _context.Clientes
                .FirstOrDefaultAsync(c =>
                c.DocumentoCliente.CPF == clienteNovo.DocumentoCliente.CPF ||
                c.DocumentoCliente.CNPJ == clienteNovo.DocumentoCliente.CNPJ);

            if (clienteExistente != null)
                throw new ConflictException<object>("Já existe um cliente com o documento informado.", clienteExistente);


            await _context.AddAsync(clienteNovo);
            await _context.SaveChangesAsync();

            var clienteResponse = new ClienteResponseDTO(clienteNovo);

            return clienteResponse;
        }

        public async Task<List<ClienteResponseDTO>> ListClientes()
        {
            List<Cliente> clientes = await _context.Clientes.ToListAsync();

            var clienteResponse = new List<ClienteResponseDTO>();

            foreach(var client in clientes)
            {
                clienteResponse.Add(new ClienteResponseDTO(client));
            }

            return clienteResponse;
        }

        public async Task<ClienteResponseDTO> AlteraEmailCliente(int idCliente, string email)
        {
            // Encontra o cliente pelo id recebido na chamada do método.
            var clienteAlterado = await _context.Clientes.FindAsync(idCliente) ??
                    throw new NotFoundException<ClienteResponseDTO>($"Cliente não encontrado com esse ID {idCliente}", null);       

            // Recria uma nova class com o email atualizado.
            var novoEmail = new Email(email);

            //Atualiza via metodo o email do cliente de forma clara.
            clienteAlterado.AlterarEmail(novoEmail);

            //Salva a alteração no banco de dados.
            await _context.SaveChangesAsync();

            var clienteResponse = new ClienteResponseDTO(clienteAlterado);

            // Retorna que a alteração foi um sucesso.
            return clienteResponse;
        }

        public async Task<ClienteResponseDTO> AlterarProvedorEmailCliente(int idCliente, string provedor)
        {
            // Encontra o cliente pelo id recebido na chamada do método.
            var clienteAlterado = await _context.Clientes.FindAsync(idCliente) ??
                    throw new NotFoundException<ClienteResponseDTO>($"Cliente não encontrado com esse ID {idCliente}", null);

            var emailAtual = clienteAlterado.EmailCliente;

            var provedorNovo = emailAtual with
            {
                Provedor = provedor
            };            

            clienteAlterado.AlterarEmail(provedorNovo);
            await _context.SaveChangesAsync();

            var clienteResponse = new ClienteResponseDTO(clienteAlterado);

            return clienteResponse;
        }
        
        public async Task<ClienteResponseDTO> InativarCliente(int idCliente)
        {
            // Encontra o cliente pelo id recebido na chamada do método.
            var clienteInativado = await _context.Clientes.FindAsync(idCliente) ??
                    throw new NotFoundException<ClienteResponseDTO>($"Cliente não encontrado com esse ID {idCliente}", null);

            clienteInativado.Inativar();

            await _context.SaveChangesAsync();

            var clienteResponse = new ClienteResponseDTO(clienteInativado);

            return clienteResponse;
        }
    }
}