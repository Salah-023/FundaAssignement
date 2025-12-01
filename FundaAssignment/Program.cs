using FundaAssignment.Services;

namespace FundaAssignment;

/// <summary>
/// Funda Assignment: Top 10 Real Estate Agents in Amsterdam
/// </summary>
class Program
{
    private const string ApiKey = "76666a29898f491480386d966b75f949";

    static async Task Main(string[] args)
    {
        Console.WriteLine("╔═══════════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║         Funda Top 10 Real Estate Agents - Amsterdam               ║");
        Console.WriteLine("╚═══════════════════════════════════════════════════════════════════╝");
        Console.WriteLine();

        try
        {
            // Initialize services
            var client = new FundaClient(ApiKey);
            var statisticsCalculator = new AgentStatisticsCalculator();

            // Task 1: Top 10 agents in Amsterdam
            Console.WriteLine("Task 1: Analyzing all objects in Amsterdam...");
            var amsterdamObjects = await client.FetchAllObjectsAsync("/amsterdam/");
            var top10Amsterdam = statisticsCalculator.GetTopAgents(amsterdamObjects, topCount: 10);
            statisticsCalculator.PrintTopAgentsTable(top10Amsterdam, "TOP 10 AGENTS - AMSTERDAM");

            // Task 2: Top 10 agents in Amsterdam with garden (tuin)
            Console.WriteLine("Task 2: Analyzing objects in Amsterdam with garden...");
            var amsterdamTuinObjects = await client.FetchAllObjectsAsync("/amsterdam/tuin/");
            var top10AmsterdamTuin = statisticsCalculator.GetTopAgents(amsterdamTuinObjects, topCount: 10);
            statisticsCalculator.PrintTopAgentsTable(top10AmsterdamTuin, "TOP 10 AGENTS - AMSTERDAM WITH GARDEN");

            Console.WriteLine("Analysis complete! ✓");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n ERROR: {ex.Message}");
            Console.WriteLine($"Stack trace: {ex.StackTrace}");
            Environment.Exit(1);
        }
    }
}
