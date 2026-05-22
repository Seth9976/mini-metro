using System;

namespace System.CodeDom
{
	/// <summary>Represents a reference to the value of an argument passed to a method.</summary>
	// Token: 0x02000222 RID: 546
	[Serializable]
	public class CodeArgumentReferenceExpression : CodeExpression
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeArgumentReferenceExpression" /> class.</summary>
		// Token: 0x06000D49 RID: 3401 RVA: 0x0003ECF8 File Offset: 0x0003CEF8
		public CodeArgumentReferenceExpression()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeArgumentReferenceExpression" /> class using the specified parameter name.</summary>
		/// <param name="parameterName">The name of the parameter to reference. </param>
		// Token: 0x06000D4A RID: 3402 RVA: 0x0003ED00 File Offset: 0x0003CF00
		public CodeArgumentReferenceExpression(string parameterName)
		{
			this._parameterName = parameterName;
		}

		/// <summary>Gets or sets the name of the parameter this expression references.</summary>
		/// <returns>The name of the parameter to reference.</returns>
		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x06000D4B RID: 3403 RVA: 0x0003ED0F File Offset: 0x0003CF0F
		public string ParameterName
		{
			get
			{
				return this._parameterName ?? string.Empty;
			}
		}

		// Token: 0x04000987 RID: 2439
		private string _parameterName;
	}
}
