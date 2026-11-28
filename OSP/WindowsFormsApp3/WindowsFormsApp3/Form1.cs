using System;
using System.Windows.Forms;

namespace WindowsFormsApp3
{
    public partial class Form1 : Form
    {
        double grow_grow, grow_same, grow_falls;
        double same_grow, same_same, same_falls;
        double falls_grow, falls_same, falls_falls;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnShowData_Click(object sender, EventArgs e)
        {
            grow_grow = 0.4; grow_same = 0.6; grow_falls = 0.0;
            same_grow = 0.03; same_same = 0.9; same_falls = 0.07;
            falls_grow = 0.2; falls_same = 0.4; falls_falls = 0.4;

            lblData1.Text = Convert.ToString(grow_grow) + ", " +
                            Convert.ToString(grow_same) + ", " +
                            Convert.ToString(grow_falls);

            lblData2.Text = Convert.ToString(same_grow) + ", " +
                            Convert.ToString(same_same) + ", " +
                            Convert.ToString(same_falls);

            lblData3.Text = Convert.ToString(falls_grow) + ", " +
                            Convert.ToString(falls_same) + ", " +
                            Convert.ToString(falls_falls);
        }
        private void btnCalculateProbability_Click(object sender, EventArgs e)
        {
            double toGrow = 0, toSame = 0, toFalls = 0;

            if (rbDay1Grow.Checked)
            {
                toGrow = grow_grow; toSame = grow_same; toFalls = grow_falls;
            }
            else if (rbDay1Same.Checked)
            {
                toGrow = same_grow; toSame = same_same; toFalls = same_falls;
            }
            else if (rbDay1Falls.Checked)
            {
                toGrow = falls_grow; toSame = falls_same; toFalls = falls_falls;
            }

            bool isTomorrowSelected = rbDay2Grow.Checked || rbDay2Same.Checked || rbDay2Falls.Checked;

            if (isTomorrowSelected)
            {
                double prob1 = 0;
                if (rbDay2Grow.Checked) prob1 = toGrow;
                else if (rbDay2Same.Checked) prob1 = toSame;
                else if (rbDay2Falls.Checked) prob1 = toFalls;

                double prob2 = 0; 
                if (rbDay2Grow.Checked)
                {
                    if (rbDay3Grow.Checked) prob2 = grow_grow;
                    else if (rbDay3Same.Checked) prob2 = grow_same;
                    else if (rbDay3Falls.Checked) prob2 = grow_falls;
                }
                else if (rbDay2Same.Checked)
                {
                    if (rbDay3Grow.Checked) prob2 = same_grow;
                    else if (rbDay3Same.Checked) prob2 = same_same;
                    else if (rbDay3Falls.Checked) prob2 = same_falls;
                }
                else if (rbDay2Falls.Checked)
                {
                    if (rbDay3Grow.Checked) prob2 = falls_grow;
                    else if (rbDay3Same.Checked) prob2 = falls_same;
                    else if (rbDay3Falls.Checked) prob2 = falls_falls;
                }

                double totalProb = prob1 * prob2;
                lblProbabilityShow.Text = Convert.ToString(totalProb);
            }
            else
            {
                double pathViaGrow = 0, pathViaSame = 0, pathViaFalls = 0;

                if (rbDay3Grow.Checked)
                {
                    pathViaGrow = toGrow * grow_grow;
                    pathViaSame = toSame * same_grow;
                    pathViaFalls = toFalls * falls_grow;
                }
                else if (rbDay3Same.Checked)
                {
                    pathViaGrow = toGrow * grow_same;
                    pathViaSame = toSame * same_same;
                    pathViaFalls = toFalls * falls_same;
                }
                else if (rbDay3Falls.Checked)
                {
                    pathViaGrow = toGrow * grow_falls;
                    pathViaSame = toSame * same_falls;
                    pathViaFalls = toFalls * falls_falls;
                }

                double totalProb = pathViaGrow + pathViaSame + pathViaFalls;
                lblProbabilityShow.Text = Convert.ToString(totalProb);
            }
        }
    }
}