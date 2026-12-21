using System.Net.Sockets;

namespace TelnetSample.Services;

/// <summary>
/// <see cref="ITcpConnection"/> implementation backed by <see cref="TcpClient"/>.
/// </summary>
public sealed class TcpConnection(TcpClient tcpClient) : ITcpConnection
{
	/// <inheritdoc />
	public bool Connected => tcpClient.Connected;

	/// <inheritdoc />
	public Task ConnectAsync(string host, int port, CancellationToken cancellationToken)
		=> tcpClient.ConnectAsync(host, port, cancellationToken).AsTask();
}
