using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using _4JLSC_LuceroLopez_10._01.Core;
using _4JLSC_LuceroLopez_10._01.Infrastructure;

namespace _4JLSC_LuceroLopez_10._01
{
    public partial class Form1 : Form
    {
        private const string ConexionSQL = "Server=localhost;Port=3306;Database=Tabla_registro3;Uid=root;Password=1234;";
        private readonly RegistroBD registro;

        public Form1()

        {
            InitializeComponent();
            registro = new RegistroBD(ConexionSQL);

            dgvRegistro.AutoGenerateColumns = true;
            dgvRegistro.ReadOnly = true;
            dgvRegistro.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            //BOTON BUSCAR
            btbuscar.Click += btbuscar_Click;
        }

        private void CargarRegistro()
        {
            try
            {
                List<Registro> lista = registro.GetRegistro();
                dgvRegistro.DataSource = lista;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar registros:" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btbuscar_Click(object sender, EventArgs e)
        {
            string filtro = tbbuscar.Text.Trim();
            try
            {
                List<Registro> resultados;
                if (string.IsNullOrEmpty(filtro))
                {
                    resultados = registro.GetRegistro();
                }
                else
                {
                    resultados = registro.BuscarUsuarios(filtro);
                }
                dgvRegistro.DataSource = resultados;
                if (resultados.Count == 0)
                    MessageBox.Show("No se encontraron registros con ese criterio.", "Sin resultados", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error en la busqueda: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btmostrartodos_Click(object sender, EventArgs e)
        {
            CargarRegistro();
        }
    }
}
