namespace Pizzeria_Form
{
    public partial class PizzaForm : Form
    {


        public PizzaForm()
        {
            InitializeComponent();

            grpExtras.Enabled = false;
            pnlResumen.Visible = false;

            nudCantidad.Minimum = 1;
            nudCantidad.Maximum = 20;
            nudCantidad.Value = 1;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (txtNombre.Text.Trim() == "" ||
                txtTelefono.Text.Trim() == "")
            {
                MessageBox.Show("Por favor, ingrese el nombre y el telefono del cliente.", "Datos incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!rbPersonal.Checked &&
                !rbMediana.Checked &&
                !rbFamiliar.Checked)
            {
                MessageBox.Show("Please select a pizza size.");
                return;

            }
            if (!rbLlevar.Checked &&
                !rbDomicilio.Checked &&
                !rbLocal.Checked)
            {
                MessageBox.Show("Please select a delivery type.");
                return;
            }
            decimal size = 0;
            decimal extras = 0;
            decimal discount = 0;
            decimal surcharge = 0;

            // Tamano de pizza
            if (rbPersonal.Checked)
                size = 250;
            else if (rbMediana.Checked)
                size = 450;
            else if (rbFamiliar.Checked)
                size = 700;

            // extra ingrediantes
            if (chkQueso.Checked)
                extras += 80;

            if (chkPepperoni.Checked)
                extras += 100;

            if (chkVegetales.Checked)
                extras += 60;

            // Calcular Subtotal
            decimal quantity = nudCantidad.Value;

            decimal subtotal = (size + extras) * quantity;


            if (rbLlevar.Checked)
                discount = subtotal * 0.05m;
            else if (rbDomicilio.Checked)
                surcharge = 150;

            // Calcular Total
            decimal total = subtotal - discount + surcharge;

            // Resultados

            lblSubtotal.Text = "RD$ " + subtotal.ToString("N2");
            lblDescuento.Text = "RD$ " + discount.ToString("N2");
            lblRecargo.Text = "RD$ " + surcharge.ToString("N2");
            lblTotal.Text = "TOTAL A PAGAR:    RD$ " + total.ToString("N2");

            pnlResumen.Visible = true;

        }

        private void grpExtras_Enter(object sender, EventArgs e)
        {

        }

        private void PizzaForm_Load(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Esta seguro de que desea salir?",
                "Confirmar salida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
                );
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            txtNombre.Clear();
            txtTelefono.Clear();

            nudCantidad.Value = 1;

            rbPersonal.Checked = false;
            rbMediana.Checked = false;
            rbFamiliar.Checked = false;


            chkQueso.Checked = false;
            chkPepperoni.Checked = false;
            chkVegetales.Checked = false;


            rbLlevar.Checked = false;
            rbDomicilio.Checked = false;
            rbLocal.Checked = false;


            grpExtras.Enabled = false;

            pnlResumen.Visible = false;

            txtNombre.Focus();
        }

        private void PizzaSize_CheckedChanged(object sender, EventArgs e)
        {
            grpExtras.Enabled = rbPersonal.Checked ||
                              rbMediana.Checked ||
                              rbFamiliar.Checked;
        }

        private void lblRecargo_Click(object sender, EventArgs e)
        {

        }

        private void pnlBotones_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }
    }
}
