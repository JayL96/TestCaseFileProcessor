using TestCaseFileProcessor.Models;

namespace TestCaseFileProcessor.Services
{
    public class FileService
    {
        public List<TestCase> ReadTestCases(string path)
        {
            if (!File.Exists(path))
                throw new FileNotFoundException($"Input file not found: {path}");

            var testCases = new List<TestCase>();

            foreach (var line in File.ReadAllLines(path))
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                var parts = line.Split(',', StringSplitOptions.TrimEntries);

                if (parts.Length != 2)
                    continue;

                if (!int.TryParse(parts[1], out var value))
                    continue;

                testCases.Add(new TestCase(parts[0], value));
            }

            return testCases;
        }

        public void WriteResults(string path, IEnumerable<string> results)
        {
            var dir = Path.GetDirectoryName(path);
            if (!string.IsNullOrWhiteSpace(dir))
                Directory.CreateDirectory(dir);

            File.WriteAllLines(path, results);
        }
    }

}
