using System;

namespace System.CodeDom
{
	/// <summary>Represents a reference to an indexer property of an object.</summary>
	// Token: 0x02000245 RID: 581
	[Serializable]
	public class CodeIndexerExpression : CodeExpression
	{
		/// <summary>Gets or sets the target object that can be indexed.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeExpression" /> that indicates the indexer object.</returns>
		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x06000DC4 RID: 3524 RVA: 0x0003F3CC File Offset: 0x0003D5CC
		public CodeExpression TargetObject { get; }

		/// <summary>Gets the collection of indexes of the indexer expression.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeExpressionCollection" /> that indicates the index or indexes of the indexer expression.</returns>
		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x06000DC5 RID: 3525 RVA: 0x0003F3D4 File Offset: 0x0003D5D4
		public CodeExpressionCollection Indices
		{
			get
			{
				CodeExpressionCollection codeExpressionCollection;
				if ((codeExpressionCollection = this._indices) == null)
				{
					codeExpressionCollection = (this._indices = new CodeExpressionCollection());
				}
				return codeExpressionCollection;
			}
		}

		// Token: 0x040009CB RID: 2507
		private CodeExpressionCollection _indices;
	}
}
