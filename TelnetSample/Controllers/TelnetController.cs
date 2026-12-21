using System.Net;
using DnsClient;
using Microsoft.AspNetCore.Mvc;

using TelnetSample.Services;

namespace TelnetSample.Controllers;
[Route("api/[controller]")]
[ApiController]
public class TelnetController : ControllerBase
{
	/// <summary>
	/// Gets the telnet asynchronous.
	/// </summary>
	/// <param name="logger">The logger.</param>
	/// <param name="lookupClient">The lookup client.</param>
	/// <param name="tcpConnection">The TCP connection.</param>
	/// <param name="domain">The domain.</param>
	/// <param name="queryType">Type of the query.</param>
	/// <param name="port">The port.</param>
	/// <returns></returns>
	/// <exception cref="System.ArgumentException"></exception>
	[HttpGet("{domain}")]
	public async ValueTask<string> GetTelnetAsync(
		[FromServices] ILogger<TelnetController> logger,
		[FromServices] ILookupClient lookupClient,
		[FromServices] ITcpConnection tcpConnection,
		string domain = "google.com",
		[FromQuery] string queryType = "A",
		[FromQuery] int port = 443)
	{
		try
		{
			// An IP address literal is used directly; anything else is resolved through DNS first.
			if (!IPAddress.TryParse(domain, out var ipAddress))
			{
				var result = await lookupClient.QueryAsync(
					query: domain,
					queryType: (QueryType)Enum.Parse(typeof(QueryType), queryType),
					cancellationToken: HttpContext.RequestAborted)
					.ConfigureAwait(false);

				if (!IPAddress.TryParse(result.Answers.ARecords()?.FirstOrDefault()?.Address.ToString(), out ipAddress))
					throw new ArgumentException(string.Format("{0} is not a valid IP address.", domain));
			}

			await tcpConnection.ConnectAsync(ipAddress.ToString(), port, HttpContext.RequestAborted)
				.ConfigureAwait(false);

			var timeoutCount = 0;
			var timeoutMaxCount = 15;
			do
			{
				if (tcpConnection.Connected)
				{
					return string.Format("正連線到 {0}...開啟到主機的連線， 在連接埠 {1}: 連線成功", domain, port);
				}

				logger.LogWarning("{logWarning}", string.Format("[PORT] {0}:{1} 等待連線{2}秒", domain, port, timeoutCount));

				timeoutCount++;

				await Task.Delay(
				delay: TimeSpan.FromSeconds(1),
					cancellationToken: HttpContext.RequestAborted)
					.ConfigureAwait(false);
			} while (timeoutCount < timeoutMaxCount && !tcpConnection.Connected);

			// show result
			return string.Format("正連線到 {0}...無法開啟到主機的連線， 在連接埠 {1}: 逾時連線{2}秒", domain, port, timeoutMaxCount);
		}
		catch
		{
			return string.Format("正連線到 {0}...無法開啟到主機的連線， 在連接埠 {1}: 連線失敗", domain, port);
		}
	}
}
