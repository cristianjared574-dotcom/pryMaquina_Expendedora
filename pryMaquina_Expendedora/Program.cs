using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pryMaquina_Expendedora
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*¿Por qué elegiste esos tipos de datos específicos para el precio y el inventario?
               R= Elegí el tipo de dato float para el precio porque permite números con decimales, lo cual es necesario para manejar precios que pueden tener centavos. 
               Para el inventario, elegí el tipo de dato int porque representa cantidades enteras, ya que no pueden haber productos en fracciones o a mitades.
             
             * ¿Cómo aplicaste el encapsulamiento para evitar que el menú principal altere el inventario de un producto directamente sin pasar por las reglas de validación? 
              R= Nombré una variable privada para el inventario, esto hace que solo se tiene acceso desde la clase contenedora, lo cual, tambien se implementó propiedades 
            donde estos validan los datos antes de modificar el inventario y evitando numeros negativo.    */

            ConsoleKey tecla;
            int opcion;

            Productos Producto1 = new Productos("Coca-Cola", 22.00f, 30);
            Productos Producto2 = new Productos("Pepsi", 18.40f, 25);
            Productos Producto3 = new Productos("Gansito", 10.30f, 15);
            Productos Producto4 = new Productos("Sabritas", 19.00f, 20);

            Console.WriteLine("Bienvenido a la maquina expendedora");

            do
            {
                Console.Clear();
                Console.WriteLine("Bienvenido a la maquina expendedora");
                Console.WriteLine();
                Console.WriteLine("Estos son los productos que se encuentran disponibles:");
                Producto1.Mostrar_Producto();
                Producto2.Mostrar_Producto();
                Producto3.Mostrar_Producto();
                Producto4.Mostrar_Producto();
                Console.WriteLine("\nQue desea realizar?");
                Console.WriteLine("1. Comprar producto");
                Console.WriteLine("2. Abastecer producto");
                Console.WriteLine("Seleccione una opción:");
                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        Console.WriteLine("Ingrese el nombre del producto que desea comprar:");
                        string nombreProducto = Console.ReadLine().ToLower();
                        Console.WriteLine("Ingrese la cantidad que desea comprar:");
                        int cantidadComprar = int.Parse(Console.ReadLine());

                        if (nombreProducto == Producto1.nombre_producto.ToLower())
                        {
                            Console.WriteLine(Producto1.comprar_producto(cantidadComprar));
                        }
                        else if (nombreProducto == Producto2.nombre_producto.ToLower())
                        {
                            Console.WriteLine(Producto2.comprar_producto(cantidadComprar));
                        }
                        else if (nombreProducto == Producto3.nombre_producto.ToLower())
                        {
                            Console.WriteLine(Producto3.comprar_producto(cantidadComprar));
                        }
                        else if (nombreProducto == Producto4.nombre_producto.ToLower())
                        {
                            Console.WriteLine(Producto4.comprar_producto(cantidadComprar));
                        }
                        else
                        {
                            Console.WriteLine("Producto no encontrado.");
                        }
                        break;

                    case 2:
                        Console.WriteLine("Ingrese el nombre del producto que desea abastecer:");
                        string nombreAbastecer = Console.ReadLine();
                        Console.WriteLine("Ingrese la cantidad que desea abastecer:");
                        int cantidadAbastecer = int.Parse(Console.ReadLine());

                        if (nombreAbastecer == Producto1.nombre_producto.ToLower())
                        {
                            Console.WriteLine(Producto1.Abastecer_producto(cantidadAbastecer));
                        }
                        else if (nombreAbastecer == Producto2.nombre_producto.ToLower())
                        {
                            Console.WriteLine(Producto2.Abastecer_producto(cantidadAbastecer));
                        }
                        else if (nombreAbastecer == Producto3.nombre_producto.ToLower())
                        {
                            Console.WriteLine(Producto3.Abastecer_producto(cantidadAbastecer));
                        }
                        else if (nombreAbastecer == Producto4.nombre_producto.ToLower())
                        {
                            Console.WriteLine(Producto4.comprar_producto(cantidadAbastecer));
                        }
                        else
                        {
                            Console.WriteLine("Producto no encontrado");
                        }
                        break;

                    default:
                        Console.WriteLine("Opción inválida.");
                        break;
                }

                Console.WriteLine("\nPresiona ENTER para continuar.");
                tecla = Console.ReadKey(true).Key;
            } while (tecla == ConsoleKey.Enter);
        }
    }
}
