namespace WinFormsApp2
{
    partial class controles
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
            pnlEncabezado = new Panel();
            label2 = new Label();
            label1 = new Label();
            grpCliente = new GroupBox();
            nudEdad = new NumericUpDown();
            txtNumero = new TextBox();
            txtNombre = new TextBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            grpPlan = new GroupBox();
            rdbPremium = new RadioButton();
            rdbEstandar = new RadioButton();
            rdbBasico = new RadioButton();
            grpPago = new GroupBox();
            rdbTransferencia = new RadioButton();
            rdbTarjeta = new RadioButton();
            rdbEfectivo = new RadioButton();
            grpServicios = new GroupBox();
            chkSpinning = new CheckBox();
            chkCasillero = new CheckBox();
            chkEntrenador = new CheckBox();
            pnlResumen = new Panel();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            lblRecargo = new Label();
            lblDescuento = new Label();
            lblSubtotal = new Label();
            lblTotal = new Label();
            pnlBotones = new Panel();
            btnCalcular = new Button();
            btnLimpiar = new Button();
            btnSalir = new Button();
            pnlEncabezado.SuspendLayout();
            grpCliente.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudEdad).BeginInit();
            grpPlan.SuspendLayout();
            grpPago.SuspendLayout();
            grpServicios.SuspendLayout();
            pnlResumen.SuspendLayout();
            pnlBotones.SuspendLayout();
            SuspendLayout();
            // 
            // pnlEncabezado
            // 
            pnlEncabezado.BackColor = Color.MidnightBlue;
            pnlEncabezado.Controls.Add(label2);
            pnlEncabezado.Controls.Add(label1);
            pnlEncabezado.ForeColor = SystemColors.ButtonHighlight;
            pnlEncabezado.Location = new Point(24, 12);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(855, 86);
            pnlEncabezado.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(267, 50);
            label2.Name = "label2";
            label2.Size = new Size(272, 25);
            label2.TabIndex = 1;
            label2.Text = "formulario de incripcion mensual";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(237, 12);
            label1.Name = "label1";
            label1.Size = new Size(342, 38);
            label1.TabIndex = 0;
            label1.Text = "GIMNASIO CUERPO HOT";
            // 
            // grpCliente
            // 
            grpCliente.Controls.Add(nudEdad);
            grpCliente.Controls.Add(txtNumero);
            grpCliente.Controls.Add(txtNombre);
            grpCliente.Controls.Add(label5);
            grpCliente.Controls.Add(label4);
            grpCliente.Controls.Add(label3);
            grpCliente.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpCliente.ForeColor = Color.MidnightBlue;
            grpCliente.Location = new Point(24, 104);
            grpCliente.Name = "grpCliente";
            grpCliente.Size = new Size(855, 141);
            grpCliente.TabIndex = 1;
            grpCliente.TabStop = false;
            grpCliente.Text = "Datos del cliente";
            // 
            // nudEdad
            // 
            nudEdad.BorderStyle = BorderStyle.FixedSingle;
            nudEdad.Location = new Point(583, 89);
            nudEdad.Name = "nudEdad";
            nudEdad.Size = new Size(167, 34);
            nudEdad.TabIndex = 6;
            // 
            // txtNumero
            // 
            txtNumero.BorderStyle = BorderStyle.FixedSingle;
            txtNumero.Location = new Point(201, 88);
            txtNumero.Name = "txtNumero";
            txtNumero.Size = new Size(269, 34);
            txtNumero.TabIndex = 5;
            // 
            // txtNombre
            // 
            txtNombre.BorderStyle = BorderStyle.FixedSingle;
            txtNombre.Location = new Point(201, 40);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(630, 34);
            txtNombre.TabIndex = 3;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(516, 91);
            label5.Name = "label5";
            label5.Size = new Size(61, 28);
            label5.TabIndex = 2;
            label5.Text = "Edad:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            label4.Location = new Point(6, 88);
            label4.Name = "label4";
            label4.Size = new Size(96, 28);
            label4.TabIndex = 1;
            label4.Text = "Telefono:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            label3.Location = new Point(6, 43);
            label3.Name = "label3";
            label3.Size = new Size(184, 28);
            label3.TabIndex = 0;
            label3.Text = "Nombre completo:";
            // 
            // grpPlan
            // 
            grpPlan.Controls.Add(rdbPremium);
            grpPlan.Controls.Add(rdbEstandar);
            grpPlan.Controls.Add(rdbBasico);
            grpPlan.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpPlan.ForeColor = Color.MidnightBlue;
            grpPlan.Location = new Point(24, 248);
            grpPlan.Name = "grpPlan";
            grpPlan.Size = new Size(277, 195);
            grpPlan.TabIndex = 7;
            grpPlan.TabStop = false;
            grpPlan.Text = "Plan";
            // 
            // rdbPremium
            // 
            rdbPremium.AutoSize = true;
            rdbPremium.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            rdbPremium.Location = new Point(24, 150);
            rdbPremium.Name = "rdbPremium";
            rdbPremium.Size = new Size(120, 32);
            rdbPremium.TabIndex = 2;
            rdbPremium.TabStop = true;
            rdbPremium.Text = "Premium";
            rdbPremium.UseVisualStyleBackColor = true;
            // 
            // rdbEstandar
            // 
            rdbEstandar.AutoSize = true;
            rdbEstandar.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            rdbEstandar.Location = new Point(24, 98);
            rdbEstandar.Name = "rdbEstandar";
            rdbEstandar.Size = new Size(114, 32);
            rdbEstandar.TabIndex = 1;
            rdbEstandar.TabStop = true;
            rdbEstandar.Text = "Estandar";
            rdbEstandar.UseVisualStyleBackColor = true;
            // 
            // rdbBasico
            // 
            rdbBasico.AutoSize = true;
            rdbBasico.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            rdbBasico.Location = new Point(24, 46);
            rdbBasico.Name = "rdbBasico";
            rdbBasico.Size = new Size(94, 32);
            rdbBasico.TabIndex = 0;
            rdbBasico.TabStop = true;
            rdbBasico.Text = "Basico";
            rdbBasico.UseVisualStyleBackColor = true;
            // 
            // grpPago
            // 
            grpPago.Controls.Add(rdbTransferencia);
            grpPago.Controls.Add(rdbTarjeta);
            grpPago.Controls.Add(rdbEfectivo);
            grpPago.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpPago.ForeColor = Color.MidnightBlue;
            grpPago.Location = new Point(602, 251);
            grpPago.Name = "grpPago";
            grpPago.Size = new Size(277, 195);
            grpPago.TabIndex = 8;
            grpPago.TabStop = false;
            grpPago.Text = "Forma de pago";
            // 
            // rdbTransferencia
            // 
            rdbTransferencia.AutoSize = true;
            rdbTransferencia.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            rdbTransferencia.Location = new Point(24, 151);
            rdbTransferencia.Name = "rdbTransferencia";
            rdbTransferencia.Size = new Size(156, 32);
            rdbTransferencia.TabIndex = 2;
            rdbTransferencia.TabStop = true;
            rdbTransferencia.Text = "Transferencia";
            rdbTransferencia.UseVisualStyleBackColor = true;
            // 
            // rdbTarjeta
            // 
            rdbTarjeta.AutoSize = true;
            rdbTarjeta.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            rdbTarjeta.Location = new Point(24, 98);
            rdbTarjeta.Name = "rdbTarjeta";
            rdbTarjeta.Size = new Size(96, 32);
            rdbTarjeta.TabIndex = 1;
            rdbTarjeta.TabStop = true;
            rdbTarjeta.Text = "Tarjeta";
            rdbTarjeta.UseVisualStyleBackColor = true;
            // 
            // rdbEfectivo
            // 
            rdbEfectivo.AutoSize = true;
            rdbEfectivo.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            rdbEfectivo.Location = new Point(24, 46);
            rdbEfectivo.Name = "rdbEfectivo";
            rdbEfectivo.Size = new Size(108, 32);
            rdbEfectivo.TabIndex = 0;
            rdbEfectivo.TabStop = true;
            rdbEfectivo.Text = "Efectivo";
            rdbEfectivo.UseVisualStyleBackColor = true;
            // 
            // grpServicios
            // 
            grpServicios.Controls.Add(chkSpinning);
            grpServicios.Controls.Add(chkCasillero);
            grpServicios.Controls.Add(chkEntrenador);
            grpServicios.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpServicios.ForeColor = Color.MidnightBlue;
            grpServicios.Location = new Point(307, 251);
            grpServicios.Name = "grpServicios";
            grpServicios.Size = new Size(289, 195);
            grpServicios.TabIndex = 8;
            grpServicios.TabStop = false;
            grpServicios.Text = "Servicios";
            // 
            // chkSpinning
            // 
            chkSpinning.AutoSize = true;
            chkSpinning.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            chkSpinning.Location = new Point(16, 150);
            chkSpinning.Name = "chkSpinning";
            chkSpinning.Size = new Size(208, 32);
            chkSpinning.TabIndex = 2;
            chkSpinning.Text = "Clases de spinning";
            chkSpinning.UseVisualStyleBackColor = true;
            // 
            // chkCasillero
            // 
            chkCasillero.AutoSize = true;
            chkCasillero.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            chkCasillero.Location = new Point(16, 98);
            chkCasillero.Name = "chkCasillero";
            chkCasillero.Size = new Size(114, 32);
            chkCasillero.TabIndex = 1;
            chkCasillero.Text = "Casillero";
            chkCasillero.UseVisualStyleBackColor = true;
            // 
            // chkEntrenador
            // 
            chkEntrenador.AutoSize = true;
            chkEntrenador.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            chkEntrenador.Location = new Point(16, 46);
            chkEntrenador.Name = "chkEntrenador";
            chkEntrenador.Size = new Size(222, 32);
            chkEntrenador.TabIndex = 0;
            chkEntrenador.Text = "Entrenador personal";
            chkEntrenador.UseVisualStyleBackColor = true;
            // 
            // pnlResumen
            // 
            pnlResumen.BackColor = Color.CornflowerBlue;
            pnlResumen.BorderStyle = BorderStyle.FixedSingle;
            pnlResumen.Controls.Add(lblTotal);
            pnlResumen.Controls.Add(lblRecargo);
            pnlResumen.Controls.Add(lblDescuento);
            pnlResumen.Controls.Add(lblSubtotal);
            pnlResumen.Controls.Add(label9);
            pnlResumen.Controls.Add(label8);
            pnlResumen.Controls.Add(label7);
            pnlResumen.Controls.Add(label6);
            pnlResumen.Location = new Point(24, 451);
            pnlResumen.Name = "pnlResumen";
            pnlResumen.Size = new Size(855, 173);
            pnlResumen.TabIndex = 9;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = SystemColors.ActiveCaptionText;
            label6.Location = new Point(23, 21);
            label6.Name = "label6";
            label6.Size = new Size(102, 30);
            label6.TabIndex = 0;
            label6.Text = "Subtotal:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = SystemColors.ActiveCaptionText;
            label7.Location = new Point(23, 63);
            label7.Name = "label7";
            label7.Size = new Size(124, 30);
            label7.TabIndex = 1;
            label7.Text = "Descuento:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = SystemColors.ActiveCaptionText;
            label8.Location = new Point(23, 105);
            label8.Name = "label8";
            label8.Size = new Size(98, 30);
            label8.TabIndex = 2;
            label8.Text = "Recargo:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.ForeColor = SystemColors.ActiveCaptionText;
            label9.Location = new Point(402, 105);
            label9.Name = "label9";
            label9.Size = new Size(176, 32);
            label9.TabIndex = 3;
            label9.Text = "Total a Pagar:";
            // 
            // lblRecargo
            // 
            lblRecargo.AutoSize = true;
            lblRecargo.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRecargo.ForeColor = SystemColors.ActiveCaptionText;
            lblRecargo.Location = new Point(174, 105);
            lblRecargo.Name = "lblRecargo";
            lblRecargo.Size = new Size(98, 30);
            lblRecargo.TabIndex = 6;
            lblRecargo.Text = "Recargo:";
            // 
            // lblDescuento
            // 
            lblDescuento.AutoSize = true;
            lblDescuento.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDescuento.ForeColor = SystemColors.ActiveCaptionText;
            lblDescuento.Location = new Point(174, 63);
            lblDescuento.Name = "lblDescuento";
            lblDescuento.Size = new Size(124, 30);
            lblDescuento.TabIndex = 5;
            lblDescuento.Text = "Descuento:";
            // 
            // lblSubtotal
            // 
            lblSubtotal.AutoSize = true;
            lblSubtotal.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSubtotal.ForeColor = SystemColors.ActiveCaptionText;
            lblSubtotal.Location = new Point(174, 21);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Size = new Size(102, 30);
            lblSubtotal.TabIndex = 4;
            lblSubtotal.Text = "Subtotal:";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotal.ForeColor = SystemColors.ActiveCaptionText;
            lblTotal.Location = new Point(577, 105);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(176, 32);
            lblTotal.TabIndex = 7;
            lblTotal.Text = "Total a Pagar:";
            // 
            // pnlBotones
            // 
            pnlBotones.BackColor = Color.LightSteelBlue;
            pnlBotones.Controls.Add(btnSalir);
            pnlBotones.Controls.Add(btnLimpiar);
            pnlBotones.Controls.Add(btnCalcular);
            pnlBotones.Location = new Point(24, 634);
            pnlBotones.Name = "pnlBotones";
            pnlBotones.Size = new Size(855, 58);
            pnlBotones.TabIndex = 10;
            // 
            // btnCalcular
            // 
            btnCalcular.BackColor = SystemColors.ActiveCaption;
            btnCalcular.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCalcular.Location = new Point(24, 11);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(247, 36);
            btnCalcular.TabIndex = 0;
            btnCalcular.Text = "Calcular";
            btnCalcular.UseVisualStyleBackColor = false;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = SystemColors.ActiveCaption;
            btnLimpiar.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLimpiar.Location = new Point(304, 11);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(247, 36);
            btnLimpiar.TabIndex = 1;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            // 
            // btnSalir
            // 
            btnSalir.BackColor = SystemColors.ActiveCaption;
            btnSalir.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSalir.Location = new Point(578, 11);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(247, 36);
            btnSalir.TabIndex = 2;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = false;
            // 
            // controles
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonHighlight;
            ClientSize = new Size(908, 704);
            Controls.Add(pnlBotones);
            Controls.Add(pnlResumen);
            Controls.Add(grpServicios);
            Controls.Add(grpPago);
            Controls.Add(grpPlan);
            Controls.Add(grpCliente);
            Controls.Add(pnlEncabezado);
            Name = "controles";
            Text = "Cuerpo Hot - Inscripcion";
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            grpCliente.ResumeLayout(false);
            grpCliente.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudEdad).EndInit();
            grpPlan.ResumeLayout(false);
            grpPlan.PerformLayout();
            grpPago.ResumeLayout(false);
            grpPago.PerformLayout();
            grpServicios.ResumeLayout(false);
            grpServicios.PerformLayout();
            pnlResumen.ResumeLayout(false);
            pnlResumen.PerformLayout();
            pnlBotones.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlEncabezado;
        private Label label1;
        private Label label2;
        private GroupBox grpCliente;
        private TextBox txtNumero;
        private TextBox txtNombre;
        private Label label5;
        private Label label4;
        private Label label3;
        private NumericUpDown nudEdad;
        private GroupBox grpPlan;
        private RadioButton rdbPremium;
        private RadioButton rdbEstandar;
        private RadioButton rdbBasico;
        private GroupBox grpPago;
        private RadioButton rdbTransferencia;
        private RadioButton rdbTarjeta;
        private RadioButton rdbEfectivo;
        private GroupBox grpServicios;
        private CheckBox chkSpinning;
        private CheckBox chkCasillero;
        private CheckBox chkEntrenador;
        private Panel pnlResumen;
        private Label label6;
        private Label label9;
        private Label label8;
        private Label label7;
        private Label lblTotal;
        private Label lblRecargo;
        private Label lblDescuento;
        private Label lblSubtotal;
        private Panel pnlBotones;
        private Button btnCalcular;
        private Button btnSalir;
        private Button btnLimpiar;
    }
}