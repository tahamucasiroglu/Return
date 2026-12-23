using Xunit;

namespace Return.Validation.Tests;

public class EnumValidatorTests
{
	private enum Plain { One = 1, Two = 2 }
	[Flags] private enum Access { Read = 1, Write = 2 }
	[Flags] private enum AccessWithNone { None = 0, Read = 1 }
	[Flags] private enum Signed : sbyte { Low = 1, High = -128 }
	[Flags] private enum Wide : ulong { Top = 1UL << 63, Low = 1 }
	[Flags] private enum AccessWithAll { None = 0, Read = 1, Write = 2, All = ~0 }
	[Flags] private enum Composite { Read = 1, ReadWrite = 3, Admin = 12 }

	[Fact]
	public void Undefined_Values_Are_Not_Kept_In_Memory()
	{
		EnumValidator.IsDefined((Plain)0);
		var before = GC.GetTotalMemory(forceFullCollection: true);

		for (var i = 1000; i < 501_000; i++)
			EnumValidator.IsDefined((Plain)i);

		Assert.InRange(GC.GetTotalMemory(forceFullCollection: true) - before, long.MinValue, 5_000_000);
	}

	[Fact]
	public void Flag_Combinations_Are_Valid()
	{
		Assert.True(Validation.ValidateEnum(Access.Read | Access.Write).Status);
		Assert.True(Validation.ValidateEnum(AccessWithNone.None).Status);
		Assert.True(Validation.ValidateEnum(Signed.Low | Signed.High).Status);
		Assert.True(Validation.ValidateEnum(Wide.Top | Wide.Low).Status);
		Assert.Equal((1, 1), Counts(new[] { Access.Read | Access.Write, (Access)4 }));

		static (int, int) Counts(Access[] values)
		{
			var data = Validation.ValidateEnumList(values).Data!;
			return (data.ValidCount, data.InvalidCount);
		}
	}

	[Fact]
	public void Unknown_Bits_And_Plain_Enums_Are_Still_Rejected()
	{
		Assert.False(Validation.ValidateEnum((Access)4).Status);
		Assert.False(Validation.ValidateEnum((Access)5).Status);
		Assert.False(Validation.ValidateEnum((Access)0).Status);
		Assert.False(Validation.ValidateEnum((Signed)2).Status);
		Assert.False(Validation.ValidateEnum((Plain)3).Status);
		Assert.False(EnumValidator.IsDefined(Access.Read | Access.Write));
	}

	// All = ~0 yazan enum'da bütün bitler tanımlı sayılırsa her sayı geçerli olur.
	[Fact]
	public void Only_Combinations_Of_Defined_Members_Are_Valid()
	{
		Assert.True(Validation.ValidateEnum(AccessWithAll.All).Status);
		Assert.True(Validation.ValidateEnum(AccessWithAll.Read | AccessWithAll.Write).Status);
		Assert.False(Validation.ValidateEnum((AccessWithAll)64).Status);
		Assert.False(Validation.ValidateEnum((AccessWithAll)65).Status);

		Assert.True(Validation.ValidateEnum(Composite.Read | Composite.Admin).Status);
		Assert.False(Validation.ValidateEnum((Composite)2).Status);
		Assert.False(Validation.ValidateEnum((Composite)4).Status);
	}
}
