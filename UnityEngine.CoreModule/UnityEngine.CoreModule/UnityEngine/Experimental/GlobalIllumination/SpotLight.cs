using System;

namespace UnityEngine.Experimental.GlobalIllumination
{
	// Token: 0x02000294 RID: 660
	public struct SpotLight
	{
		// Token: 0x040007AB RID: 1963
		public int instanceID;

		// Token: 0x040007AC RID: 1964
		public bool shadow;

		// Token: 0x040007AD RID: 1965
		public LightMode mode;

		// Token: 0x040007AE RID: 1966
		public Vector3 position;

		// Token: 0x040007AF RID: 1967
		public Quaternion orientation;

		// Token: 0x040007B0 RID: 1968
		public LinearColor color;

		// Token: 0x040007B1 RID: 1969
		public LinearColor indirectColor;

		// Token: 0x040007B2 RID: 1970
		public float range;

		// Token: 0x040007B3 RID: 1971
		public float sphereRadius;

		// Token: 0x040007B4 RID: 1972
		public float coneAngle;

		// Token: 0x040007B5 RID: 1973
		public float innerConeAngle;

		// Token: 0x040007B6 RID: 1974
		public FalloffType falloff;

		// Token: 0x040007B7 RID: 1975
		public AngularFalloffType angularFalloff;
	}
}
