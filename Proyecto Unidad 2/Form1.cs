namespace Proyecto_Unidad_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnReporte_Click(object sender, EventArgs e)
        {
            Form2 nuevo = new Form2();
            nuevo.ShowDialog();
        }
    }
}
