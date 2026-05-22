using System;

namespace System.CodeDom
{
	/// <summary>Represents a declaration for a property of a type.</summary>
	// Token: 0x0200024C RID: 588
	[Serializable]
	public class CodeMemberProperty : CodeTypeMember
	{
		/// <summary>Gets or sets the data type of the interface, if any, this property, if private, implements.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeTypeReference" /> that indicates the data type of the interface, if any, the property, if private, implements.</returns>
		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x06000DE2 RID: 3554 RVA: 0x0003F67F File Offset: 0x0003D87F
		public CodeTypeReference PrivateImplementationType { get; }

		/// <summary>Gets the data types of any interfaces that the property implements.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeTypeReferenceCollection" /> that indicates the data types the property implements.</returns>
		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x06000DE3 RID: 3555 RVA: 0x0003F688 File Offset: 0x0003D888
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

		/// <summary>Gets or sets the data type of the property.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeTypeReference" /> that indicates the data type of the property.</returns>
		// Token: 0x170002EA RID: 746
		// (get) Token: 0x06000DE4 RID: 3556 RVA: 0x0003F6B0 File Offset: 0x0003D8B0
		// (set) Token: 0x06000DE5 RID: 3557 RVA: 0x0003F6DA File Offset: 0x0003D8DA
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

		/// <summary>Gets or sets a value indicating whether the property has a get method accessor.</summary>
		/// <returns>true if the Count property of the <see cref="P:System.CodeDom.CodeMemberProperty.GetStatements" /> collection is non-zero, or if the value of this property has been set to true; otherwise, false.</returns>
		// Token: 0x170002EB RID: 747
		// (get) Token: 0x06000DE6 RID: 3558 RVA: 0x0003F6E3 File Offset: 0x0003D8E3
		public bool HasGet
		{
			get
			{
				return this._hasGet || this.GetStatements.Count > 0;
			}
		}

		/// <summary>Gets or sets a value indicating whether the property has a set method accessor.</summary>
		/// <returns>true if the <see cref="P:System.Collections.CollectionBase.Count" /> property of the <see cref="P:System.CodeDom.CodeMemberProperty.SetStatements" /> collection is non-zero; otherwise, false.</returns>
		// Token: 0x170002EC RID: 748
		// (get) Token: 0x06000DE7 RID: 3559 RVA: 0x0003F6FD File Offset: 0x0003D8FD
		public bool HasSet
		{
			get
			{
				return this._hasSet || this.SetStatements.Count > 0;
			}
		}

		/// <summary>Gets the collection of get statements for the property.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeStatementCollection" /> that contains the get statements for the member property.</returns>
		// Token: 0x170002ED RID: 749
		// (get) Token: 0x06000DE8 RID: 3560 RVA: 0x0003F717 File Offset: 0x0003D917
		public CodeStatementCollection GetStatements { get; } = new CodeStatementCollection();

		/// <summary>Gets the collection of set statements for the property.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeStatementCollection" /> that contains the set statements for the member property.</returns>
		// Token: 0x170002EE RID: 750
		// (get) Token: 0x06000DE9 RID: 3561 RVA: 0x0003F71F File Offset: 0x0003D91F
		public CodeStatementCollection SetStatements { get; } = new CodeStatementCollection();

		/// <summary>Gets the collection of declaration expressions for the property.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeParameterDeclarationExpressionCollection" /> that indicates the declaration expressions for the property.</returns>
		// Token: 0x170002EF RID: 751
		// (get) Token: 0x06000DEA RID: 3562 RVA: 0x0003F727 File Offset: 0x0003D927
		public CodeParameterDeclarationExpressionCollection Parameters { get; } = new CodeParameterDeclarationExpressionCollection();

		// Token: 0x040009E3 RID: 2531
		private CodeTypeReference _type;

		// Token: 0x040009E4 RID: 2532
		private bool _hasGet;

		// Token: 0x040009E5 RID: 2533
		private bool _hasSet;

		// Token: 0x040009E6 RID: 2534
		private CodeTypeReferenceCollection _implementationTypes;
	}
}
