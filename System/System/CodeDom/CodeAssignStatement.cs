using System;

namespace System.CodeDom
{
	/// <summary>Represents a simple assignment statement.</summary>
	// Token: 0x02000225 RID: 549
	[Serializable]
	public class CodeAssignStatement : CodeStatement
	{
		/// <summary>Gets or sets the expression representing the object or reference to assign to.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeExpression" /> that indicates the object or reference to assign to.</returns>
		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x06000D55 RID: 3413 RVA: 0x0003EDCD File Offset: 0x0003CFCD
		// (set) Token: 0x06000D56 RID: 3414 RVA: 0x0003EDD5 File Offset: 0x0003CFD5
		public CodeExpression Left { get; set; }

		/// <summary>Gets or sets the expression representing the object or reference to assign.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeExpression" /> that indicates the object or reference to assign.</returns>
		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x06000D57 RID: 3415 RVA: 0x0003EDDE File Offset: 0x0003CFDE
		// (set) Token: 0x06000D58 RID: 3416 RVA: 0x0003EDE6 File Offset: 0x0003CFE6
		public CodeExpression Right { get; set; }
	}
}
