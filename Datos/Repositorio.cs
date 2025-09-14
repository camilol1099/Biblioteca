using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entity;


namespace Datos
{
    public class Repositorio
    {
        string ruta = "Pedidos.txt";
        public void GuardarEnArchivo(Pedido pedido )
        {
            try
            {
                using (StreamWriter writer = new StreamWriter(ruta, true)) // true = append
                {
                    writer.WriteLine($"{pedido.Id};{pedido.Estudiante};{pedido.Fecha};" +
                                     $"{pedido.NombreLibro};");
                }
            }
            catch (Exception )
            {
                Console.WriteLine($" Error al guardar en archivo:");
            }
        }

        public List<Pedido> ObtenerTodos()
        {
            List<Pedido> lista = new List<Pedido>();

            try
            {
                if (File.Exists(ruta))
                {
                    using (StreamReader reader = new StreamReader(ruta))
                    {
                        string linea;
                        while ((linea = reader.ReadLine()) != null)
                        {
                            var datos = linea.Split(';');
                            Pedido pedido = new Pedido
                            {
                                Id = int.Parse(datos[0]),
                                Estudiante = datos[1],
                                Fecha = DateTime.Parse(datos[2]),
                                NombreLibro = datos[3],
                                
                            };
                            lista.Add(pedido);
                        }
                    }
                }
            }
            catch (Exception )
            {
                Console.WriteLine($"❌ Error al leer archivo:");
            }

            return lista;
        }
    }
}
