namespace Demo
{
    partial class ProductCard
    {
        /// <summary> 
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.pRight = new System.Windows.Forms.Panel();
            this.tlpProductCard = new System.Windows.Forms.TableLayoutPanel();
            this.pictureBoxPhoto = new System.Windows.Forms.PictureBox();
            this.labelHeader = new System.Windows.Forms.Label();
            this.labelDesk = new System.Windows.Forms.Label();
            this.labelManufacturer = new System.Windows.Forms.Label();
            this.labelSupplier = new System.Windows.Forms.Label();
            this.labelPrice = new System.Windows.Forms.Label();
            this.labelCount = new System.Windows.Forms.Label();
            this.labelEd = new System.Windows.Forms.Label();
            this.labelHeaderValue = new System.Windows.Forms.Label();
            this.labelDeskValue = new System.Windows.Forms.Label();
            this.labelManufacturerValue = new System.Windows.Forms.Label();
            this.labelSupplierValue = new System.Windows.Forms.Label();
            this.labelPriceValue = new System.Windows.Forms.Label();
            this.labelEdValue = new System.Windows.Forms.Label();
            this.labelCountValue = new System.Windows.Forms.Label();
            this.labelDiscount = new System.Windows.Forms.Label();
            this.pRight.SuspendLayout();
            this.tlpProductCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxPhoto)).BeginInit();
            this.SuspendLayout();
            // 
            // pRight
            // 
            this.pRight.Controls.Add(this.labelDiscount);
            this.pRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.pRight.Location = new System.Drawing.Point(838, 0);
            this.pRight.Name = "pRight";
            this.pRight.Size = new System.Drawing.Size(200, 320);
            this.pRight.TabIndex = 0;
            // 
            // tlpProductCard
            // 
            this.tlpProductCard.ColumnCount = 2;
            this.tlpProductCard.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpProductCard.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpProductCard.Controls.Add(this.labelCountValue, 1, 6);
            this.tlpProductCard.Controls.Add(this.labelEdValue, 1, 5);
            this.tlpProductCard.Controls.Add(this.labelPriceValue, 1, 4);
            this.tlpProductCard.Controls.Add(this.labelSupplierValue, 1, 3);
            this.tlpProductCard.Controls.Add(this.labelManufacturerValue, 1, 2);
            this.tlpProductCard.Controls.Add(this.labelDeskValue, 1, 1);
            this.tlpProductCard.Controls.Add(this.labelHeaderValue, 1, 0);
            this.tlpProductCard.Controls.Add(this.labelManufacturer, 0, 2);
            this.tlpProductCard.Controls.Add(this.labelDesk, 0, 1);
            this.tlpProductCard.Controls.Add(this.labelHeader, 0, 0);
            this.tlpProductCard.Controls.Add(this.labelSupplier, 0, 3);
            this.tlpProductCard.Controls.Add(this.labelPrice, 0, 4);
            this.tlpProductCard.Controls.Add(this.labelEd, 0, 5);
            this.tlpProductCard.Controls.Add(this.labelCount, 0, 6);
            this.tlpProductCard.Location = new System.Drawing.Point(206, 3);
            this.tlpProductCard.Name = "tlpProductCard";
            this.tlpProductCard.RowCount = 7;
            this.tlpProductCard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 42.30769F));
            this.tlpProductCard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 57.69231F));
            this.tlpProductCard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 43F));
            this.tlpProductCard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 45F));
            this.tlpProductCard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 45F));
            this.tlpProductCard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.tlpProductCard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tlpProductCard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tlpProductCard.Size = new System.Drawing.Size(626, 314);
            this.tlpProductCard.TabIndex = 1;
            // 
            // pictureBoxPhoto
            // 
            this.pictureBoxPhoto.Dock = System.Windows.Forms.DockStyle.Left;
            this.pictureBoxPhoto.Location = new System.Drawing.Point(0, 0);
            this.pictureBoxPhoto.Name = "pictureBoxPhoto";
            this.pictureBoxPhoto.Size = new System.Drawing.Size(200, 320);
            this.pictureBoxPhoto.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxPhoto.TabIndex = 2;
            this.pictureBoxPhoto.TabStop = false;
            // 
            // labelHeader
            // 
            this.labelHeader.AutoSize = true;
            this.labelHeader.Font = new System.Drawing.Font("Times New Roman", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelHeader.Location = new System.Drawing.Point(3, 0);
            this.labelHeader.Name = "labelHeader";
            this.labelHeader.Size = new System.Drawing.Size(187, 13);
            this.labelHeader.TabIndex = 0;
            this.labelHeader.Text = "Категория | Наименование товара";
            // 
            // labelDesk
            // 
            this.labelDesk.AutoSize = true;
            this.labelDesk.Location = new System.Drawing.Point(3, 35);
            this.labelDesk.Name = "labelDesk";
            this.labelDesk.Size = new System.Drawing.Size(54, 14);
            this.labelDesk.TabIndex = 1;
            this.labelDesk.Text = "Описание";
            // 
            // labelManufacturer
            // 
            this.labelManufacturer.AutoSize = true;
            this.labelManufacturer.Location = new System.Drawing.Point(3, 82);
            this.labelManufacturer.Name = "labelManufacturer";
            this.labelManufacturer.Size = new System.Drawing.Size(79, 14);
            this.labelManufacturer.TabIndex = 2;
            this.labelManufacturer.Text = "Производитель";
            // 
            // labelSupplier
            // 
            this.labelSupplier.AutoSize = true;
            this.labelSupplier.Location = new System.Drawing.Point(3, 125);
            this.labelSupplier.Name = "labelSupplier";
            this.labelSupplier.Size = new System.Drawing.Size(60, 14);
            this.labelSupplier.TabIndex = 3;
            this.labelSupplier.Text = "Поставщик";
            // 
            // labelPrice
            // 
            this.labelPrice.AutoSize = true;
            this.labelPrice.Location = new System.Drawing.Point(3, 170);
            this.labelPrice.Name = "labelPrice";
            this.labelPrice.Size = new System.Drawing.Size(31, 14);
            this.labelPrice.TabIndex = 4;
            this.labelPrice.Text = "Цена";
            // 
            // labelCount
            // 
            this.labelCount.AutoSize = true;
            this.labelCount.Location = new System.Drawing.Point(3, 263);
            this.labelCount.Name = "labelCount";
            this.labelCount.Size = new System.Drawing.Size(62, 14);
            this.labelCount.TabIndex = 5;
            this.labelCount.Text = "Количество";
            // 
            // labelEd
            // 
            this.labelEd.AutoSize = true;
            this.labelEd.Location = new System.Drawing.Point(3, 215);
            this.labelEd.Name = "labelEd";
            this.labelEd.Size = new System.Drawing.Size(48, 14);
            this.labelEd.TabIndex = 6;
            this.labelEd.Text = "Единица";
            // 
            // labelHeaderValue
            // 
            this.labelHeaderValue.AutoSize = true;
            this.labelHeaderValue.Location = new System.Drawing.Point(316, 0);
            this.labelHeaderValue.Name = "labelHeaderValue";
            this.labelHeaderValue.Size = new System.Drawing.Size(170, 14);
            this.labelHeaderValue.TabIndex = 7;
            this.labelHeaderValue.Text = "Категория | Наименование товара";
            // 
            // labelDeskValue
            // 
            this.labelDeskValue.AutoSize = true;
            this.labelDeskValue.Location = new System.Drawing.Point(316, 35);
            this.labelDeskValue.Name = "labelDeskValue";
            this.labelDeskValue.Size = new System.Drawing.Size(170, 14);
            this.labelDeskValue.TabIndex = 8;
            this.labelDeskValue.Text = "Категория | Наименование товара";
            // 
            // labelManufacturerValue
            // 
            this.labelManufacturerValue.AutoSize = true;
            this.labelManufacturerValue.Location = new System.Drawing.Point(316, 82);
            this.labelManufacturerValue.Name = "labelManufacturerValue";
            this.labelManufacturerValue.Size = new System.Drawing.Size(170, 14);
            this.labelManufacturerValue.TabIndex = 9;
            this.labelManufacturerValue.Text = "Категория | Наименование товара";
            // 
            // labelSupplierValue
            // 
            this.labelSupplierValue.AutoSize = true;
            this.labelSupplierValue.Location = new System.Drawing.Point(316, 125);
            this.labelSupplierValue.Name = "labelSupplierValue";
            this.labelSupplierValue.Size = new System.Drawing.Size(170, 14);
            this.labelSupplierValue.TabIndex = 10;
            this.labelSupplierValue.Text = "Категория | Наименование товара";
            // 
            // labelPriceValue
            // 
            this.labelPriceValue.AutoSize = true;
            this.labelPriceValue.Location = new System.Drawing.Point(316, 170);
            this.labelPriceValue.Name = "labelPriceValue";
            this.labelPriceValue.Size = new System.Drawing.Size(170, 14);
            this.labelPriceValue.TabIndex = 11;
            this.labelPriceValue.Text = "Категория | Наименование товара";
            // 
            // labelEdValue
            // 
            this.labelEdValue.AutoSize = true;
            this.labelEdValue.Location = new System.Drawing.Point(316, 215);
            this.labelEdValue.Name = "labelEdValue";
            this.labelEdValue.Size = new System.Drawing.Size(170, 14);
            this.labelEdValue.TabIndex = 12;
            this.labelEdValue.Text = "Категория | Наименование товара";
            // 
            // labelCountValue
            // 
            this.labelCountValue.AutoSize = true;
            this.labelCountValue.Location = new System.Drawing.Point(316, 263);
            this.labelCountValue.Name = "labelCountValue";
            this.labelCountValue.Size = new System.Drawing.Size(170, 14);
            this.labelCountValue.TabIndex = 13;
            this.labelCountValue.Text = "Категория | Наименование товара";
            // 
            // labelDiscount
            // 
            this.labelDiscount.AutoSize = true;
            this.labelDiscount.Location = new System.Drawing.Point(14, 4);
            this.labelDiscount.Name = "labelDiscount";
            this.labelDiscount.Size = new System.Drawing.Size(110, 14);
            this.labelDiscount.TabIndex = 0;
            this.labelDiscount.Text = "Действующая скидка:";
            // 
            // ProductCard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pictureBoxPhoto);
            this.Controls.Add(this.tlpProductCard);
            this.Controls.Add(this.pRight);
            this.Font = new System.Drawing.Font("Times New Roman", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Name = "ProductCard";
            this.Size = new System.Drawing.Size(1038, 320);
            this.pRight.ResumeLayout(false);
            this.pRight.PerformLayout();
            this.tlpProductCard.ResumeLayout(false);
            this.tlpProductCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxPhoto)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.TableLayoutPanel tlpProductCard;
        private System.Windows.Forms.PictureBox pictureBoxPhoto;
        public System.Windows.Forms.Panel pRight;
        private System.Windows.Forms.Label labelHeader;
        private System.Windows.Forms.Label labelManufacturer;
        private System.Windows.Forms.Label labelDesk;
        private System.Windows.Forms.Label labelSupplier;
        private System.Windows.Forms.Label labelPrice;
        private System.Windows.Forms.Label labelEd;
        private System.Windows.Forms.Label labelCount;
        private System.Windows.Forms.Label labelCountValue;
        private System.Windows.Forms.Label labelEdValue;
        private System.Windows.Forms.Label labelPriceValue;
        private System.Windows.Forms.Label labelSupplierValue;
        private System.Windows.Forms.Label labelManufacturerValue;
        private System.Windows.Forms.Label labelDeskValue;
        private System.Windows.Forms.Label labelHeaderValue;
        private System.Windows.Forms.Label labelDiscount;
    }
}
