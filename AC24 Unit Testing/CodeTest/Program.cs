using System;
namespace CodeTest;
class Program
{
    static void Main(string[] args)
    {
        TaxiFinal miTaxi = new TaxiFinal(100, "1234-ABC", 1.5, false, 20, "paco", "skoda");
        int opcion = 0;

        while (opcion != 6)
        {
            Console.WriteLine("--- menu del taxi ---");
            Console.WriteLine("1. comprobar area de viaje");
            Console.WriteLine("2. ver si el taxi esta libre");
            Console.WriteLine("3. calcular precio viaje");
            Console.WriteLine("4. ver info del coche");
            Console.WriteLine("5. actualizar km totales");
            Console.WriteLine("6. salir del programa");

            opcion = Convert.ToInt32(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    Console.WriteLine("cuantos KM quieres viajar?");
                    int kmParaArea = Convert.ToInt32(Console.ReadLine());

                    string resultadoArea = miTaxi.ComprobarArea(kmParaArea);
                    Console.WriteLine(resultadoArea);
                    break;

                case 2:
                    Console.WriteLine(miTaxi.Verificador());
                    break;

                case 3:
                    Console.WriteLine("introduce kms para el calculo del precio:");
                    int kmsParaPrecio = Convert.ToInt32(Console.ReadLine());

                    double precioFinal = miTaxi.CalcularTotal(kmsParaPrecio);
                    Console.WriteLine("El precio total es: " + precioFinal);
                    break;

                case 4:
                    Console.WriteLine(miTaxi.showInfo());
                    break;

                case 5:
                    Console.WriteLine("cuantos km nuevos has hecho?");
                    double nuevos = Convert.ToDouble(Console.ReadLine());

                    double kmActualizados = miTaxi.ActualizarKilometraje(nuevos);
                    Console.WriteLine("km totales actualizados a: " + kmActualizados);
                    break;

                case 6:
                    Console.WriteLine("cerrando programa...");
                    break;

                default:
                    Console.WriteLine("opcion no valida");
                    break;
            }
        }
    }
}

// informacion del conductor y coche
public class Taxi
{
    public string nombreConductor;
    public string modeloDeCarro;

    public Taxi(string nombreConductor, string modeloDeCarro)
    {
        this.nombreConductor = nombreConductor;
        this.modeloDeCarro = modeloDeCarro;
    }
}

// gestion del limite de la ciudad
public class TaxiArea : Taxi
{
    public int limiteKm;

    public TaxiArea(int limiteKm, string nombreConductor, string modeloDeCarro) : base(nombreConductor, modeloDeCarro)
    {
        this.limiteKm = limiteKm;
    }

    //Comprueba el rango (ahora recibe los km para poder testearse)
    public string ComprobarArea(int kmViaje)
    {
        if (kmViaje <= limiteKm)
        {
            return "Estas en el rango para viajar";
        }
        else
        {
            return "te has salido del rango de viaje";
        }
    }
}

//Gestion de disponibilidad aleatoria
public class TaxiDisponibilidad : TaxiArea
{
    public bool estaOcupado;

    public TaxiDisponibilidad(bool estaOcupado, int limiteKm, string nombreConductor, string modeloDeCarro)
        : base(limiteKm, nombreConductor, modeloDeCarro)
    {
        this.estaOcupado = estaOcupado;
    }

    // Verificador de estado con Random
    public string Verificador()
    {
        Random random = new Random();
        int numero = random.Next(0, 10);

        if (numero < 5)
        {
            this.estaOcupado = false;
            return "El taxi esta libre";
        }
        else
        {
            this.estaOcupado = true;
            return "El taxi esta ocupado";
        }
    }
}

//  precios y tarifas
public class TaxiPrecio : TaxiDisponibilidad
{
    public double precioPorKm;

    public TaxiPrecio(double precioPorKm, bool estaOcupado, int limiteKm, string nombreConductor, string modeloDeCarro)
        : base(estaOcupado, limiteKm, nombreConductor, modeloDeCarro)
    {
        this.precioPorKm = precioPorKm;
    }

    // Calcula el coste
    public double CalcularTotal(int kms)
    {
        this.precioPorKm = 1.60;
        double total = kms * this.precioPorKm;
        return total;
    }
}

// identificacion del vehiculo
public class TaxiIdentidad : TaxiPrecio
{
    public string matricula;

    public TaxiIdentidad(string matricula, double precioPorKm, bool estaOcupado, int limiteKm, string nombreConductor, string modeloDeCarro)
        : base(precioPorKm, estaOcupado, limiteKm, nombreConductor, modeloDeCarro)
    {
        this.matricula = matricula;
    }

    // muestra la info completa
    public string showInfo()
    {
        return "Carro: " + this.modeloDeCarro + " - Matricula: " + this.matricula;
    }
}

//Control de kilometraje total
public class TaxiFinal : TaxiIdentidad
{
    public double kmTotales;

    public TaxiFinal(double kmTotales, string matricula, double precioPorKm, bool estaOcupado, int limiteKm, string nombreConductor, string modeloDeCarro)
        : base(matricula, precioPorKm, estaOcupado, limiteKm, nombreConductor, modeloDeCarro)
    {
        this.kmTotales = kmTotales;
    }

    // Actualiza el KM
    public double ActualizarKilometraje(double nuevosKm)
    {
        this.kmTotales = this.kmTotales + nuevosKm;
        return this.kmTotales;
    }
}