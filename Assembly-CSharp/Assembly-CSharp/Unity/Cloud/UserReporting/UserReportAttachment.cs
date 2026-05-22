using System;

namespace Unity.Cloud.UserReporting
{
	// Token: 0x02000353 RID: 851
	public struct UserReportAttachment
	{
		// Token: 0x0600234D RID: 9037 RVA: 0x000DF024 File Offset: 0x000DD224
		public UserReportAttachment(string name, string fileName, string contentType, byte[] data)
		{
			this.Name = name;
			this.FileName = fileName;
			this.ContentType = contentType;
			this.DataBase64 = Convert.ToBase64String(data);
			this.DataIdentifier = null;
		}

		// Token: 0x170008E2 RID: 2274
		// (get) Token: 0x0600234E RID: 9038 RVA: 0x000DF04F File Offset: 0x000DD24F
		// (set) Token: 0x0600234F RID: 9039 RVA: 0x000DF057 File Offset: 0x000DD257
		public string ContentType { readonly get; set; }

		// Token: 0x170008E3 RID: 2275
		// (get) Token: 0x06002350 RID: 9040 RVA: 0x000DF060 File Offset: 0x000DD260
		// (set) Token: 0x06002351 RID: 9041 RVA: 0x000DF068 File Offset: 0x000DD268
		public string DataBase64 { readonly get; set; }

		// Token: 0x170008E4 RID: 2276
		// (get) Token: 0x06002352 RID: 9042 RVA: 0x000DF071 File Offset: 0x000DD271
		// (set) Token: 0x06002353 RID: 9043 RVA: 0x000DF079 File Offset: 0x000DD279
		public string DataIdentifier { readonly get; set; }

		// Token: 0x170008E5 RID: 2277
		// (get) Token: 0x06002354 RID: 9044 RVA: 0x000DF082 File Offset: 0x000DD282
		// (set) Token: 0x06002355 RID: 9045 RVA: 0x000DF08A File Offset: 0x000DD28A
		public string FileName { readonly get; set; }

		// Token: 0x170008E6 RID: 2278
		// (get) Token: 0x06002356 RID: 9046 RVA: 0x000DF093 File Offset: 0x000DD293
		// (set) Token: 0x06002357 RID: 9047 RVA: 0x000DF09B File Offset: 0x000DD29B
		public string Name { readonly get; set; }
	}
}
