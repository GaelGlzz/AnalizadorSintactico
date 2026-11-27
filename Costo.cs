using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;

namespace AnalizadorSintactico
{
    internal class Costo
    {
        private const string Encabezado = "Costo unitario: 1 por operación elemental (aritmética, comparación, asignación, acceso a memoria, E/S o salto).";

        public static string NumerarLineas(string codigo)
        {
            if (string.IsNullOrEmpty(codigo))
                return string.Empty;

            string[] lineas = SepararLineas(codigo);
            for (int indice = 0; indice < lineas.Length; indice++)
                lineas[indice] = string.Format("{0,4} | {1}", indice + 1, lineas[indice]);

            return string.Join(Environment.NewLine, lineas);
        }

        public static ComparacionCosto Comparar(string representacion, string original, string optimizado, bool esCodigoP)
        {
            var antes = Medir(original, esCodigoP);
            var despues = Medir(optimizado, esCodigoP);
            return new ComparacionCosto(representacion, antes, despues);
        }

        private static MetricasCosto Medir(string codigo, bool esCodigoP)
        {
            string[] lineas = SepararLineas(codigo);
            int ciclosEstimados = 0;
            int accesosMemoria = 0;
            int instrucciones = 0;

            foreach (string lineaOriginal in lineas)
            {
                string linea = lineaOriginal.Trim();
                if (linea.Length == 0 || linea.StartsWith(";", StringComparison.Ordinal))
                    continue;

                int costo = esCodigoP ? ObtenerCostoCodigoP(linea) : ObtenerCostoLinea(linea);
                ciclosEstimados += costo;

                if (esCodigoP)
                {
                    string instruccion = ObtenerInstruccion(linea);
                    if (instruccion != "lab" && instruccion != "stp")
                        instrucciones++;
                    if (instruccion == "lda" || instruccion == "lod" || instruccion == "sto")
                        accesosMemoria++;
                }
                else
                {
                    if (!Regex.IsMatch(linea, @"^(lab|LAB)\b", RegexOptions.IgnoreCase))
                        instrucciones++;
                    accesosMemoria += ContarReferenciasMemoria(linea);
                }
            }

            return new MetricasCosto(ciclosEstimados, accesosMemoria, instrucciones,
                Encoding.UTF8.GetByteCount(codigo ?? string.Empty));
        }

        private static int ObtenerCostoLinea(string linea)
        {
            if (Regex.IsMatch(linea, @"^(MOSTRAR|LEER)\b", RegexOptions.IgnoreCase))
                return 1;
            if (Regex.IsMatch(linea, @"^(fjp|ujp|FJP)\b", RegexOptions.IgnoreCase))
                return 1;
            if (Regex.IsMatch(linea, @"^(LAB|lab)\b", RegexOptions.IgnoreCase))
                return 0;
            if (Regex.IsMatch(linea, @"^if_false\b", RegexOptions.IgnoreCase))
                return 1 + ContarOperaciones(linea);

            int operaciones = ContarOperaciones(linea);
            return operaciones == 0 && Regex.IsMatch(linea, @"^(?:\(\d+\)\s*=|t\d+\s*=|[A-Za-z_][A-Za-z0-9_]*\s*=)")
                ? 1
                : operaciones;
        }

        private static int ObtenerCostoCodigoP(string linea)
        {
            string instruccion = ObtenerInstruccion(linea);
            if (instruccion == "lab" || instruccion == "stp")
                return 0;
            return Regex.IsMatch(instruccion, @"^(lda|lod|ldc|sto|rdi|wri|adi|sbi|mpi|dvi|and|or|not|equ|neq|grt|les|geq|leq|fjp|ujp|inc|dec|dpl)$")
                ? 1
                : ContarOperaciones(linea);
        }

        private static string ObtenerInstruccion(string linea)
        {
            string sinComentario = linea.Split(';')[0].Trim();
            string[] partes = sinComentario.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            return partes.Length == 0 ? string.Empty : partes[0].ToLowerInvariant();
        }

