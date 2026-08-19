using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using System.Net;
using LibraryManagement.Services;

namespace LibraryManagement.Functions;

public class GetMemberFunction
{
	private readonly MemberService _service;

	public GetMemberFunction(MemberService service)
	{
		_service = service;
	}

	[Function("GetMember")]
	public async Task<HttpResponseData> Run(
		[HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "members/{id}")]
		HttpRequestData req, int id)
	{
		try
		{
			var member = await _service.GetMember(id);

			var res = req.CreateResponse(
				member == null ? HttpStatusCode.NotFound : HttpStatusCode.OK);

			await res.WriteAsJsonAsync(member ??(object) new { message = "Member not found" });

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
