using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static Proyecto_Unidad_2.Form1;

namespace Proyecto_Unidad_2
{
    public partial class Form2 : Form
    {
        private List<Alumno> listaAlumn;
        public Form2(List<Alumno> listaAlumn)
        {
            InitializeComponent();
            this.listaAlumn = listaAlumn;
            CargarAlumnos();
        }
        private void CargarAlumnos()
        {
            for (int i = 0; i < listaAlumn.Count(); i++)
            {
                cmbID.Items.Add(listaAlumn[i].ID);
            }

        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show("Quieres Cerrar?", "Cerrar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (respuesta == DialogResult.Yes)
            {
                Application.Exit();

            }

        }

        private void btnRegrasar_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show("Quieres volver?", "Volver", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (respuesta == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void btnGenerar_Click(object sender, EventArgs e)
        {
            string id = cmbID.SelectedItem.ToString();
            for (int i = 0; i < listaAlumn.Count(); i++)
            {
                if(id == listaAlumn[i].ID)
                {
                    txtFecha.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
                    txtID.Text = listaAlumn[i].ID.ToString();
                    txtNom.Text = listaAlumn[i].Nombre.ToString();
                    txtAp.Text = listaAlumn[i].Apellido.ToString();
                    txtCarr.Text = listaAlumn[i].Carrera.ToString();
                    txtCorr.Text = listaAlumn[i].Correo.ToString();
                    txtSem.Text = listaAlumn[i].Semestre.ToString();
                    txtTel.Text = listaAlumn[i].Telefono.ToString();
                    

                }
            }

        }
    }
}
