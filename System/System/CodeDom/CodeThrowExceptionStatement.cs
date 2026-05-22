using System;

namespace System.CodeDom
{
	/// <summary>Represents a statement that throws an exception.</summary>
	// Token: 0x02000262 RID: 610
	[Serializable]
	public class CodeThrowExceptionStatement : CodeStatement
	{
		/// <summary>Gets or sets the exception to throw.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeExpression" /> representing an instance of the exception to throw.</returns>
		// Token: 0x1700030F RID: 783
		// (get) Token: 0x06000E3E RID: 3646 RVA: 0x0003FCF3 File Offset: 0x0003DEF3
		public CodeExpression ToThrow { get; }
	}
}
