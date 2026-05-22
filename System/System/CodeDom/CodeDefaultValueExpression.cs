using System;

namespace System.CodeDom
{
	/// <summary>Represents a reference to a default value.</summary>
	// Token: 0x02000238 RID: 568
	[Serializable]
	public class CodeDefaultValueExpression : CodeExpression
	{
		/// <summary>Gets or sets the data type reference for a default value.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeTypeReference" /> object representing a data type that has a default value.</returns>
		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x06000D9E RID: 3486 RVA: 0x0003F214 File Offset: 0x0003D414
		public CodeTypeReference Type
		{
			get
			{
				CodeTypeReference codeTypeReference;
				if ((codeTypeReference = this._type) == null)
				{
					codeTypeReference = (this._type = new CodeTypeReference(""));
				}
				return codeTypeReference;
			}
		}

		// Token: 0x040009BE RID: 2494
		private CodeTypeReference _type;
	}
}
