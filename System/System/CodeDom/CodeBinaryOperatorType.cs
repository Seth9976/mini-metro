using System;

namespace System.CodeDom
{
	/// <summary>Defines identifiers for supported binary operators.</summary>
	// Token: 0x0200022D RID: 557
	public enum CodeBinaryOperatorType
	{
		/// <summary>Addition operator.</summary>
		// Token: 0x0400099A RID: 2458
		Add,
		/// <summary>Subtraction operator.</summary>
		// Token: 0x0400099B RID: 2459
		Subtract,
		/// <summary>Multiplication operator.</summary>
		// Token: 0x0400099C RID: 2460
		Multiply,
		/// <summary>Division operator.</summary>
		// Token: 0x0400099D RID: 2461
		Divide,
		/// <summary>Modulus operator.</summary>
		// Token: 0x0400099E RID: 2462
		Modulus,
		/// <summary>Assignment operator.</summary>
		// Token: 0x0400099F RID: 2463
		Assign,
		/// <summary>Identity not equal operator.</summary>
		// Token: 0x040009A0 RID: 2464
		IdentityInequality,
		/// <summary>Identity equal operator.</summary>
		// Token: 0x040009A1 RID: 2465
		IdentityEquality,
		/// <summary>Value equal operator.</summary>
		// Token: 0x040009A2 RID: 2466
		ValueEquality,
		/// <summary>Bitwise or operator.</summary>
		// Token: 0x040009A3 RID: 2467
		BitwiseOr,
		/// <summary>Bitwise and operator.</summary>
		// Token: 0x040009A4 RID: 2468
		BitwiseAnd,
		/// <summary>Boolean or operator. This represents a short circuiting operator. A short circuiting operator will evaluate only as many expressions as necessary before returning a correct value.</summary>
		// Token: 0x040009A5 RID: 2469
		BooleanOr,
		/// <summary>Boolean and operator. This represents a short circuiting operator. A short circuiting operator will evaluate only as many expressions as necessary before returning a correct value.</summary>
		// Token: 0x040009A6 RID: 2470
		BooleanAnd,
		/// <summary>Less than operator.</summary>
		// Token: 0x040009A7 RID: 2471
		LessThan,
		/// <summary>Less than or equal operator.</summary>
		// Token: 0x040009A8 RID: 2472
		LessThanOrEqual,
		/// <summary>Greater than operator.</summary>
		// Token: 0x040009A9 RID: 2473
		GreaterThan,
		/// <summary>Greater than or equal operator.</summary>
		// Token: 0x040009AA RID: 2474
		GreaterThanOrEqual
	}
}
