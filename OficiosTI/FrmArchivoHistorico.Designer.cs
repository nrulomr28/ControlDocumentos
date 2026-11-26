namespace OficiosTI
{
    partial class FrmArchivoHistorico
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridArchivoHistorico = new DataGridView();
            panel1 = new Panel();
            btLimpiarBusqueda = new Button();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            txtbuscar = new TextBox();
            dtpFechaFin = new DateTimePicker();
            dtpFechaInicio = new DateTimePicker();
            btBuscarArchivo = new Button();
            lblBienvenida = new Label();
            label6 = new Label();
            ((System.ComponentModel.ISupportInitialize)DataGridArchivoHistorico).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // DataGridArchivoHistorico
            // 
            DataGridArchivoHistorico.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DataGridArchivoHistorico.Location = new Point(233, 64);
            DataGridArchivoHistorico.Name = "DataGridArchivoHistorico";
            DataGridArchivoHistorico.Size = new Size(1240, 426);
            DataGridArchivoHistorico.TabIndex = 0;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.GradientInactiveCaption;
            panel1.Controls.Add(btLimpiarBusqueda);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(txtbuscar);
            panel1.Controls.Add(dtpFechaFin);
            panel1.Controls.Add(dtpFechaInicio);
            panel1.Controls.Add(btBuscarArchivo);
            panel1.Location = new Point(1, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(226, 746);
            panel1.TabIndex = 1;
            // 
            // btLimpiarBusqueda
            // 
            btLimpiarBusqueda.Location = new Point(11, 314);
            btLimpiarBusqueda.Name = "btLimpiarBusqueda";
            btLimpiarBusqueda.Size = new Size(200, 42);
            btLimpiarBusqueda.TabIndex = 10;
            btLimpiarBusqueda.Text = "Limpiar";
            btLimpiarBusqueda.UseVisualStyleBackColor = true;
            btLimpiarBusqueda.Click += btLimpiarBusqueda_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Gotham", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(11, 156);
            label3.Name = "label3";
            label3.Size = new Size(193, 15);
            label3.TabIndex = 10;
            label3.Text = "Seleccione el rango de fechas:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(11, 35);
            label2.Name = "label2";
            label2.Size = new Size(126, 15);
            label2.TabIndex = 6;
            label2.Text = "No Oficio  / Remitente";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Gotham", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(11, 20);
            label1.Name = "label1";
            label1.Size = new Size(99, 15);
            label1.TabIndex = 5;
            label1.Text = "Busqueda por: ";
            // 
            // txtbuscar
            // 
            txtbuscar.Location = new Point(11, 59);
            txtbuscar.Name = "txtbuscar";
            txtbuscar.Size = new Size(200, 23);
            txtbuscar.TabIndex = 4;
            // 
            // dtpFechaFin
            // 
            dtpFechaFin.Location = new Point(11, 218);
            dtpFechaFin.Name = "dtpFechaFin";
            dtpFechaFin.ShowCheckBox = true;
            dtpFechaFin.Size = new Size(200, 23);
            dtpFechaFin.TabIndex = 3;
            // 
            // dtpFechaInicio
            // 
            dtpFechaInicio.Location = new Point(11, 182);
            dtpFechaInicio.Name = "dtpFechaInicio";
            dtpFechaInicio.ShowCheckBox = true;
            dtpFechaInicio.Size = new Size(200, 23);
            dtpFechaInicio.TabIndex = 2;
            // 
            // btBuscarArchivo
            // 
            btBuscarArchivo.Location = new Point(11, 250);
            btBuscarArchivo.Name = "btBuscarArchivo";
            btBuscarArchivo.Size = new Size(200, 42);
            btBuscarArchivo.TabIndex = 0;
            btBuscarArchivo.Text = "Buscar Archivo";
            btBuscarArchivo.UseVisualStyleBackColor = true;
            btBuscarArchivo.Click += btBuscarArchivo_Click;
            // 
            // lblBienvenida
            // 
            lblBienvenida.AutoSize = true;
            lblBienvenida.Font = new Font("Gotham", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblBienvenida.ForeColor = SystemColors.HotTrack;
            lblBienvenida.Location = new Point(233, 12);
            lblBienvenida.Name = "lblBienvenida";
            lblBienvenida.Size = new Size(62, 23);
            lblBienvenida.TabIndex = 2;
            lblBienvenida.Text = "label1";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Gotham", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(233, 43);
            label6.Name = "label6";
            label6.Size = new Size(274, 18);
            label6.TabIndex = 9;
            label6.Text = "Bandeja de Oficios Histórico al 2021";
            // 
            // FrmArchivoHistorico
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1485, 746);
            Controls.Add(label6);
            Controls.Add(lblBienvenida);
            Controls.Add(panel1);
            Controls.Add(DataGridArchivoHistorico);
            Name = "FrmArchivoHistorico";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmArchivoHistorico";
            ((System.ComponentModel.ISupportInitialize)DataGridArchivoHistorico).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView DataGridArchivoHistorico;
        private Panel panel1;
        private Label lblBienvenida;
        private TextBox txtbuscar;
        private DateTimePicker dtpFechaFin;
        private DateTimePicker dtpFechaInicio;
        private Button btBuscarArchivo;
        private Label label1;
        private Label label2;
        private Label label6;
        private Label label3;
        private Button btLimpiarBusqueda;
    }
}