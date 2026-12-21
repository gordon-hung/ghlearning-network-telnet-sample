using System.Net;

using DnsClient;
using DnsClient.Protocol;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;

using NSubstitute;
using NSubstitute.ExceptionExtensions;

using TelnetSample.Controllers;
using TelnetSample.Services;

namespace TelnetSample.UnitTest.Controllers;

public class TelnetControllerTests
{
	private static TelnetController CreateController() => new()
	{
		ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() }
	};

	private static ILookupClient CreateLookupClient(params string[] ips)
	{
		var answers = ips
			.Select(ip => (DnsResourceRecord)new ARecord(
				new ResourceRecordInfo("example.com.", ResourceRecordType.A, QueryClass.IN, 300, 4),
				IPAddress.Parse(ip)))
			.ToArray();

		var response = Substitute.For<IDnsQueryResponse>();
		response.Answers.Returns(answers);

		var lookupClient = Substitute.For<ILookupClient>();
		lookupClient
			.QueryAsync(Arg.Any<string>(), Arg.Any<QueryType>(), Arg.Any<QueryClass>(), Arg.Any<CancellationToken>())
			.Returns(response);
		return lookupClient;
	}

	[Fact]
	public async Task GetTelnetAsync_WhenConnected_ReturnsSuccessMessage()
	{
		var lookupClient = CreateLookupClient("10.0.0.1");
		var connection = Substitute.For<ITcpConnection>();
		connection.Connected.Returns(true);

		var result = await CreateController().GetTelnetAsync(
			NullLogger<TelnetController>.Instance, lookupClient, connection, "example.com", "A", 443);

		Assert.Equal("正連線到 example.com...開啟到主機的連線， 在連接埠 443: 連線成功", result);
		await connection.Received(1).ConnectAsync("10.0.0.1", 443, Arg.Any<CancellationToken>());
	}

	[Fact]
	public async Task GetTelnetAsync_WhenConnectThrows_ReturnsFailureMessage()
	{
		var lookupClient = CreateLookupClient("10.0.0.1");
		var connection = Substitute.For<ITcpConnection>();
		connection
			.ConnectAsync(Arg.Any<string>(), Arg.Any<int>(), Arg.Any<CancellationToken>())
			.ThrowsAsync(new System.Net.Sockets.SocketException());

		var result = await CreateController().GetTelnetAsync(
			NullLogger<TelnetController>.Instance, lookupClient, connection, "example.com", "A", 8080);

		Assert.Equal("正連線到 example.com...無法開啟到主機的連線， 在連接埠 8080: 連線失敗", result);
	}

	[Fact]
	public async Task GetTelnetAsync_WithIpAddress_ConnectsWithoutDnsLookup()
	{
		var lookupClient = CreateLookupClient();
		var connection = Substitute.For<ITcpConnection>();
		connection.Connected.Returns(true);

		var result = await CreateController().GetTelnetAsync(
			NullLogger<TelnetController>.Instance, lookupClient, connection, "127.0.0.1", "A", 8080);

		Assert.Equal("正連線到 127.0.0.1...開啟到主機的連線， 在連接埠 8080: 連線成功", result);
		await connection.Received(1).ConnectAsync("127.0.0.1", 8080, Arg.Any<CancellationToken>());
		await lookupClient.DidNotReceiveWithAnyArgs().QueryAsync(default!, default, default, default);
	}

	[Fact]
	public async Task GetTelnetAsync_WhenDomainHasNoARecord_ReturnsFailureMessage()
	{
		var lookupClient = CreateLookupClient();
		var connection = Substitute.For<ITcpConnection>();

		var result = await CreateController().GetTelnetAsync(
			NullLogger<TelnetController>.Instance, lookupClient, connection, "missing.example", "A", 443);

		Assert.Equal("正連線到 missing.example...無法開啟到主機的連線， 在連接埠 443: 連線失敗", result);
		await connection.DidNotReceiveWithAnyArgs().ConnectAsync(default!, default, default);
	}
}
