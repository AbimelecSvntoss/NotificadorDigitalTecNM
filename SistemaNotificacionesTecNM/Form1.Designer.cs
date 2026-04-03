namespace SistemaNotificacionesTecNM
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            cmbTipo = new ComboBox();
            txtDestinatario = new TextBox();
            txtMensaje = new TextBox();
            btnEnviar = new Button();
            lstHistorial = new ListBox();
            gbNotificacion = new GroupBox();
            lblNombre = new Label();
            lblMensaje = new Label();
            lblCanal = new Label();
            label1 = new Label();
            gbNotificacion.SuspendLayout();
            SuspendLayout();
            // 
            // cmbTipo
            // 
            cmbTipo.Font = new Font("Tahoma", 9F);
            cmbTipo.FormattingEnabled = true;
            cmbTipo.Items.AddRange(new object[] { "Email", "SMS", "Push" });
            cmbTipo.Location = new Point(20, 53);
            cmbTipo.Name = "cmbTipo";
            cmbTipo.Size = new Size(127, 22);
            cmbTipo.TabIndex = 0;
            // 
            // txtDestinatario
            // 
            txtDestinatario.Font = new Font("Tahoma", 9F);
            txtDestinatario.Location = new Point(204, 53);
            txtDestinatario.Name = "txtDestinatario";
            txtDestinatario.Size = new Size(211, 22);
            txtDestinatario.TabIndex = 1;
            txtDestinatario.TextChanged += txtDestinatario_TextChanged;
            // 
            // txtMensaje
            // 
            txtMensaje.Font = new Font("Tahoma", 9F);
            txtMensaje.Location = new Point(20, 142);
            txtMensaje.Multiline = true;
            txtMensaje.Name = "txtMensaje";
            txtMensaje.Size = new Size(395, 63);
            txtMensaje.TabIndex = 2;
            // 
            // btnEnviar
            // 
            btnEnviar.BackColor = Color.DarkSlateBlue;
            btnEnviar.FlatStyle = FlatStyle.Popup;
            btnEnviar.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            btnEnviar.ForeColor = Color.White;
            btnEnviar.Location = new Point(148, 294);
            btnEnviar.Name = "btnEnviar";
            btnEnviar.Size = new Size(126, 30);
            btnEnviar.TabIndex = 3;
            btnEnviar.Text = "Enviar";
            btnEnviar.UseVisualStyleBackColor = false;
            btnEnviar.Click += btnEnviar_Click;
            // 
            // lstHistorial
            // 
            lstHistorial.Font = new Font("Tahoma", 9F);
            lstHistorial.FormattingEnabled = true;
            lstHistorial.ItemHeight = 14;
            lstHistorial.Location = new Point(554, 30);
            lstHistorial.Name = "lstHistorial";
            lstHistorial.Size = new Size(535, 438);
            lstHistorial.TabIndex = 4;
            // 
            // gbNotificacion
            // 
            gbNotificacion.Controls.Add(lblNombre);
            gbNotificacion.Controls.Add(lblMensaje);
            gbNotificacion.Controls.Add(lblCanal);
            gbNotificacion.Controls.Add(cmbTipo);
            gbNotificacion.Controls.Add(btnEnviar);
            gbNotificacion.Controls.Add(txtDestinatario);
            gbNotificacion.Controls.Add(txtMensaje);
            gbNotificacion.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            gbNotificacion.Location = new Point(60, 79);
            gbNotificacion.Name = "gbNotificacion";
            gbNotificacion.Size = new Size(438, 349);
            gbNotificacion.TabIndex = 5;
            gbNotificacion.TabStop = false;
            gbNotificacion.Text = "Nueva Notificación";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            lblNombre.Location = new Point(204, 35);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(54, 14);
            lblNombre.TabIndex = 6;
            lblNombre.Text = "Nombre";
            // 
            // lblMensaje
            // 
            lblMensaje.AutoSize = true;
            lblMensaje.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            lblMensaje.Location = new Point(20, 125);
            lblMensaje.Name = "lblMensaje";
            lblMensaje.Size = new Size(57, 14);
            lblMensaje.TabIndex = 6;
            lblMensaje.Text = "Mensaje";
            // 
            // lblCanal
            // 
            lblCanal.AutoSize = true;
            lblCanal.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            lblCanal.Location = new Point(20, 35);
            lblCanal.Name = "lblCanal";
            lblCanal.Size = new Size(127, 14);
            lblCanal.TabIndex = 4;
            lblCanal.Text = "Seleccione un Canal";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tahoma", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(194, 30);
            label1.Name = "label1";
            label1.Size = new Size(158, 19);
            label1.TabIndex = 7;
            label1.Text = "Notificador Digital";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1114, 492);
            Controls.Add(label1);
            Controls.Add(lstHistorial);
            Controls.Add(gbNotificacion);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            Text = "Notificador - TecNM";
            gbNotificacion.ResumeLayout(false);
            gbNotificacion.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbTipo;
        private TextBox txtDestinatario;
        private TextBox txtMensaje;
        private Button btnEnviar;
        private ListBox lstHistorial;
        private GroupBox gbNotificacion;
        private Label lblMensaje;
        private Label lblCanal;
        private Label lblNombre;
        private Label label1;
    }
}
