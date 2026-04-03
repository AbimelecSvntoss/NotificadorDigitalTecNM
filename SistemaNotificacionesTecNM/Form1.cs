namespace SistemaNotificacionesTecNM
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            cmbTipo.SelectedIndex = 0;
        }

        private void btnEnviar_Click(object sender, EventArgs e)
        {
            //validacion de seguridad
            if (cmbTipo.SelectedItem == null ||
                string.IsNullOrWhiteSpace(txtDestinatario.Text) ||
                string.IsNullOrWhiteSpace(txtMensaje.Text))
            {
                MessageBox.Show("Por favor, rellena todos los campos antes de enviar.",
                                "Campos faltantes", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            try
            {
                //aplicar polimorfismo
                INotificacion notificador;

                string seleccion = cmbTipo.SelectedItem.ToString();

                notificador = seleccion switch
                {
                    "Email" => new EmailNotificacion(),
                    "SMS" => new SmsNotificacion(),
                    "Push" => new PushNotificacion(),
                    _ => throw new Exception("Tipo no soportado")
                };

                //ejecutar y mostrar
                string resultado = notificador.Enviar(txtDestinatario.Text, txtMensaje.Text);
                lstHistorial.Items.Add(resultado);

                //limpiar mensaje
                txtMensaje.Clear();
                txtMensaje.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al procesar: {ex.Message}");
            }
        }

        private void txtDestinatario_TextChanged(object sender, EventArgs e)
        {
        }
    }
}