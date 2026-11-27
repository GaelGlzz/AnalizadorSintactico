namespace AnalizadorSintactico
{
    partial class Optimizacion
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.tabIntermedio = new System.Windows.Forms.TabControl();
            this.tabCodigoP = new System.Windows.Forms.TabPage();
            this.label5 = new System.Windows.Forms.Label();
            this.rtLogsP = new System.Windows.Forms.RichTextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.rtCodigoPOpt = new System.Windows.Forms.RichTextBox();
            this.tabTriplos = new System.Windows.Forms.TabPage();
            this.label6 = new System.Windows.Forms.Label();
            this.rtLogsT = new System.Windows.Forms.RichTextBox();
            this.rtTresDireccionesTriplosOpt = new System.Windows.Forms.RichTextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.tabCuadruplos = new System.Windows.Forms.TabPage();
            this.label7 = new System.Windows.Forms.Label();
            this.rtLogsC = new System.Windows.Forms.RichTextBox();
            this.lblTresDireccionesCuadruplos = new System.Windows.Forms.Label();
            this.rtTresDireccionesCuadruplosOpt = new System.Windows.Forms.RichTextBox();
            this.tabPrefija = new System.Windows.Forms.TabPage();
            this.label8 = new System.Windows.Forms.Label();
            this.rtLogsPre = new System.Windows.Forms.RichTextBox();
            this.lblPrefijaResultado = new System.Windows.Forms.Label();
            this.rtPrefijaOpt = new System.Windows.Forms.RichTextBox();
            this.tabPostfija = new System.Windows.Forms.TabPage();
            this.label9 = new System.Windows.Forms.Label();
            this.rtLogsPost = new System.Windows.Forms.RichTextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.rtPostfijaOpt = new System.Windows.Forms.RichTextBox();
            this.tabInfija = new System.Windows.Forms.TabPage();
            this.label10 = new System.Windows.Forms.Label();
            this.rtLogsInf = new System.Windows.Forms.RichTextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.rtInfijaOpt = new System.Windows.Forms.RichTextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.rtPCosto = new System.Windows.Forms.RichTextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.rtTCosto = new System.Windows.Forms.RichTextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.rtCCosto = new System.Windows.Forms.RichTextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.rtPreCosto = new System.Windows.Forms.RichTextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.rtPosCosto = new System.Windows.Forms.RichTextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.rtInfCosto = new System.Windows.Forms.RichTextBox();
            this.btnResumenCostos = new System.Windows.Forms.Button();
            this.tabIntermedio.SuspendLayout();
            this.tabCodigoP.SuspendLayout();
            this.tabTriplos.SuspendLayout();
            this.tabCuadruplos.SuspendLayout();
            this.tabPrefija.SuspendLayout();
            this.tabPostfija.SuspendLayout();
            this.tabInfija.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabIntermedio
            // 
            this.tabIntermedio.Controls.Add(this.tabCodigoP);
            this.tabIntermedio.Controls.Add(this.tabTriplos);
            this.tabIntermedio.Controls.Add(this.tabCuadruplos);
            this.tabIntermedio.Controls.Add(this.tabPrefija);
            this.tabIntermedio.Controls.Add(this.tabPostfija);
            this.tabIntermedio.Controls.Add(this.tabInfija);
            this.tabIntermedio.Location = new System.Drawing.Point(12, 12);
            this.tabIntermedio.Name = "tabIntermedio";
            this.tabIntermedio.SelectedIndex = 0;
            this.tabIntermedio.Size = new System.Drawing.Size(524, 410);
            this.tabIntermedio.TabIndex = 1;
            // 
            // tabCodigoP
            // 
            this.tabCodigoP.Controls.Add(this.label11);
            this.tabCodigoP.Controls.Add(this.rtPCosto);
            this.tabCodigoP.Controls.Add(this.label5);
            this.tabCodigoP.Controls.Add(this.rtLogsP);
            this.tabCodigoP.Controls.Add(this.label1);
            this.tabCodigoP.Controls.Add(this.rtCodigoPOpt);
            this.tabCodigoP.Location = new System.Drawing.Point(4, 22);
            this.tabCodigoP.Name = "tabCodigoP";
            this.tabCodigoP.Padding = new System.Windows.Forms.Padding(3);
            this.tabCodigoP.Size = new System.Drawing.Size(516, 387);
            this.tabCodigoP.TabIndex = 0;
            this.tabCodigoP.Text = "Código P";
            this.tabCodigoP.UseVisualStyleBackColor = true;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(251, 9);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(30, 13);
            this.label5.TabIndex = 4;
            this.label5.Text = "Logs";
            // 
            // rtLogsP
            // 
            this.rtLogsP.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(225)))), ((int)(((byte)(235)))));
            this.rtLogsP.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rtLogsP.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(50)))), ((int)(((byte)(70)))));
            this.rtLogsP.Location = new System.Drawing.Point(254, 29);
            this.rtLogsP.Name = "rtLogsP";
            this.rtLogsP.ReadOnly = true;
            this.rtLogsP.Size = new System.Drawing.Size(242, 149);
            this.rtLogsP.TabIndex = 3;
            this.rtLogsP.Text = "";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(103, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Código P optimizado";
            // 
            // rtCodigoPOpt
            // 
            this.rtCodigoPOpt.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(225)))), ((int)(((byte)(235)))));
            this.rtCodigoPOpt.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rtCodigoPOpt.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(50)))), ((int)(((byte)(70)))));
            this.rtCodigoPOpt.Location = new System.Drawing.Point(6, 29);
            this.rtCodigoPOpt.Name = "rtCodigoPOpt";
            this.rtCodigoPOpt.ReadOnly = true;
            this.rtCodigoPOpt.Size = new System.Drawing.Size(242, 352);
            this.rtCodigoPOpt.TabIndex = 1;
            this.rtCodigoPOpt.Text = "";
            // 
            // tabTriplos
            // 
            this.tabTriplos.Controls.Add(this.label12);
            this.tabTriplos.Controls.Add(this.rtTCosto);
            this.tabTriplos.Controls.Add(this.label6);
            this.tabTriplos.Controls.Add(this.rtLogsT);
            this.tabTriplos.Controls.Add(this.rtTresDireccionesTriplosOpt);
            this.tabTriplos.Controls.Add(this.label2);
            this.tabTriplos.Location = new System.Drawing.Point(4, 22);
            this.tabTriplos.Name = "tabTriplos";
            this.tabTriplos.Padding = new System.Windows.Forms.Padding(3);
            this.tabTriplos.Size = new System.Drawing.Size(516, 387);
            this.tabTriplos.TabIndex = 1;
            this.tabTriplos.Text = "Triplos";
            this.tabTriplos.UseVisualStyleBackColor = true;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(245, 13);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(30, 13);
            this.label6.TabIndex = 5;
            this.label6.Text = "Logs";
            // 
            // rtLogsT
            // 
            this.rtLogsT.Location = new System.Drawing.Point(248, 29);
            this.rtLogsT.Name = "rtLogsT";
            this.rtLogsT.Size = new System.Drawing.Size(233, 152);
            this.rtLogsT.TabIndex = 4;
            this.rtLogsT.Text = "";
            // 
            // rtTresDireccionesTriplosOpt
            // 
            this.rtTresDireccionesTriplosOpt.Location = new System.Drawing.Point(9, 29);
            this.rtTresDireccionesTriplosOpt.Name = "rtTresDireccionesTriplosOpt";
            this.rtTresDireccionesTriplosOpt.Size = new System.Drawing.Size(233, 352);
            this.rtTresDireccionesTriplosOpt.TabIndex = 3;
            this.rtTresDireccionesTriplosOpt.Text = "";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(6, 13);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(185, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Código de tres direcciones optimizado";
            // 
            // tabCuadruplos
            // 
            this.tabCuadruplos.Controls.Add(this.label13);
            this.tabCuadruplos.Controls.Add(this.rtCCosto);
            this.tabCuadruplos.Controls.Add(this.label7);
            this.tabCuadruplos.Controls.Add(this.rtLogsC);
            this.tabCuadruplos.Controls.Add(this.lblTresDireccionesCuadruplos);
            this.tabCuadruplos.Controls.Add(this.rtTresDireccionesCuadruplosOpt);
            this.tabCuadruplos.Location = new System.Drawing.Point(4, 22);
            this.tabCuadruplos.Name = "tabCuadruplos";
            this.tabCuadruplos.Size = new System.Drawing.Size(516, 387);
            this.tabCuadruplos.TabIndex = 2;
            this.tabCuadruplos.Text = "Cuádruplos";
            this.tabCuadruplos.UseVisualStyleBackColor = true;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(249, 11);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(30, 13);
            this.label7.TabIndex = 7;
            this.label7.Text = "Logs";
            // 
            // rtLogsC
            // 
            this.rtLogsC.Location = new System.Drawing.Point(252, 27);
            this.rtLogsC.Name = "rtLogsC";
            this.rtLogsC.Size = new System.Drawing.Size(233, 156);
            this.rtLogsC.TabIndex = 6;
            this.rtLogsC.Text = "";
            // 
            // lblTresDireccionesCuadruplos
            // 
            this.lblTresDireccionesCuadruplos.AutoSize = true;
            this.lblTresDireccionesCuadruplos.Location = new System.Drawing.Point(14, 11);
            this.lblTresDireccionesCuadruplos.Name = "lblTresDireccionesCuadruplos";
            this.lblTresDireccionesCuadruplos.Size = new System.Drawing.Size(185, 13);
            this.lblTresDireccionesCuadruplos.TabIndex = 4;
            this.lblTresDireccionesCuadruplos.Text = "Código de tres direcciones optimizado";
            // 
            // rtTresDireccionesCuadruplosOpt
            // 
            this.rtTresDireccionesCuadruplosOpt.Location = new System.Drawing.Point(6, 27);
            this.rtTresDireccionesCuadruplosOpt.Name = "rtTresDireccionesCuadruplosOpt";
            this.rtTresDireccionesCuadruplosOpt.Size = new System.Drawing.Size(240, 357);
            this.rtTresDireccionesCuadruplosOpt.TabIndex = 3;
            this.rtTresDireccionesCuadruplosOpt.Text = "";
            // 
            // tabPrefija
            // 
            this.tabPrefija.Controls.Add(this.label14);
            this.tabPrefija.Controls.Add(this.rtPreCosto);
            this.tabPrefija.Controls.Add(this.label8);
            this.tabPrefija.Controls.Add(this.rtLogsPre);
            this.tabPrefija.Controls.Add(this.lblPrefijaResultado);
            this.tabPrefija.Controls.Add(this.rtPrefijaOpt);
            this.tabPrefija.Location = new System.Drawing.Point(4, 22);
            this.tabPrefija.Name = "tabPrefija";
            this.tabPrefija.Size = new System.Drawing.Size(516, 427);
            this.tabPrefija.TabIndex = 4;
            this.tabPrefija.Text = "Notación Prefija";
            this.tabPrefija.UseVisualStyleBackColor = true;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(250, 12);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(30, 13);
            this.label8.TabIndex = 7;
            this.label8.Text = "Logs";
            // 
            // rtLogsPre
            // 
            this.rtLogsPre.Location = new System.Drawing.Point(253, 28);
            this.rtLogsPre.Name = "rtLogsPre";
            this.rtLogsPre.Size = new System.Drawing.Size(233, 156);
            this.rtLogsPre.TabIndex = 6;
            this.rtLogsPre.Text = "";
            // 
            // lblPrefijaResultado
            // 
            this.lblPrefijaResultado.AutoSize = true;
            this.lblPrefijaResultado.Location = new System.Drawing.Point(12, 12);
            this.lblPrefijaResultado.Name = "lblPrefijaResultado";
            this.lblPrefijaResultado.Size = new System.Drawing.Size(86, 13);
            this.lblPrefijaResultado.TabIndex = 3;
            this.lblPrefijaResultado.Text = "Resultado prefija";
            // 
            // rtPrefijaOpt
            // 
            this.rtPrefijaOpt.Location = new System.Drawing.Point(6, 28);
            this.rtPrefijaOpt.Name = "rtPrefijaOpt";
            this.rtPrefijaOpt.Size = new System.Drawing.Size(241, 356);
            this.rtPrefijaOpt.TabIndex = 2;
            this.rtPrefijaOpt.Text = "";
            // 
            // tabPostfija
            // 
            this.tabPostfija.Controls.Add(this.label15);
            this.tabPostfija.Controls.Add(this.rtPosCosto);
            this.tabPostfija.Controls.Add(this.label9);
            this.tabPostfija.Controls.Add(this.rtLogsPost);
            this.tabPostfija.Controls.Add(this.label3);
            this.tabPostfija.Controls.Add(this.rtPostfijaOpt);
            this.tabPostfija.Location = new System.Drawing.Point(4, 22);
            this.tabPostfija.Name = "tabPostfija";
            this.tabPostfija.Size = new System.Drawing.Size(516, 387);
            this.tabPostfija.TabIndex = 3;
            this.tabPostfija.Text = "Notación Postfija";
            this.tabPostfija.UseVisualStyleBackColor = true;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(248, 12);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(30, 13);
            this.label9.TabIndex = 9;
            this.label9.Text = "Logs";
            // 
            // rtLogsPost
            // 
            this.rtLogsPost.Location = new System.Drawing.Point(251, 28);
            this.rtLogsPost.Name = "rtLogsPost";
            this.rtLogsPost.Size = new System.Drawing.Size(233, 152);
            this.rtLogsPost.TabIndex = 8;
            this.rtLogsPost.Text = "";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(13, 12);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(144, 13);
            this.label3.TabIndex = 7;
            this.label3.Text = "Resultado postfija optimizado";
            // 
            // rtPostfijaOpt
            // 
            this.rtPostfijaOpt.Location = new System.Drawing.Point(6, 28);
            this.rtPostfijaOpt.Name = "rtPostfijaOpt";
            this.rtPostfijaOpt.Size = new System.Drawing.Size(239, 353);
            this.rtPostfijaOpt.TabIndex = 6;
            this.rtPostfijaOpt.Text = "";
            // 
            // tabInfija
            // 
            this.tabInfija.Controls.Add(this.label16);
            this.tabInfija.Controls.Add(this.rtInfCosto);
            this.tabInfija.Controls.Add(this.label10);
            this.tabInfija.Controls.Add(this.rtLogsInf);
            this.tabInfija.Controls.Add(this.label4);
            this.tabInfija.Controls.Add(this.rtInfijaOpt);
            this.tabInfija.Location = new System.Drawing.Point(4, 22);
            this.tabInfija.Name = "tabInfija";
            this.tabInfija.Padding = new System.Windows.Forms.Padding(3);
            this.tabInfija.Size = new System.Drawing.Size(516, 387);
            this.tabInfija.TabIndex = 5;
            this.tabInfija.Text = "Notación Infiija";
            this.tabInfija.UseVisualStyleBackColor = true;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(254, 9);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(30, 13);
            this.label10.TabIndex = 11;
            this.label10.Text = "Logs";
            // 
            // rtLogsInf
            // 
            this.rtLogsInf.Location = new System.Drawing.Point(257, 25);
            this.rtLogsInf.Name = "rtLogsInf";
            this.rtLogsInf.Size = new System.Drawing.Size(233, 153);
            this.rtLogsInf.TabIndex = 10;
            this.rtLogsInf.Text = "";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(12, 9);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(132, 13);
            this.label4.TabIndex = 9;
            this.label4.Text = "Resultado infija optimizado";
            // 
            // rtInfijaOpt
            // 
            this.rtInfijaOpt.Location = new System.Drawing.Point(5, 25);
            this.rtInfijaOpt.Name = "rtInfijaOpt";
            this.rtInfijaOpt.Size = new System.Drawing.Size(246, 353);
            this.rtInfijaOpt.TabIndex = 8;
            this.rtInfijaOpt.Text = "";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(254, 181);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(98, 13);
            this.label11.TabIndex = 6;
            this.label11.Text = "Costo de ejecución";
            // 
            // rtPCosto
            // 
            this.rtPCosto.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(225)))), ((int)(((byte)(235)))));
            this.rtPCosto.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rtPCosto.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(50)))), ((int)(((byte)(70)))));
            this.rtPCosto.Location = new System.Drawing.Point(254, 197);
            this.rtPCosto.Name = "rtPCosto";
            this.rtPCosto.ReadOnly = true;
            this.rtPCosto.Size = new System.Drawing.Size(242, 184);
            this.rtPCosto.TabIndex = 5;
            this.rtPCosto.Text = "";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(245, 184);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(98, 13);
            this.label12.TabIndex = 7;
            this.label12.Text = "Costo de ejecución";
            // 
            // rtTCosto
            // 
            this.rtTCosto.Location = new System.Drawing.Point(248, 200);
            this.rtTCosto.Name = "rtTCosto";
            this.rtTCosto.Size = new System.Drawing.Size(233, 181);
            this.rtTCosto.TabIndex = 6;
            this.rtTCosto.Text = "";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(249, 187);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(98, 13);
            this.label13.TabIndex = 9;
            this.label13.Text = "Costo de ejecución";
            // 
            // rtCCosto
            // 
            this.rtCCosto.Location = new System.Drawing.Point(252, 203);
            this.rtCCosto.Name = "rtCCosto";
            this.rtCCosto.Size = new System.Drawing.Size(233, 181);
            this.rtCCosto.TabIndex = 8;
            this.rtCCosto.Text = "";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(250, 187);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(98, 13);
            this.label14.TabIndex = 9;
            this.label14.Text = "Costo de ejecución";
            // 
            // rtPreCosto
            // 
            this.rtPreCosto.Location = new System.Drawing.Point(253, 203);
            this.rtPreCosto.Name = "rtPreCosto";
            this.rtPreCosto.Size = new System.Drawing.Size(233, 181);
            this.rtPreCosto.TabIndex = 8;
            this.rtPreCosto.Text = "";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(248, 183);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(98, 13);
            this.label15.TabIndex = 11;
            this.label15.Text = "Costo de ejecución";
            // 
            // rtPosCosto
            // 
            this.rtPosCosto.Location = new System.Drawing.Point(251, 199);
            this.rtPosCosto.Name = "rtPosCosto";
            this.rtPosCosto.Size = new System.Drawing.Size(233, 181);
            this.rtPosCosto.TabIndex = 10;
            this.rtPosCosto.Text = "";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(254, 181);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(98, 13);
            this.label16.TabIndex = 13;
            this.label16.Text = "Costo de ejecución";
            // 
            // rtInfCosto
            // 
            this.rtInfCosto.Location = new System.Drawing.Point(257, 197);
            this.rtInfCosto.Name = "rtInfCosto";
            this.rtInfCosto.Size = new System.Drawing.Size(233, 181);
            this.rtInfCosto.TabIndex = 12;
            this.rtInfCosto.Text = "";
            // 
            // btnResumenCostos
            // 
            this.btnResumenCostos.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnResumenCostos.Location = new System.Drawing.Point(398, 435);
            this.btnResumenCostos.Name = "btnResumenCostos";
            this.btnResumenCostos.Size = new System.Drawing.Size(147, 23);
            this.btnResumenCostos.TabIndex = 10;
            this.btnResumenCostos.Text = "Resumen de costos";
            this.btnResumenCostos.UseVisualStyleBackColor = true;
            // 
            // Optimizacion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(557, 477);
            this.Controls.Add(this.tabIntermedio);
            this.Controls.Add(this.btnResumenCostos);
            this.Name = "Optimizacion";
            this.Text = "Optimizacion";
            this.tabIntermedio.ResumeLayout(false);
            this.tabCodigoP.ResumeLayout(false);
            this.tabCodigoP.PerformLayout();
            this.tabTriplos.ResumeLayout(false);
            this.tabTriplos.PerformLayout();
            this.tabCuadruplos.ResumeLayout(false);
            this.tabCuadruplos.PerformLayout();
            this.tabPrefija.ResumeLayout(false);
            this.tabPrefija.PerformLayout();
            this.tabPostfija.ResumeLayout(false);
            this.tabPostfija.PerformLayout();
            this.tabInfija.ResumeLayout(false);
            this.tabInfija.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabIntermedio;
        private System.Windows.Forms.TabPage tabCodigoP;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.RichTextBox rtCodigoPOpt;
        private System.Windows.Forms.TabPage tabTriplos;
        private System.Windows.Forms.RichTextBox rtTresDireccionesTriplosOpt;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TabPage tabCuadruplos;
        private System.Windows.Forms.Label lblTresDireccionesCuadruplos;
        private System.Windows.Forms.RichTextBox rtTresDireccionesCuadruplosOpt;
        private System.Windows.Forms.TabPage tabPrefija;
        private System.Windows.Forms.Label lblPrefijaResultado;
        private System.Windows.Forms.RichTextBox rtPrefijaOpt;
        private System.Windows.Forms.TabPage tabPostfija;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.RichTextBox rtPostfijaOpt;
        private System.Windows.Forms.TabPage tabInfija;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.RichTextBox rtInfijaOpt;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.RichTextBox rtLogsP;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.RichTextBox rtLogsT;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.RichTextBox rtLogsC;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.RichTextBox rtLogsPre;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.RichTextBox rtLogsPost;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.RichTextBox rtLogsInf;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.RichTextBox rtPCosto;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.RichTextBox rtTCosto;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.RichTextBox rtCCosto;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.RichTextBox rtPreCosto;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.RichTextBox rtPosCosto;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.RichTextBox rtInfCosto;
        private System.Windows.Forms.Button btnResumenCostos;
    }
}