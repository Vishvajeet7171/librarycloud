using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using System.Net;
using LibraryManagement.Models;
using LibraryManagement.Services;

public class IssueBookFunction
{
	private readonly BookService _bookService;

	public IssueBookFunction(BookService bookService)
	{
		_bookService = bookService;
	}

	[Function("IssueBook")]
	public async Task<HttpResponseData> Run(
	   [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "books/issue")] HttpRequestData req)
	{
		try
		{
			// 1. Read request body safely
			var request = await req.ReadFromJsonAsync<IssueBookRequest>();

			if (request == null)
			{
				var badReq = req.CreateResponse(HttpStatusCode.BadRequest);
				await badReq.WriteAsJsonAsync(new { message = "Invalid request body" });
				return badReq;
			}

			// 2. Call service layer
			var result = await _bookService.IssueBook(request.MemberId, request.BookId);

			// 3. Decide response based on result
			var response = req.CreateResponse(HttpStatusCode.OK);
			await response.WriteAsJsonAsync(new { message = result });

			return response;
		}
		catch (Exception ex)
		{
			var errorResponse = req.CreateResponse(HttpStatusCode.InternalServerError);
			await errorResponse.WriteAsJsonAsync(new { message = ex.Message });

			return errorResponse;
		}
	}
}