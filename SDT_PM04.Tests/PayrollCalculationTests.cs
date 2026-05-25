using SDT_PM04.Models;
using SDT_PM04.Services;

namespace SDT_PM04.Tests
{
    [TestClass]
    public sealed class PayrollCalculationTests
    {
        private PayrollCalculationService _payrollService;
        public TestContext TestContext { get; set; }

        // Runs before every test method
        [TestInitialize]
        public void Setup()
        {
            _payrollService = new PayrollCalculationService();
        }

        // Runs after every test method
        [TestCleanup]
        public void Cleanup()
        {
            _payrollService = null;
        }

        #region Gross Pay Tests

        [TestMethod]
        [TestCategory("Unit Test")]
        public void CalculatePayslip_10Hours_CalculatesGrossPay()
        {
            // Arrange
            var contractor = new Contractor("John Doe", 10, 0);

            // Act
            var result = _payrollService.CalculatePayslip(contractor);

            // Assert
            Assert.AreEqual(9500, result.GrossPay, "Gross pay should be 10 * 950");

            // Log
            TestContext.WriteLine($"Gross Pay: R{result.GrossPay}");
        }

        [DataTestMethod]
        [TestCategory("Unit Test")]
        [DataRow(10, 9500)]
        [DataRow(20, 19000)]
        [DataRow(50, 47500)]
        [DataRow(100, 95000)]
        public void CalculatePayslip_VariousHours_CalculatesCorrectGrossPay(double hours, double expectedGrossPay)
        {
            // Arrange
            var contractor = new Contractor("Test Contractor", hours, 0);

            // Act
            var result = _payrollService.CalculatePayslip(contractor);

            // Assert
            Assert.AreEqual(expectedGrossPay, result.GrossPay, 0.01, $"Gross pay should be {hours} * 950");

            // Log
            TestContext.WriteLine($"Hours: {hours} | Expected: R{expectedGrossPay} | Actual: R{result.GrossPay}");
        }

        #endregion

        #region UIF Deduction Tests

        [TestMethod]
        [TestCategory("Unit Test")]
        public void CalculatePayslip_UIFDeduction_Is1PercentOfGrossPay()
        {
            // Arrange
            var contractor = new Contractor("Jane Smith", 10, 0);

            // Act
            var result = _payrollService.CalculatePayslip(contractor);

            // Assert
            Assert.AreEqual(95, result.UIFDeduction, 0.01, "UIF should be 1% of gross pay");

            // Log
            TestContext.WriteLine($"UIF Deduction: R{result.UIFDeduction}");
        }

        [DataTestMethod]
        [TestCategory("Unit Test")]
        [DataRow(10, 95)]
        [DataRow(100, 950)]
        [DataRow(200, 1900)]
        public void CalculatePayslip_UIFDeduction_1Percent_Parameterised(double hours, double expectedUIF)
        {
            // Arrange
            var contractor = new Contractor("Test Contractor", hours, 0);

            // Act
            var result = _payrollService.CalculatePayslip(contractor);

            // Assert
            Assert.AreEqual(expectedUIF, result.UIFDeduction, 0.01, "UIF should be 1% of gross pay");

            // Log
            TestContext.WriteLine($"Hours: {hours} | Expected UIF: R{expectedUIF} | Actual: R{result.UIFDeduction}");
        }

        #endregion

        #region PAYE Deduction Tests

        [TestMethod]
        [TestCategory("Unit Test")]
        public void CalculatePayslip_PAYE_NoDependents_Is25PercentOfGrossPay()
        {
            // Arrange
            var contractor = new Contractor("Peter Johnson", 10, 0);

            // Act
            var result = _payrollService.CalculatePayslip(contractor);

            // Assert
            double expectedPAYE = 9500 * 0.25; // 2375
            Assert.AreEqual(expectedPAYE, result.PAYEDeduction, 0.01, "PAYE with 0 dependents should be 25% of gross pay");

            // Log
            TestContext.WriteLine($"PAYE Deduction: R{result.PAYEDeduction}");
        }

