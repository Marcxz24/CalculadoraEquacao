namespace CalculadoraEquacao
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            txtA.KeyPress += ApenasNumeros_KeyPress;
            txtB.KeyPress += ApenasNumeros_KeyPress;
            txtC.KeyPress += ApenasNumeros_KeyPress;
        }

        private void ApenasNumeros_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar) && (e.KeyChar != ',' || (sender as TextBox).Text.Contains(',')))
            {
                e.Handled = true;
            }
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            try
            {
                double a = double.Parse(txtA.Text);
                double b = double.Parse(txtB.Text);
                double c = double.Parse(txtC.Text);

                if (a == 0)
                {
                    MessageBox.Show("O valor de A deve ser diferente de 0 para uma equação de 2º grau.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                double delta = (b * b) - (4 * a * c);
                lblDelta.Text = $"Δ (Delta) = {delta:F2}";

                if (delta < 0)
                {
                    lblResultado.Text = "Não existem raízes reais.";
                    lblResultado.ForeColor = Color.DarkRed;
                }
                else if (delta == 0)
                {
                    double x = (-b + Math.Sqrt(delta)) / (2 * a);
                    lblResultado.Text = $"Duas raízes reais e iguais: x' = x'' = {x:F2}";
                    lblResultado.ForeColor = Color.Goldenrod;
                }
                else
                {
                    double x1 = (-b + Math.Sqrt(delta)) / (2 * a);
                    double x2 = (-b - Math.Sqrt(delta)) / (2 * a);
                    lblResultado.Text = $"Duas raízes reais distintas:\nX' = {x1:F2}\nX'' = {x2:F2}";
                    lblResultado.ForeColor = Color.Aquamarine;
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Digite apenas números válidos em A, B e C.", "Erro de Formato", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimparTela_Click(object sender, EventArgs e)
        {
            txtA.Clear();
            txtB.Clear();
            txtC.Clear();
            lblResultado.Text = "";
            lblDelta.Text = "";
        }
    }
}
