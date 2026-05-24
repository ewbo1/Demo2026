namespace Demo
{
    partial class Tovar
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Tovar));
            this.flpProduct = new System.Windows.Forms.FlowLayoutPanel();
            this.pTop = new System.Windows.Forms.Panel();
            this.pTools = new System.Windows.Forms.Panel();
            this.labelTittle = new System.Windows.Forms.Label();
            this.labelUser = new System.Windows.Forms.Label();
            this.buttonLogOut = new System.Windows.Forms.Button();
            this.labelSearch = new System.Windows.Forms.Label();
            this.labelSupplier = new System.Windows.Forms.Label();
            this.labelOstatok = new System.Windows.Forms.Label();
            this.textBoxSearch = new System.Windows.Forms.TextBox();
            this.comboBoxOstatok = new System.Windows.Forms.ComboBox();
            this.comboBoxlSupplier = new System.Windows.Forms.ComboBox();
            this.pTop.SuspendLayout();
            this.pTools.SuspendLayout();
            this.SuspendLayout();
            // 
            // flpProduct
            // 
            this.flpProduct.AutoScroll = true;
            this.flpProduct.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.flpProduct.Location = new System.Drawing.Point(0, 100);
            this.flpProduct.Name = "flpProduct";
            this.flpProduct.Size = new System.Drawing.Size(1038, 595);
            this.flpProduct.TabIndex = 0;
            // 
            // pTop
            // 
            this.pTop.Controls.Add(this.buttonLogOut);
            this.pTop.Controls.Add(this.labelUser);
            this.pTop.Controls.Add(this.labelTittle);
            this.pTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pTop.Location = new System.Drawing.Point(0, 0);
            this.pTop.Name = "pTop";
            this.pTop.Size = new System.Drawing.Size(1038, 47);
            this.pTop.TabIndex = 1;
            // 
            // pTools
            // 
            this.pTools.Controls.Add(this.comboBoxlSupplier);
            this.pTools.Controls.Add(this.comboBoxOstatok);
            this.pTools.Controls.Add(this.textBoxSearch);
            this.pTools.Controls.Add(this.labelOstatok);
            this.pTools.Controls.Add(this.labelSupplier);
            this.pTools.Controls.Add(this.labelSearch);
            this.pTools.Dock = System.Windows.Forms.DockStyle.Top;
            this.pTools.Location = new System.Drawing.Point(0, 47);
            this.pTools.Name = "pTools";
            this.pTools.Size = new System.Drawing.Size(1038, 47);
            this.pTools.TabIndex = 2;
            // 
            // labelTittle
            // 
            this.labelTittle.AutoSize = true;
            this.labelTittle.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelTittle.Location = new System.Drawing.Point(4, 13);
            this.labelTittle.Name = "labelTittle";
            this.labelTittle.Size = new System.Drawing.Size(140, 21);
            this.labelTittle.TabIndex = 0;
            this.labelTittle.Text = "Список товаров";
            // 
            // labelUser
            // 
            this.labelUser.AutoSize = true;
            this.labelUser.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelUser.Location = new System.Drawing.Point(594, 15);
            this.labelUser.Name = "labelUser";
            this.labelUser.Size = new System.Drawing.Size(104, 19);
            this.labelUser.TabIndex = 1;
            this.labelUser.Text = "Пользователь:";
            // 
            // buttonLogOut
            // 
            this.buttonLogOut.BackColor = System.Drawing.Color.MediumSpringGreen;
            this.buttonLogOut.Location = new System.Drawing.Point(951, 14);
            this.buttonLogOut.Name = "buttonLogOut";
            this.buttonLogOut.Size = new System.Drawing.Size(75, 23);
            this.buttonLogOut.TabIndex = 2;
            this.buttonLogOut.Text = "Выход";
            this.buttonLogOut.UseVisualStyleBackColor = false;
            this.buttonLogOut.Click += new System.EventHandler(this.buttonLogOut_Click);
            // 
            // labelSearch
            // 
            this.labelSearch.AutoSize = true;
            this.labelSearch.Font = new System.Drawing.Font("Times New Roman", 11.75F);
            this.labelSearch.Location = new System.Drawing.Point(4, 14);
            this.labelSearch.Name = "labelSearch";
            this.labelSearch.Size = new System.Drawing.Size(51, 19);
            this.labelSearch.TabIndex = 3;
            this.labelSearch.Text = "Поиск";
            // 
            // labelSupplier
            // 
            this.labelSupplier.AutoSize = true;
            this.labelSupplier.Font = new System.Drawing.Font("Times New Roman", 11.75F);
            this.labelSupplier.Location = new System.Drawing.Point(271, 14);
            this.labelSupplier.Name = "labelSupplier";
            this.labelSupplier.Size = new System.Drawing.Size(84, 19);
            this.labelSupplier.TabIndex = 4;
            this.labelSupplier.Text = "Поставщик";
            // 
            // labelOstatok
            // 
            this.labelOstatok.AutoSize = true;
            this.labelOstatok.Font = new System.Drawing.Font("Times New Roman", 11.75F);
            this.labelOstatok.Location = new System.Drawing.Point(555, 14);
            this.labelOstatok.Name = "labelOstatok";
            this.labelOstatok.Size = new System.Drawing.Size(64, 19);
            this.labelOstatok.TabIndex = 5;
            this.labelOstatok.Text = "Остаток";
            // 
            // textBoxSearch
            // 
            this.textBoxSearch.Location = new System.Drawing.Point(77, 11);
            this.textBoxSearch.Name = "textBoxSearch";
            this.textBoxSearch.Size = new System.Drawing.Size(188, 22);
            this.textBoxSearch.TabIndex = 6;
            // 
            // comboBoxOstatok
            // 
            this.comboBoxOstatok.FormattingEnabled = true;
            this.comboBoxOstatok.Location = new System.Drawing.Point(625, 10);
            this.comboBoxOstatok.Name = "comboBoxOstatok";
            this.comboBoxOstatok.Size = new System.Drawing.Size(188, 23);
            this.comboBoxOstatok.TabIndex = 7;
            // 
            // comboBoxlSupplier
            // 
            this.comboBoxlSupplier.FormattingEnabled = true;
            this.comboBoxlSupplier.Location = new System.Drawing.Point(361, 10);
            this.comboBoxlSupplier.Name = "comboBoxlSupplier";
            this.comboBoxlSupplier.Size = new System.Drawing.Size(188, 23);
            this.comboBoxlSupplier.TabIndex = 8;
            // 
            // Tovar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1038, 695);
            this.Controls.Add(this.pTools);
            this.Controls.Add(this.pTop);
            this.Controls.Add(this.flpProduct);
            this.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Name = "Tovar";
            this.Text = "Список товаров";
            this.Load += new System.EventHandler(this.Tovar_Load);
            this.pTop.ResumeLayout(false);
            this.pTop.PerformLayout();
            this.pTools.ResumeLayout(false);
            this.pTools.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel flpProduct;
        private System.Windows.Forms.Panel pTop;
        private System.Windows.Forms.Panel pTools;
        private System.Windows.Forms.Label labelUser;
        private System.Windows.Forms.Label labelTittle;
        private System.Windows.Forms.Button buttonLogOut;
        private System.Windows.Forms.ComboBox comboBoxlSupplier;
        private System.Windows.Forms.ComboBox comboBoxOstatok;
        private System.Windows.Forms.TextBox textBoxSearch;
        private System.Windows.Forms.Label labelOstatok;
        private System.Windows.Forms.Label labelSupplier;
        private System.Windows.Forms.Label labelSearch;
    }
}