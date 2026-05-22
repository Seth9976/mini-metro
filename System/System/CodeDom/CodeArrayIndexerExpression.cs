using System;

namespace System.CodeDom
{
	/// <summary>Represents a reference to an index of an array.</summary>
	// Token: 0x02000224 RID: 548
	[Serializable]
	public class CodeArrayIndexerExpression : CodeExpression
	{
		/// <summary>Gets or sets the target object of the array indexer.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeExpression" /> that represents the array being indexed.</returns>
		// Token: 0x170002A5 RID: 677
		// (get) Token: 0x06000D52 RID: 3410 RVA: 0x0003ED96 File Offset: 0x0003CF96
		public CodeExpression TargetObject { get; }

		/// <summary>Gets or sets the index or indexes of the indexer expression.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeExpressionCollection" /> that indicates the index or indexes of the indexer expression.</returns>
		// Token: 0x170002A6 RID: 678
		// (get) Token: 0x06000D53 RID: 3411 RVA: 0x0003EDA0 File Offset: 0x0003CFA0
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

		// Token: 0x0400098B RID: 2443
		private CodeExpressionCollection _indices;
	}
}
