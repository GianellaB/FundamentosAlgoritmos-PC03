using System;
using FundamentosAlgoritmos.Ejercicios;

namespace FundamentosAlgoritmos
{
    class Program
    {
        static void Main(string[] args)
        {
            bool continuar = true;

            while (continuar)
            {
                Console.Clear();
                Console.WriteLine("==================================================");
                Console.WriteLine("PC 03 - FUNDAMENTOS DE ALGORITMOS");
                Console.WriteLine("==================================================");
                Console.WriteLine();
                Console.WriteLine("1. Validar Comprobante Electrónico");
                Console.WriteLine("2. Calcular SLA de Ticket");
                Console.WriteLine("3. Salir");
                Console.WriteLine();
                Console.Write("Seleccione una opción: ");

                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        ValidarComprobanteInteractivo();
                        break;
                    case "2":
                        CalcularSLAInteractivo();
                        break;
                    case "3":
                        continuar = false;
                        Console.Clear();
                        Console.WriteLine("==================================================");
                        Console.WriteLine("¡HASTA LUEGO!");
                        Console.WriteLine("==================================================");
                        Console.WriteLine();
                        Console.WriteLine("Presione cualquier tecla para cerrar...");
                        Console.ReadKey();
                        break;
                    default:
                        Console.WriteLine("\nOpción no válida. Presione cualquier tecla para continuar...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        static void ValidarComprobanteInteractivo()
        {
            Console.Clear();
            Console.WriteLine("==================================================");
            Console.WriteLine("VALIDAR COMPROBANTE ELECTRÓNICO");
            Console.WriteLine("==================================================");
            Console.WriteLine();
            Console.WriteLine("Formato: BXXX-XXXXXXXX o FXXX-XXXXXXXX");
            Console.WriteLine("Ejemplo: B123-00032123");
            Console.WriteLine();
            Console.Write("Ingrese el número de comprobante: ");
            
            string numero = Console.ReadLine();
            
            bool resultado = ValidadorComprobante.ValidarComprobanteElectronico(numero);
            
            Console.WriteLine();
            if (resultado)
            {
                Console.WriteLine(" COMPROBANTE VÁLIDO");
            }
            else
            {
                Console.WriteLine(" COMPROBANTE INVÁLIDO");
                Console.WriteLine("   - Debe empezar con B o F");
                Console.WriteLine("   - Debe tener 3 dígitos después de la letra");
                Console.WriteLine("   - Debe tener un guión");
                Console.WriteLine("   - Debe tener 8 dígitos después del guión");
            }
            
            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
        }

        static void CalcularSLAInteractivo()
        {
            Console.Clear();
            Console.WriteLine("==================================================");
            Console.WriteLine("CALCULAR SLA DE TICKET");
            Console.WriteLine("==================================================");
            Console.WriteLine();
            Console.WriteLine("Formato: yyyy-MM-dd HH:mm");
            Console.WriteLine("Ejemplo: 2023-10-10 14:00");
            Console.WriteLine();
            
            try
            {
                Console.Write("Ingrese fecha de creación: ");
                DateTime fechaCreacion = DateTime.Parse(Console.ReadLine());
                
                Console.Write("Ingrese fecha de resolución: ");
                DateTime fechaResolucion = DateTime.Parse(Console.ReadLine());
                
                Console.WriteLine();
                Console.WriteLine("==================================================");
                Console.WriteLine("RESULTADO");
                Console.WriteLine("==================================================");
                Console.WriteLine();
                CalculadoraSLA.CalcularSLA(fechaCreacion, fechaResolucion);
            }
            catch (FormatException)
            {
                Console.WriteLine("\n Formato incorrecto. Use: yyyy-MM-dd HH:mm");
            }
            
            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
        }
    }
}