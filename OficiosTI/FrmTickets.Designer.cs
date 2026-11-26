namespace OficiosTI
{
    partial class FrmTickets
    {
        private System.ComponentModel.IContainer components = null;

        private Panel PanelHeader;

        private Panel PanelFiltros;
        private Label LabelBuscar;
        private TextBox TextBuscar;
        private Label LabelPrioridad;
        private ComboBox ComboPrioridad;
        private Label LabelStatus;
        private ComboBox ComboStatus;
        private Button BtnBuscar;

        private DataGridView DataGridTickets;

        private Panel PanelAcciones;
        private Button BtnAbrirTicket;
        private Button BtnAdjuntos;
        private Button BtnGenerarOficio;
        private Button BtnLimpiar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            PanelHeader = new Panel();
            lbUser = new Label();
            PanelFiltros = new Panel();
            LabelPendientes = new Label();
            LabelRespondidos = new Label();
            LabelTotalTickets = new Label();
            cmbOficina = new ComboBox();
            lbOficina = new Label();
            lbUsuario = new Label();
            CmbUsuario = new ComboBox();
            lblSuplenteAsignado = new Label();
            btnSuplente = new Button();
            cmbSuplente = new ComboBox();
            lblSuplente = new Label();
            LabelBuscar = new Label();
            TextBuscar = new TextBox();
            LabelPrioridad = new Label();
            ComboPrioridad = new ComboBox();
            LabelStatus = new Label();
            ComboStatus = new ComboBox();
            BtnBuscar = new Button();
            BtnLimpiar = new Button();
            DataGridTickets = new DataGridView();
            PanelAcciones = new Panel();
            btnSinTicket = new Button();
            btnOficios = new Button();
            btnAsignar = new Button();
            BtnAbrirTicket = new Button();
            BtnAdjuntos = new Button();
            BtnGenerarOficio = new Button();
            PanelHeader.SuspendLayout();
            PanelFiltros.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DataGridTickets).BeginInit();
            PanelAcciones.SuspendLayout();
            SuspendLayout();
            // 
            // PanelHeader
            // 
            PanelHeader.BackColor = Color.FromArgb(31, 58, 95);
            PanelHeader.Controls.Add(lbUser);
            PanelHeader.Dock = DockStyle.Top;
            PanelHeader.Font = new Font("Gotham", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            PanelHeader.Location = new Point(0, 0);
            PanelHeader.Name = "PanelHeader";
            PanelHeader.Size = new Size(1485, 42);
            PanelHeader.TabIndex = 3;
            // 
            // lbUser
            // 
            lbUser.AutoSize = true;
            lbUser.Font = new Font("Gotham", 11.9999981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbUser.ForeColor = Color.White;
            lbUser.Location = new Point(8, 14);
            lbUser.Name = "lbUser";
            lbUser.Size = new Size(62, 19);
            lbUser.TabIndex = 1;
            lbUser.Text = "lbUser";
            // 
            // PanelFiltros
            // 
            PanelFiltros.BackColor = SystemColors.GradientInactiveCaption;
            PanelFiltros.Controls.Add(LabelPendientes);
            PanelFiltros.Controls.Add(LabelRespondidos);
            PanelFiltros.Controls.Add(LabelTotalTickets);
            PanelFiltros.Controls.Add(cmbOficina);
            PanelFiltros.Controls.Add(lbOficina);
            PanelFiltros.Controls.Add(lbUsuario);
            PanelFiltros.Controls.Add(CmbUsuario);
            PanelFiltros.Controls.Add(lblSuplenteAsignado);
            PanelFiltros.Controls.Add(btnSuplente);
            PanelFiltros.Controls.Add(cmbSuplente);
            PanelFiltros.Controls.Add(lblSuplente);
            PanelFiltros.Controls.Add(LabelBuscar);
            PanelFiltros.Controls.Add(TextBuscar);
            PanelFiltros.Controls.Add(LabelPrioridad);
            PanelFiltros.Controls.Add(ComboPrioridad);
            PanelFiltros.Controls.Add(LabelStatus);
            PanelFiltros.Controls.Add(ComboStatus);
            PanelFiltros.Controls.Add(BtnBuscar);
            PanelFiltros.Controls.Add(BtnLimpiar);
            PanelFiltros.Dock = DockStyle.Left;
            PanelFiltros.Location = new Point(0, 42);
            PanelFiltros.Name = "PanelFiltros";
            PanelFiltros.Size = new Size(220, 755);
            PanelFiltros.TabIndex = 1;
            // 
            // LabelPendientes
            // 
            LabelPendientes.AutoSize = true;
            LabelPendientes.Location = new Point(19, 624);
            LabelPendientes.Name = "LabelPendientes";
            LabelPendientes.Size = new Size(93, 15);
            LabelPendientes.TabIndex = 13;
            LabelPendientes.Text = "LabelPendientes";
            // 
            // LabelRespondidos
            // 
            LabelRespondidos.AutoSize = true;
            LabelRespondidos.Location = new Point(19, 595);
            LabelRespondidos.Name = "LabelRespondidos";
            LabelRespondidos.Size = new Size(103, 15);
            LabelRespondidos.TabIndex = 12;
            LabelRespondidos.Text = "LabelRespondidos";
            // 
            // LabelTotalTickets
            // 
            LabelTotalTickets.AutoSize = true;
            LabelTotalTickets.Location = new Point(20, 566);
            LabelTotalTickets.Name = "LabelTotalTickets";
            LabelTotalTickets.Size = new Size(98, 15);
            LabelTotalTickets.TabIndex = 11;
            LabelTotalTickets.Text = "LabelTotalTickets";
            // 
            // cmbOficina
            // 
            cmbOficina.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbOficina.FormattingEnabled = true;
            cmbOficina.Location = new Point(16, 211);
            cmbOficina.Name = "cmbOficina";
            cmbOficina.Size = new Size(198, 23);
            cmbOficina.TabIndex = 10;
            // 
            // lbOficina
            // 
            lbOficina.AutoSize = true;
            lbOficina.Location = new Point(16, 190);
            lbOficina.Name = "lbOficina";
            lbOficina.Size = new Size(45, 15);
            lbOficina.TabIndex = 9;
            lbOficina.Text = "Oficina";
            // 
            // lbUsuario
            // 
            lbUsuario.AutoSize = true;
            lbUsuario.Location = new Point(16, 249);
            lbUsuario.Name = "lbUsuario";
            lbUsuario.Size = new Size(47, 15);
            lbUsuario.TabIndex = 8;
            lbUsuario.Text = "Usuario";
            // 
            // CmbUsuario
            // 
            CmbUsuario.DropDownStyle = ComboBoxStyle.DropDownList;
            CmbUsuario.FormattingEnabled = true;
            CmbUsuario.Location = new Point(15, 267);
            CmbUsuario.Name = "CmbUsuario";
            CmbUsuario.Size = new Size(201, 23);
            CmbUsuario.TabIndex = 7;
            // 
            // lblSuplenteAsignado
            // 
            lblSuplenteAsignado.AutoSize = true;
            lblSuplenteAsignado.Font = new Font("Gotham", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSuplenteAsignado.Location = new Point(8, 521);
            lblSuplenteAsignado.Name = "lblSuplenteAsignado";
            lblSuplenteAsignado.Size = new Size(126, 15);
            lblSuplenteAsignado.TabIndex = 3;
            lblSuplenteAsignado.Text = "Suplente Asignado: ";
            lblSuplenteAsignado.TextAlign = ContentAlignment.TopCenter;
            // 
            // btnSuplente
            // 
            btnSuplente.Location = new Point(8, 481);
            btnSuplente.Name = "btnSuplente";
            btnSuplente.Size = new Size(206, 23);
            btnSuplente.TabIndex = 3;
            btnSuplente.Text = "Asignar Suplente";
            btnSuplente.UseVisualStyleBackColor = true;
            btnSuplente.Click += btnSuplente_Click;
            // 
            // cmbSuplente
            // 
            cmbSuplente.FormattingEnabled = true;
            cmbSuplente.Location = new Point(8, 452);
            cmbSuplente.Name = "cmbSuplente";
            cmbSuplente.Size = new Size(206, 23);
            cmbSuplente.TabIndex = 3;
            // 
            // lblSuplente
            // 
            lblSuplente.AutoSize = true;
            lblSuplente.Location = new Point(19, 434);
            lblSuplente.Name = "lblSuplente";
            lblSuplente.Size = new Size(96, 15);
            lblSuplente.TabIndex = 3;
            lblSuplente.Text = "Asignar Suplente";
            // 
            // LabelBuscar
            // 
            LabelBuscar.AutoSize = true;
            LabelBuscar.Location = new Point(15, 20);
            LabelBuscar.Name = "LabelBuscar";
            LabelBuscar.Size = new Size(42, 15);
            LabelBuscar.TabIndex = 0;
            LabelBuscar.Text = "Buscar";
            // 
            // TextBuscar
            // 
            TextBuscar.Location = new Point(15, 40);
            TextBuscar.Name = "TextBuscar";
            TextBuscar.Size = new Size(199, 23);
            TextBuscar.TabIndex = 1;
            // 
            // LabelPrioridad
            // 
            LabelPrioridad.AutoSize = true;
            LabelPrioridad.Location = new Point(15, 80);
            LabelPrioridad.Name = "LabelPrioridad";
            LabelPrioridad.Size = new Size(55, 15);
            LabelPrioridad.TabIndex = 2;
            LabelPrioridad.Text = "Prioridad";
            // 
            // ComboPrioridad
            // 
            ComboPrioridad.DropDownStyle = ComboBoxStyle.DropDownList;
            ComboPrioridad.Location = new Point(15, 100);
            ComboPrioridad.Name = "ComboPrioridad";
            ComboPrioridad.Size = new Size(199, 23);
            ComboPrioridad.TabIndex = 3;
            // 
            // LabelStatus
            // 
            LabelStatus.AutoSize = true;
            LabelStatus.Location = new Point(15, 140);
            LabelStatus.Name = "LabelStatus";
            LabelStatus.Size = new Size(42, 15);
            LabelStatus.TabIndex = 4;
            LabelStatus.Text = "Estado";
            // 
            // ComboStatus
            // 
            ComboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            ComboStatus.Location = new Point(15, 160);
            ComboStatus.Name = "ComboStatus";
            ComboStatus.Size = new Size(199, 23);
            ComboStatus.TabIndex = 5;
            // 
            // BtnBuscar
            // 
            BtnBuscar.BackColor = Color.White;
            BtnBuscar.Location = new Point(15, 310);
            BtnBuscar.Name = "BtnBuscar";
            BtnBuscar.Size = new Size(180, 35);
            BtnBuscar.TabIndex = 6;
            BtnBuscar.Text = "Buscar";
            BtnBuscar.UseVisualStyleBackColor = false;
            BtnBuscar.Click += BtnBuscar_Click;
            // 
            // BtnLimpiar
            // 
            BtnLimpiar.Location = new Point(15, 355);
            BtnLimpiar.Name = "BtnLimpiar";
            BtnLimpiar.Size = new Size(180, 35);
            BtnLimpiar.TabIndex = 5;
            BtnLimpiar.Text = "Limpiar filtros";
            BtnLimpiar.UseVisualStyleBackColor = true;
            BtnLimpiar.Click += BtnLimpiar_Click;
            // 
            // DataGridTickets
            // 
            DataGridTickets.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            DataGridTickets.BackgroundColor = Color.White;
            DataGridTickets.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(31, 58, 95);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            DataGridTickets.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(46, 134, 193);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            DataGridTickets.DefaultCellStyle = dataGridViewCellStyle2;
            DataGridTickets.Dock = DockStyle.Fill;
            DataGridTickets.EnableHeadersVisualStyles = false;
            DataGridTickets.Location = new Point(220, 42);
            DataGridTickets.MultiSelect = false;
            DataGridTickets.Name = "DataGridTickets";
            DataGridTickets.ReadOnly = true;
            DataGridTickets.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            DataGridTickets.Size = new Size(1265, 755);
            DataGridTickets.TabIndex = 0;
            DataGridTickets.CellClick += DataGridTickets_CellClick;
            DataGridTickets.CellDoubleClick += DataGridTickets_CellDoubleClick;
            DataGridTickets.DataBindingComplete += DataGridTickets_DataBindingComplete;
            // 
            // PanelAcciones
            // 
            PanelAcciones.BackColor = Color.WhiteSmoke;
            PanelAcciones.Controls.Add(btnSinTicket);
            PanelAcciones.Controls.Add(btnOficios);
            PanelAcciones.Controls.Add(btnAsignar);
            PanelAcciones.Controls.Add(BtnAbrirTicket);
            PanelAcciones.Controls.Add(BtnAdjuntos);
            PanelAcciones.Controls.Add(BtnGenerarOficio);
            PanelAcciones.Dock = DockStyle.Bottom;
            PanelAcciones.Location = new Point(0, 797);
            PanelAcciones.Name = "PanelAcciones";
            PanelAcciones.Size = new Size(1485, 50);
            PanelAcciones.TabIndex = 2;
            // 
            // btnSinTicket
            // 
            btnSinTicket.Location = new Point(540, 13);
            btnSinTicket.Name = "btnSinTicket";
            btnSinTicket.Size = new Size(121, 28);
            btnSinTicket.TabIndex = 5;
            btnSinTicket.Text = "Numeros Oficio";
            btnSinTicket.UseVisualStyleBackColor = true;
            btnSinTicket.Click += btnSinTicket_Click_1;
            // 
            // btnOficios
            // 
            btnOficios.Location = new Point(667, 13);
            btnOficios.Name = "btnOficios";
            btnOficios.Size = new Size(106, 28);
            btnOficios.TabIndex = 4;
            btnOficios.Text = "OFicios";
            btnOficios.UseVisualStyleBackColor = true;
            btnOficios.Click += btnOficios_Click;
            // 
            // btnAsignar
            // 
            btnAsignar.Location = new Point(271, 12);
            btnAsignar.Name = "btnAsignar";
            btnAsignar.Size = new Size(121, 28);
            btnAsignar.TabIndex = 3;
            btnAsignar.Text = "Asignar Oficio";
            btnAsignar.UseVisualStyleBackColor = true;
            btnAsignar.Click += button1_Click;
            // 
            // BtnAbrirTicket
            // 
            BtnAbrirTicket.Location = new Point(15, 10);
            BtnAbrirTicket.Name = "BtnAbrirTicket";
            BtnAbrirTicket.Size = new Size(120, 30);
            BtnAbrirTicket.TabIndex = 0;
            BtnAbrirTicket.Text = "Panel ";
            BtnAbrirTicket.Click += BtnAbrirTicket_Click_1;
            // 
            // BtnAdjuntos
            // 
            BtnAdjuntos.Location = new Point(145, 10);
            BtnAdjuntos.Name = "BtnAdjuntos";
            BtnAdjuntos.Size = new Size(120, 30);
            BtnAdjuntos.TabIndex = 1;
            BtnAdjuntos.Text = "Adjuntos";
            BtnAdjuntos.Click += BtnAdjuntos_Click;
            // 
            // BtnGenerarOficio
            // 
            BtnGenerarOficio.Location = new Point(398, 11);
            BtnGenerarOficio.Name = "BtnGenerarOficio";
            BtnGenerarOficio.Size = new Size(140, 30);
            BtnGenerarOficio.TabIndex = 2;
            BtnGenerarOficio.Text = "Generar Oficio";
            BtnGenerarOficio.Click += BtnGenerarOficio_Click;
            // 
            // FrmTickets
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            ClientSize = new Size(1485, 847);
            Controls.Add(DataGridTickets);
            Controls.Add(PanelFiltros);
            Controls.Add(PanelAcciones);
            Controls.Add(PanelHeader);
            Name = "FrmTickets";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Tickets TI";
            PanelHeader.ResumeLayout(false);
            PanelHeader.PerformLayout();
            PanelFiltros.ResumeLayout(false);
            PanelFiltros.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)DataGridTickets).EndInit();
            PanelAcciones.ResumeLayout(false);
            ResumeLayout(false);
        }

        private Button btnAsignar;
        private Button btnOficios;
        private Button btnSinTicket;
        private Label lbUser;
        private Button btnSuplente;
        private ComboBox cmbSuplente;
        private Label lblSuplente;
        private Label lblSuplenteAsignado;
        private ComboBox cmbOficina;
        private Label lbOficina;
        private Label lbUsuario;
        private ComboBox CmbUsuario;
        private Label LabelPendientes;
        private Label LabelRespondidos;
        private Label LabelTotalTickets;
    }
}
