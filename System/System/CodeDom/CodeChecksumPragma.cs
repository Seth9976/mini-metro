using System;

namespace System.CodeDom
{
	/// <summary>Represents a code checksum pragma code entity.  </summary>
	// Token: 0x02000231 RID: 561
	[Serializable]
	public class CodeChecksumPragma : CodeDirective
	{
		/// <summary>Gets or sets the path to the checksum file.</summary>
		/// <returns>The path to the checksum file.</returns>
		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x06000D83 RID: 3459 RVA: 0x0003F049 File Offset: 0x0003D249
		public string FileName
		{
			get
			{
				return this._fileName ?? string.Empty;
			}
		}

		// Token: 0x040009B0 RID: 2480
		private string _fileName;
	}
}
