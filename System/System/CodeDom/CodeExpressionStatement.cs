using System;

namespace System.CodeDom
{
	/// <summary>Represents a statement that consists of a single expression.</summary>
	// Token: 0x02000242 RID: 578
	[Serializable]
	public class CodeExpressionStatement : CodeStatement
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeExpressionStatement" /> class.</summary>
		// Token: 0x06000DB7 RID: 3511 RVA: 0x0003EDC5 File Offset: 0x0003CFC5
		public CodeExpressionStatement()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeExpressionStatement" /> class by using the specified expression.</summary>
		/// <param name="expression">A <see cref="T:System.CodeDom.CodeExpression" /> for the statement. </param>
		// Token: 0x06000DB8 RID: 3512 RVA: 0x0003F363 File Offset: 0x0003D563
		public CodeExpressionStatement(CodeExpression expression)
		{
			this.Expression = expression;
		}

		/// <summary>Gets or sets the expression for the statement.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeExpression" /> that indicates the expression for the statement.</returns>
		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x06000DB9 RID: 3513 RVA: 0x0003F372 File Offset: 0x0003D572
		// (set) Token: 0x06000DBA RID: 3514 RVA: 0x0003F37A File Offset: 0x0003D57A
		public CodeExpression Expression { get; set; }
	}
}
