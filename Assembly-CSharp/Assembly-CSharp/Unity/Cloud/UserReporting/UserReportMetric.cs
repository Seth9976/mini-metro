using System;

namespace Unity.Cloud.UserReporting
{
	// Token: 0x02000358 RID: 856
	public struct UserReportMetric
	{
		// Token: 0x170008F6 RID: 2294
		// (get) Token: 0x06002377 RID: 9079 RVA: 0x000DF223 File Offset: 0x000DD423
		public double Average
		{
			get
			{
				return this.Sum / (double)this.Count;
			}
		}

		// Token: 0x170008F7 RID: 2295
		// (get) Token: 0x06002378 RID: 9080 RVA: 0x000DF233 File Offset: 0x000DD433
		// (set) Token: 0x06002379 RID: 9081 RVA: 0x000DF23B File Offset: 0x000DD43B
		public int Count { readonly get; set; }

		// Token: 0x170008F8 RID: 2296
		// (get) Token: 0x0600237A RID: 9082 RVA: 0x000DF244 File Offset: 0x000DD444
		// (set) Token: 0x0600237B RID: 9083 RVA: 0x000DF24C File Offset: 0x000DD44C
		public double Maximum { readonly get; set; }

		// Token: 0x170008F9 RID: 2297
		// (get) Token: 0x0600237C RID: 9084 RVA: 0x000DF255 File Offset: 0x000DD455
		// (set) Token: 0x0600237D RID: 9085 RVA: 0x000DF25D File Offset: 0x000DD45D
		public double Minimum { readonly get; set; }

		// Token: 0x170008FA RID: 2298
		// (get) Token: 0x0600237E RID: 9086 RVA: 0x000DF266 File Offset: 0x000DD466
		// (set) Token: 0x0600237F RID: 9087 RVA: 0x000DF26E File Offset: 0x000DD46E
		public string Name { readonly get; set; }

		// Token: 0x170008FB RID: 2299
		// (get) Token: 0x06002380 RID: 9088 RVA: 0x000DF277 File Offset: 0x000DD477
		// (set) Token: 0x06002381 RID: 9089 RVA: 0x000DF27F File Offset: 0x000DD47F
		public double Sum { readonly get; set; }

		// Token: 0x06002382 RID: 9090 RVA: 0x000DF288 File Offset: 0x000DD488
		public void Sample(double value)
		{
			if (this.Count == 0)
			{
				this.Minimum = double.MaxValue;
				this.Maximum = double.MinValue;
			}
			int count = this.Count;
			this.Count = count + 1;
			this.Sum += value;
			this.Minimum = Math.Min(this.Minimum, value);
			this.Maximum = Math.Max(this.Maximum, value);
		}
	}
}
