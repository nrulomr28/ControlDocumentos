using Microsoft.EntityFrameworkCore;
using OficiosTI.Data;
using OficiosTI.Data.Entities;

using OficiosTI.Services;

using System.Data;

namespace OficiosTI
{
    public partial class FrmTicketDetalle : Form
    {
        private readonly Ticket _ticket;
        private readonly OficiosContext _context;
        private readonly OficioRespuestaService _service;

        // Paleta usada en estilos (misma del header del formulario)
        private static readonly Color ColorPrimario = Color.FromArgb(31, 58, 95);
        private static readonly Color ColorPeligro = Color.FromArgb(170, 50, 40);
        private static readonly Color ColorFilaAlterna = Color.FromArgb(244, 247, 251);

        public FrmTicketDetalle(Ticket ticket, OficiosContext context)
        {
            InitializeComponent();
            _ticket = ticket ?? throw new ArgumentNullException(nameof(ticket));
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _service = new OficioRespuestaService(_context);
            this.Font = new Font("Gotham", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            AplicarEstilos();
            this.Load += FrmTicketDetalle_Load;
        }

        private void FrmTicketDetalle_Load(object sender, EventArgs e)
        {
            CargarDatosTicket();
            CargarHilo();
            CargarComboAnalista();
            CargarTicketsR();
        }

        // =====================================================================
        //  ESTILOS (solo presentación, no toca lógica)
        // =====================================================================

        private void AplicarEstilos()
        {
            EstilizarGrid(dataGridHilo);
            EstilizarGrid(dataGridRelacion);

            EstilizarBoton(btnAsignarTicket, ColorPrimario, Color.White);
            EstilizarBoton(BtnGuardarRespuesta, ColorPrimario, Color.White);
            EstilizarBoton(btnGuardaryCerrar, ColorPeligro, Color.White);
            EstilizarBoton(BtnGenerarOficio, Color.White, ColorPrimario, ColorPrimario);

            var tip = new ToolTip { AutoPopDelay = 6000, InitialDelay = 400 };
            tip.SetToolTip(chkCerrarTicket, "Al guardar la respuesta, el ticket se cierra sin generar oficio de respuesta.");
            tip.SetToolTip(BtnGuardarRespuesta, "Guarda la respuesta en el hilo. Si 'Cerrar sin oficio' está marcado, también cierra el ticket.");
            tip.SetToolTip(btnGuardaryCerrar, "Guarda la respuesta y cierra el ticket (con oficio).");
            tip.SetToolTip(BtnGenerarOficio, "Abre el PDF del oficio de solicitud.");
        }

        private static void EstilizarBoton(Button btn, Color fondo, Color texto, Color? borde = null)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.UseVisualStyleBackColor = false;
            btn.BackColor = fondo;
            btn.ForeColor = texto;
            btn.Font = new Font(btn.Font, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.FlatAppearance.BorderSize = borde.HasValue ? 1 : 0;
            if (borde.HasValue) btn.FlatAppearance.BorderColor = borde.Value;
        }

        private void EstilizarGrid(DataGridView g)
        {
            g.EnableHeadersVisualStyles = false;
            g.BackgroundColor = Color.White;
            g.BorderStyle = BorderStyle.FixedSingle;
            g.RowHeadersVisible = false;
            g.AllowUserToAddRows = false;
            g.AllowUserToDeleteRows = false;
            g.AllowUserToResizeRows = false;
            g.ReadOnly = true;
            g.MultiSelect = false;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            g.GridColor = Color.FromArgb(225, 229, 235);

            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.ColumnHeadersHeight = 30;
            g.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = ColorPrimario,
                ForeColor = Color.White,
                SelectionBackColor = ColorPrimario,
                SelectionForeColor = Color.White,
                Font = new Font(this.Font, FontStyle.Bold),
                Alignment = DataGridViewContentAlignment.MiddleLeft,
                Padding = new Padding(4, 0, 4, 0)
            };

            g.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.White,
                ForeColor = Color.FromArgb(40, 45, 55),
                SelectionBackColor = Color.FromArgb(205, 220, 240),
                SelectionForeColor = Color.Black,
                WrapMode = DataGridViewTriState.True,
                Padding = new Padding(4, 3, 4, 3)
            };
            g.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = ColorFilaAlterna };
            g.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
        }

        private static void ConfigurarColumna(DataGridView g, string nombre, string encabezado, float peso, string formato = null)
        {
            if (!g.Columns.Contains(nombre)) return;
            var col = g.Columns[nombre];
            col.HeaderText = encabezado;
            col.FillWeight = peso;
            if (formato != null) col.DefaultCellStyle.Format = formato;
        }

        // =====================================================================
        //  CARGA DE DATOS
        // =====================================================================

        private void CargarDatosTicket()      /// MOSTRAR LOS DATOS DEL TICKET EN PANTALLA 
        {
            lblTicketId.Text = $"Ticket #{_ticket.TicketId}";
            txtPersona.Text = _ticket.TicketPersona;
            txtAsunto.Text = _ticket.TicketAsunto;       // número de oficio
            txtMensaje.Text = _ticket.TicketMensaje;     // asunto
            txtExtension.Text = _ticket.TicketExt?.ToString() ?? "";
            txtPrioridad.Text = _ticket.TicketPrioridad;
        }

        private void CargarComboAnalista()    /// COMBO PARA ANALISTAS POR OFICINA 
        {
            try
            {
                int miOficinaId = _service.ObtenerUnidadOrgId(_service.ObtenerUnidadOrganizativa());
                string usuariodominio = _service.ObtenerDominioYUsuario();
                int idusuario = _context.Usuarios
                                        .Where(y => y.UsuarioDominio == usuariodominio)  /// USUARIO QUE CAPTURA EL TICKET 
                                        .Select(y => y.UsuarioAnterior)
                                        .FirstOrDefault();
                var status = _context.Usuarios
                    .Where(x => x.IdOficina == miOficinaId && x.Activo == 1 && x.UsuarioAnterior != idusuario)
                    .ToList();
                cmbAnalistas.DisplayMember = "NombreCompleto";
                cmbAnalistas.ValueMember = "UsuarioAnterior";
                cmbAnalistas.DataSource = status;
                cmbAnalistas.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar los analistas: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarHilo()   //// GRID DEL HILO DEL TICKET 
        {
            try
            {
                var hilo = (from h in _context.HiloTicket
                            where h.TicketId == _ticket.TicketId
                            join u in _context.Usuarios on h.UsuarioId equals u.UsuarioAnterior into usuarios
                            from usr in usuarios.DefaultIfEmpty()
                            orderby h.HiloTicketFecha
                            select new
                            {
                                Fecha = h.HiloTicketFecha,
                                Accion = h.HiloTicketAccion,
                                Mensaje = h.HiloTicketMensaje,
                                Usuario = usr != null ? (usr.Nombre + " " + usr.Paterno + " " + usr.Materno).Trim() : "--"
                            }).ToList();
                dataGridHilo.DataSource = hilo;
                dataGridHilo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                ConfigurarColumna(dataGridHilo, "Fecha", "Fecha", 20, "dd/MM/yyyy HH:mm");
                ConfigurarColumna(dataGridHilo, "Accion", "Acción", 14);
                ConfigurarColumna(dataGridHilo, "Mensaje", "Mensaje", 46);
                ConfigurarColumna(dataGridHilo, "Usuario", "Usuario", 20);
                dataGridHilo.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar el historial del ticket: {ex.Message}", "Error de Base de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarTicketsR()   /// TICKETS RELACIONADOS POR EL NÚMERO DE OFICIO CAPTURADO 
        {
            try
            {
                if (_ticket?.id_of == null || _ticket.id_of == 0)
                {
                    dataGridRelacion.DataSource = null;
                    return;
                }

                string origenTicket = _context.HiloTicket
                    .Where(h => h.TicketId == _ticket.TicketId &&
                               (h.HiloTicketAccion == "CREADO" || h.HiloTicketAccion == "CREADO*"))
                    .Select(h => h.HiloTicketAccion)
                    .FirstOrDefault();

                var ticketsRelacionados = (from t in _context.Ticket
                                           join o in _context.Oficinas on t.OficinasId equals o.OficinasId
                                           join s in _context.Cat_TicketStatus on t.Cat_TicketStatusId equals s.Cat_TicketStatusId
                                           join x in _context.OficioRespuesta on t.TicketId equals x.TicketId into respuestas
                                           from r in respuestas.DefaultIfEmpty()
                                           where t.id_of == _ticket.id_of
                                                 && t.TicketId != _ticket.TicketId
                                                 && _context.HiloTicket.Any(h => h.TicketId == t.TicketId && h.HiloTicketAccion == origenTicket)
                                           orderby t.TicketId
                                           select new
                                           {
                                               Ticket = t.TicketId,
                                               Oficina = o.OficinasNombre,
                                               Estado = s.Cat_TicketStatusStatus,
                                               Oficio = r != null ? r.NumeroOficio : "SIN OFICIO",
                                           }).ToList();

                dataGridRelacion.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dataGridRelacion.DataSource = ticketsRelacionados;

                ConfigurarColumna(dataGridRelacion, "Ticket", "Ticket", 12);
                ConfigurarColumna(dataGridRelacion, "Oficina", "Oficina", 38);
                ConfigurarColumna(dataGridRelacion, "Estado", "Estado", 22);
                ConfigurarColumna(dataGridRelacion, "Oficio", "Oficio", 28);
                dataGridRelacion.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar los tickets relacionados: {ex.Message}", "Error de Base de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =====================================================================
        //  ASIGNACIÓN
        // =====================================================================

        private void btnAsignarTicket_Click(object sender, EventArgs e)  /// ASIGNACION DE TICKETS 
        {
            if (_ticket.Cat_TicketStatusId == 3)
            {
                MessageBox.Show("Este ticket ya se encuentra cerrado. No se puede asignar.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int? idanalista = null;
            if (cmbAnalistas.SelectedValue != null && int.TryParse(cmbAnalistas.SelectedValue.ToString(), out int idParsed))
            {
                idanalista = idParsed;
            }
            if (idanalista == null)
            {
                MessageBox.Show("Por favor, selecciona un analista.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtInstruccion.Text))
            {
                MessageBox.Show("Por favor, agregue una indicación.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var hilo = new HiloTicket
            {
                TicketId = _ticket.TicketId,
                HiloTicketFecha = DateTime.Now,
                HiloTicketAccion = "ASIGNADO",
                HiloTicketMensaje = txtInstruccion.Text.Trim().ToUpper(),
                UsuarioId = idanalista
            };

            btnAsignarTicket.Enabled = false;   // evita doble clic
            try
            {
                _context.HiloTicket.Add(hilo);
                _ticket.TicketUUsuario = idanalista.Value;   /// asignar al analista
                _ticket.Cat_TicketStatusId = 2;              //// cambiar el estado del ticket a en proceso   
                _context.Ticket.Update(_ticket);
                _context.SaveChanges();
                txtInstruccion.Clear();
                cmbAnalistas.SelectedIndex = -1;
                CargarHilo();

                MessageBox.Show("Ticket asignado correctamente.", "Proceso Completado", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                RevertirCambios(hilo);
                MessageBox.Show($"Ocurrió un error al asignar el ticket: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnAsignarTicket.Enabled = true;
            }
        }

        // =====================================================================
        //  OFICIO PDF
        // =====================================================================

        private void BtnGenerarOficio_Click(object sender, EventArgs e)   ///  BOTON PARA VER EL OFICIO DE INGRESO PDF
        {
            try
            {
                // Sin oficio asociado no se busca: evitaría traer un archivo con OficioId nulo.
                if (_ticket.id_of == null || _ticket.id_of == 0)
                {
                    MessageBox.Show("Este ticket no tiene un oficio asociado.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var archivoBd = _context.Archivo.FirstOrDefault(p => p.OficioId == _ticket.id_of);
                if (archivoBd == null || archivoBd.ArchivoArchivo == null || archivoBd.ArchivoArchivo.Length == 0)
                {
                    MessageBox.Show("El documento no existe o está dañado.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                string rutaCarpeta = Path.Combine(Path.GetTempPath(), "DTIOficios");
                if (!Directory.Exists(rutaCarpeta))
                {
                    Directory.CreateDirectory(rutaCarpeta);
                }
                else
                {
                    LimpiarCarpetaTemporal(rutaCarpeta);
                }
                string nombreArchivo = $"Oficio_{archivoBd.ArchivoId}.pdf";
                string rutaTemporal = Path.Combine(rutaCarpeta, nombreArchivo);
                File.WriteAllBytes(rutaTemporal, archivoBd.ArchivoArchivo);
                var psi = new System.Diagnostics.ProcessStartInfo
                {
                    FileName = rutaTemporal,
                    UseShellExecute = true
                };
                System.Diagnostics.Process.Start(psi);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocurrió un error al abrir el PDF: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void LimpiarCarpetaTemporal(string rutaCarpeta)
        {
            try
            {
                var directorio = new DirectoryInfo(rutaCarpeta);
                if (!directorio.Exists) return;
                foreach (var archivo in directorio.GetFiles())
                {
                    try
                    {
                        archivo.Delete();
                    }
                    catch
                    {
                        // Archivo en uso (PDF aún abierto en el visor): se ignora en silencio.
                        // Antes mostraba un MessageBox por cada archivo, incluso al cerrar el formulario.
                    }
                }
            }
            catch
            {
                // La limpieza es de cortesía; nunca debe interrumpir al usuario.
            }
        }

        // =====================================================================
        //  RESPUESTA / CIERRE
        // =====================================================================

        private void BtnGuardarRespuesta_Click(object sender, EventArgs e)    /// SE UTILIZA SOLO UN PROCESO PARA GENERAR LA RESPUESTA DE TICKET CON O SIN OFICIO 
        {
            bool cerrarYsinOficio = chkCerrarTicket.Checked;
            ProcesarRespuesta(cerrarTicket: cerrarYsinOficio, esSinOficio: cerrarYsinOficio);
        }

        private void btnGuardaryCerrar_Click(object sender, EventArgs e)    /// SE PUEDE CERRAR CON OFICIO O SIN OFICIO 
        {
            ProcesarRespuesta(cerrarTicket: true, esSinOficio: false);
        }

        private void ProcesarRespuesta(bool cerrarTicket, bool esSinOficio)   /// SE UTILIZA SOLO UN BOTON PARA GENERAR LA RESPUESTA DE TICKET CON O SIN OFICIO 
        {
            if (_ticket.Cat_TicketStatusId == 3)
            {
                MessageBox.Show("Este ticket ya se encuentra cerrado. No se pueden agregar más respuestas.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtRespuesta.Text))
            {
                MessageBox.Show("Por favor, escribe una respuesta.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // El cierre es irreversible: se pide confirmación.
            if (cerrarTicket)
            {
                string detalle = esSinOficio ? " SIN oficio de respuesta" : "";
                var confirma = MessageBox.Show(
                    $"Se guardará la respuesta y se cerrará el ticket #{_ticket.TicketId}{detalle}.\nNo podrás agregar más respuestas.\n\n¿Deseas continuar?",
                    "Confirmar cierre", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
                if (confirma != DialogResult.Yes) return;
            }

            this.Enabled = false;

            HiloTicket hilo = null;
            Ticket_SinOficio sinOficio = null;

            try
            {
                string usuariodominio = _service.ObtenerDominioYUsuario();
                int idanalista = _context.Usuarios
                    .Where(y => y.UsuarioDominio == usuariodominio)
                    .Select(y => y.UsuarioAnterior)
                    .FirstOrDefault();

                // FirstOrDefault devuelve 0 si el usuario de dominio no existe en la tabla.
                if (idanalista == 0)
                {
                    MessageBox.Show("No se pudo identificar tu usuario en el sistema. La respuesta no fue guardada.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                hilo = new HiloTicket
                {
                    TicketId = _ticket.TicketId,
                    HiloTicketFecha = DateTime.Now,
                    HiloTicketAccion = cerrarTicket ? "CERRADO" : "RESPUESTA",
                    HiloTicketMensaje = txtRespuesta.Text.Trim().ToUpper(),
                    UsuarioId = idanalista
                };

                _context.HiloTicket.Add(hilo);
                if (cerrarTicket)
                {
                    if (esSinOficio)
                    {
                        sinOficio = new Ticket_SinOficio
                        {
                            TicketId = _ticket.TicketId,
                            Cat_TicketStatusId = 3,
                            Cat_TicketStatusStatus = "CERRADO - SIN OFICIO",
                            Fecha = DateTime.Now,
                        };
                        _context.Add(sinOficio);
                    }

                    _ticket.Cat_TicketStatusId = 3;
                    _context.Ticket.Update(_ticket);
                }

                _context.SaveChanges();
                if (cerrarTicket)
                {
                    MessageBox.Show("Respuesta guardada y ticket cerrado correctamente.", "Proceso Completado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                else
                {
                    txtRespuesta.Clear();
                    chkCerrarTicket.Checked = false;
                    CargarHilo();
                    MessageBox.Show("Respuesta guardada.", "Proceso Completado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                // Si falló el guardado, el ticket no debe quedar "cerrado" en memoria.
                RevertirCambios(hilo, sinOficio);
                MessageBox.Show($"Ocurrió un error al guardar la respuesta: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Enabled = true;
            }
        }

        /// <summary>
        /// Si SaveChanges falla, descarta las entidades nuevas y recarga el ticket desde BD
        /// para que el estado en memoria (p. ej. Cat_TicketStatusId) no quede desfasado.
        /// </summary>
        private void RevertirCambios(params object[] entidadesNuevas)
        {
            try
            {
                foreach (var entidad in entidadesNuevas)
                {
                    if (entidad == null) continue;
                    var entry = _context.Entry(entidad);
                    if (entry.State == EntityState.Added)
                        entry.State = EntityState.Detached;
                }
                _context.Entry(_ticket).Reload();
            }
            catch
            {
                // Si ni siquiera se puede recargar (BD caída), no se agrega otro mensaje de error.
            }
        }

        private void FrmTicketDetalle_FormClosing(object sender, FormClosingEventArgs e)
        {
            LimpiarCarpetaTemporal(Path.Combine(Path.GetTempPath(), "DTIOficios"));
        }
    }
}
