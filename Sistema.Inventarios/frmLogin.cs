using Sistema.Inventarios.Utilities.Message;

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
            ValidateSession();
        }
        

        #region Method Private
        private void ValidateSession()
        {
            var user = this.txtUser.Text;
            var pass = this.txtPassword.Text;

            if (string.IsNullOrWhiteSpace(user))
            {
                MsgBox.ShowInformation("Usuario requerido.");
                return;
            }

            else if (string.IsNullOrWhiteSpace(pass))
            {
                MsgBox.ShowInformation("Contraseña requerida");
                return;
            }

            //else if (!ValidateLogin(user, pass))
            //{
            //    MsgBox.ShowError("El usuario o contraseña son incorrectas.");
            //    return;
            //}

            frmMenu menu = new(user);
            menu.FormClosed += frmMenu_FormClosed;
            menu.Show();
            this.Hide();
        }
        #endregion

        private void txtUser_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
                txtPassword.Focus();
        }

        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
                ValidateSession();
        }
    }
}