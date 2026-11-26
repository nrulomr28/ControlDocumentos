using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic.ApplicationServices;
using OficiosTI.Data;
using OficiosTI.Data.Entities;
using OficiosTI.Documents;
using OficiosTI.Services;
using QuestPDF.Fluent;
using System;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace OficiosTI
{
    public partial class FrmTicketDetalle : Form
    {
        private readonly Ticket _ticket;
        private readonly OficiosContext _context;
        private readonly OficioRespuestaService _service;
        public FrmTicketDetalle(Ticket ticket, OficiosContext context)
        {
            InitializeComponent();
            _ticket = ticket;
            _context = context;
            _service = new OficioRespuestaService(_context);
            this.Font = new Font("Gotham", 10F, FontStyle.Regular, GraphicsUnit.Point);
            this.Load += FrmTicketDetalle_Load;
        }
        private void FrmTicketDetalle_Load(object sender, EventArgs e)
        {
            string usuarioDominioLogueado = _service.ObtenerDominioYUsuario();
            CargarDatosTicket();
            CargarHilo();
            CargarComboAnalista();
            CargarTicketsR();
            CargarAsignarOficinas();
            //// BOTONES OCULTOS MOMENTANEAMENTE *****
            btnAsignarTicketOf.Visible = false;
            btnAsignarTicket.Visible = false;
            BtnGuardarRespuesta.Visible = false;
            //// BOTONES OCULTOS MOMENTANEAMENTE ******

            /// MOSTRAR EL COMBO DE SUPLENTE SOLO AL JEFE O AL SUPLENTE 
            var usuarioActual = _context.Usuarios
                               .Where(y => y.UsuarioDominio == usuarioDominioLogueado)
                               .Select(y => new
                               {
                                   y.Jefe,
                                   y.SuplenteJefe
                               })
                               .FirstOrDefault();
            bool esJefe = false;
            if (usuarioActual != null)
            {   //  JEFE SI:  titular (1)  o suplente
                if (esJefe = (usuarioActual.Jefe == 1) || (usuarioActual.SuplenteJefe == 1))
                {
                    // btnAsignarTicket.Visible = true;
                    CmbAsignarOficina.Visible = true;
                    lblAsignarOficina.Visible = true;
                }
                else
                {
                    // btnAsignarTicket.Visible = false;
                    CmbAsignarOficina.Visible = false;
                    lblAsignarOficina.Visible = false;
                }
            }

        }
        private void CargarDatosTicket()      /// MOSTRAR LOS DATOS DEL TICKET EN PANTALLA 
        {
            var ticket = _ticket.TicketId;
            var Oficina = (from t in _context.Ticket
                           where t.TicketId == ticket
                           join o in _context.Oficinas on t.OficinasId equals o.OficinasId into oficinaAgrupada
                           from o in oficinaAgrupada.DefaultIfEmpty()
                           select new
                           {
                               NombreOficina = o != null ? o.OficinasNombre : "Sin Oficina",

                           }).FirstOrDefault();
            lblTicketId.Text = $"Ticket # {_ticket.TicketId}";
            txtPersona.Text = _ticket.TicketPersona;
            txtAsunto.Text = _ticket.TicketMensaje;
            txtMensaje.Text = _ticket.TicketAsunto;
            txtExtension.Text = _ticket.TicketExt?.ToString() ?? "";
            txtPrioridad.Text = _ticket.TicketPrioridad;
            lblOficina.Text = $"Oficina - {Oficina.NombreOficina}";
        }

        /* private void CargarComboAnalista()    /// COMBO PARA ANALISTAS POR OFICINA 
           {
               try
               {
                   int miOficinaId = _service.ObtenerUnidadOrgId(_service.ObtenerUnidadOrganizativa());
                   string usuariodominio = _service.ObtenerDominioYUsuario();
                   int idusuario = _context.Usuarios
                                                           .Where(y => y.UsuarioDominio == usuariodominio)  
                                                           .Select(y => y.UsuarioAnterior)                 //// SE OCUPA EL CAMPO USUARIOANTERIOR 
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
        */
        private void CargarComboAnalista()
        {
            try
            {
                int miOficinaId = _service.ObtenerUnidadOrgId(_service.ObtenerUnidadOrganizativa());
                string usuariodominio = _service.ObtenerDominioYUsuario();
                bool UsuarioGlobal = _service.EsUsuarioGlobal();
                List<Usuarios> status = null;
                if (UsuarioGlobal)
                {
                    status = _context.Usuarios
                        .Where(x => x.Activo == 1)
                        .OrderBy(x => x.IdOficina)
                        .ToList();
                }
                else
                {
                    int idusuario = _context.Usuarios
                        .Where(y => y.UsuarioDominio == usuariodominio)
                        .Select(y => y.UsuarioAnterior)
                        .FirstOrDefault();
                    status = _context.Usuarios
                        .Where(x => x.IdOficina == miOficinaId && x.Activo == 1 && x.UsuarioAnterior != idusuario)
                        .ToList();
                }
                if (status == null || status.Count == 0)
                {
                    cmbAnalistas.DataSource = null;
                    MessageBox.Show("No se encontraron analistas activos para esta oficina.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    cmbAnalistas.DisplayMember = "NombreCompleto";
                    cmbAnalistas.ValueMember = "UsuarioAnterior";
                    cmbAnalistas.DataSource = status;
                    cmbAnalistas.SelectedIndex = -1; // Deja el combo en blanco sin seleccionar el primero
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar los analistas: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarAsignarOficinas()
        {
            try
            {
                int? idOficinaUsuario = _service.ObtenerUnidadOrgId(_service.ObtenerUnidadOrganizativa());
                var oficinasDisponibles = _context.Oficinas
                    .Where(x => x.OficinasId != idOficinaUsuario && x.OficinasId < 7)
                    .Select(x => new
                    {
                        x.OficinasId,
                        x.OficinasNombre
                    })
                    .ToList();
                CmbAsignarOficina.DisplayMember = "OficinasNombre";
                CmbAsignarOficina.ValueMember = "OficinasId";
                CmbAsignarOficina.DataSource = oficinasDisponibles;
                CmbAsignarOficina.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar la lista de oficinas: {ex.Message}",
                                "Error de Carga",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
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
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar el historial del ticket: {ex.Message}", "Error de Base de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void CargarTicketsR()   /// TICKETS RELACIONADOS POR EL NUMERO DE OFICIO CAPTURADO 
        {
            try
            {
                if (_ticket?.id_of == null || _ticket.id_of == 0)
                {
                    dataGridRelacion.DataSource = null;
                    return;
                }
                string origenTicket = _context.HiloTicket
                    .Where(h => h.TicketId == _ticket.TicketId // &&
                                                               //       (h.HiloTicketAccion == "CREADO" || h.HiloTicketAccion == "CREADO*")
                               )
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
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar los tickets relacionados: {ex.Message}", "Error de Base de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        /*  private void CargarTicketsR()
            {
                try
                {
                    if (_ticket?.id_of == null || _ticket.id_of == 0)
                    {
                        dataGridRelacion.DataSource = null;
                        return;
                    }

                    var ticketsRelacionados = (from t in _context.Ticket
                                               join o in _context.Oficinas on t.OficinasId equals o.OficinasId
                                               join s in _context.Cat_TicketStatus on t.Cat_TicketStatusId equals s.Cat_TicketStatusId
                                               join x in _context.OficioRespuesta on t.TicketId equals x.TicketId into respuestas
                                               from r in respuestas.DefaultIfEmpty()
                                               where t.id_of == _ticket.id_of && t.TicketId != _ticket.TicketId
                                               orderby t.TicketId
                                               select new
                                               {
                                                   Ticket = t.TicketId,
                                               //  Remitente = t.TicketPersona,
                                               //  Asunto = t.TicketMensaje,
                                                   Oficina = o.OficinasNombre,
                                                   Estado = s.Cat_TicketStatusStatus,
                                                   Oficio = r != null ? r.NumeroOficio : "SIN OFICIO",
                                               }).ToList();
                    dataGridRelacion.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    dataGridRelacion.DataSource = ticketsRelacionados;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al cargar los tickets relacionados: {ex.Message}", "Error de Base de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        */

        /*
        private void btnAsignarTicket_Click(object sender, EventArgs e)  /// ASIGNACION DE TICKETS 
        {
            if (_ticket.Cat_TicketStatusId == 3)
            {
                MessageBox.Show("Este ticket ya se encuentra cerrado. No se puede asignar.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            /// validacion del analista 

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
                MessageBox.Show($"Ocurrió un error al asignar el ticket: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        */

        private void BtnGenerarOficio_Click(object sender, EventArgs e)
        {
            try
            {
                var archivoBd = _context.Archivo.FirstOrDefault(p => p.OficioId == _ticket.id_of);
                if (archivoBd == null || archivoBd.ArchivoArchivo == null || archivoBd.ArchivoArchivo.Length == 0)
                {
                    MessageBox.Show("El documento no existe o está vacío.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                string rutaCarpeta = Path.Combine(Path.GetTempPath(), "DTIOficios");
                if (!Directory.Exists(rutaCarpeta))
                {
                    Directory.CreateDirectory(rutaCarpeta);
                }
                else
                {
                    LimpiarCarpetaTemporal(rutaCarpeta, diasAntiguedad: 1);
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



        /*
                private void BtnGenerarOficio_Click(object sender, EventArgs e)    ///  BOTON PARA VER EL OFICIO  DE INGRESO PDF
                {
                    try
                    {
                        var archivoBd = _context.Archivo.FirstOrDefault(p => p.OficioId == _ticket.id_of);
                        if (archivoBd == null || archivoBd.ArchivoArchivo == null || archivoBd.ArchivoArchivo.Length == 0)
                        {
                            MessageBox.Show("El documento no existe o está vacío.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                        string nombreArchivo = $"Oficio_{archivoBd.ArchivoId}.pdf";
                        string rutaTemporal = System.IO.Path.Combine(System.IO.Path.GetTempPath(), nombreArchivo);
                        System.IO.File.WriteAllBytes(rutaTemporal, archivoBd.ArchivoArchivo);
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
        */

        // boton para reasginar oficina 
        /* private void btnAsignarTicketOf_Click(object sender, EventArgs e)
           {
               if (_ticket.Cat_TicketStatusId == 3)
               {
                   MessageBox.Show("Este ticket ya se encuentra cerrado. No se puede asignar.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                   return;
               }
               /// validacion de oficina 
               int? idOficina = null;
               if (CmbAsignarOficina.SelectedValue != null && int.TryParse(CmbAsignarOficina.SelectedValue.ToString(), out int idOfParsed))
               {
                   idOficina = idOfParsed;
               }

               if (idOficina == null)
               {
                   MessageBox.Show("Por favor, selecciona la Oficina.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                   return;
               }

               buscar en usuarios el jefe de la oficina para asignarlo

                       UsuarioJefe = Usuarios.Jefe == 1  and usuarios.IdOficina== idOficina                      


               var hilo = new HiloTicket
               {
                   TicketId = _ticket.TicketId,
                   HiloTicketFecha = DateTime.Now,
                   HiloTicketAccion = "ASIGNADO",
                   HiloTicketMensaje = txtInstruccion.Text.Trim().ToUpper(),
                   UsuarioId = UsuarioJefe
               };
               try
               {
                   _context.HiloTicket.Add(hilo);
                   _ticket.TicketUUsuario = UsuarioJefe;   /// asignar al analista
                   _ticket.Cat_TicketStatusId = 2;              //// cambiar el estado del ticket a en proceso   
                   _ticket.OficinasId = idOficina.Value;
                   _context.Ticket.Update(_ticket);
                   _context.SaveChanges();
                   txtInstruccion.Clear();
                   cmbAnalistas.SelectedIndex = -1;
                   CargarHilo();

                   MessageBox.Show("Ticket asignado correctamente.", "Proceso Completado", MessageBoxButtons.OK, MessageBoxIcon.Information);
               }
               catch (Exception ex)
               {
                   MessageBox.Show($"Ocurrió un error al asignar el ticket: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
               }

           }
        */

        private void btnAsignarTicketOf_Click(object sender, EventArgs e)
        {
            if (_ticket.Cat_TicketStatusId == 3)
            {
                MessageBox.Show("Este ticket ya se encuentra cerrado. No se puede asignar.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtRespuesta.Text))
            {
                MessageBox.Show("Por favor, agregue una indicación.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int? idOficina = null;
            if (CmbAsignarOficina.SelectedValue != null && int.TryParse(CmbAsignarOficina.SelectedValue.ToString(), out int idOfParsed))
            {
                idOficina = idOfParsed;
            }

            if (idOficina == null)
            {
                MessageBox.Show("Por favor, selecciona la Oficina.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            /// validar el jefe de la oficina 
            var jefeOficina = _context.Usuarios
                .FirstOrDefault(u => u.Jefe == 1 && u.IdOficina == idOficina.Value);
            if (jefeOficina == null)
            {
                MessageBox.Show("No se encontró un jefe registrado para la oficina seleccionada.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var hilo = new HiloTicket
            {
                TicketId = _ticket.TicketId,
                HiloTicketFecha = DateTime.Now,
                HiloTicketAccion = "ASIGNADO",
                HiloTicketMensaje = $"REASIGNADO - {txtRespuesta.Text.Trim().ToUpper()}",
                UsuarioId = jefeOficina.UsuarioAnterior   /// usuario anterior 
            };
            try
            {
                _context.HiloTicket.Add(hilo);
                _ticket.TicketUUsuario = jefeOficina.UsuarioAnterior;     /// USUARIO ANTERIOR 
                _ticket.Cat_TicketStatusId = 2;
                _ticket.OficinasId = idOficina.Value;
                _context.Ticket.Update(_ticket);
                _context.SaveChanges();
                txtRespuesta.Clear();
                CmbAsignarOficina.SelectedIndex = -1;
                CargarHilo();

                MessageBox.Show($"Ticket asignado correctamente al jefe - {jefeOficina.NombreCompleto}", "Proceso Completado", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocurrió un error al asignar el ticket: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        ///--------------------------------------------------
        ///
        /// BOTON PARA GUARDAR RESPUESTA 
        ///---------------------------------------------------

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
            if (string.IsNullOrWhiteSpace(txtRespuesta.Text))   /// txtRespuesta.Text
            {
                MessageBox.Show("Por favor, escribe una respuesta.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            this.Enabled = false;
            try
            {
                string usuariodominio = _service.ObtenerDominioYUsuario();
                int idanalista = _context.Usuarios
                    .Where(y => y.UsuarioDominio == usuariodominio)
                    .Select(y => y.UsuarioAnterior)
                    .FirstOrDefault();
                var hilo = new HiloTicket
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
                        var sinOficio = new Ticket_SinOficio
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
                MessageBox.Show($"Ocurrió un error al guardar la respuesta: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Enabled = true;
            }
        }

        private void btnProcesarTicket_Click(object sender, EventArgs e)
        {
            if (_ticket == null)
            {
                MessageBox.Show("No hay un ticket seleccionado.",
                    "Atención", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }
            if (_ticket.Cat_TicketStatusId == 3)
            {
                MessageBox.Show(
                    "Este ticket ya se encuentra cerrado. No se pueden realizar operaciones.",
                    "Atención", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtRespuesta.Text))
            {
                MessageBox.Show("Por favor, escriba una respuesta o indicación.",
                    "Atención", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtRespuesta.Focus();
                return;
            }
            int idAnalista;
            int idOficina;
            int? analistaSeleccionado =
                cmbAnalistas.SelectedIndex >= 0 &&
                cmbAnalistas.SelectedValue != null &&
                int.TryParse(cmbAnalistas.SelectedValue.ToString(), out idAnalista)
                    ? idAnalista
                    : (int?)null;
            int? oficinaSeleccionada =
                CmbAsignarOficina.SelectedIndex >= 0 &&
                CmbAsignarOficina.SelectedValue != null &&
                int.TryParse(CmbAsignarOficina.SelectedValue.ToString(), out idOficina)
                    ? idOficina
                    : (int?)null;
            // VALIDAR QUE NO SE SELECCIONEN AMBOS
            if (analistaSeleccionado.HasValue &&
                oficinaSeleccionada.HasValue)
            {
                MessageBox.Show(
                    "Seleccione solamente un Analista o una Oficina.",
                    "Atención", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                cmbAnalistas.SelectedIndex = -1;
                CmbAsignarOficina.SelectedIndex = -1;
                return;
            }
            // ASIGNAR O REASIGNAR
            if (analistaSeleccionado.HasValue ||
                oficinaSeleccionada.HasValue)
            {
                if (chkCerrarTicket.Checked)
                {
                    MessageBox.Show(
                        "No puede cerrar y reasignar el ticket al mismo tiempo.",
                        "Atención", MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                AsignarTicket(
                    analistaSeleccionado,
                    oficinaSeleccionada);
                return;
            }
            // RESPONDER O CERRAR SIN OFICIO
            bool cerrarTicket = chkCerrarTicket.Checked;
            ProcesarRespuesta(
                cerrarTicket: cerrarTicket,
                esSinOficio: cerrarTicket);
        }

        private void AsignarTicket(int? idAnalista, int? idOficina)
        {   
            int usuarioDestinoId;
            string nombreUsuarioDestino;
            string mensajeHilo;
            if (idOficina.HasValue)
            {
                var jefeOficina = (
                    from u in _context.Usuarios
                    where u.Jefe == 1 &&
                          u.IdOficina == idOficina.Value
                    join o in _context.Oficinas
                        on u.IdOficina equals o.OficinasId
                        into oficinaAgrupada
                    from o in oficinaAgrupada.DefaultIfEmpty()
                    select new
                    {
                        u.UsuarioAnterior,
                        u.NombreCompleto,
                        NombreOficina = o != null
                            ? o.OficinasNombre
                            : "Sin Oficina"
                    }).FirstOrDefault();
                if (jefeOficina == null)
                {
                    MessageBox.Show(
                        "No se encontró un jefe registrado para la oficina seleccionada.",
                        "Atención", MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }
                usuarioDestinoId = jefeOficina.UsuarioAnterior;
                mensajeHilo =
                    $"REASIGNADO - {txtRespuesta.Text.Trim().ToUpper()}";
                nombreUsuarioDestino =
                    $"a la oficina de - {jefeOficina.NombreOficina}";
            }
            else if (idAnalista.HasValue)
            {
                var usuario = _context.Usuarios
                    .FirstOrDefault(u =>
                        u.UsuarioAnterior == idAnalista.Value);

                if (usuario == null)
                {
                    MessageBox.Show(
                        "No se encontró el analista seleccionado.",
                        "Atención", MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                usuarioDestinoId = usuario.UsuarioAnterior;

                mensajeHilo =
                    txtRespuesta.Text.Trim().ToUpper();

                nombreUsuarioDestino =
                    $"al usuario - {usuario.NombreCompleto}";
            }
            else
            {
                return;
            }
            this.Enabled = false;
            try
            {
                var hilo = new HiloTicket
                {
                    TicketId = _ticket.TicketId,
                    HiloTicketFecha = DateTime.Now,
                    HiloTicketAccion = "ASIGNADO",
                    HiloTicketMensaje = mensajeHilo,
                    UsuarioId = usuarioDestinoId
                };
                _context.HiloTicket.Add(hilo);
                _ticket.TicketUUsuario = usuarioDestinoId;
                _ticket.Cat_TicketStatusId = 2;
                if (idOficina.HasValue)
                {
                    _ticket.OficinasId = idOficina.Value;
                }
                _context.Ticket.Update(_ticket);
                _context.SaveChanges();

                txtRespuesta.Clear();
                cmbAnalistas.SelectedIndex = -1;
                CmbAsignarOficina.SelectedIndex = -1;
                chkCerrarTicket.Checked = false;

                CargarHilo();

                MessageBox.Show(
                    $"Ticket asignado correctamente {nombreUsuarioDestino}",
                    "Proceso Completado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ocurrió un error al asignar el ticket: {ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                this.Enabled = true;
            }
        }
        ///--------------------------------------------------
        ///  BOTON PARA ASIGNAR TICKET A ANALISTA O A OFICINA       
        ///--------------------------------------------------
        ///
        private void btnAsignarTicket_Click(object sender, EventArgs e)
        {
            if (_ticket.Cat_TicketStatusId == 3)
            {
                MessageBox.Show("Este ticket ya se encuentra cerrado. No se puede asignar.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int? idAnalista = null;
            if (cmbAnalistas.SelectedValue != null && int.TryParse(cmbAnalistas.SelectedValue.ToString(), out int idParsedAnalista))
            {
                idAnalista = idParsedAnalista;
            }
            int? idOficina = null;
            if (CmbAsignarOficina.SelectedValue != null && int.TryParse(CmbAsignarOficina.SelectedValue.ToString(), out int idParsedOficina))
            {
                idOficina = idParsedOficina;
            }
            if (idAnalista == null && idOficina == null)
            {
                MessageBox.Show("Por favor, selecciona un Analista o una Oficina.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (idAnalista != null && idOficina != null)
            {
                MessageBox.Show("Por favor, selecciona SOLO un Analista O una Oficina, no ambos.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbAnalistas.SelectedIndex = -1;
                CmbAsignarOficina.SelectedIndex = -1;
                return;
            }
            if (string.IsNullOrWhiteSpace(txtRespuesta.Text))  /// txtInstruccion
            {
                MessageBox.Show("Por favor, agregue una indicación.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int usuarioDestinoId;
            string NombreusuarioDestino;
            string mensajeHilo;
            if (idOficina != null)
            {
                var jefeOficina = (from u in _context.Usuarios
                                   where u.Jefe == 1 && u.IdOficina == idOficina.Value
                                   join o in _context.Oficinas on u.IdOficina equals o.OficinasId into oficinaAgrupada
                                   from o in oficinaAgrupada.DefaultIfEmpty()
                                   select new
                                   {
                                       Usuario = u,
                                       NombreOficina = o != null ? o.OficinasNombre : "Sin Oficina",
                                       UsuarioAnterior = u.UsuarioAnterior,
                                       NombreCompleto = u.NombreCompleto
                                   }).FirstOrDefault();
                //     var jefeOficina = _context.Usuarios
                //         .FirstOrDefault(u => u.Jefe == 1 && u.IdOficina == idOficina.Value);
                if (jefeOficina == null)
                {
                    MessageBox.Show("No se encontró un jefe registrado para la oficina seleccionada.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                usuarioDestinoId = jefeOficina.UsuarioAnterior;
                mensajeHilo = $"REASIGNADO - {txtRespuesta.Text.Trim().ToUpper()}";
                _ticket.OficinasId = idOficina.Value;
                // NombreusuarioDestino = $"a la oficina de - {jefeOficina.NombreOficina} - {jefeOficina.NombreCompleto}";
                NombreusuarioDestino = $"a la oficina de - {jefeOficina.NombreOficina}";
            }
            else
            {
                var nombreUsuario = _context.Usuarios
                    .FirstOrDefault(u => u.UsuarioAnterior == idAnalista.Value);
                usuarioDestinoId = idAnalista.Value;
                mensajeHilo = txtRespuesta.Text.Trim().ToUpper();
                NombreusuarioDestino = $"al usuario - {nombreUsuario.NombreCompleto}";
            }
            var hilo = new HiloTicket
            {
                TicketId = _ticket.TicketId,
                HiloTicketFecha = DateTime.Now,
                HiloTicketAccion = "ASIGNADO",
                HiloTicketMensaje = mensajeHilo,
                UsuarioId = usuarioDestinoId
            };
            try
            {
                _context.HiloTicket.Add(hilo);
                _ticket.TicketUUsuario = usuarioDestinoId;
                _ticket.Cat_TicketStatusId = 2;
                _context.Ticket.Update(_ticket);
                _context.SaveChanges();
                txtRespuesta.Clear();
                cmbAnalistas.SelectedIndex = -1;
                CmbAsignarOficina.SelectedIndex = -1;
                CargarHilo();
                MessageBox.Show($"Ticket asignado correctamente {NombreusuarioDestino}", "Proceso Completado", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //  MessageBox.Show($"Ticket asignado correctamente.{jefeOficina.NombreCompleto}", "Proceso Completado", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocurrió un error al asignar el ticket: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /*  private void BtnGuardarRespuesta_Click(object sender, EventArgs e)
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
              string usuariodominio = _service.ObtenerDominioYUsuario();
              int idanalista = _context.Usuarios
                                                      .Where(y => y.UsuarioDominio == usuariodominio)  /// USUARIO QUE CAPTURA EL TICKET 
                                                      .Select(y => y.UsuarioAnterior)
                                                      .FirstOrDefault();

              bool cerrarTicket = chkCerrarTicket.Checked;


              var hilo = new HiloTicket
              {
                  TicketId = _ticket.TicketId,
                  HiloTicketFecha = DateTime.Now,
                  HiloTicketAccion = cerrarTicket ? "CERRADO" : "RESPUESTA",
                  HiloTicketMensaje = txtRespuesta.Text,
                  UsuarioId = idanalista
              };

              try
              {
                  _context.HiloTicket.Add(hilo);

                  if (cerrarTicket)
                  {
                      var sinOficio = new Ticket_SinOficio
                      {
                          TicketId = _ticket.TicketId,
                          Cat_TicketStatusId = 3,
                          Cat_TicketStatusStatus = "CERRADO - SIN OFICIO",
                          Fecha = DateTime.Now,
                      };
                      _context.Add(sinOficio);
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
                      CargarHilo();
                      MessageBox.Show("Respuesta guardada.", "Proceso Completado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                  }
              }
              catch (Exception ex)
              {
                  MessageBox.Show($"Ocurrió un error al guardar la respuesta: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
              }
          }

          private void btnGuardaryCerrar_Click(object sender, EventArgs e)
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

              btnGuardaryCerrar.Enabled = false;

              try
              {
                  string usuariodominio = _service.ObtenerDominioYUsuario();
                  int idanalista = _context.Usuarios
                      .Where(y => y.UsuarioDominio == usuariodominio)
                      .Select(y => y.UsuarioAnterior)
                      .FirstOrDefault();

                  var hilo = new HiloTicket
                  {
                      TicketId = _ticket.TicketId,
                      HiloTicketFecha = DateTime.Now,
                      HiloTicketAccion = "CERRADO",
                      HiloTicketMensaje = txtRespuesta.Text.Trim(),
                      UsuarioId = idanalista
                  };

                  _context.HiloTicket.Add(hilo);


                  _ticket.Cat_TicketStatusId = 3;
                  _context.Ticket.Update(_ticket);

                  _context.SaveChanges();

                  MessageBox.Show("Respuesta guardada y ticket cerrado correctamente.", "Proceso Completado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                  this.Close();
              }
              catch (Exception ex)
              {
                  MessageBox.Show($"Ocurrió un error al guardar la respuesta: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
              }
              finally
              {
                  btnGuardaryCerrar.Enabled = true;
              }
          }
        */

    }
}