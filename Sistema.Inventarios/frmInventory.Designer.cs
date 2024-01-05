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
            this.pnlProducts = new System.Windows.Forms.Panel();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.lblUnitMeasurement = new System.Windows.Forms.Label();
            this.cbUnitMeasurement = new System.Windows.Forms.ComboBox();
            this.txtProductDescription = new Sistema.Inventarios.Utilities.Controls.WaterMarkTextBox();
            this.lblProductDescription = new System.Windows.Forms.Label();
            this.txtBarCode = new Sistema.Inventarios.Utilities.Controls.WaterMarkTextBox();
            this.txtStockMinimum = new Sistema.Inventarios.Utilities.Controls.WaterMarkTextBox();
            this.txtPriceSale = new Sistema.Inventarios.Utilities.Controls.WaterMarkTextBox();
            this.txtCurrentAmount = new Sistema.Inventarios.Utilities.Controls.WaterMarkTextBox();
            this.txtProductName = new Sistema.Inventarios.Utilities.Controls.WaterMarkTextBox();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.lblBarCode = new System.Windows.Forms.Label();
            this.lblStockMinimum = new System.Windows.Forms.Label();
            this.lblPriceSale = new System.Windows.Forms.Label();
            this.lblCurrentQuantity = new System.Windows.Forms.Label();
            this.lblProductName = new System.Windows.Forms.Label();
            this.txtSearchProducts = new Sistema.Inventarios.Utilities.Controls.WaterMarkTextBox();
            this.dgvInventoryProducts = new System.Windows.Forms.DataGridView();
            this.dgvtProductId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvtProductName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvtDescripcion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvtUnitMeasurement = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvtCurrentQuantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvtUnitPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvtCurrentStock = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvtBarcode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlProducts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInventoryProducts)).BeginInit();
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
            // pnlProducts
            // 
            this.pnlProducts.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlProducts.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlProducts.Controls.Add(this.btnUpdate);
            this.pnlProducts.Controls.Add(this.lblUnitMeasurement);
            this.pnlProducts.Controls.Add(this.cbUnitMeasurement);
            this.pnlProducts.Controls.Add(this.txtProductDescription);
            this.pnlProducts.Controls.Add(this.lblProductDescription);
            this.pnlProducts.Controls.Add(this.txtBarCode);
            this.pnlProducts.Controls.Add(this.txtStockMinimum);
            this.pnlProducts.Controls.Add(this.txtPriceSale);
            this.pnlProducts.Controls.Add(this.txtCurrentAmount);
            this.pnlProducts.Controls.Add(this.txtProductName);
            this.pnlProducts.Controls.Add(this.btnDelete);
            this.pnlProducts.Controls.Add(this.btnCancel);
            this.pnlProducts.Controls.Add(this.btnAdd);
            this.pnlProducts.Controls.Add(this.lblBarCode);
            this.pnlProducts.Controls.Add(this.lblStockMinimum);
            this.pnlProducts.Controls.Add(this.lblPriceSale);
            this.pnlProducts.Controls.Add(this.lblCurrentQuantity);
            this.pnlProducts.Controls.Add(this.lblProductName);
            this.pnlProducts.Location = new System.Drawing.Point(12, 41);
            this.pnlProducts.Name = "pnlProducts";
            this.pnlProducts.Size = new System.Drawing.Size(1042, 253);
            this.pnlProducts.TabIndex = 0;
            // 
            // btnUpdate
            // 
            this.btnUpdate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnUpdate.Image = global::Sistema.Inventarios.Properties.Resources.icons8_actualizar_22;
            this.btnUpdate.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnUpdate.Location = new System.Drawing.Point(730, 213);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(96, 31);
            this.btnUpdate.TabIndex = 12;
            this.btnUpdate.Text = "Actualizar";
            this.btnUpdate.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // lblUnitMeasurement
            // 
            this.lblUnitMeasurement.AutoSize = true;
            this.lblUnitMeasurement.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblUnitMeasurement.Location = new System.Drawing.Point(3, 109);
            this.lblUnitMeasurement.Name = "lblUnitMeasurement";
            this.lblUnitMeasurement.Size = new System.Drawing.Size(114, 13);
            this.lblUnitMeasurement.TabIndex = 0;
            this.lblUnitMeasurement.Text = "Unidad de Medida:";
            // 
            // cbUnitMeasurement
            // 
            this.cbUnitMeasurement.FormattingEnabled = true;
            this.cbUnitMeasurement.Location = new System.Drawing.Point(139, 105);
            this.cbUnitMeasurement.Name = "cbUnitMeasurement";
            this.cbUnitMeasurement.Size = new System.Drawing.Size(295, 23);
            this.cbUnitMeasurement.TabIndex = 4;
            // 
            // txtProductDescription
            // 
            this.txtProductDescription.AllowDecimal = false;
            this.txtProductDescription.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtProductDescription.DecimalPlaces = 2;
            this.txtProductDescription.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtProductDescription.Location = new System.Drawing.Point(139, 46);
            this.txtProductDescription.MaxLength = 512;
            this.txtProductDescription.Multiline = true;
            this.txtProductDescription.Name = "txtProductDescription";
            this.txtProductDescription.NumbersOnly = false;
            this.txtProductDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtProductDescription.Size = new System.Drawing.Size(891, 53);
            this.txtProductDescription.SpecialChar = '*';
            this.txtProductDescription.TabIndex = 3;
            this.txtProductDescription.UseSpecialChar = false;
            this.txtProductDescription.WaterMarkColors = System.Drawing.Color.Gray;
            this.txtProductDescription.WaterMarkText = "Descripción";
            // 
            // lblProductDescription
            // 
            this.lblProductDescription.AutoSize = true;
            this.lblProductDescription.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblProductDescription.Location = new System.Drawing.Point(3, 50);
            this.lblProductDescription.Name = "lblProductDescription";
            this.lblProductDescription.Size = new System.Drawing.Size(78, 13);
            this.lblProductDescription.TabIndex = 0;
            this.lblProductDescription.Text = "Descripción:";
            // 
            // txtBarCode
            // 
            this.txtBarCode.AllowDecimal = false;
            this.txtBarCode.DecimalPlaces = 2;
            this.txtBarCode.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtBarCode.Location = new System.Drawing.Point(139, 221);
            this.txtBarCode.MaxLength = 128;
            this.txtBarCode.Name = "txtBarCode";
            this.txtBarCode.NumbersOnly = true;
            this.txtBarCode.Size = new System.Drawing.Size(295, 23);
            this.txtBarCode.SpecialChar = '*';
            this.txtBarCode.TabIndex = 8;
            this.txtBarCode.UseSpecialChar = false;
            this.txtBarCode.WaterMarkColors = System.Drawing.Color.Gray;
            this.txtBarCode.WaterMarkText = "0";
            // 
            // txtStockMinimum
            // 
            this.txtStockMinimum.AllowDecimal = false;
            this.txtStockMinimum.DecimalPlaces = 2;
            this.txtStockMinimum.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtStockMinimum.Location = new System.Drawing.Point(139, 192);
            this.txtStockMinimum.MaxLength = 64;
            this.txtStockMinimum.Name = "txtStockMinimum";
            this.txtStockMinimum.NumbersOnly = true;
            this.txtStockMinimum.Size = new System.Drawing.Size(295, 23);
            this.txtStockMinimum.SpecialChar = '*';
            this.txtStockMinimum.TabIndex = 7;
            this.txtStockMinimum.UseSpecialChar = false;
            this.txtStockMinimum.WaterMarkColors = System.Drawing.Color.Gray;
            this.txtStockMinimum.WaterMarkText = "0";
            // 
            // txtPriceSale
            // 
            this.txtPriceSale.AllowDecimal = true;
            this.txtPriceSale.DecimalPlaces = 2;
            this.txtPriceSale.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtPriceSale.Location = new System.Drawing.Point(139, 163);
            this.txtPriceSale.MaxLength = 32;
            this.txtPriceSale.Name = "txtPriceSale";
            this.txtPriceSale.NumbersOnly = true;
            this.txtPriceSale.Size = new System.Drawing.Size(295, 23);
            this.txtPriceSale.SpecialChar = '*';
            this.txtPriceSale.TabIndex = 6;
            this.txtPriceSale.UseSpecialChar = false;
            this.txtPriceSale.WaterMarkColors = System.Drawing.Color.Gray;
            this.txtPriceSale.WaterMarkText = "$0.00";
            // 
            // txtCurrentAmount
            // 
            this.txtCurrentAmount.AllowDecimal = false;
            this.txtCurrentAmount.DecimalPlaces = 2;
            this.txtCurrentAmount.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtCurrentAmount.Location = new System.Drawing.Point(139, 134);
            this.txtCurrentAmount.MaxLength = 64;
            this.txtCurrentAmount.Name = "txtCurrentAmount";
            this.txtCurrentAmount.NumbersOnly = true;
            this.txtCurrentAmount.Size = new System.Drawing.Size(295, 23);
            this.txtCurrentAmount.SpecialChar = '*';
            this.txtCurrentAmount.TabIndex = 5;
            this.txtCurrentAmount.UseSpecialChar = false;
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
            this.txtProductName.Size = new System.Drawing.Size(891, 23);
            this.txtProductName.SpecialChar = '*';
            this.txtProductName.TabIndex = 2;
            this.txtProductName.UseSpecialChar = false;
            this.txtProductName.WaterMarkColors = System.Drawing.Color.Gray;
            this.txtProductName.WaterMarkText = "Producto";
            // 
            // btnDelete
            // 
            this.btnDelete.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDelete.Image = global::Sistema.Inventarios.Properties.Resources.icons8_borrar_para_siempre_24;
            this.btnDelete.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDelete.Location = new System.Drawing.Point(934, 213);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(96, 31);
            this.btnDelete.TabIndex = 11;
            this.btnDelete.Text = "Eliminar";
            this.btnDelete.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancel.Image = global::Sistema.Inventarios.Properties.Resources.icons8_cancelar_22;
            this.btnCancel.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCancel.Location = new System.Drawing.Point(832, 213);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(96, 31);
            this.btnCancel.TabIndex = 10;
            this.btnCancel.Text = "Cancelar";
            this.btnCancel.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAdd.Image = global::Sistema.Inventarios.Properties.Resources.icons8_añadir_24;
            this.btnAdd.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAdd.Location = new System.Drawing.Point(628, 213);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(96, 31);
            this.btnAdd.TabIndex = 9;
            this.btnAdd.Text = "Agregar";
            this.btnAdd.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // lblBarCode
            // 
            this.lblBarCode.AutoSize = true;
            this.lblBarCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblBarCode.Location = new System.Drawing.Point(3, 225);
            this.lblBarCode.Name = "lblBarCode";
            this.lblBarCode.Size = new System.Drawing.Size(108, 13);
            this.lblBarCode.TabIndex = 0;
            this.lblBarCode.Text = "Código de Barras:";
            // 
            // lblStockMinimum
            // 
            this.lblStockMinimum.AutoSize = true;
            this.lblStockMinimum.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblStockMinimum.Location = new System.Drawing.Point(3, 196);
            this.lblStockMinimum.Name = "lblStockMinimum";
            this.lblStockMinimum.Size = new System.Drawing.Size(89, 13);
            this.lblStockMinimum.TabIndex = 0;
            this.lblStockMinimum.Text = "Stock Mínimo:";
            // 
            // lblPriceSale
            // 
            this.lblPriceSale.AutoSize = true;
            this.lblPriceSale.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblPriceSale.Location = new System.Drawing.Point(3, 167);
            this.lblPriceSale.Name = "lblPriceSale";
            this.lblPriceSale.Size = new System.Drawing.Size(102, 13);
            this.lblPriceSale.TabIndex = 0;
            this.lblPriceSale.Text = "Precio de Venta:";
            // 
            // lblCurrentQuantity
            // 
            this.lblCurrentQuantity.AutoSize = true;
            this.lblCurrentQuantity.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCurrentQuantity.Location = new System.Drawing.Point(3, 138);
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
            this.txtSearchProducts.Size = new System.Drawing.Size(902, 23);
            this.txtSearchProducts.SpecialChar = '*';
            this.txtSearchProducts.TabIndex = 1;
            this.txtSearchProducts.UseSpecialChar = false;
            this.txtSearchProducts.WaterMarkColors = System.Drawing.Color.Gray;
            this.txtSearchProducts.WaterMarkText = "Ingrese el nombre o código del producto.";
            this.txtSearchProducts.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSearchProducts_KeyDown);
            // 
            // dgvInventoryProducts
            // 
            this.dgvInventoryProducts.AllowUserToAddRows = false;
            this.dgvInventoryProducts.AllowUserToDeleteRows = false;
            this.dgvInventoryProducts.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvInventoryProducts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvInventoryProducts.BackgroundColor = System.Drawing.Color.White;
            this.dgvInventoryProducts.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvInventoryProducts.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.dgvInventoryProducts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvInventoryProducts.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgvtProductId,
            this.dgvtProductName,
            this.dgvtDescripcion,
            this.dgvtUnitMeasurement,
            this.dgvtCurrentQuantity,
            this.dgvtUnitPrice,
            this.dgvtCurrentStock,
            this.dgvtBarcode});
            this.dgvInventoryProducts.Location = new System.Drawing.Point(12, 300);
            this.dgvInventoryProducts.Name = "dgvInventoryProducts";
            this.dgvInventoryProducts.ReadOnly = true;
            this.dgvInventoryProducts.RowTemplate.Height = 25;
            this.dgvInventoryProducts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvInventoryProducts.Size = new System.Drawing.Size(1042, 189);
            this.dgvInventoryProducts.TabIndex = 2;
            this.dgvInventoryProducts.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvInventoryProducts_CellDoubleClick);
            // 
            // dgvtProductId
            // 
            this.dgvtProductId.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.dgvtProductId.FillWeight = 75F;
            this.dgvtProductId.HeaderText = "Id";
            this.dgvtProductId.Name = "dgvtProductId";
            this.dgvtProductId.ReadOnly = true;
            this.dgvtProductId.Width = 50;
            // 
            // dgvtProductName
            // 
            this.dgvtProductName.FillWeight = 125.7759F;
            this.dgvtProductName.HeaderText = "Producto";
            this.dgvtProductName.Name = "dgvtProductName";
            this.dgvtProductName.ReadOnly = true;
            // 
            // dgvtDescripcion
            // 
            this.dgvtDescripcion.FillWeight = 150.7759F;
            this.dgvtDescripcion.HeaderText = "Descripción";
            this.dgvtDescripcion.Name = "dgvtDescripcion";
            this.dgvtDescripcion.ReadOnly = true;
            // 
            // dgvtUnitMeasurement
            // 
            this.dgvtUnitMeasurement.FillWeight = 70.77592F;
            this.dgvtUnitMeasurement.HeaderText = "UM";
            this.dgvtUnitMeasurement.Name = "dgvtUnitMeasurement";
            this.dgvtUnitMeasurement.ReadOnly = true;
            // 
            // dgvtCurrentQuantity
            // 
            this.dgvtCurrentQuantity.FillWeight = 70.77592F;
            this.dgvtCurrentQuantity.HeaderText = "Ctd. Actual";
            this.dgvtCurrentQuantity.Name = "dgvtCurrentQuantity";
            this.dgvtCurrentQuantity.ReadOnly = true;
            // 
            // dgvtUnitPrice
            // 
            this.dgvtUnitPrice.FillWeight = 70.77592F;
            this.dgvtUnitPrice.HeaderText = "Precio Uni.";
            this.dgvtUnitPrice.Name = "dgvtUnitPrice";
            this.dgvtUnitPrice.ReadOnly = true;
            // 
            // dgvtCurrentStock
            // 
            this.dgvtCurrentStock.FillWeight = 70.77592F;
            this.dgvtCurrentStock.HeaderText = "Stock Min.";
            this.dgvtCurrentStock.Name = "dgvtCurrentStock";
            this.dgvtCurrentStock.ReadOnly = true;
            // 
            // dgvtBarcode
            // 
            this.dgvtBarcode.FillWeight = 70.77592F;
            this.dgvtBarcode.HeaderText = "Cód. Barras";
            this.dgvtBarcode.Name = "dgvtBarcode";
            this.dgvtBarcode.ReadOnly = true;
            // 
            // frmInventory
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1066, 501);
            this.Controls.Add(this.dgvInventoryProducts);
            this.Controls.Add(this.txtSearchProducts);
            this.Controls.Add(this.pnlProducts);
            this.Controls.Add(this.lblSearchProducts);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmInventory";
            this.Text = "Inventario de Productos";
            this.pnlProducts.ResumeLayout(false);
            this.pnlProducts.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInventoryProducts)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Label lblSearchProducts;
        private Panel pnlProducts;
        private Label lblBarCode;
        private Label lblStockMinimum;
        private Label lblPriceSale;
        private Label lblCurrentQuantity;
        private Label lblProductName;
        private Button btnDelete;
        private Button btnAdd;
        private Utilities.Controls.WaterMarkTextBox txtBarCode;
        private Utilities.Controls.WaterMarkTextBox txtStockMinimum;
        private Utilities.Controls.WaterMarkTextBox txtPriceSale;
        private Utilities.Controls.WaterMarkTextBox txtCurrentAmount;
        private Utilities.Controls.WaterMarkTextBox txtProductName;
        private Utilities.Controls.WaterMarkTextBox txtSearchProducts;
        private ComboBox cbUnitMeasurement;
        private Utilities.Controls.WaterMarkTextBox txtProductDescription;
        private Label lblProductDescription;
        private Label lblUnitMeasurement;
        private DataGridView dgvInventoryProducts;
        private Button btnCancel;
        private Button btnUpdate;
        private DataGridViewTextBoxColumn dgvtProductId;
        private DataGridViewTextBoxColumn dgvtProductName;
        private DataGridViewTextBoxColumn dgvtDescripcion;
        private DataGridViewTextBoxColumn dgvtUnitMeasurement;
        private DataGridViewTextBoxColumn dgvtCurrentQuantity;
        private DataGridViewTextBoxColumn dgvtUnitPrice;
        private DataGridViewTextBoxColumn dgvtCurrentStock;
        private DataGridViewTextBoxColumn dgvtBarcode;
    }
}