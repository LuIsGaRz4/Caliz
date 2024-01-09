using Sistema.Inventarios.Utilities;
using Sistema.Inventarios.Applications;
using Sistema.Inventarios.Utilities.Message;

namespace Sistema.Inventarios
{
    public partial class frmPurchase : Form
    {

        #region Constructors
        readonly PurchasesService purchases;
        readonly ProductsService products;
        private List<Button> buttons;
        private List<TextBox> textBoxes;
        private List<ComboBox> comboBoxes;
        private int productID;

        public frmPurchase()
        {
            InitializeComponent();

            products = new();

        }
        #endregion

        #region Event Handlers

        private void txtSearchProducts_KeyDown(object sender, KeyEventArgs e)
        {
            if (txtSearchProducts.Text.Trim().IsNullOrEmpty())
            {
                return;
            }

            if (e.KeyCode == Keys.Enter)
            {
                textBoxes.Clear();

                ProductSearch(txtSearchProducts.Text.Trim());
            }
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtBarCode.TxtIsempty())
                MsgBox.ShowWarning("El codigo de barras es obligatorio");
            else if (txtProductName.TxtIsempty())
                MsgBox.ShowWarning("El nombre es obligatorio");
            else if (txtQuantity.TxtIsempty())
                MsgBox.ShowWarning("La cantidad a comprar es obligatoria");
            else if (txtPricePurchase.TxtIsempty())
                MsgBox.ShowWarning("El precio unitario es obligatorio");
            else
            {
                var result = MsgBox.ShowQuestion($"¿Desea dar de alta la compra:" +
                    $"Producto: {txtProductName.Text}\n" +
                    $"Cantidad: {txtQuantity}\n" +
                    $"Total:    {txtTotalBuy}", "Confirmar");

                if (result == DialogResult.Yes)
                {
                    await purchases.PurchaseRegistrationAsync(productID, 
                                                              Convert.ToInt32(txtQuantity.Text),
                                                              cboMeasurementUnit.SelectedItem.ToString(),
                                                              Convert.ToInt32(txtPricePurchase.Text),
                                                              Convert.ToInt32(txtTotalBuy.Text));

                    ClearControls();
                }
            }
        }
        #endregion

        #region Private Methods
        private async void ProductSearch(string searchProducts = "")
        {
            Cursor.Current = Cursors.WaitCursor;

            // Obtener la lista de productos.
            List<Domain.Products> listProducts;

            listProducts = await products.SearchProductsAsync(searchProducts.Trim());

            // Verificar si la lista de productos no es nula antes de agregar las filas al DataGridView
            if (listProducts != null)
            {
                // Agregar la info de la busqueda al formato de compra y bloquear los txtbox 
                txtBarCode.Text = listProducts[0].Barcode;
                txtBarCode.ReadOnly = true;
                txtProductName.Text = listProducts[0].ProductName;
                txtProductName.ReadOnly = true;
                cboMeasurementUnit.SelectedItem = listProducts[0].UnitMeasurement;
                cboMeasurementUnit.SelectedIndexChanged += (s, e) =>
                {
                    cboMeasurementUnit.SelectedItem = listProducts[0].UnitMeasurement;
                };
            }
            else
            {
                MsgBox.ShowError("Producto no existe");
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

            ProductSearch();
        }

        private void ListUnitMeasurement()
        {
            Cursor.Current = Cursors.WaitCursor;
            cboMeasurementUnit.Items.Add("Seleccione una opción");

            cboMeasurementUnit.Items.Add("Centímetros");
            cboMeasurementUnit.Items.Add("Metros");
            cboMeasurementUnit.Items.Add("Gramos");
            cboMeasurementUnit.Items.Add("Kilogramos");
            cboMeasurementUnit.Items.Add("Cajas");
            cboMeasurementUnit.Items.Add("Unidades");
            cboMeasurementUnit.Items.Add("Docenas");
            cboMeasurementUnit.Items.Add("Frascos");
            cboMeasurementUnit.Items.Add("Caja");
            cboMeasurementUnit.Items.Add("Paquete");
            cboMeasurementUnit.Items.Add("Litros");
            cboMeasurementUnit.Items.Add("Mililitros");
            cboMeasurementUnit.Items.Add("Metros");
            cboMeasurementUnit.Items.Add("Metros Cuadrados");
            cboMeasurementUnit.Items.Add("Metros Cúbicos");
            cboMeasurementUnit.Items.Add("Individual");
            cboMeasurementUnit.Items.Add("Matrimonial");
            cboMeasurementUnit.Items.Add("Queen Size");
            cboMeasurementUnit.Items.Add("King Size");
            cboMeasurementUnit.Items.Add("California King");
            cboMeasurementUnit.Items.Add("Otros");

            cboMeasurementUnit.SelectedIndex = 0;
            Cursor.Current = Cursors.Default;
        }
        #endregion
    }
}
