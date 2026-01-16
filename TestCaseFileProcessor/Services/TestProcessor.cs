using TestCaseFileProcessor.Models;

namespace TestCaseFileProcessor.Services
{
    public class TestProcessor
    {
        public IEnumerable<string> Process(IEnumerable<TestCase> testCases)
        {
            foreach (var testCase in testCases)
            {
                var result = testCase.Value > 0 ? "Pass" : "Fail";
                yield return $"{testCase.Id},{testCase.Value},{result}";
            }
        }
    }
}
