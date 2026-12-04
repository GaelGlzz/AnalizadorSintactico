using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AnalizadorSintactico
{
    public partial class Optimizacion : Form
    {
        private readonly string[] codigoOriginal = new string[6];
        private readonly string[] codigoOptimizado = new string[6];

        public Optimizacion()
        {
            InitializeComponent();
            btnResumenCostos.Click += btnResumenCostos_Click;
            rtCodigoPOpt.ReadOnly = true;
            rtTresDireccionesTriplosOpt.ReadOnly = true;
            rtTresDireccionesCuadruplosOpt.ReadOnly = true;
            rtPrefijaOpt.ReadOnly = true;
            rtPostfijaOpt.ReadOnly = true;
            rtInfijaOpt.ReadOnly = true;
            rtLogsP.ReadOnly = true;
            rtLogsT.ReadOnly = true;
            rtLogsC.ReadOnly = true;
            rtLogsPre.ReadOnly = true;
            rtLogsPost.ReadOnly = true;
            rtLogsInf.ReadOnly = true;
            rtPCosto.ReadOnly = true;
            rtTCosto.ReadOnly = true;
            rtCCosto.ReadOnly = true;
            rtPreCosto.ReadOnly = true;
            rtPosCosto.ReadOnly = true;
            rtInfCosto.ReadOnly = true;
        }

        internal void CargarResultados(GeneradorOptimizacion.ResultadoOptimizacion resultado,
            string codigoPOriginal, string triplosOriginal, string cuadruplosOriginal,
            string prefijaOriginal, string postfijaOriginal, string infijaOriginal)
        {
            if (resultado == null)
                throw new ArgumentNullException(nameof(resultado));

            codigoOptimizado[0] = resultado.CodigoP;
            codigoOptimizado[1] = resultado.Triplos;
            codigoOptimizado[2] = resultado.Cuadruplos;
            codigoOptimizado[3] = resultado.Prefija;
            codigoOptimizado[4] = resultado.Postfija;
            codigoOptimizado[5] = resultado.Infija;
            rtCodigoPOpt.Text = Costo.NumerarLineas(codigoOptimizado[0]);
            rtTresDireccionesTriplosOpt.Text = Costo.NumerarLineas(codigoOptimizado[1]);
            rtTresDireccionesCuadruplosOpt.Text = Costo.NumerarLineas(codigoOptimizado[2]);
            rtPrefijaOpt.Text = Costo.NumerarLineas(codigoOptimizado[3]);
            rtPostfijaOpt.Text = Costo.NumerarLineas(codigoOptimizado[4]);
            rtInfijaOpt.Text = Costo.NumerarLineas(codigoOptimizado[5]);
            rtLogsP.Text = resultado.LogsP;
            rtLogsT.Text = resultado.LogsTriplos;
            rtLogsC.Text = resultado.LogsCuadruplos;
            rtLogsPre.Text = resultado.LogsPrefija;
            rtLogsPost.Text = resultado.LogsPostfija;
            rtLogsInf.Text = resultado.LogsInfija;

            rtPCosto.Text = Costo.CalcularCodigoP(codigoOptimizado[0]);
            rtTCosto.Text = Costo.CalcularTresDirecciones(codigoOptimizado[1]);
            rtCCosto.Text = Costo.CalcularTresDirecciones(codigoOptimizado[2]);
            rtPreCosto.Text = Costo.CalcularNotacion(codigoOptimizado[3]);
            rtPosCosto.Text = Costo.CalcularNotacion(codigoOptimizado[4]);
            rtInfCosto.Text = Costo.CalcularNotacion(codigoOptimizado[5]);

            codigoOriginal[0] = codigoPOriginal;
            codigoOriginal[1] = triplosOriginal;
            codigoOriginal[2] = cuadruplosOriginal;
            codigoOriginal[3] = prefijaOriginal;
            codigoOriginal[4] = postfijaOriginal;
            codigoOriginal[5] = infijaOriginal;
        }

        private void btnResumenCostos_Click(object sender, EventArgs e)
        {
            var comparaciones = new[]
            {
                Costo.Comparar("Código P", codigoOriginal[0], codigoOptimizado[0], true),
                Costo.Comparar("Triplos", codigoOriginal[1], codigoOptimizado[1], false),
                Costo.Comparar("Cuádruplos", codigoOriginal[2], codigoOptimizado[2], false),
                Costo.Comparar("Notación prefija", codigoOriginal[3], codigoOptimizado[3], false),
                Costo.Comparar("Notación postfija", codigoOriginal[4], codigoOptimizado[4], false),
                Costo.Comparar("Notación infija", codigoOriginal[5], codigoOptimizado[5], false)
            };

            new ResumenCostos(comparaciones).Show(this);
        }
    }
}
