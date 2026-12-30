using NUnit.Framework;
using System.Collections;
using System.Globalization;

namespace Loans.Tests
{
    public class MonthlyRepaymentCsvData
    {
        public static IEnumerable GetTestCases(string csvFileName)
        {
            var csvLines = File.ReadAllLines(csvFileName);

            var testCases = new List<TestCaseData>();

            foreach (var line in csvLines)
            {
                string[] values = line.Replace(" ", "").Split(',');

                decimal principal = decimal.Parse(values[0], NumberStyles.Number, CultureInfo.InvariantCulture);
                decimal interestRate = decimal.Parse(values[1], NumberStyles.Number, CultureInfo.InvariantCulture);
                int termInYears = int.Parse(values[2], CultureInfo.InvariantCulture);
                decimal expectedRepayment = decimal.Parse(values[3], NumberStyles.Number, CultureInfo.InvariantCulture);

                testCases.Add(new TestCaseData(principal, interestRate, termInYears, expectedRepayment));
            }

            return testCases;
        }
    }
}