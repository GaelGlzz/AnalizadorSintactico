using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;

namespace AnalizadorSintactico
{
    internal class GeneradorOptimizacion
    {
        public ResultadoOptimizacion Optimizar(string codigoFuente, string codigoP, string triplos,
            string cuadruplos, string prefija, string postfija, string infija)
        {
            var variablesMuertas = ObtenerVariablesMuertas(codigoFuente);
            var asignacionesPropias = ObtenerAsignacionesPropias(codigoFuente);
            var logsP = new List<string>();
            var logsTriplos = new List<string>();
            var logsCuadruplos = new List<string>();
            var logsPrefija = new List<string>();
            var logsPostfija = new List<string>();
            var logsInfija = new List<string>();

            return new ResultadoOptimizacion(
                OptimizarCodigoP(codigoFuente, codigoP, variablesMuertas, asignacionesPropias, logsP),
                OptimizarAsignaciones(triplos, variablesMuertas, asignacionesPropias, TipoNotacion.Triplos, logsTriplos),
                OptimizarAsignaciones(cuadruplos, variablesMuertas, asignacionesPropias, TipoNotacion.Cuadruplos, logsCuadruplos),
                OptimizarAsignaciones(prefija, variablesMuertas, asignacionesPropias, TipoNotacion.Prefija, logsPrefija),
                OptimizarAsignaciones(postfija, variablesMuertas, asignacionesPropias, TipoNotacion.Postfija, logsPostfija),
                OptimizarAsignaciones(infija, variablesMuertas, asignacionesPropias, TipoNotacion.Infija, logsInfija),
                FormatearLogs(logsP), FormatearLogs(logsTriplos), FormatearLogs(logsCuadruplos),
                FormatearLogs(logsPrefija), FormatearLogs(logsPostfija), FormatearLogs(logsInfija));
        }

        private static string FormatearLogs(List<string> logs)
        {
            return logs.Count == 0 ? "Sin optimizaciones aplicadas." :
                string.Join(Environment.NewLine + Environment.NewLine, logs.ToArray());
        }

        public List<FilaInfija> GenerarNotacionInfijaDesdeFuente(string fuente)
        {
            var filas = new List<FilaInfija>();
            string[] lineas = (fuente ?? string.Empty).Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
            foreach (var linea in lineas)
            {
                var match = Regex.Match(linea.Trim(), @"^([A-Za-z_][A-Za-z0-9_]*)\s*=\s*(.+?)\s*;?\s*$");
                if (!match.Success)
                    continue;

                string destino = match.Groups[1].Value;
                string expresion = match.Groups[2].Value.Trim().TrimEnd(';').Trim();
                var tokens = TokenizarExpresion(expresion);
                if (tokens.Count == 0)
                    continue;

                var postfix = ConvertirPostfija(tokens);
                string expresionInfija = ConvertirInfija(postfix);
                string resultadoCompleto = destino + " = " + expresionInfija;
                var pila = new Stack<string>();
                foreach (string token in postfix)
                {
                    if (EsOperador(token))
                    {
                        if (pila.Count < 2)
                            break;

                        string derecho = pila.Pop();
                        string izquierdo = pila.Pop();
                        pila.Push("(" + izquierdo + " " + token + " " + derecho + ")");
                    }
                    else
                    {
                        pila.Push(token);
                    }

                    filas.Add(new FilaInfija(token, "LEER " + token, FormatearPila(pila),
                        resultadoCompleto));
                }

                if (pila.Count > 0)
                    filas.Add(new FilaInfija("=", "ASIGNAR " + destino, FormatearPila(pila), resultadoCompleto));
            }

            foreach (var bloque in ObtenerBloquesSi(lineas))
            {
                filas.Add(new FilaInfija(bloque.Condicion, "EVALUAR condición", "[" + bloque.Condicion + "]", bloque.Condicion));
                filas.Add(new FilaInfija("FJP", "EVALUAR condición y saltar si es falsa", "[]", "FJP L1"));

                foreach (string linea in bloque.Cuerpo)
                {
                    var mostrar = Regex.Match(linea, @"^MOSTRAR\s+(.+?)\s*;?\s*$", RegexOptions.IgnoreCase);
                    if (mostrar.Success)
                    {
                        string valor = mostrar.Groups[1].Value.Trim();
                        filas.Add(new FilaInfija(valor, "ESCRIBIR " + valor, "[" + valor + "]", "MOSTRAR " + valor));
                    }
                }

                filas.Add(new FilaInfija("LAB", "ETIQUETA L1", "[]", "LAB L1"));
            }

            foreach (string mostrar in ObtenerMostrarsFueraDeSi(lineas))
            {
                filas.Add(new FilaInfija("MOSTRAR", "ESCRIBIR " + mostrar, "[" + mostrar + "]", "MOSTRAR " + mostrar));
            }

            return filas;
        }

