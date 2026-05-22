using System;
using System.Collections;
using System.Reflection;

namespace System.CodeDom
{
	/// <summary>Represents a collection of <see cref="T:System.CodeDom.CodeNamespace" /> objects.</summary>
	// Token: 0x02000250 RID: 592
	[DefaultMember("Item")]
	[Serializable]
	public class CodeNamespaceCollection : CollectionBase
	{
		/// <summary>Adds the specified <see cref="T:System.CodeDom.CodeNamespace" /> object to the collection.</summary>
		/// <returns>The index at which the new element was inserted.</returns>
		/// <param name="value">The <see cref="T:System.CodeDom.CodeNamespace" /> to add. </param>
		// Token: 0x06000DF9 RID: 3577 RVA: 0x0003ECCC File Offset: 0x0003CECC
		public int Add(CodeNamespace value)
		{
			return base.List.Add(value);
		}
	}
}
