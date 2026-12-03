using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class PaySalary : Form
    {
        public int pId { get; set; }
        public int eId { get; set; }
        public PaySalary()
        {
            InitializeComponent();
        }

        private void tranferBtn_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(type_pId.Text, out int pIdType))
            {
                MessageBox.Show(this, "Please fill the person id!");
                return;
            }

            if (!int.TryParse(type_eId.Text, out int eIdType))
            {
                MessageBox.Show(this, "Please fill the employee id!");
                return;
            }

            pId = pIdType;
            eId = eIdType;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
