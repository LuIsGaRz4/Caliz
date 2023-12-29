namespace Sistema.Inventarios
{
    partial class frmCollectSale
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCollectSale));
            this.lblTotalSale = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.waterMarkTextBox2 = new Sistema.Inventarios.Utilities.Controls.WaterMarkTextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.waterMarkTextBox1 = new Sistema.Inventarios.Utilities.Controls.WaterMarkTextBox();
            this.lblTotalProducts = new System.Windows.Forms.Label();
            this.btnCollectSale = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTotalSale
            // 
            this.lblTotalSale.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTotalSale.Font = new System.Drawing.Font("Microsoft Sans Serif", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTotalSale.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.lblTotalSale.Location = new System.Drawing.Point(12, 9);
            this.lblTotalSale.Name = "lblTotalSale";
            this.lblTotalSale.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblTotalSale.Size = new System.Drawing.Size(324, 55);
            this.lblTotalSale.TabIndex = 0;
            this.lblTotalSale.Text = "$0.00";
            this.lblTotalSale.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.waterMarkTextBox2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.waterMarkTextBox1);
            this.panel1.Controls.Add(this.lblTotalProducts);
            this.panel1.Location = new System.Drawing.Point(12, 67);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(324, 307);
            this.panel1.TabIndex = 0;
            // 
            // label4
            // 
            this.label4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.label4.Location = new System.Drawing.Point(94, 238);
            this.label4.Name = "label4";
            this.label4.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.label4.Size = new System.Drawing.Size(218, 56);
            this.label4.TabIndex = 0;
            this.label4.Text = "$0.00";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.label3.Location = new System.Drawing.Point(10, 256);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(88, 20);
            this.label3.TabIndex = 0;
            this.label3.Text = "Restante:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(7, 210);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(307, 15);
            this.label2.TabIndex = 0;
            this.label2.Text = "____________________________________________________________";
            // 
            // waterMarkTextBox2
            // 
            this.waterMarkTextBox2.AllowDecimal = true;
            this.waterMarkTextBox2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.waterMarkTextBox2.DecimalPlaces = 2;
            this.waterMarkTextBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.waterMarkTextBox2.Location = new System.Drawing.Point(95, 129);
            this.waterMarkTextBox2.MaxLength = 128;
            this.waterMarkTextBox2.Name = "waterMarkTextBox2";
            this.waterMarkTextBox2.NumbersOnly = true;
            this.waterMarkTextBox2.Size = new System.Drawing.Size(217, 26);
            this.waterMarkTextBox2.SpecialChar = '*';
            this.waterMarkTextBox2.TabIndex = 2;
            this.waterMarkTextBox2.UseSpecialChar = false;
            this.waterMarkTextBox2.WaterMarkColors = System.Drawing.Color.Gray;
            this.waterMarkTextBox2.WaterMarkText = "$0.00";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.label1.Location = new System.Drawing.Point(10, 135);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(82, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Terminal:";
            // 
            // waterMarkTextBox1
            // 
            this.waterMarkTextBox1.AllowDecimal = true;
            this.waterMarkTextBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.waterMarkTextBox1.DecimalPlaces = 2;
            this.waterMarkTextBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.waterMarkTextBox1.Location = new System.Drawing.Point(95, 59);
            this.waterMarkTextBox1.MaxLength = 128;
            this.waterMarkTextBox1.Name = "waterMarkTextBox1";
            this.waterMarkTextBox1.NumbersOnly = true;
            this.waterMarkTextBox1.Size = new System.Drawing.Size(217, 26);
            this.waterMarkTextBox1.SpecialChar = '*';
            this.waterMarkTextBox1.TabIndex = 1;
            this.waterMarkTextBox1.UseSpecialChar = false;
            this.waterMarkTextBox1.WaterMarkColors = System.Drawing.Color.Gray;
            this.waterMarkTextBox1.WaterMarkText = "$0.00";
            // 
            // lblTotalProducts
            // 
            this.lblTotalProducts.AutoSize = true;
            this.lblTotalProducts.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTotalProducts.Location = new System.Drawing.Point(10, 65);
            this.lblTotalProducts.Name = "lblTotalProducts";
            this.lblTotalProducts.Size = new System.Drawing.Size(79, 20);
            this.lblTotalProducts.TabIndex = 0;
            this.lblTotalProducts.Text = "Efectivo:";
            // 
            // btnCollectSale
            // 
            this.btnCollectSale.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCollectSale.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnCollectSale.Image = global::Sistema.Inventarios.Properties.Resources.icons8_comprar_48;
            this.btnCollectSale.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnCollectSale.Location = new System.Drawing.Point(12, 380);
            this.btnCollectSale.Name = "btnCollectSale";
            this.btnCollectSale.Size = new System.Drawing.Size(324, 58);
            this.btnCollectSale.TabIndex = 6;
            this.btnCollectSale.Text = "Cobrar";
            this.btnCollectSale.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnCollectSale.UseVisualStyleBackColor = true;
            // 
            // frmCollectSale
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(348, 450);
            this.Controls.Add(this.btnCollectSale);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.lblTotalSale);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmCollectSale";
            this.ShowInTaskbar = false;
            this.Text = "Cobrar";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Label lblTotalSale;
        private Panel panel1;
        private Utilities.Controls.WaterMarkTextBox waterMarkTextBox1;
        private Label lblTotalProducts;
        private Label label4;
        private Label label3;
        private Label label2;
        private Utilities.Controls.WaterMarkTextBox waterMarkTextBox2;
        private Label label1;
        private Button btnCollectSale;
    }
}