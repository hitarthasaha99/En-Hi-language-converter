using LanguageConverter.AI;
using LanguageConverter.Extractor;
using LanguageConverter.Resources;

const string RAZOR_ROOT = @"C:\BlazorApp\";
const string RESX_OUTPUT = @"C:\Users\hitartha.saha\source\repos\LanguageConverter\Resources\SharedResources.resx";
const string HINDI_RESX_PATH = @"C:\Users\hitartha.saha\source\repos\LanguageConverter\Resources\SharedResources.hi.resx";

Console.WriteLine("🔍 Scanning Razor files...");

var scanner = new RazorScanner();
var razorFiles = scanner.GetRazorFiles(RAZOR_ROOT);

var registry = new ResourceKeyRegistry();

var extractor = new RazorStringExtractor(registry);
var extracted = extractor.Extract(razorFiles);

//var rewriter = new RazorRewriter();
//rewriter.Rewrite(extracted);

var resxWriter = new ResxWriter();
resxWriter.Write(RESX_OUTPUT, extracted);

Console.WriteLine($"✔ Completed. {extracted.Count} strings localized.");
Console.Write("Start AI translation using local LLM? (Y/n): ");
if (Console.ReadLine()?.ToLower() != "n")
{
    var llmClient = new LlmClient();

    Console.WriteLine("🔌 Checking LM Studio availability...");

    if (!await llmClient.IsAvailableAsync())
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("✖ LM Studio API not available.");
        Console.ResetColor();

        Console.WriteLine();
        Console.WriteLine("Please ensure:");
        Console.WriteLine("1. LM Studio is running");
        Console.WriteLine("2. A model is loaded");
        Console.WriteLine("3. Local server is started (Port 1234)");
        Console.WriteLine();
        Console.WriteLine("Translation step skipped.");

        return;
    }

    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("✔ LM Studio is available.");
    Console.ResetColor();

    // Continue translation
    var source = extracted
        .DistinctBy(x => x.ResourceKey)
        .ToDictionary(x => x.ResourceKey, x => x.OriginalText);

    var translator = new LanguageConverter.AI.TranslationService();
    var hindi = await translator.TranslateAsync(source);

    resxWriter.WriteHindi(HINDI_RESX_PATH, hindi);

    Console.WriteLine("✔ Hindi translation completed.");
}