        private static List<BloqueSi> ObtenerBloquesSi(string[] lineas)
        {
            var bloques = new List<BloqueSi>();
            for (int i = 0; i < lineas.Length; i++)
            {
                var inicio = Regex.Match(lineas[i].Trim(), @"^SI\s*\(\s*(.+?)\s*\)\s*ENTONCES\s*$", RegexOptions.IgnoreCase);
                if (!inicio.Success)
                    continue;

                var cuerpo = new List<string>();
                int fin = i + 1;
                while (fin < lineas.Length && !Regex.IsMatch(lineas[fin].Trim(), @"^FIN\s*;?\s*$", RegexOptions.IgnoreCase))
                {
                    cuerpo.Add(lineas[fin].Trim());
                    fin++;
                }

                bloques.Add(new BloqueSi(inicio.Groups[1].Value.Trim(), cuerpo));
                i = fin;
            }

            return bloques;
        }

        private static List<string> ObtenerMostrarsFueraDeSi(string[] lineas)
        {
            var mostrars = new List<string>();
            bool dentroSi = false;
            foreach (string linea in lineas)
            {
                string texto = linea.Trim();
                if (Regex.IsMatch(texto, @"^SI\s*\(.*\)\s*ENTONCES\s*$", RegexOptions.IgnoreCase))
                {
                    dentroSi = true;
                    continue;
                }

                if (dentroSi && Regex.IsMatch(texto, @"^FIN\s*;?\s*$", RegexOptions.IgnoreCase))
                {
                    dentroSi = false;
                    continue;
                }

                if (dentroSi)
                    continue;

                var mostrar = Regex.Match(texto, @"^MOSTRAR\s+(.+)$", RegexOptions.IgnoreCase);
                if (mostrar.Success)
                    mostrars.Add(mostrar.Groups[1].Value.Trim().TrimEnd(';').Trim());
            }

            return mostrars;
        }

        private static HashSet<string> ObtenerVariablesMuertas(string fuente)
        {
            var destinos = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var leidas = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (string lineaOriginal in (fuente ?? string.Empty).Replace("\r\n", "\n").Replace('\r', '\n').Split('\n'))
            {
                string linea = Regex.Replace(lineaOriginal, "'[^']*'", string.Empty).Trim();
                if (Regex.IsMatch(linea, @"^VAR\b", RegexOptions.IgnoreCase))
                    continue;

                var asignacion = Regex.Match(linea, @"^([A-Za-z_][A-Za-z0-9_]*)\s*=\s*(.*)$");
                if (asignacion.Success)
                {
                    destinos.Add(asignacion.Groups[1].Value);
                    linea = asignacion.Groups[2].Value;
                }

                foreach (Match identificador in Regex.Matches(linea, @"\b[A-Za-z_][A-Za-z0-9_]*\b"))
                {
                    string nombre = identificador.Value;
                    if (!EsPalabraReservada(nombre))
                        leidas.Add(nombre);
                }

                var lectura = Regex.Match(lineaOriginal.Trim(), @"^LEER\s+([A-Za-z_][A-Za-z0-9_]*)", RegexOptions.IgnoreCase);
                if (lectura.Success)
                    leidas.Add(lectura.Groups[1].Value);
            }

            destinos.ExceptWith(leidas);
            return destinos;
        }

        private static bool EsPalabraReservada(string palabra)
        {
            switch (palabra.ToUpperInvariant())
            {
                case "INICIO": case "FIN": case "VAR": case "MOSTRAR": case "ESCRIBIR":
                case "LEER": case "SI": case "ENTONCES": case "SINO": case "REPETIR":
                case "HASTA": case "MIENTRAS": case "HACER": case "Y": case "O":
                    return true;
                default:
                    return false;
            }
        }

