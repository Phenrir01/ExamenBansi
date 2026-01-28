using Azure;
using clsExamen.Business;
using clsExamen.Data;
using System.Data;
using System.Windows.Forms;

namespace BsiExamen.App
{
    public partial class frmMain : Form
    {
        private int btnPresionado = 0;
        private int Acceso_a_Datos = 0;
        public frmMain()
        {
            InitializeComponent();

        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            Init();
        }

        private void Init()
        {
            consultar();
            cmbDatos.SelectedIndex = 0;
            InitBotones(true);
            InitGrid();
            LimpiarTextBoxes();
            HabilitaControles(false);
        }

        private void LimpiarTextBoxes()
        {
            txtId.Text = string.Empty;
            txtNombre.Text = string.Empty;
            txtDescripcion.Text = string.Empty;
        }

        private void HabilitaControles(bool activar)
        {
            txtNombre.Enabled = activar;
            txtDescripcion.Enabled = activar;
        }
        private void InitBotones(bool activar)
        {
            btnGuardar.Enabled = !activar;
            btnGuardar.Visible = !activar;
            btnCancelar.Enabled = !activar;
            btnCancelar.Visible = !activar;
            btnAgregar.Enabled = activar;
            btnAgregar.Visible = activar;
            btnActualizar.Enabled = activar;
            btnActualizar.Visible = activar;
            btnConsultar.Enabled = activar;
            btnConsultar.Visible = activar;
            btnEliminar.Enabled = activar;
            btnEliminar.Visible = activar;
        }

        private void InitGrid()
        {
            //Colores Alternos para filas pares e impares
            grdExamenes.RowsDefaultCellStyle.BackColor = Color.Azure;
            grdExamenes.AlternatingRowsDefaultCellStyle.BackColor = Color.LightBlue;

            grdExamenes.RowHeadersVisible = false;
        }

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            consultar();
        }

        private void consultar()
        {
            btnPresionado = 1;
            txtId.Enabled = true;
            HabilitaControles(true);
            DataTable result = new();
            ExamenDTO examen = new();
            examen.IdExamen = string.IsNullOrEmpty(txtId.Text) ? null : int.Parse(txtId.Text.Trim());
            examen.Nombre = txtNombre.Text.Trim();
            examen.Descripcion = txtDescripcion.Text.Trim();
            using (IAcceso access = new Acceso(Acceso_a_Datos))
            {
                //int id = int.Parse(txtId.Text.Trim());
                result = access.Consultar(examen);
                if (result is null || result.Rows.Count <= 0)
                {
                    grdExamenes.DataSource = null;
                    grdExamenes.Refresh();
                    MessageBox.Show("No se obtuvieron datos de la DB.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                if (result.Columns[0].ColumnName == "Codigo_Retorno")
                {
                    grdExamenes.DataSource = null;
                    grdExamenes.Refresh();
                    string? MensajeRetorno = result.Rows[0].Field<string>("Descripcion_Retorno");
                    MessageBox.Show(MensajeRetorno, "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                grdExamenes.DataSource = null;
                grdExamenes.DataSource = result;
                grdExamenes.Refresh();
                MessageBox.Show("Examenes obtenidos satisfactoriamente.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            btnPresionado = 2;
            txtId.Enabled = false;
            LimpiarTextBoxes();
            HabilitaControles(true);
            InitBotones(false);
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            btnPresionado = 3;
            txtId.Enabled = false;
            HabilitaControles(true);
            InitBotones(false);
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            using (IValidaciones valida = new Validaciones())
            {
                if (!valida.ValidarTexto(txtNombre.Text))
                {
                    MessageBox.Show("El Nombre del examen no debe estar vacío.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }
                if (!valida.ValidarTexto(txtDescripcion.Text))
                {
                    MessageBox.Show("La descripción del examen no debe estar vacía.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }
            }
            using (IAcceso access = new Acceso(Acceso_a_Datos))
            {
                ExamenDTO examen = new();
                ResponseDTO response = new();
                examen.IdExamen = string.IsNullOrEmpty(txtId.Text) ? null : int.Parse(txtId.Text.Trim());
                examen.Nombre = txtNombre.Text.Trim();
                examen.Descripcion = txtDescripcion.Text.Trim();
                switch (btnPresionado)
                {
                    case 2:
                        response = access.Agregar(examen);
                        MessageBox.Show(response.MensajeRetorno, "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        break;
                    case 3:
                        response = access.Actualizar(examen);
                        MessageBox.Show(response.MensajeRetorno, "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        break;
                }
            }
            LimpiarTextBoxes();
            consultar();
            HabilitaControles(false);
            InitBotones(true);
        }


        private void btnEliminar_Click(object sender, EventArgs e)
        {
            using (IValidaciones valida = new Validaciones())
            {
                if (!valida.ValidarNumero(txtId.Text))
                {
                    MessageBox.Show("El Id del examen no es valido.\r\n Intente con un valor numérico mayor que 0.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }
            }
            DialogResult result = MessageBox.Show($"Desea eliminar el examen: {txtNombre.Text.Trim()}?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                using (IAcceso access = new Acceso(Acceso_a_Datos))
                {
                    ResponseDTO response = new();
                    int id = int.Parse(txtId.Text.Trim());
                    response = access.Eliminar(id);
                    MessageBox.Show(response.MensajeRetorno, "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }

            LimpiarTextBoxes();
            consultar();
            HabilitaControles(false);
            InitBotones(true);
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            HabilitaControles(false);
            InitBotones(true);
        }

        private void grdExamenes_SelectionChanged(object sender, EventArgs e)
        {
            if (grdExamenes.SelectedRows.Count > 0)
            {
                txtId.Text = grdExamenes.SelectedRows[0].Cells["IdExamen"].Value.ToString();
                txtNombre.Text = grdExamenes.SelectedRows[0].Cells["Nombre"].Value.ToString();
                txtDescripcion.Text = grdExamenes.SelectedRows[0].Cells["Descripcion"].Value.ToString();
            }
        }

        private void cmbDatos_SelectedIndexChanged(object sender, EventArgs e)
        {
            Acceso_a_Datos = cmbDatos.SelectedIndex;
        }
    }
}
