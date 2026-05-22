using System;

namespace UnityEngine.Experimental.GlobalIllumination
{
	// Token: 0x02000296 RID: 662
	public struct DiscLight
	{
		// Token: 0x040007C3 RID: 1987
		public int instanceID;

		// Token: 0x040007C4 RID: 1988
		public bool shadow;

		// Token: 0x040007C5 RID: 1989
		public LightMode mode;

		// Token: 0x040007C6 RID: 1990
		public Vector3 position;

		// Token: 0x040007C7 RID: 1991
		public Quaternion orientation;

		// Token: 0x040007C8 RID: 1992
		public LinearColor color;

		// Token: 0x040007C9 RID: 1993
		public LinearColor indirectColor;

		// Token: 0x040007CA RID: 1994
		public float range;

		// Token: 0x040007CB RID: 1995
		public float radius;

		// Token: 0x040007CC RID: 1996
		public FalloffType falloff;
	}
}
