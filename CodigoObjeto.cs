using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Drawing;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AnalizadorLexico
{
    public sealed class CodigoObjeto : Form
    {
        private readonly RichTextBox rtEnsamblador;
        private readonly RichTextBox rtCodigoMaquina;
        private readonly Button btnEjecutar;
        private string codigoEnsambladorVirtual = string.Empty;

        public CodigoObjeto()
        {
            Text = "Generación de código objeto";
            StartPosition = FormStartPosition.CenterParent;
            MinimumSize = new Size(800, 500);
            Size = new Size(1180, 700);

            var contenedor = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 2,
                Padding = new Padding(10)
            };
            contenedor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            contenedor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            contenedor.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            contenedor.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));

            rtEnsamblador = CrearPanelCodigo(
                contenedor,
                0,
                "Ensamblador Intel 8088 (DOS .COM)");
            rtCodigoMaquina = CrearPanelCodigo(
                contenedor,
                1,
                "Ensamblado y ejecución en DOSBox");

            var barraAcciones = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                Padding = new Padding(0, 7, 0, 0)
            };
            var btnGuardarEnsamblador = new Button
            {
                AutoSize = true,
                Text = "Guardar ASM 8088",
                UseVisualStyleBackColor = true
            };
            btnGuardarEnsamblador.Click += btnGuardarEnsamblador_Click;
            btnEjecutar = new Button
            {
                AutoSize = true,
                Text = "Simular en VM KaViGex",
                UseVisualStyleBackColor = true
            };
            btnEjecutar.Click += btnEjecutar_Click;
            barraAcciones.Controls.Add(btnGuardarEnsamblador);
            barraAcciones.Controls.Add(btnEjecutar);
            contenedor.Controls.Add(barraAcciones, 0, 1);
            contenedor.SetColumnSpan(barraAcciones, 2);

            Controls.Add(contenedor);
        }

        public void CargarCodigo(string codigoP)
        {
            ResultadoCodigoObjeto resultado = new GeneradorCodigoObjeto().Generar(codigoP);
            rtEnsamblador.Text = resultado.CodigoEnsamblador;
            rtCodigoMaquina.Text = resultado.CodigoMaquina;
            codigoEnsambladorVirtual = resultado.CodigoEnsambladorVirtual;
        }

        private void btnEjecutar_Click(object sender, System.EventArgs e)
        {
            using (var formulario = new EjecucionCodigoObjeto(codigoEnsambladorVirtual))
                formulario.ShowDialog(this);
        }

        private void btnGuardarEnsamblador_Click(object sender, System.EventArgs e)
        {
            using (var dialogo = new SaveFileDialog
            {
                Title = "Guardar ensamblador Intel 8088",
                Filter = "Ensamblador 8088 (*.asm)|*.asm|Todos los archivos (*.*)|*.*",
                FileName = "PROGRAMA.ASM",
                DefaultExt = "asm",
                AddExtension = true
            })
            {
                if (dialogo.ShowDialog(this) != DialogResult.OK)
                    return;

                try
                {
                    File.WriteAllText(dialogo.FileName, rtEnsamblador.Text, Encoding.GetEncoding(437));
                    MessageBox.Show(
                        "Se guardó el fuente 8088. Puedes ensamblarlo con TASM/TLINK o MASM/LINK.",
                        "Ensamblador guardado",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                catch (IOException ex)
                {
                    MessageBox.Show(ex.Message, "No se pudo guardar el ensamblador", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (UnauthorizedAccessException ex)
                {
                    MessageBox.Show(ex.Message, "No se pudo guardar el ensamblador", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private RichTextBox CrearPanelCodigo(TableLayoutPanel contenedor, int columna, string titulo)
        {
            var panel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(5) };
            var encabezado = new Label
            {
                Dock = DockStyle.Top,
                Height = 28,
                Text = titulo,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };
            var codigo = new RichTextBox
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                WordWrap = false,
                DetectUrls = false,
                BackColor = Color.FromArgb(210, 225, 235),
                ForeColor = Color.FromArgb(30, 50, 70),
                BorderStyle = BorderStyle.None,
                Font = new Font("Consolas", 9F),
                ScrollBars = RichTextBoxScrollBars.Both
            };

            panel.Controls.Add(codigo);
            panel.Controls.Add(encabezado);
            contenedor.Controls.Add(panel, columna, 0);
            return codigo;
        }
    }

    public sealed class EjecucionCodigoObjeto : Form
    {
        private readonly string codigoEnsamblador;
        private readonly RichTextBox rtConsola;
        private readonly TextBox txtEntrada;
        private readonly Label lblEstado;
        private readonly Button btnIniciar;
        private readonly Button btnEnviar;
        private TaskCompletionSource<string> entradaPendiente;
        private CancellationTokenSource cancelacion;
        private bool ejecutando;

        public EjecucionCodigoObjeto(string codigo)
        {
            codigoEnsamblador = codigo ?? string.Empty;
            Text = "Simulación del Código P - VM KaViGex";
            StartPosition = FormStartPosition.CenterParent;
            MinimumSize = new Size(700, 500);
            Size = new Size(900, 620);

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                Padding = new Padding(12)
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));

            var instrucciones = new Label
            {
                Dock = DockStyle.Fill,
                Text = "Simulación didáctica del Código P (no ejecuta el ensamblador 8088). Escribe cada dato cuando se solicite.",
                TextAlign = ContentAlignment.MiddleLeft
            };
            layout.Controls.Add(instrucciones, 0, 0);

            rtConsola = new RichTextBox
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                WordWrap = true,
                BackColor = Color.FromArgb(20, 24, 28),
                ForeColor = Color.FromArgb(170, 240, 170),
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Consolas", 10F),
                ScrollBars = RichTextBoxScrollBars.Vertical
            };
            layout.Controls.Add(rtConsola, 0, 1);

            var barraAcciones = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Padding = new Padding(0, 5, 0, 0)
            };
            txtEntrada = new TextBox
            {
                Width = 560,
                Enabled = false,
                Font = new Font("Consolas", 10F)
            };
            txtEntrada.KeyDown += txtEntrada_KeyDown;
            btnEnviar = new Button
            {
                AutoSize = true,
                Text = "Enviar",
                Enabled = false,
                UseVisualStyleBackColor = true
            };
            btnEnviar.Click += btnEnviar_Click;
            btnIniciar = new Button
            {
                AutoSize = true,
                Text = "Iniciar programa",
                UseVisualStyleBackColor = true
            };
            btnIniciar.Click += btnIniciar_Click;
            barraAcciones.Controls.Add(txtEntrada);
            barraAcciones.Controls.Add(btnEnviar);
            barraAcciones.Controls.Add(btnIniciar);
            layout.Controls.Add(barraAcciones, 0, 2);

            lblEstado = new Label
            {
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Color.FromArgb(30, 50, 70)
            };
            layout.Controls.Add(lblEstado, 0, 3);
            Controls.Add(layout);
            FormClosing += EjecucionCodigoObjeto_FormClosing;
        }

        private async void btnIniciar_Click(object sender, EventArgs e)
        {
            if (ejecutando)
            {
                btnIniciar.Enabled = false;
                txtEntrada.Enabled = false;
                btnEnviar.Enabled = false;
                lblEstado.Text = "Cancelando ejecución...";
                cancelacion.Cancel();
                if (entradaPendiente != null)
                {
                    entradaPendiente.TrySetCanceled();
                    entradaPendiente = null;
                }
                return;
            }

            ejecutando = true;
            btnIniciar.Text = "Cancelar";
            btnEnviar.Enabled = false;
            txtEntrada.Enabled = false;
            rtConsola.Clear();
            AgregarConsola("--- Programa iniciado ---" + Environment.NewLine);
            lblEstado.Text = "Ejecutando...";
            lblEstado.ForeColor = Color.FromArgb(30, 50, 70);
            cancelacion = new CancellationTokenSource();

            try
            {
                var maquina = new MaquinaVirtualKaViGex();
                ResultadoEjecucionKaViGex resultado = await Task.Run(() =>
                    maquina.EjecutarConsolaAsync(
                        codigoEnsamblador,
                        SolicitarEntradaAsync,
                        texto => AgregarConsola(texto),
                        cancelacion.Token),
                    cancelacion.Token);

                lblEstado.Text = string.Format(CultureInfo.InvariantCulture,
                    "Programa finalizado. Instrucciones ejecutadas: {0}.", resultado.InstruccionesEjecutadas);
                lblEstado.ForeColor = Color.DarkGreen;
            }
            catch (OperationCanceledException)
            {
                if (!IsDisposed)
                {
                    lblEstado.Text = "Ejecución cancelada.";
                    lblEstado.ForeColor = Color.DarkRed;
                }
            }
            catch (FormatException ex)
            {
                MostrarErrorEjecucion(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                MostrarErrorEjecucion(ex.Message);
            }
            catch (DivideByZeroException)
            {
                MostrarErrorEjecucion("El programa intentó dividir entre cero.");
            }
            catch (OverflowException)
            {
                MostrarErrorEjecucion("Una operación excedió el rango numérico permitido.");
            }
            finally
            {
                ejecutando = false;
                if (!IsDisposed)
                {
                    btnIniciar.Enabled = true;
                    btnIniciar.Text = "Iniciar programa";
                    txtEntrada.Enabled = false;
                    btnEnviar.Enabled = false;
                }
                if (cancelacion != null)
                {
                    cancelacion.Dispose();
                    cancelacion = null;
                }
            }
        }

        private void MostrarErrorEjecucion(string mensaje)
        {
            lblEstado.Text = "La ejecución se detuvo: " + mensaje;
            lblEstado.ForeColor = Color.DarkRed;
        }

        private Task<string> SolicitarEntradaAsync()
        {
            var solicitud = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
            if (IsDisposed || !IsHandleCreated)
            {
                solicitud.TrySetCanceled();
                return solicitud.Task;
            }

            BeginInvoke((Action)(() =>
            {
                if (IsDisposed || cancelacion == null || cancelacion.IsCancellationRequested)
                {
                    solicitud.TrySetCanceled();
                    return;
                }

                entradaPendiente = solicitud;
                AgregarConsola("Ingrese un valor:" + Environment.NewLine);
                txtEntrada.Clear();
                txtEntrada.Enabled = true;
                btnEnviar.Enabled = true;
                txtEntrada.Focus();
            }));
            return solicitud.Task;
        }

        private void btnEnviar_Click(object sender, EventArgs e)
        {
            if (entradaPendiente == null)
                return;

            TaskCompletionSource<string> solicitud = entradaPendiente;
            entradaPendiente = null;
            string valor = txtEntrada.Text;
            AgregarConsola("> " + valor + Environment.NewLine);
            txtEntrada.Clear();
            txtEntrada.Enabled = false;
            btnEnviar.Enabled = false;
            solicitud.TrySetResult(valor);
        }

        private void txtEntrada_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnEnviar_Click(sender, EventArgs.Empty);
            }
        }

        private void EjecucionCodigoObjeto_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (cancelacion != null)
                cancelacion.Cancel();
            if (entradaPendiente != null)
                entradaPendiente.TrySetCanceled();
        }

        private void AgregarConsola(string texto)
        {
            if (IsDisposed || !IsHandleCreated)
                return;
            if (InvokeRequired)
            {
                BeginInvoke((Action)(() => AgregarConsola(texto)));
                return;
            }

            rtConsola.AppendText(texto);
            rtConsola.SelectionStart = rtConsola.TextLength;
            rtConsola.ScrollToCaret();
        }
    }

    public sealed class ResultadoEjecucionKaViGex
    {
        public string Salida { get; private set; }
        public int InstruccionesEjecutadas { get; private set; }

        internal ResultadoEjecucionKaViGex(string salida, int instruccionesEjecutadas)
        {
            Salida = salida;
            InstruccionesEjecutadas = instruccionesEjecutadas;
        }
    }

    public sealed class MaquinaVirtualKaViGex
    {
        private const int LimiteInstrucciones = 1000000;

        private sealed class Instruccion
        {
            public string Operacion;
            public string Operando;
            public int Linea;
        }

        private sealed class ReferenciaVariable
        {
            public int Indice;
        }

        public ResultadoEjecucionKaViGex Ejecutar(string ensamblador, IList<string> entradas)
        {
            return EjecutarInternoAsync(
                ensamblador,
                entradas,
                null,
                null,
                CancellationToken.None).GetAwaiter().GetResult();
        }

        public Task<ResultadoEjecucionKaViGex> EjecutarConsolaAsync(
            string ensamblador,
            Func<Task<string>> solicitarEntrada,
            Action<string> emitirSalida,
            CancellationToken cancellationToken)
        {
            if (solicitarEntrada == null)
                throw new ArgumentNullException("solicitarEntrada");

            return EjecutarInternoAsync(
                ensamblador,
                null,
                solicitarEntrada,
                emitirSalida,
                cancellationToken);
        }

        private async Task<ResultadoEjecucionKaViGex> EjecutarInternoAsync(
            string ensamblador,
            IList<string> entradas,
            Func<Task<string>> solicitarEntrada,
            Action<string> emitirSalida,
            CancellationToken cancellationToken)
        {
            var variables = new Dictionary<int, string>();
            var constantes = new Dictionary<int, string>();
            var codigo = new List<Instruccion>();
            var etiquetasPendientes = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            bool dentroCodigo = false;
            string[] lineas = (ensamblador ?? string.Empty)
                .Replace("\r\n", "\n")
                .Replace('\r', '\n')
                .Split('\n');

            for (int indice = 0; indice < lineas.Length; indice++)
            {
                string linea = lineas[indice].Trim();
                if (linea.Length == 0 || linea.StartsWith(";", StringComparison.Ordinal))
                    continue;

                if (!dentroCodigo)
                {
                    if (linea.Equals(".CODE", StringComparison.OrdinalIgnoreCase))
                    {
                        dentroCodigo = true;
                        continue;
                    }

                    RegistrarDirectiva(linea, ".VAR", variables, indice + 1);
                    RegistrarDirectiva(linea, ".CONST", constantes, indice + 1);
                    continue;
                }

                int comentario = linea.IndexOf(';');
                if (comentario >= 0)
                    linea = linea.Substring(0, comentario).Trim();
                if (linea.Length == 0)
                    continue;

                if (linea.EndsWith(":", StringComparison.Ordinal))
                {
                    string etiqueta = linea.Substring(0, linea.Length - 1).Trim();
                    if (etiquetasPendientes.ContainsKey(etiqueta))
                        throw new FormatException("Etiqueta duplicada en ensamblador: " + etiqueta + ".");
                    etiquetasPendientes.Add(etiqueta, codigo.Count);
                    continue;
                }

                int separador = linea.IndexOfAny(new[] { ' ', '\t' });
                string operacion = separador < 0 ? linea : linea.Substring(0, separador);
                string operando = separador < 0 ? string.Empty : linea.Substring(separador).Trim();
                codigo.Add(new Instruccion
                {
                    Operacion = operacion.ToUpperInvariant(),
                    Operando = operando,
                    Linea = indice + 1
                });
            }

            if (!dentroCodigo || codigo.Count == 0)
                throw new FormatException("El ensamblador no contiene un bloque .CODE ejecutable.");

            var pila = new Stack<object>();
            var memoria = new Dictionary<int, object>();
            var salida = new StringBuilder();
            int indiceEntrada = 0;
            int pc = 0;
            int pasos = 0;
            bool detenido = false;

            while (pc >= 0 && pc < codigo.Count)
            {
                cancellationToken.ThrowIfCancellationRequested();
                if (pasos >= LimiteInstrucciones)
                    throw new InvalidOperationException("Se alcanzó el límite de seguridad; revisa si el programa contiene un ciclo infinito.");

                Instruccion instruccion = codigo[pc];
                pasos++;
                pc++;
                int indice;

                switch (instruccion.Operacion)
                {
                    case "LDA":
                        pila.Push(new ReferenciaVariable { Indice = LeerIndiceHex(instruccion) });
                        break;
                    case "LOD":
                        indice = LeerIndiceHex(instruccion);
                        pila.Push(LeerVariable(memoria, indice));
                        break;
                    case "LDC":
                        indice = LeerIndiceHex(instruccion);
                        string literal;
                        if (!constantes.TryGetValue(indice, out literal))
                            throw ErrorInstruccion(instruccion, "no existe la constante " + indice.ToString("X4", CultureInfo.InvariantCulture));
                        pila.Push(InterpretarLiteral(literal));
                        break;
                    case "STO":
                        object valor = Sacar(pila, instruccion);
                        var referencia = Sacar(pila, instruccion) as ReferenciaVariable;
                        if (referencia == null)
                            throw ErrorInstruccion(instruccion, "STO requiere una dirección de variable en la pila");
                        memoria[referencia.Indice] = valor;
                        break;
                    case "RDI":
                        string entrada;
                        if (solicitarEntrada != null)
                        {
                            entrada = await solicitarEntrada().ConfigureAwait(false);
                        }
                        else
                        {
                            if (entradas == null || indiceEntrada >= entradas.Count)
                                throw ErrorInstruccion(instruccion, "falta un dato de entrada para RDI/LEER");
                            entrada = entradas[indiceEntrada++];
                        }
                        pila.Push(InterpretarEntrada(entrada));
                        break;
                    case "WRI":
                        string lineaSalida = Formatear(Sacar(pila, instruccion));
                        salida.AppendLine(lineaSalida);
                        if (emitirSalida != null)
                            emitirSalida(lineaSalida + Environment.NewLine);
                        break;
                    case "ADD": EjecutarBinaria(pila, instruccion, (izq, der) =>
                        izq is string || der is string
                            ? Convert.ToString(izq, CultureInfo.InvariantCulture) + Convert.ToString(der, CultureInfo.InvariantCulture)
                            : (object)(AEntero(izq) + AEntero(der))); break;
                    case "SUB": EjecutarBinaria(pila, instruccion, (izq, der) => AEntero(izq) - AEntero(der)); break;
                    case "MUL": EjecutarBinaria(pila, instruccion, (izq, der) => AEntero(izq) * AEntero(der)); break;
                    case "DIV": EjecutarBinaria(pila, instruccion, (izq, der) => AEntero(izq) / AEntero(der)); break;
                    case "GRT": EjecutarBinaria(pila, instruccion, (izq, der) => Comparar(izq, der) > 0); break;
                    case "GEQ": EjecutarBinaria(pila, instruccion, (izq, der) => Comparar(izq, der) >= 0); break;
                    case "LES": EjecutarBinaria(pila, instruccion, (izq, der) => Comparar(izq, der) < 0); break;
                    case "LEQ": EjecutarBinaria(pila, instruccion, (izq, der) => Comparar(izq, der) <= 0); break;
                    case "EQL": EjecutarBinaria(pila, instruccion, (izq, der) => Comparar(izq, der) == 0); break;
                    case "NEQ": EjecutarBinaria(pila, instruccion, (izq, der) => Comparar(izq, der) != 0); break;
                    case "AND": EjecutarBinaria(pila, instruccion, (izq, der) => EsVerdadero(izq) && EsVerdadero(der)); break;
                    case "OR": EjecutarBinaria(pila, instruccion, (izq, der) => EsVerdadero(izq) || EsVerdadero(der)); break;
                    case "NOT": pila.Push(!EsVerdadero(Sacar(pila, instruccion))); break;
                    case "DUP":
                        object tope = Sacar(pila, instruccion);
                        pila.Push(tope);
                        pila.Push(tope);
                        break;
                    case "INC":
                        var destino = Sacar(pila, instruccion) as ReferenciaVariable;
                        if (destino == null)
                            throw ErrorInstruccion(instruccion, "INC requiere la dirección de una variable en la pila");
                        int incremento;
                        if (!int.TryParse(instruccion.Operando, NumberStyles.Integer, CultureInfo.InvariantCulture, out incremento))
                            throw ErrorInstruccion(instruccion, "el operando de INC debe ser un entero");
                        memoria[destino.Indice] = AEntero(LeerVariable(memoria, destino.Indice)) + incremento;
                        break;
                    case "JZ":
                        if (!EsVerdadero(Sacar(pila, instruccion)))
                            pc = ObtenerDestino(instruccion, etiquetasPendientes);
                        break;
                    case "JMP":
                        pc = ObtenerDestino(instruccion, etiquetasPendientes);
                        break;
                    case "HALT":
                        detenido = true;
                        break;
                    default:
                        throw ErrorInstruccion(instruccion, "instrucción no reconocida: " + instruccion.Operacion);
                }

                if (detenido)
                    break;
            }

            return new ResultadoEjecucionKaViGex(salida.ToString().TrimEnd(), pasos);
        }

        private static void RegistrarDirectiva(string linea, string directiva, IDictionary<int, string> valores, int numeroLinea)
        {
            if (!linea.StartsWith(directiva + " ", StringComparison.OrdinalIgnoreCase))
                return;

            string contenido = linea.Substring(directiva.Length).Trim();
            int coma = contenido.IndexOf(',');
            int indice;
            if (coma < 0 || !int.TryParse(contenido.Substring(0, coma).Trim(), NumberStyles.HexNumber,
                CultureInfo.InvariantCulture, out indice))
                throw new FormatException(string.Format(CultureInfo.InvariantCulture,
                    "Directiva {0} mal formada en la línea {1}.", directiva, numeroLinea));

            string valor = contenido.Substring(coma + 1).Trim();
            if (valor.Length == 0 || valores.ContainsKey(indice))
                throw new FormatException(string.Format(CultureInfo.InvariantCulture,
                    "Valor vacío o índice duplicado en directiva {0}, línea {1}.", directiva, numeroLinea));
            valores.Add(indice, valor);
        }

        private static int LeerIndiceHex(Instruccion instruccion)
        {
            int indice;
            if (!int.TryParse(instruccion.Operando, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out indice))
                throw ErrorInstruccion(instruccion, "se esperaba un índice hexadecimal");
            return indice;
        }

        private static int ObtenerDestino(Instruccion instruccion, IDictionary<string, int> etiquetas)
        {
            int destino;
            if (!etiquetas.TryGetValue(instruccion.Operando, out destino))
                throw ErrorInstruccion(instruccion, "no existe la etiqueta " + instruccion.Operando);
            return destino;
        }

        private static object LeerVariable(IDictionary<int, object> memoria, int indice)
        {
            object valor;
            return memoria.TryGetValue(indice, out valor) ? valor : (object)0m;
        }

        private static object InterpretarEntrada(string texto)
        {
            return InterpretarLiteral((texto ?? string.Empty).Trim());
        }

        private static object InterpretarLiteral(string literal)
        {
            string valor = literal.Trim();
            if (valor.Length >= 2 &&
                ((valor[0] == '\'' && valor[valor.Length - 1] == '\'') ||
                 (valor[0] == '"' && valor[valor.Length - 1] == '"')))
                return valor.Substring(1, valor.Length - 2).Replace("\\'", "'").Replace("\\\"", "\"");

            if (valor.Equals("verdadero", StringComparison.OrdinalIgnoreCase) ||
                valor.Equals("true", StringComparison.OrdinalIgnoreCase))
                return true;
            if (valor.Equals("falso", StringComparison.OrdinalIgnoreCase) ||
                valor.Equals("false", StringComparison.OrdinalIgnoreCase))
                return false;

            decimal numero;
            if (decimal.TryParse(valor, NumberStyles.Float, CultureInfo.InvariantCulture, out numero))
                return numero;
            return valor;
        }

        private static object Sacar(Stack<object> pila, Instruccion instruccion)
        {
            if (pila.Count == 0)
                throw ErrorInstruccion(instruccion, "desbordamiento de pila (stack underflow)");
            return pila.Pop();
        }

        private static void EjecutarBinaria(Stack<object> pila, Instruccion instruccion, Func<object, object, object> operacion)
        {
            object derecho = Sacar(pila, instruccion);
            object izquierdo = Sacar(pila, instruccion);
            pila.Push(operacion(izquierdo, derecho));
        }

        private static decimal AEntero(object valor)
        {
            if (valor is bool)
                return (bool)valor ? 1m : 0m;
            decimal numero;
            if (decimal.TryParse(Convert.ToString(valor, CultureInfo.InvariantCulture), NumberStyles.Float,
                CultureInfo.InvariantCulture, out numero))
                return numero;
            throw new InvalidOperationException("La operación aritmética recibió un valor no numérico.");
        }

        private static int Comparar(object izquierdo, object derecho)
        {
            decimal numeroIzquierdo;
            decimal numeroDerecho;
            if (TryObtenerNumero(izquierdo, out numeroIzquierdo) && TryObtenerNumero(derecho, out numeroDerecho))
                return numeroIzquierdo.CompareTo(numeroDerecho);
            return string.Compare(Formatear(izquierdo), Formatear(derecho), StringComparison.Ordinal);
        }

        private static bool TryObtenerNumero(object valor, out decimal numero)
        {
            if (valor is bool)
            {
                numero = (bool)valor ? 1m : 0m;
                return true;
            }
            return decimal.TryParse(Convert.ToString(valor, CultureInfo.InvariantCulture), NumberStyles.Float,
                CultureInfo.InvariantCulture, out numero);
        }

        private static bool EsVerdadero(object valor)
        {
            if (valor is bool)
                return (bool)valor;
            decimal numero;
            if (TryObtenerNumero(valor, out numero))
                return numero != 0m;
            string texto = Convert.ToString(valor, CultureInfo.InvariantCulture);
            return !string.IsNullOrEmpty(texto) &&
                !texto.Equals("falso", StringComparison.OrdinalIgnoreCase) &&
                !texto.Equals("false", StringComparison.OrdinalIgnoreCase);
        }

        private static string Formatear(object valor)
        {
            if (valor is bool)
                return (bool)valor ? "verdadero" : "falso";
            if (valor is decimal)
                return ((decimal)valor).ToString(CultureInfo.InvariantCulture);
            return Convert.ToString(valor, CultureInfo.InvariantCulture) ?? string.Empty;
        }

        private static InvalidOperationException ErrorInstruccion(Instruccion instruccion, string mensaje)
        {
            return new InvalidOperationException(string.Format(CultureInfo.InvariantCulture,
                "Línea {0} del ensamblador: {1}.", instruccion.Linea, mensaje));
        }
    }
}