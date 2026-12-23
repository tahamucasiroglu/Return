using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Xunit;
using Return.Abstract;
using Return.Concrete;
using Return.Factory;
using Return.Validation;

namespace Return.Validation.Tests;

public class ResultValidateTests
{
	// ============================================================
	// TEKIL — FLUENT INLINE
	// ============================================================

	[Fact]
	public void Validate_Fluent_AllPass_ReturnsSuccess()
	{
		var user = new TestUser { Name = "Taha", Age = 25 };

		var result = Validation.Validate(user, builder => builder
			.RuleFor(x => !string.IsNullOrEmpty(x.Name), "Name is required")
			.RuleFor(x => x.Age >= 18, "Must be 18+"));

		Assert.True(result.Status);
		Assert.Equal(user, result.Data);
	}

	[Fact]
	public void Validate_Fluent_OneFails_ReturnsError()
	{
		var user = new TestUser { Name = "", Age = 25 };

		var result = Validation.Validate(user, builder => builder
			.RuleFor(x => !string.IsNullOrEmpty(x.Name), "Name is required")
			.RuleFor(x => x.Age >= 18, "Must be 18+"));

		Assert.False(result.Status);
		Assert.Equal("Name is required", result.Message);
	}

	[Fact]
	public void Validate_Fluent_MultipleFail_JoinsMessages()
	{
		var user = new TestUser { Name = "", Age = 10 };

		var result = Validation.Validate(user, builder => builder
			.RuleFor(x => !string.IsNullOrEmpty(x.Name), "Name is required")
			.RuleFor(x => x.Age >= 18, "Must be 18+"));

		Assert.False(result.Status);
		Assert.Equal("Name is required | Must be 18+", result.Message);
	}

	[Fact]
	public void Validate_Fluent_EmptyRules_ReturnsSuccess()
	{
		var user = new TestUser { Name = "Test", Age = 20 };

		var result = Validation.Validate(user, builder => { });

		Assert.True(result.Status);
		Assert.Equal(user, result.Data);
	}

	[Fact]
	public void Validate_NullConfigure_Throws()
	{
		var user = new TestUser();
		Assert.Throws<ArgumentNullException>(() => Validation.Validate(user, (Action<ValidationBuilder<TestUser>>)null!));
	}

	// ============================================================
	// TEKIL — DATA ANNOTATIONS
	// ============================================================

	[Fact]
	public void Validate_DataAnnotations_Valid_ReturnsSuccess()
	{
		var model = new AnnotatedModel { Name = "Taha", Age = 25 };

		var result = Validation.Validate(model);

		Assert.True(result.Status);
		Assert.Equal(model, result.Data);
	}

	[Fact]
	public void Validate_DataAnnotations_Invalid_ReturnsError()
	{
		var model = new AnnotatedModel { Name = "", Age = 5 };

		var result = Validation.Validate(model);

		Assert.False(result.Status);
		Assert.Contains("Name", result.Message!);
	}

	[Fact]
	public void Validate_DataAnnotations_Null_ReturnsError()
	{
		var result = Validation.Validate<AnnotatedModel>(null!);

		Assert.False(result.Status);
		Assert.Equal("Data cannot be null", result.Message);
	}

	// ============================================================
	// TEKIL — CUSTOM VALIDATOR
	// ============================================================

	[Fact]
	public void Validate_CustomValidator_Valid_ReturnsSuccess()
	{
		var user = new TestUser { Name = "admin@company.com", Age = 25 };
		var validator = new EmailValidator();

		var result = Validation.Validate(user, validator);

		Assert.True(result.Status);
	}

	[Fact]
	public void Validate_CustomValidator_Invalid_ReturnsError()
	{
		var user = new TestUser { Name = "admin@gmail.com", Age = 25 };
		var validator = new EmailValidator();

		var result = Validation.Validate(user, validator);

		Assert.False(result.Status);
		Assert.Equal("Only company emails allowed", result.Message);
	}

	[Fact]
	public void Validate_NullValidator_Throws()
	{
		var user = new TestUser();
		Assert.Throws<ArgumentNullException>(() => Validation.Validate(user, (IValidator<TestUser>)null!));
	}

