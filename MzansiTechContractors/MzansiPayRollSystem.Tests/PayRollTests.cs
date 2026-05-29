using Microsoft.VisualStudio.TestTools.UnitTesting;
using MzansiTechContractors;

namespace MzansiPayRollSystem.Tests
{
    [TestClass]
    public class PayrollTests
    {
        private PayRollCalculator _calculator;

        [TestInitialize]
        public void Setup()
        {
            _calculator = new PayRollCalculator();
        }

        [TestMethod]
        [TestCategory("Unit Testing")] // Required by rubric
        public void TestGrossPay()
        {
            double actual = _calculator.CalculateGrossPay(100);
            Assert.AreEqual(95000.00, actual); //
        }

        [TestMethod]
        [TestCategory("Unit Testing")] //
        public void TestUIF()
        {
            double actual = _calculator.calculateUIFDeduction(95000.00);
            Assert.AreEqual(950.00, actual); //
        }

        [TestMethod]
        [TestCategory("Unit Testing")] //
        public void TestMembershipFee()
        {
            double actual = _calculator.calculateMembershipFee(95000.00);
            Assert.AreEqual(12350.00, actual); //
        }

        [TestMethod]
        [TestCategory("Unit Testing")] //
        public void TestPAYE()
        {
            double actual = _calculator.CalculatePAYE(95000.00, 1);
            Assert.AreEqual(22384.375, actual); //
        }

        [TestMethod]
        [TestCategory("Unit Testing")] //
        public void TestNetPay()
        {
            double actual = _calculator.calculateNetPay(95000.00, 950.00, 22384.375, 12350.00);
            Assert.AreEqual(59315.625, actual); //
        }
    }
}
