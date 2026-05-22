using System;
using System.Collections;

namespace System.Configuration
{
	/// <summary>Provides contextual information that the provider can use when persisting settings.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x02000154 RID: 340
	[Serializable]
	public class SettingsContext : Hashtable
	{
		// Token: 0x1700014C RID: 332
		// (get) Token: 0x060006E3 RID: 1763 RVA: 0x0002120B File Offset: 0x0001F40B
		// (set) Token: 0x060006E4 RID: 1764 RVA: 0x00021213 File Offset: 0x0001F413
		internal ApplicationSettingsBase CurrentSettings
		{
			get
			{
				return this.current;
			}
			set
			{
				this.current = value;
			}
		}

		// Token: 0x040005A2 RID: 1442
		[NonSerialized]
		private ApplicationSettingsBase current;
	}
}
