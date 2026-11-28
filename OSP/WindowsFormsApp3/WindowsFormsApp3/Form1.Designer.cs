namespace WindowsFormsApp3
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.btnShowData = new System.Windows.Forms.Button();
            this.lblData1 = new System.Windows.Forms.Label();
            this.lblData2 = new System.Windows.Forms.Label();
            this.lblData3 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.rbDay1Grow = new System.Windows.Forms.RadioButton();
            this.rbDay1Same = new System.Windows.Forms.RadioButton();
            this.rbDay1Falls = new System.Windows.Forms.RadioButton();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.rbDay2Grow = new System.Windows.Forms.RadioButton();
            this.rbDay2Same = new System.Windows.Forms.RadioButton();
            this.rbDay2Falls = new System.Windows.Forms.RadioButton();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.rbDay3Grow = new System.Windows.Forms.RadioButton();
            this.rbDay3Same = new System.Windows.Forms.RadioButton();
            this.rbDay3Falls = new System.Windows.Forms.RadioButton();
            this.btnCalculateProbability = new System.Windows.Forms.Button();
            this.lblProbabilityShow = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnShowData
            // 
            this.btnShowData.Location = new System.Drawing.Point(30, 30);
            this.btnShowData.Name = "btnShowData";
            this.btnShowData.Size = new System.Drawing.Size(100, 30);
            this.btnShowData.TabIndex = 0;
            this.btnShowData.Text = "Show prob";
            this.btnShowData.UseVisualStyleBackColor = true;
            this.btnShowData.Click += new System.EventHandler(this.btnShowData_Click);
            // 
            // lblData1
            // 
            this.lblData1.AutoSize = true;
            this.lblData1.Location = new System.Drawing.Point(30, 80);
            this.lblData1.Name = "lblData1";
            this.lblData1.Size = new System.Drawing.Size(35, 13);
            this.lblData1.TabIndex = 1;
            this.lblData1.Text = "label1";
            // 
            // lblData2
            // 
            this.lblData2.AutoSize = true;
            this.lblData2.Location = new System.Drawing.Point(30, 110);
            this.lblData2.Name = "lblData2";
            this.lblData2.Size = new System.Drawing.Size(35, 13);
            this.lblData2.TabIndex = 2;
            this.lblData2.Text = "label1";
            // 
            // lblData3
            // 
            this.lblData3.AutoSize = true;
            this.lblData3.Location = new System.Drawing.Point(30, 140);
            this.lblData3.Name = "lblData3";
            this.lblData3.Size = new System.Drawing.Size(35, 13);
            this.lblData3.TabIndex = 3;
            this.lblData3.Text = "label1";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.rbDay1Grow);
            this.groupBox1.Controls.Add(this.rbDay1Same);
            this.groupBox1.Controls.Add(this.rbDay1Falls);
            this.groupBox1.Location = new System.Drawing.Point(180, 30);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(100, 120);
            this.groupBox1.TabIndex = 4;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Днес";
            // 
            // rbDay1Grow
            // 
            this.rbDay1Grow.AutoSize = true;
            this.rbDay1Grow.Checked = true;
            this.rbDay1Grow.Location = new System.Drawing.Point(15, 30);
            this.rbDay1Grow.Name = "rbDay1Grow";
            this.rbDay1Grow.Size = new System.Drawing.Size(54, 17);
            this.rbDay1Grow.TabIndex = 0;
            this.rbDay1Grow.TabStop = true;
            this.rbDay1Grow.Text = "расте";
            this.rbDay1Grow.UseVisualStyleBackColor = true;
            // 
            // rbDay1Same
            // 
            this.rbDay1Same.AutoSize = true;
            this.rbDay1Same.Location = new System.Drawing.Point(15, 60);
            this.rbDay1Same.Name = "rbDay1Same";
            this.rbDay1Same.Size = new System.Drawing.Size(52, 17);
            this.rbDay1Same.TabIndex = 1;
            this.rbDay1Same.Text = "съща";
            this.rbDay1Same.UseVisualStyleBackColor = true;
            // 
            // rbDay1Falls
            // 
            this.rbDay1Falls.AutoSize = true;
            this.rbDay1Falls.Location = new System.Drawing.Point(15, 90);
            this.rbDay1Falls.Name = "rbDay1Falls";
            this.rbDay1Falls.Size = new System.Drawing.Size(56, 17);
            this.rbDay1Falls.TabIndex = 2;
            this.rbDay1Falls.Text = "спада";
            this.rbDay1Falls.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.rbDay2Grow);
            this.groupBox2.Controls.Add(this.rbDay2Same);
            this.groupBox2.Controls.Add(this.rbDay2Falls);
            this.groupBox2.Location = new System.Drawing.Point(310, 30);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(100, 120);
            this.groupBox2.TabIndex = 5;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Утре";
            // 
            // rbDay2Grow
            // 
            this.rbDay2Grow.AutoSize = true;
            this.rbDay2Grow.Location = new System.Drawing.Point(15, 30);
            this.rbDay2Grow.Name = "rbDay2Grow";
            this.rbDay2Grow.Size = new System.Drawing.Size(54, 17);
            this.rbDay2Grow.TabIndex = 0;
            this.rbDay2Grow.Text = "расте";
            this.rbDay2Grow.UseVisualStyleBackColor = true;
            // 
            // rbDay2Same
            // 
            this.rbDay2Same.AutoSize = true;
            this.rbDay2Same.Location = new System.Drawing.Point(15, 60);
            this.rbDay2Same.Name = "rbDay2Same";
            this.rbDay2Same.Size = new System.Drawing.Size(52, 17);
            this.rbDay2Same.TabIndex = 1;
            this.rbDay2Same.Text = "съща";
            this.rbDay2Same.UseVisualStyleBackColor = true;
            // 
            // rbDay2Falls
            // 
            this.rbDay2Falls.AutoSize = true;
            this.rbDay2Falls.Location = new System.Drawing.Point(15, 90);
            this.rbDay2Falls.Name = "rbDay2Falls";
            this.rbDay2Falls.Size = new System.Drawing.Size(56, 17);
            this.rbDay2Falls.TabIndex = 2;
            this.rbDay2Falls.Text = "спада";
            this.rbDay2Falls.UseVisualStyleBackColor = true;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.rbDay3Grow);
            this.groupBox3.Controls.Add(this.rbDay3Same);
            this.groupBox3.Controls.Add(this.rbDay3Falls);
            this.groupBox3.Location = new System.Drawing.Point(440, 30);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(100, 120);
            this.groupBox3.TabIndex = 6;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Вдругиден";
            // 
            // rbDay3Grow
            // 
            this.rbDay3Grow.AutoSize = true;
            this.rbDay3Grow.Location = new System.Drawing.Point(15, 30);
            this.rbDay3Grow.Name = "rbDay3Grow";
            this.rbDay3Grow.Size = new System.Drawing.Size(54, 17);
            this.rbDay3Grow.TabIndex = 0;
            this.rbDay3Grow.Text = "расте";
            this.rbDay3Grow.UseVisualStyleBackColor = true;
            // 
            // rbDay3Same
            // 
            this.rbDay3Same.AutoSize = true;
            this.rbDay3Same.Location = new System.Drawing.Point(15, 60);
            this.rbDay3Same.Name = "rbDay3Same";
            this.rbDay3Same.Size = new System.Drawing.Size(52, 17);
            this.rbDay3Same.TabIndex = 1;
            this.rbDay3Same.Text = "съща";
            this.rbDay3Same.UseVisualStyleBackColor = true;
            // 
            // rbDay3Falls
            // 
            this.rbDay3Falls.AutoSize = true;
            this.rbDay3Falls.Location = new System.Drawing.Point(15, 90);
            this.rbDay3Falls.Name = "rbDay3Falls";
            this.rbDay3Falls.Size = new System.Drawing.Size(56, 17);
            this.rbDay3Falls.TabIndex = 2;
            this.rbDay3Falls.Text = "спада";
            this.rbDay3Falls.UseVisualStyleBackColor = true;
            // 
            // btnCalculateProbability
            // 
            this.btnCalculateProbability.Location = new System.Drawing.Point(30, 180);
            this.btnCalculateProbability.Name = "btnCalculateProbability";
            this.btnCalculateProbability.Size = new System.Drawing.Size(100, 30);
            this.btnCalculateProbability.TabIndex = 7;
            this.btnCalculateProbability.Text = "calculate";
            this.btnCalculateProbability.UseVisualStyleBackColor = true;
            this.btnCalculateProbability.Click += new System.EventHandler(this.btnCalculateProbability_Click);
            // 
            // lblProbabilityShow
            // 
            this.lblProbabilityShow.AutoSize = true;
            this.lblProbabilityShow.Location = new System.Drawing.Point(150, 189);
            this.lblProbabilityShow.Name = "lblProbabilityShow";
            this.lblProbabilityShow.Size = new System.Drawing.Size(35, 13);
            this.lblProbabilityShow.TabIndex = 8;
            this.lblProbabilityShow.Text = "label1";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(580, 240);
            this.Controls.Add(this.lblProbabilityShow);
            this.Controls.Add(this.btnCalculateProbability);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.lblData3);
            this.Controls.Add(this.lblData2);
            this.Controls.Add(this.lblData1);
            this.Controls.Add(this.btnShowData);
            this.Name = "Form1";
            this.Text = "Markov Model Predicton";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnShowData;
        private System.Windows.Forms.Label lblData1;
        private System.Windows.Forms.Label lblData2;
        private System.Windows.Forms.Label lblData3;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton rbDay1Grow;
        private System.Windows.Forms.RadioButton rbDay1Same;
        private System.Windows.Forms.RadioButton rbDay1Falls;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.RadioButton rbDay2Grow;
        private System.Windows.Forms.RadioButton rbDay2Same;
        private System.Windows.Forms.RadioButton rbDay2Falls;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.RadioButton rbDay3Grow;
        private System.Windows.Forms.RadioButton rbDay3Same;
        private System.Windows.Forms.RadioButton rbDay3Falls;
        private System.Windows.Forms.Button btnCalculateProbability;
        private System.Windows.Forms.Label lblProbabilityShow;
    }
}