using System.Configuration;
using System.Text;
using System.Text.Json;
using System.Text.Json;
using Azure.Storage.Queues;
using Azure.Storage.Queues;
using Infrastructure.Security;
using LibraryManagement.Models;
using LibraryManagement.Repositories;
using Microsoft.Extensions.Configuration;

namespace LibraryManagement.Services;

public class BookService
{
	private readonly BookRepository _repo;
	private readonly MemberRepository _memberRepo;
	private readonly IConfiguration _configuration;
	private readonly BorrowRepository _borrowRepo;
	private readonly KeyVaultService _keyvault;


	public BookService(BookRepository repo,MemberRepository memberRepo,IConfiguration configuration,BorrowRepository borrowRepo, KeyVaultService keyVault)

	{
		_repo = repo;
		_memberRepo = memberRepo;
		_configuration = configuration;
		_borrowRepo = borrowRepo;
		_keyvault = keyVault;


	}

	public async Task<object?> GetBook(int id)
	{
		if (id <= 0)
			throw new Exception("Invalid book ID");

		var book = await _repo.GetBook(id);

		if (book == null)
			return null;

		return new
		{
			book.Id,
			book.Title,
			book.Author,
			book.AvailableCopies,
			IsAvailable = book.AvailableCopies > 0
		};
	}

	public async Task<int> AddBook(string title, string author, int totalCopies)
	{
		if (string.IsNullOrWhiteSpace(title))
			throw new Exception("Title is required");

		if (totalCopies <= 0)
			throw new Exception("Copies must be greater than 0");

		return await _repo.AddBook(title, author, totalCopies);
	}

	

	public async Task<object> CheckAvailability(int id)
	{
		var book = await _repo.GetBook(id);

		if (book == null)
		{
			return new
			{
				message = "Book not found"
			};
		}

		return new
		{
			bookId = book.Id,
			title = book.Title,
			author = book.Author,
			availableCopies = book.AvailableCopies,
			isAvailable = book.AvailableCopies > 0
		};
	}

	public async Task UpdateBook(Book book)
	{
		if (book == null)
			throw new Exception("Book cannot be null");

		if (book.AvailableCopies < 0)
			throw new Exception("Invalid available copies");

		await _repo.UpdateBook(book);
	}

	// Issue logic


	public async Task<string> IssueBook(int memberId, int bookId)
	{
		var member = await _memberRepo.GetMember(memberId);

		if (member == null)
			return "Member not found";

		var book = await _repo.GetBook(bookId);

		if (book == null)
			return "Book not found";

		if (book.AvailableCopies <= 0)
			return "Book not available";

		// decrease stock
		book.AvailableCopies -= 1;

		// update books table
		await _repo.UpdateBook(book);

		// insert borrow record
		await _repo.AddBorrowRecord(
			new BorrowRecord
			{
				MemberId = memberId,
				BookId = bookId,
				BorrowDate = DateTime.UtcNow,
				
			});

		// queue message

		var connectionString = _keyvault.GetSecret("QueueConnectionString");

		var queueClient = new QueueClient(
			connectionString,
			"issuequeue");


		await queueClient.CreateIfNotExistsAsync();

		var messageObject = new
		{
		    type= "issue",  
			MemberId = member.Id,
			MemberEmail = member.Email,
			BookId = book.Id,
			BookTitle = book.Title,
			BorrowDate = DateTime.UtcNow
		};

		var jsonMessage =
			JsonSerializer.Serialize(messageObject);

		await queueClient.SendMessageAsync(
			Convert.ToBase64String(
				Encoding.UTF8.GetBytes(jsonMessage)));

		return "Book issued successfully";
	}

	public async Task<string> ReturnBook(int memberId, int bookId)
	{
		var borrow = await _borrowRepo.GetActiveBorrow(memberId, bookId);

		if (borrow == null)
			return "No active borrow record found";

		var book = await _repo.GetBook(borrow.BookId);

		if (book == null)
			return "Book not found";

		var member = await _memberRepo.GetMember(memberId);

		if (member == null)
			return "Member not found";

		// update book stock
		book.AvailableCopies++;

		await _repo.UpdateBook(book);

		// update borrow record
		await _borrowRepo.ReturnBook(borrow.Id);

		// send to queue
		var queueClient = new QueueClient(
			_configuration["QueueConnectionString"],
			"returnqueue");

		await queueClient.CreateIfNotExistsAsync();

		var messageObject = new
		{   
		    type= "return",
			MemberEmail = member.Email,   
			MemberId = member.Id,
			BookId = book.Id,
			BookTitle = book.Title,
			ReturnDate = DateTime.UtcNow
		};

		var jsonMessage =
			JsonSerializer.Serialize(messageObject);

		await queueClient.SendMessageAsync(
			Convert.ToBase64String(
				Encoding.UTF8.GetBytes(jsonMessage)));

		return "Book returned successfully";
	}


}

