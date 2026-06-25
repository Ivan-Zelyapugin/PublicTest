
using Reqnroll;
using Testcontainers.PostgreSql;

namespace PublicTestE2E.E2ETests.Infrastructure;

[Binding]
public class Hooks
{
    private static PostgreSqlContainer? _postgreSqlContainer;

    [BeforeTestRun]
    public static async Task BeforeTestRun()
    {
        // Создаем контейнер с понятным именем (Testcontainers добавит случайный суффикс для безопасности)
        _postgreSqlContainer = new PostgreSqlBuilder("postgres:16")
            .WithName("public-test-e2e-postgres")
            .WithDatabase("testdb")
            .WithUsername("testuser")
            .WithPassword("testpass")
            .Build();

        await _postgreSqlContainer.StartAsync();
    }

    [AfterTestRun]
    public static async Task AfterTestRun()
    {
        if (_postgreSqlContainer != null)
        {
            await _postgreSqlContainer.StopAsync();
            await _postgreSqlContainer.DisposeAsync();
        }
    }

    [BeforeScenario]
    public void BeforeScenario(ScenarioContext scenarioContext)
    {
        if (_postgreSqlContainer != null)
        {
            scenarioContext["PostgreSqlConnectionString"] = _postgreSqlContainer.GetConnectionString();
        }
    }
}
