using System;

namespace System.CodeDom
{
	/// <summary>Represents a type parameter of a generic type or method.</summary>
	// Token: 0x0200026B RID: 619
	[Serializable]
	public class CodeTypeParameter : CodeObject
	{
		/// <summary>Gets or sets the name of the type parameter.</summary>
		/// <returns>The name of the type parameter. The default is an empty string ("").</returns>
		// Token: 0x17000324 RID: 804
		// (get) Token: 0x06000E66 RID: 3686 RVA: 0x00040043 File Offset: 0x0003E243
		public string Name
		{
			get
			{
				return this._name ?? string.Empty;
			}
		}

		/// <summary>Gets the constraints for the type parameter.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeTypeReferenceCollection" /> object that contains the constraints for the type parameter.</returns>
		// Token: 0x17000325 RID: 805
		// (get) Token: 0x06000E67 RID: 3687 RVA: 0x00040054 File Offset: 0x0003E254
		public CodeTypeReferenceCollection Constraints
		{
			get
			{
				CodeTypeReferenceCollection codeTypeReferenceCollection;
				if ((codeTypeReferenceCollection = this._constraints) == null)
				{
					codeTypeReferenceCollection = (this._constraints = new CodeTypeReferenceCollection());
				}
				return codeTypeReferenceCollection;
			}
		}

		/// <summary>Gets the custom attributes of the type parameter.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeAttributeDeclarationCollection" /> that indicates the custom attributes of the type parameter. The default is null.</returns>
		// Token: 0x17000326 RID: 806
		// (get) Token: 0x06000E68 RID: 3688 RVA: 0x0004007C File Offset: 0x0003E27C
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

		// Token: 0x04000A20 RID: 2592
		private string _name;

		// Token: 0x04000A21 RID: 2593
		private CodeAttributeDeclarationCollection _customAttributes;

		// Token: 0x04000A22 RID: 2594
		private CodeTypeReferenceCollection _constraints;
	}
}
