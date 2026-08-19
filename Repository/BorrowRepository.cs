using System.Data.SqlClient;
using Infrastructure.Security;
using LibraryManagement.Models;

using Microsoft.Extensions.Configuration;

namespace LibraryManagement.Repositories;

public class BorrowRepository
{
	private readonly string _connectionString;
	private readonly KeyVaultService _keyvault;

	public BorrowRepository( KeyVaultService keyvault)
	{
		
		_keyvault = keyvault;
	}
	public SqlConnection GetConnection()
	{
		var connectionString = _keyvault.GetSecret("SqlConnectionString");
		return new SqlConnection(connectionString);
	}

	public async Task<BorrowRecord?> GetActiveBorrow(int memberId, int bookId)
	{
		using var conn = GetConnection();
	await conn.OpenAsync();

		var cmd = new SqlCommand(
		@"SELECT TOP 1 * FROM BorrowRecords
          WHERE MemberId=@memberId
          AND BookId=@bookId
          AND ReturnDate IS NULL", conn);

		cmd.Parameters.AddWithValue("@memberId", memberId);
		cmd.Parameters.AddWithValue("@bookId", bookId);

		var reader = await cmd.ExecuteReaderAsync();

		if (await reader.ReadAsync())
		{
			return new BorrowRecord
			{
				Id = (int)reader["Id"],
				MemberId = (int)reader["MemberId"],
				BookId = (int)reader["BookId"],
				BorrowDate = (DateTime)reader["BorrowDate"]
			};
		}

		return null;
	}

	public async Task ReturnBook(int borrowId)
	{
		using var conn = GetConnection();
		await conn.OpenAsync();

		var cmd = new SqlCommand(
		@"UPDATE BorrowRecords
          SET ReturnDate = @date
          WHERE Id = @id", conn);

		cmd.Parameters.AddWithValue("@date", DateTime.UtcNow);
		cmd.Parameters.AddWithValue("@id", borrowId);

		await cmd.ExecuteNonQueryAsync();
	}
}
