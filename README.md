# Funda Assignment - Top 10 Real Estate Agents

A simple, robust C# console application that analyzes real estate listings in Amsterdam using the Funda API. It calculates and displays the Top 10 agents by object count for both the general market and properties with a garden.

## 🚀 Features

- **Robust Data Fetching:** Automatically handles pagination to retrieve the complete dataset
- **Rate Limit Compliant:** Implements smart throttling (max 100 req/min) with a safety buffer to prevent API blocks
- **Resilient:** Includes retry logic with exponential backoff for network failures
- **Clean Architecture:** Separates data fetching (`FundaClient`) from business logic (`AgentStatisticsCalculator`)
- **Flexible:** Supports Top N rankings (not just Top 10)

## 📂 Project Structure

```text
FundaAssignment/
├── Models/
│   ├── FundaApiResponse.cs           # Strongly typed models matching the JSON feed
│   └── AgentStats.cs                 # Agent statistics data model
├── Services/
│   ├── FundaClient.cs                # Handles HTTP, pagination, rate limiting & retries
│   └── AgentStatisticsCalculator.cs  # Pure logic: grouping, counting, and sorting
└── Program.cs                        # Application entry point & workflow orchestration
```

The application will:
1. Fetch all property listings in Amsterdam
2. Display the Top 10 agents table
3. Fetch all property listings in Amsterdam with a garden
4. Display the second Top 10 agents table

**Note:** Due to rate limiting (~667ms between requests), fetching all data takes approximately 2-3 minutes per query.

## 🧠 Design Decisions & Thought Process

### Why a Console Application?
I chose a simple Console App because the requirement is **data processing**, not user interaction. A Web API or GUI would introduce unnecessary complexity (over-engineering) for what is essentially a batch analysis task.

### Why Separate Classes?
I separated `FundaClient` (Infrastructure/Data Fetching) from `AgentStatisticsCalculator` (Domain Logic/Business Rules) following the **Separation of Concerns** principle:
- Makes the code easier to read and understand
- Allows the counting/ranking logic to be unit tested without making real API calls
- Enables reuse of the statistics calculator with different data sources (CSV, database, etc.)

### Rate Limiting Strategy
Instead of complex semaphores or thread pools, I used a calculated `Task.Delay` based on the rate limit:
- **Simple and effective:** Easy to understand and debug
- **Safety buffer:** Uses 90 requests/min instead of 100 to avoid edge cases
- **Sequential fetching:** Chose sequential over parallel requests to strictly control the rate limit and ensure stability

### Technology Choices
- **No 3rd-party libraries:** Stuck to standard .NET libraries (`System.Text.Json`, `HttpClient`) to reduce dependencies and keep the project lightweight
- **Async/Await:** Used throughout for efficient I/O operations without blocking threads

### Security Note
The API key is currently hardcoded for ease of review. In a production environment, I would store this in `appsettings.json`, environment variables, or Azure Key Vault.

## 📊 Example Output

```text
╔═══════════════════════════════════════════════════════════════════╗
║         Funda Top 10 Real Estate Agents - Amsterdam               ║
╚═══════════════════════════════════════════════════════════════════╝

Task 1: Analyzing all objects in Amsterdam...
Fetching data for: /amsterdam/
  Page 1/213 - Found 25 objects
  Page 2/213 - Found 25 objects
  ...
Total objects fetched: 5325

═══════════════════════════════════════════════════════════════════
  TOP 10 AGENTS - AMSTERDAM
═══════════════════════════════════════════════════════════════════
Rank   Agent Name                                          Count
───────────────────────────────────────────────────────────────────
1      Makelaardij Van de Weerd                              150
2      Hoekstra & Van Eck Makelaars                          120
3      Makelaar Amsterdam Centrum                             95
...
```

## 🤖 Transparency & AI Usage

Per the assignment instructions regarding AI transparency:

- **Code Generation:** I used AI (GitHub Copilot/Windsurf) to generate the initial C# model classes (`FundaApiResponse`, `AgentStats`) from the Funda JSON response to avoid manual mapping errors and save time
- **Rate Limiting Logic:** I used AI to help calculate and validate the `Task.Delay` formula to ensure the 100 req/min limit was strictly respected with a safety buffer
- **Documentation:** AI assisted in formatting this README and improving the clarity of explanations

**Core decisions made by me:**
- The architectural separation of concerns (`FundaClient` vs `AgentStatisticsCalculator`)
- The choice of sequential fetching over parallel requests
- The retry logic with exponential backoff
- The overall workflow and error handling strategy

## 🚀 Future Improvements

If this were a production application, I would consider:

- **Configuration Management:** Move the API key to `appsettings.json` or environment variables for better security
- **Logging:** Add structured logging (e.g., Serilog) instead of `Console.WriteLine` for better observability
- **Unit Tests:** Add unit tests for `AgentStatisticsCalculator` to verify the grouping and sorting logic
- **Integration Tests:** Add tests to verify the API contract hasn't changed
- **Caching:** Cache API responses to avoid redundant requests during development/testing
- **Progress Bar:** Add a visual progress indicator for long-running operations
- **Parallel Fetching:** Implement controlled parallel requests with a semaphore to speed up data fetching while respecting rate limits
