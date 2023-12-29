namespace Sistema.Inventarios
{
    partial class frmInventory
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmInventory));
            this.lblSearchProducts = new System.Windows.Forms.Label();
            this.dgvInventoryProducts = new System.Windows.Forms.DataGridView();
            this.pnlProducts = new System.Windows.Forms.Panel();
            this.txtBarCode = new Sistema.Inventarios.Utilities.Controls.WaterMarkTextBox();
            this.txtStockMinimum = new Sistema.Inventarios.Utilities.Controls.WaterMarkTextBox();
            this.txtPriceSale = new Sistema.Inventarios.Utilities.Controls.WaterMarkTextBox();
            this.txtCurrentAmount = new Sistema.Inventarios.Utilities.Controls.WaterMarkTextBox();
            this.txtProductName = new Sistema.Inventarios.Utilities.Controls.WaterMarkTextBox();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.lblBarCode = new System.Windows.Forms.Label();
            this.lblStockMinimum = new System.Windows.Forms.Label();
            this.lblPriceSale = new System.Windows.Forms.Label();
            this.lblCurrentQuantity = new System.Windows.Forms.Label();
            this.lblProductName = new System.Windows.Forms.Label();
            this.txtSearchProducts = new Sistema.Inventarios.Utilities.Controls.WaterMarkTextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInventoryProducts)).BeginInit();
            this.pnlProducts.SuspendLayout();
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
            // dgvInventoryProducts
            // 
            this.dgvInventoryProducts.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvInventoryProducts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvInventoryProducts.Location = new System.Drawing.Point(12, 212);
            this.dgvInventoryProducts.Name = "dgvInventoryProducts";
            this.dgvInventoryProducts.RowTemplate.Height = 25;
            this.dgvInventoryProducts.Size = new System.Drawing.Size(845, 226);
            this.dgvInventoryProducts.TabIndex = 7;
            // 
            // pnlProducts
            // 
            this.pnlProducts.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlProducts.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlProducts.Controls.Add(this.txtBarCode);
            this.pnlProducts.Controls.Add(this.txtStockMinimum);
            this.pnlProducts.Controls.Add(this.txtPriceSale);
            this.pnlProducts.Controls.Add(this.txtCurrentAmount);
            this.pnlProducts.Controls.Add(this.txtProductName);
            this.pnlProducts.Controls.Add(this.btnDelete);
            this.pnlProducts.Controls.Add(this.btnSave);
            this.pnlProducts.Controls.Add(this.btnAdd);
            this.pnlProducts.Controls.Add(this.lblBarCode);
            this.pnlProducts.Controls.Add(this.lblStockMinimum);
            this.pnlProducts.Controls.Add(this.lblPriceSale);
            this.pnlProducts.Controls.Add(this.lblCurrentQuantity);
            this.pnlProducts.Controls.Add(this.lblProductName);
            this.pnlProducts.Location = new System.Drawing.Point(12, 41);
            this.pnlProducts.Name = "pnlProducts";
            this.pnlProducts.Size = new System.Drawing.Size(845, 165);
            this.pnlProducts.TabIndex = 0;
            // 
            // txtBarCode
            // 
            this.txtBarCode.AllowDecimal = false;
            this.txtBarCode.DecimalPlaces = 2;
            this.txtBarCode.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtBarCode.Location = new System.Drawing.Point(139, 133);
            this.txtBarCode.MaxLength = 128;
            this.txtBarCode.Name = "txtBarCode";
            this.txtBarCode.NumbersOnly = true;
            this.txtBarCode.Size = new System.Drawing.Size(295, 23);
            this.txtBarCode.TabIndex = 6;
            this.txtBarCode.WaterMarkColors = System.Drawing.Color.Gray;
            this.txtBarCode.WaterMarkText = "0";
            // 
            // txtStockMinimum
            // 
            this.txtStockMinimum.AllowDecimal = false;
            this.txtStockMinimum.DecimalPlaces = 2;
            this.txtStockMinimum.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtStockMinimum.Location = new System.Drawing.Point(139, 104);
            this.txtStockMinimum.MaxLength = 64;
            this.txtStockMinimum.Name = "txtStockMinimum";
            this.txtStockMinimum.NumbersOnly = true;
            this.txtStockMinimum.Size = new System.Drawing.Size(295, 23);
            this.txtStockMinimum.TabIndex = 5;
            this.txtStockMinimum.WaterMarkColors = System.Drawing.Color.Gray;
            this.txtStockMinimum.WaterMarkText = "0";
            // 
            // txtPriceSale
            // 
            this.txtPriceSale.AllowDecimal = true;
            this.txtPriceSale.DecimalPlaces = 2;
            this.txtPriceSale.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtPriceSale.Location = new System.Drawing.Point(139, 75);
            this.txtPriceSale.MaxLength = 32;
            this.txtPriceSale.Name = "txtPriceSale";
            this.txtPriceSale.NumbersOnly = true;
            this.txtPriceSale.Size = new System.Drawing.Size(295, 23);
            this.txtPriceSale.TabIndex = 4;
            this.txtPriceSale.WaterMarkColors = System.Drawing.Color.Gray;
            this.txtPriceSale.WaterMarkText = "$0.00";
            // 
            // txtCurrentAmount
            // 
            this.txtCurrentAmount.AllowDecimal = false;
            this.txtCurrentAmount.DecimalPlaces = 2;
            this.txtCurrentAmount.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtCurrentAmount.Location = new System.Drawing.Point(139, 46);
            this.txtCurrentAmount.MaxLength = 64;
            this.txtCurrentAmount.Name = "txtCurrentAmount";
            this.txtCurrentAmount.NumbersOnly = true;
            this.txtCurrentAmount.Size = new System.Drawing.Size(295, 23);
            this.txtCurrentAmount.TabIndex = 3;
            this.txtCurrentAmount.WaterMarkColors = System.Drawing.Color.Gray;
            this.txtCurrentAmount.WaterMarkText = "0";
            // 
            // txtProductName
            // 
            this.txtProductName.AllowDecimal = false;
            this.txtProductName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtProductName.DecimalPlaces = 2;
            this.txtProductName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtProductName.Location = new System.Drawing.Point(139, 17);
            this.txtProductName.MaxLength = 128;
            this.txtProductName.Name = "txtProductName";
            this.txtProductName.NumbersOnly = false;
            this.txtProductName.Size = new System.Drawing.Size(694, 23);
            this.txtProductName.TabIndex = 2;
            this.txtProductName.WaterMarkColors = System.Drawing.Color.Gray;
            this.txtProductName.WaterMarkText = "Producto";
            // 
            // btnDelete
            // 
            this.btnDelete.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDelete.Image = global::Sistema.Inventarios.Properties.Resources.icons8_borrar_para_siempre_24;
            this.btnDelete.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDelete.Location = new System.Drawing.Point(737, 125);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(96, 31);
            this.btnDelete.TabIndex = 9;
            this.btnDelete.Text = "Eliminar";
            this.btnDelete.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            this.btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSave.Image = global::Sistema.Inventarios.Properties.Resources.icons8_guardar_24;
            this.btnSave.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSave.Location = new System.Drawing.Point(635, 125);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(96, 31);
            this.btnSave.TabIndex = 8;
            this.btnSave.Text = "Guardar";
            this.btnSave.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnSave.UseVisualStyleBackColor = true;
            // 
            // btnAdd
            // 
            this.btnAdd.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAdd.Image = global::Sistema.Inventarios.Properties.Resources.icons8_añadir_24;
            this.btnAdd.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAdd.Location = new System.Drawing.Point(533, 125);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(96, 31);
            this.btnAdd.TabIndex = 7;
            this.btnAdd.Text = "Agregar";
            this.btnAdd.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnAdd.UseVisualStyleBackColor = true;
            // 
            // lblBarCode
            // 
            this.lblBarCode.AutoSize = true;
            this.lblBarCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblBarCode.Location = new System.Drawing.Point(3, 137);
            this.lblBarCode.Name = "lblBarCode";
            this.lblBarCode.Size = new System.Drawing.Size(108, 13);
            this.lblBarCode.TabIndex = 0;
            this.lblBarCode.Text = "Código de Barras:";
            // 
            // lblStockMinimum
            // 
            this.lblStockMinimum.AutoSize = true;
            this.lblStockMinimum.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblStockMinimum.Location = new System.Drawing.Point(3, 108);
            this.lblStockMinimum.Name = "lblStockMinimum";
            this.lblStockMinimum.Size = new System.Drawing.Size(89, 13);
            this.lblStockMinimum.TabIndex = 0;
            this.lblStockMinimum.Text = "Stock Mínimo:";
            // 
            // lblPriceSale
            // 
            this.lblPriceSale.AutoSize = true;
            this.lblPriceSale.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblPriceSale.Location = new System.Drawing.Point(3, 79);
            this.lblPriceSale.Name = "lblPriceSale";
            this.lblPriceSale.Size = new System.Drawing.Size(102, 13);
            this.lblPriceSale.TabIndex = 0;
            this.lblPriceSale.Text = "Precio de Venta:";
            // 
            // lblCurrentQuantity
            // 
            this.lblCurrentQuantity.AutoSize = true;
            this.lblCurrentQuantity.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCurrentQuantity.Location = new System.Drawing.Point(3, 50);
            this.lblCurrentQuantity.Name = "lblCurrentQuantity";
            this.lblCurrentQuantity.Size = new System.Drawing.Size(101, 13);
            this.lblCurrentQuantity.TabIndex = 0;
            this.lblCurrentQuantity.Text = "Cantidad Actual:";
            // 
            // lblProductName
            // 
            this.lblProductName.AutoSize = true;
            this.lblProductName.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblProductName.Location = new System.Drawing.Point(3, 21);
            this.lblProductName.Name = "lblProductName";
            this.lblProductName.Size = new System.Drawing.Size(130, 13);
            this.lblProductName.TabIndex = 0;
            this.lblProductName.Text = "Nombre del Producto:";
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
            // frmInventory
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(869, 450);
            this.Controls.Add(this.txtSearchProducts);
            this.Controls.Add(this.pnlProducts);
            this.Controls.Add(this.dgvInventoryProducts);
            this.Controls.Add(this.lblSearchProducts);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmInventory";
            this.Text = "Inventario de Productos";
            ((System.ComponentModel.ISupportInitialize)(this.dgvInventoryProducts)).EndInit();
            this.pnlProducts.ResumeLayout(false);
            this.pnlProducts.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Label lblSearchProducts;
        private DataGridView dgvInventoryProducts;
        private Panel pnlProducts;
        private Label lblBarCode;
        private Label lblStockMinimum;
        private Label lblPriceSale;
        private Label lblCurrentQuantity;
        private Label lblProductName;
        private Button btnDelete;
        private Button btnSave;
        private Button btnAdd;
        private Utilities.Controls.WaterMarkTextBox txtBarCode;
        private Utilities.Controls.WaterMarkTextBox txtStockMinimum;
        private Utilities.Controls.WaterMarkTextBox txtPriceSale;
        private Utilities.Controls.WaterMarkTextBox txtCurrentAmount;
        private Utilities.Controls.WaterMarkTextBox txtProductName;
        private Utilities.Controls.WaterMarkTextBox txtSearchProducts;
    }
}