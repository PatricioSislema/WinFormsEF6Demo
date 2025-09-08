using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WinFormsEF6Demo.Data;
using WinFormsEF6Demo.Models;

namespace WinFormsEF6Demo.Forms
{
    public partial class FormProductos : Form
    {
        private int? _idSeleccionado = null;

        public FormProductos()
        {
            InitializeComponent();
        }

        private void FormProductos_Load(object sender, EventArgs e)
        {
            CargarDatos();

            // Ajustar tamaño de columnas al contenido
            dgvProductos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvProductos.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            cmbEstado.Items.Clear();
            cmbEstado.Items.Add("A"); // Activo
            cmbEstado.Items.Add("I"); // Inactivo
            cmbEstado.SelectedIndex = 0; // Valor predeterminado "A"
        }

        private void CargarDatos()
        {
            using (var db = new AppDb())
            {
                dgvProductos.DataSource = db.Productos
                    .OrderBy(p => p.Descripcion)
                    .Select(p => new
                    {
                        p.Codigo,
                        p.Descripcion,
                        p.Estado,
                        p.PVP,
                        p.IVA
                    })
                    .ToList();
            }

            dgvProductos.ClearSelection();
            _idSeleccionado = null;
            LimpiarFormulario();
        }

        private void LimpiarFormulario()
        {
            txtDescripcion.Text = "";
            cmbEstado.Text = "";
            txtPVP.Text = "";
            txtIVA.Text = "";
            errorProvider1.Clear();
            _idSeleccionado = null;
        }

        private bool ValidarFormulario()
        {
            bool ok = true;

            if (string.IsNullOrWhiteSpace(txtDescripcion.Text))
            {
                errorProvider1.SetError(txtDescripcion, "La descripción es obligatoria");
                ok = false;
            }
            else errorProvider1.SetError(txtDescripcion, "");

            if (!decimal.TryParse(txtPVP.Text.Trim(), out _))
            {
                errorProvider1.SetError(txtPVP, "Ingrese un PVP válido");
                ok = false;
            }
            else errorProvider1.SetError(txtPVP, "");

            if (!int.TryParse(txtIVA.Text.Trim(), out _))
            {
                errorProvider1.SetError(txtIVA, "Ingrese un IVA válido");
                ok = false;
            }
            else errorProvider1.SetError(txtIVA, "");

            return ok;
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
            txtDescripcion.Focus();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarFormulario()) return;

            using (var db = new AppDb())
            {
                if (_idSeleccionado == null)
                {
                    var prod = new Producto
                    {
                        Descripcion = txtDescripcion.Text.Trim().ToUpper(),
                        Estado = cmbEstado.Text.Trim().ToUpper(),
                        PVP = decimal.Parse(txtPVP.Text.Trim()),
                        IVA = int.Parse(txtIVA.Text.Trim())
                    };
                    db.Productos.Add(prod);
                }
                else
                {
                    var prod = db.Productos.Find(_idSeleccionado.Value);
                    if (prod == null) return;

                    prod.Descripcion = txtDescripcion.Text.Trim().ToUpper();
                    prod.Estado = cmbEstado.Text.Trim().ToUpper();
                    prod.PVP = decimal.Parse(txtPVP.Text.Trim());
                    prod.IVA = int.Parse(txtIVA.Text.Trim());
                }

                db.SaveChanges();
            }

            CargarDatos();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (_idSeleccionado == null)
            {
                MessageBox.Show("Seleccione un producto de la lista.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            txtDescripcion.Focus();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (_idSeleccionado == null)
            {
                MessageBox.Show("Seleccione un producto para eliminar.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var r = MessageBox.Show("¿Desea eliminar el producto seleccionado?",
                "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (r != DialogResult.Yes) return;

            using (var db = new AppDb())
            {
                var prod = db.Productos.Find(_idSeleccionado.Value);
                if (prod != null)
                {
                    db.Productos.Remove(prod);
                    db.SaveChanges();
                }
            }

            CargarDatos();
        }

        private void dgvProductos_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvProductos.CurrentRow == null || dgvProductos.CurrentRow.Index < 0) return;

            var row = dgvProductos.CurrentRow;
            if (row.Cells["Codigo"] == null) return;

            _idSeleccionado = (int?)row.Cells["Codigo"].Value;
            if (_idSeleccionado == null) return;

            // Cargar campos
            txtDescripcion.Text = row.Cells["Descripcion"].Value?.ToString().ToUpper() ?? "";
            cmbEstado.Text = row.Cells["Estado"].Value?.ToString().ToUpper() ?? "";
            txtPVP.Text = row.Cells["PVP"].Value?.ToString() ?? "";
            txtIVA.Text = row.Cells["IVA"].Value?.ToString() ?? "";
        }
    }
}



