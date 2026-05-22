using System;

namespace System.CodeDom
{
	/// <summary>Represents a reference to a field.</summary>
	// Token: 0x02000243 RID: 579
	[Serializable]
	public class CodeFieldReferenceExpression : CodeExpression
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeFieldReferenceExpression" /> class.</summary>
		// Token: 0x06000DBB RID: 3515 RVA: 0x0003ECF8 File Offset: 0x0003CEF8
		public CodeFieldReferenceExpression()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeFieldReferenceExpression" /> class using the specified target object and field name.</summary>
		/// <param name="targetObject">A <see cref="T:System.CodeDom.CodeExpression" /> that indicates the object that contains the field. </param>
		/// <param name="fieldName">The name of the field. </param>
		// Token: 0x06000DBC RID: 3516 RVA: 0x0003F383 File Offset: 0x0003D583
		public CodeFieldReferenceExpression(CodeExpression targetObject, string fieldName)
		{
			this.TargetObject = targetObject;
			this.FieldName = fieldName;
		}

		/// <summary>Gets or sets the object that contains the field to reference.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeExpression" /> that indicates the object that contains the field to reference.</returns>
		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x06000DBD RID: 3517 RVA: 0x0003F399 File Offset: 0x0003D599
		// (set) Token: 0x06000DBE RID: 3518 RVA: 0x0003F3A1 File Offset: 0x0003D5A1
		public CodeExpression TargetObject { get; set; }

		/// <summary>Gets or sets the name of the field to reference.</summary>
		/// <returns>A string containing the field name.</returns>
		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x06000DBF RID: 3519 RVA: 0x0003F3AA File Offset: 0x0003D5AA
		// (set) Token: 0x06000DC0 RID: 3520 RVA: 0x0003F3BB File Offset: 0x0003D5BB
		public string FieldName
		{
			get
			{
				return this._fieldName ?? string.Empty;
			}
			set
			{
				this._fieldName = value;
			}
		}

		// Token: 0x040009C8 RID: 2504
		private string _fieldName;
	}
}
