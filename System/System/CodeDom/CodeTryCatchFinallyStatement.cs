using System;

namespace System.CodeDom
{
	/// <summary>Represents a try block with any number of catch clauses and, optionally, a finally block.</summary>
	// Token: 0x02000263 RID: 611
	[Serializable]
	public class CodeTryCatchFinallyStatement : CodeStatement
	{
		/// <summary>Gets the statements to try.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeStatementCollection" /> that indicates the statements to try.</returns>
		// Token: 0x17000310 RID: 784
		// (get) Token: 0x06000E40 RID: 3648 RVA: 0x0003FD24 File Offset: 0x0003DF24
		public CodeStatementCollection TryStatements { get; } = new CodeStatementCollection();

		/// <summary>Gets the catch clauses to use.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeCatchClauseCollection" /> that indicates the catch clauses to use.</returns>
		// Token: 0x17000311 RID: 785
		// (get) Token: 0x06000E41 RID: 3649 RVA: 0x0003FD2C File Offset: 0x0003DF2C
		public CodeCatchClauseCollection CatchClauses { get; } = new CodeCatchClauseCollection();

		/// <summary>Gets the finally statements to use.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeStatementCollection" /> that indicates the finally statements.</returns>
		// Token: 0x17000312 RID: 786
		// (get) Token: 0x06000E42 RID: 3650 RVA: 0x0003FD34 File Offset: 0x0003DF34
		public CodeStatementCollection FinallyStatements { get; } = new CodeStatementCollection();
	}
}
