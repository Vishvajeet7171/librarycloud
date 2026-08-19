using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using System.Net;
using LibraryManagement.Services;

namespace LibraryManagement.Functions;

public class BookAvailabilityFunction
{
	private readonly BookService _service;

	public BookAvailabilityFunction(BookService service)
	{
		_service = service;
	}

	[Function("CheckBookAvailability")]
	public async Task<HttpResponseData> Run(
		[HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "books/{id}/availability")] HttpRequestData req,
		int id)
	{
		try
		{
			var result = await _service.CheckAvailability(id);

			var response = req.CreateResponse(HttpStatusCode.OK);

			await response.WriteAsJsonAsync(result);

			return response;
		}
		catch (Exception ex)
		{
			var response = req.CreateResponse(HttpStatusCode.BadRequest);
			await response.WriteStringAsync(ex.Message);
			return response;
		}
	}
}