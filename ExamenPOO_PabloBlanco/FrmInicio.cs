using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CapaDatos;
using Entidades;

namespace ExamenPOO_PabloBlanco
{
    public partial class FrmInicio : Form
    {
        PacienteDAO pacienteDAO = new PacienteDAO();
        public FrmInicio()
        {
            InitializeComponent();
            MostrarPacientes();
        }

        private void MostrarPacientes()
        {
            dgvPacientes.DataSource = pacienteDAO.MostrarPacientes();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            Paciente p = new Paciente()
            {
                Nombre = txtNombre.Text,
                Raza = txtRaza.Text,
                Edad = int.Parse(txtEdad.Text),
                Dueño = txtDueño.Text,
                Telefono = txtTelefono.Text
            };
            pacienteDAO.InsertarPaciente(p);
            MostrarPacientes();
            LimpiarCampos();
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            Paciente p = new Paciente()
            {
                IdPaciente = Convert.ToInt32(dgvPacientes.CurrentRow.Cells[0].Value),
                Nombre = txtNombre.Text,
                Raza = txtRaza.Text,
                Edad = int.Parse(txtEdad.Text),
                Dueño = txtDueño.Text,
                Telefono = txtTelefono.Text
            };
            pacienteDAO.ModificarPaciente(p);
            MostrarPacientes();
            LimpiarCampos();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(dgvPacientes.CurrentRow.Cells[0].Value);
            pacienteDAO.EliminarPaciente(id);
            MostrarPacientes();
            LimpiarCampos();
        }

        private void dgvPacientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txtNombre.Text = dgvPacientes.CurrentRow.Cells["Nombre"].Value.ToString();
            txtRaza.Text = dgvPacientes.CurrentRow.Cells["Raza"].Value.ToString();
            txtEdad.Text = dgvPacientes.CurrentRow.Cells["Edad"].Value.ToString();
            txtDueño.Text = dgvPacientes.CurrentRow.Cells["Dueño"].Value.ToString();
            txtTelefono.Text = dgvPacientes.CurrentRow.Cells["Telefono"].Value.ToString();
        }

        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtRaza.Clear();
            txtEdad.Clear();
            txtDueño.Clear();
            txtTelefono.Clear();
        }
        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
