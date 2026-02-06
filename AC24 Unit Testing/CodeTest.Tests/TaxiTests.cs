using Xunit;
using System;
using CodeTest;
public class TaxiTests
{
    // 1. Declaramos la variable a nivel de clase para que todos los tests la vean
    TaxiFinal miTaxi;

    // 2. Usamos el CONSTRUCTOR para inicializar el taxi antes de cada prueba.
    // Esto crea un taxi "fresco" para cada test (Fact).
    public TaxiTests()
    {
        // He puesto los valores exactos que necesitas para que tus Asserts pasen:
        // KmIniciales=100, Matricula="1234-ABC", ..., LimiteKm=20, ..., Modelo="skoda"
        miTaxi = new TaxiFinal(100, "1234-ABC", 1.5, false, 20, "paco", "skoda");
    }

    [Fact]
    public void Test_Area()
    {
        // Ahora sí, 'miTaxi' existe aquí gracias al constructor de arriba
        string resultado = miTaxi.ComprobarArea(10); // 10 es menor que el limite 20

        Assert.Equal("Estas en el rango para viajar", resultado);
        Assert.Contains("rango", resultado);
        Assert.NotNull(resultado);
    }

    [Fact]
    public void Test_Verificador()
    {
        string mensaje = miTaxi.Verificador();

        // Nota: Como Verificador usa Random, a veces puede fallar si esperas un string fijo,
        // pero tus asserts son genéricos (verifican que sea string), así que está bien.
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
        // El taxi empieza con 100 (definido en el constructor arriba)
        // Si sumamos 50, debe dar 150.
        double resultado = miTaxi.ActualizarKilometraje(50.0);

        Assert.Equal(150.0, resultado);
        Assert.NotEqual(100.0, resultado);
        Assert.InRange(resultado, 100.0, 500.0);
    }
}