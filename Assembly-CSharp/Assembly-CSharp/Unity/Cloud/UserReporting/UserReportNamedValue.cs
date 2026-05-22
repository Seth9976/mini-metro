using System;

namespace Unity.Cloud.UserReporting
{
	// Token: 0x02000359 RID: 857
	public struct UserReportNamedValue
	{
		// Token: 0x06002383 RID: 9091 RVA: 0x000DF2FD File Offset: 0x000DD4FD
		public UserReportNamedValue(string name, string value)
		{
			this.Name = name;
			this.Value = value;
		}

		// Token: 0x170008FC RID: 2300
		// (get) Token: 0x06002384 RID: 9092 RVA: 0x000DF30D File Offset: 0x000DD50D
		// (set) Token: 0x06002385 RID: 9093 RVA: 0x000DF315 File Offset: 0x000DD515
		public string Name { readonly get; set; }

		// Token: 0x170008FD RID: 2301
		// (get) Token: 0x06002386 RID: 9094 RVA: 0x000DF31E File Offset: 0x000DD51E
		// (set) Token: 0x06002387 RID: 9095 RVA: 0x000DF326 File Offset: 0x000DD526
		public string Value { readonly get; set; }
	}
}
