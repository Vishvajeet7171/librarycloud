using Azure.Identity;
using Azure.Security.KeyVault.Secrets;
namespace Infrastructure.Security;

public class KeyVaultService
{
	private readonly SecretClient _client;

	public KeyVaultService()
	{
		var vaultUrl = "https://newvault9.vault.azure.net/";

		_client = new SecretClient(
			new Uri(vaultUrl),
			new DefaultAzureCredential());
	}

	public string GetSecret(string name)
	{
		return _client.GetSecret(name).Value.Value;
	}
}