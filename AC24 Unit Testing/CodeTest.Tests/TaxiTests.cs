using Xunit;
using System;

public class TaxiTests
{
    TaxiFinal miTaxi = new TaxiFinal(100, "1234-ABC", 1.5, false, 20, "paco", "skoda");

    [Fact]
    public void Test_Area()
    {
        string resultado = miTaxi.ComprobarArea(10);

        Assert.Equal("Estas en el rango para viajar", resultado);
        Assert.Contains("rango", resultado);
        Assert.NotNull(resultado);
    }

    [Fact]
    public void Test_Verificador()
    {
        string mensaje = miTaxi.Verificador();

        Assert.StartsWith("El taxi esta", mensaje);
        Assert.IsType<string>(mensaje);
        Assert.NotEmpty(mensaje);
    }

    [Theory]
    [InlineData(10, 16.0)]
    [InlineData(5, 8.0)]
    [InlineData(0, 0.0)]
    public void Test_Precios(int kms, double esperado)
    {
        double resultado = miTaxi.CalcularTotal(kms);

        Assert.Equal(esperado, resultado);
        Assert.True(resultado >= 0);
        Assert.IsType<double>(resultado);
    }

    [Fact]
    public void Test_Info()
    {
        string info = miTaxi.showInfo();

        Assert.Contains("skoda", info);
        Assert.Contains("1234-ABC", info);
        Assert.True(info.Length > 0);
    }

    [Fact]
    public void Test_Kilometraje()
    {
        double resultado = miTaxi.ActualizarKilometraje(50.0);

        Assert.Equal(150.0, resultado);
        Assert.NotEqual(100.0, resultado);
        Assert.InRange(resultado, 100.0, 500.0);
    }
}