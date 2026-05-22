using System;

namespace System.CodeDom
{
	/// <summary>Represents an expression that creates an array.</summary>
	// Token: 0x02000223 RID: 547
	[Serializable]
	public class CodeArrayCreateExpression : CodeExpression
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeArrayCreateExpression" /> class.</summary>
		// Token: 0x06000D4C RID: 3404 RVA: 0x0003ED20 File Offset: 0x0003CF20
		public CodeArrayCreateExpression()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeArrayCreateExpression" /> class using the specified array data type and initialization expressions.</summary>
		/// <param name="createType">A <see cref="T:System.CodeDom.CodeTypeReference" /> that indicates the data type of the array to create. </param>
		/// <param name="initializers">An array of expressions to use to initialize the array. </param>
		// Token: 0x06000D4D RID: 3405 RVA: 0x0003ED33 File Offset: 0x0003CF33
		public CodeArrayCreateExpression(CodeTypeReference createType, params CodeExpression[] initializers)
		{
			this._createType = createType;
			this._initializers.AddRange(initializers);
		}

		/// <summary>Gets or sets the type of array to create.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeTypeReference" /> that indicates the type of the array.</returns>
		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x06000D4E RID: 3406 RVA: 0x0003ED5C File Offset: 0x0003CF5C
		public CodeTypeReference CreateType
		{
			get
			{
				CodeTypeReference codeTypeReference;
				if ((codeTypeReference = this._createType) == null)
				{
					codeTypeReference = (this._createType = new CodeTypeReference(""));
				}
				return codeTypeReference;
			}
		}

		/// <summary>Gets the initializers with which to initialize the array.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeExpressionCollection" /> that indicates the initialization values.</returns>
		// Token: 0x170002A3 RID: 675
		// (get) Token: 0x06000D4F RID: 3407 RVA: 0x0003ED86 File Offset: 0x0003CF86
		public CodeExpressionCollection Initializers
		{
			get
			{
				return this._initializers;
			}
		}

		/// <summary>Gets or sets the expression that indicates the size of the array.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeExpression" /> that indicates the size of the array.</returns>
		// Token: 0x170002A4 RID: 676
		// (get) Token: 0x06000D50 RID: 3408 RVA: 0x0003ED8E File Offset: 0x0003CF8E
		public CodeExpression SizeExpression { get; }

		// Token: 0x04000988 RID: 2440
		private readonly CodeExpressionCollection _initializers = new CodeExpressionCollection();

		// Token: 0x04000989 RID: 2441
		private CodeTypeReference _createType;
	}
}
