namespace Ders3
{
    public partial class DigemBank : Form
    {
        decimal bakiye = 1000;
        public DigemBank()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            lblBakiye.Text = bakiye.ToString("N2") + " TL";
        }

        private void btnParaCek_Click(object sender, EventArgs e)
        {
            decimal tutar = Convert.ToDecimal(txtTutar.Text);

            if (tutar > bakiye)
            {
                MessageBox.Show("Bakiye Yetersiz");
                return;
            }

            bakiye = bakiye - tutar;

            lblBakiye.Text = bakiye.ToString("N2");

            MessageBox.Show("Para çekme işlemi başarılı");
        }

        private void btnParaYatir_Click(object sender, EventArgs e)
        {
            decimal tutar = Convert.ToDecimal(txtTutar.Text);

            bakiye = bakiye + tutar;
            lblBakiye.Text = bakiye.ToString("N2");
            MessageBox.Show("Para yatırma işlemi başarılı");
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
