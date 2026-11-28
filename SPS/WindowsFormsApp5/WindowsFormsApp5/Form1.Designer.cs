namespace WindowsFormsApp5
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.bedDrop = new System.Windows.Forms.ComboBox();
            this.livingRoomDrop = new System.Windows.Forms.ComboBox();
            this.kitchenDrop = new System.Windows.Forms.ComboBox();
            this.antreDrop = new System.Windows.Forms.ComboBox();
            this.bathDrop = new System.Windows.Forms.ComboBox();
            this.wardrobeDrop = new System.Windows.Forms.ComboBox();
            this.selectBtn = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.panel5 = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.panel4);
            this.panel1.Controls.Add(this.panel3);
            this.panel1.Controls.Add(this.selectBtn);
            this.panel1.Controls.Add(this.wardrobeDrop);
            this.panel1.Controls.Add(this.bathDrop);
            this.panel1.Controls.Add(this.antreDrop);
            this.panel1.Controls.Add(this.kitchenDrop);
            this.panel1.Controls.Add(this.livingRoomDrop);
            this.panel1.Controls.Add(this.bedDrop);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(0, -1);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(250, 685);
            this.panel1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.label1.Location = new System.Drawing.Point(12, 10);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(80, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "Спалня";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.label2.Location = new System.Drawing.Point(12, 87);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(131, 25);
            this.label2.TabIndex = 1;
            this.label2.Text = "Всекидневна";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.label3.Location = new System.Drawing.Point(12, 164);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(65, 25);
            this.label3.TabIndex = 2;
            this.label3.Text = "Кухня";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.label4.Location = new System.Drawing.Point(12, 234);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(70, 25);
            this.label4.TabIndex = 3;
            this.label4.Text = "Антре";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.label5.Location = new System.Drawing.Point(12, 303);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(61, 25);
            this.label5.TabIndex = 4;
            this.label5.Text = "Баня ";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.label6.Location = new System.Drawing.Point(12, 375);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(99, 25);
            this.label6.TabIndex = 5;
            this.label6.Text = "Дрешник";
            // 
            // bedDrop
            // 
            this.bedDrop.FormattingEnabled = true;
            this.bedDrop.Items.AddRange(new object[] {
            "телевизор on",
            "телевизор off",
            "осветление нормален",
            "осветление димируем режим",
            "вентилатор 1",
            "вентилатор 2",
            "вентилатор 3"});
            this.bedDrop.Location = new System.Drawing.Point(17, 47);
            this.bedDrop.Name = "bedDrop";
            this.bedDrop.Size = new System.Drawing.Size(193, 24);
            this.bedDrop.TabIndex = 6;
            // 
            // livingRoomDrop
            // 
            this.livingRoomDrop.FormattingEnabled = true;
            this.livingRoomDrop.Items.AddRange(new object[] {
            "телевизор on",
            "телевизор off",
            "климатик on",
            "климатик off",
            "осветление нормален",
            "осветление димируем режим",
            "вентилатор 1",
            "вентилатор 2",
            "вентилатор 3"});
            this.livingRoomDrop.Location = new System.Drawing.Point(17, 125);
            this.livingRoomDrop.Name = "livingRoomDrop";
            this.livingRoomDrop.Size = new System.Drawing.Size(193, 24);
            this.livingRoomDrop.TabIndex = 7;
            // 
            // kitchenDrop
            // 
            this.kitchenDrop.FormattingEnabled = true;
            this.kitchenDrop.Items.AddRange(new object[] {
            "кафе машина on",
            "кафе машина off",
            "осветление нормален",
            "осветление димируем режим"});
            this.kitchenDrop.Location = new System.Drawing.Point(17, 201);
            this.kitchenDrop.Name = "kitchenDrop";
            this.kitchenDrop.Size = new System.Drawing.Size(193, 24);
            this.kitchenDrop.TabIndex = 8;
            // 
            // antreDrop
            // 
            this.antreDrop.FormattingEnabled = true;
            this.antreDrop.Items.AddRange(new object[] {
            "врата lock",
            "врата unlock",
            "осветление on",
            "осветление off"});
            this.antreDrop.Location = new System.Drawing.Point(17, 272);
            this.antreDrop.Name = "antreDrop";
            this.antreDrop.Size = new System.Drawing.Size(193, 24);
            this.antreDrop.TabIndex = 9;
            // 
            // bathDrop
            // 
            this.bathDrop.FormattingEnabled = true;
            this.bathDrop.Items.AddRange(new object[] {
            "бойлер on",
            "бойлер off",
            "осветление нормален",
            "осветление димируем режим"});
            this.bathDrop.Location = new System.Drawing.Point(17, 340);
            this.bathDrop.Name = "bathDrop";
            this.bathDrop.Size = new System.Drawing.Size(193, 24);
            this.bathDrop.TabIndex = 10;
            // 
            // wardrobeDrop
            // 
            this.wardrobeDrop.FormattingEnabled = true;
            this.wardrobeDrop.Items.AddRange(new object[] {
            "осветление on",
            "осветление off"});
            this.wardrobeDrop.Location = new System.Drawing.Point(17, 412);
            this.wardrobeDrop.Name = "wardrobeDrop";
            this.wardrobeDrop.Size = new System.Drawing.Size(193, 24);
            this.wardrobeDrop.TabIndex = 11;
            // 
            // selectBtn
            // 
            this.selectBtn.Location = new System.Drawing.Point(50, 600);
            this.selectBtn.Name = "selectBtn";
            this.selectBtn.Size = new System.Drawing.Size(151, 47);
            this.selectBtn.TabIndex = 0;
            this.selectBtn.Text = "ИЗБЕРИ";
            this.selectBtn.UseVisualStyleBackColor = true;
            this.selectBtn.Click += new System.EventHandler(this.selectBtn_Click);
            // 
            // panel2
            // 
            this.panel2.Location = new System.Drawing.Point(250, -1);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1071, 112);
            this.panel2.TabIndex = 1;
            // 
            // panel3
            // 
            this.panel3.Location = new System.Drawing.Point(250, 111);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(1071, 574);
            this.panel3.TabIndex = 2;
            // 
            // panel4
            // 
            this.panel4.Location = new System.Drawing.Point(250, 111);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(1071, 574);
            this.panel4.TabIndex = 2;
            // 
            // panel5
            // 
            this.panel5.Location = new System.Drawing.Point(256, 117);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(1053, 554);
            this.panel5.TabIndex = 2;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1321, 683);
            this.Controls.Add(this.panel5);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox wardrobeDrop;
        private System.Windows.Forms.ComboBox bathDrop;
        private System.Windows.Forms.ComboBox antreDrop;
        private System.Windows.Forms.ComboBox kitchenDrop;
        private System.Windows.Forms.ComboBox livingRoomDrop;
        private System.Windows.Forms.ComboBox bedDrop;
        private System.Windows.Forms.Button selectBtn;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel5;
    }
}

