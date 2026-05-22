using System;

namespace UnityEngine.Experimental.GlobalIllumination
{
	// Token: 0x02000293 RID: 659
	public struct PointLight
	{
		// Token: 0x040007A1 RID: 1953
		public int instanceID;

		// Token: 0x040007A2 RID: 1954
		public bool shadow;

		// Token: 0x040007A3 RID: 1955
		public LightMode mode;

		// Token: 0x040007A4 RID: 1956
		public Vector3 position;

		// Token: 0x040007A5 RID: 1957
		public Quaternion orientation;

		// Token: 0x040007A6 RID: 1958
		public LinearColor color;

		// Token: 0x040007A7 RID: 1959
		public LinearColor indirectColor;

		// Token: 0x040007A8 RID: 1960
		public float range;

		// Token: 0x040007A9 RID: 1961
		public float sphereRadius;

		// Token: 0x040007AA RID: 1962
		public FalloffType falloff;
	}
}
