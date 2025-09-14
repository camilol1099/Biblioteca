using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using  Entity;

namespace Logica
{
    public interface IcrudPedido
    {
        string agregar(Pedido pedido);
        bool eliminar(Pedido pedido);
        List<Pedido> obtenerPedidos();
    }
}
