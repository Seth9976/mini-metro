using System;
using System.Collections;
using System.Reflection;

namespace System.CodeDom
{
	/// <summary>Represents a collection of <see cref="T:System.CodeDom.CodeCommentStatement" /> objects.</summary>
	// Token: 0x02000234 RID: 564
	[DefaultMember("Item")]
	[Serializable]
	public class CodeCommentStatementCollection : CollectionBase
	{
		/// <summary>Adds the specified <see cref="T:System.CodeDom.CodeCommentStatement" /> object to the collection.</summary>
		/// <returns>The index at which the new element was inserted.</returns>
		/// <param name="value">The <see cref="T:System.CodeDom.CodeCommentStatement" /> object to add. </param>
		// Token: 0x06000D8D RID: 3469 RVA: 0x0003ECCC File Offset: 0x0003CECC
		public int Add(CodeCommentStatement value)
		{
			return base.List.Add(value);
		}
	}
}
