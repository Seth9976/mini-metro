using System;

namespace System.CodeDom
{
	/// <summary>Represents a reference to a local variable.</summary>
	// Token: 0x0200026F RID: 623
	[Serializable]
	public class CodeVariableReferenceExpression : CodeExpression
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeVariableReferenceExpression" /> class.</summary>
		// Token: 0x06000E77 RID: 3703 RVA: 0x0003ECF8 File Offset: 0x0003CEF8
		public CodeVariableReferenceExpression()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeVariableReferenceExpression" /> class using the specified local variable name.</summary>
		/// <param name="variableName">The name of the local variable to reference. </param>
		// Token: 0x06000E78 RID: 3704 RVA: 0x0004017B File Offset: 0x0003E37B
		public CodeVariableReferenceExpression(string variableName)
		{
			this._variableName = variableName;
		}

		/// <summary>Gets or sets the name of the local variable to reference.</summary>
		/// <returns>The name of the local variable to reference.</returns>
		// Token: 0x1700032C RID: 812
		// (get) Token: 0x06000E79 RID: 3705 RVA: 0x0004018A File Offset: 0x0003E38A
		public string VariableName
		{
			get
			{
				return this._variableName ?? string.Empty;
			}
		}

		// Token: 0x04000A27 RID: 2599
		private string _variableName;
	}
}
