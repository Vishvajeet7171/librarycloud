using System.Text.Json;
using LibraryManagement.Models;
using LibraryManagement.Services;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using System.Net;
 
namespace LibraryManagement.Functions;
 
public class ReturnBookFunction
{
    private readonly BookService _service;
 
    public ReturnBookFunction(BookService service)
    {
        _service = service;
    }
 
    [Function("ReturnBook")]
    public async Task<HttpResponseData> Run(
        [HttpTrigger(AuthorizationLevel.Function, "post")]
        HttpRequestData req)
    {
        var body = await new StreamReader(req.Body).ReadToEndAsync();
 
        var data = JsonSerializer.Deserialize<ReturnBookRequest>(body);
 
        var result = await _service.ReturnBook(data.MemberId,
            data.BookId);
 
        var response = req.CreateResponse(HttpStatusCode.OK);
        await response.WriteStringAsync(result);
 
        return response;
    }
}
 