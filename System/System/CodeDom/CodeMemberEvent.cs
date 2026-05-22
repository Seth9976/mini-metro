using System;

namespace System.CodeDom
{
	/// <summary>Represents a declaration for an event of a type.</summary>
	// Token: 0x02000249 RID: 585
	[Serializable]
	public class CodeMemberEvent : CodeTypeMember
	{
		/// <summary>Gets or sets the data type of the delegate type that handles the event.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeTypeReference" /> that indicates the delegate type that handles the event.</returns>
		// Token: 0x170002DC RID: 732
		// (get) Token: 0x06000DD0 RID: 3536 RVA: 0x0003F450 File Offset: 0x0003D650
		// (set) Token: 0x06000DD1 RID: 3537 RVA: 0x0003F47A File Offset: 0x0003D67A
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

		/// <summary>Gets or sets the privately implemented data type, if any.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeTypeReference" /> that indicates the data type that the event privately implements.</returns>
		// Token: 0x170002DD RID: 733
		// (get) Token: 0x06000DD2 RID: 3538 RVA: 0x0003F483 File Offset: 0x0003D683
		public CodeTypeReference PrivateImplementationType { get; }

		/// <summary>Gets or sets the data type that the member event implements.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeTypeReferenceCollection" /> that indicates the data type or types that the member event implements.</returns>
		// Token: 0x170002DE RID: 734
		// (get) Token: 0x06000DD3 RID: 3539 RVA: 0x0003F48C File Offset: 0x0003D68C
		public CodeTypeReferenceCollection ImplementationTypes
		{
			get
			{
				CodeTypeReferenceCollection codeTypeReferenceCollection;
				if ((codeTypeReferenceCollection = this._implementationTypes) == null)
				{
					codeTypeReferenceCollection = (this._implementationTypes = new CodeTypeReferenceCollection());
				}
				return codeTypeReferenceCollection;
			}
		}

		// Token: 0x040009D3 RID: 2515
		private CodeTypeReference _type;

		// Token: 0x040009D4 RID: 2516
		private CodeTypeReferenceCollection _implementationTypes;
	}
}
