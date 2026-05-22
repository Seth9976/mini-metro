using System;

namespace System.Reflection.Emit
{
	/// <summary>Describes the operand type of Microsoft intermediate language (MSIL) instruction.</summary>
	// Token: 0x02000644 RID: 1604
	public enum OperandType
	{
		/// <summary>The operand is a 32-bit integer branch target.</summary>
		// Token: 0x04001968 RID: 6504
		InlineBrTarget,
		/// <summary>The operand is a 32-bit metadata token.</summary>
		// Token: 0x04001969 RID: 6505
		InlineField,
		/// <summary>The operand is a 32-bit integer.</summary>
		// Token: 0x0400196A RID: 6506
		InlineI,
		/// <summary>The operand is a 64-bit integer.</summary>
		// Token: 0x0400196B RID: 6507
		InlineI8,
		/// <summary>The operand is a 32-bit metadata token.</summary>
		// Token: 0x0400196C RID: 6508
		InlineMethod,
		/// <summary>No operand.</summary>
		// Token: 0x0400196D RID: 6509
		InlineNone,
		/// <summary>The operand is reserved and should not be used.</summary>
		// Token: 0x0400196E RID: 6510
		[Obsolete("This API has been deprecated. http://go.microsoft.com/fwlink/?linkid=14202")]
		InlinePhi,
		/// <summary>The operand is a 64-bit IEEE floating point number.</summary>
		// Token: 0x0400196F RID: 6511
		InlineR,
		/// <summary>The operand is a 32-bit metadata signature token.</summary>
		// Token: 0x04001970 RID: 6512
		InlineSig = 9,
		/// <summary>The operand is a 32-bit metadata string token.</summary>
		// Token: 0x04001971 RID: 6513
		InlineString,
		/// <summary>The operand is the 32-bit integer argument to a switch instruction.</summary>
		// Token: 0x04001972 RID: 6514
		InlineSwitch,
		/// <summary>The operand is a FieldRef, MethodRef, or TypeRef token.</summary>
		// Token: 0x04001973 RID: 6515
		InlineTok,
		/// <summary>The operand is a 32-bit metadata token.</summary>
		// Token: 0x04001974 RID: 6516
		InlineType,
		/// <summary>The operand is 16-bit integer containing the ordinal of a local variable or an argument.</summary>
		// Token: 0x04001975 RID: 6517
		InlineVar,
		/// <summary>The operand is an 8-bit integer branch target.</summary>
		// Token: 0x04001976 RID: 6518
		ShortInlineBrTarget,
		/// <summary>The operand is an 8-bit integer.</summary>
		// Token: 0x04001977 RID: 6519
		ShortInlineI,
		/// <summary>The operand is a 32-bit IEEE floating point number.</summary>
		// Token: 0x04001978 RID: 6520
		ShortInlineR,
		/// <summary>The operand is an 8-bit integer containing the ordinal of a local variable or an argumenta.</summary>
		// Token: 0x04001979 RID: 6521
		ShortInlineVar
	}
}
