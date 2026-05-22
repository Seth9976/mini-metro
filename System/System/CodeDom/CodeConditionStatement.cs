using System;

namespace System.CodeDom
{
	/// <summary>Represents a conditional branch statement, typically represented as an if statement.</summary>
	// Token: 0x02000236 RID: 566
	[Serializable]
	public class CodeConditionStatement : CodeStatement
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeConditionStatement" /> class.</summary>
		// Token: 0x06000D94 RID: 3476 RVA: 0x0003F169 File Offset: 0x0003D369
		public CodeConditionStatement()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeConditionStatement" /> class using the specified condition and statements.</summary>
		/// <param name="condition">A <see cref="T:System.CodeDom.CodeExpression" /> that indicates the expression to evaluate. </param>
		/// <param name="trueStatements">An array of type <see cref="T:System.CodeDom.CodeStatement" /> containing the statements to execute if the condition is true. </param>
		// Token: 0x06000D95 RID: 3477 RVA: 0x0003F187 File Offset: 0x0003D387
		public CodeConditionStatement(CodeExpression condition, params CodeStatement[] trueStatements)
		{
			this.Condition = condition;
			this.TrueStatements.AddRange(trueStatements);
		}

		/// <summary>Gets or sets the expression to evaluate true or false.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeExpression" /> to evaluate true or false.</returns>
		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x06000D96 RID: 3478 RVA: 0x0003F1B8 File Offset: 0x0003D3B8
		// (set) Token: 0x06000D97 RID: 3479 RVA: 0x0003F1C0 File Offset: 0x0003D3C0
		public CodeExpression Condition { get; set; }

		/// <summary>Gets the collection of statements to execute if the conditional expression evaluates to true.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeStatementCollection" /> containing the statements to execute if the conditional expression evaluates to true.</returns>
		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x06000D98 RID: 3480 RVA: 0x0003F1C9 File Offset: 0x0003D3C9
		public CodeStatementCollection TrueStatements { get; } = new CodeStatementCollection();

		/// <summary>Gets the collection of statements to execute if the conditional expression evaluates to false.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeStatementCollection" /> containing the statements to execute if the conditional expression evaluates to false.</returns>
		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x06000D99 RID: 3481 RVA: 0x0003F1D1 File Offset: 0x0003D3D1
		public CodeStatementCollection FalseStatements { get; } = new CodeStatementCollection();
	}
}
