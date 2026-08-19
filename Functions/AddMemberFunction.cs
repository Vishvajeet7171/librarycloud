using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using System.Net;
using System.Text.Json;
using LibraryManagement.Services;
using LibraryManagement.Models;

namespace LibraryManagement.Functions;

public class AddMemberFunction
{
	private readonly MemberService _service;

	public AddMemberFunction(MemberService service)
	{
		_service = service;
	}

	[Function("AddMember")]
	public async Task<HttpResponseData> Run(
		[HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "members")]
		HttpRequestData req)
	{
		try
		{
			var body = await req.ReadAsStringAsync();
			var member = JsonSerializer.Deserialize<Member>(body);

			var id = await _service.AddMember(member);

			var res = req.CreateResponse(HttpStatusCode.OK);
			await res.WriteAsJsonAsync(new
			{
				message = "Member added successfully",
				memberId = id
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