        [TestMethod]
        [TestCategory("Unit Test")]
        public void CalculatePayslip_PAYE_WithDependents_DeductsCorrectly()
        {
            // Arrange
            var contractor = new Contractor("Sarah Williams", 100, 1);

            // Act
            var result = _payrollService.CalculatePayslip(contractor);

            // Assert
            // PAYE = (Gross * 0.25) - (Gross * 0.0575 * Dependents * 0.25)
            // = (95000 * 0.25) - (95000 * 0.0575 * 1 * 0.25)
            // = 23750 - 1365.625 = 22384.375
            double expectedPAYE = 22384.375;
            Assert.AreEqual(expectedPAYE, result.PAYEDeduction, 0.01, "PAYE deduction with dependents should account for dependent relief");

            // Log
            TestContext.WriteLine($"PAYE Deduction (with dependents): R{result.PAYEDeduction}");
        }

        [DataTestMethod]
        [TestCategory("Unit Test")]
        [DataRow(100, 0, 23750)]     // (95000 * 0.25) - 0
        [DataRow(100, 1, 22384.375)] // (95000 * 0.25) - (95000 * 0.0575 * 1 * 0.25)
        [DataRow(100, 3, 19653.125)] // (95000 * 0.25) - (95000 * 0.0575 * 3 * 0.25)
        public void CalculatePayslip_PAYE_Parameterised_WithVaryingDependents(double hours, int dependents, double expectedPAYE)
        {
            // Arrange
            var contractor = new Contractor("Test Contractor", hours, dependents);

            // Act
            var result = _payrollService.CalculatePayslip(contractor);

            // Assert
            Assert.AreEqual(expectedPAYE, result.PAYEDeduction, 0.01, $"PAYE should be correct for {dependents} dependents");

            // Log
            TestContext.WriteLine($"Hours: {hours} | Dependents: {dependents} | Expected PAYE: R{expectedPAYE} | Actual: R{result.PAYEDeduction}");
        }

        #endregion

        #region Membership Fee Tests

        [TestMethod]
        [TestCategory("Unit Test")]
        public void CalculatePayslip_MembershipFee_Is13PercentOfGrossPay()
        {
            // Arrange
            var contractor = new Contractor("Mike Brown", 10, 0);

            // Act
            var result = _payrollService.CalculatePayslip(contractor);

            // Assert
            Assert.AreEqual(1235, result.MembershipFeeDeduction, 0.01, "Membership fee should be 13% of gross pay");

            // Log
            TestContext.WriteLine($"Membership Fee: R{result.MembershipFeeDeduction}");
        }

        [DataTestMethod]
        [TestCategory("Unit Test")]
        [DataRow(10, 1235)]
        [DataRow(100, 12350)]
        [DataRow(50, 6175)]
        public void CalculatePayslip_MembershipFee_13Percent_Parameterised(double hours, double expectedFee)
        {
            // Arrange
            var contractor = new Contractor("Test Contractor", hours, 0);

            // Act
            var result = _payrollService.CalculatePayslip(contractor);

            // Assert
            Assert.AreEqual(expectedFee, result.MembershipFeeDeduction, 0.01, "Membership fee should be 13% of gross pay");

            // Log
            TestContext.WriteLine($"Hours: {hours} | Expected Fee: R{expectedFee} | Actual: R{result.MembershipFeeDeduction}");
        }

        #endregion

        #region Net Pay Tests

        [TestMethod]
        [TestCategory("Unit Test")]
        public void CalculatePayslip_NetPay_CalculatedCorrectly()
        {
            // Arrange
            var contractor = new Contractor("Emma Davis", 10, 0);

            // Act
            var result = _payrollService.CalculatePayslip(contractor);

            // Assert
            double expectedNetPay = result.GrossPay - result.UIFDeduction - result.PAYEDeduction - result.MembershipFeeDeduction;
            Assert.AreEqual(expectedNetPay, result.NetPay, 0.01, "Net pay should be gross minus all deductions");

            // Log
            TestContext.WriteLine($"Net Pay: R{result.NetPay}");
        }

