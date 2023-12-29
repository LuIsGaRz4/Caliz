namespace Sistema.Inventarios
{
    partial class frmPurchase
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPurchase));
            this.lblSearchProducts = new System.Windows.Forms.Label();
            this.dgvProducts = new System.Windows.Forms.DataGridView();
            this.pnlProductos = new System.Windows.Forms.Panel();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.txtTotalBuy = new Sistema.Inventarios.Utilities.Controls.WaterMarkTextBox();
            this.txtPricePurchase = new Sistema.Inventarios.Utilities.Controls.WaterMarkTextBox();
            this.txtQuantity = new Sistema.Inventarios.Utilities.Controls.WaterMarkTextBox();
            this.txtBarCode = new Sistema.Inventarios.Utilities.Controls.WaterMarkTextBox();
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblPricePurchase = new System.Windows.Forms.Label();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.txtProductName = new System.Windows.Forms.TextBox();
            this.lblProductName = new System.Windows.Forms.Label();
            this.lblBarCode = new System.Windows.Forms.Label();
            this.txtSearchProducts = new Sistema.Inventarios.Utilities.Controls.WaterMarkTextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).BeginInit();
            this.pnlProductos.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblSearchProducts
            // 
            this.lblSearchProducts.AutoSize = true;
            this.lblSearchProducts.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblSearchProducts.Location = new System.Drawing.Point(12, 15);
            this.lblSearchProducts.Name = "lblSearchProducts";
            this.lblSearchProducts.Size = new System.Drawing.Size(111, 13);
            this.lblSearchProducts.TabIndex = 0;
            this.lblSearchProducts.Text = "Buscar Productos:";
            // 
            // dgvProducts
            // 
            this.dgvProducts.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvProducts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProducts.Location = new System.Drawing.Point(12, 212);
            this.dgvProducts.Name = "dgvProducts";
            this.dgvProducts.RowTemplate.Height = 25;
            this.dgvProducts.Size = new System.Drawing.Size(845, 226);
            this.dgvProducts.TabIndex = 8;
            // 
            // pnlProductos
            // 
            this.pnlProductos.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlProductos.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlProductos.Controls.Add(this.btnCancel);
            this.pnlProductos.Controls.Add(this.btnAdd);
            this.pnlProductos.Controls.Add(this.txtTotalBuy);
            this.pnlProductos.Controls.Add(this.txtPricePurchase);
            this.pnlProductos.Controls.Add(this.txtQuantity);
            this.pnlProductos.Controls.Add(this.txtBarCode);
            this.pnlProductos.Controls.Add(this.lblTotal);
            this.pnlProductos.Controls.Add(this.lblPricePurchase);
            this.pnlProductos.Controls.Add(this.lblQuantity);
            this.pnlProductos.Controls.Add(this.txtProductName);
            this.pnlProductos.Controls.Add(this.lblProductName);
            this.pnlProductos.Controls.Add(this.lblBarCode);
            this.pnlProductos.Location = new System.Drawing.Point(12, 41);
            this.pnlProductos.Name = "pnlProductos";
            this.pnlProductos.Size = new System.Drawing.Size(845, 165);
            this.pnlProductos.TabIndex = 0;
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancel.Image = global::Sistema.Inventarios.Properties.Resources.icons8_cancelar_24;
            this.btnCancel.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCancel.Location = new System.Drawing.Point(744, 129);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(96, 31);
            this.btnCancel.TabIndex = 7;
            this.btnCancel.Text = "Cancelar";
            this.btnCancel.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // btnAdd
            // 
            this.btnAdd.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAdd.Image = global::Sistema.Inventarios.Properties.Resources.icons8_añadir_24;
            this.btnAdd.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAdd.Location = new System.Drawing.Point(642, 129);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(96, 31);
            this.btnAdd.TabIndex = 6;
            this.btnAdd.Text = "Agregar";
            this.btnAdd.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnAdd.UseVisualStyleBackColor = true;
            // 
            // txtTotalBuy
            // 
            this.txtTotalBuy.AllowDecimal = false;
            this.txtTotalBuy.DecimalPlaces = 2;
            this.txtTotalBuy.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtTotalBuy.Location = new System.Drawing.Point(139, 133);
            this.txtTotalBuy.Name = "txtTotalBuy";
            this.txtTotalBuy.NumbersOnly = false;
            this.txtTotalBuy.ReadOnly = true;
            this.txtTotalBuy.Size = new System.Drawing.Size(295, 23);
            this.txtTotalBuy.TabIndex = 5;
            this.txtTotalBuy.WaterMarkColors = System.Drawing.Color.Gray;
            this.txtTotalBuy.WaterMarkText = "$0.00";
            // 
            // txtPricePurchase
            // 
            this.txtPricePurchase.AllowDecimal = true;
            this.txtPricePurchase.DecimalPlaces = 2;
            this.txtPricePurchase.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtPricePurchase.Location = new System.Drawing.Point(139, 104);
            this.txtPricePurchase.Name = "txtPricePurchase";
            this.txtPricePurchase.NumbersOnly = true;
            this.txtPricePurchase.Size = new System.Drawing.Size(295, 23);
            this.txtPricePurchase.TabIndex = 4;
            this.txtPricePurchase.WaterMarkColors = System.Drawing.Color.Gray;
            this.txtPricePurchase.WaterMarkText = "$0.00";
            // 
            // txtQuantity
            // 
            this.txtQuantity.AllowDecimal = false;
            this.txtQuantity.DecimalPlaces = 2;
            this.txtQuantity.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtQuantity.Location = new System.Drawing.Point(139, 75);
            this.txtQuantity.Name = "txtQuantity";
            this.txtQuantity.NumbersOnly = true;
            this.txtQuantity.Size = new System.Drawing.Size(295, 23);
            this.txtQuantity.TabIndex = 3;
            this.txtQuantity.WaterMarkColors = System.Drawing.Color.Gray;
            this.txtQuantity.WaterMarkText = "0";
            // 
            // txtBarCode
            // 
            this.txtBarCode.AllowDecimal = false;
            this.txtBarCode.DecimalPlaces = 2;
            this.txtBarCode.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtBarCode.Location = new System.Drawing.Point(139, 17);
            this.txtBarCode.MaxLength = 128;
            this.txtBarCode.Name = "txtBarCode";
            this.txtBarCode.NumbersOnly = true;
            this.txtBarCode.Size = new System.Drawing.Size(295, 23);
            this.txtBarCode.TabIndex = 2;
            this.txtBarCode.WaterMarkColors = System.Drawing.Color.Gray;
            this.txtBarCode.WaterMarkText = "0";
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTotal.Location = new System.Drawing.Point(3, 137);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(40, 13);
            this.lblTotal.TabIndex = 0;
            this.lblTotal.Text = "Total:";
            // 
            // lblPricePurchase
            // 
            this.lblPricePurchase.AutoSize = true;
            this.lblPricePurchase.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblPricePurchase.Location = new System.Drawing.Point(3, 108);
            this.lblPricePurchase.Name = "lblPricePurchase";
            this.lblPricePurchase.Size = new System.Drawing.Size(111, 13);
            this.lblPricePurchase.TabIndex = 0;
            this.lblPricePurchase.Text = "Precio de Compra:";
            // 
            // lblQuantity
            // 
            this.lblQuantity.AutoSize = true;
            this.lblQuantity.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblQuantity.Location = new System.Drawing.Point(3, 79);
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.Size = new System.Drawing.Size(61, 13);
            this.lblQuantity.TabIndex = 0;
            this.lblQuantity.Text = "Cantidad:";
            // 
            // txtProductName
            // 
            this.txtProductName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtProductName.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtProductName.Location = new System.Drawing.Point(139, 46);
            this.txtProductName.MaxLength = 128;
            this.txtProductName.Name = "txtProductName";
            this.txtProductName.ReadOnly = true;
            this.txtProductName.Size = new System.Drawing.Size(701, 23);
            this.txtProductName.TabIndex = 0;
            // 
            // lblProductName
            // 
            this.lblProductName.AutoSize = true;
            this.lblProductName.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblProductName.Location = new System.Drawing.Point(3, 50);
            this.lblProductName.Name = "lblProductName";
            this.lblProductName.Size = new System.Drawing.Size(130, 13);
            this.lblProductName.TabIndex = 0;
            this.lblProductName.Text = "Nombre del Producto:";
            // 
            // lblBarCode
            // 
            this.lblBarCode.AutoSize = true;
            this.lblBarCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblBarCode.Location = new System.Drawing.Point(3, 21);
            this.lblBarCode.Name = "lblBarCode";
            this.lblBarCode.Size = new System.Drawing.Size(108, 13);
            this.lblBarCode.TabIndex = 0;
            this.lblBarCode.Text = "Código de Barras:";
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
            this.txtSearchProducts.NumbersOnly = false;
            this.txtSearchProducts.Size = new System.Drawing.Size(705, 23);
            this.txtSearchProducts.TabIndex = 1;
            this.txtSearchProducts.WaterMarkColors = System.Drawing.Color.Gray;
            this.txtSearchProducts.WaterMarkText = "Ingrese el nombre o código del producto.";
            // 
            // frmPurchase
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(869, 450);
            this.Controls.Add(this.txtSearchProducts);
            this.Controls.Add(this.pnlProductos);
            this.Controls.Add(this.dgvProducts);
            this.Controls.Add(this.lblSearchProducts);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmPurchase";
            this.Text = "Ingresos a Almacén";
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).EndInit();
            this.pnlProductos.ResumeLayout(false);
            this.pnlProductos.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private Label lblSearchProducts;
        private DataGridView dgvProducts;
        private Panel pnlProductos;
        private Label lblBarCode;
        private TextBox txtProductName;
        private Label lblProductName;
        private Label lblTotal;
        private Label lblPricePurchase;
        private Label lblQuantity;
        private Utilities.Controls.WaterMarkTextBox txtSearchProducts;
        private Utilities.Controls.WaterMarkTextBox txtBarCode;
        private Utilities.Controls.WaterMarkTextBox txtTotalBuy;
        private Utilities.Controls.WaterMarkTextBox txtPricePurchase;
        private Utilities.Controls.WaterMarkTextBox txtQuantity;
        private Button btnAdd;
        private Button btnCancel;
    }
}