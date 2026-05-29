using System;
using System.Globalization;
using System.Windows.Forms;
namespace MzansiTechContractors
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            //CALCULATE BUTTON


            CultureInfo saCulture = new CultureInfo("en-ZA"); //Using rands for easy conversion for my ToString

            if (string.IsNullOrWhiteSpace(txtName.Text)) //Check if the contractor name is empty
            {
                MessageBox.Show("Contractor name cannot be empty.");
                return;
            }

            if (!double.TryParse(txtHours.Text, out double hours) || hours < 0)
            {
                MessageBox.Show("Please enter a valid, positive number for hours worked.");
                return;
            }

            if (!int.TryParse(txtDependants.Text, out int dependants) || dependants < 0 || dependants > 10)
            {
                MessageBox.Show("The dependants must be a valid number between 0 and 10");
                return;
            }

            PayRollCalculator calculator = new PayRollCalculator(); //Instantiate the object

            //Input 
            string name = txtName.Text;
            double Hours = Convert.ToDouble(txtHours.Text);
            int Dependants = Convert.ToInt32(txtDependants.Text);

            //Calculations
            double gross = calculator.CalculateGrossPay(Hours);
            double paye = calculator.CalculatePAYE(gross, Dependants);
            double UIF = calculator.calculateUIFDeduction(gross);
            double membershipFee = calculator.calculateMembershipFee(gross);
            double totalDeductions = paye + UIF + membershipFee;
            double netPay = calculator.calculateNetPay(gross, paye, membershipFee, UIF);

            //Output
            txtGrossPay.Text = gross.ToString("C", saCulture);
            txtPaye.Text = paye.ToString("C", saCulture);
            txtUIF.Text = UIF.ToString("C", saCulture);
            txtmembership.Text = membershipFee.ToString("C", saCulture);
            txtTotalDeduct.Text = totalDeductions.ToString("C", saCulture);
            txtNetPay.Text = netPay.ToString("C", saCulture);


        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
        }

        private void button3_Click(object sender, EventArgs e)
        {
            //Exit Button
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //RESET BUTTON
            txtName.Clear();
            txtHours.Clear();
            txtDependants.Clear();
            txtGrossPay.Clear();
            txtPaye.Clear();
            txtUIF.Clear();
            txtmembership.Clear();
            txtTotalDeduct.Clear();
            txtNetPay.Clear();
            txtName.Focus();
        }
    }
}
