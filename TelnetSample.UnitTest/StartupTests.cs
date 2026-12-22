using DnsClient;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using TelnetSample.Services;

namespace TelnetSample.UnitTest;

public class StartupTests
{
	[Fact]
	public async Task Healthz_ReturnsHealthy()
	{
		await using var factory = new IsolatedAppFactory();
		using var client = factory.CreateClient();

		Assert.Equal("Healthy", await client.GetStringAsync("/healthz"));
	}

	[Fact]
	public async Task Swagger_DescribesTheEndpoint()
	{
		await using var factory = new IsolatedAppFactory();
		using var client = factory.CreateClient();

		var document = await client.GetStringAsync("/swagger/v1/swagger.json");

		Assert.Contains("/api/Telnet/{domain}", document, StringComparison.OrdinalIgnoreCase);
	}

	[Fact]
	public async Task Telnet_WaitsUntilTheConnectionIsReported()
	{
		var connection = Substitute.For<ITcpConnection>();
		connection.Connected.Returns(false, true);
		await using var factory = new IsolatedAppFactory(services => services
			.AddSingleton(connection)
			.AddSingleton(Substitute.For<ILookupClient>()));
		using var client = factory.CreateClient();

		using var response = await client.GetAsync("/api/telnet/192.0.2.1?port=8443");

		Assert.True(response.IsSuccessStatusCode);
		await connection.Received(1).ConnectAsync("192.0.2.1", 8443, Arg.Any<CancellationToken>());
		_ = connection.Received(2).Connected;
	}

	[Fact]
	public async Task Services_ResolveToTheRealImplementations()
	{
		await using var factory = new IsolatedAppFactory();
		using var scope = factory.Services.CreateScope();

		Assert.IsType<TcpConnection>(scope.ServiceProvider.GetRequiredService<ITcpConnection>());
	}
}
