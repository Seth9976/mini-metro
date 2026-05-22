using System;
using System.Collections.Generic;

namespace Unity.Cloud.UserReporting
{
	// Token: 0x02000357 RID: 855
	public struct UserReportMeasure
	{
		// Token: 0x170008F2 RID: 2290
		// (get) Token: 0x0600236F RID: 9071 RVA: 0x000DF1DF File Offset: 0x000DD3DF
		// (set) Token: 0x06002370 RID: 9072 RVA: 0x000DF1E7 File Offset: 0x000DD3E7
		public int EndFrameNumber { readonly get; set; }

		// Token: 0x170008F3 RID: 2291
		// (get) Token: 0x06002371 RID: 9073 RVA: 0x000DF1F0 File Offset: 0x000DD3F0
		// (set) Token: 0x06002372 RID: 9074 RVA: 0x000DF1F8 File Offset: 0x000DD3F8
		public List<UserReportNamedValue> Metadata { readonly get; set; }

		// Token: 0x170008F4 RID: 2292
		// (get) Token: 0x06002373 RID: 9075 RVA: 0x000DF201 File Offset: 0x000DD401
		// (set) Token: 0x06002374 RID: 9076 RVA: 0x000DF209 File Offset: 0x000DD409
		public List<UserReportMetric> Metrics { readonly get; set; }

		// Token: 0x170008F5 RID: 2293
		// (get) Token: 0x06002375 RID: 9077 RVA: 0x000DF212 File Offset: 0x000DD412
		// (set) Token: 0x06002376 RID: 9078 RVA: 0x000DF21A File Offset: 0x000DD41A
		public int StartFrameNumber { readonly get; set; }
	}
}
