using System;

namespace System.CodeDom
{
	/// <summary>Provides a base class for a member of a type. Type members include fields, methods, properties, constructors and nested types.</summary>
	// Token: 0x02000268 RID: 616
	[Serializable]
	public class CodeTypeMember : CodeObject
	{
		/// <summary>Gets or sets the name of the member.</summary>
		/// <returns>The name of the member.</returns>
		// Token: 0x1700031C RID: 796
		// (get) Token: 0x06000E54 RID: 3668 RVA: 0x0003FF1A File Offset: 0x0003E11A
		// (set) Token: 0x06000E55 RID: 3669 RVA: 0x0003FF2B File Offset: 0x0003E12B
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

		/// <summary>Gets or sets the attributes of the member.</summary>
		/// <returns>A bitwise combination of the <see cref="T:System.CodeDom.MemberAttributes" /> values used to indicate the attributes of the member. The default value is <see cref="F:System.CodeDom.MemberAttributes.Private" /> | <see cref="F:System.CodeDom.MemberAttributes.Final" />. </returns>
		// Token: 0x1700031D RID: 797
		// (get) Token: 0x06000E56 RID: 3670 RVA: 0x0003FF34 File Offset: 0x0003E134
		// (set) Token: 0x06000E57 RID: 3671 RVA: 0x0003FF3C File Offset: 0x0003E13C
		public MemberAttributes Attributes { get; set; } = (MemberAttributes)20482;

		/// <summary>Gets or sets the custom attributes of the member.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeAttributeDeclarationCollection" /> that indicates the custom attributes of the member.</returns>
		// Token: 0x1700031E RID: 798
		// (get) Token: 0x06000E58 RID: 3672 RVA: 0x0003FF48 File Offset: 0x0003E148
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

		/// <summary>Gets or sets the line on which the type member statement occurs.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeLinePragma" /> object that indicates the location of the type member declaration.</returns>
		// Token: 0x1700031F RID: 799
		// (get) Token: 0x06000E59 RID: 3673 RVA: 0x0003FF6D File Offset: 0x0003E16D
		public CodeLinePragma LinePragma { get; }

		/// <summary>Gets the collection of comments for the type member.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeCommentStatementCollection" /> that indicates the comments for the member.</returns>
		// Token: 0x17000320 RID: 800
		// (get) Token: 0x06000E5A RID: 3674 RVA: 0x0003FF75 File Offset: 0x0003E175
		public CodeCommentStatementCollection Comments { get; } = new CodeCommentStatementCollection();

		/// <summary>Gets the start directives for the member.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeDirectiveCollection" /> object containing start directives.</returns>
		// Token: 0x17000321 RID: 801
		// (get) Token: 0x06000E5B RID: 3675 RVA: 0x0003FF80 File Offset: 0x0003E180
		public CodeDirectiveCollection StartDirectives
		{
			get
			{
				CodeDirectiveCollection codeDirectiveCollection;
				if ((codeDirectiveCollection = this._startDirectives) == null)
				{
					codeDirectiveCollection = (this._startDirectives = new CodeDirectiveCollection());
				}
				return codeDirectiveCollection;
			}
		}

		/// <summary>Gets the end directives for the member.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeDirectiveCollection" /> object containing end directives.</returns>
		// Token: 0x17000322 RID: 802
		// (get) Token: 0x06000E5C RID: 3676 RVA: 0x0003FFA8 File Offset: 0x0003E1A8
		public CodeDirectiveCollection EndDirectives
		{
			get
			{
				CodeDirectiveCollection codeDirectiveCollection;
				if ((codeDirectiveCollection = this._endDirectives) == null)
				{
					codeDirectiveCollection = (this._endDirectives = new CodeDirectiveCollection());
				}
				return codeDirectiveCollection;
			}
		}

		// Token: 0x04000A18 RID: 2584
		private string _name;

		// Token: 0x04000A19 RID: 2585
		private CodeAttributeDeclarationCollection _customAttributes;

		// Token: 0x04000A1A RID: 2586
		private CodeDirectiveCollection _startDirectives;

		// Token: 0x04000A1B RID: 2587
		private CodeDirectiveCollection _endDirectives;
	}
}
