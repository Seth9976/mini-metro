using System;
using System.Collections;
using System.Reflection;

namespace System.CodeDom
{
	/// <summary>Represents a collection of <see cref="T:System.CodeDom.CodeTypeDeclaration" /> objects.</summary>
	// Token: 0x02000266 RID: 614
	[DefaultMember("Item")]
	[Serializable]
	public class CodeTypeDeclarationCollection : CollectionBase
	{
		/// <summary>Adds the specified <see cref="T:System.CodeDom.CodeTypeDeclaration" /> object to the collection.</summary>
		/// <returns>The index at which the new element was inserted.</returns>
		/// <param name="value">The <see cref="T:System.CodeDom.CodeTypeDeclaration" /> object to add. </param>
		// Token: 0x06000E50 RID: 3664 RVA: 0x0003ECCC File Offset: 0x0003CECC
		public int Add(CodeTypeDeclaration value)
		{
			return base.List.Add(value);
		}
	}
}
