using System;

namespace System
{
	/// <summary>Represents a time zone.</summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x02000142 RID: 322
	[Obsolete("System.TimeZone has been deprecated.  Please investigate the use of System.TimeZoneInfo instead.")]
	[Serializable]
	public abstract class TimeZone
	{
		// Token: 0x06000AF4 RID: 2804 RVA: 0x00031BC7 File Offset: 0x0002FDC7
		internal static void ClearCachedData()
		{
			TimeZone.currentTimeZone = null;
		}

		// Token: 0x040004AF RID: 1199
		private static volatile TimeZone currentTimeZone;
	}
}