        private static HashSet<string> ObtenerAsignacionesPropias(string fuente)
        {
            var resultado = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (string linea in (fuente ?? string.Empty).Replace("\r\n", "\n").Replace('\r', '\n').Split('\n'))
            {
                var match = Regex.Match(linea.Trim(), @"^([A-Za-z_][A-Za-z0-9_]*)\s*=\s*([A-Za-z_][A-Za-z0-9_]*)\s*;?$");
                if (match.Success && string.Equals(match.Groups[1].Value, match.Groups[2].Value, StringComparison.OrdinalIgnoreCase))
                    resultado.Add(match.Groups[1].Value);
            }
            return resultado;
        }

        private static string OptimizarCodigoP(string fuente, string codigo, HashSet<string> variablesMuertas,
            HashSet<string> asignacionesPropias, List<string> logs)
        {
            var lineas = (codigo ?? string.Empty).Replace("\r\n", "\n").Replace('\r', '\n').Split('\n').ToList();
            var salida = new List<string>();
            for (int i = 0; i < lineas.Count; i++)
            {
                var carga = Regex.Match(lineas[i].Trim(), @"^lda\s+([A-Za-z_][A-Za-z0-9_]*)$", RegexOptions.IgnoreCase);
                bool variableMuerta = carga.Success && variablesMuertas.Contains(carga.Groups[1].Value);
                bool asignacionPropia = carga.Success && i + 2 < lineas.Count &&
                    asignacionesPropias.Contains(carga.Groups[1].Value) &&
                    Regex.IsMatch(lineas[i + 1].Trim(), "^lod\\s+" + Regex.Escape(carga.Groups[1].Value) + "$", RegexOptions.IgnoreCase) &&
                    Regex.IsMatch(lineas[i + 2].Trim(), @"^sto$", RegexOptions.IgnoreCase);

                if (variableMuerta || asignacionPropia)
                {
                    int fin = i + 1;
                    while (fin < lineas.Count && !Regex.IsMatch(lineas[fin].Trim(), @"^sto$", RegexOptions.IgnoreCase))
                        fin++;

                    if (fin < lineas.Count)
                    {
                        string fragmento = string.Join(" ", lineas.Skip(i).Take(fin - i + 1).Select(linea => linea.Trim()).ToArray());
                        string categoria = variableMuerta ? "Global: eliminación de código muerto" : "Local: eliminación de autoasignación";
                        logs.Add(string.Format("Línea Código P {0}: «{1}» -> {2} ({3}).",
                            i + 1, fragmento, categoria, carga.Groups[1].Value));
                        i = fin;
                        continue;
                    }
                }

                salida.Add(lineas[i]);
            }

            OptimizarBucles(fuente, salida, logs);
            return OptimizarMirilla(salida);
        }

        private static string OptimizarAsignaciones(string texto, HashSet<string> variablesMuertas,
            HashSet<string> asignacionesPropias, TipoNotacion tipo, List<string> logs)
        {
            var variablesARevisar = new HashSet<string>(variablesMuertas, StringComparer.OrdinalIgnoreCase);
            variablesARevisar.UnionWith(asignacionesPropias);
            var resultado = new List<string>();
            string[] lineas = (texto ?? string.Empty).Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
            for (int indice = 0; indice < lineas.Length; indice++)
            {
                string linea = lineas[indice];
                bool eliminar = false;
                string variableEliminada = null;
                bool variableMuerta = false;
                foreach (string variable in variablesARevisar)
                {
                    string id = Regex.Escape(variable);
                    bool esVariableMuerta = variablesMuertas.Contains(variable);
                    switch (tipo)
                    {
                        case TipoNotacion.Triplos:
                        case TipoNotacion.Cuadruplos:
                        case TipoNotacion.Infija:
                            eliminar = Regex.IsMatch(linea.Trim(), "^" + id + @"\s*=") &&
                                (esVariableMuerta || Regex.IsMatch(linea.Trim(), "^" + id + @"\s*=\s*" + id + @"\s*$"));
                            break;
                        case TipoNotacion.Prefija:
                            eliminar = Regex.IsMatch(linea.Trim(), "^=\\s+" + id + @"(?:\s|$)") &&
                                (esVariableMuerta || Regex.IsMatch(linea.Trim(), "^=\\s+" + id + "\\s+" + id + "\\s*$"));
                            break;
                        case TipoNotacion.Postfija:
                            eliminar = Regex.IsMatch(linea.Trim(), "^" + id + @"(?:\s|$).*=\s*$") &&
                                (esVariableMuerta || Regex.IsMatch(linea.Trim(), "^" + id + "\\s+" + id + @"\s*=$"));
                            break;
                    }

                    if (eliminar)
                    {
                        variableEliminada = variable;
                        variableMuerta = variablesMuertas.Contains(variable);
                        break;
                    }
                }

                if (!eliminar)
                    resultado.Add(linea);
                else
                {
                    string categoria = variableMuerta ? "Global: eliminación de código muerto" : "Local: eliminación de autoasignación";
                    logs.Add(string.Format("Línea {0} ({1}): «{2}» -> {3} ({4}).",
                        tipo, indice + 1, linea.Trim(), categoria, variableEliminada));
                }
            }

            return OptimizarMirilla(resultado);
        }

