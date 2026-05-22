using System;
using Unity.Cloud.UserReporting.Plugin.SimpleJson;

namespace Unity.Cloud.UserReporting.Plugin
{
	// Token: 0x02000364 RID: 868
	public static class UnityUserReportParser
	{
		// Token: 0x060023F0 RID: 9200 RVA: 0x000E05BA File Offset: 0x000DE7BA
		public static UserReport ParseUserReport(string json)
		{
			return SimpleJson.DeserializeObject<UserReport>(json);
		}

		// Token: 0x060023F1 RID: 9201 RVA: 0x000E05C2 File Offset: 0x000DE7C2
		public static UserReportList ParseUserReportList(string json)
		{
			return SimpleJson.DeserializeObject<UserReportList>(json);
		}
	}
}
