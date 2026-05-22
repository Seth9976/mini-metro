using System;

namespace Unity.Cloud.UserReporting
{
	// Token: 0x0200035B RID: 859
	public struct UserReportScreenshot
	{
		// Token: 0x1700090E RID: 2318
		// (get) Token: 0x060023A9 RID: 9129 RVA: 0x000DF452 File Offset: 0x000DD652
		// (set) Token: 0x060023AA RID: 9130 RVA: 0x000DF45A File Offset: 0x000DD65A
		public string DataBase64 { readonly get; set; }

		// Token: 0x1700090F RID: 2319
		// (get) Token: 0x060023AB RID: 9131 RVA: 0x000DF463 File Offset: 0x000DD663
		// (set) Token: 0x060023AC RID: 9132 RVA: 0x000DF46B File Offset: 0x000DD66B
		public string DataIdentifier { readonly get; set; }

		// Token: 0x17000910 RID: 2320
		// (get) Token: 0x060023AD RID: 9133 RVA: 0x000DF474 File Offset: 0x000DD674
		// (set) Token: 0x060023AE RID: 9134 RVA: 0x000DF47C File Offset: 0x000DD67C
		public int FrameNumber { readonly get; set; }

		// Token: 0x17000911 RID: 2321
		// (get) Token: 0x060023AF RID: 9135 RVA: 0x000DF485 File Offset: 0x000DD685
		public int Height
		{
			get
			{
				return PngHelper.GetPngHeightFromBase64Data(this.DataBase64);
			}
		}

		// Token: 0x17000912 RID: 2322
		// (get) Token: 0x060023B0 RID: 9136 RVA: 0x000DF492 File Offset: 0x000DD692
		public int Width
		{
			get
			{
				return PngHelper.GetPngWidthFromBase64Data(this.DataBase64);
			}
		}
	}
}
