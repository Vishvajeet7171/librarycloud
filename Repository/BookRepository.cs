using System.Data.SqlClient;
using Infrastructure.Security;
using LibraryManagement.Models;
using Microsoft.Extensions.Configuration;

namespace LibraryManagement.Repositories;

public class BookRepository

{
	private readonly KeyVaultService _keyvault;

	

	public BookRepository(KeyVaultService keyVault)
	{
		_keyvault = keyVault;

		
	}
	 public SqlConnection GetConnection()
	{
		var connectionString = _keyvault.GetSecret("SqlConnectionString");
		return new SqlConnection(connectionString);
	}


	public async Task<Book?> GetBook(int id)
	{
		using var conn = GetConnection();
		await conn.OpenAsync();

		var cmd = new SqlCommand("SELECT * FROM Books WHERE Id = @id", conn);
		cmd.Parameters.AddWithValue("@id", id);

		var reader = await cmd.ExecuteReaderAsync();

		if (await reader.ReadAsync())
		{
			return new Book
			{
				Id = (int)reader["Id"],
				Title = reader["Title"].ToString(),
				Author = reader["Author"].ToString(),
				AvailableCopies = (int)reader["AvailableCopies"]
			};
		}

		return null;
	}

	public async Task<int> AddBook(string title, string author, int totalCopies)
	{
		using var conn = GetConnection();
		await conn.OpenAsync();

		var cmd = new SqlCommand(
			@"INSERT INTO Books (Title, Author, TotalCopies, AvailableCopies)
          OUTPUT INSERTED.Id
          VALUES (@title, @author, @totalCopies, @totalCopies)", conn);

		cmd.Parameters.AddWithValue("@title", title);
		cmd.Parameters.AddWithValue("@author", author);
		cmd.Parameters.AddWithValue("@totalCopies", totalCopies);

		return (int)await cmd.ExecuteScalarAsync();
	}

	public async Task UpdateBook(Book book)
	{
		if (book == null)
			throw new Exception("Book object cannot be null");
		using var conn = GetConnection();
		await conn.OpenAsync();

		var cmd = new SqlCommand(
			"UPDATE Books SET Title = @title, Author = @author, AvailableCopies = @copies WHERE Id = @id",
			conn);

		cmd.Parameters.AddWithValue("@id", book.Id);
		cmd.Parameters.AddWithValue("@title", book.Title);
		cmd.Parameters.AddWithValue("@author", book.Author);
		cmd.Parameters.AddWithValue("@copies", book.AvailableCopies);

		await cmd.ExecuteNonQueryAsync();
	}
	public async Task AddBorrowRecord(BorrowRecord record)
{
		   using var conn = GetConnection();

		await conn.OpenAsync();
 
    var cmd = new SqlCommand(
    @"INSERT INTO BorrowRecords
    (MemberId, BookId, BorrowDate)
    VALUES
    (@memberId, @bookId, @borrowDate)",
    conn);
 
    cmd.Parameters.AddWithValue(
        "@memberId",
        record.MemberId);
 
    cmd.Parameters.AddWithValue(
        "@bookId",
        record.BookId);
 
    cmd.Parameters.AddWithValue(
        "@borrowDate",
        record.BorrowDate);
 
    await cmd.ExecuteNonQueryAsync();
}


	public async Task<BorrowRecord?> GetActiveBorrow(
		int MemberId,
		int bookId)
	{
		using var conn = GetConnection();
		await conn.OpenAsync();

		var cmd = new SqlCommand(
		@"SELECT TOP 1 * FROM BorrowRecords
      WHERE MemberId = @memberId
      AND BookId = @bookId
      AND ReturnDate IS NULL",
		  conn);

		cmd.Parameters.AddWithValue(
			"@memberId",
			MemberId);

		cmd.Parameters.AddWithValue(
			"@bookId",
			bookId);

		var reader = await cmd.ExecuteReaderAsync();

		if (await reader.ReadAsync())
		{
			return new BorrowRecord
			{
				Id = (int)reader["Id"],

				MemberId =
					(int)reader["MemberId"],

				BookId =
					(int)reader["BookId"],

				BorrowDate =
					(DateTime)reader["BorrowDate"],

				ReturnDate =
					reader["ReturnDate"] == DBNull.Value
					? null
					: (DateTime?)reader["ReturnDate"]
			};
		}

		return null;
	}



}

