using System;

namespace System.CodeDom
{
	/// <summary>Represents a catch exception block of a try/catch statement.</summary>
	// Token: 0x0200022F RID: 559
	[Serializable]
	public class CodeCatchClause
	{
		/// <summary>Gets or sets the variable name of the exception that the catch clause handles.</summary>
		/// <returns>The name for the exception variable that the catch clause handles.</returns>
		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x06000D7E RID: 3454 RVA: 0x0003EFD8 File Offset: 0x0003D1D8
		public string LocalName
		{
			get
			{
				return this._localName ?? string.Empty;
			}
		}

		/// <summary>Gets or sets the type of the exception to handle with the catch block.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeTypeReference" /> that indicates the type of the exception to handle.</returns>
		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x06000D7F RID: 3455 RVA: 0x0003EFEC File Offset: 0x0003D1EC
		public CodeTypeReference CatchExceptionType
		{
			get
			{
				CodeTypeReference codeTypeReference;
				if ((codeTypeReference = this._catchExceptionType) == null)
				{
					codeTypeReference = (this._catchExceptionType = new CodeTypeReference(typeof(Exception)));
				}
				return codeTypeReference;
			}
		}

		/// <summary>Gets the statements within the catch block.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeStatementCollection" /> containing the statements within the catch block.</returns>
		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x06000D80 RID: 3456 RVA: 0x0003F01C File Offset: 0x0003D21C
		public CodeStatementCollection Statements
		{
			get
			{
				CodeStatementCollection codeStatementCollection;
				if ((codeStatementCollection = this._statements) == null)
				{
					codeStatementCollection = (this._statements = new CodeStatementCollection());
				}
				return codeStatementCollection;
			}
		}

		// Token: 0x040009AD RID: 2477
		private CodeStatementCollection _statements;

		// Token: 0x040009AE RID: 2478
		private CodeTypeReference _catchExceptionType;

		// Token: 0x040009AF RID: 2479
		private string _localName;
	}
}
