using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace AnalizadorLexico
{
    public sealed class ResultadoCodigoObjeto
    {
        public string CodigoEnsamblador { get; private set; }
        public string CodigoMaquina { get; private set; }

        internal ResultadoCodigoObjeto(string codigoEnsamblador, string codigoMaquina)
        {
            CodigoEnsamblador = codigoEnsamblador;
            CodigoMaquina = codigoMaquina;
        }
    }

    public sealed class GeneradorCodigoObjeto
    {
        private enum TipoOperando
        {
            Ninguno,
            Variable,
            Constante,
            Etiqueta,
            Inmediato
        }

        private sealed class InstruccionP
        {
            public string Mnemotecnico;
            public string Operando;
            public int LineaFuente;
            public byte CodigoOperacion;
            public string MnemotecnicoEnsamblador;
            public TipoOperando TipoOperando;
            public bool EsEtiqueta;
        }

        private sealed class Constante
        {
            public string Literal;
            public byte Tipo;
            public byte[] Datos;
        }

        public ResultadoCodigoObjeto Generar(string codigoP)
        {
            List<InstruccionP> instrucciones = AnalizarCodigoP(codigoP);
            var variables = new List<string>();
            var indicesVariables = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            var constantes = new List<Constante>();
            var indicesConstantes = new Dictionary<string, int>(StringComparer.Ordinal);

            foreach (InstruccionP instruccion in instrucciones)
            {
                if (instruccion.TipoOperando == TipoOperando.Variable)
                    ObtenerIndice(instruccion.Operando, variables, indicesVariables);
                else if (instruccion.TipoOperando == TipoOperando.Constante)
                    ObtenerIndiceConstante(instruccion.Operando, constantes, indicesConstantes);
            }

            Dictionary<string, int> direccionesEtiquetas = CalcularDireccionesEtiquetas(instrucciones);
            string ensamblador = GenerarEnsamblador(
                instrucciones, variables, constantes, indicesVariables, indicesConstantes);
            string maquina = GenerarCodigoMaquina(
                instrucciones, variables, constantes, indicesVariables,
                indicesConstantes, direccionesEtiquetas);

            return new ResultadoCodigoObjeto(ensamblador, maquina);
        }

        private static List<InstruccionP> AnalizarCodigoP(string codigoP)
        {
            var instrucciones = new List<InstruccionP>();
            string[] lineas = (codigoP ?? string.Empty)
                .Replace("\r\n", "\n")
                .Replace('\r', '\n')
                .Split('\n');

            for (int indice = 0; indice < lineas.Length; indice++)
            {
                string linea = QuitarComentario(lineas[indice]).Trim();
                if (linea.Length == 0)
                    continue;

                int separador = linea.IndexOfAny(new[] { ' ', '\t' });
                string mnemotecnico = separador < 0
                    ? linea.ToLowerInvariant()
                    : linea.Substring(0, separador).ToLowerInvariant();
                string operando = separador < 0 ? string.Empty : linea.Substring(separador).Trim();
                var instruccion = new InstruccionP
                {
                    Mnemotecnico = mnemotecnico,
                    Operando = operando,
                    LineaFuente = indice + 1
                };

                ConfigurarInstruccion(instruccion);
                instrucciones.Add(instruccion);
            }

            if (instrucciones.Count == 0)
                throw new FormatException("No hay instrucciones de Código P para traducir.");

            return instrucciones;
        }

        private static void ConfigurarInstruccion(InstruccionP instruccion)
        {
            switch (instruccion.Mnemotecnico)
            {
                case "lab":
                    RequerirOperando(instruccion);
                    instruccion.EsEtiqueta = true;
                    instruccion.TipoOperando = TipoOperando.Etiqueta;
                    instruccion.MnemotecnicoEnsamblador = instruccion.Operando + ":";
                    return;
                case "lda": Configurar(instruccion, 0x01, "LDA", TipoOperando.Variable); return;
                case "ldc": Configurar(instruccion, 0x02, "LDC", TipoOperando.Constante); return;
                case "lod": Configurar(instruccion, 0x03, "LOD", TipoOperando.Variable); return;
                case "sto": Configurar(instruccion, 0x04, "STO", TipoOperando.Ninguno); return;
                case "rdi": Configurar(instruccion, 0x05, "RDI", TipoOperando.Ninguno); return;
                case "wri": Configurar(instruccion, 0x06, "WRI", TipoOperando.Ninguno); return;
                case "adi": Configurar(instruccion, 0x10, "ADD", TipoOperando.Ninguno); return;
                case "sbi": Configurar(instruccion, 0x11, "SUB", TipoOperando.Ninguno); return;
                case "mli": Configurar(instruccion, 0x12, "MUL", TipoOperando.Ninguno); return;
                case "dvi": Configurar(instruccion, 0x13, "DIV", TipoOperando.Ninguno); return;
                case "gri": Configurar(instruccion, 0x20, "GRT", TipoOperando.Ninguno); return;
                case "grt": Configurar(instruccion, 0x20, "GRT", TipoOperando.Ninguno); return;
                case "geq": Configurar(instruccion, 0x21, "GEQ", TipoOperando.Ninguno); return;
                case "les": Configurar(instruccion, 0x22, "LES", TipoOperando.Ninguno); return;
                case "leq": Configurar(instruccion, 0x23, "LEQ", TipoOperando.Ninguno); return;
                case "neq": Configurar(instruccion, 0x24, "NEQ", TipoOperando.Ninguno); return;
                case "eql": Configurar(instruccion, 0x25, "EQL", TipoOperando.Ninguno); return;
                case "equ": Configurar(instruccion, 0x25, "EQL", TipoOperando.Ninguno); return;
                case "and": Configurar(instruccion, 0x30, "AND", TipoOperando.Ninguno); return;
                case "orr": Configurar(instruccion, 0x31, "OR", TipoOperando.Ninguno); return;
                case "not": Configurar(instruccion, 0x32, "NOT", TipoOperando.Ninguno); return;
                case "fjp": Configurar(instruccion, 0x40, "JZ", TipoOperando.Etiqueta); return;
                case "ujp": Configurar(instruccion, 0x41, "JMP", TipoOperando.Etiqueta); return;
                case "dpl": Configurar(instruccion, 0x50, "DUP", TipoOperando.Ninguno); return;
                case "inc": Configurar(instruccion, 0x51, "INC", TipoOperando.Inmediato); return;
                case "stp": Configurar(instruccion, 0xFF, "HALT", TipoOperando.Ninguno); return;
                default:
                    throw ErrorLinea(instruccion, "instrucción de Código P no soportada: " + instruccion.Mnemotecnico);
            }
        }

        private static void Configurar(InstruccionP instruccion, byte codigo, string nombre, TipoOperando tipo)
        {
            instruccion.CodigoOperacion = codigo;
            instruccion.MnemotecnicoEnsamblador = nombre;
            instruccion.TipoOperando = tipo;

            if (tipo == TipoOperando.Ninguno)
            {
                if (instruccion.Operando.Length != 0)
                    throw ErrorLinea(instruccion, "la instrucción " + instruccion.Mnemotecnico + " no acepta operandos");
            }
            else
            {
                RequerirOperando(instruccion);
                if (tipo == TipoOperando.Inmediato)
                {
                    short valor;
                    if (!short.TryParse(instruccion.Operando, NumberStyles.Integer,
                        CultureInfo.InvariantCulture, out valor))
                        throw ErrorLinea(instruccion, "el operando de inc debe ser un entero de 16 bits");
                }
            }
        }

        private static void RequerirOperando(InstruccionP instruccion)
        {
            if (instruccion.Operando.Length == 0)
                throw ErrorLinea(instruccion, "falta el operando de " + instruccion.Mnemotecnico);
        }

        private static Dictionary<string, int> CalcularDireccionesEtiquetas(IList<InstruccionP> instrucciones)
        {
            var etiquetas = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            int direccion = 0;

            foreach (InstruccionP instruccion in instrucciones)
            {
                if (instruccion.EsEtiqueta)
                {
                    if (etiquetas.ContainsKey(instruccion.Operando))
                        throw ErrorLinea(instruccion, "etiqueta duplicada: " + instruccion.Operando);
                    etiquetas.Add(instruccion.Operando, direccion);
                    continue;
                }

                direccion += instruccion.TipoOperando == TipoOperando.Ninguno ? 1 : 3;
                if (direccion > ushort.MaxValue)
                    throw ErrorLinea(instruccion, "el código excede el límite de direcciones de 16 bits");
            }

            foreach (InstruccionP instruccion in instrucciones)
            {
                if (instruccion.TipoOperando == TipoOperando.Etiqueta && !instruccion.EsEtiqueta &&
                    !etiquetas.ContainsKey(instruccion.Operando))
                    throw ErrorLinea(instruccion, "no existe la etiqueta de salto " + instruccion.Operando);
            }

            return etiquetas;
        }

        private static string GenerarEnsamblador(
            IList<InstruccionP> instrucciones,
            IList<string> variables,
            IList<Constante> constantes,
            IDictionary<string, int> indicesVariables,
            IDictionary<string, int> indicesConstantes)
        {
            var salida = new StringBuilder();
            salida.AppendLine("; Ensamblador virtual KaViGex VM de 16 bits");
            salida.AppendLine("; Cada opcode ocupa 1 byte; los operandos ocupan 2 bytes little-endian.");
            salida.AppendLine(".VARIABLES");
            for (int i = 0; i < variables.Count; i++)
                salida.AppendFormat(CultureInfo.InvariantCulture, "  .VAR {0:X4}, {1}{2}", i, variables[i], Environment.NewLine);

            salida.AppendLine(".CONSTANTES");
            for (int i = 0; i < constantes.Count; i++)
                salida.AppendFormat(CultureInfo.InvariantCulture, "  .CONST {0:X4}, {1}{2}",
                    i, constantes[i].Literal, Environment.NewLine);

            salida.AppendLine(".CODE");
            foreach (InstruccionP instruccion in instrucciones)
            {
                if (instruccion.EsEtiqueta)
                {
                    salida.AppendLine(instruccion.MnemotecnicoEnsamblador);
                    continue;
                }

                salida.Append("  ").Append(instruccion.MnemotecnicoEnsamblador);
                if (instruccion.TipoOperando != TipoOperando.Ninguno)
                {
                    salida.Append(' ');
                    switch (instruccion.TipoOperando)
                    {
                        case TipoOperando.Variable:
                            salida.AppendFormat(CultureInfo.InvariantCulture, "{0:X4} ; {1}",
                                indicesVariables[instruccion.Operando], instruccion.Operando);
                            break;
                        case TipoOperando.Constante:
                            salida.AppendFormat(CultureInfo.InvariantCulture, "{0:X4} ; {1}",
                                indicesConstantes[instruccion.Operando], instruccion.Operando);
                            break;
                        case TipoOperando.Etiqueta:
                            salida.Append(instruccion.Operando);
                            break;
                        default:
                            salida.Append(instruccion.Operando);
                            break;
                    }
                }
                salida.AppendLine();
            }

            return salida.ToString().TrimEnd();
        }

        private static string GenerarCodigoMaquina(
            IList<InstruccionP> instrucciones,
            IList<string> variables,
            IList<Constante> constantes,
            IDictionary<string, int> indicesVariables,
            IDictionary<string, int> indicesConstantes,
            IDictionary<string, int> direccionesEtiquetas)
        {
            var salida = new StringBuilder();
            var codigo = new List<byte>();
            salida.AppendLine("; Código máquina: bytecode KaViGex VM de 16 bits (no es código nativo x86/ARM).");
            salida.AppendLine("; Operandos uint16 little-endian. Saltos dirigidos a offsets de CODE.");
            salida.AppendLine("CODE (offset | bytes | instrucción)");

            int direccion = 0;
            foreach (InstruccionP instruccion in instrucciones)
            {
                if (instruccion.EsEtiqueta)
                {
                    salida.AppendFormat(CultureInfo.InvariantCulture, "{0:X4} <{1}>:{2}",
                        direccion, instruccion.Operando, Environment.NewLine);
                    continue;
                }

                var bytesInstruccion = new List<byte> { instruccion.CodigoOperacion };
                codigo.Add(instruccion.CodigoOperacion);
                string detalle = ObtenerDetalleMaquina(instruccion, indicesVariables,
                    indicesConstantes, direccionesEtiquetas);

                if (instruccion.TipoOperando != TipoOperando.Ninguno)
                {
                    int operando = ObtenerValorOperando(instruccion, indicesVariables,
                        indicesConstantes, direccionesEtiquetas);
                    byte bajo = (byte)(operando & 0xFF);
                    byte alto = (byte)((operando >> 8) & 0xFF);
                    bytesInstruccion.Add(bajo);
                    bytesInstruccion.Add(alto);
                    codigo.Add(bajo);
                    codigo.Add(alto);
                }

                salida.AppendFormat(CultureInfo.InvariantCulture, "{0:X4}: {1,-8} {2}{3}",
                    direccion, BytesAHex(bytesInstruccion), instruccion.MnemotecnicoEnsamblador + detalle,
                    Environment.NewLine);
                direccion += bytesInstruccion.Count;
            }

            salida.AppendLine("POOL DE CONSTANTES (registros: tipo:uint8, longitud:uint16 LE, datos UTF-8)");
            int offsetDatos = codigo.Count;
            foreach (Constante constante in constantes)
            {
                byte[] registro = new byte[3 + constante.Datos.Length];
                registro[0] = constante.Tipo;
                registro[1] = (byte)(constante.Datos.Length & 0xFF);
                registro[2] = (byte)((constante.Datos.Length >> 8) & 0xFF);
                Buffer.BlockCopy(constante.Datos, 0, registro, 3, constante.Datos.Length);
                if (offsetDatos + registro.Length > ushort.MaxValue + 1)
                    throw new FormatException("El código objeto excede el espacio direccionable de 16 bits.");
                salida.AppendFormat(CultureInfo.InvariantCulture, "{0:X4}: {1,-32} ; CONST {2}{3}",
                    offsetDatos, BytesAHex(registro), constante.Literal, Environment.NewLine);
                offsetDatos += registro.Length;
            }

            salida.AppendLine("VARIABLES (slots de 16 bits, inicializados en cero)");
            for (int i = 0; i < variables.Count; i++)
            {
                if (offsetDatos + 2 > ushort.MaxValue + 1)
                    throw new FormatException("El código objeto excede el espacio direccionable de 16 bits.");
                salida.AppendFormat(CultureInfo.InvariantCulture, "{0:X4}: 00 00 ; VAR[{1:X4}] {2}{3}",
                    offsetDatos, i, variables[i], Environment.NewLine);
                offsetDatos += 2;
            }

            if (codigo.Count == 0)
                throw new FormatException("El Código P no generó bytes de instrucciones.");

            return salida.ToString().TrimEnd();
        }

        private static int ObtenerValorOperando(
            InstruccionP instruccion,
            IDictionary<string, int> indicesVariables,
            IDictionary<string, int> indicesConstantes,
            IDictionary<string, int> direccionesEtiquetas)
        {
            switch (instruccion.TipoOperando)
            {
                case TipoOperando.Variable: return indicesVariables[instruccion.Operando];
                case TipoOperando.Constante: return indicesConstantes[instruccion.Operando];
                case TipoOperando.Etiqueta: return direccionesEtiquetas[instruccion.Operando];
                case TipoOperando.Inmediato:
                    return unchecked((ushort)short.Parse(instruccion.Operando, CultureInfo.InvariantCulture));
                default: return 0;
            }
        }

        private static string ObtenerDetalleMaquina(
            InstruccionP instruccion,
            IDictionary<string, int> indicesVariables,
            IDictionary<string, int> indicesConstantes,
            IDictionary<string, int> direccionesEtiquetas)
        {
            switch (instruccion.TipoOperando)
            {
                case TipoOperando.Variable:
                    return string.Format(CultureInfo.InvariantCulture, " {0:X4} ; {1}",
                        indicesVariables[instruccion.Operando], instruccion.Operando);
                case TipoOperando.Constante:
                    return string.Format(CultureInfo.InvariantCulture, " {0:X4} ; {1}",
                        indicesConstantes[instruccion.Operando], instruccion.Operando);
                case TipoOperando.Etiqueta:
                    return string.Format(CultureInfo.InvariantCulture, " {0:X4} ; {1}",
                        direccionesEtiquetas[instruccion.Operando], instruccion.Operando);
                case TipoOperando.Inmediato:
                    return " " + instruccion.Operando;
                default:
                    return string.Empty;
            }
        }

        private static int ObtenerIndice(string nombre, IList<string> valores, IDictionary<string, int> indices)
        {
            int indice;
            if (indices.TryGetValue(nombre, out indice))
                return indice;

            if (valores.Count > ushort.MaxValue)
                throw new FormatException("El programa supera el límite de variables direccionables de 16 bits.");

            indice = valores.Count;
            valores.Add(nombre);
            indices.Add(nombre, indice);
            return indice;
        }

        private static int ObtenerIndiceConstante(
            string literal,
            IList<Constante> constantes,
            IDictionary<string, int> indices)
        {
            int indice;
            if (indices.TryGetValue(literal, out indice))
                return indice;

            if (constantes.Count > ushort.MaxValue)
                throw new FormatException("El programa supera el límite de constantes direccionables de 16 bits.");

            byte tipo;
            string contenido;
            if (literal.Length >= 2 &&
                ((literal[0] == '\'' && literal[literal.Length - 1] == '\'') ||
                 (literal[0] == '"' && literal[literal.Length - 1] == '"')))
            {
                tipo = 1;
                contenido = literal.Substring(1, literal.Length - 2);
            }
            else if (literal.Equals("verdadero", StringComparison.OrdinalIgnoreCase) ||
                     literal.Equals("falso", StringComparison.OrdinalIgnoreCase) ||
                     literal.Equals("true", StringComparison.OrdinalIgnoreCase) ||
                     literal.Equals("false", StringComparison.OrdinalIgnoreCase))
            {
                tipo = 2;
                contenido = literal.ToLowerInvariant();
            }
            else
            {
                double valorNumerico;
                tipo = double.TryParse(literal, NumberStyles.Float, CultureInfo.InvariantCulture, out valorNumerico)
                    ? (byte)3
                    : (byte)4;
                contenido = literal;
            }

            byte[] datos = Encoding.UTF8.GetBytes(contenido);
            if (datos.Length > ushort.MaxValue)
                throw new FormatException("Una constante excede el límite de longitud de 16 bits.");

            indice = constantes.Count;
            constantes.Add(new Constante { Literal = literal, Tipo = tipo, Datos = datos });
            indices.Add(literal, indice);
            return indice;
        }

        private static string QuitarComentario(string linea)
        {
            char delimitador = '\0';
            bool escape = false;
            for (int i = 0; i < linea.Length; i++)
            {
                char caracter = linea[i];
                if (escape)
                {
                    escape = false;
                    continue;
                }

                if (caracter == '\\' && delimitador != '\0')
                {
                    escape = true;
                    continue;
                }

                if (delimitador != '\0')
                {
                    if (caracter == delimitador)
                        delimitador = '\0';
                    continue;
                }

                if (caracter == '\'' || caracter == '"')
                    delimitador = caracter;
                else if (caracter == ';')
                    return linea.Substring(0, i);
            }

            return linea;
        }

        private static string BytesAHex(IEnumerable<byte> bytes)
        {
            return string.Join(" ", bytes.Select(byteValor => byteValor.ToString("X2", CultureInfo.InvariantCulture)));
        }

        private static FormatException ErrorLinea(InstruccionP instruccion, string mensaje)
        {
            return new FormatException(string.Format(CultureInfo.InvariantCulture,
                "Error en la línea {0} del Código P: {1}.", instruccion.LineaFuente, mensaje));
        }
    }
}