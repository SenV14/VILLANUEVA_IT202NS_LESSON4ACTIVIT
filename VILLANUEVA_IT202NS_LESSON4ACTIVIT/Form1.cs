using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VILLANUEVA_IT202NS_LESSON4ACTIVIT
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            lstbox1.Visible = false;
            comboBox1.Items.Add("Other1");
            comboBox1.Items.Add("Other2");
                comboBox1.Items.Add("Other3");
                comboBox1.Items.Add("Other4");
                comboBox1.Items.Add("Other5");
                comboBox1.Items.Add("Other6");
                comboBox1.Items.Add("Other7");
                comboBox1.Items.Add("Other8");
                comboBox1.Items.Add("Other9");
                comboBox1.Items.Add("Other10");


        }

        private void btncross_Click(object sender, EventArgs e)
        {
            try
            {
                double value1, value2, value3, value4, value5,
                value6, value7, value8, value9, value10;
                double.TryParse(txtssscon.Text, out value1);
                double.TryParse(txtphilcon.Text, out value2);
                double.TryParse(txtpagibigcon.Text, out value3);
                double.TryParse(txtincomecon.Text, out value4);
                double.TryParse(txtsssloan.Text, out value5);
                double.TryParse(txtpagibigload.Text, out value6);
                double.TryParse(txtdeposit.Text, out value7);
                double.TryParse(txtsavings.Text, out value8);
                double.TryParse(txtsalary.Text, out value9);
                double.TryParse(txtgross.Text, out value10);

                if (string.IsNullOrEmpty(txtssscon.Text) ||
                    string.IsNullOrEmpty(txtphilcon.Text) ||
                    string.IsNullOrEmpty(txtpagibigcon.Text) ||
                    string.IsNullOrEmpty(txtincomecon.Text) ||
                    string.IsNullOrEmpty(txtsssloan.Text) ||
                    string.IsNullOrEmpty(txtpagibigload.Text) ||
                    string.IsNullOrEmpty(txtdeposit.Text) ||
                    string.IsNullOrEmpty(txtsavings.Text) ||
                    string.IsNullOrEmpty(txtsalary.Text) ||
                    string.IsNullOrEmpty(txtgross.Text))

                {
                    MessageBox.Show("Please fill in all the deduction and gross income fields.");
                }
                else if (string.IsNullOrEmpty(txtrate.Text) ||
                         string.IsNullOrEmpty(txtcutoff.Text) ||
                         string.IsNullOrEmpty(txtincomecut.Text) ||
                         string.IsNullOrEmpty(txtrate2.Text) ||
                         string.IsNullOrEmpty(txtcutoff2.Text) ||
                         string.IsNullOrEmpty(txtincomecut2.Text) ||
                         string.IsNullOrEmpty(txtrate3.Text) ||
                         string.IsNullOrEmpty(txtcutoff3.Text) ||
                         string.IsNullOrEmpty(txtincomecut3.Text))
                {
                    MessageBox.Show("Please enter valid numbers in the deduction and gross income fields.");

                }
                else
                {
                    double totalcontribution = (value1 + value2 + value3 + value4);
                    double totalloan = (value5 + value6 + value7 + value8 + value9);
                    txttotaldeduct.Text = (totalcontribution + totalloan).ToString();
                    txtnetincome.Text = (double.Parse(txtgross.Text) - double.Parse(txttotaldeduct.Text)).ToString();
                }
            }
            catch (Exception)
            {
                MessageBox.Show("An error occurred while calculating deductions and net income: ");
            }
        }


        private void btnNet_Click(object sender, EventArgs e)
        {
            try
            {
                txtfname.Clear();
                txtmiddlen.Clear();
                txtlastn.Clear();
                txtstatus.Clear();
                txtdesig.Clear();
                txtDepartment.Clear();
                txtcivil.Clear();

                txtrate.Clear();
                txtcutoff.Clear();
                txtincomecut.Clear();
                txtrate2.Clear();
                txtcutoff2.Clear();
                txtincomecut2.Clear();
                txtrate3.Clear();
                txtcutoff3.Clear();
                txtincomecut3.Clear();
                txtssscon.Clear();
                txtphilcon.Clear();
                txtpagibigcon.Clear();
                txtincomecon.Clear();
                txtsssloan.Clear();
                txtpagibigload.Clear();
                txtdeposit.Clear();
                txtsavings.Clear();
                txtgross.Clear();
                txttotaldeduct.Clear();
                txtnetincome.Clear();
                txtdesig.Clear();
                txtDepartment.Clear();
                txtEmployeenum.Clear();
                txtsalary.Clear();

                txtemployeestats.Clear();
                txtfname.Focus();
            }
            catch 
            {
                
            }
        }

        private void btnexit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnpreview_Click(object sender, EventArgs e)
        {
            lstbox1.Visible = true;

            lstbox1.Items.Clear();
            lstbox1.Items.Add($"Employee Number: {txtEmployeenum.Text}");
            lstbox1.Items.Add($"First Name: {txtfname.Text}");
            lstbox1.Items.Add($"Middle Name: {txtmiddlen.Text}");
            lstbox1.Items.Add($"Designation: {txtdesig.Text}");
            lstbox1.Items.Add($"Employee Status: {txtemployeestats.Text}");
            lstbox1.Items.Add($"Department: {txtDepartment.Text}");
            lstbox1.Items.Add($"Pay Date: {txtpaydate.Text}");
            lstbox1.Items.Add($"==========================================");
            lstbox1.Items.Add($"BP NUM/ HR: {txtrate.Text}");
            lstbox1.Items.Add($"BP RATE/ HR: {txtcutoff.Text}");
            lstbox1.Items.Add($"BASIC PAY INCOME: {txtincomecut.Text}");
            lstbox1.Items.Add($"HI NUM/ HR: {txtrate2.Text}");
            lstbox1.Items.Add($"HI RATE/ HR: {txtcutoff2.Text}");
            lstbox1.Items.Add($"HONORARIUM PAY INCOME: {txtincomecut2.Text}");
            lstbox1.Items.Add($"OTI NUM/ HR: {txtrate3.Text}");
            lstbox1.Items.Add($"OTI RATE/ HR: {txtcutoff3.Text}");
            lstbox1.Items.Add($"OTI INCOME: {txtincomecut3.Text}");
            lstbox1.Items.Add($"==========================================");
            lstbox1.Items.Add($"SSS CONTRIBUTION: {txtssscon.Text}");
            lstbox1.Items.Add($"Philhealth CONTRIBUTION: {txtphilcon.Text}");
            lstbox1.Items.Add($"PAG-IBIG CONTRIBUTION: {txtpagibigcon.Text}");
            lstbox1.Items.Add($"TAX CONTRIBUTION: {txtincomecon.Text}");
            lstbox1.Items.Add($"SSS LOAD: {txtsssloan.Text}");
            lstbox1.Items.Add($"PAG-IBIG LOAD: {txtpagibigload.Text}");
            lstbox1.Items.Add($"DEPOSIT: {txtdeposit.Text}");
            lstbox1.Items.Add($"SALARY LOAN: {txtsalary.Text}");
          
            lstbox1.Items.Add($"==========================================");
            lstbox1.Items.Add($"TOTAL DEDUCTION: {txttotaldeduct.Text}");
            lstbox1.Items.Add($"GROSS INCOME: {txtgross.Text}");
            lstbox1.Items.Add($"NET INCOME: {txtnetincome.Text}");
            
        }


       

        private void lstbox1_SelectedIndexChanged(object sender, EventArgs e)
        {
     
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image Files|*.gif;*.jpg;*.jpeg;*.png;*.bmp";
            openFileDialog.Title = "Select an Image File";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    pictureBox1.Image = Image.FromFile(openFileDialog.FileName);
                    pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
                }
                catch (Exception)
                {
                    MessageBox.Show("Error: Could not read file from disk. Original error: ");
                }
            }


        }

        private void btnprintpayslipt_Click(object sender, EventArgs e)
        {
            try
            {
                string[] items = lstbox1.Items.Cast<string>().ToArray();
                Form2 print1 = new Form2(items);
                print1.Show();
            }
            catch (Exception)
            {
                MessageBox.Show("Something Happened after running the form!!");
            }

        }

        private void txtincomecut_TextChanged(object sender, EventArgs e)
        {
            try
            {
                double value1, value2;
                double.TryParse(txtrate.Text, out value1);
                double.TryParse(txtcutoff.Text, out value2);
                double txtincomecut11 = (value1 * value2);
                txtincomecut.Text = txtincomecut11.ToString("n");
            }
            catch(Exception)             
            {
                MessageBox.Show("Wrong Value");
            } 
            
  
        }

        private void txtincomecut2_TextChanged(object sender, EventArgs e)
        {
            try
            {
                double value1, value2;
                double.TryParse(txtrate2.Text, out value1);
                double.TryParse(txtcutoff2.Text, out value2);
                double txtincomecut12 = (value1 * value2);
                txtincomecut2.Text = txtincomecut12.ToString("n");
            }
            catch(Exception)
            {
                MessageBox.Show("Wrong Value");
            }
        }

        private void txtincomecut3_TextChanged(object sender, EventArgs e)
        {
            try
            {
                double value1, value2, value3, value4, value5;
                double.TryParse(txtrate3.Text, out value1);
                double.TryParse(txtcutoff3.Text, out value2);
                double.TryParse(txtincomecut.Text, out value3);
                double.TryParse(txtincomecut2.Text, out value4);
                double txtincomecut13 = (value1 * value2);
                txtincomecut3.Text = txtincomecut13.ToString("n");
                double.TryParse(txtincomecut3.Text, out value5);

                txtgross.Text = (value5 + value3 + value4).ToString();
            }
            catch(Exception)
            {
                MessageBox.Show("Please only the right amount and do not be empty");
            }
        }

        private void txtgross_TextChanged(object sender, EventArgs e)
        {      

        }

        private void txtcutoff_TextChanged(object sender, EventArgs e)
        {
            try
            {
                double value4;
                if (!double.TryParse(txtcutoff.Text, out value4))
                {
                    MessageBox.Show("Please enter a valid number for cutoff.");
                    txtcutoff.Clear();
                }
                else
                {
                    double value1, value2;
                    double.TryParse(txtrate.Text, out value1);
                    double.TryParse(txtcutoff.Text, out value2)
                        ;
                    txtincomecut.Text = (value1 * value2).ToString();
                }
            }
            catch(Exception)
            {
                MessageBox.Show("There is no value inside");
            }
            
        }

        private void txtcutoff2_TextChanged(object sender, EventArgs e)
        {
            try
            {
                double value4;
                if (!double.TryParse(txtcutoff2.Text, out value4))
                {
                    MessageBox.Show("Please enter a valid number for cutoff.");
                    txtcutoff2.Clear();
                }
                else
                {
                    double value1, value2;
                    double.TryParse(txtrate2.Text, out value1);
                    double.TryParse(txtcutoff2.Text, out value2);
                    txtincomecut2.Text = (value1 * value2).ToString();
                }

            }
            catch (Exception)
            {
                MessageBox.Show("Wrong value");
            }
        }

        private void txtcutoff3_TextChanged(object sender, EventArgs e)
        {
            try
            {
                double value4;
                if (!double.TryParse(txtcutoff.Text, out value4))
                {
                    MessageBox.Show("Please enter a valid number for cutoff.");
                    txtcutoff3.Clear();
                }
                else
                {
                    double value1, value2;
                    double.TryParse(txtrate3.Text, out value1);
                    double.TryParse(txtcutoff3.Text, out value2)
                        ;
                    txtincomecut3.Text = (value1 * value2).ToString();
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Wrong box");
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
     
        }

        private void txtrate_TextChanged(object sender, EventArgs e)
        {
            try
            {
                double value1, value2;
                if (!double.TryParse(txtrate.Text, out value1))
                {
                    MessageBox.Show("Please enter a valid number.");
                    txtrate.Clear();
                }
                else
                {
                    double.TryParse(txtrate.Text, out value2);
                }
            }
            catch (Exception) 
            {
                MessageBox.Show("Wrong value");
            }
        }

        private void txtEmployeenum_TextChanged(object sender, EventArgs e)
        {
            try
            {
                double value1;
                if (!double.TryParse(txtEmployeenum.Text, out value1))
                {
                    MessageBox.Show("Please enter a valid employee number.");
                    txtEmployeenum.Clear();
                }
                else
                {
                    txtEmployeenum.Text = value1.ToString();
                }
            }
            catch( Exception)
            {
                MessageBox.Show("Wrong Value");
            }
        }

        private void txtrate2_TextChanged(object sender, EventArgs e)
        {
            try
            {
                double value1, value2;
                if (!double.TryParse(txtrate2.Text, out value1))
                {
                    MessageBox.Show("Please enter a valid number.");
                    txtrate2.Clear();
                }
                else
                {
                    double.TryParse(txtrate2.Text, out value2);
                }
            }
           catch(Exception)
            {
                MessageBox.Show("Wrong Value");
            }
        }

        private void txtrate3_TextChanged(object sender, EventArgs e)
        {
            try
            {
                double value1, value2;
                if (!double.TryParse(txtrate3.Text, out value1))
                {
                    MessageBox.Show("Please enter a valid number.");
                    txtrate.Clear();
                }
                else
                {
                    double.TryParse(txtrate3.Text, out value2);
                }
            }
            catch
            {
                MessageBox.Show("Something happened while running");
            }
        }

        private void txtnetincome_TextChanged(object sender, EventArgs e)
        {

        }

        private void txttotaldeduct_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            txtfname.Clear();
            txtmiddlen.Clear();
            txtlastn.Clear();
            txtstatus.Clear();
            txtdesig.Clear();
            txtDepartment.Clear();
            txtcivil.Clear();

            txtrate.Clear();
            txtcutoff.Clear();
            txtincomecut.Clear();
            txtrate2.Clear();
            txtcutoff2.Clear();
            txtincomecut2.Clear();
            txtrate3.Clear();
            txtcutoff3.Clear();
            txtincomecut3.Clear();
            txtssscon.Clear();
            txtphilcon.Clear();
            txtpagibigcon.Clear();
            txtincomecon.Clear();
            txtsssloan.Clear();
            txtpagibigload.Clear();
            txtdeposit.Clear();
            txtsavings.Clear();
            txtgross.Clear();
            txttotaldeduct.Clear();
            txtnetincome.Clear();
            txtdesig.Clear();
            txtDepartment.Clear();
            txtEmployeenum.Clear();
            txtsalary.Clear();

            txtemployeestats.Clear();
            txtfname.Focus();
        }

        private void txtssscon_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

