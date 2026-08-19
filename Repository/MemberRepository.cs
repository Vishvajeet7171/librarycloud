using System.Data.SqlClient;
using System.Net.NetworkInformation;
using Infrastructure.Security;
using LibraryManagement.Models;
using Microsoft.Extensions.Configuration;

namespace LibraryManagement.Repositories;

public class MemberRepository
{
	private readonly KeyVaultService _keyvault;
	public MemberRepository(KeyVaultService keyvault)
	{
		_keyvault = keyvault;
	}
	public SqlConnection GetConnection()
	{
		var connectionString = _keyvault.GetSecret("SqlConnectionString");
		return new SqlConnection(connectionString);
	}

	public async Task<int> AddMember(Member member)
	{
		using var conn = GetConnection();
		await conn.OpenAsync();

		var cmd = new SqlCommand(
			"INSERT INTO Members (FullName, Email) OUTPUT INSERTED.Id VALUES (@name, @email)", conn);

		cmd.Parameters.AddWithValue("@name", member.FullName);
		cmd.Parameters.AddWithValue("@email", member.Email);

		return (int)await cmd.ExecuteScalarAsync();
	}

	public async Task<Member?> GetMember(int id)
	{
		using var conn = GetConnection();

		await conn.OpenAsync();

		var cmd = new SqlCommand(
			"SELECT * FROM Members WHERE Id = @id",
			conn);

		cmd.Parameters.AddWithValue("@id", id);

		var reader = await cmd.ExecuteReaderAsync();

		if (await reader.ReadAsync())
		{
			return new Member
			{
				Id = (int)reader["Id"],
				FullName =
					reader["FullName"].ToString(),
				Email =
					reader["Email"].ToString()
			};
		}

		return null;
	}
}