using SDT_PM04.Models;

namespace SDT_PM04.Services
{
    public class PayrollCalculationService
    {
        private const double HOURLY_RATE = 950.00;
        private const double UIF_RATE = 0.01;
        private const double MEMBERSHIP_FEE_RATE = 0.13;
        private const double DEPENDENT_DEDUCTION_RATE = 0.0575;
        private const double PAYE_RATE = 0.25;

        public PayslipDetails CalculatePayslip(Contractor contractor)
        {
            // Calculate Gross Pay
            double grossPay = contractor.HoursWorked * HOURLY_RATE;

            // Calculate UIF Deduction (1% of gross pay)
            double uifDeduction = grossPay * UIF_RATE;

            // Calculate PAYE Deduction
            // PAYE = (Gross Pay - (Gross Pay × 0.0575 × Dependents)) × 25%
            double taxableIncome = grossPay - (grossPay * DEPENDENT_DEDUCTION_RATE * contractor.NumberOfDependents);
            double payeDeduction = taxableIncome * PAYE_RATE;

            // Calculate Membership Fee (13% of gross pay)
            double membershipFeeDeduction = grossPay * MEMBERSHIP_FEE_RATE;

            // Calculate Net Pay
            double netPay = grossPay - uifDeduction - payeDeduction - membershipFeeDeduction;

            return new PayslipDetails(
                contractor.Name,
                contractor.HoursWorked,
                contractor.NumberOfDependents,
                HOURLY_RATE,
                grossPay,
                uifDeduction,
                payeDeduction,
                membershipFeeDeduction,
                netPay
            );
        }
    }
}
