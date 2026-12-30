using NUnit.Framework;
using System.Collections;

namespace Loans.Tests
{
    public class MonthlyRepaymentTestDataWithReturn
    {
        public static IEnumerable TestCases
        {
            get
            {
                yield return new TestCaseData(200_000, 6.5, 30).Returns(1264.14);
                yield return new TestCaseData(200_000, 10, 30).Returns(1755.14);
                yield return new TestCaseData(500_000, 10, 30).Returns(4387.86);
            }
        }
    }
}