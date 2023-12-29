
using System.ComponentModel;

namespace Sistema.Inventarios.Utilities.Controls
{
    class WaterMarkTextBox : TextBox
    {
        #region constructor
        private Font oldFont = null;
        private Boolean waterMarkTextEnabled = false;
        private bool numbersOnly = false;
        private bool allowDecimal = false;
        private int decimalPlaces = 2;
        private char specialChar = '*';
        private bool useSpecialChar = false;
        private bool specialCharEntered = false;

        public WaterMarkTextBox()
        {
            JoinEvents(true);
        }
        #endregion

        #region Attributes
        private Color _waterMarkColor = Color.Gray;
        public Color WaterMarkColors
        {
            get { return _waterMarkColor; }
            set { _waterMarkColor = value; Invalidate(); }
        }

        private string _waterMarkText = "Water Mark";

        [Description("Marca de agua que necesita ser visible; esta se elimina al ingresar un texto.")]
        public string WaterMarkText
        {
            get { return _waterMarkText; }
            set { _waterMarkText = value; Invalidate(); }
        }

        [Description("True: Permite únicamente la inserción de números enteros. False: Acepta cualquier entrada alfanumérica, incluyendo texto y números.")]
        public bool NumbersOnly
        {
            get { return numbersOnly; }
            set { numbersOnly = value; }
        }

        [Description("True: Habilita la inclusión de valores decimales. False: No admite la introducción de números con decimales.")]
        public bool AllowDecimal
        {
            get { return allowDecimal; }
            set { allowDecimal = value; }
        }

        [Description("Define la cantidad de decimales permitidos; el valor predeterminado es de dos dígitos.")]
        public int DecimalPlaces
        {
            get { return decimalPlaces; }
            set { decimalPlaces = Math.Max(0, value); }
        }

        [Description("Definir el carácter especial permitido cuando NumbersOnly está habilitado. Por defecto, se ha establecido en '*'")]
        public char SpecialChar
        {
            get { return specialChar; }
            set { specialChar = value; }
        }

        [Description("Determinará si se activa o no el carácter especial (SpecialChar).")]
        public bool UseSpecialChar
        {
            get { return useSpecialChar; }
            set { useSpecialChar = value; }
        }
        #endregion

        #region Methods
        protected override void OnCreateControl()
        {
            base.OnCreateControl();
            WaterMark_Toggel(null, null);
        }

        protected override void OnPaint(PaintEventArgs args)
        {
            /// Utilice la misma fuente que se definió en la clase base...
            Font drawFont = new(Font.FontFamily, Font.Size, Font.Style, Font.Unit);

            SolidBrush drawBrush = new(WaterMarkColors);

            /// Dibujar texto o marca de agua
            args.Graphics.DrawString((waterMarkTextEnabled ? WaterMarkText : Text), drawFont, drawBrush, new PointF(0.0F, 0.0F));
            base.OnPaint(args);
        }

        private void JoinEvents(Boolean join)
        {
            if (join)
            {
                this.TextChanged += new System.EventHandler(this.WaterMark_Toggel);
                this.LostFocus += new System.EventHandler(this.WaterMark_Toggel);
                this.FontChanged += new System.EventHandler(this.WaterMark_FontChanged);
                this.KeyPress += new KeyPressEventHandler(this.WaterMarkTextBox_KeyPress);
            }
            else
            {
                this.TextChanged -= new System.EventHandler(this.WaterMark_Toggel);
                this.LostFocus -= new System.EventHandler(this.WaterMark_Toggel);
                this.FontChanged -= new System.EventHandler(this.WaterMark_FontChanged);
                this.KeyPress -= new KeyPressEventHandler(this.WaterMarkTextBox_KeyPress);
            }
        }

        private void WaterMark_Toggel(object sender, EventArgs args)
        {
            if (this.Text.Length <= 0)
                EnableWaterMark();
            else
                DisbaleWaterMark();
        }

        private void EnableWaterMark()
        {
            oldFont = new System.Drawing.Font(Font.FontFamily, Font.Size, Font.Style, Font.Unit);
            this.SetStyle(ControlStyles.UserPaint, true);
            this.waterMarkTextEnabled = true;
            Refresh();
        }

        private void DisbaleWaterMark()
        {
            this.waterMarkTextEnabled = false;
            this.SetStyle(ControlStyles.UserPaint, false);
            if (oldFont != null)
                this.Font = new System.Drawing.Font(oldFont.FontFamily, oldFont.Size, oldFont.Style, oldFont.Unit);
        }

        private void WaterMark_FontChanged(object sender, EventArgs args)
        {
            if (waterMarkTextEnabled)
            {
                oldFont = new Font(Font.FontFamily, Font.Size, Font.Style, Font.Unit);
                Refresh();
            }
        }

        private void WaterMarkTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (NumbersOnly && !AllowDecimal && !UseSpecialChar)
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;
                }
            }

            if (NumbersOnly && AllowDecimal && !UseSpecialChar)
            {
                if (e.KeyChar == '.' && this.Text.Contains("."))
                {
                    e.Handled = true;
                }

                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
                {
                    e.Handled = true;
                }

                if (e.KeyChar == '.')
                {
                    if (this.Text.Contains("."))
                    {
                        e.Handled = true;
                    }
                    else if (DecimalPlaces == 0)
                    {
                        e.Handled = true;
                    }
                }

                if (char.IsDigit(e.KeyChar) && this.Text.Contains("."))
                {
                    string[] parts = this.Text.Split('.');
                    if (parts.Length > 1 && parts[1].Length >= DecimalPlaces)
                    {
                        e.Handled = true;
                    }
                }
            }

            if (NumbersOnly && UseSpecialChar && !AllowDecimal)
            {
                if (e.KeyChar == SpecialChar && !specialCharEntered)
                {
                    if (this.Text.Length == 0 || this.SelectionStart == 0 || this.Text.Contains(SpecialChar))
                    {
                        e.Handled = true;
                    }
                    else
                    {
                        specialCharEntered = true;
                    }
                }
                else if (e.KeyChar != SpecialChar && !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                {
                    e.Handled = true;
                }
                else if (e.KeyChar != SpecialChar)
                {
                    specialCharEntered = false;
                }
            }

            if (UseSpecialChar && e.KeyChar == (char)Keys.Back && specialCharEntered)
            {
                specialCharEntered = false;
            }
        }        
        #endregion
    }
}
