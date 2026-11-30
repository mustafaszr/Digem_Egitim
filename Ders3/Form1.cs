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
            label3.Text = bakiye.ToString() + " TL";
        }
    }
}
