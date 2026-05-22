using System;

namespace System.Reflection.Emit
{
	// Token: 0x0200065F RID: 1631
	internal struct ILExceptionBlock
	{
		// Token: 0x04001A40 RID: 6720
		public const int CATCH = 0;

		// Token: 0x04001A41 RID: 6721
		public const int FILTER = 1;

		// Token: 0x04001A42 RID: 6722
		public const int FINALLY = 2;

		// Token: 0x04001A43 RID: 6723
		public const int FAULT = 4;

		// Token: 0x04001A44 RID: 6724
		public const int FILTER_START = -1;

		// Token: 0x04001A45 RID: 6725
		internal Type extype;

		// Token: 0x04001A46 RID: 6726
		internal int type;

		// Token: 0x04001A47 RID: 6727
		internal int start;

		// Token: 0x04001A48 RID: 6728
		internal int len;

		// Token: 0x04001A49 RID: 6729
		internal int filter_offset;
	}
}
