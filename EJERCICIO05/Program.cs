using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SEMANA1_C_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Solicitar precio del producto
            Console.Write("Ingrese el precio del producto: ");
            double precio = Convert.ToDouble(Console.ReadLine());

            // Solicitar código de descuento
            Console.Write("Ingrese el código de descuento (1 = estudiante, 2 = empleado, 3 = cliente frecuente): ");
            int codigo = Convert.ToInt32(Console.ReadLine());

            double descuento = 0;

            // Determinar descuento según el código
            if (codigo == 1)
            {
                descuento = 0.10; // 10%
            }
            else if (codigo == 2)
            {
                descuento = 0.15; // 15%
            }
            else if (codigo == 3)
            {
                descuento = 0.20; // 20%
            }
            else
            {
                Console.WriteLine("Código de descuento no válido. No se aplicará descuento.");
            }

            // Aplicar descuento
            double precioConDescuento = precio - (precio * descuento);

            // Si el precio original es mayor a 500, aplicar 5% adicional
            if (precio > 500)
            {
                precioConDescuento -= precio * 0.05;
            }

            // Mostrar precio final con 2 decimales
            Console.WriteLine("Precio final: " + precioConDescuento.ToString("F2"));
        }
        static void ejer2()
        {
            Console.Write("Ingrese una nota entre 0 y 20: ");
            int nota = Convert.ToInt32(Console.ReadLine());

            // Validar que esté en el rango correcto
            if (nota < 0 || nota > 20)
            {
                Console.WriteLine("Error: la nota debe estar entre 0 y 20.");
            }
            else
            {
                // Clasificación usando switch con rangos (C# 7 o superior)
                switch (nota)
                {
                    case int n when (n >= 0 && n <= 10):
                        Console.WriteLine("Desaprobado");
                        break;
                    case int n when (n >= 11 && n <= 13):
                        Console.WriteLine("Regular");
                        break;
                    case int n when (n >= 14 && n <= 17):
                        Console.WriteLine("Bueno");
                        break;
                    case int n when (n >= 18 && n <= 20):
                        Console.WriteLine("Excelente");
                        break;
                }

                // Condicionales con operadores lógicos
                if (nota >= 14 && nota % 2 == 0)
                {
                    Console.WriteLine("Buen desempeño con nota par");
                }

                if (nota % 2 != 0 || nota < 11)
                {
                    Console.WriteLine("Necesita reforzar");
                }

                // Cálculo de raíz cuadrada (1 decimal) y potencia al cubo
                double raiz = Math.Sqrt(nota);
                double cubo = Math.Pow(nota, 3);

                Console.WriteLine("Raíz cuadrada: " + raiz.ToString("F1"));
                Console.WriteLine("Potencia al cubo: " + cubo);
            }
   
        }
    }
}