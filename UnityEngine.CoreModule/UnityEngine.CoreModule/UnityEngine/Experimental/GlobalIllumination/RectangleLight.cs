using System;

namespace UnityEngine.Experimental.GlobalIllumination
{
	// Token: 0x02000295 RID: 661
	public struct RectangleLight
	{
		// Token: 0x040007B8 RID: 1976
		public int instanceID;

		// Token: 0x040007B9 RID: 1977
		public bool shadow;

		// Token: 0x040007BA RID: 1978
		public LightMode mode;

		// Token: 0x040007BB RID: 1979
		public Vector3 position;

		// Token: 0x040007BC RID: 1980
		public Quaternion orientation;

		// Token: 0x040007BD RID: 1981
		public LinearColor color;

		// Token: 0x040007BE RID: 1982
		public LinearColor indirectColor;

		// Token: 0x040007BF RID: 1983
		public float range;

		// Token: 0x040007C0 RID: 1984
		public float width;

		// Token: 0x040007C1 RID: 1985
		public float height;

		// Token: 0x040007C2 RID: 1986
		public FalloffType falloff;
	}
}
