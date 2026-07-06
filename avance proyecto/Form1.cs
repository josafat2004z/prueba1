using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace avance_proyecto
{
    public partial class Form1 : Form
    {
        private string conexionString = "Data Source=DESKTOP-JIMES4A;Initial Catalog=Northwind;Integrated Security=True;TrustServerCertificate=True";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            RefrescarTodo();
        }

        private void RefrescarTodo()
        {
            CargarComboCategorias();
            CargarGridCategorias();
            CargarGridProductosCompleto();
            LimpiarFormulario();
        }

        private void LimpiarFormulario()
        {
            txtNombre.Clear();
            txtDescripcion.Clear();
            dgvCategorias.ClearSelection();
        }

        private void CargarComboCategorias()
        {
            try
            {
                using SqlConnection con = new SqlConnection(conexionString);
                string query = "SELECT CategoryID, CategoryName FROM Categories ORDER BY CategoryName";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                DataRow filaDefecto = dt.NewRow();
                filaDefecto["CategoryID"] = 0;
                filaDefecto["CategoryName"] = "[ Mostrar Todos ]";
                dt.Rows.InsertAt(filaDefecto, 0);

                cmbCategorias.DataSource = dt;
                cmbCategorias.DisplayMember = "CategoryName";
                cmbCategorias.ValueMember = "CategoryID";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar combo: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarGridCategorias()
        {
            try
            {
                using SqlConnection con = new SqlConnection(conexionString);
                string query = "SELECT CategoryID as [ID], CategoryName as [Categoría], Description as [Descripción] FROM Categories";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvCategorias.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar categorías: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarGridProductosCompleto()
        {
            try
            {
                using SqlConnection con = new SqlConnection(conexionString);
                string query = @"SELECT P.ProductID as [ID], P.ProductName as [Producto], 
                                 P.UnitPrice as [Precio], P.UnitsInStock as [Stock], 
                                 C.CategoryName as [Categoría]
                                 FROM Products P 
                                 INNER JOIN Categories C ON P.CategoryID = C.CategoryID";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvProductos.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar productos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbCategorias_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbCategorias.SelectedValue != null && int.TryParse(cmbCategorias.SelectedValue.ToString(), out int idCat))
            {
                if (idCat == 0)
                {
                    CargarGridProductosCompleto();
                    return;
                }

                try
                {
                    using SqlConnection con = new SqlConnection(conexionString);
                    string query = @"SELECT P.ProductID as [ID], P.ProductName as [Producto], 
                                     P.UnitPrice as [Precio], P.UnitsInStock as [Stock], 
                                     C.CategoryName as [Categoría]
                                     FROM Products P 
                                     INNER JOIN Categories C ON P.CategoryID = C.CategoryID
                                     WHERE P.CategoryID = @CategoryID";

                    using SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@CategoryID", idCat);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvProductos.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al filtrar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnCrear_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El nombre de la categoría es obligatorio.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using SqlConnection con = new SqlConnection(conexionString);
                string query = "INSERT INTO Categories (CategoryName, Description) VALUES (@CategoryName, @Description)";

                using SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CategoryName", txtNombre.Text.Trim());
                cmd.Parameters.AddWithValue("@Description", txtDescripcion.Text.Trim());

                con.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Categoría agregada con éxito.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);

                RefrescarTodo();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al crear categoría: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvCategorias.CurrentRow == null)
            {
                MessageBox.Show("Selecciona una categoría de la tabla primero.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El nombre no puede estar vacío.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int idCategoria = Convert.ToInt32(dgvCategorias.CurrentRow.Cells["ID"].Value);

                using SqlConnection con = new SqlConnection(conexionString);
                string query = "UPDATE Categories SET CategoryName = @CategoryName, Description = @Description WHERE CategoryID = @CategoryID";

                using SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CategoryName", txtNombre.Text.Trim());
                cmd.Parameters.AddWithValue("@Description", txtDescripcion.Text.Trim());
                cmd.Parameters.AddWithValue("@CategoryID", idCategoria);

                con.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Categoría actualizada con éxito.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);

                RefrescarTodo();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al editar categoría: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvCategorias.CurrentRow == null)
            {
                MessageBox.Show("Selecciona una categoría de la tabla primero.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idCategoria = Convert.ToInt32(dgvCategorias.CurrentRow.Cells["ID"].Value);
            string nombreCat = dgvCategorias.CurrentRow.Cells["Categoría"].Value.ToString();

            DialogResult resultado = MessageBox.Show($"¿Seguro que deseas eliminar la categoría '{nombreCat}'?", "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                try
                {
                    using SqlConnection con = new SqlConnection(conexionString);
                    string query = "DELETE FROM Categories WHERE CategoryID = @CategoryID";

                    using SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@CategoryID", idCategoria);

                    con.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Categoría eliminada con éxito.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    RefrescarTodo();
                }
                catch (SqlException ex) when (ex.Number == 547)
                {
                    MessageBox.Show("No se puede eliminar la categoría porque existen productos vinculados a ella.", "Error de Restricción", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al eliminar categoría: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dgvCategorias_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvCategorias.CurrentRow != null)
            {
                txtNombre.Text = dgvCategorias.CurrentRow.Cells["Categoría"].Value?.ToString();
                txtDescripcion.Text = dgvCategorias.CurrentRow.Cells["Descripción"].Value?.ToString();
            }
        }

        private void lblListaCategorias_Click(object sender, EventArgs e)
        {

        }
    }
}