
using Npgsql;
using Reqnroll;
using Xunit;

namespace PublicTestE2E.E2ETests.StepDefinitions;

[Binding]
public class SampleSteps
{
    private readonly ScenarioContext _scenarioContext;
    private object? _queryResult;

    public SampleSteps(ScenarioContext scenarioContext)
    {
        _scenarioContext = scenarioContext;
    }

    [Given(@"у меня запущен контейнер PostgreSQL")]
    public void ДаныУМеняЗапущенКонтейнерPostgreSQL()
    {
        var connectionString = _scenarioContext["PostgreSqlConnectionString"] as string;
        Assert.NotNull(connectionString);
    }

    [When(@"я выполняю запрос SELECT 1")]
    public async Task КогдаЯВыполняюЗапросSELECT1()
    {
        var connectionString = _scenarioContext["PostgreSqlConnectionString"] as string;
        Assert.NotNull(connectionString);

        await using var conn = new NpgsqlConnection(connectionString);
        await conn.OpenAsync();

        await using var cmd = new NpgsqlCommand("SELECT 1", conn);
        _queryResult = await cmd.ExecuteScalarAsync();
    }

    [Then(@"результат должен быть равен 1")]
    public void ТогдаРезультатДолженБытьРавен1()
    {
        Assert.Equal(1, _queryResult);
    }
}
