using System;

namespace System.CodeDom
{
	/// <summary>Represents a namespace import directive that indicates a namespace to use.</summary>
	// Token: 0x02000251 RID: 593
	[Serializable]
	public class CodeNamespaceImport : CodeObject
	{
		/// <summary>Gets or sets the line and file the statement occurs on.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeLinePragma" /> that indicates the context of the statement.</returns>
		// Token: 0x170002F7 RID: 759
		// (get) Token: 0x06000DFB RID: 3579 RVA: 0x0003F8B5 File Offset: 0x0003DAB5
		public CodeLinePragma LinePragma { get; }

		/// <summary>Gets or sets the namespace to import.</summary>
		/// <returns>The name of the namespace to import.</returns>
		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x06000DFC RID: 3580 RVA: 0x0003F8BD File Offset: 0x0003DABD
		public string Namespace
		{
			get
			{
				return this._nameSpace ?? string.Empty;
			}
		}

		// Token: 0x040009F6 RID: 2550
		private string _nameSpace;
	}
}
