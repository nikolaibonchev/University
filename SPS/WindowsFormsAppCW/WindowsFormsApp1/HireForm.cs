using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace WindowsFormsApp1
{
    public partial class HireForm : Form
    {
        public string employeeName { get; private set; }
        public decimal salary { get; private set; }
        public HireForm()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void saveBtn_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(sal_textBox.Text, out decimal sal) || string.IsNullOrWhiteSpace(name_textBox.Text))
            {
                MessageBox.Show(this, "Please fill all boxes!");
                return;
            }

            employeeName = name_textBox.Text;
            salary = sal;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
