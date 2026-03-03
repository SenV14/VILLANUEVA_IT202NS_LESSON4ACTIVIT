using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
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

        }

        private void btncross_Click(object sender, EventArgs e)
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
            double.TryParse(txtother.Text, out value10);
            double value11, value12, value13, value14, value15, value16;
            double.TryParse(txtrate.Text, out value11);
            double.TryParse(txtcutoff.Text, out value12);
            double.TryParse(txtrate2.Text, out value13);
            double.TryParse(txtcutoff2.Text, out value14);
            double.TryParse(txtrate3.Text, out value15);
            double.TryParse(txtcutoff3.Text, out value16);
            txtincomecut.Text = (value11 * value12).ToString();
            txtincomecut2.Text = (value13 * value14).ToString();
            txtincomecut3.Text = (value15 * value16).ToString();
            txtgross.Text = (double.Parse(txtincomecut.Text) + double.Parse(txtincomecut2.Text) + double.Parse(txtincomecut3.Text)).ToString();
            double totalcontribution = (value1 + value2 + value3 + value4);
            double totalloan = (value5 + value6 + value7 + value8 + value9 + value10);
            txttotaldeduct.Text = (totalcontribution + totalloan).ToString();
            txtnetincome.Text = (double.Parse(txtgross.Text) - double.Parse(txttotaldeduct.Text)).ToString();
        }

        private void btnNet_Click(object sender, EventArgs e)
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
            txtother.Clear();
            txtemployeestats.Clear();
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
            lstbox1.Items.Add($"First Name: {txtfname}");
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
            lstbox1.Items.Add($"OTHER LOAN: {txtother.Text}");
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
                catch (Exception ex)
                {
                    MessageBox.Show("Error: Could not read file from disk. Original error: " + ex.Message);
                }
            }


        }

        private void btnprintpayslipt_Click(object sender, EventArgs e)
        {

            string[] items = lstbox1.Items.Cast<string>().ToArray();
            Form2 print1 = new Form2(items); 
            print1.Show();

        }

        private void txtincomecut_TextChanged(object sender, EventArgs e)
        {
            double value1, value2;
            double.TryParse(txtrate.Text, out value1);
            double.TryParse(txtcutoff.Text, out value2);
            txtincomecut.Text = (value1 * value2).ToString();
        }

        private void txtincomecut2_TextChanged(object sender, EventArgs e)
        {
            double value1, value2;
            double.TryParse(txtrate2.Text, out value1);
            double.TryParse(txtcutoff2.Text, out value2);
            txtincomecut2.Text = (value1 * value2).ToString();
        }

        private void txtincomecut3_TextChanged(object sender, EventArgs e)
        {
            double value1, value2;
            double.TryParse(txtrate3.Text, out value1);
            double.TryParse(txtcutoff3.Text, out value2);
            txtincomecut3.Text = (value1 * value2).ToString();
        }

        private void txtgross_TextChanged(object sender, EventArgs e)
        {
            double value1, value2,value3,value4,value5,value6;
            double.TryParse(txtrate.Text, out value1);
            double.TryParse(txtcutoff.Text, out value2);
            double.TryParse(txtrate2.Text, out value3);
            double.TryParse(txtcutoff2.Text, out value4);
            double.TryParse(txtrate3.Text, out value5);
            double.TryParse(txtcutoff3.Text, out value6);
            txtincomecut.Text = (value1 * value2).ToString();
            txtincomecut2.Text = (value3 * value4).ToString();
            txtincomecut3.Text = (value5 * value6).ToString();
            txtgross.Text = (double.Parse(txtincomecut.Text) + double.Parse(txtincomecut2.Text) + double.Parse(txtincomecut3.Text)).ToString();

        }
    }
  }

