using System;

namespace System.CodeDom
{
	/// <summary>Specifies the name and mode for a code region.</summary>
	// Token: 0x02000259 RID: 601
	[Serializable]
	public class CodeRegionDirective : CodeDirective
	{
		/// <summary>Gets or sets the name of the region.</summary>
		/// <returns>The name of the region.</returns>
		// Token: 0x17000309 RID: 777
		// (get) Token: 0x06000E2C RID: 3628 RVA: 0x0003FC12 File Offset: 0x0003DE12
		public string RegionText
		{
			get
			{
				return this._regionText ?? string.Empty;
			}
		}

		// Token: 0x04000A02 RID: 2562
		private string _regionText;
	}
}
