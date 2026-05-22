using System;

namespace System
{
	// Token: 0x020001ED RID: 493
	internal struct InputRecord
	{
		// Token: 0x040009B2 RID: 2482
		public short EventType;

		// Token: 0x040009B3 RID: 2483
		public bool KeyDown;

		// Token: 0x040009B4 RID: 2484
		public short RepeatCount;

		// Token: 0x040009B5 RID: 2485
		public short VirtualKeyCode;

		// Token: 0x040009B6 RID: 2486
		public short VirtualScanCode;

		// Token: 0x040009B7 RID: 2487
		public char Character;

		// Token: 0x040009B8 RID: 2488
		public int ControlKeyState;

		// Token: 0x040009B9 RID: 2489
		private int pad1;

		// Token: 0x040009BA RID: 2490
		private bool pad2;
	}
}
