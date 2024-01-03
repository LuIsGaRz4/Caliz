
using Sistema.Inventarios.Utilities.Message;

namespace Sistema.Inventarios
{
    public partial class frmMenu : Form
    {
        #region Constructor
        private string user;
        
        // Lista para almacenar referencias a formularios abiertos
        private List<Form> openforms = new();

        public frmMenu(string user)
        {
            InitializeComponent();
            this.user = user;
            this.tssUser.Text = user;
        }
        #endregion

        #region Menu.Inicio

        #endregion

        #region Methods
        /// <summary>
        /// Abre un formulario hijo del tipo especificado dentro del formulario principal.
        /// Verifica si el formulario ya está abierto y lo activa en lugar de crear una nueva instancia.
        /// </summary>
        /// <typeparam name="T">Tipo del formulario hijo a abrir.</typeparam>
        private void OpenChildForm<T>() where T : Form, new()
        {
            // Se valida si el formulario ya está abierto.
            foreach (Form form in Application.OpenForms)
            {
                if (form is T)
                {
                    // Si el form está abierto, lo actíva y se sale del método.
                    form.Activate();
                    return;
                }
            }

            // El from no está abierto, lo crea y abre uno nuevo.
            T childForm = new();
            openforms.Add(childForm);
            // Establece el formulario principal como el contenedor MDI
            childForm.MdiParent = this;
            childForm.Show();
        }
        #endregion

        private void tsMenuSales_Click(object sender, EventArgs e)
        {
            // Se utiliza el método genérico para abrir o activar el formulario hijo.
            OpenChildForm<frmSales>();
        }

        private void tsMenuInventory_Click(object sender, EventArgs e)
        {
            OpenChildForm<frmInventory>();
        }

        private void tsRevenueWarehouse_Click(object sender, EventArgs e)
        {
            OpenChildForm<frmPurchase>();
        }

        private void tsCustomers_Click(object sender, EventArgs e)
        {            
            OpenChildForm<frmCustomers>();
        }

        private void tsSupplierRegistration_Click(object sender, EventArgs e)
        {
            OpenChildForm<frmSupplierRegistration>();
        }

        private void tsShopping_Click(object sender, EventArgs e)
        {
            OpenChildForm<frmShopping>();
        }

        private void tsSignOff_Click(object sender, EventArgs e)
        {
            // Preguntamos al usuario si realmente desea cerrar la sesión.
            var result = MsgBox.ShowQuestion("¿Está seguro de que desea cerrar la sesión?", "Cerrar Sesión");
            
            if(result == DialogResult.Yes)
            {
                // Cerramos primero todos los formularios abiertos y se procede a liberar recursos.
                foreach (Form form in openforms)
                {
                    form.Close();
                    form.Dispose();
                }

                // Salir de la aplicación
                Application.Exit();
            }
        }
    }
}
