using Xunit;    
namespace calculadoraApp.Tests;

public class CalculadoraTests
{
    [Fact]
    public void Sumar_DosNumeros_VerificarSumaCorrecta()
    {
        var calc = new calculadoraApp();
        var resultado = calc.Sumar(2, 3);
        Assert.Equal(5, resultado);
    }
}
