using System;

namespace System.CodeDom
{
	/// <summary>Represents a goto statement.</summary>
	// Token: 0x02000244 RID: 580
	[Serializable]
	public class CodeGotoStatement : CodeStatement
	{
		/// <summary>Gets or sets the name of the label at which to continue program execution.</summary>
		/// <returns>A string that indicates the name of the label at which to continue program execution.</returns>
		/// <exception cref="T:System.ArgumentNullException">The label cannot be set because<paramref name=" value" /> is null or an empty string.</exception>
		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x06000DC2 RID: 3522 RVA: 0x0003F3C4 File Offset: 0x0003D5C4
		public string Label
		{
			get
			{
				return this._label;
			}
		}

		// Token: 0x040009CA RID: 2506
		private string _label;
	}
}
