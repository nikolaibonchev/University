namespace WindowsFormsApp1
{
    partial class PaySalary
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
            this.label1 = new System.Windows.Forms.Label();
            this.type_pId = new System.Windows.Forms.TextBox();
            this.type_eId = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.tranferBtn = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.label1.Location = new System.Drawing.Point(43, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(128, 31);
            this.label1.TabIndex = 0;
            this.label1.Text = "PersonID";
            // 
            // type_pId
            // 
            this.type_pId.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.type_pId.Location = new System.Drawing.Point(211, 30);
            this.type_pId.Name = "type_pId";
            this.type_pId.Size = new System.Drawing.Size(129, 30);
            this.type_pId.TabIndex = 1;
            // 
            // type_eId
            // 
            this.type_eId.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.type_eId.Location = new System.Drawing.Point(211, 82);
            this.type_eId.Name = "type_eId";
            this.type_eId.Size = new System.Drawing.Size(129, 30);
            this.type_eId.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.label2.Location = new System.Drawing.Point(43, 82);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(162, 31);
            this.label2.TabIndex = 2;
            this.label2.Text = "EmployeeID";
            // 
            // tranferBtn
            // 
            this.tranferBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.tranferBtn.Location = new System.Drawing.Point(107, 136);
            this.tranferBtn.Name = "tranferBtn";
            this.tranferBtn.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.tranferBtn.Size = new System.Drawing.Size(163, 45);
            this.tranferBtn.TabIndex = 4;
            this.tranferBtn.Text = "Transfer salary";
            this.tranferBtn.UseVisualStyleBackColor = true;
            this.tranferBtn.Click += new System.EventHandler(this.tranferBtn_Click);
            // 
            // PaySalary
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(371, 204);
            this.Controls.Add(this.tranferBtn);
            this.Controls.Add(this.type_eId);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.type_pId);
            this.Controls.Add(this.label1);
            this.Name = "PaySalary";
            this.Text = "PaySalary";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox type_pId;
        private System.Windows.Forms.TextBox type_eId;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button tranferBtn;
    }
}