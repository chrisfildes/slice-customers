using System.Net;
using Host.IntegrationTests.Infrastructure;

namespace Host.IntegrationTests.Hosting;

[Collection(nameof(ApiCollection))]
public class HealthEndpointsTests(ApiFactory factory)
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(30);

    [Fact]
    public async Task Live_ReturnsOk()
    {
        var response = await factory.CreateClient().GetAsync("/health/live", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Ready_BecomesOkWhenTheDatabaseAndBrokerAreUp()
    {
        var client = factory.CreateClient();
        var deadline = DateTime.UtcNow + Timeout;

        while (true)
        {
            var response = await client.GetAsync("/health/ready", TestContext.Current.CancellationToken);
            if (response.StatusCode == HttpStatusCode.OK)
                return;

            if (DateTime.UtcNow > deadline)
            {
                var body = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
                Assert.Fail($"/health/ready was {(int)response.StatusCode} ({body}), expected 200.");
            }

            await Task.Delay(250, TestContext.Current.CancellationToken);
        }
    }
}
