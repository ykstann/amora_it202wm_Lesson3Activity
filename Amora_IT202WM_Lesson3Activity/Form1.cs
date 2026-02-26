using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Surname_Section_Lesson3Activity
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

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbProgram.Items.Add("BS Information Technology");
            cmbProgram.Items.Add("BS Computer Engineering");
            cmbProgram.Items.Add("BS Electrical Engineering");
            cmbProgram.Items.Add("BS Computer Science");
            cmbProgram.Items.Add("BS Mechanical Engineering");
            cmbProgram.Items.Add("BS Industrial Engineering");
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click_1(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void txtCiscoFee_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmbProgram_SelectedIndexChanged(object sender, EventArgs e)
        {
          
        }

        private void txtTotal_TextChanged(object sender, EventArgs e)
        {
            double totalUnits = Convert.ToDouble(txtCred1.Text) + Convert.ToDouble(txtCred2.Text) +
                    Convert.ToDouble(txtCred3.Text) + Convert.ToDouble(txtCred4.Text) +
                    Convert.ToDouble(txtCred5.Text) + Convert.ToDouble(txtCred6.Text) +
                    Convert.ToDouble(txtCred7.Text);
            txtTotalCreditUnit.Text = totalUnits.ToString();
        }

        private void btnClearStudent_Click(object sender, EventArgs e)
        {
            txtStudentName.Clear();
            txtStudentNo.Clear();
            cmbProgram.SelectedIndex = -1;
            cmbScholar.SelectedIndex = -1;
        }

        private void btnClearSchedule_Click(object sender, EventArgs e)
        {
            txtCode1.Clear(); txtSec1.Clear(); txtDescrip1.Clear(); txtLab1.Clear(); txtCred1.Clear(); txtTime1.Clear(); txtDay1.Clear(); txtRoom1.Clear();
            txtCode2.Clear(); txtSec2.Clear(); txtDescrip2.Clear(); txtLab2.Clear(); txtCred2.Clear(); txtTime2.Clear(); txtDay2.Clear(); txtRoom2.Clear();
            txtCode3.Clear(); txtSec3.Clear(); txtDescrip3.Clear(); txtLab3.Clear(); txtCred3.Clear(); txtTime3.Clear(); txtDay3.Clear(); txtRoom3.Clear();
            txtCode4.Clear(); txtSec4.Clear(); txtDescrip4.Clear(); txtLab4.Clear(); txtCred4.Clear(); txtTime4.Clear(); txtDay4.Clear(); txtRoom4.Clear();
            txtCode5.Clear(); txtSec5.Clear(); txtDescrip5.Clear(); txtLab5.Clear(); txtCred5.Clear(); txtTime5.Clear(); txtDay5.Clear(); txtRoom5.Clear();
            txtCode6.Clear(); txtSec6.Clear(); txtDescrip6.Clear(); txtLab6.Clear(); txtCred6.Clear(); txtTime6.Clear(); txtDay6.Clear(); txtRoom6.Clear();
            txtCode7.Clear(); txtSec7.Clear(); txtDescrip7.Clear(); txtLab7.Clear(); txtCred7.Clear(); txtTime7.Clear(); txtDay7.Clear(); txtRoom7.Clear();
        }

        private void btnCompute_Click(object sender, EventArgs e)
        {
            const double lecRate = 1500.00, labRate = 2500.00;
            const double ciscoFee = 4500.00, bookletFee = 450.00, sapFee = 2000.00, downpayment = 8000.00;

            var lecBoxes = new[] { txtLec1, txtLec2, txtLec3, txtLec4, txtLec5, txtLec6, txtLec7 };
            var labBoxes = new[] { txtLab1, txtLab2, txtLab3, txtLab4, txtLab5, txtLab6, txtLab7 };

            double totalLec = lecBoxes.Sum(t => double.TryParse(t.Text, out double v) ? v : 0);
            double totalLab = labBoxes.Sum(t => double.TryParse(t.Text, out double v) ? v : 0);

            double tuition = totalLec * lecRate;
            double labFee = totalLab * labRate;
            double totalMisc = labFee + ciscoFee + sapFee + bookletFee;
            double grandTotal = tuition + totalMisc;
            double installment = (grandTotal - downpayment) / 3;

            txtTotalTuitionFee.Text = tuition.ToString("N2");
            txtCompLabFee.Text = labFee.ToString("N2");
            txtCiscoFee.Text = ciscoFee.ToString("N2");
            txtSapFee.Text = sapFee.ToString("N2");
            txtBookletFee.Text = bookletFee.ToString("N2");
            txtMiscFees.Text = totalMisc.ToString("N2");
            txtGrandTotal.Text = grandTotal.ToString("N2");
            txtDownpayment.Text = downpayment.ToString("N2");
            txt1stInstallment.Text = installment.ToString("N2");
            txt2ndInstallment.Text = installment.ToString("N2");
            txt3rdInstallment.Text = installment.ToString("N2");
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
