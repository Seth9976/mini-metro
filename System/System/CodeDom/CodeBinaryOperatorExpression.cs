using System;
using System.Runtime.CompilerServices;

namespace System.CodeDom
{
	/// <summary>Represents an expression that consists of a binary operation between two expressions.</summary>
	// Token: 0x0200022C RID: 556
	[Serializable]
	public class CodeBinaryOperatorExpression : CodeExpression
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeBinaryOperatorExpression" /> class.</summary>
		// Token: 0x06000D70 RID: 3440 RVA: 0x0003ECF8 File Offset: 0x0003CEF8
		public CodeBinaryOperatorExpression()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeBinaryOperatorExpression" /> class using the specified parameters.</summary>
		/// <param name="left">The <see cref="T:System.CodeDom.CodeExpression" /> on the left of the operator. </param>
		/// <param name="op">A <see cref="T:System.CodeDom.CodeBinaryOperatorType" /> indicating the type of operator. </param>
		/// <param name="right">The <see cref="T:System.CodeDom.CodeExpression" /> on the right of the operator. </param>
		// Token: 0x06000D71 RID: 3441 RVA: 0x0003EF31 File Offset: 0x0003D131
		public CodeBinaryOperatorExpression(CodeExpression left, CodeBinaryOperatorType op, CodeExpression right)
		{
			this.Right = right;
			this.Operator = op;
			this.Left = left;
		}

		/// <summary>Gets or sets the code expression on the right of the operator.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeExpression" /> that indicates the right operand.</returns>
		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x06000D72 RID: 3442 RVA: 0x0003EF4E File Offset: 0x0003D14E
		// (set) Token: 0x06000D73 RID: 3443 RVA: 0x0003EF56 File Offset: 0x0003D156
		public CodeExpression Right { get; set; }

		/// <summary>Gets or sets the code expression on the left of the operator.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeExpression" /> that indicates the left operand.</returns>
		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x06000D74 RID: 3444 RVA: 0x0003EF5F File Offset: 0x0003D15F
		// (set) Token: 0x06000D75 RID: 3445 RVA: 0x0003EF67 File Offset: 0x0003D167
		public CodeExpression Left { get; set; }

		/// <summary>Gets or sets the operator in the binary operator expression.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeBinaryOperatorType" /> that indicates the type of operator in the expression.</returns>
		// Token: 0x170002B2 RID: 690
		// (set) Token: 0x06000D76 RID: 3446 RVA: 0x0003EF70 File Offset: 0x0003D170
		public CodeBinaryOperatorType Operator
		{
			[CompilerGenerated]
			set
			{
				this.<Operator>k__BackingField = value;
			}
		}
	}
}
