using ClienteService.DTOs;
using ClienteService.Interfaces;
using ClienteService.Models;

namespace ClienteService.Services;

public class ClienteAppService
{
    private readonly IClienteRepository _repository;

    public ClienteAppService(IClienteRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<ClienteDto>> GetAllAsync()
    {
        var clientes = await _repository.GetAllAsync();
        return clientes.Select(c => new ClienteDto
        {
            Id = c.Id,
            Nome = c.Nome,
            Email = c.Email,
            Telefone = c.Telefone,
            DataCadastro = c.DataCadastro
        });
    }

    public async Task<ClienteDto?> GetByIdAsync(int id)
    {
        var cliente = await _repository.GetByIdAsync(id);
        if (cliente == null) return null;

        return new ClienteDto
        {
            Id = cliente.Id,
            Nome = cliente.Nome,
            Email = cliente.Email,
            Telefone = cliente.Telefone,
            DataCadastro = cliente.DataCadastro
        };
    }

    public async Task<ClienteDto> CreateAsync(CreateClienteDto dto)
    {
        var clienteExistente = await _repository.GetByEmailAsync(dto.Email);
        if (clienteExistente != null)
            throw new InvalidOperationException("Email já cadastrado");

        var cliente = new Cliente
        {
            Nome = dto.Nome,
            Email = dto.Email,
            Telefone = dto.Telefone,
            DataCadastro = DateTime.UtcNow
        };

        var criado = await _repository.CreateAsync(cliente);
        
        return new ClienteDto
        {
            Id = criado.Id,
            Nome = criado.Nome,
            Email = criado.Email,
            Telefone = criado.Telefone,
            DataCadastro = criado.DataCadastro
        };
    }
}
