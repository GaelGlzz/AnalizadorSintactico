using System;
using System.Drawing;
using System.Windows.Forms;

namespace AnalizadorSintactico
{
    internal sealed class ResumenCostos : Form
    {
        public ResumenCostos(Costo.ComparacionCosto[] comparaciones)
        {
            if (comparaciones == null)
                throw new ArgumentNullException(nameof(comparaciones));

            Text = "Resumen comparativo de costos";
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(1080, 500);
            MinimumSize = new Size(900, 420);

            var titulo = new Label
            {
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                Location = new Point(12, 8),
                Height = 68,
                Width = 1048,
                Padding = new Padding(12, 8, 12, 4),
                Text = CrearResumenPrincipal(comparaciones),
                TextAlign = ContentAlignment.MiddleLeft
            };
            var tabla = CrearTabla();
            tabla.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tabla.Location = new Point(12, 82);
            tabla.Size = new Size(1056, 406);
            Controls.Add(titulo);
            Controls.Add(tabla);

            foreach (var comparacion in comparaciones)
            {
                tabla.Rows.Add(
                    comparacion.Representacion,
                    comparacion.Antes.CiclosEstimados,
                    comparacion.Despues.CiclosEstimados,
                    FormatearPorcentaje(comparacion.MejoraCiclos),
                    comparacion.Antes.AccesosMemoria,
                    comparacion.Despues.AccesosMemoria,
                    FormatearPorcentaje(comparacion.MejoraMemoria),
                    comparacion.Antes.BytesCodigo,
                    comparacion.Despues.BytesCodigo,
                    FormatearPorcentaje(comparacion.MejoraTamano));
            }

        }

        private static DataGridView CrearTabla()
        {
            var tabla = new DataGridView
            {
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Dock = DockStyle.Fill,
                ReadOnly = true,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };

            tabla.Columns.Add("Representacion", "Representación");
            tabla.Columns.Add("CiclosAntes", "Ciclos estimados antes");
            tabla.Columns.Add("CiclosDespues", "Ciclos estimados después");
            tabla.Columns.Add("AhorroCiclos", "% mejora ciclos");
            tabla.Columns.Add("MemoriaAntes", "Accesos antes");
            tabla.Columns.Add("MemoriaDespues", "Accesos después");
            tabla.Columns.Add("AhorroMemoria", "% mejora accesos");
            tabla.Columns.Add("BytesAntes", "Bytes código antes");
            tabla.Columns.Add("BytesDespues", "Bytes código después");
            tabla.Columns.Add("AhorroBytes", "% mejora tamaño");

            tabla.Columns[0].FillWeight = 125;
            for (int i = 1; i < tabla.Columns.Count; i++)
                tabla.Columns[i].FillWeight = i >= 7 ? 90 : 100;

            return tabla;
        }

        private static string CrearResumenPrincipal(Costo.ComparacionCosto[] comparaciones)
        {
            Costo.ComparacionCosto codigoP = null;
            foreach (var comparacion in comparaciones)
            {
                if (string.Equals(comparacion.Representacion, "Código P", StringComparison.OrdinalIgnoreCase))
                {
                    codigoP = comparacion;
                    break;
                }
            }

            if (codigoP == null)
                return "Comparación del código intermedio: original frente a optimizado.";

            return string.Format(
                "Comparación del código intermedio original y optimizado. Código P: mejora estimada de {0} en operaciones/ciclos unitarios, {1} en accesos a memoria y {2} en tamaño del texto generado.",
                FormatearPorcentaje(codigoP.MejoraCiclos),
                FormatearPorcentaje(codigoP.MejoraMemoria),
                FormatearPorcentaje(codigoP.MejoraTamano));
        }

        private static string FormatearPorcentaje(double porcentaje)
        {
            return porcentaje.ToString("0.##") + "%";
        }
    }
}
