using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;
namespace Drag
{
     
    public partial class Form1 : Form
    {
        decision_borders b = new decision_borders();

        int[] test_nodes_key = new int[8];


        /// <summary>
        /// ///////////////////////////////////////////////////////////////////////////
        /// </summary>
        int x = 0, y = 0;
        bool drag = false;

        public Form1()
        {
            InitializeComponent();
        }

#region drag_drop picture1
        private void pictureBox1_MouseDown(object sender, MouseEventArgs e)
        {
            //get original position of the cursor when mouse down
            x = e.X;
            y = e.Y ;
            drag = true;
        }
        private void pictureBox1_MouseMove(object sender, MouseEventArgs e)
        {
            if (drag)
            {
                //get new position of picture
                pictureBox1.Top += e.Y - y;
                pictureBox1.Left += e.X - x;
            }
            if (pictureBox1.Top <= 0)
                pictureBox1.Top = 0;
            if (pictureBox1.Left <= 0)
                pictureBox1.Left = 0;
            if (pictureBox1.Top >= 440)
                pictureBox1.Top = 440;
            if (pictureBox1.Left >= 800)
                pictureBox1.Left = 800;
        }
        private void pictureBox1_MouseUp(object sender, MouseEventArgs e)
        {
            drag = false;
        }
#endregion 

#region drag_drop picture3
        private void pictureBox3_MouseDown(object sender, MouseEventArgs e)
        {
            //get original position of the cursor when mouse down
            x = e.X;
            y = e.Y;
            drag = true;
        }
        private void pictureBox3_MouseMove(object sender, MouseEventArgs e)
        {
            if (drag)
            {
                //get new position of picture
                pictureBox3.Top += e.Y - y;
                pictureBox3.Left += e.X - x;
            }
            if(pictureBox3.Top <=0)
                pictureBox3.Top = 0;
            if (pictureBox3.Left <= 0)
                pictureBox3.Left = 0;
            if (pictureBox3.Top >= 440)
                pictureBox3.Top = 440;
            if (pictureBox3.Left >= 800)
                pictureBox3.Left = 800;
        }
        private void pictureBox3_MouseUp(object sender, MouseEventArgs e)
        {
            drag = false;
        }
#endregion

#region drag_drop picture4
        private void pictureBox4_MouseDown(object sender, MouseEventArgs e)
        {
            //get original position of the cursor when mouse down
            x = e.X;
            y = e.Y;
            drag = true;
        }
        private void pictureBox4_MouseMove(object sender, MouseEventArgs e)
        {
            if (drag)
            {
                //get new position of picture
                pictureBox4.Top += e.Y - y;
                pictureBox4.Left += e.X - x;
            }
            if (pictureBox4.Top <= 0)
                pictureBox4.Top = 0;
            if (pictureBox4.Left <= 0)
                pictureBox4.Left = 0;
            if (pictureBox4.Top >= 440)
                pictureBox4.Top = 440;
            if (pictureBox4.Left >= 800)
                pictureBox4.Left = 800;
        }
        private void pictureBox4_MouseUp(object sender, MouseEventArgs e)
        {
            drag = false;
        }
        #endregion 

#region drag_drop picture5
        private void pictureBox5_MouseDown(object sender, MouseEventArgs e)
        {
            //get original position of the cursor when mouse down
            x = e.X;
            y = e.Y;
            drag = true;
        }
        private void pictureBox5_MouseMove(object sender, MouseEventArgs e)
        {
            if (drag)
            {
                //get new position of picture
                pictureBox5.Top += e.Y - y;
                pictureBox5.Left += e.X - x;
            }
            if (pictureBox5.Top <= 0)
                pictureBox5.Top = 0;
            if (pictureBox5.Left <= 0)
                pictureBox5.Left = 0;
            if (pictureBox5.Top >= 440)
                pictureBox5.Top = 440;
            if (pictureBox5.Left >= 800)
                pictureBox5.Left = 800;
        }
        private void pictureBox5_MouseUp(object sender, MouseEventArgs e)
        {
            drag = false;
        }
#endregion 


#region drag_drop picture1
        private void pictureBox6_MouseDown(object sender, MouseEventArgs e)
        {
            //get original position of the cursor when mouse down
            x = e.X;
            y = e.Y;
            drag = true;
        }
        private void pictureBox6_MouseMove(object sender, MouseEventArgs e)
        {
            if (drag)
            {
                //get new position of picture
                pictureBox6.Top += e.Y - y;
                pictureBox6.Left += e.X - x;
            }
            if (pictureBox6.Top <= 0)
                pictureBox6.Top = 0;
            if (pictureBox6.Left <= 0)
                pictureBox6.Left = 0;
            if (pictureBox6.Top >= 440)
                pictureBox6.Top = 440;
            if (pictureBox6.Left >= 800)
                pictureBox6.Left = 800;
        }
        private void pictureBox6_MouseUp(object sender, MouseEventArgs e)
        {
            drag = false;
        }
#endregion 

#region drag_drop picture7
        private void pictureBox7_MouseDown(object sender, MouseEventArgs e)
        {
            //get original position of the cursor when mouse down
            x = e.X;
            y = e.Y;
            drag = true;
        }
        private void pictureBox7_MouseMove(object sender, MouseEventArgs e)
        {
            if (drag)
            {
                //get new position of picture
                pictureBox7.Top += e.Y - y;
                pictureBox7.Left += e.X - x;
            }
            if (pictureBox7.Top <= 0)
                pictureBox7.Top = 0;
            if (pictureBox7.Left <= 0)
                pictureBox7.Left = 0;
            if (pictureBox7.Top >= 440)
                pictureBox7.Top = 440;
            if (pictureBox7.Left >= 800)
                pictureBox7.Left = 800;
        }
        private void pictureBox7_MouseUp(object sender, MouseEventArgs e)
        {
            drag = false;
        }
#endregion 

#region drag_drop picture8
        private void pictureBox8_MouseDown(object sender, MouseEventArgs e)
        {
            //get original position of the cursor when mouse down
            x = e.X;
            y = e.Y;
            drag = true;
        }
        private void pictureBox8_MouseMove(object sender, MouseEventArgs e)
        {
            if (drag)
            {
                //get new position of picture
                pictureBox8.Top += e.Y - y;
                pictureBox8.Left += e.X - x;
            }
            if (pictureBox8.Top <= 0)
                pictureBox8.Top = 0;
            if (pictureBox8.Left <= 0)
                pictureBox8.Left = 0;
            if (pictureBox8.Top >= 440)
                pictureBox8.Top = 440;
            if (pictureBox8.Left >= 800)
                pictureBox8.Left = 800;
        }
        private void pictureBox8_MouseUp(object sender, MouseEventArgs e)
        {
            drag = false;
        }
#endregion 

#region drag_drop picture9
        private void pictureBox9_MouseDown(object sender, MouseEventArgs e)
        {
            //get original position of the cursor when mouse down
            x = e.X;
            y = e.Y;
            drag = true;
        }
        private void pictureBox9_MouseMove(object sender, MouseEventArgs e)
        {
            if (drag)
            {
                //get new position of picture
                pictureBox9.Top += e.Y - y;
                pictureBox9.Left += e.X - x;
            }
            if (pictureBox9.Top <= 0)
                pictureBox9.Top = 0;
            if (pictureBox9.Left <= 0)
                pictureBox9.Left = 0;
            if (pictureBox9.Top >= 440)
                pictureBox9.Top = 440;
            if (pictureBox9.Left >= 800)
                pictureBox9.Left = 800;
        }
        private void pictureBox9_MouseUp(object sender, MouseEventArgs e)
        {
            drag = false;
        }
#endregion 

#region drag_drop picture10
        private void pictureBox10_MouseDown(object sender, MouseEventArgs e)
        {
            //get original position of the cursor when mouse down
            x = e.X;
            y = e.Y;
            drag = true;
        }
        private void pictureBox10_MouseMove(object sender, MouseEventArgs e)
        {
            if (drag)
            {
                //get new position of picture
                pictureBox10.Top += e.Y - y;
                pictureBox10.Left += e.X - x;
            }
            if (pictureBox10.Top <= 0)
                pictureBox10.Top = 0;
            if (pictureBox10.Left <= 0)
                pictureBox10.Left = 0;
            if (pictureBox10.Top >= 440)
                pictureBox10.Top = 440;
            if (pictureBox10.Left >= 800)
                pictureBox10.Left = 800;
        }
        private void pictureBox10_MouseUp(object sender, MouseEventArgs e)
        {
            drag = false;
        }
#endregion 

//////////////////////////////////////////////////////////////////////////////////////////////////////////////////
//////////////////////////////////////////////////////////////////////////////////////////////////////////////////
#region decision_tree code

private void make_d_tree(int border_number)
{

		if (border_number == -1)
			return;
		
		
		b.sort_nodes(border_number);

        label1.Text = label1.Text + " , " + b.calculate_border_position_value(border_number);
		
        b.d_border_next_nodes(border_number);

		make_d_tree(b.d_border[border_number].index_smaller_side);
		make_d_tree(b.d_border[border_number].index_bigger_side);
		
}


private void MakeDecisionTree_Click(object sender, EventArgs e)
{
    b.init_subjects();

    b.nodes[0].insert_high(Convert.ToDouble(pictureBox1.Top));
    b.nodes[1].insert_high(Convert.ToDouble(pictureBox3.Top));
    b.nodes[2].insert_high(Convert.ToDouble(pictureBox4.Top));
    b.nodes[3].insert_high(Convert.ToDouble(pictureBox5.Top));
    b.nodes[4].insert_high(Convert.ToDouble(pictureBox6.Top));
    b.nodes[5].insert_high(Convert.ToDouble(pictureBox7.Top));
    b.nodes[6].insert_high(Convert.ToDouble(pictureBox8.Top));
    b.nodes[7].insert_high(Convert.ToDouble(pictureBox9.Top));

    b.nodes[0].insert_width(Convert.ToDouble(pictureBox1.Left));
    b.nodes[1].insert_width(Convert.ToDouble(pictureBox3.Left));
    b.nodes[2].insert_width(Convert.ToDouble(pictureBox4.Left));
    b.nodes[3].insert_width(Convert.ToDouble(pictureBox5.Left));
    b.nodes[4].insert_width(Convert.ToDouble(pictureBox6.Left));
    b.nodes[5].insert_width(Convert.ToDouble(pictureBox7.Left));
    b.nodes[6].insert_width(Convert.ToDouble(pictureBox8.Left));
    b.nodes[7].insert_width(Convert.ToDouble(pictureBox9.Left));

    b.init_decision_borders();

    label1.Text = "";

    make_d_tree(0);
}



private void test_decision_tree(int border_number, int prev_border_number, string smaller_or_bigger)
{
    Animal.Text = "";

    if (border_number == -1)
    {
        if (smaller_or_bigger == "smaller")
        {
            Animal.Text = Animal.Text + " " + b.nodes[b.d_border[prev_border_number].nodes_key_smaller_side[0]].name;
            return;
        }
        else if (smaller_or_bigger == "bigger")
        {
            Animal.Text = Animal.Text + " " + b.nodes[b.d_border[prev_border_number].nodes_key_bigger_side[0]].name;
            return;
        }
    }

    if (b.d_border [border_number].border_orientated_string == "width" && b.d_border[border_number].border_position_value > pictureBox10.Left )
        test_decision_tree(b.d_border[border_number].index_smaller_side, border_number, "smaller" );
    if (b.d_border[border_number].border_orientated_string == "width" && b.d_border[border_number].border_position_value < pictureBox10.Left)
        test_decision_tree (b.d_border[border_number].index_bigger_side, border_number, "bigger" );

    if (b.d_border[border_number].border_orientated_string == "high" && b.d_border[border_number].border_position_value > pictureBox10.Top )
        test_decision_tree(b.d_border[border_number].index_smaller_side, border_number, "smaller" );
    if (b.d_border[border_number].border_orientated_string == "high" && b.d_border[border_number].border_position_value < pictureBox10.Top)
        test_decision_tree(b.d_border[border_number].index_bigger_side, border_number, "bigger" );

}


private void show_decision_tree_f()
{

    pictureBoxDT0.Left =  Convert.ToInt16 (b.d_border[0].border_position_value);
    pictureBoxDT1.Top = Convert.ToInt16(b.d_border[1].border_position_value);
    pictureBoxDT2.Top = Convert.ToInt16(b.d_border[2].border_position_value);
    pictureBoxDT3.Left = Convert.ToInt16(b.d_border[3].border_position_value);
    pictureBoxDT4.Left = Convert.ToInt16(b.d_border[4].border_position_value);
    pictureBoxDT5.Left = Convert.ToInt16(b.d_border[5].border_position_value);
    pictureBoxDT6.Left = Convert.ToInt16(b.d_border[6].border_position_value);
}

private void btnWhat_Click(object sender, EventArgs e)
{
    test_decision_tree(0,0,"");
}

private void btnShowDecisionTree_Click(object sender, EventArgs e)
{
    label1.Text = "";
    show_decision_tree_f();
}


#endregion

}


}
