using System;
using System.Collections.Generic;
using System.Text;

namespace Unity.Cloud.UserReporting
{
	// Token: 0x0200034E RID: 846
	public static class AttachmentExtensions
	{
		// Token: 0x06002331 RID: 9009 RVA: 0x000DE8EF File Offset: 0x000DCAEF
		public static void AddJson(this List<UserReportAttachment> instance, string name, string fileName, string contents)
		{
			if (instance != null)
			{
				instance.Add(new UserReportAttachment(name, fileName, "application/json", Encoding.UTF8.GetBytes(contents)));
			}
		}

		// Token: 0x06002332 RID: 9010 RVA: 0x000DE911 File Offset: 0x000DCB11
		public static void AddText(this List<UserReportAttachment> instance, string name, string fileName, string contents)
		{
			if (instance != null)
			{
				instance.Add(new UserReportAttachment(name, fileName, "text/plain", Encoding.UTF8.GetBytes(contents)));
			}
		}
	}
}