        [DataTestMethod]
        [TestCategory("Unit Test")]
        [DataRow(10, 0, 5795)]
        [DataRow(100, 1, 59315.625)]
        [DataRow(50, 3, 31023.4375)]
        public void CalculatePayslip_NetPay_Parameterised(double hours, int dependents, double expectedNetPay)
        {
            // Arrange
            var contractor = new Contractor("Test Contractor", hours, dependents);

            // Act
            var result = _payrollService.CalculatePayslip(contractor);

            // Assert
            Assert.AreEqual(expectedNetPay, result.NetPay, 0.01, $"Net pay incorrect for {hours} hours and {dependents} dependents");

            // Log
            TestContext.WriteLine($"Hours: {hours} | Dependents: {dependents} | Expected Net Pay: R{expectedNetPay} | Actual: R{result.NetPay}");
        }

        [TestMethod]
        [TestCategory("Unit Test")]
        public void CalculatePayslip_NetPay_NeverNegative()
        {
            // Arrange
            var contractor = new Contractor("Test Contractor", 1000, 0);

            // Act
            var result = _payrollService.CalculatePayslip(contractor);

            // Assert
            Assert.IsTrue(result.NetPay >= 0, "Net pay should never be negative");

            // Log
            TestContext.WriteLine($"Net Pay (1000 hours): R{result.NetPay} - Verified as non-negative");
        }

        #endregion

        #region Contractor Data Preservation Tests

        [TestMethod]
        [TestCategory("Unit Test")]
        public void CalculatePayslip_ContractorName_IsPreserved()
        {
            // Arrange
            string expectedName = "Alice Thompson";
            var contractor = new Contractor(expectedName, 25, 2);

            // Act
            var result = _payrollService.CalculatePayslip(contractor);

            // Assert
            Assert.AreEqual(expectedName, result.ContractorName, "Contractor name should be preserved in payslip");

            // Log
            TestContext.WriteLine($"Contractor Name: {result.ContractorName}");
        }

        [TestMethod]
        [TestCategory("Unit Test")]
        public void CalculatePayslip_HoursWorked_IsPreserved()
        {
            // Arrange
            double expectedHours = 37.5;
            var contractor = new Contractor("Test", expectedHours, 1);

            // Act
            var result = _payrollService.CalculatePayslip(contractor);

            // Assert
            Assert.AreEqual(expectedHours, result.HoursWorked, 0.01, "Hours worked should be preserved");

            // Log
            TestContext.WriteLine($"Hours Worked: {result.HoursWorked}");
        }

        [TestMethod]
        [TestCategory("Unit Test")]
        public void CalculatePayslip_NumberOfDependents_IsPreserved()
        {
            // Arrange
            int expectedDependents = 5;
            var contractor = new Contractor("Test", 40, expectedDependents);

            // Act
            var result = _payrollService.CalculatePayslip(contractor);

            // Assert
            Assert.AreEqual(expectedDependents, result.NumberOfDependents, "Number of dependents should be preserved");

            // Log
            TestContext.WriteLine($"Number of Dependents: {result.NumberOfDependents}");
        }

        [TestMethod]
        [TestCategory("Unit Test")]
        public void CalculatePayslip_HourlyRate_IsAlways950()
        {
            // Arrange
            var contractor = new Contractor("Test", 25, 1);

            // Act
            var result = _payrollService.CalculatePayslip(contractor);

            // Assert
            Assert.AreEqual(950.0, result.HourlyRate, 0.01, "Hourly rate should always be R950.00");

            // Log
            TestContext.WriteLine($"Hourly Rate: R{result.HourlyRate}");
        }

        #endregion

        #region Edge Case Tests

        [TestMethod]
        [TestCategory("Unit Test")]
        public void CalculatePayslip_ZeroHours_ReturnsZeroGrossPay()
        {
            // Arrange
            var contractor = new Contractor("Test Contractor", 0, 0);

            // Act
            var result = _payrollService.CalculatePayslip(contractor);

            // Assert
            Assert.AreEqual(0, result.GrossPay, "Zero hours should result in zero gross pay");
            Assert.AreEqual(0, result.NetPay, "Zero hours should result in zero net pay");

            // Log
            TestContext.WriteLine($"Zero Hours Test - Gross Pay: R{result.GrossPay} | Net Pay: R{result.NetPay}");
        }

