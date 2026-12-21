namespace TelnetSample.Services;

/// <summary>
/// A TCP connection to a remote host. Wraps <see cref="System.Net.Sockets.TcpClient"/> so the controller can be unit tested.
/// </summary>
public interface ITcpConnection
{
	/// <summary>
	/// Gets a value indicating whether the connection is established.
	/// </summary>
	bool Connected { get; }

	/// <summary>
	/// Connects to <paramref name="host"/> on <paramref name="port"/>.
	/// </summary>
	/// <param name="host">The host name or IP address.</param>
	/// <param name="port">The port number.</param>
	/// <param name="cancellationToken">The cancellation token.</param>
	Task ConnectAsync(string host, int port, CancellationToken cancellationToken);
}
