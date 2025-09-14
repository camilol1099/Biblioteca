using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Cache;
using System.Text;
using System.Threading.Tasks;
using Datos;
using Entity;

namespace Logica
{

    public class ServicePedido : IcrudPedido
    {
        Repositorio repositorio = new Repositorio();
        public string agregar(Pedido pedido)
        { 
            if(pedido == null)
            {
                return "Error: El pedido no puede ser nulo.";
            } else if(pedido.Id <= 0)
            {
                return "Error: El ID del pedido debe ser un número positivo.";
            } else if(string.IsNullOrWhiteSpace(pedido.Estudiante))
            {
                return "Error: El nombre del estudiante no puede estar vacío.";
            } else if(string.IsNullOrWhiteSpace(pedido.NombreLibro))
            {
                return "Error: El nombre del libro no puede estar vacío.";
            }

            repositorio.GuardarEnArchivo(pedido);
            return "Pedido agregado exitosamente.";
            
        }

        public bool eliminar(Pedido pedido)
        {
            if (pedido == null)
            {
                return false;
            }
            return true;
        }

        public List<Pedido> obtenerPedidos()
        {
            return repositorio.ObtenerTodos();
        }
    }
}
