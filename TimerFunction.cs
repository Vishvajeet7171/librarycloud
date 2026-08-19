using System.Data.SqlClient;
using System.Text;
using System.Text.Json;
using Azure.Storage.Queues;
using Infrastructure.Security;
using Microsoft.Azure.Functions.Worker;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

public class OverdueCheckFunction
{
	private readonly string _connectionString;
	private readonly string _queueConn;
	private readonly KeyVaultService _keyvault;

	public OverdueCheckFunction(KeyVaultService keyVault )
	{

		_queueConn = keyVault.GetSecret("QueueConnectionString");
		_keyvault = keyVault;
	}
	public SqlConnection GetConnection()
	{
		var connectionString = _keyvault.GetSecret("SqlConnectionString");
		return new SqlConnection(connectionString);
	}


	[Function("CheckOverdueBooks")]
	public async Task Run(
		[TimerTrigger("*/10 * * * * *")] TimerInfo timer, // every 30 min
		FunctionContext context)
	{
		var log = context.GetLogger("OverdueCheck");

		using var conn = GetConnection();
		await conn.OpenAsync();

		var cmd = new SqlCommand(
			@"SELECT br.MemberId, m.Email, br.BookId, bk.Title, br.BorrowDate
              FROM BorrowRecords br
              JOIN Members m ON br.MemberId = m.Id
              JOIN Books bk ON br.BookId = bk.Id
              WHERE br.ReturnDate IS NULL", conn);

		var reader = await cmd.ExecuteReaderAsync();

		var queue = new QueueClient(_queueConn, "overdueue");
		await queue.CreateIfNotExistsAsync();

		while (await reader.ReadAsync())
		{
			var borrowDate = (DateTime)reader["BorrowDate"];

			if ((DateTime.UtcNow - borrowDate).TotalDays <= 1)
			{
				var message = new
				{
					MemberEmail = reader["Email"].ToString(),
					BookTitle = reader["Title"].ToString(),
					BorrowDate = borrowDate,
					Message = "Book overdue - please return"
				};

				var json = JsonSerializer.Serialize(message);

				await queue.SendMessageAsync(
					Convert.ToBase64String(
						Encoding.UTF8.GetBytes(json)));
			}
		}
	}
}
