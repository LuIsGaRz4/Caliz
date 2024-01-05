using Sistema.Inventarios.Utilities;
using Sistema.Inventarios.Applications;
using Sistema.Inventarios.Utilities.Message;

#nullable disable
namespace Sistema.Inventarios
{
    public partial class frmInventory : Form
    {
        #region Constructors
        readonly ProductsService products;
        private List<Button> buttons;
        private List<TextBox> textBoxes;
        private List<ComboBox> comboBoxes;
        private int productId;

        public frmInventory()
        {
            InitializeComponent();
           
            // Inicializa el servicio de productos y lista las unidades de medida y productos
            products = new();
            ListUnitMeasurement();
            ListProducts();
            btnUpdate.Enabled = false;            
        }
        #endregion

        #region Event Handlers
        /// <summary>
        /// Maneja el evento de clic en el botón "Agregar".
        /// </summary>
        private async void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtProductName.TxtIsempty())
                MsgBox.ShowWarning("El nombre del producto es obligatorio.");
            else if (txtProductDescription.TxtIsempty())
                MsgBox.ShowWarning("La descripción del producto es obligatoria.");
            else if (cbUnitMeasurement.IsSelectedAtPositionZero())
                MsgBox.ShowWarning("Selecciona una unidad de medida válida para el producto.");
            else if (txtCurrentAmount.TxtIsempty())
                MsgBox.ShowWarning("La cantidad actual del producto es obligatoria.");
            else if (txtPriceSale.TxtIsempty())
                MsgBox.ShowWarning("El precio mínimo del producto es obligatorio.");
            else if (txtStockMinimum.TxtIsempty())
                MsgBox.ShowWarning("El stock mínimo del producto es obligatorio.");
            else if (txtBarCode.TxtIsempty())
                MsgBox.ShowWarning("El código de barras del producto es obligatorio.");
            else
            {
                // Muestra una confirmación al usuario antes de dar de alta el producto
                var result = MsgBox.ShowQuestion($"¿Está seguro de que desea dar de alta el producto '{txtProductName.Text}'?",
                                                 "Confirmación de Alta de Producto");

                // Se verifica la respuesta del usuario
                if (result == DialogResult.Yes)
                {
                    // Se llama al método de registro de producto de forma asíncrona
                    await products.ProductRegistrationAsync(txtProductName.Text,
                                                             txtProductDescription.Text,
                                                             cbUnitMeasurement.Text,
                                                             Convert.ToInt32(txtCurrentAmount.Text),
                                                             decimal.Parse(txtPriceSale.Text),
                                                             txtStockMinimum.Text,
                                                             txtBarCode.Text);

                    // Se limpia los controles después de dar de alta el producto
                    ClearControls();
                }
            }
        }

        /// <summary>
        /// Maneja el evento de presionar la tecla Enter en el cuadro de búsqueda.
        /// </summary>
        private void txtSearchProducts_KeyDown(object sender, KeyEventArgs e)
        {
            // Se verifica si la tecla presionada es Enter
            if (e.KeyCode == Keys.Enter)
            {
                // Limpia las filas existentes en el DataGridView
                dgvInventoryProducts.Rows.Clear();

                // Se realiza la búsqueda de productos con el texto proporcionado
                ListProducts(txtSearchProducts.Text.Trim());
            }
        }

        /// <summary>
        /// Maneja el evento de clic en el botón "Cancelar".
        /// </summary>
        private void btnCancel_Click(object sender, EventArgs e)
        {
            // Limpia todos los controles del formulario
            ClearControls();

            // Habilita todos los controles y deshabilita el botón de actualización
            this.EnableAllControls();
            btnUpdate.Enabled = false;
        }

        /// <summary>
        /// Maneja el evento de clic en el botón "Eliminar".
        /// </summary>
        private async void btnDelete_Click(object sender, EventArgs e)
        {
            // Verificamos si hay al menos una fila seleccionada
            if (dgvInventoryProducts.SelectedRows.Count > 0)
            {
                // Obtenemos el valor de la columna "dgvtProductId" de la fila seleccionada
                int productId = Convert.ToInt32(dgvInventoryProducts.SelectedRows[0].Cells[0].Value);

                // Obtenemos el valor de la columna "dgvtProductName" de la fila seleccionada
                string productName = dgvInventoryProducts.SelectedRows[0].Cells[1].Value.ToString();

                // Solicitamos la confirmación del usuario
                var result = MsgBox.ShowQuestion($"¿Estás seguro de que deseas borrar el producto {productName.Trim()}?",
                                                 "Confirmación de Baja de Producto");

                // Se verifica la respuesta del usuario
                if (result == DialogResult.Yes)
                {
                    // Intentar eliminar el producto y manejar posibles excepciones
                    try
                    {
                        await products.DeleteProductAsync(productId);
                        ListProducts();
                    }
                    catch (Exception ex)
                    {
                        // Manejar cualquier excepción que pueda ocurrir durante la eliminación del producto
                        MsgBox.ShowError($"Error al borrar el producto: {ex.Message}");
                    }
                }
            }
        }

        /// <summary>
        /// Maneja el evento de clic en el botón "Actualizar".
        /// </summary>
        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            // Verifica si el campo de precio mínimo no está vacío
            if (txtPriceSale.TxtIsempty())
                MsgBox.ShowWarning("El precio mínimo del producto es obligatorio.");
            // Verifica si el campo de stock mínimo no está vacío
            else if (txtStockMinimum.TxtIsempty())
                MsgBox.ShowWarning("El stock mínimo del producto es obligatorio.");
            else
            {
                // Solicita confirmación al usuario para la actualización del producto
                var result = MsgBox.ShowQuestion($"¿Estás seguro de que deseas actualizar el producto {txtProductName.Text.Trim()}?",
                                                 "Confirmación de Actualización de Producto");

                // Verifica la respuesta del usuario
                if (result == DialogResult.Yes)
                {
                    try
                    {
                        // Intenta realizar la actualización del producto y maneja posibles excepciones
                        await products.UpdateProductAsync(productId, decimal.Parse(txtPriceSale.Text), Convert.ToInt32(txtStockMinimum.Text));
                        ClearControls();

                        // Habilita todos los controles y deshabilita el botón de actualización
                        this.EnableAllControls();
                        btnUpdate.Enabled = false;
                    }
                    catch (Exception ex)
                    {
                        // Muestra un mensaje de error en caso de excepción durante la actualización del producto
                        MsgBox.ShowError($"Error al actualizar el producto: {ex.Message}");
                    }
                }
            }
        }

        /// <summary>
        /// Maneja el evento de doble clic en una celda del DataGridView "dgvInventoryProducts".
        /// </summary>
        /// <param name="sender">Objeto que genera el evento.</param>
        /// <param name="e">Argumentos del evento, incluyendo la información de la celda.</param>
        private void dgvInventoryProducts_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // Verifica si el índice de la celda es válido y si la fila seleccionada es válida
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && dgvInventoryProducts.SelectedRows.Count > 0)
            {
                // Habilita el botón de actualización
                btnUpdate.Enabled = true;

                // Deshabilita otros botones utilizando la extensión EnableDisableButtons
                buttons = new() { btnAdd, btnDelete };
                buttons.EnableDisableButtons(false);

                // Deshabilita cuadros de texto utilizando la extensión EnableDisableTextBox
                textBoxes = new() { txtSearchProducts, txtProductName, txtProductDescription, txtCurrentAmount, txtBarCode };
                textBoxes.EnableDisableTextBox(false);

                // Deshabilita el cuadro de lista desplegable (ComboBox) utilizando la extensión EnableDisableComboBox
                comboBoxes = new() { cbUnitMeasurement };
                comboBoxes.EnableDisableComboBox(false);

                // Obtiene el valor de la columna "dgvtProductId" de la fila seleccionada
                productId = Convert.ToInt32(dgvInventoryProducts.SelectedRows[0].Cells[0].Value.ToString());

                // Se asignan valores a los textbox según la fila seleccionada
                txtProductName.Text = dgvInventoryProducts.SelectedRows[0].Cells[1].Value.ToString();
                txtProductDescription.Text = dgvInventoryProducts.SelectedRows[0].Cells[2].Value.ToString();
                txtCurrentAmount.Text = dgvInventoryProducts.SelectedRows[0].Cells[4].Value.ToString();
                txtPriceSale.Text = dgvInventoryProducts.SelectedRows[0].Cells[5].Value.ToString();
                txtStockMinimum.Text = dgvInventoryProducts.SelectedRows[0].Cells[6].Value.ToString();
                txtBarCode.Text = dgvInventoryProducts.SelectedRows[0].Cells[7].Value.ToString();
            }
        }

        #endregion

        #region Private Methods
        /// <summary>
        /// Llena el ComboBox de unidades de medida con opciones predefinidas y establece la opción predeterminada.
        /// </summary>
        private void ListUnitMeasurement()
        {
            Cursor.Current = Cursors.WaitCursor;
            cbUnitMeasurement.Items.Add("Seleccione una opción");

            cbUnitMeasurement.Items.Add("Centímetros");
            cbUnitMeasurement.Items.Add("Metros");
            cbUnitMeasurement.Items.Add("Gramos");
            cbUnitMeasurement.Items.Add("Kilogramos");
            cbUnitMeasurement.Items.Add("Cajas");
            cbUnitMeasurement.Items.Add("Unidades");
            cbUnitMeasurement.Items.Add("Docenas");
            cbUnitMeasurement.Items.Add("Frascos");
            cbUnitMeasurement.Items.Add("Caja");
            cbUnitMeasurement.Items.Add("Paquete");
            cbUnitMeasurement.Items.Add("Litros");
            cbUnitMeasurement.Items.Add("Mililitros");
            cbUnitMeasurement.Items.Add("Metros");
            cbUnitMeasurement.Items.Add("Metros Cuadrados");
            cbUnitMeasurement.Items.Add("Metros Cúbicos");
            cbUnitMeasurement.Items.Add("Individual");
            cbUnitMeasurement.Items.Add("Matrimonial");
            cbUnitMeasurement.Items.Add("Queen Size");
            cbUnitMeasurement.Items.Add("King Size");
            cbUnitMeasurement.Items.Add("California King");
            cbUnitMeasurement.Items.Add("Otros");

            cbUnitMeasurement.SelectedIndex = 0;
            Cursor.Current = Cursors.Default;
        }

        /// <summary>
        /// Lista los productos en el DataGridView, ya sea todos o aquellos que coincidan con el texto de búsqueda.
        /// </summary>
        /// <param name="searchProducts">Texto de búsqueda para filtrar productos.</param>
        private async void ListProducts(string searchProducts = "")
        {
            Cursor.Current = Cursors.WaitCursor;
            // Limpiar las filas existentes en el DataGridView
            dgvInventoryProducts.Rows.Clear();

            // Obtener la lista de productos.
            List<Domain.Products> listProducts;

            if (searchProducts.IsNullOrEmpty())
                listProducts = await products.GetListOfProductsAsync();
            else
                listProducts = await products.SearchProductsAsync(searchProducts.Trim());

            // Verificar si la lista de productos no es nula antes de agregar las filas al DataGridView
            if (listProducts != null)
            {
                // Agregar las filas con los datos de la lista de productos
                foreach (var item in listProducts)
                {
                    dgvInventoryProducts.Rows.Add(item.ProductId,
                                                  item.ProductName,
                                                  item.ProductDescription,
                                                  item.UnitMeasurement,
                                                  item.CurrentQuantity,
                                                  item.UnitPrice,
                                                  item.CurrentStock,
                                                  item.Barcode);
                }
            }
            else
            {
                MsgBox.ShowError("No se pudo obtener la lista de productos.");
            }
            Cursor.Current = Cursors.Default;
        }

        /// <summary>
        /// Limpia todos los controles del formulario y vuelve a cargar las unidades de medida y productos.
        /// </summary>
        private void ClearControls()
        {
            // Limpia todos los TextBox dentro del formulario
            this.ClearTextBoxes();

            ListUnitMeasurement();
            ListProducts();
        }
        #endregion
    }
}