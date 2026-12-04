using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace AnalizadorLexico
{
    internal static class ProcesadorFunciones
    {
        private static readonly Regex EncabezadoFuncion = new Regex(
            @"^\s*FUNCION\s+([A-Za-z_][A-Za-z0-9_]*)\s*\(\s*\)\s*$",
            RegexOptions.IgnoreCase);

        public static string ExpandirFunciones(string codigo)
        {
            return ExpandirFunciones(codigo, null);
        }

        public static string ExpandirFunciones(string codigo, IList<string> logs)
        {
            if (string.IsNullOrWhiteSpace(codigo))
                return codigo ?? string.Empty;

            string[] lineas = codigo.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
            var funciones = new Dictionary<string, DefinicionFuncion>(StringComparer.OrdinalIgnoreCase);
            var lineasEliminadas = new HashSet<int>();

            for (int inicio = 0; inicio < lineas.Length; inicio++)
            {
                Match encabezado = EncabezadoFuncion.Match(lineas[inicio]);
                if (!encabezado.Success)
                    continue;

                int fin = EncontrarFinFuncion(lineas, inicio + 1);
                if (fin < 0)
                    continue;

                var cuerpo = lineas.Skip(inicio + 1).Take(fin - inicio - 1).ToList();
                int indiceRetorno = EncontrarIndiceRetornoFuncion(cuerpo);
                if (indiceRetorno < 0)
                    continue;

                Match retorno = Regex.Match(cuerpo[indiceRetorno].Trim(),
                    @"^RETORNAR\s+(.+?)\s*;?\s*$", RegexOptions.IgnoreCase);
                if (!retorno.Success)
                    continue;

                var locales = new List<string>();
                var instrucciones = new List<string>();
                foreach (string linea in cuerpo.Take(indiceRetorno))
                {
                    Match declaracion = Regex.Match(linea.Trim(),
                        @"^VAR\s+(.+?)\s*;?\s*$", RegexOptions.IgnoreCase);
                    if (declaracion.Success)
                    {
                        locales.AddRange(Regex.Matches(declaracion.Groups[1].Value,
                            @"[A-Za-z_][A-Za-z0-9_]*").Cast<Match>().Select(m => m.Value));
                    }
                    else if (!string.IsNullOrWhiteSpace(linea))
                    {
                        instrucciones.Add(linea);
                    }
                }

                funciones[encabezado.Groups[1].Value] = new DefinicionFuncion(
                    retorno.Groups[1].Value.Trim().TrimEnd(';').Trim(), locales, instrucciones);
                for (int indice = inicio; indice <= fin; indice++)
                    lineasEliminadas.Add(indice);
                inicio = fin;
            }

            if (funciones.Count == 0)
                return codigo;

            var resultado = new List<string>();
            int numeroExpansion = 0;
            var patronCall = new Regex(@"'[^']*'|(?<call>\b[A-Za-z_][A-Za-z0-9_]*\s*\(\s*\))");
            for (int indice = 0; indice < lineas.Length; indice++)
            {
                if (lineasEliminadas.Contains(indice))
                    continue;

                var instruccionesPrevias = new List<string>();
                string lineaExpandida = patronCall.Replace(lineas[indice], coincidencia =>
                {
                    if (!coincidencia.Groups["call"].Success)
                        return coincidencia.Value;

                    Match llamada = Regex.Match(coincidencia.Value,
                        @"^([A-Za-z_][A-Za-z0-9_]*)\s*\(\s*\)$");
                    DefinicionFuncion funcion;
                    if (!llamada.Success || !funciones.TryGetValue(llamada.Groups[1].Value, out funcion))
                        return coincidencia.Value;

                    numeroExpansion++;
                    if (logs != null)
                    {
                        logs.Add(string.Format(
                            "Línea fuente {0}: función {1} inlineada para optimizar su cuerpo.",
                            indice + 1, llamada.Groups[1].Value));
                    }
                    var nombresLocales = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                    foreach (string local in funcion.VariablesLocales)
                        nombresLocales[local] = local + "Inline" + numeroExpansion;

                    foreach (string local in funcion.VariablesLocales)
                        instruccionesPrevias.Add("VAR " + nombresLocales[local] + " ;");
                    foreach (string instruccion in funcion.Instrucciones)
                        instruccionesPrevias.Add(ReemplazarIdentificadores(instruccion, nombresLocales));

                    return "(" + ReemplazarIdentificadores(funcion.ValorRetorno, nombresLocales) + ")";
                });

                resultado.AddRange(instruccionesPrevias);
                resultado.Add(lineaExpandida);
            }

            return string.Join(Environment.NewLine, resultado.ToArray());
        }

        private static int EncontrarIndiceRetornoFuncion(IList<string> cuerpo)
        {
            int profundidad = 0;
            for (int indice = 0; indice < cuerpo.Count; indice++)
            {
                string linea = cuerpo[indice].Trim();
                if (Regex.IsMatch(linea, @"^FIN\s*;?\s*$", RegexOptions.IgnoreCase))
                {
                    if (profundidad > 0)
                        profundidad--;
                }
                else if (Regex.IsMatch(linea, @"^(SI|REPETIR|MIENTRAS|PARA)\b", RegexOptions.IgnoreCase))
                {
                    profundidad++;
                }
                else if (profundidad == 0 && Regex.IsMatch(linea, @"^RETORNAR\b", RegexOptions.IgnoreCase))
                {
                    return indice;
                }
            }

            return -1;
        }

        private static int EncontrarFinFuncion(IList<string> lineas, int inicio)
        {
            int profundidad = 0;
            for (int indice = inicio; indice < lineas.Count; indice++)
            {
                string linea = lineas[indice].Trim();
                if (Regex.IsMatch(linea, @"^FIN\s*;?\s*$", RegexOptions.IgnoreCase))
                {
                    if (profundidad == 0)
                        return indice;
                    profundidad--;
                }
                else if (Regex.IsMatch(linea, @"^(SI|REPETIR|MIENTRAS|PARA|FUNCION)\b",
                    RegexOptions.IgnoreCase))
                {
                    profundidad++;
                }
            }

            return -1;
        }

        private static string ReemplazarIdentificadores(string texto, IDictionary<string, string> reemplazos)
        {
            return Regex.Replace(texto, @"'[^']*'|[A-Za-z_][A-Za-z0-9_]*", coincidencia =>
            {
                if (coincidencia.Value.StartsWith("'", StringComparison.Ordinal))
                    return coincidencia.Value;

                string reemplazo;
                return reemplazos.TryGetValue(coincidencia.Value, out reemplazo)
                    ? reemplazo
                    : coincidencia.Value;
            });
        }

        private sealed class DefinicionFuncion
        {
            public DefinicionFuncion(string valorRetorno, List<string> variablesLocales,
                List<string> instrucciones)
            {
                ValorRetorno = valorRetorno;
                VariablesLocales = variablesLocales;
                Instrucciones = instrucciones;
            }

            public string ValorRetorno { get; private set; }
            public List<string> VariablesLocales { get; private set; }
            public List<string> Instrucciones { get; private set; }
        }
    }
}
