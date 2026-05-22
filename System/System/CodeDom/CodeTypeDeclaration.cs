using System;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace System.CodeDom
{
	/// <summary>Represents a type declaration for a class, structure, interface, or enumeration.</summary>
	// Token: 0x02000265 RID: 613
	[Serializable]
	public class CodeTypeDeclaration : CodeTypeMember
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeTypeDeclaration" /> class.</summary>
		// Token: 0x06000E44 RID: 3652 RVA: 0x0003FD4F File Offset: 0x0003DF4F
		public CodeTypeDeclaration()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeTypeDeclaration" /> class with the specified name.</summary>
		/// <param name="name">The name for the new type. </param>
		// Token: 0x06000E45 RID: 3653 RVA: 0x0003FD74 File Offset: 0x0003DF74
		public CodeTypeDeclaration(string name)
		{
			base.Name = name;
		}

		/// <summary>Gets or sets the attributes of the type.</summary>
		/// <returns>A <see cref="T:System.Reflection.TypeAttributes" /> object that indicates the attributes of the type.</returns>
		// Token: 0x17000313 RID: 787
		// (get) Token: 0x06000E46 RID: 3654 RVA: 0x0003FDA0 File Offset: 0x0003DFA0
		// (set) Token: 0x06000E47 RID: 3655 RVA: 0x0003FDA8 File Offset: 0x0003DFA8
		public TypeAttributes TypeAttributes { get; set; } = TypeAttributes.Public;

		/// <summary>Gets the base types of the type.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeTypeReferenceCollection" /> object that indicates the base types of the type.</returns>
		// Token: 0x17000314 RID: 788
		// (get) Token: 0x06000E48 RID: 3656 RVA: 0x0003FDB1 File Offset: 0x0003DFB1
		public CodeTypeReferenceCollection BaseTypes
		{
			get
			{
				if ((this._populated & 1) == 0)
				{
					this._populated |= 1;
					EventHandler populateBaseTypes = this.PopulateBaseTypes;
					if (populateBaseTypes != null)
					{
						populateBaseTypes(this, EventArgs.Empty);
					}
				}
				return this._baseTypes;
			}
		}

		/// <summary>Gets or sets a value indicating whether the type is an enumeration.</summary>
		/// <returns>true if the type is an enumeration; otherwise, false.</returns>
		// Token: 0x17000315 RID: 789
		// (get) Token: 0x06000E49 RID: 3657 RVA: 0x0003FDE8 File Offset: 0x0003DFE8
		// (set) Token: 0x06000E4A RID: 3658 RVA: 0x0003FDF0 File Offset: 0x0003DFF0
		public bool IsEnum
		{
			get
			{
				return this._isEnum;
			}
			set
			{
				if (value)
				{
					this.TypeAttributes &= ~TypeAttributes.ClassSemanticsMask;
					this._isStruct = false;
				}
				this._isEnum = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether the type is an interface.</summary>
		/// <returns>true if the type is an interface; otherwise, false.</returns>
		// Token: 0x17000316 RID: 790
		// (get) Token: 0x06000E4B RID: 3659 RVA: 0x0003FE12 File Offset: 0x0003E012
		public bool IsInterface
		{
			get
			{
				return (this.TypeAttributes & TypeAttributes.ClassSemanticsMask) == TypeAttributes.ClassSemanticsMask;
			}
		}

		/// <summary>Gets or sets a value indicating whether the type declaration is complete or partial.</summary>
		/// <returns>true if the class or structure declaration is a partial representation of the implementation; false if the declaration is a complete implementation of the class or structure. The default is false.</returns>
		// Token: 0x17000317 RID: 791
		// (set) Token: 0x06000E4C RID: 3660 RVA: 0x0003FE21 File Offset: 0x0003E021
		public bool IsPartial
		{
			[CompilerGenerated]
			set
			{
				this.<IsPartial>k__BackingField = value;
			}
		}

		/// <summary>Gets the collection of class members for the represented type.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeTypeMemberCollection" /> object that indicates the class members.</returns>
		// Token: 0x17000318 RID: 792
		// (get) Token: 0x06000E4D RID: 3661 RVA: 0x0003FE2A File Offset: 0x0003E02A
		public CodeTypeMemberCollection Members
		{
			get
			{
				if ((this._populated & 2) == 0)
				{
					this._populated |= 2;
					EventHandler populateMembers = this.PopulateMembers;
					if (populateMembers != null)
					{
						populateMembers(this, EventArgs.Empty);
					}
				}
				return this._members;
			}
		}

		/// <summary>Gets the type parameters for the type declaration.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeTypeParameterCollection" /> that contains the type parameters for the type declaration.</returns>
		// Token: 0x17000319 RID: 793
		// (get) Token: 0x06000E4E RID: 3662 RVA: 0x0003FE64 File Offset: 0x0003E064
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

		// Token: 0x04000A0C RID: 2572
		private readonly CodeTypeReferenceCollection _baseTypes = new CodeTypeReferenceCollection();

		// Token: 0x04000A0D RID: 2573
		private readonly CodeTypeMemberCollection _members = new CodeTypeMemberCollection();

		// Token: 0x04000A0E RID: 2574
		private bool _isEnum;

		// Token: 0x04000A0F RID: 2575
		private bool _isStruct;

		// Token: 0x04000A10 RID: 2576
		private int _populated;

		// Token: 0x04000A11 RID: 2577
		private CodeTypeParameterCollection _typeParameters;

		// Token: 0x04000A12 RID: 2578
		[CompilerGenerated]
		private EventHandler PopulateBaseTypes;

		// Token: 0x04000A13 RID: 2579
		[CompilerGenerated]
		private EventHandler PopulateMembers;
	}
}
