using Sistema.Inventarios.Utilities.Controls;

namespace Sistema.Inventarios
{
    partial class frmMenu
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMenu));
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.tsMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tsMenuSales = new System.Windows.Forms.ToolStripMenuItem();
            this.tsShopping = new System.Windows.Forms.ToolStripMenuItem();
            this.tsMenuInventory = new System.Windows.Forms.ToolStripMenuItem();
            this.tsRevenueWarehouse = new System.Windows.Forms.ToolStripMenuItem();
            this.tsCustomers = new System.Windows.Forms.ToolStripMenuItem();
            this.tsSupplierRegistration = new System.Windows.Forms.ToolStripMenuItem();
            this.tsSignOff = new System.Windows.Forms.ToolStripMenuItem();
            this.tsHerramientas = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.tssLabelUser = new System.Windows.Forms.ToolStripStatusLabel();
            this.tssUser = new System.Windows.Forms.ToolStripStatusLabel();
            this.tssLabelStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.internetStatusStripLabel = new Sistema.Inventarios.Utilities.Controls.InternetStatusStripLabel();
            this.menuStrip1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.Color.White;
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsMenuItem,
            this.tsHerramientas});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.RenderMode = System.Windows.Forms.ToolStripRenderMode.Professional;
            this.menuStrip1.Size = new System.Drawing.Size(734, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // tsMenuItem
            // 
            this.tsMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsMenuSales,
            this.tsShopping,
            this.tsMenuInventory,
            this.tsRevenueWarehouse,
            this.tsCustomers,
            this.tsSupplierRegistration,
            this.tsSignOff});
            this.tsMenuItem.Name = "tsMenuItem";
            this.tsMenuItem.Size = new System.Drawing.Size(48, 20);
            this.tsMenuItem.Text = "Inicio";
            // 
            // tsMenuSales
            // 
            this.tsMenuSales.Image = global::Sistema.Inventarios.Properties.Resources.icons8_comprar_481;
            this.tsMenuSales.Name = "tsMenuSales";
            this.tsMenuSales.Size = new System.Drawing.Size(180, 22);
            this.tsMenuSales.Text = "Ventas";
            this.tsMenuSales.Click += new System.EventHandler(this.tsMenuSales_Click);
            // 
            // tsShopping
            // 
            this.tsShopping.Image = global::Sistema.Inventarios.Properties.Resources.icons8_carrito_de_compras_48;
            this.tsShopping.Name = "tsShopping";
            this.tsShopping.Size = new System.Drawing.Size(180, 22);
            this.tsShopping.Text = "Compras";
            this.tsShopping.Click += new System.EventHandler(this.tsShopping_Click);
            // 
            // tsMenuInventory
            // 
            this.tsMenuInventory.Image = global::Sistema.Inventarios.Properties.Resources.icons8_flujo_de_inventario_48;
            this.tsMenuInventory.Name = "tsMenuInventory";
            this.tsMenuInventory.Size = new System.Drawing.Size(180, 22);
            this.tsMenuInventory.Text = "Inventario";
            this.tsMenuInventory.Click += new System.EventHandler(this.tsMenuInventory_Click);
            // 
            // tsRevenueWarehouse
            // 
            this.tsRevenueWarehouse.Image = global::Sistema.Inventarios.Properties.Resources.icons8_mover_por_carretilla_60;
            this.tsRevenueWarehouse.Name = "tsRevenueWarehouse";
            this.tsRevenueWarehouse.Size = new System.Drawing.Size(180, 22);
            this.tsRevenueWarehouse.Text = "Ingresos al Almacén";
            this.tsRevenueWarehouse.Click += new System.EventHandler(this.tsRevenueWarehouse_Click);
            // 
            // tsCustomers
            // 
            this.tsCustomers.Image = global::Sistema.Inventarios.Properties.Resources.icons8_clientes_48;
            this.tsCustomers.Name = "tsCustomers";
            this.tsCustomers.Size = new System.Drawing.Size(180, 22);
            this.tsCustomers.Text = "Registro de Clientes";
            this.tsCustomers.Click += new System.EventHandler(this.tsCustomers_Click);
            // 
            // tsSupplierRegistration
            // 
            this.tsSupplierRegistration.Image = global::Sistema.Inventarios.Properties.Resources.icons8_proveedor_48;
            this.tsSupplierRegistration.Name = "tsSupplierRegistration";
            this.tsSupplierRegistration.Size = new System.Drawing.Size(180, 22);
            this.tsSupplierRegistration.Text = "Alta de Proveedores";
            this.tsSupplierRegistration.Click += new System.EventHandler(this.tsSupplierRegistration_Click);
            // 
            // tsSignOff
            // 
            this.tsSignOff.Image = global::Sistema.Inventarios.Properties.Resources.icons8_salida_48;
            this.tsSignOff.Name = "tsSignOff";
            this.tsSignOff.Size = new System.Drawing.Size(180, 22);
            this.tsSignOff.Text = "Cerrar Sesión";
            this.tsSignOff.Click += new System.EventHandler(this.tsSignOff_Click);
            // 
            // tsHerramientas
            // 
            this.tsHerramientas.Name = "tsHerramientas";
            this.tsHerramientas.Size = new System.Drawing.Size(90, 20);
            this.tsHerramientas.Text = "Herramientas";
            // 
            // statusStrip1
            // 
            this.statusStrip1.BackColor = System.Drawing.Color.White;
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tssLabelUser,
            this.tssUser,
            this.tssLabelStatus,
            this.internetStatusStripLabel});
            this.statusStrip1.Location = new System.Drawing.Point(0, 344);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.RenderMode = System.Windows.Forms.ToolStripRenderMode.Professional;
            this.statusStrip1.Size = new System.Drawing.Size(734, 22);
            this.statusStrip1.TabIndex = 2;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // tssLabelUser
            // 
            this.tssLabelUser.Image = global::Sistema.Inventarios.Properties.Resources.icons8_usuario_de_género_neutro_48;
            this.tssLabelUser.Name = "tssLabelUser";
            this.tssLabelUser.Size = new System.Drawing.Size(66, 17);
            this.tssLabelUser.Text = "Usuario:";
            // 
            // tssUser
            // 
            this.tssUser.Name = "tssUser";
            this.tssUser.Size = new System.Drawing.Size(12, 17);
            this.tssUser.Text = "-";
            // 
            // tssLabelStatus
            // 
            this.tssLabelStatus.Image = global::Sistema.Inventarios.Properties.Resources.icons8_modules_47;
            this.tssLabelStatus.Name = "tssLabelStatus";
            this.tssLabelStatus.Size = new System.Drawing.Size(61, 17);
            this.tssLabelStatus.Text = "Estado:";
            // 
            // internetStatusStripLabel
            // 
            this.internetStatusStripLabel.ForeColor = System.Drawing.Color.Green;
            this.internetStatusStripLabel.Name = "internetStatusStripLabel";
            this.internetStatusStripLabel.Size = new System.Drawing.Size(173, 17);
            this.internetStatusStripLabel.Text = "Conexión a Internet: Disponible";
            this.internetStatusStripLabel.TextAvailableConnection = "Conexión a Internet: Disponible";
            this.internetStatusStripLabel.TextErrorVerifyingConnection = "Error al verificar la conexión";
            this.internetStatusStripLabel.TextNoConnection = "Conexión a Internet: No Disponible";
            this.internetStatusStripLabel.WebsiteToCheck = "www.google.com";
            // 
            // frmMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(734, 366);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.menuStrip1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "frmMenu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Menú";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem tsMenuItem;
        private ToolStripMenuItem tsMenuSales;
        private ToolStripMenuItem tsHerramientas;
        private ToolStripMenuItem tsMenuInventory;
        private ToolStripMenuItem tsRevenueWarehouse;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel tssLabelUser;
        private ToolStripStatusLabel tssUser;
        private ToolStripStatusLabel tssLabelStatus;
        private InternetStatusStripLabel internetStatusStripLabel;
        private ToolStripMenuItem tsCustomers;
        private ToolStripMenuItem tsSupplierRegistration;
        private ToolStripMenuItem tsShopping;
        private ToolStripMenuItem tsSignOff;
    }
}