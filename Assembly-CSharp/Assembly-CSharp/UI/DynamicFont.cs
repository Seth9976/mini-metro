using System;

namespace UI
{
	// Token: 0x020003A7 RID: 935
	public struct DynamicFont
	{
		// Token: 0x1700097E RID: 2430
		// (get) Token: 0x0600269E RID: 9886 RVA: 0x000EC652 File Offset: 0x000EA852
		// (set) Token: 0x0600269F RID: 9887 RVA: 0x000EC65A File Offset: 0x000EA85A
		public string Face { readonly get; private set; }

		// Token: 0x1700097F RID: 2431
		// (get) Token: 0x060026A0 RID: 9888 RVA: 0x000EC663 File Offset: 0x000EA863
		// (set) Token: 0x060026A1 RID: 9889 RVA: 0x000EC66B File Offset: 0x000EA86B
		public int Size { readonly get; private set; }

		// Token: 0x17000980 RID: 2432
		// (get) Token: 0x060026A2 RID: 9890 RVA: 0x000EC674 File Offset: 0x000EA874
		// (set) Token: 0x060026A3 RID: 9891 RVA: 0x000EC67C File Offset: 0x000EA87C
		public FTextParams Parameters { readonly get; private set; }

		// Token: 0x060026A4 RID: 9892 RVA: 0x000EC685 File Offset: 0x000EA885
		public DynamicFont(string face, int size, FTextParams parameters = null)
		{
			this.Face = face;
			this.Size = size;
			this.Parameters = parameters;
		}
	}
}
