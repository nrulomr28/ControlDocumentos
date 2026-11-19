namespace OficiosTI
{
    partial class FrmTicketDetalle
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            PanelHeader = new Panel();
            lblTicketId = new Label();
            PanelDatos = new Panel();
            lblSecDatos = new Label();
            sepDatos = new Panel();
            lblRemitente = new Label();
            txtPersona = new TextBox();
            lblMensajeOficio = new Label();
            txtAsunto = new TextBox();
            lblExtension = new Label();
            txtExtension = new TextBox();
            lblPrioridad = new Label();
            txtPrioridad = new TextBox();
            lblAsunto = new Label();
            txtMensaje = new TextBox();
            lblSecAsignacion = new Label();
            sepAsignacion = new Panel();
            lblAsignar = new Label();
            cmbAnalistas = new ComboBox();
            btnAsignarTicket = new Button();
            lblInstruccion = new Label();
            txtInstruccion = new RichTextBox();
            labelRespuesta = new Label();
            sepRespuesta = new Panel();
            txtRespuesta = new TextBox();
            chkCerrarTicket = new CheckBox();
            BtnGuardarRespuesta = new Button();
            btnGuardaryCerrar = new Button();
            BtnGenerarOficio = new Button();
            PanelHilo = new Panel();
            labelHilo = new Label();
            sepHilo = new Panel();
            dataGridHilo = new DataGridView();
            lblTicketsRelacionados = new Label();
            sepRelacion = new Panel();
            dataGridRelacion = new DataGridView();
            PanelHeader.SuspendLayout();
            PanelDatos.SuspendLayout();
            PanelHilo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridHilo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridRelacion).BeginInit();
            SuspendLayout();
            // 
            // PanelHeader
            // 
            PanelHeader.BackColor = Color.FromArgb(31, 58, 95);
            PanelHeader.Controls.Add(lblTicketId);
            PanelHeader.Dock = DockStyle.Top;
            PanelHeader.Location = new Point(0, 0);
            PanelHeader.Name = "PanelHeader";
            PanelHeader.Size = new Size(817, 50);
            PanelHeader.TabIndex = 4;
            // 
            // lblTicketId
            // 
            lblTicketId.AutoSize = true;
            lblTicketId.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTicketId.ForeColor = Color.White;
            lblTicketId.Location = new Point(15, 14);
            lblTicketId.Name = "lblTicketId";
            lblTicketId.Size = new Size(69, 21);
            lblTicketId.TabIndex = 0;
            lblTicketId.Text = "Ticket #";
            // 
            // PanelDatos
            // 
            PanelDatos.BackColor = Color.WhiteSmoke;
            PanelDatos.Controls.Add(lblSecDatos);
            PanelDatos.Controls.Add(sepDatos);
            PanelDatos.Controls.Add(lblRemitente);
            PanelDatos.Controls.Add(txtPersona);
            PanelDatos.Controls.Add(lblMensajeOficio);
            PanelDatos.Controls.Add(txtAsunto);
            PanelDatos.Controls.Add(lblExtension);
            PanelDatos.Controls.Add(txtExtension);
            PanelDatos.Controls.Add(lblPrioridad);
            PanelDatos.Controls.Add(txtPrioridad);
            PanelDatos.Controls.Add(lblAsunto);
            PanelDatos.Controls.Add(txtMensaje);
            PanelDatos.Controls.Add(lblSecAsignacion);
            PanelDatos.Controls.Add(sepAsignacion);
            PanelDatos.Controls.Add(lblAsignar);
            PanelDatos.Controls.Add(cmbAnalistas);
            PanelDatos.Controls.Add(btnAsignarTicket);
            PanelDatos.Controls.Add(lblInstruccion);
            PanelDatos.Controls.Add(txtInstruccion);
            PanelDatos.Controls.Add(labelRespuesta);
            PanelDatos.Controls.Add(sepRespuesta);
            PanelDatos.Controls.Add(txtRespuesta);
            PanelDatos.Controls.Add(chkCerrarTicket);
            PanelDatos.Controls.Add(BtnGuardarRespuesta);
            PanelDatos.Controls.Add(btnGuardaryCerrar);
            PanelDatos.Controls.Add(BtnGenerarOficio);
            PanelDatos.Dock = DockStyle.Top;
            PanelDatos.Location = new Point(0, 50);
            PanelDatos.Name = "PanelDatos";
            PanelDatos.Size = new Size(817, 466);
            PanelDatos.TabIndex = 1;
            // 
            // lblSecDatos  (título de sección)
            // 
            lblSecDatos.AutoSize = true;
            lblSecDatos.Font = new Font("Gotham", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSecDatos.ForeColor = Color.FromArgb(31, 58, 95);
            lblSecDatos.Location = new Point(15, 10);
            lblSecDatos.Name = "lblSecDatos";
            lblSecDatos.Size = new Size(140, 20);
            lblSecDatos.TabIndex = 20;
            lblSecDatos.Text = "DATOS DEL OFICIO";
            // 
            // sepDatos
            // 
            sepDatos.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            sepDatos.BackColor = Color.FromArgb(31, 58, 95);
            sepDatos.Location = new Point(15, 32);
            sepDatos.Name = "sepDatos";
            sepDatos.Size = new Size(787, 2);
            sepDatos.TabIndex = 21;
            // 
            // lblRemitente
            // 
            lblRemitente.AutoSize = true;
            lblRemitente.Font = new Font("Gotham", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRemitente.ForeColor = Color.FromArgb(70, 80, 95);
            lblRemitente.Location = new Point(15, 42);
            lblRemitente.Name = "lblRemitente";
            lblRemitente.Size = new Size(80, 17);
            lblRemitente.TabIndex = 22;
            lblRemitente.Text = "Remitente";
            // 
            // txtPersona
            // 
            txtPersona.BackColor = Color.White;
            txtPersona.Location = new Point(15, 62);
            txtPersona.Name = "txtPersona";
            txtPersona.ReadOnly = true;
            txtPersona.Size = new Size(300, 27);
            txtPersona.TabIndex = 23;
            txtPersona.TabStop = false;
            // 
            // lblMensajeOficio  (antes "Mensaje / Oficio:"; el campo muestra el No. de oficio)
            // 
            lblMensajeOficio.AutoSize = true;
            lblMensajeOficio.Font = new Font("Gotham", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMensajeOficio.ForeColor = Color.FromArgb(70, 80, 95);
            lblMensajeOficio.Location = new Point(330, 42);
            lblMensajeOficio.Name = "lblMensajeOficio";
            lblMensajeOficio.Size = new Size(100, 17);
            lblMensajeOficio.TabIndex = 24;
            lblMensajeOficio.Text = "No. de oficio";
            // 
            // txtAsunto  (contiene el número de oficio)
            // 
            txtAsunto.BackColor = Color.White;
            txtAsunto.Location = new Point(330, 62);
            txtAsunto.Name = "txtAsunto";
            txtAsunto.ReadOnly = true;
            txtAsunto.Size = new Size(270, 27);
            txtAsunto.TabIndex = 25;
            txtAsunto.TabStop = false;
            // 
            // lblExtension
            // 
            lblExtension.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblExtension.AutoSize = true;
            lblExtension.Font = new Font("Gotham", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblExtension.ForeColor = Color.FromArgb(70, 80, 95);
            lblExtension.Location = new Point(615, 42);
            lblExtension.Name = "lblExtension";
            lblExtension.Size = new Size(70, 17);
            lblExtension.TabIndex = 26;
            lblExtension.Text = "Extensión";
            // 
            // txtExtension
            // 
            txtExtension.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtExtension.BackColor = Color.White;
            txtExtension.Location = new Point(615, 62);
            txtExtension.Name = "txtExtension";
            txtExtension.ReadOnly = true;
            txtExtension.Size = new Size(80, 27);
            txtExtension.TabIndex = 27;
            txtExtension.TabStop = false;
            // 
            // lblPrioridad
            // 
            lblPrioridad.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblPrioridad.AutoSize = true;
            lblPrioridad.Font = new Font("Gotham", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPrioridad.ForeColor = Color.FromArgb(70, 80, 95);
            lblPrioridad.Location = new Point(710, 42);
            lblPrioridad.Name = "lblPrioridad";
            lblPrioridad.Size = new Size(70, 17);
            lblPrioridad.TabIndex = 28;
            lblPrioridad.Text = "Prioridad";
            // 
            // txtPrioridad
            // 
            txtPrioridad.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtPrioridad.BackColor = Color.White;
            txtPrioridad.Location = new Point(710, 62);
            txtPrioridad.Name = "txtPrioridad";
            txtPrioridad.ReadOnly = true;
            txtPrioridad.Size = new Size(92, 27);
            txtPrioridad.TabIndex = 29;
            txtPrioridad.TabStop = false;
            // 
            // lblAsunto
            // 
            lblAsunto.AutoSize = true;
            lblAsunto.Font = new Font("Gotham", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAsunto.ForeColor = Color.FromArgb(70, 80, 95);
            lblAsunto.Location = new Point(15, 98);
            lblAsunto.Name = "lblAsunto";
            lblAsunto.Size = new Size(55, 17);
            lblAsunto.TabIndex = 30;
            lblAsunto.Text = "Asunto";
            // 
            // txtMensaje
            // 
            txtMensaje.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtMensaje.BackColor = Color.White;
            txtMensaje.Location = new Point(15, 118);
            txtMensaje.Multiline = true;
            txtMensaje.Name = "txtMensaje";
            txtMensaje.ReadOnly = true;
            txtMensaje.ScrollBars = ScrollBars.Vertical;
            txtMensaje.Size = new Size(787, 62);
            txtMensaje.TabIndex = 31;
            txtMensaje.TabStop = false;
            // 
            // lblSecAsignacion
            // 
            lblSecAsignacion.AutoSize = true;
            lblSecAsignacion.Font = new Font("Gotham", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSecAsignacion.ForeColor = Color.FromArgb(31, 58, 95);
            lblSecAsignacion.Location = new Point(15, 192);
            lblSecAsignacion.Name = "lblSecAsignacion";
            lblSecAsignacion.Size = new Size(100, 20);
            lblSecAsignacion.TabIndex = 32;
            lblSecAsignacion.Text = "ASIGNACIÓN";
            // 
            // sepAsignacion
            // 
            sepAsignacion.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            sepAsignacion.BackColor = Color.FromArgb(31, 58, 95);
            sepAsignacion.Location = new Point(15, 214);
            sepAsignacion.Name = "sepAsignacion";
            sepAsignacion.Size = new Size(787, 2);
            sepAsignacion.TabIndex = 33;
            // 
            // lblAsignar
            // 
            lblAsignar.AutoSize = true;
            lblAsignar.Font = new Font("Gotham", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAsignar.ForeColor = Color.FromArgb(70, 80, 95);
            lblAsignar.Location = new Point(15, 222);
            lblAsignar.Name = "lblAsignar";
            lblAsignar.Size = new Size(75, 17);
            lblAsignar.TabIndex = 34;
            lblAsignar.Text = "Asignar a";
            // 
            // cmbAnalistas
            // 
            cmbAnalistas.BackColor = Color.White;
            cmbAnalistas.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAnalistas.FormattingEnabled = true;
            cmbAnalistas.Location = new Point(15, 242);
            cmbAnalistas.Name = "cmbAnalistas";
            cmbAnalistas.Size = new Size(300, 28);
            cmbAnalistas.TabIndex = 0;
            // 
            // btnAsignarTicket
            // 
            btnAsignarTicket.Location = new Point(15, 274);
            btnAsignarTicket.Name = "btnAsignarTicket";
            btnAsignarTicket.Size = new Size(140, 30);
            btnAsignarTicket.TabIndex = 2;
            btnAsignarTicket.Text = "Asignar Ticket";
            btnAsignarTicket.UseVisualStyleBackColor = true;
            btnAsignarTicket.Click += btnAsignarTicket_Click;
            // 
            // lblInstruccion
            // 
            lblInstruccion.AutoSize = true;
            lblInstruccion.Font = new Font("Gotham", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblInstruccion.ForeColor = Color.FromArgb(70, 80, 95);
            lblInstruccion.Location = new Point(330, 222);
            lblInstruccion.Name = "lblInstruccion";
            lblInstruccion.Size = new Size(85, 17);
            lblInstruccion.TabIndex = 35;
            lblInstruccion.Text = "Instrucción";
            // 
            // txtInstruccion
            // 
            txtInstruccion.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtInstruccion.Location = new Point(330, 242);
            txtInstruccion.Name = "txtInstruccion";
            txtInstruccion.Size = new Size(472, 62);
            txtInstruccion.TabIndex = 1;
            txtInstruccion.Text = "";
            // 
            // labelRespuesta  (título de sección)
            // 
            labelRespuesta.AutoSize = true;
            labelRespuesta.Font = new Font("Gotham", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelRespuesta.ForeColor = Color.FromArgb(31, 58, 95);
            labelRespuesta.Location = new Point(15, 316);
            labelRespuesta.Name = "labelRespuesta";
            labelRespuesta.Size = new Size(160, 20);
            labelRespuesta.TabIndex = 36;
            labelRespuesta.Text = "AGREGAR RESPUESTA";
            // 
            // sepRespuesta
            // 
            sepRespuesta.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            sepRespuesta.BackColor = Color.FromArgb(31, 58, 95);
            sepRespuesta.Location = new Point(15, 338);
            sepRespuesta.Name = "sepRespuesta";
            sepRespuesta.Size = new Size(787, 2);
            sepRespuesta.TabIndex = 37;
            // 
            // txtRespuesta
            // 
            txtRespuesta.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtRespuesta.Location = new Point(15, 346);
            txtRespuesta.Multiline = true;
            txtRespuesta.Name = "txtRespuesta";
            txtRespuesta.ScrollBars = ScrollBars.Vertical;
            txtRespuesta.Size = new Size(787, 62);
            txtRespuesta.TabIndex = 3;
            // 
            // chkCerrarTicket
            // 
            chkCerrarTicket.AutoSize = true;
            chkCerrarTicket.Font = new Font("Gotham", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            chkCerrarTicket.ForeColor = Color.FromArgb(70, 80, 95);
            chkCerrarTicket.Location = new Point(15, 428);
            chkCerrarTicket.Name = "chkCerrarTicket";
            chkCerrarTicket.Size = new Size(140, 21);
            chkCerrarTicket.TabIndex = 4;
            chkCerrarTicket.Text = "Cerrar sin oficio";
            chkCerrarTicket.UseVisualStyleBackColor = true;
            // 
            // BtnGuardarRespuesta
            // 
            BtnGuardarRespuesta.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            BtnGuardarRespuesta.Location = new Point(332, 422);
            BtnGuardarRespuesta.Name = "BtnGuardarRespuesta";
            BtnGuardarRespuesta.Size = new Size(150, 32);
            BtnGuardarRespuesta.TabIndex = 5;
            BtnGuardarRespuesta.Text = "Guardar Respuesta";
            BtnGuardarRespuesta.Click += BtnGuardarRespuesta_Click;
            // 
            // btnGuardaryCerrar
            // 
            btnGuardaryCerrar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnGuardaryCerrar.Location = new Point(492, 422);
            btnGuardaryCerrar.Name = "btnGuardaryCerrar";
            btnGuardaryCerrar.Size = new Size(160, 32);
            btnGuardaryCerrar.TabIndex = 6;
            btnGuardaryCerrar.Text = "Guardar y Cerrar";
            btnGuardaryCerrar.UseVisualStyleBackColor = true;
            btnGuardaryCerrar.Click += btnGuardaryCerrar_Click;
            // 
            // BtnGenerarOficio
            // 
            BtnGenerarOficio.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            BtnGenerarOficio.Location = new Point(662, 422);
            BtnGenerarOficio.Name = "BtnGenerarOficio";
            BtnGenerarOficio.Size = new Size(140, 32);
            BtnGenerarOficio.TabIndex = 7;
            BtnGenerarOficio.Text = "Ver Oficio";
            BtnGenerarOficio.Click += BtnGenerarOficio_Click;
            // 
            // PanelHilo
            // 
            PanelHilo.AutoScroll = true;
            PanelHilo.BackColor = Color.White;
            PanelHilo.Controls.Add(labelHilo);
            PanelHilo.Controls.Add(sepHilo);
            PanelHilo.Controls.Add(dataGridHilo);
            PanelHilo.Controls.Add(lblTicketsRelacionados);
            PanelHilo.Controls.Add(sepRelacion);
            PanelHilo.Controls.Add(dataGridRelacion);
            PanelHilo.Dock = DockStyle.Fill;
            PanelHilo.Location = new Point(0, 516);
            PanelHilo.Name = "PanelHilo";
            PanelHilo.Size = new Size(817, 385);
            PanelHilo.TabIndex = 0;
            // 
            // labelHilo
            // 
            labelHilo.AutoSize = true;
            labelHilo.Font = new Font("Gotham", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelHilo.ForeColor = Color.FromArgb(31, 58, 95);
            labelHilo.Location = new Point(15, 12);
            labelHilo.Name = "labelHilo";
            labelHilo.Size = new Size(130, 20);
            labelHilo.TabIndex = 0;
            labelHilo.Text = "HILO DEL TICKET";
            // 
            // sepHilo
            // 
            sepHilo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            sepHilo.BackColor = Color.FromArgb(31, 58, 95);
            sepHilo.Location = new Point(15, 34);
            sepHilo.Name = "sepHilo";
            sepHilo.Size = new Size(787, 2);
            sepHilo.TabIndex = 4;
            // 
            // dataGridHilo
            // 
            dataGridHilo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dataGridHilo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridHilo.Location = new Point(15, 42);
            dataGridHilo.MultiSelect = false;
            dataGridHilo.Name = "dataGridHilo";
            dataGridHilo.ReadOnly = true;
            dataGridHilo.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridHilo.Size = new Size(787, 170);
            dataGridHilo.TabIndex = 1;
            // 
            // lblTicketsRelacionados
            // 
            lblTicketsRelacionados.AutoSize = true;
            lblTicketsRelacionados.Font = new Font("Gotham", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTicketsRelacionados.ForeColor = Color.FromArgb(31, 58, 95);
            lblTicketsRelacionados.Location = new Point(15, 226);
            lblTicketsRelacionados.Name = "lblTicketsRelacionados";
            lblTicketsRelacionados.Size = new Size(190, 20);
            lblTicketsRelacionados.TabIndex = 2;
            lblTicketsRelacionados.Text = "TICKETS RELACIONADOS";
            // 
            // sepRelacion
            // 
            sepRelacion.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            sepRelacion.BackColor = Color.FromArgb(31, 58, 95);
            sepRelacion.Location = new Point(15, 248);
            sepRelacion.Name = "sepRelacion";
            sepRelacion.Size = new Size(787, 2);
            sepRelacion.TabIndex = 5;
            // 
            // dataGridRelacion
            // 
            dataGridRelacion.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dataGridRelacion.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridRelacion.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridRelacion.Location = new Point(15, 256);
            dataGridRelacion.MultiSelect = false;
            dataGridRelacion.Name = "dataGridRelacion";
            dataGridRelacion.ReadOnly = true;
            dataGridRelacion.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridRelacion.Size = new Size(787, 110);
            dataGridRelacion.TabIndex = 3;
            // 
            // FrmTicketDetalle
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(817, 901);
            Controls.Add(PanelHilo);
            Controls.Add(PanelDatos);
            Controls.Add(PanelHeader);
            MinimumSize = new Size(833, 560);
            Name = "FrmTicketDetalle";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Detalle del Ticket";
            FormClosing += FrmTicketDetalle_FormClosing;
            PanelHeader.ResumeLayout(false);
            PanelHeader.PerformLayout();
            PanelDatos.ResumeLayout(false);
            PanelDatos.PerformLayout();
            PanelHilo.ResumeLayout(false);
            PanelHilo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridHilo).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridRelacion).EndInit();
            ResumeLayout(false);
        }

        // Paneles
        private Panel PanelHeader;
        private Panel PanelDatos;
        private Panel PanelHilo;

        // Encabezado
        private Label lblTicketId;

        // Títulos de sección y separadores
        private Label lblSecDatos;
        private Label lblSecAsignacion;
        private Panel sepDatos;
        private Panel sepAsignacion;
        private Panel sepRespuesta;
        private Panel sepHilo;
        private Panel sepRelacion;

        // Datos del oficio
        private Label lblRemitente;
        private TextBox txtPersona;
        private Label lblMensajeOficio;
        private TextBox txtAsunto;
        private Label lblExtension;
        private TextBox txtExtension;
        private Label lblPrioridad;
        private TextBox txtPrioridad;
        private Label lblAsunto;
        private TextBox txtMensaje;

        // Asignación
        private Label lblAsignar;
        private ComboBox cmbAnalistas;
        private Button btnAsignarTicket;
        private Label lblInstruccion;
        private RichTextBox txtInstruccion;

        // Respuesta
        private Label labelRespuesta;
        private TextBox txtRespuesta;
        private CheckBox chkCerrarTicket;
        private Button BtnGuardarRespuesta;
        private Button btnGuardaryCerrar;
        private Button BtnGenerarOficio;

        // Hilo y relacionados
        private Label labelHilo;
        private DataGridView dataGridHilo;
        private Label lblTicketsRelacionados;
        private DataGridView dataGridRelacion;
    }
}
