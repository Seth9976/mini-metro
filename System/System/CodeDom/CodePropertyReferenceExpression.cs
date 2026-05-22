using System;

namespace System.CodeDom
{
	/// <summary>Represents a reference to the value of a property.</summary>
	// Token: 0x02000257 RID: 599
	[Serializable]
	public class CodePropertyReferenceExpression : CodeExpression
	{
		/// <summary>Gets or sets the object that contains the property to reference.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeExpression" /> that indicates the object that contains the property to reference.</returns>
		// Token: 0x17000307 RID: 775
		// (get) Token: 0x06000E28 RID: 3624 RVA: 0x0003FBF9 File Offset: 0x0003DDF9
		public CodeExpression TargetObject { get; }

		/// <summary>Gets or sets the name of the property to reference.</summary>
		/// <returns>The name of the property to reference.</returns>
		// Token: 0x17000308 RID: 776
		// (get) Token: 0x06000E29 RID: 3625 RVA: 0x0003FC01 File Offset: 0x0003DE01
		public string PropertyName
		{
			get
			{
				return this._propertyName ?? string.Empty;
			}
		}

		// Token: 0x04000A00 RID: 2560
		private string _propertyName;
	}
}
