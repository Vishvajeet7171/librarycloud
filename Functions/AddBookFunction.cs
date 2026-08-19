//add book function
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using System.Net;
using System.Text.Json;
using LibraryManagement.Services;
using LibraryManagement.Models;

public class AddBookFunction
{
	private readonly BookService _service;

	public AddBookFunction(BookService service)
	{
		_service = service;
	}

	[Function("AddBook")]
	public async Task<HttpResponseData> Run(
		[HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "books")]
		HttpRequestData req)
	{
		try
		{
			var body = await req.ReadAsStringAsync();
			var data = JsonSerializer.Deserialize<Book>(body);

			string title = data.Title;
			string author = data.Author;
			int copies = data.AvailableCopies;

			var id = await _service.AddBook(title, author, copies);

			var res = req.CreateResponse(HttpStatusCode.OK);
			await res.WriteAsJsonAsync(new
			{
				message = "Book added successfully",
				bookId = id
			});

			return res;
		}
		catch (Exception ex)
		{
			var res = req.CreateResponse(HttpStatusCode.BadRequest);
			await res.WriteStringAsync(ex.Message);
			return res;
		}
	}
}
