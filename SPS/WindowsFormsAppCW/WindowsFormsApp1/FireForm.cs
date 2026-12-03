using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class FireForm : Form
    {
        public int id { get; private set; }
        public FireForm()
        {
            InitializeComponent();
        }

        private void fireBtn_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(fire_textBox.Text, out int tid))
            {
                MessageBox.Show(this, "Please fill the id!");
                return;
            }

            id = tid;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
