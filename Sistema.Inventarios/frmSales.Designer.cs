namespace Sistema.Inventarios
{
    partial class frmSales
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSales));
            this.txtSearchProducts = new Sistema.Inventarios.Utilities.Controls.WaterMarkTextBox();
            this.lblSearchProducts = new System.Windows.Forms.Label();
            this.dgvListProducts = new System.Windows.Forms.DataGridView();
            this.panel1 = new System.Windows.Forms.Panel();
            this.button3 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.lblTotalProducts = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label6 = new System.Windows.Forms.Label();
            this.lblChange = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblTotalSale = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnCollectSale = new System.Windows.Forms.Button();
            this.dgvtCantidad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvtNombre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvtPrecioUnitario = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvtTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvListProducts)).BeginInit();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtSearchProducts
            // 
            this.txtSearchProducts.AllowDecimal = false;
            this.txtSearchProducts.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSearchProducts.DecimalPlaces = 2;
            this.txtSearchProducts.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtSearchProducts.Location = new System.Drawing.Point(152, 12);
            this.txtSearchProducts.MaxLength = 128;
            this.txtSearchProducts.Name = "txtSearchProducts";
            this.txtSearchProducts.NumbersOnly = true;
            this.txtSearchProducts.Size = new System.Drawing.Size(511, 23);
            this.txtSearchProducts.SpecialChar = '*';
            this.txtSearchProducts.TabIndex = 1;
            this.txtSearchProducts.UseSpecialChar = true;
            this.txtSearchProducts.WaterMarkColors = System.Drawing.Color.Gray;
            this.txtSearchProducts.WaterMarkText = "Busqueda";
            // 
            // lblSearchProducts
            // 
            this.lblSearchProducts.AutoSize = true;
            this.lblSearchProducts.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblSearchProducts.Location = new System.Drawing.Point(12, 16);
            this.lblSearchProducts.Name = "lblSearchProducts";
            this.lblSearchProducts.Size = new System.Drawing.Size(126, 13);
            this.lblSearchProducts.TabIndex = 0;
            this.lblSearchProducts.Text = "Código del Producto:";
            // 
            // dgvListProducts
            // 
            this.dgvListProducts.AllowUserToAddRows = false;
            this.dgvListProducts.AllowUserToDeleteRows = false;
            this.dgvListProducts.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvListProducts.BackgroundColor = System.Drawing.Color.White;
            this.dgvListProducts.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvListProducts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvListProducts.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgvtCantidad,
            this.dgvtNombre,
            this.dgvtPrecioUnitario,
            this.dgvtTotal});
            this.dgvListProducts.Location = new System.Drawing.Point(12, 86);
            this.dgvListProducts.Name = "dgvListProducts";
            this.dgvListProducts.ReadOnly = true;
            this.dgvListProducts.RowTemplate.Height = 25;
            this.dgvListProducts.Size = new System.Drawing.Size(845, 207);
            this.dgvListProducts.TabIndex = 4;
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.button3);
            this.panel1.Controls.Add(this.button1);
            this.panel1.Location = new System.Drawing.Point(12, 41);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(845, 39);
            this.panel1.TabIndex = 5;
            // 
            // button3
            // 
            this.button3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.button3.Image = global::Sistema.Inventarios.Properties.Resources.icons8_borrar_para_siempre_24;
            this.button3.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button3.Location = new System.Drawing.Point(722, 3);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(118, 31);
            this.button3.TabIndex = 4;
            this.button3.Text = "Borrar Articulo";
            this.button3.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.button3.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            this.button1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.button1.Image = global::Sistema.Inventarios.Properties.Resources.icons8_búsqueda_24;
            this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button1.Location = new System.Drawing.Point(620, 3);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(96, 31);
            this.button1.TabIndex = 3;
            this.button1.Text = "Buscar";
            this.button1.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.button1.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            this.button2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.button2.Image = global::Sistema.Inventarios.Properties.Resources.icons8_de_acuerdo_24;
            this.button2.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button2.Location = new System.Drawing.Point(669, 7);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(188, 31);
            this.button2.TabIndex = 2;
            this.button2.Text = "ENTER - Agregar Producto";
            this.button2.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // lblTotalProducts
            // 
            this.lblTotalProducts.AutoSize = true;
            this.lblTotalProducts.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTotalProducts.Location = new System.Drawing.Point(3, 12);
            this.lblTotalProducts.Name = "lblTotalProducts";
            this.lblTotalProducts.Size = new System.Drawing.Size(119, 13);
            this.lblTotalProducts.TabIndex = 0;
            this.lblTotalProducts.Text = "Total de Productos:";
            // 
            // panel2
            // 
            this.panel2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.label6);
            this.panel2.Controls.Add(this.lblChange);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.lblTotal);
            this.panel2.Controls.Add(this.lblTotalSale);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.lblTotalProducts);
            this.panel2.Location = new System.Drawing.Point(12, 363);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(841, 75);
            this.panel2.TabIndex = 7;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.label6.ForeColor = System.Drawing.Color.Red;
            this.label6.Location = new System.Drawing.Point(128, 48);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(39, 13);
            this.label6.TabIndex = 13;
            this.label6.Text = "$0.00";
            // 
            // lblChange
            // 
            this.lblChange.AutoSize = true;
            this.lblChange.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblChange.Location = new System.Drawing.Point(3, 48);
            this.lblChange.Name = "lblChange";
            this.lblChange.Size = new System.Drawing.Size(52, 13);
            this.lblChange.TabIndex = 0;
            this.lblChange.Text = "Cambio:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.label4.ForeColor = System.Drawing.Color.Red;
            this.label4.Location = new System.Drawing.Point(128, 30);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(39, 13);
            this.label4.TabIndex = 11;
            this.label4.Text = "$0.00";
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTotal.Location = new System.Drawing.Point(3, 30);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(40, 13);
            this.lblTotal.TabIndex = 0;
            this.lblTotal.Text = "Total:";
            // 
            // lblTotalSale
            // 
            this.lblTotalSale.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTotalSale.Font = new System.Drawing.Font("Microsoft Sans Serif", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTotalSale.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.lblTotalSale.Location = new System.Drawing.Point(490, 10);
            this.lblTotalSale.Name = "lblTotalSale";
            this.lblTotalSale.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblTotalSale.Size = new System.Drawing.Size(346, 55);
            this.lblTotalSale.TabIndex = 0;
            this.lblTotalSale.Text = "$0.00";
            this.lblTotalSale.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.label2.ForeColor = System.Drawing.Color.Red;
            this.label2.Location = new System.Drawing.Point(128, 12);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(14, 13);
            this.label2.TabIndex = 7;
            this.label2.Text = "0";
            // 
            // btnCollectSale
            // 
            this.btnCollectSale.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCollectSale.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnCollectSale.Image = global::Sistema.Inventarios.Properties.Resources.icons8_comprar_48;
            this.btnCollectSale.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnCollectSale.Location = new System.Drawing.Point(12, 299);
            this.btnCollectSale.Name = "btnCollectSale";
            this.btnCollectSale.Size = new System.Drawing.Size(845, 58);
            this.btnCollectSale.TabIndex = 5;
            this.btnCollectSale.Text = "Cobrar";
            this.btnCollectSale.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnCollectSale.UseVisualStyleBackColor = true;
            this.btnCollectSale.Click += new System.EventHandler(this.btnCollectSale_Click);
            // 
            // dgvtCantidad
            // 
            this.dgvtCantidad.HeaderText = "Cantidad";
            this.dgvtCantidad.Name = "dgvtCantidad";
            this.dgvtCantidad.ReadOnly = true;
            // 
            // dgvtNombre
            // 
            this.dgvtNombre.HeaderText = "Nombre";
            this.dgvtNombre.Name = "dgvtNombre";
            this.dgvtNombre.ReadOnly = true;
            this.dgvtNombre.Width = 300;
            // 
            // dgvtPrecioUnitario
            // 
            this.dgvtPrecioUnitario.HeaderText = "Precio";
            this.dgvtPrecioUnitario.Name = "dgvtPrecioUnitario";
            this.dgvtPrecioUnitario.ReadOnly = true;
            this.dgvtPrecioUnitario.Width = 200;
            // 
            // dgvtTotal
            // 
            this.dgvtTotal.HeaderText = "Sub Total";
            this.dgvtTotal.Name = "dgvtTotal";
            this.dgvtTotal.ReadOnly = true;
            this.dgvtTotal.Width = 200;
            // 
            // frmSales
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(869, 450);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.btnCollectSale);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.dgvListProducts);
            this.Controls.Add(this.txtSearchProducts);
            this.Controls.Add(this.lblSearchProducts);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmSales";
            this.Text = "Ventas";
            ((System.ComponentModel.ISupportInitialize)(this.dgvListProducts)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Utilities.Controls.WaterMarkTextBox txtSearchProducts;
        private Label lblSearchProducts;
        private DataGridView dgvListProducts;
        private Panel panel1;
        private Button button1;
        private Button button2;
        private Button button3;
        private Label lblTotalProducts;
        private Panel panel2;
        private Label lblTotalSale;
        private Button btnCollectSale;
        private Label label2;
        private Label label6;
        private Label lblChange;
        private Label label4;
        private Label lblTotal;
        private DataGridViewTextBoxColumn dgvtCantidad;
        private DataGridViewTextBoxColumn dgvtNombre;
        private DataGridViewTextBoxColumn dgvtPrecioUnitario;
        private DataGridViewTextBoxColumn dgvtTotal;
    }
}