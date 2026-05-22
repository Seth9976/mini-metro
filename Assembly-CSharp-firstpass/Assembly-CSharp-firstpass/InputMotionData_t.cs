using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000167 RID: 359
	[StructLayout(0, Pack = 8)]
	public struct InputMotionData_t
	{
		// Token: 0x04000A44 RID: 2628
		public float rotQuatX;

		// Token: 0x04000A45 RID: 2629
		public float rotQuatY;

		// Token: 0x04000A46 RID: 2630
		public float rotQuatZ;

		// Token: 0x04000A47 RID: 2631
		public float rotQuatW;

		// Token: 0x04000A48 RID: 2632
		public float posAccelX;

		// Token: 0x04000A49 RID: 2633
		public float posAccelY;

		// Token: 0x04000A4A RID: 2634
		public float posAccelZ;

		// Token: 0x04000A4B RID: 2635
		public float rotVelX;

		// Token: 0x04000A4C RID: 2636
		public float rotVelY;

		// Token: 0x04000A4D RID: 2637
		public float rotVelZ;
	}
}
