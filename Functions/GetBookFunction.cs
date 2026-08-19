using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using System.Net;
using LibraryManagement.Services;

namespace LibraryManagement.Functions;

public class GetBookFunction
{
	private readonly BookService _service;

	public GetBookFunction(BookService service)
	{
		_service = service;
	}

	[Function("GetBook")]
	public async Task<HttpResponseData> Run(
		[HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "books/{id}")]
		HttpRequestData req, int id)
	{
		try
		{
			var book = await _service.GetBook(id);

			var res = req.CreateResponse(
				book == null ? HttpStatusCode.NotFound : HttpStatusCode.OK);

			await res.WriteAsJsonAsync(book ?? new { message = "Book not found" });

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
