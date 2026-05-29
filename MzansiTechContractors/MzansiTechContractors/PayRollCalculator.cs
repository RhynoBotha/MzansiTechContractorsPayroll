using System;
using System.Collections.Generic;
using System.Text;

namespace MzansiTechContractors
{
    //All the payroll logic will be in this class
    public class PayRollCalculator
    {

        const double HOURLYRATE = 950.00;
        const double UIF_DEDUCTION_RATE = 0.01;
        const double MEMBERSHIPFEE = 0.13;

        public double CalculateGrossPay(double hoursWorked) //A method to calculate the gross pay
        {
            double grossPay = hoursWorked * HOURLYRATE;
            return grossPay;
        }

        public double CalculatePAYE(double grossPay, int NumberOfDependents) //A method to work out the paye
        {
            double paye = (grossPay - (grossPay * 0.0575 * NumberOfDependents)) * 0.25;
            return paye;
        }

        public double calculateMembershipFee(double grossPay) //A method to calculate the membership fee
        {
            double membershipFee = grossPay * MEMBERSHIPFEE;
            return membershipFee;
        }

        public double calculateUIFDeduction(double grossPay) // A method to calculate the UIF deduction
        {
            double uif = grossPay * UIF_DEDUCTION_RATE;
            return uif;
        }

        public double calculateNetPay(double grossPay, double paye, double membershipFee, double uif) //A method to calculate the Net Pay
        {
            double netPay = grossPay - (paye + membershipFee + uif);
            return netPay;
        }

    }
}
