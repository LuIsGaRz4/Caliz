namespace Sistema.Inventarios
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();


        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            var user = this.txtUser.Text;
            var pass = this.txtPassword.Text;

            bool isValid = true;

            if (string.IsNullOrWhiteSpace(user))
            {
                MessageBox.Show("Se requiere el usuario.");
                isValid = false;
            }

            else if (string.IsNullOrWhiteSpace(pass))
            {
                MessageBox.Show("Se requiere la contraseña");
                isValid = false;
            }

            else if (!ValidateLogin(user, pass))
            {
                MessageBox.Show("Usuario o contraseña incorrecta.");
                isValid = false;
            }

            if (isValid)
            {
                frmMenu menu = new();
                menu.FormClosed += frmMenu_FormClosed;
                menu.Show();

                this.Hide();
            }
        }

        private bool ValidateLogin(string username, string password)
        {
            // Lógica de validación de login
            // Devuelve true si las credenciales son válidas, false en caso contrario
            return true;
        }

        private void frmMenu_FormClosed(object sender, FormClosedEventArgs e)
        {
            this.Close();
        }
    }
}