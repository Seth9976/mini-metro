using System;

namespace System.CodeDom
{
	/// <summary>Represents a variable declaration.</summary>
	// Token: 0x0200026E RID: 622
	[Serializable]
	public class CodeVariableDeclarationStatement : CodeStatement
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeVariableDeclarationStatement" /> class.</summary>
		// Token: 0x06000E6F RID: 3695 RVA: 0x0003EDC5 File Offset: 0x0003CFC5
		public CodeVariableDeclarationStatement()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeVariableDeclarationStatement" /> class using the specified data type, variable name, and initialization expression.</summary>
		/// <param name="type">The data type of the variable. </param>
		/// <param name="name">The name of the variable. </param>
		/// <param name="initExpression">A <see cref="T:System.CodeDom.CodeExpression" /> that indicates the initialization expression for the variable. </param>
		// Token: 0x06000E70 RID: 3696 RVA: 0x000400FB File Offset: 0x0003E2FB
		public CodeVariableDeclarationStatement(Type type, string name, CodeExpression initExpression)
		{
			this.Type = new CodeTypeReference(type);
			this.Name = name;
			this.InitExpression = initExpression;
		}

		/// <summary>Gets or sets the initialization expression for the variable.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeExpression" /> that indicates the initialization expression for the variable.</returns>
		// Token: 0x17000329 RID: 809
		// (get) Token: 0x06000E71 RID: 3697 RVA: 0x0004011D File Offset: 0x0003E31D
		// (set) Token: 0x06000E72 RID: 3698 RVA: 0x00040125 File Offset: 0x0003E325
		public CodeExpression InitExpression { get; set; }

		/// <summary>Gets or sets the name of the variable.</summary>
		/// <returns>The name of the variable.</returns>
		// Token: 0x1700032A RID: 810
		// (get) Token: 0x06000E73 RID: 3699 RVA: 0x0004012E File Offset: 0x0003E32E
		// (set) Token: 0x06000E74 RID: 3700 RVA: 0x0004013F File Offset: 0x0003E33F
		public string Name
		{
			get
			{
				return this._name ?? string.Empty;
			}
			set
			{
				this._name = value;
			}
		}

		/// <summary>Gets or sets the data type of the variable.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeTypeReference" /> that indicates the data type of the variable.</returns>
		// Token: 0x1700032B RID: 811
		// (get) Token: 0x06000E75 RID: 3701 RVA: 0x00040148 File Offset: 0x0003E348
		// (set) Token: 0x06000E76 RID: 3702 RVA: 0x00040172 File Offset: 0x0003E372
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
			set
			{
				this._type = value;
			}
		}

		// Token: 0x04000A24 RID: 2596
		private CodeTypeReference _type;

		// Token: 0x04000A25 RID: 2597
		private string _name;
	}
}
