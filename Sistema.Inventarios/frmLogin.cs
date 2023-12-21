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

            if (string.IsNullOrEmpty(user) || string.IsNullOrWhiteSpace(user))
                MessageBox.Show("Se requiere el usuario.");

            if (string.IsNullOrEmpty(pass) || string.IsNullOrWhiteSpace(pass))
                MessageBox.Show("Se requiere la contraseña");

            if (!ValidateLogin(user, pass))
                MessageBox.Show("Usuario o contraseña incorrecta.");
            else
            {
                frmMenu menu = new();
                menu.FormClosed += frmMenu_FormClosed;
                menu.Show();

                this.Hide();
            }

        }

        private void frmMenu_FormClosed(object? sender, FormClosedEventArgs e)
        {
            this.Close();
        }

        private bool ValidateLogin(string user, string password)
        {
            //Codigo para realizar la validacion de las credenciales.
            if (user == "admin" && password == "0123456789")
                return true;
            return false;
        }

    }
}