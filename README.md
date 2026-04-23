# Hacker News Best Stories API

A RESTful API built with **ASP.NET Core** that retrieves the details of the best `n` stories from the Hacker News API, ranked by their score in descending order.

## How to Run

1.  **Prerequisites:** Ensure you have the [.NET SDK](https://microsoft.com) installed (version 8.0 or 9.0).
2.  **Clone the repository:**
    ```bash
    git clone https://github.com
    cd best-stories-hacker-news/BestStoriesApi
    ```
3.  **Run the application:**
    ```bash
    dotnet run
    ```
4.  **Access the API:**
    - **Swagger UI:** `http://localhost:5180/swagger`
    - **API Endpoint:** `http://localhost:5180/api/best-stories/{n}` (e.g., `/api/best-stories/10`)

## Technical Stack

-   **ASP.NET Core (Minimal APIs):** Chosen for high performance and low overhead.
-   **IMemoryCache:** To prevent overloading the Hacker News API.
-   **HttpClientFactory:** For efficient connection pooling and socket management.
-   **System.Text.Json:** For high-performance JSON serialization/deserialization.

## Assumptions and Design Decisions

### Efficiency and Scalability
The challenge required the API to handle large numbers of requests without risking overloading the source API. To achieve this, I implemented:

1.  **In-Memory Caching:** Results are cached for 5 minutes. This ensures that thousands of requests for the same "best stories" only trigger one batch of calls to Hacker News, drastically reducing network traffic.
2.  **Asynchronous Parallelism:** Since the Hacker News API requires a separate call for each story ID, I used `Task.WhenAll` to fetch story details concurrently, significantly improving response times compared to sequential processing.
3.  **Concurrency Control:** I implemented a `SemaphoreSlim` to limit the number of simultaneous outgoing HTTP requests, preventing socket exhaustion on the host machine.

### Data Handling
-   **Time Conversion:** Unix timestamps from the source are converted to ISO 8601 `DateTime` format as per specifications.
-   **Formatting:** Field names (e.g., `commentCount`, `postedBy`) were mapped exactly to the required output schema.

## Future Enhancements

Given more time, I would implement:
1.  **Distributed Caching (Redis):** To ensure cache consistency across multiple API instances in a load-balanced environment.
2.  **Resilience Patterns (Polly):** Adding Retry, Timeout, and Circuit Breaker policies to handle transient failures from the Firebase API.
3.  **Structured Logging:** Integrating Serilog or Application Insights for better observability and performance monitoring.
4.  **Unit & Integration Tests:** Adding xUnit and Moq to validate the sorting logic and the API's resilience.
