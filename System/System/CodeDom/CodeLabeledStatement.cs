using System;

namespace System.CodeDom
{
	/// <summary>Represents a labeled statement or a stand-alone label.</summary>
	// Token: 0x02000247 RID: 583
	[Serializable]
	public class CodeLabeledStatement : CodeStatement
	{
		/// <summary>Gets or sets the name of the label.</summary>
		/// <returns>The name of the label.</returns>
		// Token: 0x170002DA RID: 730
		// (get) Token: 0x06000DCC RID: 3532 RVA: 0x0003F42C File Offset: 0x0003D62C
		public string Label
		{
			get
			{
				return this._label ?? string.Empty;
			}
		}

		/// <summary>Gets or sets the optional associated statement.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeStatement" /> that indicates the statement associated with the label.</returns>
		// Token: 0x170002DB RID: 731
		// (get) Token: 0x06000DCD RID: 3533 RVA: 0x0003F43D File Offset: 0x0003D63D
		public CodeStatement Statement { get; }

		// Token: 0x040009D1 RID: 2513
		private string _label;
	}
}
