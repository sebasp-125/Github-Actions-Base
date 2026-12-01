
using GithubActions.Api.Services;

namespace GithubActions.Tests;

public class CalculadoraServiceTests
{
    private readonly CalculadoraService _calculadora;

    public CalculadoraServiceTests()
    {
        _calculadora = new CalculadoraService();
    }

    [Fact]
    public void Sumar_DosNumeros_DebeRetornarLaSuma()
    {
        int a = 10;
        int b = 20;

        int resultado = _calculadora.Sumar(a, b);

        Assert.Equal(30, resultado);
    }

    [Fact]
    public void Restar_DosNumeros_DebeRetornarLaResta()
    {
        int a = 30;
        int b = 10;

        int resultado = _calculadora.Restar(a, b);

        Assert.Equal(20, resultado);
    }
}
