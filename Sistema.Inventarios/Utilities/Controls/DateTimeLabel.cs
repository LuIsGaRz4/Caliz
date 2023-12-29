using System.ComponentModel;
using System.Timers;

namespace Sistema.Inventarios.Utilities.Controls
{
    class DateTimeLabel : Label
    {
        #region Constructor
        private System.Timers.Timer timer;
        private Color _dateTimeColor = Color.Black;
        private string _formatDateTime = "yyyy-MM-dd HH:mm:ss";

        public DateTimeLabel()
        {
            InitializeTimer();
        }
        #endregion

        #region Propiedades
        [Description("Color utilizado para la representación de la fecha y hora.")]
        public Color DateTimeColor
        {
            get { return _dateTimeColor; }
            set
            {
                _dateTimeColor = value;
                this.ForeColor = _dateTimeColor;
            }
        }
        
        [Description("Se establece el formato de fecha y hora. Por defecto, está configurada en 'yyyy - MM - dd HH: mm:ss'")]
        public string FormatDateTime
        {
            get { return _formatDateTime; }
            set { _formatDateTime = value; }
        }
        #endregion

        #region Métodos privados
        private void InitializeTimer()
        {
            // Intervalo en milisegundos (1 segundo)
            timer = new System.Timers.Timer(1000); 
            timer.Elapsed += Timer_Elapsed;
            timer.Start();
        }

        private void Timer_Elapsed(object sender, ElapsedEventArgs e)
        {
            // Se actualiza el texto de la etiqueta con la fecha y hora actual
            this.Invoke((Action)delegate
            {
                this.Text = DateTime.Now.ToString(FormatDateTime);
            });
        }
        #endregion
    }
}