        [TestMethod]
        [TestCategory("Unit Test")]
        public void CalculatePayslip_MaximumDependents_CalculatesCorrectly()
        {
            // Arrange
            var contractor = new Contractor("Test Contractor", 50, 10);

            // Act
            var result = _payrollService.CalculatePayslip(contractor);

            // Assert
            Assert.IsNotNull(result, "Should calculate successfully with maximum dependents");
            Assert.IsTrue(result.NetPay >= 0, "Net pay should be valid even with maximum dependents");

            // Log
            TestContext.WriteLine($"Maximum Dependents Test - Gross Pay: R{result.GrossPay} | Net Pay: R{result.NetPay}");
        }

        [TestMethod]
        [TestCategory("Unit Test")]
        public void CalculatePayslip_FractionalHours_CalculatesCorrectly()
        {
            // Arrange
            var contractor = new Contractor("Test Contractor", 26.84, 3);

            // Act
            var result = _payrollService.CalculatePayslip(contractor);

            // Assert
            double expectedGrossPay = 26.84 * 950;
            Assert.AreEqual(expectedGrossPay, result.GrossPay, 0.01, "Fractional hours should be handled correctly");

            // Log
            TestContext.WriteLine($"Fractional Hours Test - Gross Pay: R{result.GrossPay}");
        }

        #endregion

        #region Integration Tests

        [TestMethod]
        [TestCategory("Integration")]
        public void CalculatePayslip_FullPayrollCycle_AllFieldsPopulated()
        {
            // Arrange
            var contractor = new Contractor("John Employee", 40, 2);

            // Act
            var result = _payrollService.CalculatePayslip(contractor);

            // Assert
            Assert.IsNotNull(result.ContractorName);
            Assert.IsTrue(result.GrossPay > 0);
            Assert.IsTrue(result.UIFDeduction > 0);
            Assert.IsTrue(result.PAYEDeduction > 0);
            Assert.IsTrue(result.MembershipFeeDeduction > 0);
            Assert.IsTrue(result.NetPay > 0);
            Assert.AreEqual(40, result.HoursWorked);
            Assert.AreEqual(2, result.NumberOfDependents);
            Assert.AreEqual(950, result.HourlyRate);

            // Log
            TestContext.WriteLine("=== FULL PAYROLL CYCLE ===");
            TestContext.WriteLine($"Contractor Name: {result.ContractorName}");
            TestContext.WriteLine($"Hours Worked: {result.HoursWorked}");
            TestContext.WriteLine($"Hourly Rate: R{result.HourlyRate}");
            TestContext.WriteLine($"Number of Dependents: {result.NumberOfDependents}");
            TestContext.WriteLine("--- CALCULATIONS ---");
            TestContext.WriteLine($"Gross Pay: R{result.GrossPay:F2}");
            TestContext.WriteLine($"UIF Deduction: R{result.UIFDeduction:F2}");
            TestContext.WriteLine($"PAYE Deduction: R{result.PAYEDeduction:F2}");
            TestContext.WriteLine($"Membership Fee: R{result.MembershipFeeDeduction:F2}");
            TestContext.WriteLine($"Total Deductions: R{(result.UIFDeduction + result.PAYEDeduction + result.MembershipFeeDeduction):F2}");
            TestContext.WriteLine("--- NET PAY ---");
            TestContext.WriteLine($"Net Pay: R{result.NetPay:F2}");
        }

        #endregion

        // One-time setup for the whole class
        [ClassInitialize]
        public static void ClassSetup(TestContext ctx)
        {
            System.Diagnostics.Debug.WriteLine("PayrollCalculationTests class initialization");
        }

        [ClassCleanup]
        public static void ClassTeardown()
        {
            System.Diagnostics.Debug.WriteLine("PayrollCalculationTests class cleanup");
        }
    }
}
