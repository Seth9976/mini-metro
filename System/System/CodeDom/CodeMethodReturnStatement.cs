using System;

namespace System.CodeDom
{
	/// <summary>Represents a return value statement.</summary>
	// Token: 0x0200024E RID: 590
	[Serializable]
	public class CodeMethodReturnStatement : CodeStatement
	{
		/// <summary>Gets or sets the return value.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeExpression" /> that indicates the value to return for the return statement, or null if the statement is part of a subroutine.</returns>
		// Token: 0x170002F2 RID: 754
		// (get) Token: 0x06000DF1 RID: 3569 RVA: 0x0003F7C5 File Offset: 0x0003D9C5
		// (set) Token: 0x06000DF2 RID: 3570 RVA: 0x0003F7CD File Offset: 0x0003D9CD
		public CodeExpression Expression { get; set; }
	}
}
