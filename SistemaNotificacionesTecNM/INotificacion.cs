using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaNotificacionesTecNM
{
    public interface INotificacion
    {
        string Enviar(string destinatario, string mensaje);
    }
}