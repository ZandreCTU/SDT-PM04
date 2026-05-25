namespace SDT_PM04.Models
{
    public class PayslipDetails
    {
        public string ContractorName { get; set; }
        public double HoursWorked { get; set; }
        public int NumberOfDependents { get; set; }
        public double HourlyRate { get; set; }
        public double GrossPay { get; set; }
        public double UIFDeduction { get; set; }
        public double PAYEDeduction { get; set; }
        public double MembershipFeeDeduction { get; set; }
        public double NetPay { get; set; }

        public PayslipDetails(string contractorName, double hoursWorked, int numberOfDependents,
            double hourlyRate, double grossPay, double uifDeduction, double payeDeduction,
            double membershipFeeDeduction, double netPay)
        {
            ContractorName = contractorName;
            HoursWorked = hoursWorked;
            NumberOfDependents = numberOfDependents;
            HourlyRate = hourlyRate;
            GrossPay = grossPay;
            UIFDeduction = uifDeduction;
            PAYEDeduction = payeDeduction;
            MembershipFeeDeduction = membershipFeeDeduction;
            NetPay = netPay;
        }
    }
}
