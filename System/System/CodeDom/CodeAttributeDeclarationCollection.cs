using System;
using System.Collections;
using System.Reflection;

namespace System.CodeDom
{
	/// <summary>Represents a collection of <see cref="T:System.CodeDom.CodeAttributeDeclaration" /> objects.</summary>
	// Token: 0x0200022A RID: 554
	[DefaultMember("Item")]
	[Serializable]
	public class CodeAttributeDeclarationCollection : CollectionBase
	{
		/// <summary>Adds a <see cref="T:System.CodeDom.CodeAttributeDeclaration" /> object with the specified value to the collection.</summary>
		/// <returns>The index at which the new element was inserted.</returns>
		/// <param name="value">The <see cref="T:System.CodeDom.CodeAttributeDeclaration" /> object to add. </param>
		// Token: 0x06000D6E RID: 3438 RVA: 0x0003ECCC File Offset: 0x0003CECC
		public int Add(CodeAttributeDeclaration value)
		{
			return base.List.Add(value);
		}
	}
}
