using Microsoft.EntityFrameworkCore;
using OficiosTI.Data;
using OficiosTI.Data.Entities;
using OficiosTI.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OficiosTI
{
    public partial class FrmArchivoHistorico : Form
    {
        private readonly OficiosContext _context;
        private readonly UsuarioContexto _usuarioActual;
        private OficioRespuestaService _service;

        public FrmArchivoHistorico(OficiosContext context, UsuarioContexto usuarioActual)
        {
            InitializeComponent();
            _context = context;
            _service = new OficioRespuestaService(_context);        
            _usuarioActual = usuarioActual;
            this.Text = $"Bandeja de Oficios Históricos - {_usuarioActual.NombreMostrar} ({_usuarioActual.UnidadOrganizativa})";
            lblBienvenida.Text = $"Hola {_usuarioActual.NombreMostrar}, Oficina: {_usuarioActual.UnidadOrganizativa}";
            InicializarGrid();           
        }

        private void ConfigurarEstiloGrid()
        {            
            var grid = DataGridArchivoHistorico;            
            Color azulOscuro = Color.FromArgb(30, 58, 95);
            Color azul = Color.FromArgb(48, 90, 165);
            Color azulClaro = Color.FromArgb(232, 240, 253);
            Color grisClaro = Color.FromArgb(245, 247, 250);
            Color blanco = Color.White;
            Color texto = Color.FromArgb(45, 55, 72);                
            grid.BackgroundColor = blanco;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;
            grid.GridColor = Color.FromArgb(225, 230, 238);
            grid.RowHeadersVisible = false;
            grid.RowTemplate.Height = 40;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersHeight = 45;
            grid.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;           
            grid.ColumnHeadersDefaultCellStyle.BackColor = azulOscuro;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = blanco;
            grid.ColumnHeadersDefaultCellStyle.Font =
                new Font("Gotham", 10F, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor =
                azulOscuro;
            grid.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.None;          
            grid.DefaultCellStyle.Font =
                new Font("Gotham", 9.5F);
            grid.DefaultCellStyle.ForeColor = texto;
            grid.DefaultCellStyle.BackColor = blanco;
            grid.DefaultCellStyle.Padding = new Padding(6, 3, 6, 3);
            grid.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(250, 251, 253);           
            grid.DefaultCellStyle.SelectionBackColor = azul;
            grid.DefaultCellStyle.SelectionForeColor = blanco;
            grid.AlternatingRowsDefaultCellStyle.SelectionBackColor = azul;
            grid.AlternatingRowsDefaultCellStyle.SelectionForeColor = blanco;           
            if (grid.Columns.Contains("NoOficio"))
            {
                var col = grid.Columns["NoOficio"];
                col.DefaultCellStyle.BackColor = azulClaro;
                col.DefaultCellStyle.ForeColor = azulOscuro;
                col.DefaultCellStyle.Font =
                    new Font("Gotham", 9.5F, FontStyle.Bold);
                col.DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;
            }            
            if (grid.Columns.Contains("Anio"))
            {
                var col = grid.Columns["Anio"];
                col.DefaultCellStyle.BackColor = grisClaro;
                col.DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;
            }          
            if (grid.Columns.Contains("Asunto"))
            {
                var col = grid.Columns["Asunto"];
                col.DefaultCellStyle.BackColor = blanco;
                col.DefaultCellStyle.ForeColor = texto;
            }           
            if (grid.Columns.Contains("Remitente"))
            {
                var col = grid.Columns["Remitente"];
                col.DefaultCellStyle.BackColor =
                    Color.FromArgb(240, 247, 255);
            }          
            if (grid.Columns.Contains("Fecha"))
            {
                var col = grid.Columns["Fecha"];
                col.DefaultCellStyle.BackColor = grisClaro;
                col.DefaultCellStyle.Format = "dd/MM/yyyy";
                col.DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;
            }           
        /*  if (grid.Columns.Contains("CantidadArchivos"))
            {
                var col = grid.Columns["CantidadArchivos"];
                col.DefaultCellStyle.BackColor =
                    Color.FromArgb(255, 248, 225);
                col.DefaultCellStyle.ForeColor =
                    Color.FromArgb(146, 95, 15);
                col.DefaultCellStyle.Font =
                    new Font("Gotham", 9.5F, FontStyle.Bold);
                col.DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;
            }
        */
            grid.ClearSelection();
        }

        /*    private void ConfigurarEstiloControles()
          {
              AplicarEstilosRecursivos(this);
          }

          private void AplicarEstilosRecursivos(Control contenedor)
          {
              foreach (Control control in contenedor.Controls)
              {
                  if (control is ComboBox combo)
                  {
                      EstilizarComboBox(combo);
                  }
                  else if (control is DateTimePicker fecha)
                  {
                      EstilizarDateTimePicker(fecha);
                  }
                  else if (control is Button boton)
                  {
                      EstilizarBoton(boton);
                  }
                  else if (control is TextBox texto)
                  {
                      EstilizarTextBox(texto);
                  }

                  if (control.HasChildren)
                  {
                      AplicarEstilosRecursivos(control);
                  }
              }
          }

        private void EstilizarComboBox(ComboBox combo)
          {
              combo.FlatStyle = FlatStyle.Flat;
              combo.BackColor = Color.White;
              combo.ForeColor = Color.FromArgb(45, 55, 72);
              combo.Font = new Font(
                  "Segoe UI", 10F, FontStyle.Regular);
              combo.Cursor = Cursors.Hand;           
          }

          private void EstilizarDateTimePicker(DateTimePicker fecha)
          {
              fecha.Font = new Font(
                  "Segoe UI", 10F, FontStyle.Regular);
              fecha.ForeColor = Color.FromArgb(45, 55, 72);
              fecha.Format = DateTimePickerFormat.Custom;
              fecha.CustomFormat = "dd/MM/yyyy";
              fecha.CalendarForeColor =
                  Color.FromArgb(45, 55, 72);
              fecha.CalendarMonthBackground = Color.White;
              fecha.CalendarTitleBackColor =
                  Color.FromArgb(30, 58, 95);
              fecha.CalendarTitleForeColor = Color.White;
              fecha.CalendarTrailingForeColor =
                  Color.FromArgb(150, 160, 175);
              fecha.Cursor = Cursors.Hand;
          }

          private void EstilizarTextBox(TextBox texto)
          {
              texto.BorderStyle = BorderStyle.FixedSingle;
              texto.BackColor = Color.White;
              texto.ForeColor = Color.FromArgb(45, 55, 72);
              texto.Font = new Font(
                  "Segoe UI", 10F, FontStyle.Regular);
          }
    
        // =========================================
        // ESTILO BUTTON
        // =========================================
        private void EstilizarBoton(Button boton)
        {
            Color fondo = Color.FromArgb(48, 90, 165);
            Color hover = Color.FromArgb(35, 75, 145);
            switch (boton.Name)
            {
                case "btBuscarArchivo":
                    fondo = Color.FromArgb(48, 90, 165);
                    hover = Color.FromArgb(35, 75, 145);
                    break;
                case "btLimpiarBusqueda":
                    fondo = Color.FromArgb(100, 116, 139);
                    hover = Color.FromArgb(71, 85, 105);
                    break;
                case "btnDepurarDuplicados":
                    fondo = Color.FromArgb(190, 55, 65);
                    hover = Color.FromArgb(155, 35, 45);
                    break;
            }
            boton.FlatStyle = FlatStyle.Flat;
            boton.UseVisualStyleBackColor = false;
            boton.BackColor = fondo;
            boton.ForeColor = Color.White;
            boton.FlatAppearance.BorderSize = 0;
            boton.FlatAppearance.MouseOverBackColor = hover;
            boton.FlatAppearance.MouseDownBackColor =
                Color.FromArgb(30, 58, 95);
            boton.Font = new Font(
                "Segoe UI", 9.5F, FontStyle.Bold);
            boton.Cursor = Cursors.Hand;
            boton.TextAlign = ContentAlignment.MiddleCenter;
        }
   */


        private void FrmArchivoHistorico_Load(object sender, EventArgs e)
        {
            // CONFIGURAR FECHAS
            dtpFechaInicio.Format = DateTimePickerFormat.Custom;
            dtpFechaInicio.CustomFormat = "dd/MM/yyyy";
            dtpFechaFin.Format = DateTimePickerFormat.Custom;
            dtpFechaFin.CustomFormat = "dd/MM/yyyy";
            dtpFechaInicio.ShowCheckBox = true;
            dtpFechaFin.ShowCheckBox = true;
            dtpFechaInicio.Value =
                new DateTime(DateTime.Today.Year, 1, 1);
            dtpFechaFin.Value = DateTime.Today;
            dtpFechaInicio.Checked = false;
            dtpFechaFin.Checked = false;         
         // ConfigurarEstiloControles();
         // CARGAR ARCHIVOS Y DAR FORMATO AL GRID
            InicializarGrid();
        }

        private void DataGridArchivoHistorico_CellFormatting(
            object sender,
            DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;
            var grid = DataGridArchivoHistorico;
            string columna = grid.Columns[e.ColumnIndex].Name;
            if (columna == "CantidadArchivos" &&
                e.Value != null &&
                int.TryParse(e.Value.ToString(), out int cantidad))
            {
                if (cantidad > 1)
                {                   
                    e.CellStyle.BackColor =
                        Color.FromArgb(255, 242, 214);
                    e.CellStyle.ForeColor =
                        Color.FromArgb(146, 64, 14);
                }
                else
                {                  
                    e.CellStyle.BackColor =
                        Color.FromArgb(229, 244, 236);
                    e.CellStyle.ForeColor =
                        Color.FromArgb(22, 101, 52);
                }
            }
        }

        private void InicializarGrid(
            string buscar = "",
            DateTime? fechaInicio = null,
            DateTime? fechaFin = null)
        {        
            try
            {               
                if (_context == null)
                {
                    MessageBox.Show("El contexto de base de datos es NULL.");
                    return;
                }  
                if (DataGridArchivoHistorico == null)
                {
                    MessageBox.Show("El DataGridArchivoHistorico es NULL.");
                    return;
                }               
                if (_context == null)
                    return;
                DataGridArchivoHistorico.AutoGenerateColumns = true;
                DataGridArchivoHistorico.ReadOnly = true;
                DataGridArchivoHistorico.AllowUserToAddRows = false;
                DataGridArchivoHistorico.MultiSelect = false;
                DataGridArchivoHistorico.SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect;                           
                bool esUsuarioGlobal = _service.EsUsuarioGlobal();     
                //  CONSULTAR ARCHIVOHISTORICO              
                var query =
                    from archivo in _context.ArchivoHistorico.AsNoTracking()                      
                    where archivo.Borrado == 0
                    // CONSULTAR OFICIO1
                    join oficio in _context.Oficio1.AsNoTracking()
                        on archivo.OficioId equals oficio.OficioId
                    // CONSULTAR REMITENTE
                    join remi in _context.Remitente.AsNoTracking()
                        on oficio.RemitenteId equals remi.RemitenteId
                        into remitentes
                    from remi in remitentes.DefaultIfEmpty()
                    select new
                    {                       
                        archivo.ArchivoId,
                        archivo.OficioId,                      
                        NoOficio = oficio.OficioNoOficio,
                        Anio = oficio.OficioAnio,
                        Asunto = oficio.OficioAsunto,
                        Remitente = remi != null
                            ? remi.RemitenteNombre
                            : "Sin remitente",                        
                        Fecha = archivo.ArchivoFecha
                    };
               
                if (!esUsuarioGlobal)
                {
                    string unidad =
                        _service.ObtenerUnidadOrganizativa();
                    query = query.Where(x =>
                        _context.Ticket.Any(t =>
                            t.id_of == x.OficioId &&
                            _context.Oficinas.Any(o =>
                                o.OficinasId == t.OficinasId &&
                                o.UnidadOrganizativa == unidad
                            )
                        )
                    );
                }
                             
                if (fechaInicio.HasValue)
                {
                    DateTime desde = fechaInicio.Value.Date;
                    query = query.Where(x =>
                        x.Fecha >= desde);
                }                               

                if (fechaFin.HasValue)
                {
                    DateTime hasta =
                        fechaFin.Value.Date.AddDays(1);
                    query = query.Where(x =>
                        x.Fecha < hasta);
                }

                var registros = query
                .OrderByDescending(x => x.Fecha)
                .ThenByDescending(x => x.ArchivoId)
                .Take(100)
                .ToList();

                if (!string.IsNullOrWhiteSpace(buscar))
                {
                    registros = registros
                        .Where(x =>
                            ContieneTexto(x.NoOficio, buscar) ||
                            ContieneTexto(x.Anio, buscar) ||
                            ContieneTexto(x.Asunto, buscar) ||
                            ContieneTexto(x.Remitente, buscar)
                        )
                        .ToList();
                }            

                var resultado = registros
                    .GroupBy(x => x.OficioId)
                    .Select(grupo =>
                    {                       
                        var principal = grupo
                            .OrderByDescending(x => x.Fecha)
                            .ThenByDescending(x => x.ArchivoId)                          
                            .First();
                        return new
                        {
                            principal.OficioId,
                            principal.ArchivoId,
                            principal.NoOficio,
                            principal.Anio,
                            principal.Asunto,
                            principal.Remitente,
                            principal.Fecha,                          
                        };
                    })

                    .OrderByDescending(x => x.Fecha)
                    .ToList();            
                DataGridArchivoHistorico.DataSource = null;
                DataGridArchivoHistorico.DataSource = resultado;             
                DataGridArchivoHistorico.Columns["OficioId"].Visible = false;
                DataGridArchivoHistorico.Columns["ArchivoId"].Visible = false;
                DataGridArchivoHistorico.Columns["NoOficio"].HeaderText =
                    "Número de oficio";
                DataGridArchivoHistorico.Columns["Anio"].HeaderText =
                    "Año";
                DataGridArchivoHistorico.Columns["Asunto"].HeaderText =
                    "Asunto";
                DataGridArchivoHistorico.Columns["Remitente"].HeaderText =
                    "Remitente";
                DataGridArchivoHistorico.Columns["Fecha"].HeaderText =
                    "Fecha del archivo";
                DataGridArchivoHistorico.Columns["Fecha"]
                    .DefaultCellStyle.Format = "dd/MM/yyyy";
                //DataGridArchivoHistorico.Columns["CantidadArchivos"].HeaderText =
                //    "PDF activos";            
                if (!DataGridArchivoHistorico.Columns.Contains("VerPDF"))
                {
                    var btnVer = new DataGridViewButtonColumn
                    {
                        Name = "VerPDF",
                        HeaderText = "Documento",
                        Text = "Ver PDF",
                        UseColumnTextForButtonValue = true
                    };
                    DataGridArchivoHistorico.Columns.Add(btnVer);
                }

                if (!DataGridArchivoHistorico.Columns.Contains("Depurar"))
                {
                    var btnDepurar = new DataGridViewButtonColumn
                    {
                        Name = "Depurar",
                        HeaderText = "Depuración",
                        Text = "Depurar",
                        UseColumnTextForButtonValue = true
                    };
                    DataGridArchivoHistorico.Columns.Add(btnDepurar);
                }             
                DataGridArchivoHistorico.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;
                DataGridArchivoHistorico.Columns["VerPDF"].AutoSizeMode =
                    DataGridViewAutoSizeColumnMode.DisplayedCells;
                DataGridArchivoHistorico.Columns["Depurar"].AutoSizeMode =
                    DataGridViewAutoSizeColumnMode.DisplayedCells;          
                DataGridArchivoHistorico.CellContentClick -=
                    DataGridArchivoHistorico_CellContentClick;
                DataGridArchivoHistorico.CellContentClick +=
                    DataGridArchivoHistorico_CellContentClick;              
                DataGridArchivoHistorico.CellFormatting -=
                    DataGridArchivoHistorico_CellFormatting;
                DataGridArchivoHistorico.CellFormatting +=
                    DataGridArchivoHistorico_CellFormatting;
                ConfigurarEstiloGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"MENSAJE:\n{ex.Message}\n\n" +
                    $"ORIGEN:\n{ex.Source}\n\n" +
                    $"DETALLE:\n{ex.StackTrace}\n\n" +
                    $"ERROR INTERNO:\n{ex.InnerException?.Message}",
                    "Error al buscar archivos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            
        }


        private bool ContieneTexto(object valor, string buscar)
        {
            string texto = Convert.ToString(valor) ?? "";
            return texto.IndexOf(
                buscar,
                StringComparison.CurrentCultureIgnoreCase
            ) >= 0;
        }

        private void DepurarArchivo(int archivoId)
        {
            try
            {
                var respuesta = MessageBox.Show(
                    "¿Desea depurar este archivo histórico?\n\n" +
                    "El registro se marcará como borrado, " +
                    "pero permanecerá en la base de datos.",
                    "Confirmar depuración",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );
                if (respuesta != DialogResult.Yes)
                    return;
                var archivo = _context.ArchivoHistorico
                    .FirstOrDefault(x =>
                        x.ArchivoId == archivoId &&
                        x.Borrado == 0);

                if (archivo == null)
                {
                    MessageBox.Show(
                        "El archivo no existe o ya fue depurado.",
                        "Aviso",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                    return;
                }              
                archivo.Borrado = 1;
                archivo.BorradoFecha = DateTime.Now;
                _context.SaveChanges();

                MessageBox.Show(
                    "El archivo fue depurado correctamente.",
                    "Operación realizada",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
              
                InicializarGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error al depurar: {ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
   
        private void btBuscarArchivo_Click(object sender, EventArgs e)
        {
            string buscar = txtbuscar.Text.Trim();
            DateTime? fechaInicio = dtpFechaInicio.Checked
                ? dtpFechaInicio.Value.Date
                : null;
            DateTime? fechaFin = dtpFechaFin.Checked
                ? dtpFechaFin.Value.Date
                : null;         
            if (fechaInicio.HasValue &&
                fechaFin.HasValue &&
                fechaInicio.Value > fechaFin.Value)
            {
                MessageBox.Show(
                    "La fecha inicial no puede ser mayor que la fecha final.",
                    "Validación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                dtpFechaInicio.Focus();
                return;
            }
            InicializarGrid(buscar, fechaInicio, fechaFin);
        }

        private void txtBuscarArchivo_KeyDown(
        object sender,
        KeyEventArgs e)
        {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;

                    btBuscarArchivo.PerformClick();
                }
        }     
        private void VerArchivoPDF(int archivoId)
        {
            try
            {                
                var historico = _context.ArchivoHistorico
                    .AsNoTracking()
                    .FirstOrDefault(x =>
                        x.ArchivoId == archivoId &&
                        x.Borrado == 0);
                if (historico == null)
                {
                    MessageBox.Show(
                        "El archivo no existe en el histórico o fue depurado.",
                        "Aviso",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }  
                if (historico == null ||
                    historico.ArchivoArchivo == null ||
                    historico.ArchivoArchivo.Length == 0)
                {
                    MessageBox.Show(
                        "El documento PDF no existe o está vacío.",
                        "Aviso",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }                             
                string rutaCarpeta = Path.Combine(
                    Path.GetTempPath(),
                    "DTIOficios"
                );
                Directory.CreateDirectory(rutaCarpeta);           
                LimpiarCarpetaTemporal(
                    rutaCarpeta,
                    diasAntiguedad: 1
                );            
                string nombreArchivo =
                    $"Oficio_{historico.ArchivoNombre}_{Guid.NewGuid():N}.pdf";
                string rutaTemporal = Path.Combine(
                    rutaCarpeta,
                    nombreArchivo
                );              
                File.WriteAllBytes(
                    rutaTemporal,
                    historico.ArchivoArchivo
                );       
                var psi = new System.Diagnostics.ProcessStartInfo
                {
                    FileName = rutaTemporal,
                    UseShellExecute = true
                };
                System.Diagnostics.Process.Start(psi);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ocurrió un error al abrir el PDF:\n{ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void LimpiarCarpetaTemporal(string rutaCarpeta, int diasAntiguedad)
        {
            try
            {
                var directorio = new DirectoryInfo(rutaCarpeta);
                if (!directorio.Exists) return;
                var fechaLimite = DateTime.Now.AddDays(-diasAntiguedad);
                foreach (var archivo in directorio.GetFiles())
                {
                    if (archivo.CreationTime < fechaLimite)
                    {
                        try
                        {
                            archivo.Delete();
                        }
                        catch
                        {

                        }
                    }
                }
            }
            catch
            {

            }
        }

        private void btLimpiarBusqueda_Click(object sender, EventArgs e)
        {
            txtbuscar.Clear();
            dtpFechaInicio.Checked = false;
            dtpFechaFin.Checked = false;
            dtpFechaInicio.Value =
                new DateTime(DateTime.Today.Year, 1, 1);
            dtpFechaFin.Value = DateTime.Today;
            InicializarGrid();
            txtbuscar.Focus();
        }

        private void DataGridArchivoHistorico_CellContentClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            try
            {
                var fila = DataGridArchivoHistorico.Rows[e.RowIndex];
                if (fila.IsNewRow)
                    return;
                string nombreColumna =
                    DataGridArchivoHistorico.Columns[e.ColumnIndex].Name;
                int archivoId = Convert.ToInt32(
                    fila.Cells["ArchivoId"].Value
                );
                switch (nombreColumna)
                {
                    case "VerPDF":
                        VerArchivoPDF(archivoId);
                        break;
                    case "Depurar":
                        DepurarArchivo(archivoId);
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error: {ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        private void btnDepurarDuplicados_Click(
            object sender,
            EventArgs e)
        {      
            try
            {               
                var archivos = _context.ArchivoHistorico
                    .Where(x => x.Borrado == 0)
                    .ToList();               
                var gruposDuplicados = archivos
                    .GroupBy(x => x.OficioId)
                    .Where(g => g.Count() > 1)
                    .ToList();             
                var archivosDepurar = gruposDuplicados
                    .SelectMany(grupo =>
                        grupo.OrderByDescending(x => x.ArchivoId)
                             .Skip(1))
                    .ToList();
                if (archivosDepurar.Count == 0)
                {
                    MessageBox.Show(
                        "No se encontraron archivos duplicados.",
                        "Información",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                    return;
                }
                var respuesta = MessageBox.Show(
                    $"Oficios con varios archivos: {gruposDuplicados.Count}\n" +
                    $"Archivos que se depurarán: {archivosDepurar.Count}\n\n" +
                    "Se conservará el archivo con mayor ArchivoId " +
                    "de cada oficio.\n\n" +
                    "Los demás se marcarán con Borrado = 1.\n\n" +
                    "¿Desea continuar?",
                    "Confirmar depuración masiva",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );
                if (respuesta != DialogResult.Yes)
                    return;              
                using (var transaccion = _context.Database.BeginTransaction())
                {
                    foreach (var archivo in archivosDepurar)
                    {
                        archivo.Borrado = 1;
                    }
                    _context.SaveChanges();
                    transaccion.Commit();
                }
                MessageBox.Show(
                    $"Se depuraron {archivosDepurar.Count} archivos.\n" +
                    "Se conservó un archivo activo por oficio.",
                    "Depuración completada",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                InicializarGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error durante la depuración:\n{ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }


}
