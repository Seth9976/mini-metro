using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000165 RID: 357
	[StructLayout(0, Pack = 1)]
	public struct InputAnalogActionData_t
	{
		// Token: 0x04000A3E RID: 2622
		public EInputSourceMode eMode;

		// Token: 0x04000A3F RID: 2623
		public float x;

		// Token: 0x04000A40 RID: 2624
		public float y;

		// Token: 0x04000A41 RID: 2625
		public byte bActive;
	}
}
