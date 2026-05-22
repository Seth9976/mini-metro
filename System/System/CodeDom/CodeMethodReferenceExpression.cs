using System;

namespace System.CodeDom
{
	/// <summary>Represents a reference to a method.</summary>
	// Token: 0x02000271 RID: 625
	[Serializable]
	public class CodeMethodReferenceExpression : CodeExpression
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeMethodReferenceExpression" /> class.</summary>
		// Token: 0x06000E7A RID: 3706 RVA: 0x0003ECF8 File Offset: 0x0003CEF8
		public CodeMethodReferenceExpression()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeMethodReferenceExpression" /> class using the specified target object and method name.</summary>
		/// <param name="targetObject">A <see cref="T:System.CodeDom.CodeExpression" /> that indicates the object to target. </param>
		/// <param name="methodName">The name of the method to call. </param>
		// Token: 0x06000E7B RID: 3707 RVA: 0x0004019B File Offset: 0x0003E39B
		public CodeMethodReferenceExpression(CodeExpression targetObject, string methodName)
		{
			this.TargetObject = targetObject;
			this.MethodName = methodName;
		}

		/// <summary>Gets or sets the expression that indicates the method to reference.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeExpression" /> that represents the method to reference.</returns>
		// Token: 0x1700032D RID: 813
		// (get) Token: 0x06000E7C RID: 3708 RVA: 0x000401B1 File Offset: 0x0003E3B1
		// (set) Token: 0x06000E7D RID: 3709 RVA: 0x000401B9 File Offset: 0x0003E3B9
		public CodeExpression TargetObject { get; set; }

		/// <summary>Gets or sets the name of the method to reference.</summary>
		/// <returns>The name of the method to reference.</returns>
		// Token: 0x1700032E RID: 814
		// (get) Token: 0x06000E7E RID: 3710 RVA: 0x000401C2 File Offset: 0x0003E3C2
		// (set) Token: 0x06000E7F RID: 3711 RVA: 0x000401D3 File Offset: 0x0003E3D3
		public string MethodName
		{
			get
			{
				return this._methodName ?? string.Empty;
			}
			set
			{
				this._methodName = value;
			}
		}

		/// <summary>Gets the type arguments for the current generic method reference expression.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeTypeReferenceCollection" /> containing the type arguments for the current code <see cref="T:System.CodeDom.CodeMethodReferenceExpression" />.</returns>
		// Token: 0x1700032F RID: 815
		// (get) Token: 0x06000E80 RID: 3712 RVA: 0x000401DC File Offset: 0x0003E3DC
		public CodeTypeReferenceCollection TypeArguments
		{
			get
			{
				CodeTypeReferenceCollection codeTypeReferenceCollection;
				if ((codeTypeReferenceCollection = this._typeArguments) == null)
				{
					codeTypeReferenceCollection = (this._typeArguments = new CodeTypeReferenceCollection());
				}
				return codeTypeReferenceCollection;
			}
		}

		// Token: 0x04000A39 RID: 2617
		private string _methodName;

		// Token: 0x04000A3A RID: 2618
		private CodeTypeReferenceCollection _typeArguments;
	}
}
