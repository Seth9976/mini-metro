using System;
using System.IO;

namespace System.Reflection.Emit
{
	// Token: 0x0200064B RID: 1611
	internal struct MonoResource
	{
		// Token: 0x040019B1 RID: 6577
		public byte[] data;

		// Token: 0x040019B2 RID: 6578
		public string name;

		// Token: 0x040019B3 RID: 6579
		public string filename;

		// Token: 0x040019B4 RID: 6580
		public ResourceAttributes attrs;

		// Token: 0x040019B5 RID: 6581
		public int offset;

		// Token: 0x040019B6 RID: 6582
		public Stream stream;
	}
}
