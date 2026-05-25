using SDT_PM04.Models;
using SDT_PM04.Services;

namespace SDT_PM04.UI
{
    public partial class ContractorPayrollForm : Form
    {
        private readonly PayrollCalculationService _payrollService;

        public ContractorPayrollForm()
        {
            InitializeComponent();
            _payrollService = new PayrollCalculationService();
            ClearOutputFields();
        }

        private void CalculateButton_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate inputs
                if (!ValidateInputs(out string name, out double hoursWorked, out int dependents))
                {
                    return;
                }

                // Create contractor object
                var contractor = new Contractor(name, hoursWorked, dependents);

                // Calculate payslip
                var payslip = _payrollService.CalculatePayslip(contractor);

                // Display results
                DisplayPayslip(payslip);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ResetButton_Click(object sender, EventArgs e)
        {
            ContractorNameTextBox.Clear();
            HoursWorkedTextBox.Clear();
            DependentsTextBox.Clear();
            ClearOutputFields();
            ContractorNameTextBox.Focus();
        }

        private void ExitButton_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private bool ValidateInputs(out string name, out double hoursWorked, out int dependents)
        {
            name = string.Empty;
            hoursWorked = 0;
            dependents = 0;

            // Validate contractor name
            name = ContractorNameTextBox.Text.Trim();
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Please enter a contractor name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                ContractorNameTextBox.Focus();
                return false;
            }

            // Validate hours worked
            if (!double.TryParse(HoursWorkedTextBox.Text, out hoursWorked) || hoursWorked < 0)
            {
                MessageBox.Show("Please enter a valid number of hours worked.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                HoursWorkedTextBox.Focus();
                return false;
            }

            // Validate number of dependents
            if (!int.TryParse(DependentsTextBox.Text, out dependents) || dependents < 0 || dependents > 10)
            {
                MessageBox.Show("Please enter a valid number of dependents.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                DependentsTextBox.Focus();
                return false;
            }

            return true;
        }

        private void DisplayPayslip(PayslipDetails payslip)
        {
            GrossPayValueLabel.Text = $"R{payslip.GrossPay:F2}";
            PAYEValueLabel.Text = $"R{payslip.PAYEDeduction:F2}";
            UIFValueLabel.Text = $"R{payslip.UIFDeduction:F2}";
            MembershipFeeValueLabel.Text = $"R{payslip.MembershipFeeDeduction:F2}";

            double totalDeductions = payslip.UIFDeduction + payslip.PAYEDeduction + payslip.MembershipFeeDeduction;
            TotalDeductionsValueLabel.Text = $"R{totalDeductions:F2}";

            NetPayValueLabel.Text = $"R{payslip.NetPay:F2}";
        }

        private void ClearOutputFields()
        {
            GrossPayValueLabel.Text = "";
            PAYEValueLabel.Text = "";
            UIFValueLabel.Text = "";
            MembershipFeeValueLabel.Text = "";
            TotalDeductionsValueLabel.Text = "";
            NetPayValueLabel.Text = "";
        }
    }
}
