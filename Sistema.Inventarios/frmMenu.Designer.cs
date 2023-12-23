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
            menuStrip1 = new MenuStrip();
            tsMenuItem = new ToolStripMenuItem();
            tsMenuVentas = new ToolStripMenuItem();
            tsSignNewUser = new ToolStripMenuItem();
            tsHerramientas = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { tsMenuItem, tsHerramientas });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(734, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // tsMenuItem
            // 
            tsMenuItem.DropDownItems.AddRange(new ToolStripItem[] { tsMenuVentas, tsSignNewUser });
            tsMenuItem.Name = "tsMenuItem";
            tsMenuItem.Size = new Size(48, 20);
            tsMenuItem.Text = "Inicio";
            // 
            // tsMenuVentas
            // 
            tsMenuVentas.Name = "tsMenuVentas";
            tsMenuVentas.Size = new Size(198, 22);
            tsMenuVentas.Text = "Ventas";
            tsMenuVentas.Click += tsMenuVentas_Click;
            // 
            // tsSignNewUser
            // 
            tsSignNewUser.Name = "tsSignNewUser";
            tsSignNewUser.Size = new Size(198, 22);
            tsSignNewUser.Text = "Registrar nuevo usuario";
            tsSignNewUser.Click += tsSignNewUser_Click_1;
            // 
            // tsHerramientas
            // 
            tsHerramientas.Name = "tsHerramientas";
            tsHerramientas.Size = new Size(90, 20);
            tsHerramientas.Text = "Herramientas";
            // 
            // frmMenu
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(734, 366);
            Controls.Add(menuStrip1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Name = "frmMenu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Menú";
            WindowState = FormWindowState.Maximized;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem tsMenuItem;
        private ToolStripMenuItem tsMenuVentas;
        private ToolStripMenuItem tsHerramientas;
        private ToolStripMenuItem tsSignNewUser;
    }
}