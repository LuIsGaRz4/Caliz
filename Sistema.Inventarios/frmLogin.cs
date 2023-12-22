namespace Sistema.Inventarios
{
    public partial class frmLogin : Form
    {
        #region Constructor
        private Point lastMousePosition;

        public frmLogin()
        {
            InitializeComponent();

            // Configuración del formulario
            this.MouseDown += frmLogin_MouseDown;
            this.MouseMove += frmLogin_MouseMove;
            this.MouseUp += frmLogin_MouseUp;
        }

        private void frmMenu_FormClosed(object sender, FormClosedEventArgs e)
        {
            this.Close();
        }

        private void frmLogin_MouseDown(object sender, MouseEventArgs e)
        {
            // Se captura la posición del cursor al hacer clic en el formulario
            lastMousePosition = new Point(e.X, e.Y);
        }

        private void frmLogin_MouseMove(object sender, MouseEventArgs e)
        {
            // Movemos el form si se manttiene presionado el botón izquierdo del mouse.
            if (e.Button == MouseButtons.Left)
            {
                int deltaX = e.X - lastMousePosition.X;
                int deltaY = e.Y - lastMousePosition.Y;

                this.Location = new Point(this.Location.X + deltaX, this.Location.Y + deltaY);
            }
        }

        private void frmLogin_MouseUp(object sender, MouseEventArgs e)
        {
            // Regresamos la posición del cursor al soltar el botón del mouse.
            lastMousePosition = Point.Empty;
        }
        #endregion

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

        #region Method Private
        private bool ValidateLogin(string username, string password)
        {
            // Lógica de validación de login
            // Devuelve true si las credenciales son válidas, false en caso contrario
            return true;
        }
        #endregion
    }
}