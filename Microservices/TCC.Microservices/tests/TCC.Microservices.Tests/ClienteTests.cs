using Xunit;
using FluentAssertions;
using ClienteService.Models;

namespace TCC.Microservices.Tests;

public class ClienteTests
{
    [Fact]
    public void Cliente_DeveTerEmailValido()
    {
        // Arrange
        var cliente = new Cliente
        {
            Nome = "João Silva",
            Email = "joao@example.com",
            Telefone = "11999999999"
        };

        // Assert
        cliente.Email.Should().Contain("@");
        cliente.Email.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public void Cliente_DeveSerCriadoComDataCadastro()
    {
        // Arrange & Act
        var cliente = new Cliente
        {
            Nome = "Maria Santos",
            Email = "maria@example.com",
            DataCadastro = DateTime.UtcNow
        };

        // Assert
        cliente.DataCadastro.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }
}
