using System;

namespace Unity.Cloud.UserReporting
{
	// Token: 0x02000354 RID: 852
	public struct UserReportEvent
	{
		// Token: 0x170008E7 RID: 2279
		// (get) Token: 0x06002358 RID: 9048 RVA: 0x000DF0A4 File Offset: 0x000DD2A4
		// (set) Token: 0x06002359 RID: 9049 RVA: 0x000DF0AC File Offset: 0x000DD2AC
		public SerializableException Exception { readonly get; set; }

		// Token: 0x170008E8 RID: 2280
		// (get) Token: 0x0600235A RID: 9050 RVA: 0x000DF0B5 File Offset: 0x000DD2B5
		// (set) Token: 0x0600235B RID: 9051 RVA: 0x000DF0BD File Offset: 0x000DD2BD
		public int FrameNumber { readonly get; set; }

		// Token: 0x170008E9 RID: 2281
		// (get) Token: 0x0600235C RID: 9052 RVA: 0x000DF0C6 File Offset: 0x000DD2C6
		public string FullMessage
		{
			get
			{
				return string.Format("{0}{1}{2}", this.Message, Environment.NewLine, this.StackTrace);
			}
		}

		// Token: 0x170008EA RID: 2282
		// (get) Token: 0x0600235D RID: 9053 RVA: 0x000DF0E3 File Offset: 0x000DD2E3
		// (set) Token: 0x0600235E RID: 9054 RVA: 0x000DF0EB File Offset: 0x000DD2EB
		public UserReportEventLevel Level { readonly get; set; }

		// Token: 0x170008EB RID: 2283
		// (get) Token: 0x0600235F RID: 9055 RVA: 0x000DF0F4 File Offset: 0x000DD2F4
		// (set) Token: 0x06002360 RID: 9056 RVA: 0x000DF0FC File Offset: 0x000DD2FC
		public string Message { readonly get; set; }

		// Token: 0x170008EC RID: 2284
		// (get) Token: 0x06002361 RID: 9057 RVA: 0x000DF105 File Offset: 0x000DD305
		// (set) Token: 0x06002362 RID: 9058 RVA: 0x000DF10D File Offset: 0x000DD30D
		public string StackTrace { readonly get; set; }

		// Token: 0x170008ED RID: 2285
		// (get) Token: 0x06002363 RID: 9059 RVA: 0x000DF116 File Offset: 0x000DD316
		// (set) Token: 0x06002364 RID: 9060 RVA: 0x000DF11E File Offset: 0x000DD31E
		public DateTime Timestamp { readonly get; set; }
	}
}
