using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace AnalizadorLexico
{
    public sealed class ResultadoCodigoObjeto
    {
        public string CodigoEnsamblador { get; private set; }
        public string CodigoMaquina { get; private set; }
        public string CodigoEnsambladorVirtual { get; private set; }

        internal ResultadoCodigoObjeto(string codigoEnsamblador, string codigoMaquina,
            string codigoEnsambladorVirtual)
        {
            CodigoEnsamblador = codigoEnsamblador;
            CodigoMaquina = codigoMaquina;
            CodigoEnsambladorVirtual = codigoEnsambladorVirtual;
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
            string ensambladorVirtual = GenerarEnsamblador(
                instrucciones, variables, constantes, indicesVariables, indicesConstantes);
            string ensamblador8088 = GenerarEnsamblador8088(instrucciones, variables, constantes, indicesVariables);
            string instruccionesCompilacion = GenerarInstruccionesCompilacion8088();

            return new ResultadoCodigoObjeto(ensamblador8088, instruccionesCompilacion, ensambladorVirtual);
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

        private static string GenerarEnsamblador8088(
            IList<InstruccionP> instrucciones,
            IList<string> variables,
            IList<Constante> constantes,
            IDictionary<string, int> indicesVariables)
        {
            var salida = new StringBuilder();
            salida.AppendLine("; KaViGex - Ensamblador Intel 8088, programa DOS .COM");
            salida.AppendLine("; Sintaxis compatible con TASM/MASM. Registros y opcodes del 8088 real.");
            salida.AppendLine("; Aritmetica: enteros con signo de 16 bits. Las cadenas usan terminacion cero.");
            salida.AppendLine(".MODEL TINY");
            salida.AppendLine(".8086");
            salida.AppendLine(".CODE");
            salida.AppendLine("ORG 100h");
            salida.AppendLine("start:");
            salida.AppendLine("    JMP __program_main");
            salida.AppendLine();
            salida.AppendLine("; Variables: palabra de valor y tipo (0=numero, 1=cadena, 3=booleano)");
            for (int indice = 0; indice < variables.Count; indice++)
                salida.AppendFormat(CultureInfo.InvariantCulture, "{0} DW 0, 0 ; {1}{2}",
                    NombreVariable8088(indice), variables[indice], Environment.NewLine);
            salida.AppendLine("evalTop DW 0");
            salida.AppendLine("evalStack DW 512 DUP (0) ; 256 valores: tipo, contenido");
            salida.AppendLine("inputBuffer DB 80, 0, 80 DUP (0)");
            salida.AppendLine("concatTop DW 0");
            salida.AppendLine("concatBuffer DB 4096 DUP (0)");
            salida.AppendLine("boolTrue DB 'verdadero', 0");
            salida.AppendLine("boolFalse DB 'falso', 0");
            salida.AppendLine();
            salida.AppendLine("; Constantes del programa");
            for (int indice = 0; indice < constantes.Count; indice++)
            {
                Constante constante = constantes[indice];
                string nombre = NombreConstante(indice);
                if (constante.Tipo == 1)
                {
                    string texto = constante.Literal.Substring(1, constante.Literal.Length - 2);
                    byte[] bytes = Encoding.GetEncoding(437).GetBytes(DecodificarCadena(texto));
                    salida.AppendFormat(CultureInfo.InvariantCulture, "{0} DB {1}, 0{2}",
                        nombre, BytesDecimal(bytes), Environment.NewLine);
                }
                else
                {
                    salida.AppendFormat(CultureInfo.InvariantCulture, "{0} DW {1}{2}",
                        nombre, ObtenerLiteralEntero8088(constante.Literal), Environment.NewLine);
                }
            }

            salida.AppendLine();
            salida.AppendLine("__program_main:");
            salida.AppendLine("    PUSH CS");
            salida.AppendLine("    POP DS");
            salida.AppendLine("    MOV WORD PTR evalTop, 0");

            int etiquetaInterna = 0;
            foreach (InstruccionP instruccion in instrucciones)
            {
                if (instruccion.EsEtiqueta)
                {
                    salida.AppendLine(instruccion.Operando + ":");
                    continue;
                }

                salida.AppendFormat(CultureInfo.InvariantCulture, "    ; Codigo P, linea {0}: {1}{2}",
                    instruccion.LineaFuente, instruccion.Mnemotecnico +
                    (instruccion.Operando.Length == 0 ? string.Empty : " " + instruccion.Operando), Environment.NewLine);

                switch (instruccion.Mnemotecnico)
                {
                    case "lda":
                        EmitirPush8088(salida, 2, "OFFSET " + NombreVariable8088(indicesVariables[instruccion.Operando]));
                        break;
                    case "ldc":
                        Constante constante = constantes[ObtenerIndiceConstante(instruccion.Operando, constantes)];
                        int tipoConstante = constante.Tipo == 1 ? 1 : constante.Tipo == 2 ? 3 : 0;
                        EmitirPush8088(salida, tipoConstante,
                            constante.Tipo == 1
                                ? "OFFSET " + NombreConstante(ObtenerIndiceConstante(instruccion.Operando, constantes))
                                : ObtenerLiteralEntero8088(instruccion.Operando));
                        break;
                    case "lod":
                        salida.AppendFormat(CultureInfo.InvariantCulture,
                            "    MOV AX, WORD PTR {0}{1}    MOV DX, WORD PTR {0}+2{1}",
                            NombreVariable8088(indicesVariables[instruccion.Operando]), Environment.NewLine);
                        EmitirPushRegistros8088(salida, "DX", "AX");
                        break;
                    case "sto":
                        EmitirPop8088(salida, "CX", "SI");
                        EmitirPop8088(salida, "AX", "DX");
                        salida.AppendLine("    MOV DI, AX");
                        salida.AppendLine("    MOV WORD PTR [DI], CX");
                        salida.AppendLine("    MOV WORD PTR [DI+2], SI");
                        break;
                    case "rdi":
                        salida.AppendLine("    CALL ReadValue");
                        EmitirPushRegistros8088(salida, "DX", "AX");
                        break;
                    case "wri":
                        EmitirPop8088(salida, "AX", "DX");
                        salida.AppendLine("    CMP DX, 1");
                        salida.AppendLine("    JNE __print_number_" + etiquetaInterna.ToString(CultureInfo.InvariantCulture));
                        salida.AppendLine("    CALL PrintString");
                        salida.AppendLine("    JMP __print_done_" + etiquetaInterna.ToString(CultureInfo.InvariantCulture));
                        salida.AppendLine("__print_number_" + etiquetaInterna.ToString(CultureInfo.InvariantCulture) + ":");
                        salida.AppendLine("    CMP DX, 3");
                        salida.AppendLine("    JNE __print_integer_" + etiquetaInterna.ToString(CultureInfo.InvariantCulture));
                        salida.AppendLine("    CALL PrintBoolean");
                        salida.AppendLine("    JMP __print_done_" + etiquetaInterna.ToString(CultureInfo.InvariantCulture));
                        salida.AppendLine("__print_integer_" + etiquetaInterna.ToString(CultureInfo.InvariantCulture) + ":");
                        salida.AppendLine("    CALL PrintInt");
                        salida.AppendLine("__print_done_" + etiquetaInterna.ToString(CultureInfo.InvariantCulture) + ":");
                        salida.AppendLine("    CALL PrintNewLine");
                        etiquetaInterna++;
                        break;
                    case "adi":
                        EmitirPopBinario8088(salida);
                        salida.AppendLine("    CMP DX, 1");
                        salida.AppendLine("    JNE __add_numeric_" + etiquetaInterna.ToString(CultureInfo.InvariantCulture));
                        salida.AppendLine("    CMP SI, 1");
                        salida.AppendLine("    JNE __runtime_type_error");
                        salida.AppendLine("    CALL ConcatStrings");
                        salida.AppendLine("    MOV DX, 1");
                        salida.AppendLine("    JMP __add_done_" + etiquetaInterna.ToString(CultureInfo.InvariantCulture));
                        salida.AppendLine("__add_numeric_" + etiquetaInterna.ToString(CultureInfo.InvariantCulture) + ":");
                        salida.AppendLine("    CMP DX, 0");
                        salida.AppendLine("    JNE __runtime_type_error");
                        salida.AppendLine("    CMP SI, 0");
                        salida.AppendLine("    JNE __runtime_type_error");
                        salida.AppendLine("    ADD AX, CX");
                        salida.AppendLine("    JO __runtime_arithmetic_error");
                        salida.AppendLine("    XOR DX, DX");
                        salida.AppendLine("__add_done_" + etiquetaInterna.ToString(CultureInfo.InvariantCulture) + ":");
                        EmitirPushRegistros8088(salida, "DX", "AX");
                        etiquetaInterna++;
                        break;
                    case "sbi":
                        EmitirPopBinario8088(salida);
                        EmitirValidacionNumerica8088(salida);
                        salida.AppendLine("    SUB AX, CX");
                        salida.AppendLine("    JO __runtime_arithmetic_error");
                        EmitirPushRegistros8088(salida, "0", "AX");
                        break;
                    case "mli":
                        EmitirPopBinario8088(salida);
                        EmitirValidacionNumerica8088(salida);
                        salida.AppendLine("    IMUL CX");
                        salida.AppendLine("    JO __runtime_arithmetic_error");
                        EmitirPushRegistros8088(salida, "0", "AX");
                        break;
                    case "dvi":
                        EmitirPopBinario8088(salida);
                        EmitirValidacionNumerica8088(salida);
                        salida.AppendLine("    CMP CX, 0");
                        salida.AppendLine("    JE __runtime_divide_error");
                        salida.AppendLine("    CWD");
                        salida.AppendLine("    CMP AX, 8000h");
                        salida.AppendLine("    JNE __divide_execute_" + etiquetaInterna.ToString(CultureInfo.InvariantCulture));
                        salida.AppendLine("    CMP CX, -1");
                        salida.AppendLine("    JE __runtime_arithmetic_error");
                        salida.AppendLine("__divide_execute_" + etiquetaInterna.ToString(CultureInfo.InvariantCulture) + ":");
                        salida.AppendLine("    IDIV CX");
                        EmitirPushRegistros8088(salida, "0", "AX");
                        etiquetaInterna++;
                        break;
                    case "gri": case "grt":
                        EmitirComparacion8088(salida, "JG", etiquetaInterna++);
                        break;
                    case "geq":
                        EmitirComparacion8088(salida, "JGE", etiquetaInterna++);
                        break;
                    case "les":
                        EmitirComparacion8088(salida, "JL", etiquetaInterna++);
                        break;
                    case "leq":
                        EmitirComparacion8088(salida, "JLE", etiquetaInterna++);
                        break;
                    case "neq":
                        EmitirComparacion8088(salida, "JNE", etiquetaInterna++);
                        break;
                    case "eql": case "equ":
                        EmitirComparacion8088(salida, "JE", etiquetaInterna++);
                        break;
                    case "and":
                        EmitirLogico8088(salida, true, etiquetaInterna++);
                        break;
                    case "orr":
                        EmitirLogico8088(salida, false, etiquetaInterna++);
                        break;
                    case "not":
                        EmitirPop8088(salida, "AX", "DX");
                        salida.AppendLine("    CMP AX, 0");
                        salida.AppendLine("    MOV AX, 0");
                        salida.AppendLine("    JNE __not_done_" + etiquetaInterna.ToString(CultureInfo.InvariantCulture));
                        salida.AppendLine("    INC AX");
                        salida.AppendLine("__not_done_" + etiquetaInterna.ToString(CultureInfo.InvariantCulture) + ":");
                        EmitirPushRegistros8088(salida, "3", "AX");
                        etiquetaInterna++;
                        break;
                    case "fjp":
                        EmitirPop8088(salida, "AX", "DX");
                        salida.AppendLine("    CMP AX, 0");
                        salida.AppendLine("    JE " + instruccion.Operando);
                        break;
                    case "ujp":
                        salida.AppendLine("    JMP " + instruccion.Operando);
                        break;
                    case "dpl":
                        salida.AppendLine("    MOV BX, WORD PTR evalTop");
                        salida.AppendLine("    MOV AX, WORD PTR [evalStack+BX-4]");
                        salida.AppendLine("    MOV DX, WORD PTR [evalStack+BX-2]");
                        EmitirPushRegistros8088(salida, "AX", "DX");
                        break;
                    case "inc":
                        EmitirPop8088(salida, "AX", "DX");
                        salida.AppendLine("    MOV DI, AX");
                        salida.AppendLine("    CMP WORD PTR [DI+2], 0");
                        salida.AppendLine("    JNE __runtime_type_error");
                        salida.AppendLine("    ADD WORD PTR [DI], " + instruccion.Operando);
                        salida.AppendLine("    JO __runtime_arithmetic_error");
                        break;
                    case "stp":
                        salida.AppendLine("    MOV AX, 4C00h");
                        salida.AppendLine("    INT 21h");
                        break;
                    default:
                        throw ErrorLinea(instruccion, "no existe traducción 8088 para " + instruccion.Mnemotecnico);
                }
            }

            EmitirRutinas8088(salida);
            salida.AppendLine("END start");
            return ExpandirSaltosCondicionales8088(salida.ToString()).TrimEnd();
        }

        private static string ExpandirSaltosCondicionales8088(string codigo)
        {
            var inversas = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "JE", "JNE" }, { "JZ", "JNZ" }, { "JNE", "JE" }, { "JNZ", "JZ" },
                { "JG", "JLE" }, { "JGE", "JL" }, { "JL", "JGE" }, { "JLE", "JG" },
                { "JA", "JBE" }, { "JAE", "JB" }, { "JB", "JAE" }, { "JBE", "JA" },
                { "JC", "JNC" }, { "JNC", "JC" }, { "JO", "JNO" }, { "JNO", "JO" },
                { "JS", "JNS" }, { "JNS", "JS" }, { "JP", "JNP" }, { "JNP", "JP" },
                { "JPE", "JPO" }, { "JPO", "JPE" }
            };
            var salida = new StringBuilder();
            int etiqueta = 0;

            foreach (string linea in codigo.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n'))
            {
                Match coincidencia = Regex.Match(linea,
                    @"^(\s+)(JE|JZ|JNE|JNZ|JG|JGE|JL|JLE|JA|JAE|JB|JBE|JC|JNC|JO|JNO|JS|JNS|JP|JNP|JPE|JPO|JCXZ)\s+([A-Za-z_][A-Za-z0-9_]*)\s*$",
                    RegexOptions.IgnoreCase);
                if (!coincidencia.Success)
                {
                    salida.AppendLine(linea);
                    continue;
                }

                string prefijo = coincidencia.Groups[1].Value;
                string operacion = coincidencia.Groups[2].Value.ToUpperInvariant();
                string destino = coincidencia.Groups[3].Value;
                string etiquetaCercana = "__short_branch_" + etiqueta.ToString(CultureInfo.InvariantCulture);
                etiqueta++;

                if (operacion == "JCXZ")
                {
                    string etiquetaDestino = etiquetaCercana + "_zero";
                    salida.AppendLine(prefijo + "JCXZ SHORT " + etiquetaDestino);
                    salida.AppendLine(prefijo + "JMP SHORT " + etiquetaCercana);
                    salida.AppendLine(etiquetaDestino + ": JMP " + destino);
                    salida.AppendLine(etiquetaCercana + ":");
                    continue;
                }
                else
                {
                    salida.AppendLine(prefijo + inversas[operacion] + " " + etiquetaCercana);
                }

                salida.AppendLine(prefijo + "JMP " + destino);
                salida.AppendLine(etiquetaCercana + ":");
            }

            return salida.ToString();
        }

        private static void EmitirPush8088(StringBuilder salida, int tipo, string valor)
        {
            EmitirPushRegistros8088(salida, tipo.ToString(CultureInfo.InvariantCulture), valor);
        }

        private static void EmitirPushRegistros8088(StringBuilder salida, string tipo, string valor)
        {
            salida.AppendLine("    CMP WORD PTR evalTop, 1024");
            salida.AppendLine("    JAE __runtime_stack_error");
            salida.AppendLine("    MOV BX, WORD PTR evalTop");
            salida.AppendLine("    MOV WORD PTR [evalStack+BX], " + tipo);
            salida.AppendLine("    MOV WORD PTR [evalStack+BX+2], " + valor);
            salida.AppendLine("    ADD WORD PTR evalTop, 4");
        }

        private static void EmitirPop8088(StringBuilder salida, string valor, string tipo)
        {
            salida.AppendLine("    SUB WORD PTR evalTop, 4");
            salida.AppendLine("    MOV BX, WORD PTR evalTop");
            salida.AppendLine("    MOV " + valor + ", WORD PTR [evalStack+BX+2]");
            salida.AppendLine("    MOV " + tipo + ", WORD PTR [evalStack+BX]");
        }

        private static void EmitirPopBinario8088(StringBuilder salida)
        {
            salida.AppendLine("    SUB WORD PTR evalTop, 4");
            salida.AppendLine("    MOV BX, WORD PTR evalTop");
            salida.AppendLine("    MOV CX, WORD PTR [evalStack+BX+2]");
            salida.AppendLine("    MOV SI, WORD PTR [evalStack+BX]");
            salida.AppendLine("    SUB WORD PTR evalTop, 4");
            salida.AppendLine("    MOV BX, WORD PTR evalTop");
            salida.AppendLine("    MOV AX, WORD PTR [evalStack+BX+2]");
            salida.AppendLine("    MOV DX, WORD PTR [evalStack+BX]");
        }

        private static void EmitirComparacion8088(StringBuilder salida, string salto, int etiqueta)
        {
            EmitirPopBinario8088(salida);
            EmitirValidacionNumerica8088(salida);
            string sufijo = etiqueta.ToString(CultureInfo.InvariantCulture);
            salida.AppendLine("    CMP AX, CX");
            salida.AppendLine("    MOV AX, 0");
            salida.AppendLine("    " + salto + " __cmp_true_" + sufijo);
            salida.AppendLine("    JMP __cmp_done_" + sufijo);
            salida.AppendLine("__cmp_true_" + sufijo + ":");
            salida.AppendLine("    INC AX");
            salida.AppendLine("__cmp_done_" + sufijo + ":");
            EmitirPushRegistros8088(salida, "3", "AX");
        }

        private static void EmitirLogico8088(StringBuilder salida, bool esAnd, int etiqueta)
        {
            EmitirPopBinario8088(salida);
            string sufijo = etiqueta.ToString(CultureInfo.InvariantCulture);
            string nombreTrue = "__logic_true_" + sufijo;
            string nombreFalse = "__logic_false_" + sufijo;
            string nombreDone = "__logic_done_" + sufijo;

            if (esAnd)
            {
                salida.AppendLine("    CMP AX, 0");
                salida.AppendLine("    JE " + nombreFalse);
                salida.AppendLine("    CMP CX, 0");
                salida.AppendLine("    JNE " + nombreTrue);
                salida.AppendLine(nombreFalse + ":");
                salida.AppendLine("    MOV AX, 0");
                salida.AppendLine("    JMP " + nombreDone);
                salida.AppendLine(nombreTrue + ":");
                salida.AppendLine("    MOV AX, 1");
            }
            else
            {
                salida.AppendLine("    CMP AX, 0");
                salida.AppendLine("    JNE " + nombreTrue);
                salida.AppendLine("    CMP CX, 0");
                salida.AppendLine("    JNE " + nombreTrue);
                salida.AppendLine("    MOV AX, 0");
                salida.AppendLine("    JMP " + nombreDone);
                salida.AppendLine(nombreTrue + ":");
                salida.AppendLine("    MOV AX, 1");
            }

            salida.AppendLine(nombreDone + ":");
            EmitirPushRegistros8088(salida, "3", "AX");
        }

        private static void EmitirValidacionNumerica8088(StringBuilder salida)
        {
            salida.AppendLine("    CMP DX, 0");
            salida.AppendLine("    JNE __runtime_type_error");
            salida.AppendLine("    CMP SI, 0");
            salida.AppendLine("    JNE __runtime_type_error");
        }

        private static void EmitirRutinas8088(StringBuilder salida)
        {
            salida.AppendLine();
            salida.AppendLine("; Entrada desde teclado DOS: devuelve AX=valor/puntero, DX=tipo (0=numero, 1=cadena)");
            salida.AppendLine("ReadValue PROC NEAR");
            salida.AppendLine("    PUSH BX");
            salida.AppendLine("    PUSH CX");
            salida.AppendLine("    PUSH SI");
            salida.AppendLine("    PUSH DI");
            salida.AppendLine("    PUSH BP");
            salida.AppendLine("    MOV BYTE PTR inputBuffer+1, 0");
            salida.AppendLine("    LEA DX, inputBuffer");
            salida.AppendLine("    MOV AH, 0Ah");
            salida.AppendLine("    INT 21h");
            salida.AppendLine("    XOR BX, BX");
            salida.AppendLine("    XOR SI, SI");
            salida.AppendLine("    MOV CL, BYTE PTR inputBuffer+1");
            salida.AppendLine("    XOR CH, CH");
            salida.AppendLine("    LEA DI, inputBuffer+2");
            salida.AppendLine("    JCXZ __read_number");
            salida.AppendLine("    CMP BYTE PTR [DI], '-'");
            salida.AppendLine("    JNE __read_value_digit");
            salida.AppendLine("    MOV SI, 1");
            salida.AppendLine("    INC DI");
            salida.AppendLine("    DEC CX");
            salida.AppendLine("__read_value_digit:");
            salida.AppendLine("    JCXZ __read_number");
            salida.AppendLine("    MOV AL, BYTE PTR [DI]");
            salida.AppendLine("    CMP AL, '0'");
            salida.AppendLine("    JB __read_string");
            salida.AppendLine("    CMP AL, '9'");
            salida.AppendLine("    JA __read_string");
            salida.AppendLine("    SUB AL, '0'");
            salida.AppendLine("    XOR AH, AH");
            salida.AppendLine("    MOV BP, AX");
            salida.AppendLine("    MOV AX, BX");
            salida.AppendLine("    MOV DX, 10");
            salida.AppendLine("    MUL DX");
            salida.AppendLine("    OR DX, DX");
            salida.AppendLine("    JNZ __runtime_input_error");
            salida.AppendLine("    ADD AX, BP");
            salida.AppendLine("    JC __runtime_input_error");
            salida.AppendLine("    MOV BX, AX");
            salida.AppendLine("    INC DI");
            salida.AppendLine("    DEC CX");
            salida.AppendLine("    JNZ __read_value_digit");
            salida.AppendLine("__read_number:");
            salida.AppendLine("    CMP SI, 0");
            salida.AppendLine("    JE __read_check_positive");
            salida.AppendLine("    CMP BX, 32768");
            salida.AppendLine("    JA __runtime_input_error");
            salida.AppendLine("    NEG BX");
            salida.AppendLine("    JMP __read_positive");
            salida.AppendLine("__read_check_positive:");
            salida.AppendLine("    CMP BX, 32767");
            salida.AppendLine("    JA __runtime_input_error");
            salida.AppendLine("__read_positive:");
            salida.AppendLine("    MOV AX, BX");
            salida.AppendLine("    XOR DX, DX");
            salida.AppendLine("    JMP __read_value_done");
            salida.AppendLine("__read_string:");
            salida.AppendLine("    MOV BX, WORD PTR concatTop");
            salida.AppendLine("    MOV DI, OFFSET concatBuffer");
            salida.AppendLine("    ADD DI, BX");
            salida.AppendLine("    MOV BP, DI");
            salida.AppendLine("    LEA SI, inputBuffer+2");
            salida.AppendLine("    MOV CL, BYTE PTR inputBuffer+1");
            salida.AppendLine("    XOR CH, CH");
            salida.AppendLine("    JCXZ __read_string_end");
            salida.AppendLine("__read_string_copy:");
            salida.AppendLine("    CMP BX, 4095");
            salida.AppendLine("    JAE __runtime_concat_error");
            salida.AppendLine("    MOV AL, BYTE PTR [SI]");
            salida.AppendLine("    MOV BYTE PTR [DI], AL");
            salida.AppendLine("    INC SI");
            salida.AppendLine("    INC DI");
            salida.AppendLine("    INC BX");
            salida.AppendLine("    DEC CX");
            salida.AppendLine("    JNZ __read_string_copy");
            salida.AppendLine("__read_string_end:");
            salida.AppendLine("    CMP BX, 4095");
            salida.AppendLine("    JAE __runtime_concat_error");
            salida.AppendLine("    MOV BYTE PTR [DI], 0");
            salida.AppendLine("    INC BX");
            salida.AppendLine("    MOV WORD PTR concatTop, BX");
            salida.AppendLine("    MOV AX, BP");
            salida.AppendLine("    MOV DX, 1");
            salida.AppendLine("__read_value_done:");
            salida.AppendLine("    POP BP");
            salida.AppendLine("    POP DI");
            salida.AppendLine("    POP SI");
            salida.AppendLine("    POP CX");
            salida.AppendLine("    POP BX");
            salida.AppendLine("    RET");
            salida.AppendLine("ReadValue ENDP");

            salida.AppendLine();
            salida.AppendLine("; Imprime la cadena DS:AX terminada en cero");
            salida.AppendLine("PrintString PROC NEAR");
            salida.AppendLine("    PUSH AX");
            salida.AppendLine("    PUSH DX");
            salida.AppendLine("    PUSH SI");
            salida.AppendLine("    MOV SI, AX");
            salida.AppendLine("__print_string_next:");
            salida.AppendLine("    LODSB");
            salida.AppendLine("    CMP AL, 0");
            salida.AppendLine("    JE __print_string_done");
            salida.AppendLine("    MOV DL, AL");
            salida.AppendLine("    MOV AH, 02h");
            salida.AppendLine("    INT 21h");
            salida.AppendLine("    JMP __print_string_next");
            salida.AppendLine("__print_string_done:");
            salida.AppendLine("    POP SI");
            salida.AppendLine("    POP DX");
            salida.AppendLine("    POP AX");
            salida.AppendLine("    RET");
            salida.AppendLine("PrintString ENDP");

            salida.AppendLine();
            salida.AppendLine("; Imprime verdadero/falso y el salto de linea de MOSTRAR");
            salida.AppendLine("PrintBoolean PROC NEAR");
            salida.AppendLine("    CMP AX, 0");
            salida.AppendLine("    JE __print_boolean_false");
            salida.AppendLine("    MOV AX, OFFSET boolTrue");
            salida.AppendLine("    JMP __print_boolean_text");
            salida.AppendLine("__print_boolean_false:");
            salida.AppendLine("    MOV AX, OFFSET boolFalse");
            salida.AppendLine("__print_boolean_text:");
            salida.AppendLine("    CALL PrintString");
            salida.AppendLine("    RET");
            salida.AppendLine("PrintBoolean ENDP");
            salida.AppendLine("PrintNewLine PROC NEAR");
            salida.AppendLine("    PUSH AX");
            salida.AppendLine("    PUSH DX");
            salida.AppendLine("    MOV DL, 0Dh");
            salida.AppendLine("    MOV AH, 02h");
            salida.AppendLine("    INT 21h");
            salida.AppendLine("    MOV DL, 0Ah");
            salida.AppendLine("    MOV AH, 02h");
            salida.AppendLine("    INT 21h");
            salida.AppendLine("    POP DX");
            salida.AppendLine("    POP AX");
            salida.AppendLine("    RET");
            salida.AppendLine("PrintNewLine ENDP");

            salida.AppendLine();
            salida.AppendLine("; Imprime AX como entero decimal con signo");
            salida.AppendLine("PrintInt PROC NEAR");
            salida.AppendLine("    PUSH AX");
            salida.AppendLine("    PUSH BX");
            salida.AppendLine("    PUSH CX");
            salida.AppendLine("    PUSH DX");
            salida.AppendLine("    XOR CX, CX");
            salida.AppendLine("    CMP AX, 0");
            salida.AppendLine("    JGE __print_int_abs");
            salida.AppendLine("    NEG AX");
            salida.AppendLine("    PUSH AX");
            salida.AppendLine("    MOV DL, '-'");
            salida.AppendLine("    MOV AH, 02h");
            salida.AppendLine("    INT 21h");
            salida.AppendLine("    POP AX");
            salida.AppendLine("__print_int_abs:");
            salida.AppendLine("    MOV BX, 10");
            salida.AppendLine("__print_int_divide:");
            salida.AppendLine("    XOR DX, DX");
            salida.AppendLine("    DIV BX");
            salida.AppendLine("    PUSH DX");
            salida.AppendLine("    INC CX");
            salida.AppendLine("    CMP AX, 0");
            salida.AppendLine("    JNE __print_int_divide");
            salida.AppendLine("__print_int_digit:");
            salida.AppendLine("    POP DX");
            salida.AppendLine("    ADD DL, '0'");
            salida.AppendLine("    MOV AH, 02h");
            salida.AppendLine("    INT 21h");
            salida.AppendLine("    DEC CX");
            salida.AppendLine("    JNZ __print_int_digit");
            salida.AppendLine("    POP DX");
            salida.AppendLine("    POP CX");
            salida.AppendLine("    POP BX");
            salida.AppendLine("    POP AX");
            salida.AppendLine("    RET");
            salida.AppendLine("PrintInt ENDP");

            salida.AppendLine();
            salida.AppendLine("; Concatena dos cadenas DS:AX y DS:CX en concatBuffer");
            salida.AppendLine("ConcatStrings PROC NEAR");
            salida.AppendLine("    PUSH BX");
            salida.AppendLine("    PUSH SI");
            salida.AppendLine("    PUSH DI");
            salida.AppendLine("    PUSH BP");
            salida.AppendLine("    MOV SI, AX");
            salida.AppendLine("    MOV BP, CX");
            salida.AppendLine("    MOV BX, WORD PTR concatTop");
            salida.AppendLine("    MOV DI, OFFSET concatBuffer");
            salida.AppendLine("    ADD DI, BX");
            salida.AppendLine("    MOV DX, DI");
            salida.AppendLine("__concat_left:");
            salida.AppendLine("    LODSB");
            salida.AppendLine("    CMP AL, 0");
            salida.AppendLine("    JE __concat_right_start");
            salida.AppendLine("    CMP BX, 4095");
            salida.AppendLine("    JAE __runtime_concat_error");
            salida.AppendLine("    MOV BYTE PTR [DI], AL");
            salida.AppendLine("    INC DI");
            salida.AppendLine("    INC BX");
            salida.AppendLine("    JMP __concat_left");
            salida.AppendLine("__concat_right_start:");
            salida.AppendLine("    MOV SI, BP");
            salida.AppendLine("__concat_right:");
            salida.AppendLine("    LODSB");
            salida.AppendLine("    CMP AL, 0");
            salida.AppendLine("    JE __concat_done");
            salida.AppendLine("    CMP BX, 4095");
            salida.AppendLine("    JAE __runtime_concat_error");
            salida.AppendLine("    MOV BYTE PTR [DI], AL");
            salida.AppendLine("    INC DI");
            salida.AppendLine("    INC BX");
            salida.AppendLine("    JMP __concat_right");
            salida.AppendLine("__concat_done:");
            salida.AppendLine("    CMP BX, 4095");
            salida.AppendLine("    JAE __runtime_concat_error");
            salida.AppendLine("    MOV BYTE PTR [DI], 0");
            salida.AppendLine("    INC BX");
            salida.AppendLine("    MOV WORD PTR concatTop, BX");
            salida.AppendLine("    MOV AX, DX");
            salida.AppendLine("    POP BP");
            salida.AppendLine("    POP DI");
            salida.AppendLine("    POP SI");
            salida.AppendLine("    POP BX");
            salida.AppendLine("    RET");
            salida.AppendLine("ConcatStrings ENDP");
            salida.AppendLine();
            salida.AppendLine("__runtime_type_error:");
            salida.AppendLine("    MOV AX, 4C01h");
            salida.AppendLine("    INT 21h");
            salida.AppendLine("__runtime_divide_error:");
            salida.AppendLine("    MOV AX, 4C02h");
            salida.AppendLine("    INT 21h");
            salida.AppendLine("__runtime_input_error:");
            salida.AppendLine("    MOV AX, 4C03h");
            salida.AppendLine("    INT 21h");
            salida.AppendLine("__runtime_concat_error:");
            salida.AppendLine("    MOV AX, 4C04h");
            salida.AppendLine("    INT 21h");
            salida.AppendLine("__runtime_stack_error:");
            salida.AppendLine("    MOV AX, 4C05h");
            salida.AppendLine("    INT 21h");
            salida.AppendLine("__runtime_arithmetic_error:");
            salida.AppendLine("    MOV AX, 4C06h");
            salida.AppendLine("    INT 21h");
        }

        private static string GenerarInstruccionesCompilacion8088()
        {
            return "; Ensambla el archivo con TASM/TLINK para crear un .COM ejecutable:" + Environment.NewLine +
                "TASM PROGRAMA.ASM" + Environment.NewLine +
                "TLINK /T PROGRAMA.OBJ" + Environment.NewLine +
                "PROGRAMA.COM" + Environment.NewLine + Environment.NewLine +
                "; Tambien puedes usar MASM/LINK con el modelo TINY." + Environment.NewLine +
                "; El codigo maquina final lo produce el ensamblador/linker 8088;" + Environment.NewLine;
        }

        private static string NombreConstante(int indice)
        {
            return "KVG_C" + indice.ToString("D4", CultureInfo.InvariantCulture);
        }

        private static string NombreVariable8088(int indice)
        {
            return "KVG_V" + indice.ToString("D4", CultureInfo.InvariantCulture);
        }

        private static string BytesDecimal(IEnumerable<byte> bytes)
        {
            string resultado = string.Join(", ", bytes.Select(valor => valor.ToString(CultureInfo.InvariantCulture)));
            return resultado.Length == 0 ? "0" : resultado;
        }

        private static string ObtenerLiteralEntero8088(string literal)
        {
            if (literal.Equals("verdadero", StringComparison.OrdinalIgnoreCase) ||
                literal.Equals("true", StringComparison.OrdinalIgnoreCase))
                return "1";
            if (literal.Equals("falso", StringComparison.OrdinalIgnoreCase) ||
                literal.Equals("false", StringComparison.OrdinalIgnoreCase))
                return "0";

            short valor;
            if (!short.TryParse(literal, NumberStyles.Integer, CultureInfo.InvariantCulture, out valor))
                throw new FormatException("El backend Intel 8088 admite enteros con signo de 16 bits; no puede representar la constante «" + literal + "».");
            return valor.ToString(CultureInfo.InvariantCulture);
        }

        private static int ObtenerIndiceConstante(string literal, IList<Constante> constantes)
        {
            for (int indice = 0; indice < constantes.Count; indice++)
            {
                if (string.Equals(constantes[indice].Literal, literal, StringComparison.Ordinal))
                    return indice;
            }
            throw new FormatException("No se encontró la constante de Código P «" + literal + "».");
        }

        private static string DecodificarCadena(string literal)
        {
            return literal.Replace("\\'", "'").Replace("\\\"", "\"").Replace("\\n", "\r\n");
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

        private static FormatException ErrorLinea(InstruccionP instruccion, string mensaje)
        {
            return new FormatException(string.Format(CultureInfo.InvariantCulture,
                "Error en la línea {0} del Código P: {1}.", instruccion.LineaFuente, mensaje));
        }
    }
}