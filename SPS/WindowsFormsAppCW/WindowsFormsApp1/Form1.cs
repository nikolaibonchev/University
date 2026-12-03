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
    public partial class Form1 : Form
    {
        static int personID = 0;
        static int itID = 1000;
        static int acID = 1000;
        class Accountant
        {
            public int PersonID { get; set; }
            public int AccountantID { get; set; }
            public decimal Salary { get; set; }
            public string Name { get; set; }
            public bool Payed { get; set; }

            public Accountant(int personID, int accountantID, decimal salary, string name, bool isp)
            {
                PersonID = personID;
                AccountantID = accountantID;
                Salary = salary;
                Name = name;
                Payed = isp;
            }
        }

        class IT
        {
            public int PersonID { get; set; }
            public int ITSpecID { get; set; }
            public decimal Salary { get; set; }
            public string Name { get; set; }
            public bool Payed { get; set; }

            public IT(int personID, int itSpecID, decimal salary, string name, bool isp)
            {
                PersonID = personID;
                ITSpecID = itSpecID;
                Salary = salary;
                Name = name;
                Payed = isp;
            }
        }

        static List<Accountant> accountants = new List<Accountant>();
        static List<IT> itSpec = new List<IT>();

        public Form1()
        {
            InitializeComponent();

            accountants.Add(new Accountant(++personID, ++acID, 2500, "Pesho", false));
            itSpec.Add(new IT(++personID, ++itID, 4000, "Gosho", false));
        }
        private void button1_Click(object sender, EventArgs e)
        {
            using (HireForm popup = new HireForm()) {

                popup.StartPosition = FormStartPosition.CenterParent;

                if (popup.ShowDialog() == DialogResult.OK)
                {
                    accountants.Add(new Accountant(++personID, ++acID, popup.salary, popup.employeeName, false));
                    MessageBox.Show(this, "Accountant hired");
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            richTextBox.Clear();
            foreach (var emp in accountants)
            {
                richTextBox.AppendText("PID: " + emp.PersonID + " AID: " + emp.AccountantID + " | Accountant Name - " + emp.Name + ", Salary - " + emp.Salary + " | Payed: " + emp.Payed + "\n");
            }

            foreach (var emp in itSpec)
            {
                richTextBox.AppendText("PID: " + emp.PersonID + " SPID: " + emp.ITSpecID + " | ITSpec Name - " + emp.Name + ", Salary - " + emp.Salary + " | Payed: " + emp.Payed + "\n");
            }
        }

        private void it_hire_btn_Click(object sender, EventArgs e)
        {
            using (HireForm popup = new HireForm())
            {
                popup.StartPosition = FormStartPosition.CenterParent;

                if (popup.ShowDialog() == DialogResult.OK)
                {
                    itSpec.Add(new IT(++personID, ++itID, popup.salary, popup.employeeName, false));
                    MessageBox.Show(this, "IT Specialist hired");
                }
            }
        }

        private void it_fire_btn_Click(object sender, EventArgs e)
        {
            using (FireForm popup = new FireForm())
            {
                popup.StartPosition = FormStartPosition.CenterParent;

                if (popup.ShowDialog() == DialogResult.OK)
                {

                    foreach (var emp in itSpec)
                    {
                        if (emp.ITSpecID == popup.id && emp.Payed == true)
                        {
                            bool removed = itSpec.Remove(emp);

                            if (removed == true)
                            {
                                MessageBox.Show(this, "The empolyee is Fired!");
                            }
                            else
                            {
                                MessageBox.Show(this, "No such employee");
                            }

                            break;
                        }
                        else if (emp.ITSpecID == popup.id && !emp.Payed)
                        {
                            MessageBox.Show(this, "Accountant should pay the salary of the employee first!");
                        }
                    }
                }
            }
        }

        private void ac_fire_btn_Click(object sender, EventArgs e)
        {
            using (FireForm popup = new FireForm())
            {
                popup.StartPosition = FormStartPosition.CenterParent;

                if (popup.ShowDialog() == DialogResult.OK)
                {
                    
                    foreach(var emp in accountants)
                    {
                        if (emp.AccountantID == popup.id && emp.Payed == true)
                        {
                            bool removed = accountants.Remove(emp);

                            if (removed == true)
                            {
                                MessageBox.Show(this, "The empolyee is Fired!");
                            }
                            else
                            {
                                MessageBox.Show(this, "No such employee");
                            }

                            break;
                        } else if (emp.AccountantID == popup.id && !emp.Payed)
                        {
                            MessageBox.Show(this, "Accountant should pay the salary of the employee first!");
                        }
                    }
                }
            }
        }

        private void ac_salary_btn_Click(object sender, EventArgs e)
        {
            using (PaySalary popup = new PaySalary()) {

                popup.StartPosition = FormStartPosition.CenterParent;

                if (popup.ShowDialog() == DialogResult.OK) {

                    foreach (var emp in accountants) {

                        if (popup.pId == emp.PersonID && popup.eId == emp.AccountantID) {

                            if (emp.Payed != true)
                            {
                                emp.Payed = true;
                                MessageBox.Show(this, emp.Name + "'s salary payed!");
                                richTextBox.AppendText(emp.Name + "'s salary payed!\n");
                            }
                            else
                            {
                                MessageBox.Show(this, emp.Name + "'s salary is already payed!");
                            }
                        }
                    }

                    foreach (var emp in itSpec)
                    {

                        if (popup.pId == emp.PersonID && popup.eId == emp.ITSpecID)
                        {

                            if (emp.Payed != true)
                            {
                                emp.Payed = true;
                                MessageBox.Show(this, emp.Name + "'s salary payed!");
                                richTextBox.AppendText(emp.Name + "'s salary payed!\n");
                            }
                            else
                            {
                                MessageBox.Show(this, emp.Name + "'s salary is already payed!");
                            }
                        }
                    }
                }
            }
        }
    }
}