        private static int ContarReferenciasMemoria(string linea)
        {
            string sinCadenas = Regex.Replace(linea, "'[^']*'|\"[^\"]*\"", string.Empty);
            var identificadores = Regex.Matches(sinCadenas, @"\b[A-Za-z_][A-Za-z0-9_]*\b");
            int referencias = 0;
            foreach (Match identificador in identificadores)
            {
                string nombre = identificador.Value;
                if (Regex.IsMatch(nombre, @"^(MOSTRAR|LEER|FJP|UJP|LAB|if_false|goto|AND|OR|Y|O)$", RegexOptions.IgnoreCase))
                    continue;
                if (Regex.IsMatch(nombre, @"^L\d+$", RegexOptions.IgnoreCase))
                    continue;
                referencias++;
            }
            return referencias;
        }

        public static string CalcularCodigoP(string codigo)
        {
            var lineas = SepararLineas(codigo);
            var reporte = new List<string> { Encabezado };
            int total = 0;

            for (int indice = 0; indice < lineas.Length; indice++)
            {
                string linea = lineas[indice].Trim();
                if (linea.Length == 0 || linea.StartsWith(";", StringComparison.Ordinal))
                    continue;

                string instruccion = linea.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries)[0].ToLowerInvariant();
                int costo = ObtenerCostoCodigoP(linea);

                total += costo;
                reporte.Add(string.Format("Línea {0}: {1} — costo {2}.", indice + 1, linea, costo));
            }

            reporte.Add("Costo total: " + total + ".");
            return string.Join(Environment.NewLine, reporte.ToArray());
        }

        public static string CalcularTresDirecciones(string codigo)
        {
            return CalcularLineas(codigo);
        }

        public static string CalcularNotacion(string codigo)
        {
            return CalcularLineas(codigo);
        }

        private static string CalcularLineas(string codigo)
        {
            var lineas = SepararLineas(codigo);
            var reporte = new List<string> { Encabezado };
            int total = 0;

            for (int indice = 0; indice < lineas.Length; indice++)
            {
                string linea = lineas[indice].Trim();
                if (linea.Length == 0 || linea.StartsWith(";", StringComparison.Ordinal))
                    continue;

                int costo = ObtenerCostoLinea(linea);

                total += costo;
                reporte.Add(string.Format("Línea {0}: {1} — costo {2}.", indice + 1, linea, costo));
            }

            reporte.Add("Costo total: " + total + ".");
            return string.Join(Environment.NewLine, reporte.ToArray());
        }

        private static int ContarOperaciones(string linea)
        {
            string sinCadenas = Regex.Replace(linea, "'[^']*'|\"[^\"]*\"", string.Empty);
            int costo = Regex.Matches(sinCadenas,
                @"\b(?:Y|O|AND|OR)\b|(?:>=|<=|==|!=|>|<|\+|-|\*|/|=)", RegexOptions.IgnoreCase).Count;
            if (Regex.IsMatch(sinCadenas, @"\b(?:MOSTRAR|LEER|wri|rdi)\b", RegexOptions.IgnoreCase))
                costo++;
            return costo;
        }

        private static string[] SepararLineas(string codigo)
        {
            return (codigo ?? string.Empty).Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
        }

        internal sealed class MetricasCosto
        {
            public MetricasCosto(int ciclosEstimados, int accesosMemoria, int instrucciones, int bytesCodigo)
            {
                CiclosEstimados = ciclosEstimados;
                AccesosMemoria = accesosMemoria;
                Instrucciones = instrucciones;
                BytesCodigo = bytesCodigo;
            }

            public int CiclosEstimados { get; private set; }
            public int AccesosMemoria { get; private set; }
            public int Instrucciones { get; private set; }
            public int BytesCodigo { get; private set; }
        }

        internal sealed class ComparacionCosto
        {
            public ComparacionCosto(string representacion, MetricasCosto antes, MetricasCosto despues)
            {
                Representacion = representacion;
                Antes = antes;
                Despues = despues;
            }

            public string Representacion { get; private set; }
            public MetricasCosto Antes { get; private set; }
            public MetricasCosto Despues { get; private set; }
            public double MejoraCiclos { get { return CalcularMejora(Antes.CiclosEstimados, Despues.CiclosEstimados); } }
            public double MejoraMemoria { get { return CalcularMejora(Antes.AccesosMemoria, Despues.AccesosMemoria); } }
            public double MejoraTamano { get { return CalcularMejora(Antes.BytesCodigo, Despues.BytesCodigo); } }

            private static double CalcularMejora(int antes, int despues)
            {
                return antes == 0 ? 0 : (antes - despues) * 100.0 / antes;
            }
        }
    }
}
