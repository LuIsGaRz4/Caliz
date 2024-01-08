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
            lblSearchProducts = new Label();
            dgvProducts = new DataGridView();
            pnlProductos = new Panel();
            cboMeasurementUnit = new ComboBox();
            lblMeassurmentUnit = new Label();
            btnCancel = new Button();
            btnAdd = new Button();
            txtTotalBuy = new Utilities.Controls.WaterMarkTextBox();
            txtPricePurchase = new Utilities.Controls.WaterMarkTextBox();
            txtQuantity = new Utilities.Controls.WaterMarkTextBox();
            txtBarCode = new Utilities.Controls.WaterMarkTextBox();
            lblTotal = new Label();
            lblPricePurchase = new Label();
            lblQuantity = new Label();
            txtProductName = new TextBox();
            lblProductName = new Label();
            lblBarCode = new Label();
            txtSearchProducts = new Utilities.Controls.WaterMarkTextBox();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            pnlProductos.SuspendLayout();
            SuspendLayout();
            // 
            // lblSearchProducts
            // 
            lblSearchProducts.AutoSize = true;
            lblSearchProducts.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold, GraphicsUnit.Point);
            lblSearchProducts.Location = new Point(12, 15);
            lblSearchProducts.Name = "lblSearchProducts";
            lblSearchProducts.Size = new Size(111, 13);
            lblSearchProducts.TabIndex = 0;
            lblSearchProducts.Text = "Buscar Productos:";
            // 
            // dgvProducts
            // 
            dgvProducts.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProducts.Location = new Point(12, 212);
            dgvProducts.Name = "dgvProducts";
            dgvProducts.RowTemplate.Height = 25;
            dgvProducts.Size = new Size(845, 226);
            dgvProducts.TabIndex = 8;
            // 
            // pnlProductos
            // 
            pnlProductos.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlProductos.BorderStyle = BorderStyle.FixedSingle;
            pnlProductos.Controls.Add(cboMeasurementUnit);
            pnlProductos.Controls.Add(lblMeassurmentUnit);
            pnlProductos.Controls.Add(btnCancel);
            pnlProductos.Controls.Add(btnAdd);
            pnlProductos.Controls.Add(txtTotalBuy);
            pnlProductos.Controls.Add(txtPricePurchase);
            pnlProductos.Controls.Add(txtQuantity);
            pnlProductos.Controls.Add(txtBarCode);
            pnlProductos.Controls.Add(lblTotal);
            pnlProductos.Controls.Add(lblPricePurchase);
            pnlProductos.Controls.Add(lblQuantity);
            pnlProductos.Controls.Add(txtProductName);
            pnlProductos.Controls.Add(lblProductName);
            pnlProductos.Controls.Add(lblBarCode);
            pnlProductos.Location = new Point(12, 41);
            pnlProductos.Name = "pnlProductos";
            pnlProductos.Size = new Size(845, 165);
            pnlProductos.TabIndex = 0;
            // 
            // cboMeasurementUnit
            // 
            cboMeasurementUnit.FormattingEnabled = true;
            cboMeasurementUnit.Location = new Point(550, 76);
            cboMeasurementUnit.Name = "cboMeasurementUnit";
            cboMeasurementUnit.Size = new Size(70, 23);
            cboMeasurementUnit.TabIndex = 9;
            // 
            // lblMeassurmentUnit
            // 
            lblMeassurmentUnit.AutoSize = true;
            lblMeassurmentUnit.Location = new Point(440, 79);
            lblMeassurmentUnit.Name = "lblMeassurmentUnit";
            lblMeassurmentUnit.Size = new Size(104, 15);
            lblMeassurmentUnit.TabIndex = 8;
            lblMeassurmentUnit.Text = "Unidad de medida";
            // 
            // btnCancel
            // 
            btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCancel.Image = Properties.Resources.icons8_cancelar_24;
            btnCancel.ImageAlign = ContentAlignment.MiddleLeft;
            btnCancel.Location = new Point(744, 129);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(96, 31);
            btnCancel.TabIndex = 7;
            btnCancel.Text = "Cancelar";
            btnCancel.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // btnAdd
            // 
            btnAdd.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnAdd.Image = Properties.Resources.icons8_añadir_24;
            btnAdd.ImageAlign = ContentAlignment.MiddleLeft;
            btnAdd.Location = new Point(642, 129);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(96, 31);
            btnAdd.TabIndex = 6;
            btnAdd.Text = "Agregar";
            btnAdd.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // txtTotalBuy
            // 
            txtTotalBuy.AllowDecimal = false;
            txtTotalBuy.DecimalPlaces = 2;
            txtTotalBuy.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            txtTotalBuy.Location = new Point(139, 133);
            txtTotalBuy.Name = "txtTotalBuy";
            txtTotalBuy.NumbersOnly = false;
            txtTotalBuy.ReadOnly = true;
            txtTotalBuy.Size = new Size(295, 23);
            txtTotalBuy.SpecialChar = '*';
            txtTotalBuy.TabIndex = 5;
            txtTotalBuy.UseSpecialChar = false;
            txtTotalBuy.WaterMarkColors = Color.Gray;
            txtTotalBuy.WaterMarkText = "$0.00";
            // 
            // txtPricePurchase
            // 
            txtPricePurchase.AllowDecimal = true;
            txtPricePurchase.DecimalPlaces = 2;
            txtPricePurchase.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            txtPricePurchase.Location = new Point(139, 104);
            txtPricePurchase.Name = "txtPricePurchase";
            txtPricePurchase.NumbersOnly = true;
            txtPricePurchase.Size = new Size(295, 23);
            txtPricePurchase.SpecialChar = '*';
            txtPricePurchase.TabIndex = 4;
            txtPricePurchase.UseSpecialChar = false;
            txtPricePurchase.WaterMarkColors = Color.Gray;
            txtPricePurchase.WaterMarkText = "$0.00";
            // 
            // txtQuantity
            // 
            txtQuantity.AllowDecimal = false;
            txtQuantity.DecimalPlaces = 2;
            txtQuantity.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            txtQuantity.Location = new Point(139, 75);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.NumbersOnly = true;
            txtQuantity.Size = new Size(295, 23);
            txtQuantity.SpecialChar = '*';
            txtQuantity.TabIndex = 3;
            txtQuantity.UseSpecialChar = false;
            txtQuantity.WaterMarkColors = Color.Gray;
            txtQuantity.WaterMarkText = "0";
            // 
            // txtBarCode
            // 
            txtBarCode.AllowDecimal = false;
            txtBarCode.DecimalPlaces = 2;
            txtBarCode.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            txtBarCode.Location = new Point(139, 17);
            txtBarCode.MaxLength = 128;
            txtBarCode.Name = "txtBarCode";
            txtBarCode.NumbersOnly = true;
            txtBarCode.Size = new Size(295, 23);
            txtBarCode.SpecialChar = '*';
            txtBarCode.TabIndex = 2;
            txtBarCode.UseSpecialChar = false;
            txtBarCode.WaterMarkColors = Color.Gray;
            txtBarCode.WaterMarkText = "0";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold, GraphicsUnit.Point);
            lblTotal.Location = new Point(3, 137);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(40, 13);
            lblTotal.TabIndex = 0;
            lblTotal.Text = "Total:";
            // 
            // lblPricePurchase
            // 
            lblPricePurchase.AutoSize = true;
            lblPricePurchase.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold, GraphicsUnit.Point);
            lblPricePurchase.Location = new Point(3, 108);
            lblPricePurchase.Name = "lblPricePurchase";
            lblPricePurchase.Size = new Size(111, 13);
            lblPricePurchase.TabIndex = 0;
            lblPricePurchase.Text = "Precio de Compra:";
            // 
            // lblQuantity
            // 
            lblQuantity.AutoSize = true;
            lblQuantity.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold, GraphicsUnit.Point);
            lblQuantity.Location = new Point(3, 79);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(61, 13);
            lblQuantity.TabIndex = 0;
            lblQuantity.Text = "Cantidad:";
            // 
            // txtProductName
            // 
            txtProductName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtProductName.CharacterCasing = CharacterCasing.Upper;
            txtProductName.Location = new Point(139, 46);
            txtProductName.MaxLength = 128;
            txtProductName.Name = "txtProductName";
            txtProductName.ReadOnly = true;
            txtProductName.Size = new Size(701, 23);
            txtProductName.TabIndex = 0;
            // 
            // lblProductName
            // 
            lblProductName.AutoSize = true;
            lblProductName.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold, GraphicsUnit.Point);
            lblProductName.Location = new Point(3, 50);
            lblProductName.Name = "lblProductName";
            lblProductName.Size = new Size(130, 13);
            lblProductName.TabIndex = 0;
            lblProductName.Text = "Nombre del Producto:";
            // 
            // lblBarCode
            // 
            lblBarCode.AutoSize = true;
            lblBarCode.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold, GraphicsUnit.Point);
            lblBarCode.Location = new Point(3, 21);
            lblBarCode.Name = "lblBarCode";
            lblBarCode.Size = new Size(108, 13);
            lblBarCode.TabIndex = 0;
            lblBarCode.Text = "Código de Barras:";
            // 
            // txtSearchProducts
            // 
            txtSearchProducts.AllowDecimal = false;
            txtSearchProducts.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSearchProducts.DecimalPlaces = 2;
            txtSearchProducts.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            txtSearchProducts.Location = new Point(152, 12);
            txtSearchProducts.MaxLength = 128;
            txtSearchProducts.Name = "txtSearchProducts";
            txtSearchProducts.NumbersOnly = false;
            txtSearchProducts.Size = new Size(705, 23);
            txtSearchProducts.SpecialChar = '*';
            txtSearchProducts.TabIndex = 1;
            txtSearchProducts.UseSpecialChar = false;
            txtSearchProducts.WaterMarkColors = Color.Gray;
            txtSearchProducts.WaterMarkText = "Ingrese el nombre o código del producto.";
            // 
            // frmPurchase
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(869, 450);
            Controls.Add(txtSearchProducts);
            Controls.Add(pnlProductos);
            Controls.Add(dgvProducts);
            Controls.Add(lblSearchProducts);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "frmPurchase";
            Text = "Ingresos a Almacén";
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            pnlProductos.ResumeLayout(false);
            pnlProductos.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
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
        private Label lblMeassurmentUnit;
        private ComboBox cboMeasurementUnit;
    }
}