        private static string OptimizarMirilla(IEnumerable<string> lineas)
        {
            var compactas = new List<string>();
            bool lineaAnteriorVacia = false;
            foreach (string linea in lineas)
            {
                bool vacia = string.IsNullOrWhiteSpace(linea);
                if (vacia && lineaAnteriorVacia)
                    continue;
                compactas.Add(linea);
                lineaAnteriorVacia = vacia;
            }
            return string.Join(Environment.NewLine, compactas).Trim();
        }

        private static void OptimizarBucles(string fuente, List<string> codigoP, List<string> logs)
        {
            var incrementos = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            var bloques = new Stack<string>();
            bool dentroBucle = false;
            foreach (string linea in (fuente ?? string.Empty).Replace("\r\n", "\n").Replace('\r', '\n').Split('\n'))
            {
                string texto = linea.Trim();
                if (Regex.IsMatch(texto, @"^SI\b", RegexOptions.IgnoreCase))
                    bloques.Push("SI");
                if (Regex.IsMatch(texto, @"^(REPETIR|MIENTRAS)\b", RegexOptions.IgnoreCase))
                {
                    bloques.Push("BUCLE");
                    dentroBucle = true;
                }

                if (dentroBucle)
                {
                    var incremento = Regex.Match(texto,
                        @"^([A-Za-z_][A-Za-z0-9_]*)\s*=\s*\1\s*\+\s*(\d+)\s*;?$");
                    if (incremento.Success)
                        incrementos[incremento.Groups[1].Value] = incremento.Groups[2].Value;
                }

                if (Regex.IsMatch(texto, @"^HASTA\b", RegexOptions.IgnoreCase))
                {
                    if (bloques.Count > 0 && bloques.Peek() == "BUCLE")
                        bloques.Pop();
                    dentroBucle = bloques.Contains("BUCLE");
                }
                else if (Regex.IsMatch(texto, @"^FIN\s*;?\s*$", RegexOptions.IgnoreCase) && bloques.Count > 0)
                {
                    bloques.Pop();
                    dentroBucle = bloques.Contains("BUCLE");
                }
            }

            for (int i = 0; i + 4 < codigoP.Count; i++)
            {
                var direccion = Regex.Match(codigoP[i].Trim(), @"^lda\s+([A-Za-z_][A-Za-z0-9_]*)$", RegexOptions.IgnoreCase);
                if (!direccion.Success || !incrementos.TryGetValue(direccion.Groups[1].Value, out string cantidad))
                    continue;

                string variable = direccion.Groups[1].Value;
                if (Regex.IsMatch(codigoP[i + 1].Trim(), "^lod\\s+" + Regex.Escape(variable) + "$", RegexOptions.IgnoreCase) &&
                    Regex.IsMatch(codigoP[i + 2].Trim(), "^ldc\\s+" + Regex.Escape(cantidad) + "$", RegexOptions.IgnoreCase) &&
                    Regex.IsMatch(codigoP[i + 3].Trim(), @"^adi$", RegexOptions.IgnoreCase) &&
                    Regex.IsMatch(codigoP[i + 4].Trim(), @"^sto$", RegexOptions.IgnoreCase))
                {
                    string fragmento = string.Join(" ", codigoP.Skip(i).Take(5).Select(linea => linea.Trim()).ToArray());
                    logs.Add(string.Format("Línea Código P {0}: «{1}» -> Bucles: reducción de fuerza; el incremento de {2} se expresa con inc {3}.",
                        i + 1, fragmento, variable, cantidad));
                    codigoP[i + 1] = "inc " + cantidad;
                    codigoP.RemoveRange(i + 2, 3);
                }
            }
        }

