using System.Globalization;
using System.Windows.Forms;

namespace WinFormsApp2
{
    public partial class controles : Form
    {
        private readonly CultureInfo culturaRD = new("es-DO");

        public controles()
        {
            InitializeComponent();
            ConfigurarEventos();
            EstablecerEstadoInicial();
        }

        private void ConfigurarEventos()
        {
            rdbBasico.CheckedChanged += Plan_CheckedChanged;
            rdbEstandar.CheckedChanged += Plan_CheckedChanged;
            rdbPremium.CheckedChanged += Plan_CheckedChanged;

            btnCalcular.Click += btnCalcular_Click;
            btnLimpiar.Click += btnLimpiar_Click;
            btnSalir.Click += btnSalir_Click;
        }

        private void EstablecerEstadoInicial()
        {
            txtNombre.Clear();
            txtNumero.Clear();
            nudEdad.Value = 14;

            rdbBasico.Checked = false;
            rdbEstandar.Checked = false;
            rdbPremium.Checked = false;
            grpServicios.Enabled = false;

            chkEntrenador.Checked = false;
            chkCasillero.Checked = false;
            chkSpinning.Checked = false;

            rdbEfectivo.Checked = false;
            rdbTarjeta.Checked = false;
            rdbTransferencia.Checked = false;

            pnlResumen.Visible = false;
            lblSubtotal.Text = FormatearMonto(0m);
            lblDescuento.Text = FormatearMonto(0m);
            lblRecargo.Text = FormatearMonto(0m);
            lblTotal.Text = FormatearMonto(0m);
        }

        private void Plan_CheckedChanged(object? sender, EventArgs e)
        {
            grpServicios.Enabled = rdbBasico.Checked || rdbEstandar.Checked || rdbPremium.Checked;
        }

        private void btnCalcular_Click(object? sender, EventArgs e)
        {
            pnlResumen.Visible = false;

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Debe ingresar el nombre completo del cliente.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNumero.Text))
            {
                MessageBox.Show("Debe ingresar el teléfono del cliente.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNumero.Focus();
                return;
            }

            decimal plan;
            if (rdbBasico.Checked)
                plan = 1200m;
            else if (rdbEstandar.Checked)
                plan = 1800m;
            else if (rdbPremium.Checked)
                plan = 2500m;
            else
            {
                MessageBox.Show("Debe seleccionar un plan.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!rdbEfectivo.Checked && !rdbTarjeta.Checked && !rdbTransferencia.Checked)
            {
                MessageBox.Show("Debe seleccionar una forma de pago.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal servicios = 0m;
            if (chkEntrenador.Checked) servicios += 1000m;
            if (chkCasillero.Checked) servicios += 300m;
            if (chkSpinning.Checked) servicios += 500m;

            decimal subtotal = plan + servicios;
            decimal descuento = rdbEfectivo.Checked ? subtotal * 0.05m : 0m;
            decimal recargo = rdbTarjeta.Checked ? subtotal * 0.03m : 0m;
            decimal total = subtotal - descuento + recargo;

            lblSubtotal.Text = FormatearMonto(subtotal);
            lblDescuento.Text = FormatearMonto(descuento);
            lblRecargo.Text = FormatearMonto(recargo);
            lblTotal.Text = FormatearMonto(total);
            pnlResumen.Visible = true;
        }

        private void btnLimpiar_Click(object? sender, EventArgs e)
        {
            EstablecerEstadoInicial();
            txtNombre.Focus();
        }

        private void btnSalir_Click(object? sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
                "¿Desea salir de la aplicación?",
                "Confirmar salida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
                Close();
        }

        private string FormatearMonto(decimal monto)
        {
            return "RD$ " + monto.ToString("#,##0.00", culturaRD);
        }
    }
}
