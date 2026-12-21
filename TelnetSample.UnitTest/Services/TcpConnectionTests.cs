using System.Net;
using System.Net.Sockets;

using TelnetSample.Services;

namespace TelnetSample.UnitTest.Services;

public class TcpConnectionTests
{
	[Fact]
	public async Task ConnectAsync_ToListeningPort_IsConnected()
	{
		var listener = new TcpListener(IPAddress.Loopback, 0);
		listener.Start();
		try
		{
			var port = ((IPEndPoint)listener.LocalEndpoint).Port;
			using var client = new TcpClient();
			var connection = new TcpConnection(client);

			Assert.False(connection.Connected);
			await connection.ConnectAsync(IPAddress.Loopback.ToString(), port, CancellationToken.None);

			Assert.True(connection.Connected);
		}
		finally
		{
			listener.Stop();
		}
	}
}
