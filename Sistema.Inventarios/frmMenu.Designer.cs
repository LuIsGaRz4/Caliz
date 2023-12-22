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
            this.tsMenuVentas = new System.Windows.Forms.ToolStripMenuItem();
            this.tsHerramientas = new System.Windows.Forms.ToolStripMenuItem();
            this.tsHerramientasSeguridad = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsMenuItem,
            this.tsHerramientas});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(734, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // tsMenuItem
            // 
            this.tsMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsMenuVentas});
            this.tsMenuItem.Name = "tsMenuItem";
            this.tsMenuItem.Size = new System.Drawing.Size(48, 20);
            this.tsMenuItem.Text = "Inicio";
            // 
            // tsMenuVentas
            // 
            this.tsMenuVentas.Name = "tsMenuVentas";
            this.tsMenuVentas.Size = new System.Drawing.Size(108, 22);
            this.tsMenuVentas.Text = "Ventas";
            this.tsMenuVentas.Click += new System.EventHandler(this.tsMenuVentas_Click);
            // 
            // tsHerramientas
            // 
            this.tsHerramientas.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsHerramientasSeguridad});
            this.tsHerramientas.Name = "tsHerramientas";
            this.tsHerramientas.Size = new System.Drawing.Size(90, 20);
            this.tsHerramientas.Text = "Herramientas";
            // 
            // tsHerramientasSeguridad
            // 
            this.tsHerramientasSeguridad.Name = "tsHerramientasSeguridad";
            this.tsHerramientasSeguridad.Size = new System.Drawing.Size(127, 22);
            this.tsHerramientasSeguridad.Text = "Seguridad";
            this.tsHerramientasSeguridad.Click += new System.EventHandler(this.tsHerramientasSeguridad_Click);
            // 
            // frmMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(734, 366);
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
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem tsMenuItem;
        private ToolStripMenuItem tsMenuVentas;
        private ToolStripMenuItem tsHerramientas;
        private ToolStripMenuItem tsHerramientasSeguridad;
    }
}