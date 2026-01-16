namespace TestCaseFileProcessor.Models
{
    public class TestCase
    {
        public string Id { get; set; }
        public int Value { get; set; }

        public TestCase(string id, int value)
        {
            Id = id;
            Value = value;
        }
    }
}
