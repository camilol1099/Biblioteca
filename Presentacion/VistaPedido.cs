using Entity;
using Logica;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Presentacion
{
    public class VistaPedido
    {
         ServicePedido serviciopedido = new ServicePedido();
        private static int _nextId=0;

        public void MenuPedido()
        {
            int opcion;


            do
            {
                Console.Clear();
                Console.SetCursorPosition(20, 4); Console.WriteLine("G E S T I O N  D E  P E D I D O S");
                Console.SetCursorPosition(20, 6); Console.WriteLine("1. Agregar Pedido");
                Console.SetCursorPosition(20, 8); Console.WriteLine("2. Consultar  Pedidos");
                Console.SetCursorPosition(20, 10); Console.WriteLine("3. Eliminar  Pedido");
                Console.SetCursorPosition(20, 12); Console.WriteLine("0. Salir");

                Console.SetCursorPosition(20, 20); Console.WriteLine("Seleccione una opción: ");
                Console.SetCursorPosition(44, 20); opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        CapturarDatos();
                        break;
                    case 2:
                        ConsultarTodos();
                        break;
                    case 3:
                        Eliminar();
                        break;

                }

            } while (opcion != 0);
        }

        private void ConsultarTodos()
        {
            int salto = 0;
            Console.Clear();
            Console.SetCursorPosition(12, 2); Console.WriteLine("L I S T A D O  D E  P E D I D O S");
            Console.SetCursorPosition(12, 3); Console.WriteLine("=========================================================");
            Console.SetCursorPosition(12, 4); Console.WriteLine("ID        ESTUDIANTE       FECHA                LIBRO ");
            Console.SetCursorPosition(12, 5); Console.WriteLine("=========================================================");

            foreach (var item in serviciopedido.obtenerPedidos())
            {
                Console.SetCursorPosition(12, 6 + salto); Console.Write(item.Id);
                Console.SetCursorPosition(22, 6 + salto); Console.Write(item.Estudiante);
                Console.SetCursorPosition(42, 6 + salto); Console.Write(item.Fecha);
                Console.SetCursorPosition(62, 6 + salto); Console.Write(item.NombreLibro);
                salto++;
            }

            Console.SetCursorPosition(12, 7 + salto);
            Console.WriteLine("==========================================================================");
            Console.ReadKey();
        }


        private void CapturarDatos()
        {

            Pedido pedido = new Pedido();
            Console.Clear();
            Console.WriteLine("=== INFORMACIÓN DEL PEDIDO ===");
            Console.Write("Estudiante: ");
            pedido.Estudiante = Console.ReadLine();
            Console.Write("Nombre del Libro: ");
            pedido.NombreLibro = Console.ReadLine();
            Console.Write("Fecha: ");
            pedido.Fecha = DateTime.Parse(Console.ReadLine());
            pedido.Id = Interlocked.Increment(ref _nextId);
            string men = serviciopedido.agregar(pedido);
            Console.WriteLine(men);
            Console.ReadKey();
        }

        private void Eliminar()
        {

        }

    }
}
