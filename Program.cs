using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;

// Repositories
using LibraryManagement.Repositories;

// Services
using LibraryManagement.Services;
using Infrastructure.Security;


var host = new HostBuilder()
	.ConfigureFunctionsWebApplication()
	.ConfigureServices(services =>
	{
		// 🔹 Register Repositories (Data Access Layer)
		services.AddSingleton<MemberRepository>();
		services.AddSingleton<BookRepository>();

		// 🔹 Register Services (Business Logic Layer)
		services.AddSingleton<MemberService>();
		services.AddSingleton<BookService>();
		services.AddSingleton<KeyVaultService>();




		;

		services.AddSingleton<BorrowRepository>();

	})
	.Build();

await host.RunAsync();
