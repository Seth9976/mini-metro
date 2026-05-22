using System;

namespace System.CodeDom
{
	/// <summary>Represents a for statement, or a loop through a block of statements, using a test expression as a condition for continuing to loop.</summary>
	// Token: 0x02000246 RID: 582
	[Serializable]
	public class CodeIterationStatement : CodeStatement
	{
		/// <summary>Gets or sets the loop initialization statement.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeStatement" /> that indicates the loop initialization statement.</returns>
		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x06000DC7 RID: 3527 RVA: 0x0003F40C File Offset: 0x0003D60C
		public CodeStatement InitStatement { get; }

		/// <summary>Gets or sets the expression to test as the condition that continues the loop.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeExpression" /> that indicates the expression to test.</returns>
		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x06000DC8 RID: 3528 RVA: 0x0003F414 File Offset: 0x0003D614
		public CodeExpression TestExpression { get; }

		/// <summary>Gets or sets the statement that is called after each loop cycle.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeStatement" /> that indicates the per cycle increment statement.</returns>
		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x06000DC9 RID: 3529 RVA: 0x0003F41C File Offset: 0x0003D61C
		public CodeStatement IncrementStatement { get; }

		/// <summary>Gets the collection of statements to be executed within the loop.</summary>
		/// <returns>An array of type <see cref="T:System.CodeDom.CodeStatement" /> that indicates the statements within the loop.</returns>
		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x06000DCA RID: 3530 RVA: 0x0003F424 File Offset: 0x0003D624
		public CodeStatementCollection Statements { get; } = new CodeStatementCollection();
	}
}
