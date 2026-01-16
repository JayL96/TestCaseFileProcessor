using TestCaseFileProcessor.Services;

Console.WriteLine("Test Case File Processor");
Console.WriteLine("------------------------");

try
{
    var fileService = new FileService();
    var processor = new TestProcessor();

    // Using relative paths
    var inputPath = Path.Combine("Input", "testcases.txt");
    var outputPath = Path.Combine("Output", "results.txt");

    var testCases = fileService.ReadTestCases(inputPath);
    var results = processor.Process(testCases);

    fileService.WriteResults(outputPath, results);

    Console.WriteLine($"Done. Results written to: {outputPath}");
}
catch (Exception ex)
{
    Console.WriteLine($"An error has occurred: {ex.Message}");
}