using LibraryManagement.Repositories;
using LibraryManagement.Models;

namespace LibraryManagement.Services;

public class MemberService
{
	private readonly MemberRepository _repo;

	public MemberService(MemberRepository repo)
	{
		_repo = repo;
	}

	public async Task<int> AddMember(Member member)
	{
		// 🔥 Business Logic
		if (string.IsNullOrWhiteSpace(member.FullName))
			throw new Exception("Full name is required");

		if (string.IsNullOrWhiteSpace(member.Email))
			throw new Exception("Email is required");

		return await _repo.AddMember(member);
	}

	public async Task<Member?> GetMember(int id)
	{
		if (id <= 0)
			throw new Exception("Invalid member ID");

		return await _repo.GetMember(id);
	}
}