	// ============================================================
	// LISTE — FLUENT
	// ============================================================

	[Fact]
	public void ValidateList_Fluent_AllValid_ReturnsSuccess()
	{
		var users = new List<TestUser>
		{
			new() { Name = "Ali", Age = 25 },
			new() { Name = "Veli", Age = 30 }
		};

		var result = Validation.ValidateList(users, builder => builder
			.RuleFor(x => !string.IsNullOrEmpty(x.Name), "Name is required")
			.RuleFor(x => x.Age >= 18, "Must be 18+"));

		Assert.True(result.Status);
		Assert.True(result.Data!.AllValid);
		Assert.Equal(2, result.Data.ValidCount);
		Assert.Empty(result.Data.InvalidItems);
	}

	[Fact]
	public void ValidateList_Fluent_Mixed_SeparatesValidInvalid()
	{
		var users = new List<TestUser>
		{
			new() { Name = "Ali", Age = 25 },
			new() { Name = "", Age = 10 },
			new() { Name = "Veli", Age = 30 },
			new() { Name = "", Age = 5 }
		};

		var result = Validation.ValidateList(users, builder => builder
			.RuleFor(x => !string.IsNullOrEmpty(x.Name), "Name is required")
			.RuleFor(x => x.Age >= 18, "Must be 18+"));

		Assert.False(result.Status);
		Assert.Equal(2, result.Data!.ValidCount);
		Assert.Equal(2, result.Data.InvalidCount);
		Assert.False(result.Data.AllValid);

		Assert.Equal("Ali", result.Data.ValidItems[0].Name);
		Assert.Equal("Veli", result.Data.ValidItems[1].Name);

		Assert.Equal("", result.Data.InvalidItems[0].Item.Name);
		Assert.Contains("Name is required", result.Data.InvalidItems[0].Errors);
		Assert.Contains("Must be 18+", result.Data.InvalidItems[0].Errors);
	}

	[Fact]
	public void ValidateList_NullList_ReturnsSuccess()
	{
		var result = Validation.ValidateList<TestUser>(null, builder =>
			builder.RuleFor(x => !string.IsNullOrEmpty(x.Name), "Name required"));

		Assert.True(result.Status);
		Assert.Empty(result.Data!.ValidItems);
	}

	[Fact]
	public void ValidateList_EmptyList_ReturnsSuccess()
	{
		var result = Validation.ValidateList(Array.Empty<TestUser>(), builder =>
			builder.RuleFor(x => !string.IsNullOrEmpty(x.Name), "Name required"));

		Assert.True(result.Status);
		Assert.Empty(result.Data!.ValidItems);
		Assert.True(result.Data.AllValid);
	}

	// ============================================================
	// LISTE — DATA ANNOTATIONS
	// ============================================================

	[Fact]
	public void ValidateList_DataAnnotations_Mixed_SeparatesValidInvalid()
	{
		var models = new List<AnnotatedModel>
		{
			new() { Name = "Valid", Age = 25 },
			new() { Name = "", Age = 5 },
			new() { Name = "Also Valid", Age = 40 }
		};

		var result = Validation.ValidateList(models);

		Assert.False(result.Status);
		Assert.Equal(2, result.Data!.ValidCount);
		Assert.Equal(1, result.Data.InvalidCount);
	}

	// ============================================================
	// LISTE — CUSTOM VALIDATOR
	// ============================================================

	[Fact]
	public void ValidateList_CustomValidator_SeparatesValidInvalid()
	{
		var users = new List<TestUser>
		{
			new() { Name = "a@company.com", Age = 25 },
			new() { Name = "b@gmail.com", Age = 30 },
			new() { Name = "c@company.com", Age = 20 }
		};

		var result = Validation.ValidateList(users, new EmailValidator());

		Assert.False(result.Status);
		Assert.Equal(2, result.Data!.ValidCount);
		Assert.Equal(1, result.Data.InvalidCount);
		Assert.Equal("b@gmail.com", result.Data.InvalidItems[0].Item.Name);
	}

	// ============================================================
	// ENUM DOGRULAMA
	// ============================================================

