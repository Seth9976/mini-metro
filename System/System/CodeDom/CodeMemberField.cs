using System;

namespace System.CodeDom
{
	/// <summary>Represents a declaration for a field of a type.</summary>
	// Token: 0x0200024A RID: 586
	[Serializable]
	public class CodeMemberField : CodeTypeMember
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeMemberField" /> class.</summary>
		// Token: 0x06000DD4 RID: 3540 RVA: 0x0003F445 File Offset: 0x0003D645
		public CodeMemberField()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeMemberField" /> class using the specified field type and field name.</summary>
		/// <param name="type">The type of the field. </param>
		/// <param name="name">The name of the field. </param>
		// Token: 0x06000DD5 RID: 3541 RVA: 0x0003F4B1 File Offset: 0x0003D6B1
		public CodeMemberField(string type, string name)
		{
			this.Type = new CodeTypeReference(type);
			base.Name = name;
		}

		/// <summary>Gets or sets the type of the field.</summary>
		/// <returns>The type of the field.</returns>
		// Token: 0x170002DF RID: 735
		// (get) Token: 0x06000DD6 RID: 3542 RVA: 0x0003F4CC File Offset: 0x0003D6CC
		// (set) Token: 0x06000DD7 RID: 3543 RVA: 0x0003F4F6 File Offset: 0x0003D6F6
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

		/// <summary>Gets or sets the initialization expression for the field.</summary>
		/// <returns>The initialization expression for the field.</returns>
		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x06000DD8 RID: 3544 RVA: 0x0003F4FF File Offset: 0x0003D6FF
		// (set) Token: 0x06000DD9 RID: 3545 RVA: 0x0003F507 File Offset: 0x0003D707
		public CodeExpression InitExpression { get; set; }

		// Token: 0x040009D6 RID: 2518
		private CodeTypeReference _type;
	}
}
