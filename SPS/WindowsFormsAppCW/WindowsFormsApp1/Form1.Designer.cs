namespace WindowsFormsApp1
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
            this.button1 = new System.Windows.Forms.Button();
            this.it_hire_btn = new System.Windows.Forms.Button();
            this.ac_fire_btn = new System.Windows.Forms.Button();
            this.it_fire_btn = new System.Windows.Forms.Button();
            this.label_accountant = new System.Windows.Forms.Label();
            this.label_IT = new System.Windows.Forms.Label();
            this.ac_salary_btn = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.richTextBox = new System.Windows.Forms.RichTextBox();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.button1.Location = new System.Drawing.Point(366, 62);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(150, 57);
            this.button1.TabIndex = 0;
            this.button1.Text = "Hire";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // it_hire_btn
            // 
            this.it_hire_btn.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.it_hire_btn.Location = new System.Drawing.Point(597, 62);
            this.it_hire_btn.Name = "it_hire_btn";
            this.it_hire_btn.Size = new System.Drawing.Size(150, 57);
            this.it_hire_btn.TabIndex = 1;
            this.it_hire_btn.Text = "Hire";
            this.it_hire_btn.UseVisualStyleBackColor = true;
            this.it_hire_btn.Click += new System.EventHandler(this.it_hire_btn_Click);
            // 
            // ac_fire_btn
            // 
            this.ac_fire_btn.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.ac_fire_btn.Location = new System.Drawing.Point(366, 153);
            this.ac_fire_btn.Name = "ac_fire_btn";
            this.ac_fire_btn.Size = new System.Drawing.Size(150, 57);
            this.ac_fire_btn.TabIndex = 2;
            this.ac_fire_btn.Text = "Fire";
            this.ac_fire_btn.UseVisualStyleBackColor = true;
            this.ac_fire_btn.Click += new System.EventHandler(this.ac_fire_btn_Click);
            // 
            // it_fire_btn
            // 
            this.it_fire_btn.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.it_fire_btn.Location = new System.Drawing.Point(597, 153);
            this.it_fire_btn.Name = "it_fire_btn";
            this.it_fire_btn.Size = new System.Drawing.Size(150, 57);
            this.it_fire_btn.TabIndex = 3;
            this.it_fire_btn.Text = "Fire";
            this.it_fire_btn.UseVisualStyleBackColor = true;
            this.it_fire_btn.Click += new System.EventHandler(this.it_fire_btn_Click);
            // 
            // label_accountant
            // 
            this.label_accountant.AutoSize = true;
            this.label_accountant.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.label_accountant.Location = new System.Drawing.Point(386, 22);
            this.label_accountant.Name = "label_accountant";
            this.label_accountant.Size = new System.Drawing.Size(111, 25);
            this.label_accountant.TabIndex = 4;
            this.label_accountant.Text = "Accountant";
            // 
            // label_IT
            // 
            this.label_IT.AutoSize = true;
            this.label_IT.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.label_IT.Location = new System.Drawing.Point(657, 22);
            this.label_IT.Name = "label_IT";
            this.label_IT.Size = new System.Drawing.Size(30, 25);
            this.label_IT.TabIndex = 5;
            this.label_IT.Text = "IT";
            // 
            // ac_salary_btn
            // 
            this.ac_salary_btn.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.ac_salary_btn.Location = new System.Drawing.Point(366, 245);
            this.ac_salary_btn.Name = "ac_salary_btn";
            this.ac_salary_btn.Size = new System.Drawing.Size(150, 57);
            this.ac_salary_btn.TabIndex = 6;
            this.ac_salary_btn.Text = "Salary";
            this.ac_salary_btn.UseVisualStyleBackColor = true;
            this.ac_salary_btn.Click += new System.EventHandler(this.ac_salary_btn_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(482, 671);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(159, 23);
            this.button2.TabIndex = 7;
            this.button2.Text = "check employees";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // richTextBox
            // 
            this.richTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.richTextBox.Location = new System.Drawing.Point(208, 362);
            this.richTextBox.Name = "richTextBox";
            this.richTextBox.ReadOnly = true;
            this.richTextBox.Size = new System.Drawing.Size(729, 253);
            this.richTextBox.TabIndex = 8;
            this.richTextBox.Text = "";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1120, 725);
            this.Controls.Add(this.richTextBox);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.ac_salary_btn);
            this.Controls.Add(this.label_IT);
            this.Controls.Add(this.label_accountant);
            this.Controls.Add(this.it_fire_btn);
            this.Controls.Add(this.ac_fire_btn);
            this.Controls.Add(this.it_hire_btn);
            this.Controls.Add(this.button1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button it_hire_btn;
        private System.Windows.Forms.Button ac_fire_btn;
        private System.Windows.Forms.Button it_fire_btn;
        private System.Windows.Forms.Label label_accountant;
        private System.Windows.Forms.Label label_IT;
        private System.Windows.Forms.Button ac_salary_btn;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.RichTextBox richTextBox;
    }
}

