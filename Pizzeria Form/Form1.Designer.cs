namespace Pizzeria_Form
{
    partial class PizzaForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlEncabezado = new Panel();
            grpCliente = new GroupBox();
            nudCantidad = new NumericUpDown();
            txtTelefono = new TextBox();
            label1 = new Label();
            txtNombre = new TextBox();
            label2 = new Label();
            label3 = new Label();
            grpTamano = new GroupBox();
            rbFamiliar = new RadioButton();
            rbMediana = new RadioButton();
            rbPersonal = new RadioButton();
            grpExtras = new GroupBox();
            chkVegetales = new CheckBox();
            chkPepperoni = new CheckBox();
            chkQueso = new CheckBox();
            grpEntrega = new GroupBox();
            rbLocal = new RadioButton();
            rbDomicilio = new RadioButton();
            rbLlevar = new RadioButton();
            pnlResumen = new Panel();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            lblDescuento = new Label();
            lblRecargo = new Label();
            lblTotal = new Label();
            lblSubtotal = new Label();
            pnlBotones = new Panel();
            btnLimpiar = new Button();
            btnSalir = new Button();
            btnCalcular = new Button();
            label7 = new Label();
            label8 = new Label();
            pnlEncabezado.SuspendLayout();
            grpCliente.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).BeginInit();
            grpTamano.SuspendLayout();
            grpExtras.SuspendLayout();
            grpEntrega.SuspendLayout();
            pnlResumen.SuspendLayout();
            pnlBotones.SuspendLayout();
            SuspendLayout();
            // 
            // pnlEncabezado
            // 
            pnlEncabezado.BackColor = Color.Maroon;
            pnlEncabezado.Controls.Add(label8);
            pnlEncabezado.Controls.Add(label7);
            pnlEncabezado.Dock = DockStyle.Top;
            pnlEncabezado.Location = new Point(0, 0);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(930, 90);
            pnlEncabezado.TabIndex = 0;
            // 
            // grpCliente
            // 
            grpCliente.Controls.Add(nudCantidad);
            grpCliente.Controls.Add(txtTelefono);
            grpCliente.Controls.Add(label1);
            grpCliente.Controls.Add(txtNombre);
            grpCliente.Controls.Add(label2);
            grpCliente.Controls.Add(label3);
            grpCliente.Location = new Point(12, 96);
            grpCliente.Name = "grpCliente";
            grpCliente.Size = new Size(906, 142);
            grpCliente.TabIndex = 1;
            grpCliente.TabStop = false;
            grpCliente.Text = "Datos del pedido";
            // 
            // nudCantidad
            // 
            nudCantidad.Location = new Point(597, 94);
            nudCantidad.Name = "nudCantidad";
            nudCantidad.Size = new Size(150, 27);
            nudCantidad.TabIndex = 5;
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(198, 94);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(125, 27);
            txtTelefono.TabIndex = 4;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(28, 32);
            label1.Name = "label1";
            label1.Size = new Size(135, 20);
            label1.TabIndex = 0;
            label1.Text = "Nombre completo:";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(198, 32);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(538, 27);
            txtNombre.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(104, 97);
            label2.Name = "label2";
            label2.Size = new Size(70, 20);
            label2.TabIndex = 1;
            label2.Text = "Telefono:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(519, 97);
            label3.Name = "label3";
            label3.Size = new Size(72, 20);
            label3.TabIndex = 2;
            label3.Text = "Cantidad:";
            // 
            // grpTamano
            // 
            grpTamano.Controls.Add(rbFamiliar);
            grpTamano.Controls.Add(rbMediana);
            grpTamano.Controls.Add(rbPersonal);
            grpTamano.Location = new Point(12, 244);
            grpTamano.Name = "grpTamano";
            grpTamano.Size = new Size(906, 166);
            grpTamano.TabIndex = 2;
            grpTamano.TabStop = false;
            grpTamano.Text = "Tamano";
            // 
            // rbFamiliar
            // 
            rbFamiliar.AutoSize = true;
            rbFamiliar.Location = new Point(57, 127);
            rbFamiliar.Name = "rbFamiliar";
            rbFamiliar.Size = new Size(82, 24);
            rbFamiliar.TabIndex = 2;
            rbFamiliar.TabStop = true;
            rbFamiliar.Text = "Familiar";
            rbFamiliar.UseVisualStyleBackColor = true;
            rbFamiliar.CheckedChanged += PizzaSize_CheckedChanged;
            // 
            // rbMediana
            // 
            rbMediana.AutoSize = true;
            rbMediana.Location = new Point(57, 77);
            rbMediana.Name = "rbMediana";
            rbMediana.Size = new Size(88, 24);
            rbMediana.TabIndex = 1;
            rbMediana.TabStop = true;
            rbMediana.Text = "Mediana";
            rbMediana.UseVisualStyleBackColor = true;
            rbMediana.CheckedChanged += PizzaSize_CheckedChanged;
            // 
            // rbPersonal
            // 
            rbPersonal.AutoSize = true;
            rbPersonal.Location = new Point(57, 36);
            rbPersonal.Name = "rbPersonal";
            rbPersonal.Size = new Size(85, 24);
            rbPersonal.TabIndex = 0;
            rbPersonal.TabStop = true;
            rbPersonal.Text = "Personal";
            rbPersonal.UseVisualStyleBackColor = true;
            rbPersonal.CheckedChanged += PizzaSize_CheckedChanged;
            // 
            // grpExtras
            // 
            grpExtras.Controls.Add(chkVegetales);
            grpExtras.Controls.Add(chkPepperoni);
            grpExtras.Controls.Add(chkQueso);
            grpExtras.Location = new Point(309, 244);
            grpExtras.Name = "grpExtras";
            grpExtras.Size = new Size(950, 166);
            grpExtras.TabIndex = 3;
            grpExtras.TabStop = false;
            grpExtras.Text = "Extras";
            grpExtras.Enter += grpExtras_Enter;
            // 
            // chkVegetales
            // 
            chkVegetales.AutoSize = true;
            chkVegetales.Location = new Point(19, 121);
            chkVegetales.Name = "chkVegetales";
            chkVegetales.Size = new Size(95, 24);
            chkVegetales.TabIndex = 1;
            chkVegetales.Text = "Vegetales";
            chkVegetales.UseVisualStyleBackColor = true;
            // 
            // chkPepperoni
            // 
            chkPepperoni.AutoSize = true;
            chkPepperoni.Location = new Point(19, 77);
            chkPepperoni.Name = "chkPepperoni";
            chkPepperoni.Size = new Size(98, 24);
            chkPepperoni.TabIndex = 1;
            chkPepperoni.Text = "Pepperoni";
            chkPepperoni.UseVisualStyleBackColor = true;
            // 
            // chkQueso
            // 
            chkQueso.AutoSize = true;
            chkQueso.Location = new Point(19, 36);
            chkQueso.Name = "chkQueso";
            chkQueso.Size = new Size(110, 24);
            chkQueso.TabIndex = 0;
            chkQueso.Text = "Queso extra";
            chkQueso.UseVisualStyleBackColor = true;
            // 
            // grpEntrega
            // 
            grpEntrega.Controls.Add(rbLocal);
            grpEntrega.Controls.Add(rbDomicilio);
            grpEntrega.Controls.Add(rbLlevar);
            grpEntrega.Location = new Point(637, 244);
            grpEntrega.Name = "grpEntrega";
            grpEntrega.Size = new Size(906, 166);
            grpEntrega.TabIndex = 0;
            grpEntrega.TabStop = false;
            grpEntrega.Text = "Entrega";
            // 
            // rbLocal
            // 
            rbLocal.AutoSize = true;
            rbLocal.Location = new Point(37, 121);
            rbLocal.Name = "rbLocal";
            rbLocal.Size = new Size(98, 24);
            rbLocal.TabIndex = 2;
            rbLocal.TabStop = true;
            rbLocal.Text = "En el local";
            rbLocal.UseVisualStyleBackColor = true;
            // 
            // rbDomicilio
            // 
            rbDomicilio.AutoSize = true;
            rbDomicilio.Location = new Point(37, 77);
            rbDomicilio.Name = "rbDomicilio";
            rbDomicilio.Size = new Size(107, 24);
            rbDomicilio.TabIndex = 1;
            rbDomicilio.TabStop = true;
            rbDomicilio.Text = "A domicilio";
            rbDomicilio.UseVisualStyleBackColor = true;
            // 
            // rbLlevar
            // 
            rbLlevar.AutoSize = true;
            rbLlevar.Location = new Point(37, 36);
            rbLlevar.Name = "rbLlevar";
            rbLlevar.Size = new Size(98, 24);
            rbLlevar.TabIndex = 0;
            rbLlevar.TabStop = true;
            rbLlevar.Text = "Para llevar";
            rbLlevar.UseVisualStyleBackColor = true;
            // 
            // pnlResumen
            // 
            pnlResumen.Controls.Add(label6);
            pnlResumen.Controls.Add(label5);
            pnlResumen.Controls.Add(label4);
            pnlResumen.Controls.Add(lblDescuento);
            pnlResumen.Controls.Add(lblRecargo);
            pnlResumen.Controls.Add(lblTotal);
            pnlResumen.Controls.Add(lblSubtotal);
            pnlResumen.Location = new Point(12, 416);
            pnlResumen.Name = "pnlResumen";
            pnlResumen.Size = new Size(906, 174);
            pnlResumen.TabIndex = 4;
          
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(52, 84);
            label6.Name = "label6";
            label6.Size = new Size(67, 20);
            label6.TabIndex = 6;
            label6.Text = "Recargo:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(52, 50);
            label5.Name = "label5";
            label5.Size = new Size(82, 20);
            label5.TabIndex = 5;
            label5.Text = "Descuento:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(52, 18);
            label4.Name = "label4";
            label4.Size = new Size(65, 20);
            label4.TabIndex = 4;
            label4.Text = "Subtotal";
            // 
            // lblDescuento
            // 
            lblDescuento.AutoSize = true;
            lblDescuento.Location = new Point(200, 50);
            lblDescuento.Name = "lblDescuento";
            lblDescuento.Size = new Size(50, 20);
            lblDescuento.TabIndex = 3;
            lblDescuento.Text = "label7";
            // 
            // lblRecargo
            // 
            lblRecargo.AutoSize = true;
            lblRecargo.Location = new Point(198, 84);
            lblRecargo.Name = "lblRecargo";
            lblRecargo.Size = new Size(50, 20);
            lblRecargo.TabIndex = 2;
            lblRecargo.Text = "label6";
            lblRecargo.Click += lblRecargo_Click;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(57, 132);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(50, 20);
            lblTotal.TabIndex = 1;
            lblTotal.Text = "label5";
            // 
            // lblSubtotal
            // 
            lblSubtotal.AutoSize = true;
            lblSubtotal.Location = new Point(200, 18);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Size = new Size(50, 20);
            lblSubtotal.TabIndex = 0;
            lblSubtotal.Text = "label4";
            // 
            // pnlBotones
            // 
            pnlBotones.Controls.Add(btnLimpiar);
            pnlBotones.Controls.Add(btnSalir);
            pnlBotones.Controls.Add(btnCalcular);
            pnlBotones.Location = new Point(12, 596);
            pnlBotones.Name = "pnlBotones";
            pnlBotones.Size = new Size(906, 89);
            pnlBotones.TabIndex = 5;
            pnlBotones.Paint += pnlBotones_Paint;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(337, 17);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(211, 58);
            btnLimpiar.TabIndex = 1;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += button2_Click;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(625, 17);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(211, 58);
            btnSalir.TabIndex = 2;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += button3_Click;
            // 
            // btnCalcular
            // 
            btnCalcular.Location = new Point(57, 17);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(211, 58);
            btnCalcular.TabIndex = 0;
            btnCalcular.Text = "Calcular";
            btnCalcular.UseVisualStyleBackColor = true;
            btnCalcular.Click += button1_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Arial", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.White;
            label7.Location = new Point(309, 9);
            label7.Name = "label7";
            label7.Size = new Size(349, 35);
            label7.TabIndex = 0;
            label7.Text = "PIZZERIA LA TOSCANA";
            label7.TextAlign = ContentAlignment.BottomCenter;
            label7.Click += label7_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Arial", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.White;
            label8.Location = new Point(406, 44);
            label8.Name = "label8";
            label8.Size = new Size(154, 19);
            label8.TabIndex = 1;
            label8.Text = "Registro de pedidos";
            // 
            // PizzaForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(930, 692);
            Controls.Add(pnlBotones);
            Controls.Add(pnlResumen);
            Controls.Add(grpEntrega);
            Controls.Add(grpExtras);
            Controls.Add(grpTamano);
            Controls.Add(grpCliente);
            Controls.Add(pnlEncabezado);
            Name = "PizzaForm";
            Text = "La Toscana - Pedidos";
            Load += PizzaForm_Load;
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            grpCliente.ResumeLayout(false);
            grpCliente.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).EndInit();
            grpTamano.ResumeLayout(false);
            grpTamano.PerformLayout();
            grpExtras.ResumeLayout(false);
            grpExtras.PerformLayout();
            grpEntrega.ResumeLayout(false);
            grpEntrega.PerformLayout();
            pnlResumen.ResumeLayout(false);
            pnlResumen.PerformLayout();
            pnlBotones.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlEncabezado;
        private GroupBox grpCliente;
        private GroupBox grpTamano;
        private GroupBox grpExtras;
        private GroupBox grpEntrega;
        private Panel pnlResumen;
        private Panel pnlBotones;
        private NumericUpDown nudCantidad;
        private TextBox txtTelefono;
        private TextBox txtNombre;
        private Label label2;
        private Label label1;
        private Button btnSalir;
        private Button btnLimpiar;
        private Button btnCalcular;
        private Label label3;
        private RadioButton rbFamiliar;
        private RadioButton rbMediana;
        private RadioButton rbPersonal;
        private CheckBox chkPepperoni;
        private CheckBox chkQueso;
        private RadioButton rbLocal;
        private RadioButton rbDomicilio;
        private RadioButton rbLlevar;
        private CheckBox chkVegetales;
        private Label lblDescuento;
        private Label lblRecargo;
        private Label lblTotal;
        private Label lblSubtotal;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label7;
        private Label label8;
    }
}
