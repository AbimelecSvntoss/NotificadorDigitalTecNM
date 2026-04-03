using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaNotificacionesTecNM
{
    //Notificacion Email
    public class EmailNotificacion : NotificacionBase
    {
        public override string Enviar(string destinatario, string mensaje)
        {
            return $"[{FechaGenerada:HH:mm:ss}] EMAIL enviado a {destinatario}: {mensaje}(Desde: {Remitente})";
        }
    }

    // Notificacion SMS
    public class SmsNotificacion : NotificacionBase
    {
        public override string Enviar(string destinatario, string mensaje)
        {
            return $"[{FechaGenerada:HH:mm:ss}] SMS enviado al número {destinatario}: {mensaje}";
        }
    }

    // Notificacion Push
    public class PushNotificacion : NotificacionBase
    {
        public override string Enviar(string destinatario, string mensaje)
        {
            return $"[{FechaGenerada:HH:mm:ss}] PUSH enviada al dispositivo de {destinatario}: {mensaje}";
        }
    }
}
