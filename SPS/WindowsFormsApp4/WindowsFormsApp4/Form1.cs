using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        string[] fruitArr = { "Ябълка", "Портокал", "Мандарина", "Банан", "Диня", "Пъпеш" };
        string[] veggieArr = { "Краставица", "Домат", "Лук", "Праз" };

        private void products_Click(object sender, EventArgs e)
        {

        }

        private void category_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(category.SelectedItem.ToString() == "Плодове")
            {
                productsList.Items.Clear();
                productsList.Items.AddRange(fruitArr);
            } 
            else if (category.SelectedItem.ToString() == "Зеленчуци")
            {
                productsList.Items.Clear();
                productsList.Items.AddRange(veggieArr);
            }
        }
    }
}
