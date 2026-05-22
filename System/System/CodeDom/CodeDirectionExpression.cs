using System;

namespace System.CodeDom
{
	/// <summary>Represents an expression used as a method invoke parameter along with a reference direction indicator.</summary>
	// Token: 0x0200023B RID: 571
	[Serializable]
	public class CodeDirectionExpression : CodeExpression
	{
		/// <summary>Gets or sets the code expression to represent.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeExpression" /> that indicates the expression to represent.</returns>
		// Token: 0x170002CC RID: 716
		// (get) Token: 0x06000DA9 RID: 3497 RVA: 0x0003F2D5 File Offset: 0x0003D4D5
		public CodeExpression Expression { get; }
	}
}
