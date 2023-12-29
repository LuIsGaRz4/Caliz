using System.ComponentModel;
using System.Net.NetworkInformation;

namespace Sistema.Inventarios.Utilities.Controls
{
    class InternetStatusStripLabel : ToolStripStatusLabel
    {
        #region Constructor
        private System.Timers.Timer timer;

        public InternetStatusStripLabel()
        {
            InitializeTimer();
        }
        #endregion

        #region Propiedades
        [Description("Texto a mostrar cuando la conexión a Internet está disponible.")]
        public string TextAvailableConnection { get; set; } = "Conexión a Internet: Disponible";

        [Description("Texto a mostrar cuando la conexión a Internet no está disponible.")]
        public string TextNoConnection { get; set; } = "Conexión a Internet: No Disponible";

        [Description("Texto a mostrar en caso de error al verificar la conexión.")]
        public string TextErrorVerifyingConnection { get; set; } = "Error al verificar la conexión";

        [Description("Sitio web a verificar para la conexión.")]
        public string WebsiteToCheck { get; set; } = "www.google.com";
        #endregion

        #region Métodos privados
        private void InitializeTimer()
        {
            timer = new System.Timers.Timer();
            // Intervalo en milisegundos (5 segundos)
            timer.Interval = 5000;
            timer.Elapsed += Timer_Tick;
            timer.Start();
            // Verificar la conexión al sitio
            VerifyConnection();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            this.GetCurrentParent()?.Invoke((Action)VerifyConnection);
        }

        private void VerifyConnection()
        {
            try
            {
                Ping ping = new Ping();
                // Intenta hacer ping al sitio web especificado
                PingReply reply = ping.Send(WebsiteToCheck, 3000);

                if (reply != null && reply.Status == IPStatus.Success)
                {
                    // Conexión a Internet exitosa.
                    this.Text = TextAvailableConnection;
                    this.ForeColor = Color.Green;
                }
                else
                {
                    // Conexión a Internet no exitosa.
                    this.Text = TextNoConnection;
                    this.ForeColor = Color.Red;
                }
            }
            catch (Exception)
            {
                // Se genero un error al verificar la conexión
                this.Text = TextErrorVerifyingConnection;
                this.ForeColor = Color.Gray;
            }
        }
        #endregion
    }
}