	[Fact]
	public void ValidateEnum_Defined_ReturnsSuccess()
	{
		var result = Validation.ValidateEnum(TestColor.Red);

		Assert.True(result.Status);
		Assert.Equal(TestColor.Red, result.Data);
	}

	[Fact]
	public void ValidateEnum_Undefined_ReturnsError()
	{
		var result = Validation.ValidateEnum((TestColor)999);

		Assert.False(result.Status);
		Assert.Contains("999", result.Message!);
		Assert.Contains("TestColor", result.Message!);
	}

	[Fact]
	public void ValidateEnumList_AllDefined_ReturnsSuccess()
	{
		var colors = new[] { TestColor.Red, TestColor.Green, TestColor.Blue };

		var result = Validation.ValidateEnumList(colors);

		Assert.True(result.Status);
		Assert.Equal(3, result.Data!.ValidCount);
		Assert.True(result.Data.AllValid);
	}

	[Fact]
	public void ValidateEnumList_Mixed_SeparatesValidInvalid()
	{
		var colors = new[] { TestColor.Red, (TestColor)999, TestColor.Blue };

		var result = Validation.ValidateEnumList(colors);

		Assert.False(result.Status);
		Assert.Equal(2, result.Data!.ValidCount);
		Assert.Equal(1, result.Data.InvalidCount);
		Assert.Equal((TestColor)999, result.Data.InvalidItems[0].Item);
	}

	[Fact]
	public void ValidateEnumList_NullList_ReturnsSuccess()
	{
		var result = Validation.ValidateEnumList<TestColor>(null);

		Assert.True(result.Status);
	}

	// ============================================================
	// ZINCIRLEME — EXTENSION METOTLAR
	// ============================================================

	[Fact]
	public void Extension_Validate_OnSuccess_Validates()
	{
		var user = new TestUser { Name = "Taha", Age = 25 };
		var result = Result.Ok(user)
			.Validate(builder => builder
				.RuleFor(x => !string.IsNullOrEmpty(x.Name), "Name required"));

		Assert.True(result.Status);
	}

	[Fact]
	public void Extension_Validate_OnSuccess_FailsValidation()
	{
		var user = new TestUser { Name = "", Age = 10 };
		var result = Result.Ok(user)
			.Validate(builder => builder
				.RuleFor(x => !string.IsNullOrEmpty(x.Name), "Name required"));

		Assert.False(result.Status);
		Assert.Equal("Name required", result.Message);
	}

	[Fact]
	public void Extension_Validate_OnError_SkipsValidation()
	{
		var result = Result.Fail<TestUser>("original error")
			.Validate(builder => builder
				.RuleFor(x => !string.IsNullOrEmpty(x.Name), "Name required"));

		Assert.False(result.Status);
		Assert.Equal("original error", result.Message);
	}

	[Fact]
	public void Extension_ValidateList_Chains()
	{
		var users = new List<TestUser>
		{
			new() { Name = "Ali", Age = 25 },
			new() { Name = "", Age = 10 }
		};

		var result = Result.Ok(users)
			.ValidateList(builder => builder
				.RuleFor(x => !string.IsNullOrEmpty(x.Name), "Name required"));

		Assert.False(result.Status);
		Assert.Equal(1, result.Data!.ValidCount);
		Assert.Equal(1, result.Data.InvalidCount);
	}

	// ============================================================
	// TEST MODLLERI
	// ============================================================

	public class TestUser
	{
		public string Name { get; set; } = "";
		public int Age { get; set; }
	}

	public class AnnotatedModel
	{
		[Required(ErrorMessage = "Name is required")]
		public string Name { get; set; } = "";

		[Range(18, 120, ErrorMessage = "Age must be between 18 and 120")]
		public int Age { get; set; }
	}

	public enum TestColor { Red, Green, Blue }

	public class EmailValidator : IValidator<TestUser>
	{
		public IReturn<TestUser> Validate(TestUser data)
		{
			if (data.Name.EndsWith("@company.com"))
				return new SuccessReturn<TestUser>(data);

			return new ErrorReturn<TestUser>(default(TestUser), "Only company emails allowed", null);
		}
	}
}
