using System;
using System.Collections.Generic;

namespace Unity.Cloud.UserReporting
{
	// Token: 0x02000356 RID: 854
	public class UserReportList
	{
		// Token: 0x06002365 RID: 9061 RVA: 0x000DF127 File Offset: 0x000DD327
		public UserReportList()
		{
			this.UserReportPreviews = new List<UserReportPreview>();
		}

		// Token: 0x170008EE RID: 2286
		// (get) Token: 0x06002366 RID: 9062 RVA: 0x000DF13A File Offset: 0x000DD33A
		// (set) Token: 0x06002367 RID: 9063 RVA: 0x000DF142 File Offset: 0x000DD342
		public string ContinuationToken { get; set; }

		// Token: 0x170008EF RID: 2287
		// (get) Token: 0x06002368 RID: 9064 RVA: 0x000DF14B File Offset: 0x000DD34B
		// (set) Token: 0x06002369 RID: 9065 RVA: 0x000DF153 File Offset: 0x000DD353
		public string Error { get; set; }

		// Token: 0x170008F0 RID: 2288
		// (get) Token: 0x0600236A RID: 9066 RVA: 0x000DF15C File Offset: 0x000DD35C
		// (set) Token: 0x0600236B RID: 9067 RVA: 0x000DF164 File Offset: 0x000DD364
		public bool HasMore { get; set; }

		// Token: 0x170008F1 RID: 2289
		// (get) Token: 0x0600236C RID: 9068 RVA: 0x000DF16D File Offset: 0x000DD36D
		// (set) Token: 0x0600236D RID: 9069 RVA: 0x000DF175 File Offset: 0x000DD375
		public List<UserReportPreview> UserReportPreviews { get; set; }

		// Token: 0x0600236E RID: 9070 RVA: 0x000DF180 File Offset: 0x000DD380
		public void Complete(int originalLimit, string continuationToken)
		{
			if (this.UserReportPreviews.Count > 0 && this.UserReportPreviews.Count > originalLimit)
			{
				while (this.UserReportPreviews.Count > originalLimit)
				{
					this.UserReportPreviews.RemoveAt(this.UserReportPreviews.Count - 1);
				}
				this.ContinuationToken = continuationToken;
				this.HasMore = true;
			}
		}
	}
}
