using System;

namespace System.CodeDom
{
	/// <summary>Represents a parameter declaration for a method, property, or constructor.</summary>
	// Token: 0x02000254 RID: 596
	[Serializable]
	public class CodeParameterDeclarationExpression : CodeExpression
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeParameterDeclarationExpression" /> class.</summary>
		// Token: 0x06000E1B RID: 3611 RVA: 0x0003ECF8 File Offset: 0x0003CEF8
		public CodeParameterDeclarationExpression()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeParameterDeclarationExpression" /> class using the specified parameter type and name.</summary>
		/// <param name="type">The type of the parameter to declare. </param>
		/// <param name="name">The name of the parameter to declare. </param>
		// Token: 0x06000E1C RID: 3612 RVA: 0x0003FB4F File Offset: 0x0003DD4F
		public CodeParameterDeclarationExpression(Type type, string name)
		{
			this.Type = new CodeTypeReference(type);
			this.Name = name;
		}

		/// <summary>Gets or sets the custom attributes for the parameter declaration.</summary>
		/// <returns>An object that indicates the custom attributes.</returns>
		// Token: 0x17000303 RID: 771
		// (get) Token: 0x06000E1D RID: 3613 RVA: 0x0003FB6C File Offset: 0x0003DD6C
		public CodeAttributeDeclarationCollection CustomAttributes
		{
			get
			{
				CodeAttributeDeclarationCollection codeAttributeDeclarationCollection;
				if ((codeAttributeDeclarationCollection = this._customAttributes) == null)
				{
					codeAttributeDeclarationCollection = (this._customAttributes = new CodeAttributeDeclarationCollection());
				}
				return codeAttributeDeclarationCollection;
			}
		}

		/// <summary>Gets or sets the type of the parameter.</summary>
		/// <returns>The type of the parameter.</returns>
		// Token: 0x17000304 RID: 772
		// (get) Token: 0x06000E1E RID: 3614 RVA: 0x0003FB94 File Offset: 0x0003DD94
		// (set) Token: 0x06000E1F RID: 3615 RVA: 0x0003FBBE File Offset: 0x0003DDBE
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

		/// <summary>Gets or sets the name of the parameter.</summary>
		/// <returns>The name of the parameter.</returns>
		// Token: 0x17000305 RID: 773
		// (get) Token: 0x06000E20 RID: 3616 RVA: 0x0003FBC7 File Offset: 0x0003DDC7
		// (set) Token: 0x06000E21 RID: 3617 RVA: 0x0003FBD8 File Offset: 0x0003DDD8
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

		// Token: 0x040009FC RID: 2556
		private CodeTypeReference _type;

		// Token: 0x040009FD RID: 2557
		private string _name;

		// Token: 0x040009FE RID: 2558
		private CodeAttributeDeclarationCollection _customAttributes;
	}
}
