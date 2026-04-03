using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaNotificacionesTecNM
{
    public abstract class NotificacionBase : INotificacion
    {
        //Propiedades comunes que heredan los hijos
        public string Remitente { get; set; } = "Sistema de TecNM Monclova";
        public DateTime FechaGenerada { get; } = DateTime.Now;

        //Metodo abstratco que cada hijo empleará
        public abstract string Enviar(string destinatario, string mensaje);
    }
}
