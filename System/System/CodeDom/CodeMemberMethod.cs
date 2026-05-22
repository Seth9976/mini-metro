using System;
using System.Runtime.CompilerServices;

namespace System.CodeDom
{
	/// <summary>Represents a declaration for a method of a type.</summary>
	// Token: 0x0200024B RID: 587
	[Serializable]
	public class CodeMemberMethod : CodeTypeMember
	{
		/// <summary>Gets or sets the data type of the return value of the method.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeTypeReference" /> that indicates the data type of the value returned by the method.</returns>
		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x06000DDA RID: 3546 RVA: 0x0003F510 File Offset: 0x0003D710
		public CodeTypeReference ReturnType
		{
			get
			{
				CodeTypeReference codeTypeReference;
				if ((codeTypeReference = this._returnType) == null)
				{
					codeTypeReference = (this._returnType = new CodeTypeReference(typeof(void).FullName));
				}
				return codeTypeReference;
			}
		}

		/// <summary>Gets the statements within the method.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeStatementCollection" /> that indicates the statements within the method.</returns>
		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x06000DDB RID: 3547 RVA: 0x0003F544 File Offset: 0x0003D744
		public CodeStatementCollection Statements
		{
			get
			{
				if ((this._populated & 2) == 0)
				{
					this._populated |= 2;
					EventHandler populateStatements = this.PopulateStatements;
					if (populateStatements != null)
					{
						populateStatements(this, EventArgs.Empty);
					}
				}
				return this._statements;
			}
		}

		/// <summary>Gets the parameter declarations for the method.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeParameterDeclarationExpressionCollection" /> that indicates the method parameters.</returns>
		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x06000DDC RID: 3548 RVA: 0x0003F57B File Offset: 0x0003D77B
		public CodeParameterDeclarationExpressionCollection Parameters
		{
			get
			{
				if ((this._populated & 1) == 0)
				{
					this._populated |= 1;
					EventHandler populateParameters = this.PopulateParameters;
					if (populateParameters != null)
					{
						populateParameters(this, EventArgs.Empty);
					}
				}
				return this._parameters;
			}
		}

		/// <summary>Gets or sets the data type of the interface this method, if private, implements a method of, if any.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeTypeReference" /> that indicates the data type of the interface with the method that the private method whose declaration is represented by this <see cref="T:System.CodeDom.CodeMemberMethod" /> implements.</returns>
		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x06000DDD RID: 3549 RVA: 0x0003F5B2 File Offset: 0x0003D7B2
		public CodeTypeReference PrivateImplementationType { get; }

		/// <summary>Gets the data types of the interfaces implemented by this method, unless it is a private method implementation, which is indicated by the <see cref="P:System.CodeDom.CodeMemberMethod.PrivateImplementationType" /> property.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeTypeReferenceCollection" /> that indicates the interfaces implemented by this method.</returns>
		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x06000DDE RID: 3550 RVA: 0x0003F5BC File Offset: 0x0003D7BC
		public CodeTypeReferenceCollection ImplementationTypes
		{
			get
			{
				if (this._implementationTypes == null)
				{
					this._implementationTypes = new CodeTypeReferenceCollection();
				}
				if ((this._populated & 4) == 0)
				{
					this._populated |= 4;
					EventHandler populateImplementationTypes = this.PopulateImplementationTypes;
					if (populateImplementationTypes != null)
					{
						populateImplementationTypes(this, EventArgs.Empty);
					}
				}
				return this._implementationTypes;
			}
		}

		/// <summary>Gets the custom attributes of the return type of the method.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeAttributeDeclarationCollection" /> that indicates the custom attributes.</returns>
		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x06000DDF RID: 3551 RVA: 0x0003F614 File Offset: 0x0003D814
		public CodeAttributeDeclarationCollection ReturnTypeCustomAttributes
		{
			get
			{
				CodeAttributeDeclarationCollection codeAttributeDeclarationCollection;
				if ((codeAttributeDeclarationCollection = this._returnAttributes) == null)
				{
					codeAttributeDeclarationCollection = (this._returnAttributes = new CodeAttributeDeclarationCollection());
				}
				return codeAttributeDeclarationCollection;
			}
		}

		/// <summary>Gets the type parameters for the current generic method.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeTypeParameterCollection" /> that contains the type parameters for the generic method.</returns>
		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x06000DE0 RID: 3552 RVA: 0x0003F63C File Offset: 0x0003D83C
		public CodeTypeParameterCollection TypeParameters
		{
			get
			{
				CodeTypeParameterCollection codeTypeParameterCollection;
				if ((codeTypeParameterCollection = this._typeParameters) == null)
				{
					codeTypeParameterCollection = (this._typeParameters = new CodeTypeParameterCollection());
				}
				return codeTypeParameterCollection;
			}
		}

		// Token: 0x040009D8 RID: 2520
		private readonly CodeParameterDeclarationExpressionCollection _parameters = new CodeParameterDeclarationExpressionCollection();

		// Token: 0x040009D9 RID: 2521
		private readonly CodeStatementCollection _statements = new CodeStatementCollection();

		// Token: 0x040009DA RID: 2522
		private CodeTypeReference _returnType;

		// Token: 0x040009DB RID: 2523
		private CodeTypeReferenceCollection _implementationTypes;

		// Token: 0x040009DC RID: 2524
		private CodeAttributeDeclarationCollection _returnAttributes;

		// Token: 0x040009DD RID: 2525
		private CodeTypeParameterCollection _typeParameters;

		// Token: 0x040009DE RID: 2526
		private int _populated;

		// Token: 0x040009DF RID: 2527
		[CompilerGenerated]
		private EventHandler PopulateParameters;

		// Token: 0x040009E0 RID: 2528
		[CompilerGenerated]
		private EventHandler PopulateStatements;

		// Token: 0x040009E1 RID: 2529
		[CompilerGenerated]
		private EventHandler PopulateImplementationTypes;
	}
}
