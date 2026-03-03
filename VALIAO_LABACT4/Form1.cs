using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VALIAO_LABACT4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void maskedTextBox7_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Regular Deductions
            txtSSSCont.Text = "0.00";
            txtPhilHealthCont.Text = "0.00";
            txtPagIbigCont.Text = "0.00";
            txtTax.Text = "0.00";

            // Other Deductions
            txtSSSLoan.Text = "0.00";
            txtPagIbigLoan.Text = "0.00";
            txtFacultyDeposit.Text = "0.00";
            txtFacultyLoan.Text = "0.00";
            txtSalaryLoan.Text = "0.00";

            // ComboBox default text
            cmbOthers.SelectedIndex = -1;
            cmbOthers.Text = "Select Other Deduction";
        }

        private void maskedTextBox23_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void maskedTextBox22_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void label28_Click(object sender, EventArgs e)
        {

        }

        private void label29_Click(object sender, EventArgs e)
        {

        }

        private void label30_Click(object sender, EventArgs e)
        {

        }

        private void txtBasicRate(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) &&
        !char.IsDigit(e.KeyChar) &&
        e.KeyChar != '.')
            {
                e.Handled = true;
                MessageBox.Show("Please enter numbers only for Rate per Hour.",
                                "Invalid Input",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
            }

            if (e.KeyChar == '.' && ((TextBox)sender).Text.Contains("."))
            {
                e.Handled = true;
            }
        }

        private void txtOtherRate(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) &&
        !char.IsDigit(e.KeyChar) &&
        e.KeyChar != '.')
            {
                e.Handled = true;
                MessageBox.Show("Please enter numbers only for Other Income Rate.",
                                "Invalid Input",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
            }

            if (e.KeyChar == '.' && ((TextBox)sender).Text.Contains("."))
            {
                e.Handled = true;
            }
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            // Check required fields
            if (string.IsNullOrWhiteSpace(txtEmployeeNumber.Text) ||
                string.IsNullOrWhiteSpace(txtFirstname.Text) ||
                string.IsNullOrWhiteSpace(txtBPRateHour.Text) ||
                string.IsNullOrWhiteSpace(txtBPCutOff.Text))
            {
                MessageBox.Show("Please fill in all required fields before calculating.",
                                "Missing Information",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }
        }

        private void txtSSSCont_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void txtPagIbigCont_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void txtTax_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void txtSSSLoan_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void txtPagIbigLoan_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void txtFacultyDeposit_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void txtFacultyLoan_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void txtSalaryLoan_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void txtPhilHealthCont_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }
    }
}
