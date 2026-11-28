namespace WindowsFormsApp4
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
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.products = new System.Windows.Forms.TabPage();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.numericUpDown1 = new System.Windows.Forms.NumericUpDown();
            this.measure = new System.Windows.Forms.ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.productsList = new System.Windows.Forms.CheckedListBox();
            this.label1 = new System.Windows.Forms.Label();
            this.category = new System.Windows.Forms.ComboBox();
            this.deliveries = new System.Windows.Forms.TabPage();
            this.cancelBtn = new System.Windows.Forms.Button();
            this.sendBtn = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.radioButton2 = new System.Windows.Forms.RadioButton();
            this.cashPay = new System.Windows.Forms.RadioButton();
            this.officeBox = new System.Windows.Forms.ComboBox();
            this.label14 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.Град = new System.Windows.Forms.Label();
            this.Област = new System.Windows.Forms.Label();
            this.Държава = new System.Windows.Forms.Label();
            this.numberInput = new System.Windows.Forms.TextBox();
            this.cityInput = new System.Windows.Forms.TextBox();
            this.regionInput = new System.Windows.Forms.TextBox();
            this.countryInput = new System.Windows.Forms.TextBox();
            this.couriers = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.address = new System.Windows.Forms.RadioButton();
            this.office = new System.Windows.Forms.RadioButton();
            this.orders = new System.Windows.Forms.TabPage();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Продукт = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Мярка = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Количество = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ЕдиничнаЦена = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.КрайнаЦена = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Метод_Доставка = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Доставчик = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Метод_Плащане = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabControl1.SuspendLayout();
            this.products.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).BeginInit();
            this.deliveries.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.orders.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.products);
            this.tabControl1.Controls.Add(this.deliveries);
            this.tabControl1.Controls.Add(this.orders);
            this.tabControl1.Location = new System.Drawing.Point(3, -3);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1182, 607);
            this.tabControl1.TabIndex = 0;
            // 
            // products
            // 
            this.products.Controls.Add(this.textBox2);
            this.products.Controls.Add(this.textBox1);
            this.products.Controls.Add(this.numericUpDown1);
            this.products.Controls.Add(this.measure);
            this.products.Controls.Add(this.label8);
            this.products.Controls.Add(this.label7);
            this.products.Controls.Add(this.label6);
            this.products.Controls.Add(this.label5);
            this.products.Controls.Add(this.label4);
            this.products.Controls.Add(this.label3);
            this.products.Controls.Add(this.label2);
            this.products.Controls.Add(this.productsList);
            this.products.Controls.Add(this.label1);
            this.products.Controls.Add(this.category);
            this.products.Location = new System.Drawing.Point(4, 25);
            this.products.Name = "products";
            this.products.Padding = new System.Windows.Forms.Padding(3);
            this.products.Size = new System.Drawing.Size(1174, 578);
            this.products.TabIndex = 0;
            this.products.Text = "Продукти";
            this.products.UseVisualStyleBackColor = true;
            this.products.Click += new System.EventHandler(this.products_Click);
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(654, 153);
            this.textBox2.Name = "textBox2";
            this.textBox2.ReadOnly = true;
            this.textBox2.Size = new System.Drawing.Size(100, 22);
            this.textBox2.TabIndex = 13;
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(654, 96);
            this.textBox1.Name = "textBox1";
            this.textBox1.ReadOnly = true;
            this.textBox1.Size = new System.Drawing.Size(100, 22);
            this.textBox1.TabIndex = 12;
            // 
            // numericUpDown1
            // 
            this.numericUpDown1.Location = new System.Drawing.Point(738, 40);
            this.numericUpDown1.Name = "numericUpDown1";
            this.numericUpDown1.Size = new System.Drawing.Size(120, 22);
            this.numericUpDown1.TabIndex = 11;
            // 
            // measure
            // 
            this.measure.FormattingEnabled = true;
            this.measure.Items.AddRange(new object[] {
            "Килограм",
            "Грам"});
            this.measure.Location = new System.Drawing.Point(542, 39);
            this.measure.Name = "measure";
            this.measure.Size = new System.Drawing.Size(121, 24);
            this.measure.TabIndex = 10;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(760, 156);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(23, 16);
            this.label8.TabIndex = 9;
            this.label8.Text = "лв";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(760, 96);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(23, 16);
            this.label7.TabIndex = 8;
            this.label7.Text = "лв";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(539, 156);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(90, 16);
            this.label6.TabIndex = 7;
            this.label6.Text = "Крайна цена";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(539, 99);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(109, 16);
            this.label5.TabIndex = 6;
            this.label5.Text = "Единична цена";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(735, 17);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(85, 16);
            this.label4.TabIndex = 5;
            this.label4.Text = "Количество";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(539, 17);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(48, 16);
            this.label3.TabIndex = 4;
            this.label3.Text = "Мярка";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(265, 17);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(71, 16);
            this.label2.TabIndex = 3;
            this.label2.Text = "Продукти";
            // 
            // productsList
            // 
            this.productsList.FormattingEnabled = true;
            this.productsList.Location = new System.Drawing.Point(265, 39);
            this.productsList.Name = "productsList";
            this.productsList.Size = new System.Drawing.Size(173, 157);
            this.productsList.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(24, 17);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(75, 16);
            this.label1.TabIndex = 1;
            this.label1.Text = "Категория";
            // 
            // category
            // 
            this.category.FormattingEnabled = true;
            this.category.Items.AddRange(new object[] {
            "Плодове",
            "Зеленчуци"});
            this.category.Location = new System.Drawing.Point(24, 39);
            this.category.Name = "category";
            this.category.Size = new System.Drawing.Size(121, 24);
            this.category.TabIndex = 0;
            this.category.SelectedIndexChanged += new System.EventHandler(this.category_SelectedIndexChanged);
            // 
            // deliveries
            // 
            this.deliveries.Controls.Add(this.cancelBtn);
            this.deliveries.Controls.Add(this.sendBtn);
            this.deliveries.Controls.Add(this.groupBox2);
            this.deliveries.Controls.Add(this.officeBox);
            this.deliveries.Controls.Add(this.label14);
            this.deliveries.Controls.Add(this.label13);
            this.deliveries.Controls.Add(this.Град);
            this.deliveries.Controls.Add(this.Област);
            this.deliveries.Controls.Add(this.Държава);
            this.deliveries.Controls.Add(this.numberInput);
            this.deliveries.Controls.Add(this.cityInput);
            this.deliveries.Controls.Add(this.regionInput);
            this.deliveries.Controls.Add(this.countryInput);
            this.deliveries.Controls.Add(this.couriers);
            this.deliveries.Controls.Add(this.label9);
            this.deliveries.Controls.Add(this.groupBox1);
            this.deliveries.Location = new System.Drawing.Point(4, 25);
            this.deliveries.Name = "deliveries";
            this.deliveries.Padding = new System.Windows.Forms.Padding(3);
            this.deliveries.Size = new System.Drawing.Size(1174, 578);
            this.deliveries.TabIndex = 1;
            this.deliveries.Text = "Доставки";
            this.deliveries.UseVisualStyleBackColor = true;
            // 
            // cancelBtn
            // 
            this.cancelBtn.Location = new System.Drawing.Point(591, 470);
            this.cancelBtn.Name = "cancelBtn";
            this.cancelBtn.Size = new System.Drawing.Size(262, 55);
            this.cancelBtn.TabIndex = 15;
            this.cancelBtn.Text = "Откажи заявка";
            this.cancelBtn.UseVisualStyleBackColor = true;
            // 
            // sendBtn
            // 
            this.sendBtn.Location = new System.Drawing.Point(323, 470);
            this.sendBtn.Name = "sendBtn";
            this.sendBtn.Size = new System.Drawing.Size(262, 55);
            this.sendBtn.TabIndex = 14;
            this.sendBtn.Text = "Изпрати заявка";
            this.sendBtn.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.radioButton2);
            this.groupBox2.Controls.Add(this.cashPay);
            this.groupBox2.Location = new System.Drawing.Point(23, 208);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(333, 72);
            this.groupBox2.TabIndex = 13;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "groupBox2";
            // 
            // radioButton2
            // 
            this.radioButton2.AutoSize = true;
            this.radioButton2.Location = new System.Drawing.Point(199, 35);
            this.radioButton2.Name = "radioButton2";
            this.radioButton2.Size = new System.Drawing.Size(78, 20);
            this.radioButton2.TabIndex = 1;
            this.radioButton2.Text = "С карта";
            this.radioButton2.UseVisualStyleBackColor = true;
            // 
            // cashPay
            // 
            this.cashPay.AutoCheck = false;
            this.cashPay.AutoSize = true;
            this.cashPay.Location = new System.Drawing.Point(22, 35);
            this.cashPay.Name = "cashPay";
            this.cashPay.Size = new System.Drawing.Size(138, 20);
            this.cashPay.TabIndex = 0;
            this.cashPay.Text = "Наложен платеж";
            this.cashPay.UseVisualStyleBackColor = true;
            // 
            // officeBox
            // 
            this.officeBox.FormattingEnabled = true;
            this.officeBox.Items.AddRange(new object[] {
            "Каменица",
            "Смиренски",
            "Кичук-Париж"});
            this.officeBox.Location = new System.Drawing.Point(631, 149);
            this.officeBox.Name = "officeBox";
            this.officeBox.Size = new System.Drawing.Size(321, 24);
            this.officeBox.TabIndex = 12;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(628, 130);
            this.label14.Name = "label14";
            this.label14.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.label14.Size = new System.Drawing.Size(43, 16);
            this.label14.TabIndex = 11;
            this.label14.Text = "Офис";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(555, 129);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(50, 16);
            this.label13.TabIndex = 10;
            this.label13.Text = "Номер";
            // 
            // Град
            // 
            this.Град.AutoSize = true;
            this.Град.Location = new System.Drawing.Point(374, 129);
            this.Град.Name = "Град";
            this.Град.Size = new System.Drawing.Size(75, 16);
            this.Град.TabIndex = 9;
            this.Град.Text = "Град/Село";
            // 
            // Област
            // 
            this.Област.AutoSize = true;
            this.Област.Location = new System.Drawing.Point(200, 129);
            this.Област.Name = "Област";
            this.Област.Size = new System.Drawing.Size(55, 16);
            this.Област.TabIndex = 8;
            this.Област.Text = "Област";
            // 
            // Държава
            // 
            this.Държава.AutoSize = true;
            this.Държава.Location = new System.Drawing.Point(23, 129);
            this.Държава.Name = "Държава";
            this.Държава.Size = new System.Drawing.Size(66, 16);
            this.Държава.TabIndex = 7;
            this.Държава.Text = "Държава";
            // 
            // numberInput
            // 
            this.numberInput.Location = new System.Drawing.Point(555, 151);
            this.numberInput.Name = "numberInput";
            this.numberInput.Size = new System.Drawing.Size(48, 22);
            this.numberInput.TabIndex = 6;
            // 
            // cityInput
            // 
            this.cityInput.Location = new System.Drawing.Point(374, 151);
            this.cityInput.Name = "cityInput";
            this.cityInput.Size = new System.Drawing.Size(156, 22);
            this.cityInput.TabIndex = 5;
            // 
            // regionInput
            // 
            this.regionInput.Location = new System.Drawing.Point(200, 151);
            this.regionInput.Name = "regionInput";
            this.regionInput.Size = new System.Drawing.Size(156, 22);
            this.regionInput.TabIndex = 4;
            // 
            // countryInput
            // 
            this.countryInput.Location = new System.Drawing.Point(23, 151);
            this.countryInput.Name = "countryInput";
            this.countryInput.Size = new System.Drawing.Size(156, 22);
            this.countryInput.TabIndex = 3;
            // 
            // couriers
            // 
            this.couriers.FormattingEnabled = true;
            this.couriers.Items.AddRange(new object[] {
            "Speedy",
            "Ekont",
            "Pigeon"});
            this.couriers.Location = new System.Drawing.Point(360, 41);
            this.couriers.Name = "couriers";
            this.couriers.Size = new System.Drawing.Size(121, 24);
            this.couriers.TabIndex = 2;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(357, 21);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(55, 16);
            this.label9.TabIndex = 1;
            this.label9.Text = "Куриер";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.address);
            this.groupBox1.Controls.Add(this.office);
            this.groupBox1.Location = new System.Drawing.Point(23, 21);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(277, 82);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Метод на доставка";
            // 
            // address
            // 
            this.address.AutoSize = true;
            this.address.Location = new System.Drawing.Point(131, 40);
            this.address.Name = "address";
            this.address.Size = new System.Drawing.Size(129, 20);
            this.address.TabIndex = 1;
            this.address.TabStop = true;
            this.address.Text = "до личен адрес";
            this.address.UseVisualStyleBackColor = true;
            // 
            // office
            // 
            this.office.AutoSize = true;
            this.office.Location = new System.Drawing.Point(22, 40);
            this.office.Name = "office";
            this.office.Size = new System.Drawing.Size(81, 20);
            this.office.TabIndex = 0;
            this.office.TabStop = true;
            this.office.Text = "до офис";
            this.office.UseVisualStyleBackColor = true;
            // 
            // orders
            // 
            this.orders.Controls.Add(this.dataGridView1);
            this.orders.Location = new System.Drawing.Point(4, 25);
            this.orders.Name = "orders";
            this.orders.Size = new System.Drawing.Size(1174, 578);
            this.orders.TabIndex = 2;
            this.orders.Text = "Поръчки";
            this.orders.UseVisualStyleBackColor = true;
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ID,
            this.Продукт,
            this.Мярка,
            this.Количество,
            this.ЕдиничнаЦена,
            this.КрайнаЦена,
            this.Метод_Доставка,
            this.Доставчик,
            this.Метод_Плащане});
            this.dataGridView1.Location = new System.Drawing.Point(-1, 0);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(1179, 578);
            this.dataGridView1.TabIndex = 0;
            // 
            // ID
            // 
            this.ID.HeaderText = "ID";
            this.ID.MinimumWidth = 6;
            this.ID.Name = "ID";
            this.ID.Width = 125;
            // 
            // Продукт
            // 
            this.Продукт.HeaderText = "Продукт";
            this.Продукт.MinimumWidth = 6;
            this.Продукт.Name = "Продукт";
            this.Продукт.Width = 125;
            // 
            // Мярка
            // 
            this.Мярка.HeaderText = "Мярка";
            this.Мярка.MinimumWidth = 6;
            this.Мярка.Name = "Мярка";
            this.Мярка.Width = 125;
            // 
            // Количество
            // 
            this.Количество.HeaderText = "Количество";
            this.Количество.MinimumWidth = 6;
            this.Количество.Name = "Количество";
            this.Количество.Width = 125;
            // 
            // ЕдиничнаЦена
            // 
            this.ЕдиничнаЦена.HeaderText = "ЕдиничнаЦена";
            this.ЕдиничнаЦена.MinimumWidth = 6;
            this.ЕдиничнаЦена.Name = "ЕдиничнаЦена";
            this.ЕдиничнаЦена.Width = 125;
            // 
            // КрайнаЦена
            // 
            this.КрайнаЦена.HeaderText = "КрайнаЦена";
            this.КрайнаЦена.MinimumWidth = 6;
            this.КрайнаЦена.Name = "КрайнаЦена";
            this.КрайнаЦена.Width = 125;
            // 
            // Метод_Доставка
            // 
            this.Метод_Доставка.HeaderText = "Метод_Доставка";
            this.Метод_Доставка.MinimumWidth = 6;
            this.Метод_Доставка.Name = "Метод_Доставка";
            this.Метод_Доставка.Width = 125;
            // 
            // Доставчик
            // 
            this.Доставчик.HeaderText = "Доставчик";
            this.Доставчик.MinimumWidth = 6;
            this.Доставчик.Name = "Доставчик";
            this.Доставчик.Width = 125;
            // 
            // Метод_Плащане
            // 
            this.Метод_Плащане.HeaderText = "Метод_Плащане";
            this.Метод_Плащане.MinimumWidth = 6;
            this.Метод_Плащане.Name = "Метод_Плащане";
            this.Метод_Плащане.Width = 125;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1184, 605);
            this.Controls.Add(this.tabControl1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.tabControl1.ResumeLayout(false);
            this.products.ResumeLayout(false);
            this.products.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).EndInit();
            this.deliveries.ResumeLayout(false);
            this.deliveries.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.orders.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage products;
        private System.Windows.Forms.TabPage orders;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.CheckedListBox productsList;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox category;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown numericUpDown1;
        private System.Windows.Forms.ComboBox measure;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TabPage deliveries;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ComboBox couriers;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.RadioButton address;
        private System.Windows.Forms.RadioButton office;
        private System.Windows.Forms.ComboBox officeBox;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label Град;
        private System.Windows.Forms.Label Област;
        private System.Windows.Forms.Label Държава;
        private System.Windows.Forms.TextBox numberInput;
        private System.Windows.Forms.TextBox cityInput;
        private System.Windows.Forms.TextBox regionInput;
        private System.Windows.Forms.TextBox countryInput;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.RadioButton radioButton2;
        private System.Windows.Forms.RadioButton cashPay;
        private System.Windows.Forms.Button cancelBtn;
        private System.Windows.Forms.Button sendBtn;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Продукт;
        private System.Windows.Forms.DataGridViewTextBoxColumn Мярка;
        private System.Windows.Forms.DataGridViewTextBoxColumn Количество;
        private System.Windows.Forms.DataGridViewTextBoxColumn ЕдиничнаЦена;
        private System.Windows.Forms.DataGridViewTextBoxColumn КрайнаЦена;
        private System.Windows.Forms.DataGridViewTextBoxColumn Метод_Доставка;
        private System.Windows.Forms.DataGridViewTextBoxColumn Доставчик;
        private System.Windows.Forms.DataGridViewTextBoxColumn Метод_Плащане;
    }
}

