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
    public partial class FormBodegas : Form
    {
        private int? _idSeleccionado = null;

        public FormBodegas()
        {
            InitializeComponent();
        }     
        private void FormBodegas_Load(object sender, EventArgs e)
        {
            CargarDatos();
        }

        private void CargarDatos()
        {
            label1.Visible = false;
            txtCodigo.Visible= false;
            using (var db = new AppDb())
            {
                dgvBodegas.DataSource = db.Bodegas
                    .OrderBy(b => b.Codigo)
                    .Select(b => new { b.Codigo, b.Descripcion, b.Ubicacion, b.Responsable })
                    .ToList();
            }
            dgvBodegas.ClearSelection();
            _idSeleccionado = null;
        }

        private void LimpiarFormulario()
        {
            txtDescripcion.Text = "";
            txtUbicacion.Text = "";
            txtResponsable.Text = "";
            errorProvider1.SetError(txtDescripcion, "");
            errorProvider1.SetError(txtUbicacion, "");
            errorProvider1.SetError(txtResponsable, "");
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
            else
            {
                errorProvider1.SetError(txtDescripcion, "");
            }

            if (string.IsNullOrWhiteSpace(txtUbicacion.Text))
            {
                errorProvider1.SetError(txtUbicacion, "La ubicación es obligatoria");
                ok = false;
            }
            else
            {
                errorProvider1.SetError(txtUbicacion, "");
            }

            if (string.IsNullOrWhiteSpace(txtResponsable.Text))
            {
                errorProvider1.SetError(txtResponsable, "Responsable es obligatorio");
                ok = false;
            }
            else
            {
                errorProvider1.SetError(txtResponsable, "");
            }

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
                    var bdg = new Bodega
                    {
                        Descripcion = txtDescripcion.Text.Trim(),
                        Ubicacion = txtUbicacion.Text.Trim(),
                        Responsable = txtResponsable.Text.Trim()
                    };
                    db.Bodegas.Add(bdg);
                }
                else
                {
                    var bdg = db.Bodegas.Find(_idSeleccionado.Value);
                    if (bdg == null) return;

                    bdg.Descripcion = txtDescripcion.Text.Trim();
                    bdg.Ubicacion = txtUbicacion.Text.Trim();
                    bdg.Responsable = txtResponsable.Text.Trim();
                }

                db.SaveChanges();
                MessageBox.Show("Bodega guardado correctamente");
            }

            CargarDatos();
            LimpiarFormulario();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (_idSeleccionado == null)
            {
                MessageBox.Show("Seleccione una bodega de la lista.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Los campos ya se cargan en SelectionChanged
            txtDescripcion.Focus();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (_idSeleccionado == null)
            {
                MessageBox.Show("Seleccione una bodega para eliminar.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var r = MessageBox.Show("¿Desea eliminar la bodega seleccionada?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r != DialogResult.Yes) return;

            using (var db = new AppDb())
            {
                var bdg = db.Bodegas.Find(_idSeleccionado.Value);
                if (bdg != null)
                {
                    db.Bodegas.Remove(bdg);
                    db.SaveChanges();
                }
            }

            CargarDatos();
            LimpiarFormulario();
        }

        private void dgvBodegas_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvBodegas.CurrentRow == null || dgvBodegas.CurrentRow.Index < 0) return;

            var row = dgvBodegas.CurrentRow;
            if (row.Cells["Codigo"] == null) return;

            _idSeleccionado = (int?)row.Cells["Codigo"].Value;
            if (_idSeleccionado == null) return;

            // cargar campos
            txtDescripcion.Text = row.Cells["Descripcion"].Value?.ToString() ?? "";
            txtUbicacion.Text = row.Cells["Ubicacion"].Value?.ToString() ?? "";
            txtResponsable.Text = row.Cells["Responsable"].Value?.ToString() ?? "";
        }
    }
}

