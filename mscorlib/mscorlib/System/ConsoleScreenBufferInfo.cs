using System;

namespace System
{
	// Token: 0x020001F0 RID: 496
	internal struct ConsoleScreenBufferInfo
	{
		// Token: 0x040009C1 RID: 2497
		public Coord Size;

		// Token: 0x040009C2 RID: 2498
		public Coord CursorPosition;

		// Token: 0x040009C3 RID: 2499
		public short Attribute;

		// Token: 0x040009C4 RID: 2500
		public SmallRect Window;

		// Token: 0x040009C5 RID: 2501
		public Coord MaxWindowSize;
	}
}