        private static List<string> TokenizarExpresion(string expresion)
        {
            return Regex.Matches(expresion, @"[A-Za-z_][A-Za-z0-9_]*|\d+(?:\.\d+)?|[()+\-*/]")
                .Cast<Match>().Select(m => m.Value).ToList();
        }

        private static List<string> ConvertirPostfija(IList<string> tokens)
        {
            var salida = new List<string>();
            var operadores = new Stack<string>();
            foreach (string token in tokens)
            {
                if (EsOperador(token))
                {
                    while (operadores.Count > 0 && operadores.Peek() != "(" &&
                        ObtenerPrecedencia(operadores.Peek()) >= ObtenerPrecedencia(token))
                        salida.Add(operadores.Pop());
                    operadores.Push(token);
                }
                else if (token == "(")
                    operadores.Push(token);
                else if (token == ")")
                {
                    while (operadores.Count > 0 && operadores.Peek() != "(")
                        salida.Add(operadores.Pop());
                    if (operadores.Count > 0)
                        operadores.Pop();
                }
                else
                    salida.Add(token);
            }

            while (operadores.Count > 0)
                salida.Add(operadores.Pop());
            return salida;
        }

        private static string ConvertirInfija(IList<string> postfix)
        {
            var pila = new Stack<string>();
            foreach (string token in postfix)
            {
                if (EsOperador(token))
                {
                    if (pila.Count < 2)
                        return string.Empty;
                    string derecho = pila.Pop();
                    string izquierdo = pila.Pop();
                    pila.Push("(" + izquierdo + " " + token + " " + derecho + ")");
                }
                else
                {
                    pila.Push(token);
                }
            }

            return pila.Count == 1 ? pila.Pop() : string.Empty;
        }

        private static bool EsOperador(string token)
        {
            return token == "+" || token == "-" || token == "*" || token == "/";
        }

        private static int ObtenerPrecedencia(string operador)
        {
            return operador == "+" || operador == "-" ? 1 : 2;
        }

        private static string FormatearPila(Stack<string> pila)
        {
            return "[" + string.Join(", ", pila.Reverse().ToArray()) + "]";
        }

        private sealed class BloqueSi
        {
            public BloqueSi(string condicion, List<string> cuerpo)
            {
                Condicion = condicion;
                Cuerpo = cuerpo;
            }

            public string Condicion { get; private set; }
            public List<string> Cuerpo { get; private set; }
        }

        private enum TipoNotacion
        {
            Triplos,
            Cuadruplos,
            Prefija,
            Postfija,
            Infija
        }

        internal sealed class ResultadoOptimizacion
        {
            public ResultadoOptimizacion(string codigoP, string triplos, string cuadruplos,
                string prefija, string postfija, string infija, string logsP, string logsTriplos,
                string logsCuadruplos, string logsPrefija, string logsPostfija, string logsInfija)
            {
                CodigoP = codigoP;
                Triplos = triplos;
                Cuadruplos = cuadruplos;
                Prefija = prefija;
                Postfija = postfija;
                Infija = infija;
                LogsP = logsP;
                LogsTriplos = logsTriplos;
                LogsCuadruplos = logsCuadruplos;
                LogsPrefija = logsPrefija;
                LogsPostfija = logsPostfija;
                LogsInfija = logsInfija;
            }

            public string CodigoP { get; private set; }
            public string Triplos { get; private set; }
            public string Cuadruplos { get; private set; }
            public string Prefija { get; private set; }
            public string Postfija { get; private set; }
            public string Infija { get; private set; }
            public string LogsP { get; private set; }
            public string LogsTriplos { get; private set; }
            public string LogsCuadruplos { get; private set; }
            public string LogsPrefija { get; private set; }
            public string LogsPostfija { get; private set; }
            public string LogsInfija { get; private set; }
        }

        internal sealed class FilaInfija
        {
            public FilaInfija(string simbolo, string accion, string pila, string resultado)
            {
                Simbolo = simbolo;
                Accion = accion;
                Pila = pila;
                Resultado = resultado;
            }

            public string Simbolo { get; private set; }
            public string Accion { get; private set; }
            public string Pila { get; private set; }
            public string Resultado { get; private set; }
        }
    }
}
