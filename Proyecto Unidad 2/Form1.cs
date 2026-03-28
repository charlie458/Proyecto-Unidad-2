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
            List<Alumno> listaAlumnos = new List<Alumno>();
            for (int i = 0; i < dgvAlumnos.Rows.Count; i++)
            {
                string valID = dgvAlumnos.Rows[i].Cells[0].Value?.ToString();
                string nom = dgvAlumnos.Rows[i].Cells[1].Value?.ToString();
                string ap = dgvAlumnos.Rows[i].Cells[2].Value?.ToString();
                string cor = dgvAlumnos.Rows[i].Cells[3].Value?.ToString();
                int tel = 0;
                bool m = true;
                try
                {
                    tel = Convert.ToInt32(dgvAlumnos.Rows[i].Cells[4].Value);
                    m = true;
                }
                catch
                {
                    MessageBox.Show($"Numero de telefono no valido en la fila {i + 1}", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    m= false;
                    return;
                }
                string car = dgvAlumnos.Rows[i].Cells[5].Value?.ToString();
                string sem = dgvAlumnos.Rows[i].Cells[6].Value?.ToString();
                if (m)
                {
                    Alumno alumn = new Alumno(valID, nom, ap, cor, tel, car, sem);

                    listaAlumnos.Add(alumn);
                }

            }

            Form2 nuevo = new Form2(listaAlumnos);
            nuevo.ShowDialog();
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show("Quieres cerrar?", "cerrar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (respuesta == DialogResult.Yes)
            {
                this.Close();

            }
        }
        int filas;
        private void btnCrear_Click(object sender, EventArgs e)
        {
            filas = (int)nudFilas.Value;

            dgvAlumnos.Rows.Clear();
            dgvAlumnos.Columns.Clear();

            dgvAlumnos.Columns.Add("colID", "ID");
            dgvAlumnos.Columns.Add("colNom", "Nombre");
            dgvAlumnos.Columns.Add("colAp", "Apellido");
            dgvAlumnos.Columns.Add("colCorr", "Correo");
            dgvAlumnos.Columns.Add("colTel", "Telefono");
            dgvAlumnos.Columns.Add("colCarr", "Carrera");
            dgvAlumnos.Columns.Add("colSem", "Semestre");

            string id = "";
            // Crear filas vacías
            for (int i = 0; i < filas; i++)
            {
                id = (i + 1).ToString("D3");
                dgvAlumnos.Rows.Add(id);
            }
            
                

        }
        public class Alumno
        {
            public string ID { get; set; }
            public string Nombre { get; set; }
            public string Apellido { get; set; }
            public string Correo { get; set; }
            public int Telefono { get; set; }
            public string Carrera { get; set; }
            public string Semestre { get; set; }

            public Alumno (string id, string nombre, string apellido, string correo, int telefono, string carrera, string semestre)
            {
                ID = id;
                Nombre = nombre;
                Apellido = apellido;
                Correo = correo;
                Telefono = telefono;
                Carrera = carrera;
                Semestre = semestre;

            }



        }
    }
}
