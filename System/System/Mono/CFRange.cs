using System;

namespace Mono
{
	// Token: 0x0200001C RID: 28
	internal struct CFRange
	{
		// Token: 0x0600003C RID: 60 RVA: 0x00002435 File Offset: 0x00000635
		public CFRange(int loc, int len)
		{
			this.Location = (IntPtr)loc;
			this.Length = (IntPtr)len;
		}

		// Token: 0x040000A7 RID: 167
		public IntPtr Location;

		// Token: 0x040000A8 RID: 168
		public IntPtr Length;
	}
}
