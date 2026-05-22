using System;
using System.Collections.Generic;
using Unity.Cloud.Authorization;

namespace Unity.Cloud.UserReporting
{
	// Token: 0x0200035A RID: 858
	public class UserReportPreview
	{
		// Token: 0x06002388 RID: 9096 RVA: 0x000DF32F File Offset: 0x000DD52F
		public UserReportPreview()
		{
			this.Dimensions = new List<UserReportNamedValue>();
		}

		// Token: 0x170008FE RID: 2302
		// (get) Token: 0x06002389 RID: 9097 RVA: 0x000DF342 File Offset: 0x000DD542
		// (set) Token: 0x0600238A RID: 9098 RVA: 0x000DF34A File Offset: 0x000DD54A
		public List<UserReportMetric> AggregateMetrics { get; set; }

		// Token: 0x170008FF RID: 2303
		// (get) Token: 0x0600238B RID: 9099 RVA: 0x000DF353 File Offset: 0x000DD553
		// (set) Token: 0x0600238C RID: 9100 RVA: 0x000DF35B File Offset: 0x000DD55B
		public UserReportAppearanceHint AppearanceHint { get; set; }

		// Token: 0x17000900 RID: 2304
		// (get) Token: 0x0600238D RID: 9101 RVA: 0x000DF364 File Offset: 0x000DD564
		// (set) Token: 0x0600238E RID: 9102 RVA: 0x000DF36C File Offset: 0x000DD56C
		public long ContentLength { get; set; }

		// Token: 0x17000901 RID: 2305
		// (get) Token: 0x0600238F RID: 9103 RVA: 0x000DF375 File Offset: 0x000DD575
		// (set) Token: 0x06002390 RID: 9104 RVA: 0x000DF37D File Offset: 0x000DD57D
		public List<UserReportNamedValue> Dimensions { get; set; }

		// Token: 0x17000902 RID: 2306
		// (get) Token: 0x06002391 RID: 9105 RVA: 0x000DF386 File Offset: 0x000DD586
		// (set) Token: 0x06002392 RID: 9106 RVA: 0x000DF38E File Offset: 0x000DD58E
		public DateTime ExpiresOn { get; set; }

		// Token: 0x17000903 RID: 2307
		// (get) Token: 0x06002393 RID: 9107 RVA: 0x000DF397 File Offset: 0x000DD597
		// (set) Token: 0x06002394 RID: 9108 RVA: 0x000DF39F File Offset: 0x000DD59F
		public string GeoCountry { get; set; }

		// Token: 0x17000904 RID: 2308
		// (get) Token: 0x06002395 RID: 9109 RVA: 0x000DF3A8 File Offset: 0x000DD5A8
		// (set) Token: 0x06002396 RID: 9110 RVA: 0x000DF3B0 File Offset: 0x000DD5B0
		public string Identifier { get; set; }

		// Token: 0x17000905 RID: 2309
		// (get) Token: 0x06002397 RID: 9111 RVA: 0x000DF3B9 File Offset: 0x000DD5B9
		// (set) Token: 0x06002398 RID: 9112 RVA: 0x000DF3C1 File Offset: 0x000DD5C1
		public string IPAddress { get; set; }

		// Token: 0x17000906 RID: 2310
		// (get) Token: 0x06002399 RID: 9113 RVA: 0x000DF3CA File Offset: 0x000DD5CA
		// (set) Token: 0x0600239A RID: 9114 RVA: 0x000DF3D2 File Offset: 0x000DD5D2
		public bool IsHiddenWithoutDimension { get; set; }

		// Token: 0x17000907 RID: 2311
		// (get) Token: 0x0600239B RID: 9115 RVA: 0x000DF3DB File Offset: 0x000DD5DB
		// (set) Token: 0x0600239C RID: 9116 RVA: 0x000DF3E3 File Offset: 0x000DD5E3
		public bool IsSilent { get; set; }

		// Token: 0x17000908 RID: 2312
		// (get) Token: 0x0600239D RID: 9117 RVA: 0x000DF3EC File Offset: 0x000DD5EC
		// (set) Token: 0x0600239E RID: 9118 RVA: 0x000DF3F4 File Offset: 0x000DD5F4
		public bool IsTemporary { get; set; }

		// Token: 0x17000909 RID: 2313
		// (get) Token: 0x0600239F RID: 9119 RVA: 0x000DF3FD File Offset: 0x000DD5FD
		// (set) Token: 0x060023A0 RID: 9120 RVA: 0x000DF405 File Offset: 0x000DD605
		public LicenseLevel LicenseLevel { get; set; }

		// Token: 0x1700090A RID: 2314
		// (get) Token: 0x060023A1 RID: 9121 RVA: 0x000DF40E File Offset: 0x000DD60E
		// (set) Token: 0x060023A2 RID: 9122 RVA: 0x000DF416 File Offset: 0x000DD616
		public string ProjectIdentifier { get; set; }

		// Token: 0x1700090B RID: 2315
		// (get) Token: 0x060023A3 RID: 9123 RVA: 0x000DF41F File Offset: 0x000DD61F
		// (set) Token: 0x060023A4 RID: 9124 RVA: 0x000DF427 File Offset: 0x000DD627
		public DateTime ReceivedOn { get; set; }

		// Token: 0x1700090C RID: 2316
		// (get) Token: 0x060023A5 RID: 9125 RVA: 0x000DF430 File Offset: 0x000DD630
		// (set) Token: 0x060023A6 RID: 9126 RVA: 0x000DF438 File Offset: 0x000DD638
		public string Summary { get; set; }

		// Token: 0x1700090D RID: 2317
		// (get) Token: 0x060023A7 RID: 9127 RVA: 0x000DF441 File Offset: 0x000DD641
		// (set) Token: 0x060023A8 RID: 9128 RVA: 0x000DF449 File Offset: 0x000DD649
		public UserReportScreenshot Thumbnail { get; set; }
	}
}
