using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using Return.Abstract;
using Return.Concrete;
using Return.Extensions;
using Return.Factory;
using Return.Hooks;
using Xunit;

namespace Return.Validation.Tests;

public class ValidationBehaviorTests
{
	public sealed class Item
	{
		[Required] public string? Name { get; set; }
	}

	private static readonly Action<ValidationBuilder<Item>> NameRules = b => b
		.RuleFor(i => i.Name != null, "Ad zorunlu")
		.RuleFor(i => i.Name!.Length >= 3, "Ad kısa");

	private static List<IReturn> Capture(Action action)
	{
		var seen = new List<IReturn>();
		void Hook(IReturn r) => seen.Add(r);
		ReturnHooks.OnCreated += Hook;
		try { action(); }
		finally { ReturnHooks.OnCreated -= Hook; }
		return seen;
	}

	// ---- Kural içindeki istisna ----

	[Fact]
	public void Null_Member_In_A_Rule_Counts_As_A_Failed_Rule()
	{
		var result = Validation.Validate(new Item(), NameRules);

		Assert.Equal((false, "Ad zorunlu | Ad kısa"), (result.Status, result.Message));
		Assert.IsType<NullReferenceException>(result.Exception);
	}

	[Fact]
	public void Null_Data_And_Null_List_Items_Do_Not_Throw()
	{
		Assert.Equal("boş", Validation.Validate<Item>(null!, b => b.RuleFor(i => i != null, "boş")).Message);
		Assert.False(Result.Ok<Item>(null).Validate(NameRules).Status);

		var valid = new Item { Name = "abc" };
		var list = Validation.ValidateList(new[] { valid, null!, valid }, NameRules);
		Assert.Equal((2, 1), (list.Data!.ValidCount, list.Data.InvalidCount));
	}

	[Fact]
	public void Other_Rule_Exceptions_Are_Still_Thrown()
	{
		Assert.Throws<InvalidOperationException>(() =>
			Validation.Validate(new Item(), b => b.RuleFor(_ => throw new InvalidOperationException(), "x")));
	}

	private sealed class Slow
	{
		[RegularExpression("^(a+)+$", MatchTimeoutInMilliseconds = 1)]
		public string Text { get; init; } = new string('a', 40) + "!";
	}

	[Fact]
	public void Regex_Timeout_In_Annotations_Is_A_Failure()
	{
		var result = Validation.Validate(new Slow());

		Assert.False(result.Status);
		Assert.IsType<RegexMatchTimeoutException>(result.Exception);
	}

	// ---- Hata kodu ----

	private enum Color { Red, Blue }

	[Fact]
	public void Every_Failure_Has_The_ValidationError_Code()
	{
		var seen = Capture(() =>
		{
			var results = new IReturn[]
			{
				Validation.Validate(new Item(), NameRules),
				Validation.Validate(new Item()),
				Validation.Validate<Item>(null!),
				Validation.ValidateList(new[] { new Item() }),
				Validation.ValidateEnum((Color)9),
				Validation.ValidateEnumList(new[] { (Color)9 })
			};
			Assert.All(results, r => Assert.Equal((false, 2001), (r.Status, r.ErrorCode)));
		});

		// Kanca kurucuda çalışır; kod sonradan atanırsa eşzamanlı log onu göremez.
		Assert.All(seen, r => Assert.Equal(2001, r.ErrorCode));
	}

	// ---- Zincirleme doğrulama ----

	private sealed class Custom(Func<Item, IReturn<Item>> validate) : IValidator<Item>
	{
		public IReturn<Item> Validate(Item data) => validate(data);
	}

	[Fact]
	public void Passing_Validation_Returns_The_Original_Result()
	{
		var original = Result.Warn(new Item { Name = "abc" }, "Stok azalıyor").WithTraceId("t-1");

		Assert.Same(original, original.Validate(NameRules));
		Assert.Same(original, original.Validate(new DataAnnotationsValidator<Item>()));
	}

	[Fact]
	public void Result_Of_A_Validator_That_Changes_Something_Is_Kept()
	{
		var original = Result.Ok(new Item { Name = "abc" });
		var replaced = new Item { Name = "yeni" };

		Assert.Same(replaced, original.Validate(new Custom(_ => Result.Ok(replaced))).Data);
		Assert.Equal((Severity.Warning, "dikkat"), Pair(original.Validate(new Custom(i => Result.Warn(i, "dikkat")))));

		static (Severity, string?) Pair(IReturn r) => (r.Severity, r.Message);
	}

	[Fact]
	public void ValidateList_Carries_The_Failed_Source_Unchanged()
	{
		var source = new CriticalReturn<List<Item>>(ReturnErrorCode.DatabaseError, "db").WithTraceId("t-1");

		foreach (var result in new[] { source.ValidateList(NameRules), source.ValidateList(new DataAnnotationsValidator<Item>()) })
		{
			Assert.Equal((Severity.Critical, 4001, "db", "t-1"), (result.Severity, result.ErrorCode, result.Message, result.GetTraceId()));
			Assert.Equal(0, result.Data!.InvalidCount);
		}
	}

	// ---- Bildirim sayısı ----

	[Fact]
	public void ValidateList_Reports_Only_The_Summary()
	{
		var items = new[] { new Item(), new Item(), new Item() };

		foreach (var validate in new Func<IReturn<ListValidationResult<Item>>>[] { () => Validation.ValidateList(items), () => Validation.ValidateList(items, NameRules) })
		{
			IReturn<ListValidationResult<Item>>? result = null;
			var seen = Capture(() => result = validate());

			Assert.Same(result, Assert.Single(seen));
			Assert.Equal(3, result!.Data!.InvalidCount);
			Assert.Equal(string.Join(" | ", result.Data.InvalidItems.Select(i => i.Errors)), result.Message);
		}
	}

	[Fact]
	public void ValidateList_Uses_Custom_Validators_As_Before()
	{
		var result = Validation.ValidateList(new[] { new Item(), new Item { Name = "a" } }, new Custom(i => i.Name is null ? Result.Fail<Item>("özel") : Result.Ok(i)));

		Assert.Equal((1, 1, "özel"), (result.Data!.ValidCount, result.Data.InvalidCount, result.Message));
	}
}
