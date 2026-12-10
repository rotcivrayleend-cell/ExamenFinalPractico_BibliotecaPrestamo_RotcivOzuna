using System.Text.RegularExpressions;

namespace ExamenFinalPractico
{
    public partial class frmPrestamos : Form
    {
        private const double MORA_POR_DIA = 25;
        private double moraAcumulada = 0;
        private bool prestamoActivo = false;
        private DateTime fechaLimite;
        private readonly ErrorProvider epError = new ErrorProvider();

        public frmPrestamos()
        {
            InitializeComponent();
            epError.BlinkStyle = ErrorBlinkStyle.NeverBlink;

            lblFechaLim.Text = "";
            lblRetraso.Text = "";
            lblMora.Text = "";
        }

        private bool ValidarEstudiante()
        {
            string texto = txtEstudiante.Text.Trim();
            if (texto == "" || !Regex.IsMatch(texto, @"^[A-Za-zÁÉÍÓÚáéíóúÑñÜü ]+$"))
            {
                epError.SetError(txtEstudiante, "Ingrese un nombre valido (solo letras).");
                return false;
            }
            epError.SetError(txtEstudiante, "");
            return true;
        }

        private bool ValidarCodigo()
        {
            if (!Regex.IsMatch(txtCodigo.Text.Trim(), @"^\d{4}$"))
            {
                epError.SetError(txtCodigo, "El codigo debe tener exactamente 4 digitos.");
                return false;
            }
            epError.SetError(txtCodigo, "");
            return true;
        }

        private bool ValidarTitulo()
        {
            if (string.IsNullOrWhiteSpace(txtTitulo.Text))
            {
                epError.SetError(txtTitulo, "Ingrese el titulo del libro.");
                return false;
            }
            epError.SetError(txtTitulo, "");
            return true;
        }

        private bool ValidarDias()
        {
            if (!int.TryParse(txtDias.Text.Trim(), out int dias) || dias < 1 || dias > 15)
            {
                epError.SetError(txtDias, "Ingrese un numero entre 1 y 15.");
                return false;
            }
            epError.SetError(txtDias, "");
            return true;
        }

        private bool ValidarDevolucion()
        {
            if (dtpDevolucion.Value.Date < dtpPrestamo.Value.Date)
            {
                epError.SetError(dtpDevolucion, "La devolucion no puede ser anterior al prestamo.");
                return false;
            }
            epError.SetError(dtpDevolucion, "");
            return true;
        }

        private void BloquearDatos(bool bloquear)
        {
            txtEstudiante.Enabled = !bloquear;
            txtCodigo.Enabled = !bloquear;
            txtTitulo.Enabled = !bloquear;
            txtDias.Enabled = !bloquear;
            dtpPrestamo.Enabled = !bloquear;
            btnPrestar.Enabled = !bloquear;
        }

        private void btnPrestar_Click(object sender, EventArgs e)
        {

            bool ok = true;
            ok &= ValidarEstudiante();
            ok &= ValidarCodigo();
            ok &= ValidarTitulo();
            ok &= ValidarDias();

            if (!ok)
            {
                MessageBox.Show("Hay campos invalidos. Corrija los datos marcados.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int dias = int.Parse(txtDias.Text.Trim());
            fechaLimite = dtpPrestamo.Value.Date.AddDays(dias);

            lblFechaLim.Text = "Fecha limite: " + fechaLimite.ToString("dd/MM/yyyy");
            lblRetraso.Text = "";
            lblMora.Text = "";

            prestamoActivo = true;
            BloquearDatos(true);

        }

        private void btnDevolver_Click(object sender, EventArgs e)
        {

            if (!prestamoActivo)
            {
                MessageBox.Show("No hay un prestamo registrado para devolver.",
                    "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidarDevolucion())
            {
                MessageBox.Show("Hay campos invalidos. Corrija los datos marcados.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult respuesta = MessageBox.Show("Desea confirmar la devolucion del libro?",
                "Confirmar devolucion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (respuesta == DialogResult.No)
                return;

            int diasRetraso = (dtpDevolucion.Value.Date - fechaLimite).Days;
            if (diasRetraso < 0) diasRetraso = 0;

            double mora = diasRetraso * MORA_POR_DIA;
            moraAcumulada += mora;

            lblRetraso.Text = "Retraso: " + diasRetraso + " dia(s)";
            lblMora.Text = "Mora: RD$" + mora.ToString("N2") +
                           "  |  Acumulado: RD$" + moraAcumulada.ToString("N2");

            if (diasRetraso > 0)
            {
                MessageBox.Show("El libro se entrego con retraso.",
                    "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            MessageBox.Show("Dias de retraso: " + diasRetraso +
                            "\nMora a pagar: RD$" + mora.ToString("N2"),
                "Informacion", MessageBoxButtons.OK, MessageBoxIcon.Information);

            prestamoActivo = false;
            BloquearDatos(false);

            txtEstudiante.Clear();
            txtCodigo.Clear();
            txtTitulo.Clear();
            txtDias.Clear();
            dtpPrestamo.Value = DateTime.Today;
            dtpDevolucion.Value = DateTime.Today;
            lblFechaLim.Text = "";
            epError.Clear();
            txtEstudiante.Focus();

        }

        private void btnSalir_Click(object sender, EventArgs e)
        {

            DialogResult respuesta = MessageBox.Show("Desea salir de la aplicacion?",
        "Salir", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
                this.Close();

        }
    }
}
