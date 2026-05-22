using System;

namespace System.CodeDom
{
	/// <summary>Represents an expression cast to a data type or interface.</summary>
	// Token: 0x0200022E RID: 558
	[Serializable]
	public class CodeCastExpression : CodeExpression
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeCastExpression" /> class.</summary>
		// Token: 0x06000D77 RID: 3447 RVA: 0x0003ECF8 File Offset: 0x0003CEF8
		public CodeCastExpression()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeCastExpression" /> class using the specified destination type and expression.</summary>
		/// <param name="targetType">The name of the destination type of the cast. </param>
		/// <param name="expression">The <see cref="T:System.CodeDom.CodeExpression" /> to cast. </param>
		// Token: 0x06000D78 RID: 3448 RVA: 0x0003EF79 File Offset: 0x0003D179
		public CodeCastExpression(string targetType, CodeExpression expression)
		{
			this.TargetType = new CodeTypeReference(targetType);
			this.Expression = expression;
		}

		/// <summary>Gets or sets the destination type of the cast.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeTypeReference" /> that indicates the destination type to cast to.</returns>
		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x06000D79 RID: 3449 RVA: 0x0003EF94 File Offset: 0x0003D194
		// (set) Token: 0x06000D7A RID: 3450 RVA: 0x0003EFBE File Offset: 0x0003D1BE
		public CodeTypeReference TargetType
		{
			get
			{
				CodeTypeReference codeTypeReference;
				if ((codeTypeReference = this._targetType) == null)
				{
					codeTypeReference = (this._targetType = new CodeTypeReference(""));
				}
				return codeTypeReference;
			}
			set
			{
				this._targetType = value;
			}
		}

		/// <summary>Gets or sets the expression to cast.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeExpression" /> that indicates the code to cast.</returns>
		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x06000D7B RID: 3451 RVA: 0x0003EFC7 File Offset: 0x0003D1C7
		// (set) Token: 0x06000D7C RID: 3452 RVA: 0x0003EFCF File Offset: 0x0003D1CF
		public CodeExpression Expression { get; set; }

		// Token: 0x040009AB RID: 2475
		private CodeTypeReference _targetType;
	}
}
