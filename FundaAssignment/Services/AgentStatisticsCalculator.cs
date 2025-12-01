using FundaAssignment.Models;

namespace FundaAssignment.Services;

/// <summary>
/// Calculates statistics for real estate agents based on their object listings
/// </summary>
public class AgentStatisticsCalculator
{
    /// <summary>
    /// Groups objects by agent and returns the Top N agents with most objects
    /// </summary>
    /// <param name="objects">List of real estate objects to analyze</param>
    /// <param name="topCount">Number of top agents to return (default: 10)</param>
    /// <returns>List of top agents sorted by object count (descending)</returns>
    public List<AgentStats> GetTopAgents(List<Models.Object> objects, int topCount = 10)
    {
        return objects
            .Where(o => !string.IsNullOrEmpty(o.MakelaarNaam)) // Filter out objects without agent name
            .GroupBy(o => new { o.MakelaarId, o.MakelaarNaam })
            .Select(g => new AgentStats
            {
                AgentName = g.Key.MakelaarNaam!,
                ObjectCount = g.Count()
            })
            .OrderByDescending(a => a.ObjectCount)
            .Take(topCount) // Now flexible! Can be 5, 10, 20, whatever you want
            .ToList();
    }

    /// <summary>
    /// Prints the Top N agents table to the console
    /// </summary>
    public void PrintTopAgentsTable(List<AgentStats> topAgents, string title)
    {
        Console.WriteLine("═══════════════════════════════════════════════════════════════════");
        Console.WriteLine($"  {title}");
        Console.WriteLine("═══════════════════════════════════════════════════════════════════");
        Console.WriteLine($"{"Rank",-6} {"Agent Name",-45} {"Count",10}");
        Console.WriteLine("───────────────────────────────────────────────────────────────────");

        for (int i = 0; i < topAgents.Count; i++)
        {
            var agent = topAgents[i];
            Console.WriteLine($"{i + 1,-6} {agent.AgentName,-45} {agent.ObjectCount,10}");
        }

        Console.WriteLine("═══════════════════════════════════════════════════════════════════");
        Console.WriteLine();
    }
}
