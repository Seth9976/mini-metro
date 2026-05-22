using System;

namespace System.Reflection.Emit
{
	// Token: 0x0200064C RID: 1612
	internal struct MonoWin32Resource
	{
		// Token: 0x0600311E RID: 12574 RVA: 0x000B731A File Offset: 0x000B551A
		public MonoWin32Resource(int res_type, int res_id, int lang_id, byte[] data)
		{
			this.res_type = res_type;
			this.res_id = res_id;
			this.lang_id = lang_id;
			this.data = data;
		}

		// Token: 0x040019B7 RID: 6583
		public int res_type;

		// Token: 0x040019B8 RID: 6584
		public int res_id;

		// Token: 0x040019B9 RID: 6585
		public int lang_id;

		// Token: 0x040019BA RID: 6586
		public byte[] data;
	}
}
