
using System.Drawing.Text;

namespace Sistema.Inventarios
{
    public partial class frmSignUser : Form
    {
        #region Constructor
        private readonly Security security;

        public frmSignUser()
        {
            InitializeComponent();

            security = new();
        }
        #endregion

        #region Methods
        private void btnSignIn_Click(object sender, EventArgs e)
        {
            foreach (Control control in Controls)
            {
                if (control is TextBox)
                {
                    TextBox textBox = (TextBox)control;
                    if (string.IsNullOrWhiteSpace(textBox.Text))
                    {
                        MessageBox.Show("Por favor, ingrese todos los campos");
                        return;
                    }
                }
            }

            if (cboQuestion.SelectedItem == null) 
            {
                MessageBox.Show("Por favor, ingrese su información para recuperación de contraseña");
                return;
            }

            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                MessageBox.Show("Las contraseñas no coinciden"); 
                return;
            } 

           

            string password = security.HashPassword(txtPassword.Text);

            MessageBox.Show($"Registrar usuario:\n{txtUsername.Text}\n{password}");
            //Llamada a procedimiento almacenado que inserte la info del usuario en BD.
        }

        #endregion


    }
}
