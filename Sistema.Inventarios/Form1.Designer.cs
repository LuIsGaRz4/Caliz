using Sistema.Inventarios.Utilities.Controls;

namespace Sistema.Inventarios
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.waterMarkTextBox2 = new Sistema.Inventarios.Utilities.Controls.WaterMarkTextBox();
            this.waterMarkTextBox1 = new Sistema.Inventarios.Utilities.Controls.WaterMarkTextBox();
            this.waterMarkTextBox3 = new Sistema.Inventarios.Utilities.Controls.WaterMarkTextBox();
            this.dateTimeLabel1 = new Sistema.Inventarios.Utilities.Controls.DateTimeLabel();
            this.internetStatusLabel1 = new Sistema.Inventarios.Utilities.Controls.InternetStatusLabel();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.toolStripButton1 = new System.Windows.Forms.ToolStripButton();
            this.toolStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // waterMarkTextBox2
            // 
            this.waterMarkTextBox2.AllowDecimal = true;
            this.waterMarkTextBox2.DecimalPlaces = 2;
            this.waterMarkTextBox2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.waterMarkTextBox2.Location = new System.Drawing.Point(12, 12);
            this.waterMarkTextBox2.Name = "waterMarkTextBox2";
            this.waterMarkTextBox2.NumbersOnly = true;
            this.waterMarkTextBox2.Size = new System.Drawing.Size(100, 23);
            this.waterMarkTextBox2.SpecialChar = '*';
            this.waterMarkTextBox2.TabIndex = 1;
            this.waterMarkTextBox2.UseSpecialChar = false;
            this.waterMarkTextBox2.WaterMarkColors = System.Drawing.Color.Gray;
            this.waterMarkTextBox2.WaterMarkText = "$0.00";
            // 
            // waterMarkTextBox1
            // 
            this.waterMarkTextBox1.AllowDecimal = false;
            this.waterMarkTextBox1.DecimalPlaces = 2;
            this.waterMarkTextBox1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.waterMarkTextBox1.Location = new System.Drawing.Point(12, 41);
            this.waterMarkTextBox1.Name = "waterMarkTextBox1";
            this.waterMarkTextBox1.NumbersOnly = true;
            this.waterMarkTextBox1.Size = new System.Drawing.Size(100, 23);
            this.waterMarkTextBox1.SpecialChar = '*';
            this.waterMarkTextBox1.TabIndex = 2;
            this.waterMarkTextBox1.UseSpecialChar = false;
            this.waterMarkTextBox1.WaterMarkColors = System.Drawing.Color.Gray;
            this.waterMarkTextBox1.WaterMarkText = "0";
            // 
            // waterMarkTextBox3
            // 
            this.waterMarkTextBox3.AllowDecimal = false;
            this.waterMarkTextBox3.DecimalPlaces = 2;
            this.waterMarkTextBox3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.waterMarkTextBox3.Location = new System.Drawing.Point(12, 70);
            this.waterMarkTextBox3.Name = "waterMarkTextBox3";
            this.waterMarkTextBox3.NumbersOnly = true;
            this.waterMarkTextBox3.Size = new System.Drawing.Size(100, 23);
            this.waterMarkTextBox3.SpecialChar = '*';
            this.waterMarkTextBox3.TabIndex = 3;
            this.waterMarkTextBox3.UseSpecialChar = true;
            this.waterMarkTextBox3.WaterMarkColors = System.Drawing.Color.Gray;
            this.waterMarkTextBox3.WaterMarkText = "0*0";
            // 
            // dateTimeLabel1
            // 
            this.dateTimeLabel1.AutoSize = true;
            this.dateTimeLabel1.DateTimeColor = System.Drawing.Color.Black;
            this.dateTimeLabel1.ForeColor = System.Drawing.Color.Black;
            this.dateTimeLabel1.FormatDateTime = "HH:mm:ss";
            this.dateTimeLabel1.Location = new System.Drawing.Point(12, 113);
            this.dateTimeLabel1.Name = "dateTimeLabel1";
            this.dateTimeLabel1.Size = new System.Drawing.Size(49, 15);
            this.dateTimeLabel1.TabIndex = 4;
            this.dateTimeLabel1.Text = "11:37:35";
            // 
            // internetStatusLabel1
            // 
            this.internetStatusLabel1.AutoSize = true;
            this.internetStatusLabel1.ForeColor = System.Drawing.Color.Green;
            this.internetStatusLabel1.Location = new System.Drawing.Point(352, 135);
            this.internetStatusLabel1.Name = "internetStatusLabel1";
            this.internetStatusLabel1.Size = new System.Drawing.Size(173, 15);
            this.internetStatusLabel1.TabIndex = 5;
            this.internetStatusLabel1.Text = "Conexión a Internet: Disponible";
            this.internetStatusLabel1.TextAvailableConnection = "Conexión a Internet: Disponible";
            this.internetStatusLabel1.TextErrorVerifyingConnection = "Error al verificar la conexión";
            this.internetStatusLabel1.TextNoConnection = "Conexión a Internet: No Disponible";
            this.internetStatusLabel1.WebsiteToCheck = "www.google.com";
            // 
            // toolStrip1
            // 
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripButton1});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(800, 25);
            this.toolStrip1.TabIndex = 6;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // toolStripButton1
            // 
            this.toolStripButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButton1.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton1.Image")));
            this.toolStripButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton1.Name = "toolStripButton1";
            this.toolStripButton1.Size = new System.Drawing.Size(23, 22);
            this.toolStripButton1.Text = "toolStripButton1";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.internetStatusLabel1);
            this.Controls.Add(this.dateTimeLabel1);
            this.Controls.Add(this.waterMarkTextBox3);
            this.Controls.Add(this.waterMarkTextBox1);
            this.Controls.Add(this.waterMarkTextBox2);
            this.Name = "Form1";
            this.Text = "Form1";
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private Utilities.Controls.WaterMarkTextBox waterMarkTextBox2;
        private Utilities.Controls.WaterMarkTextBox waterMarkTextBox1;
        private Utilities.Controls.WaterMarkTextBox waterMarkTextBox3;
        private Utilities.Controls.DateTimeLabel dateTimeLabel1;
        private Utilities.Controls.InternetStatusLabel internetStatusLabel1;
        private ToolStrip toolStrip1;
        private ToolStripButton toolStripButton1;
    }
}