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
            string cuadruplos, string prefija, string postfija, string infija,
            IList<string> logsFuncionesInline = null)
        {
            var variablesMuertas = ObtenerVariablesMuertas(codigoFuente);
            var asignacionesPropias = ObtenerAsignacionesPropias(codigoFuente);
            var inicializacionesMuertas = ObtenerInicializacionesMuertas(codigoFuente);
            var logsP = CrearLogsFuncion(logsFuncionesInline);
            var logsTriplos = CrearLogsFuncion(logsFuncionesInline);
            var logsCuadruplos = CrearLogsFuncion(logsFuncionesInline);
            var logsPrefija = CrearLogsFuncion(logsFuncionesInline);
            var logsPostfija = CrearLogsFuncion(logsFuncionesInline);
            var logsInfija = CrearLogsFuncion(logsFuncionesInline);

            return new ResultadoOptimizacion(
                OptimizarCodigoP(codigoP, variablesMuertas, asignacionesPropias, inicializacionesMuertas, logsP),
                OptimizarAsignaciones(triplos, variablesMuertas, asignacionesPropias, inicializacionesMuertas, TipoNotacion.Triplos, logsTriplos),
                OptimizarAsignaciones(cuadruplos, variablesMuertas, asignacionesPropias, inicializacionesMuertas, TipoNotacion.Cuadruplos, logsCuadruplos),
                OptimizarAsignaciones(prefija, variablesMuertas, asignacionesPropias, inicializacionesMuertas, TipoNotacion.Prefija, logsPrefija),
                OptimizarAsignaciones(postfija, variablesMuertas, asignacionesPropias, inicializacionesMuertas, TipoNotacion.Postfija, logsPostfija),
                OptimizarAsignaciones(infija, variablesMuertas, asignacionesPropias, inicializacionesMuertas, TipoNotacion.Infija, logsInfija),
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

        private static Dictionary<string, string> ObtenerInicializacionesMuertas(string fuente)
        {
            var inicializaciones = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            string[] lineas = (fuente ?? string.Empty).Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');

            for (int indice = 0; indice < lineas.Length; indice++)
            {
                string linea = lineas[indice].Trim();
                var asignacion = Regex.Match(linea,
                    @"^([A-Za-z_][A-Za-z0-9_]*)\s*=\s*(-?\d+(?:\.\d+)?|'[^']*')\s*;?$");
                if (!asignacion.Success)
                    continue;

                string variable = asignacion.Groups[1].Value;
                if (EsSobrescritaAntesDeLeer(lineas, indice + 1, variable))
                    inicializaciones[variable] = asignacion.Groups[2].Value;
            }

            return inicializaciones;
        }

        private static bool EsSobrescritaAntesDeLeer(string[] lineas, int inicio, string variable)
        {
            string patronVariable = @"\b" + Regex.Escape(variable) + @"\b";

            for (int indice = inicio; indice < lineas.Length; indice++)
            {
                string linea = Regex.Replace(lineas[indice], "'[^']*'", string.Empty).Trim();
                if (linea.Length == 0 || Regex.IsMatch(linea, @"^VAR\b", RegexOptions.IgnoreCase))
                    continue;

                if (Regex.IsMatch(linea, @"^REPETIR\b", RegexOptions.IgnoreCase))
                    continue;

                if (Regex.IsMatch(linea, @"^(SI|MIENTRAS)\b", RegexOptions.IgnoreCase) ||
                    Regex.IsMatch(linea, @"^(HASTA|FIN)\b", RegexOptions.IgnoreCase))
                    return false;

                var leer = Regex.Match(linea, @"^LEER\s+([A-Za-z_][A-Za-z0-9_]*)", RegexOptions.IgnoreCase);
                if (leer.Success && string.Equals(leer.Groups[1].Value, variable, StringComparison.OrdinalIgnoreCase))
                    return true;

                var siguienteAsignacion = Regex.Match(linea,
                    @"^([A-Za-z_][A-Za-z0-9_]*)\s*=\s*(.*?)\s*;?$");
                if (siguienteAsignacion.Success &&
                    string.Equals(siguienteAsignacion.Groups[1].Value, variable, StringComparison.OrdinalIgnoreCase))
                {
                    return !Regex.IsMatch(siguienteAsignacion.Groups[2].Value, patronVariable, RegexOptions.IgnoreCase);
                }

                if (Regex.IsMatch(linea, patronVariable, RegexOptions.IgnoreCase))
                    return false;
            }

            return false;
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

        private static string OptimizarCodigoP(string codigo, HashSet<string> variablesMuertas,
            HashSet<string> asignacionesPropias, Dictionary<string, string> inicializacionesMuertas, List<string> logs)
        {
            var lineas = (codigo ?? string.Empty).Replace("\r\n", "\n").Replace('\r', '\n').Split('\n').ToList();
            var salida = new List<string>();
            var inicializacionesEliminadas = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < lineas.Count; i++)
            {
                var carga = Regex.Match(lineas[i].Trim(), @"^lda\s+([A-Za-z_][A-Za-z0-9_]*)$", RegexOptions.IgnoreCase);
                bool variableMuerta = carga.Success && variablesMuertas.Contains(carga.Groups[1].Value);
                bool asignacionPropia = carga.Success && i + 2 < lineas.Count &&
                    asignacionesPropias.Contains(carga.Groups[1].Value) &&
                    Regex.IsMatch(lineas[i + 1].Trim(), "^lod\\s+" + Regex.Escape(carga.Groups[1].Value) + "$", RegexOptions.IgnoreCase) &&
                    Regex.IsMatch(lineas[i + 2].Trim(), @"^sto$", RegexOptions.IgnoreCase);
                string valorInicial;
                bool inicializacionMuerta = carga.Success && i + 2 < lineas.Count &&
                    inicializacionesMuertas.TryGetValue(carga.Groups[1].Value, out valorInicial) &&
                    !inicializacionesEliminadas.Contains(carga.Groups[1].Value) &&
                    Regex.IsMatch(lineas[i + 1].Trim(), "^ldc\\s+" + Regex.Escape(valorInicial) + "$", RegexOptions.IgnoreCase) &&
                    Regex.IsMatch(lineas[i + 2].Trim(), @"^sto$", RegexOptions.IgnoreCase);

                if (variableMuerta || asignacionPropia || inicializacionMuerta)
                {
                    int fin = EncontrarFinAlmacenamientoPuro(lineas, i);

                    if (fin >= 0)
                    {
                        string fragmento = string.Join(" ", lineas.Skip(i).Take(fin - i + 1).Select(linea => linea.Trim()).ToArray());
                        string categoria = variableMuerta ? "Global: eliminación de código muerto" :
                            asignacionPropia ? "Local: eliminación de autoasignación" :
                            "Local: eliminación de inicialización sobrescrita antes de leer";
                        logs.Add(string.Format("Línea Código P {0}: «{1}» -> {2} ({3}).",
                            i + 1, fragmento, categoria, carga.Groups[1].Value));
                        if (inicializacionMuerta)
                            inicializacionesEliminadas.Add(carga.Groups[1].Value);
                        i = fin;
                        continue;
                    }
                }

                salida.Add(lineas[i]);
            }

            return OptimizarBuclesCodigoP(salida, logs);
        }

        private static string OptimizarBuclesCodigoP(List<string> lineas, List<string> logs)
        {
            bool huboCambio;
            do
            {
                huboCambio = false;
                foreach (var bucle in ObtenerBuclesRepetir(lineas))
                {
                    var asignaciones = ObtenerAsignacionesCodigoP(lineas, bucle.Inicio + 1, bucle.Fin - 1);
                    var variablesEscritas = ObtenerVariablesEscritasCodigoP(lineas, bucle.Inicio + 1, bucle.Fin - 1);

                    foreach (var asignacion in asignaciones)
                    {
                        int cantidadEscriturasDestino;
                        if (!variablesEscritas.TryGetValue(asignacion.Destino, out cantidadEscriturasDestino) ||
                            cantidadEscriturasDestino != 1 ||
                            asignacion.Lecturas.Any(variablesEscritas.ContainsKey) ||
                            HayLecturaAntesDeAsignacion(lineas, bucle.Inicio + 1, asignacion.Inicio,
                                asignacion.Destino))
                            continue;

                        string fragmento = string.Join(" ", lineas.Skip(asignacion.Inicio)
                            .Take(asignacion.Fin - asignacion.Inicio + 1)
                            .Select(linea => linea.Trim()).ToArray());
                        int posicionEtiqueta = lineas.FindIndex(linea => Regex.IsMatch(linea.Trim(),
                            @"^lab\s+" + Regex.Escape(bucle.Etiqueta) + @"$", RegexOptions.IgnoreCase));
                        if (posicionEtiqueta < 0)
                            continue;

                        lineas.RemoveRange(asignacion.Inicio, asignacion.Fin - asignacion.Inicio + 1);
                        if (asignacion.Inicio < posicionEtiqueta)
                            posicionEtiqueta -= asignacion.Fin - asignacion.Inicio + 1;
                        lineas.InsertRange(posicionEtiqueta, asignacion.Instrucciones);
                        logs.Add(string.Format(
                            "Línea Código P {0}: «{1}» -> Bucles: movimiento de cálculo invariante fuera de REPETIR ({2}).",
                            asignacion.Inicio + 1, fragmento, asignacion.Destino));
                        huboCambio = true;
                        break;
                    }

                    if (huboCambio)
                        break;
                }
            }
            while (huboCambio);

            return OptimizarMirillaCodigoP(lineas, logs);
        }

        private static List<BucleCodigoP> ObtenerBuclesRepetir(IList<string> lineas)
        {
            var bucles = new List<BucleCodigoP>();
            for (int inicio = 0; inicio < lineas.Count; inicio++)
            {
                var etiqueta = Regex.Match(lineas[inicio].Trim(), @"^lab\s+(\w+)$", RegexOptions.IgnoreCase);
                if (!etiqueta.Success)
                    continue;

                int fin = -1;
                bool contieneControlInterno = false;
                for (int indice = inicio + 1; indice < lineas.Count; indice++)
                {
                    string instruccion = lineas[indice].Trim();
                    var salto = Regex.Match(instruccion, @"^(fjp|ujp)\s+(\w+)$", RegexOptions.IgnoreCase);
                    if (salto.Success && string.Equals(salto.Groups[2].Value, etiqueta.Groups[1].Value,
                        StringComparison.OrdinalIgnoreCase))
                    {
                        if (salto.Groups[1].Value.Equals("fjp", StringComparison.OrdinalIgnoreCase))
                            fin = indice;
                        break;
                    }

                    if (Regex.IsMatch(instruccion, @"^(lab|fjp|ujp)\b", RegexOptions.IgnoreCase))
                        contieneControlInterno = true;
                }

                if (fin >= 0 && !contieneControlInterno)
                    bucles.Add(new BucleCodigoP(inicio, fin, etiqueta.Groups[1].Value));
            }

            return bucles;
        }

        private static List<AsignacionCodigoP> ObtenerAsignacionesCodigoP(IList<string> lineas, int inicio, int fin)
        {
            var asignaciones = new List<AsignacionCodigoP>();
            for (int indice = inicio; indice <= fin; indice++)
            {
                var destino = Regex.Match(lineas[indice].Trim(), @"^lda\s+([A-Za-z_][A-Za-z0-9_]*)$",
                    RegexOptions.IgnoreCase);
                if (!destino.Success)
                    continue;

                var instrucciones = new List<string> { lineas[indice] };
                var lecturas = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                int profundidadPila = 0;
                int operaciones = 0;
                bool expresionPura = true;
                int almacen = -1;

                for (int cursor = indice + 1; cursor <= fin; cursor++)
                {
                    string instruccion = lineas[cursor].Trim();
                    if (Regex.IsMatch(instruccion, @"^sto$", RegexOptions.IgnoreCase))
                    {
                        almacen = cursor;
                        instrucciones.Add(lineas[cursor]);
                        break;
                    }

                    var carga = Regex.Match(instruccion, @"^(lod|ldc)\s+(.+)$", RegexOptions.IgnoreCase);
                    if (carga.Success)
                    {
                        profundidadPila++;
                        if (carga.Groups[1].Value.Equals("lod", StringComparison.OrdinalIgnoreCase))
                            lecturas.Add(carga.Groups[2].Value);
                        instrucciones.Add(lineas[cursor]);
                        continue;
                    }

                    if (Regex.IsMatch(instruccion, @"^(adi|sbi|mli)$", RegexOptions.IgnoreCase) &&
                        profundidadPila >= 2)
                    {
                        profundidadPila--;
                        operaciones++;
                        instrucciones.Add(lineas[cursor]);
                        continue;
                    }

                    expresionPura = false;
                    break;
                }

                if (almacen >= 0 && expresionPura && operaciones > 0 && profundidadPila == 1)
                {
                    asignaciones.Add(new AsignacionCodigoP(indice, almacen, destino.Groups[1].Value,
                        instrucciones, lecturas));
                    indice = almacen;
                }
            }

            return asignaciones;
        }

        private static Dictionary<string, int> ObtenerVariablesEscritasCodigoP(IList<string> lineas, int inicio, int fin)
        {
            var variables = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            for (int indice = inicio; indice <= fin; indice++)
            {
                var destino = Regex.Match(lineas[indice].Trim(), @"^lda\s+([A-Za-z_][A-Za-z0-9_]*)$",
                    RegexOptions.IgnoreCase);
                if (!destino.Success)
                    continue;

                for (int cursor = indice + 1; cursor <= fin; cursor++)
                {
                    string instruccion = lineas[cursor].Trim();
                    if (Regex.IsMatch(instruccion, @"^sto$", RegexOptions.IgnoreCase))
                    {
                        string variable = destino.Groups[1].Value;
                        int cantidad;
                        variables.TryGetValue(variable, out cantidad);
                        variables[variable] = cantidad + 1;
                        indice = cursor;
                        break;
                    }

                    if (Regex.IsMatch(instruccion, @"^(lda|lab|fjp|ujp)\b", RegexOptions.IgnoreCase))
                        break;
                }
            }

            return variables;
        }

        private static bool HayLecturaAntesDeAsignacion(IList<string> lineas, int inicio, int fin, string variable)
        {
            string patron = @"^lod\s+" + Regex.Escape(variable) + @"$";
            for (int indice = inicio; indice < fin; indice++)
            {
                if (Regex.IsMatch(lineas[indice].Trim(), patron, RegexOptions.IgnoreCase))
                    return true;
            }

            return false;
        }

        private static string OptimizarMirillaCodigoP(List<string> lineas, List<string> logs)
        {
            bool huboCambio;
            do
            {
                huboCambio = false;
                for (int indice = 0; indice < lineas.Count; indice++)
                {
                    if (indice + 2 < lineas.Count)
                    {
                        var primero = Regex.Match(lineas[indice].Trim(), @"^ldc\s+(-?\d+)$", RegexOptions.IgnoreCase);
                        var segundo = Regex.Match(lineas[indice + 1].Trim(), @"^ldc\s+(-?\d+)$", RegexOptions.IgnoreCase);
                        string operacion = lineas[indice + 2].Trim();
                        int izquierdo;
                        int derecho;
                        if (primero.Success && segundo.Success &&
                            int.TryParse(primero.Groups[1].Value, out izquierdo) &&
                            int.TryParse(segundo.Groups[1].Value, out derecho) &&
                            (operacion.Equals("adi", StringComparison.OrdinalIgnoreCase) ||
                             operacion.Equals("sbi", StringComparison.OrdinalIgnoreCase) ||
                             operacion.Equals("mli", StringComparison.OrdinalIgnoreCase)))
                        {
                            long resultado = operacion.Equals("adi", StringComparison.OrdinalIgnoreCase)
                                ? (long)izquierdo + derecho
                                : operacion.Equals("sbi", StringComparison.OrdinalIgnoreCase)
                                    ? (long)izquierdo - derecho
                                    : (long)izquierdo * derecho;
                            if (resultado >= int.MinValue && resultado <= int.MaxValue)
                            {
                                string fragmento = string.Join(" ", lineas.Skip(indice).Take(3)
                                    .Select(linea => linea.Trim()).ToArray());
                                lineas[indice] = "ldc " + resultado;
                                lineas.RemoveRange(indice + 1, 2);
                                logs.Add(string.Format(
                                    "Línea Código P {0}: «{1}» -> Mirilla: plegado de constantes (ldc {2}).",
                                    indice + 1, fragmento, resultado));
                                huboCambio = true;
                                break;
                            }
                        }
                    }

                    if (indice + 1 >= lineas.Count)
                        continue;

                    var salto = Regex.Match(lineas[indice].Trim(), @"^ujp\s+(\w+)$", RegexOptions.IgnoreCase);
                    var etiquetaSiguiente = Regex.Match(lineas[indice + 1].Trim(), @"^lab\s+(\w+)$", RegexOptions.IgnoreCase);
                    if (salto.Success && etiquetaSiguiente.Success &&
                        string.Equals(salto.Groups[1].Value, etiquetaSiguiente.Groups[1].Value,
                            StringComparison.OrdinalIgnoreCase))
                    {
                        logs.Add(string.Format(
                            "Línea Código P {0}: «ujp {1}» -> Mirilla: eliminación de salto incondicional a la etiqueta siguiente.",
                            indice + 1, salto.Groups[1].Value));
                        lineas.RemoveAt(indice);
                        huboCambio = true;
                        break;
                    }

                    var etiquetaActual = Regex.Match(lineas[indice].Trim(), @"^lab\s+(\w+)$", RegexOptions.IgnoreCase);
                    if (etiquetaActual.Success && etiquetaSiguiente.Success &&
                        string.Equals(etiquetaActual.Groups[1].Value, etiquetaSiguiente.Groups[1].Value,
                            StringComparison.OrdinalIgnoreCase))
                    {
                        logs.Add(string.Format("Línea Código P {0}: «{1}» -> Mirilla: etiqueta duplicada eliminada.",
                            indice + 2, lineas[indice + 1].Trim()));
                        lineas.RemoveAt(indice + 1);
                        huboCambio = true;
                        break;
                    }
                }
            }
            while (huboCambio);

            return OptimizarMirilla(lineas);
        }

        private static int EncontrarFinAlmacenamientoPuro(IList<string> lineas, int inicio)
        {
            int indice = inicio + 1;
            while (indice < lineas.Count && EsInstruccionPura(lineas[indice].Trim()))
                indice++;

            return indice < lineas.Count && Regex.IsMatch(lineas[indice].Trim(), @"^sto$", RegexOptions.IgnoreCase)
                ? indice
                : -1;
        }

        private static bool EsInstruccionPura(string instruccion)
        {
            return Regex.IsMatch(instruccion, @"^(lod|ldc)\s+.+$", RegexOptions.IgnoreCase) ||
                Regex.IsMatch(instruccion, @"^(adi|sbi|mli|dvi|gri|geq|les|leq|neq|eql|and|orr|not)$", RegexOptions.IgnoreCase);
        }

        private static string OptimizarAsignaciones(string texto, HashSet<string> variablesMuertas,
            HashSet<string> asignacionesPropias, Dictionary<string, string> inicializacionesMuertas,
            TipoNotacion tipo, List<string> logs)
        {
            var variablesARevisar = new HashSet<string>(variablesMuertas, StringComparer.OrdinalIgnoreCase);
            variablesARevisar.UnionWith(asignacionesPropias);
            var resultado = new List<string>();
            var inicializacionesEliminadas = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            string[] lineas = (texto ?? string.Empty).Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
            for (int indice = 0; indice < lineas.Length; indice++)
            {
                string linea = lineas[indice];
                bool eliminar = false;
                string variableEliminada = null;
                bool variableMuerta = false;
                bool inicializacionMuerta = false;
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
                {
                    foreach (var inicializacion in inicializacionesMuertas)
                    {
                        if (inicializacionesEliminadas.Contains(inicializacion.Key) ||
                            !CoincideInicializacion(linea.Trim(), inicializacion.Key, inicializacion.Value, tipo))
                            continue;

                        eliminar = true;
                        inicializacionMuerta = true;
                        variableEliminada = inicializacion.Key;
                        inicializacionesEliminadas.Add(inicializacion.Key);
                        break;
                    }
                }

                if (!eliminar)
                    resultado.Add(linea);
                else
                {
                    string categoria = variableMuerta ? "Global: eliminación de código muerto" :
                        inicializacionMuerta ? "Local: eliminación de inicialización sobrescrita antes de leer" :
                        "Local: eliminación de autoasignación";
                    logs.Add(string.Format("Línea {0} ({1}): «{2}» -> {3} ({4}).",
                        tipo, indice + 1, linea.Trim(), categoria, variableEliminada));
                }
            }

            return OptimizarMirilla(resultado);
        }

        private static bool CoincideInicializacion(string linea, string variable, string valor, TipoNotacion tipo)
        {
            string id = Regex.Escape(variable);
            string literal = Regex.Escape(valor);
            switch (tipo)
            {
                case TipoNotacion.Triplos:
                case TipoNotacion.Cuadruplos:
                case TipoNotacion.Infija:
                    return Regex.IsMatch(linea, "^" + id + "\\s*=\\s*" + literal + "\\s*$");
                case TipoNotacion.Prefija:
                    return Regex.IsMatch(linea, "^=\\s+" + id + "\\s+" + literal + "\\s*$");
                case TipoNotacion.Postfija:
                    return Regex.IsMatch(linea, "^" + id + "\\s+" + literal + "\\s*=$");
                default:
                    return false;
            }
        }

        private static string OptimizarMirilla(IEnumerable<string> lineas)
        {
            return string.Join(Environment.NewLine,
                lineas.Where(linea => !string.IsNullOrWhiteSpace(linea)).ToArray()).Trim();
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

        private static List<string> CrearLogsFuncion(IList<string> logsFuncionesInline)
        {
            return logsFuncionesInline == null
                ? new List<string>()
                : new List<string>(logsFuncionesInline);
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

        private sealed class BucleCodigoP
        {
            public BucleCodigoP(int inicio, int fin, string etiqueta)
            {
                Inicio = inicio;
                Fin = fin;
                Etiqueta = etiqueta;
            }

            public int Inicio { get; private set; }
            public int Fin { get; private set; }
            public string Etiqueta { get; private set; }
        }

        private sealed class AsignacionCodigoP
        {
            public AsignacionCodigoP(int inicio, int fin, string destino, List<string> instrucciones,
                HashSet<string> lecturas)
            {
                Inicio = inicio;
                Fin = fin;
                Destino = destino;
                Instrucciones = instrucciones;
                Lecturas = lecturas;
            }

            public int Inicio { get; private set; }
            public int Fin { get; private set; }
            public string Destino { get; private set; }
            public List<string> Instrucciones { get; private set; }
            public HashSet<string> Lecturas { get; private set; }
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
