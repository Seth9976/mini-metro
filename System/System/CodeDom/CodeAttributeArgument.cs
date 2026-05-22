using System;

namespace System.CodeDom
{
	/// <summary>Represents an argument used in a metadata attribute declaration.</summary>
	// Token: 0x02000227 RID: 551
	[Serializable]
	public class CodeAttributeArgument
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeAttributeArgument" /> class.</summary>
		// Token: 0x06000D5C RID: 3420 RVA: 0x000027B1 File Offset: 0x000009B1
		public CodeAttributeArgument()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeAttributeArgument" /> class using the specified value.</summary>
		/// <param name="value">A <see cref="T:System.CodeDom.CodeExpression" /> that represents the value of the argument. </param>
		// Token: 0x06000D5D RID: 3421 RVA: 0x0003EE1D File Offset: 0x0003D01D
		public CodeAttributeArgument(CodeExpression value)
		{
			this.Value = value;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeAttributeArgument" /> class using the specified name and value.</summary>
		/// <param name="name">The name of the attribute property the argument applies to. </param>
		/// <param name="value">A <see cref="T:System.CodeDom.CodeExpression" /> that represents the value of the argument. </param>
		// Token: 0x06000D5E RID: 3422 RVA: 0x0003EE2C File Offset: 0x0003D02C
		public CodeAttributeArgument(string name, CodeExpression value)
		{
			this.Name = name;
			this.Value = value;
		}

		/// <summary>Gets or sets the name of the attribute.</summary>
		/// <returns>The name of the attribute property the argument is for.</returns>
		// Token: 0x170002AB RID: 683
		// (get) Token: 0x06000D5F RID: 3423 RVA: 0x0003EE42 File Offset: 0x0003D042
		// (set) Token: 0x06000D60 RID: 3424 RVA: 0x0003EE53 File Offset: 0x0003D053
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

		/// <summary>Gets or sets the value for the attribute argument.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeExpression" /> that indicates the value for the attribute argument.</returns>
		// Token: 0x170002AC RID: 684
		// (get) Token: 0x06000D61 RID: 3425 RVA: 0x0003EE5C File Offset: 0x0003D05C
		// (set) Token: 0x06000D62 RID: 3426 RVA: 0x0003EE64 File Offset: 0x0003D064
		public CodeExpression Value { get; set; }

		// Token: 0x04000991 RID: 2449
		private string _name;
	}
}
