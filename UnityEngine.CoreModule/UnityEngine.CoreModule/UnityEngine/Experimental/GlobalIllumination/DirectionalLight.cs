using System;

namespace UnityEngine.Experimental.GlobalIllumination
{
	// Token: 0x02000292 RID: 658
	public struct DirectionalLight
	{
		// Token: 0x04000798 RID: 1944
		public int instanceID;

		// Token: 0x04000799 RID: 1945
		public bool shadow;

		// Token: 0x0400079A RID: 1946
		public LightMode mode;

		// Token: 0x0400079B RID: 1947
		public Vector3 position;

		// Token: 0x0400079C RID: 1948
		public Quaternion orientation;

		// Token: 0x0400079D RID: 1949
		public LinearColor color;

		// Token: 0x0400079E RID: 1950
		public LinearColor indirectColor;

		// Token: 0x0400079F RID: 1951
		public float penumbraWidthRadian;

		// Token: 0x040007A0 RID: 1952
		[Obsolete("Directional lights support cookies now. In order to position the cookie projection in the world, a position and full orientation are necessary. Use the position and orientation members instead of the direction parameter.", true)]
		public Vector3 direction;
	}
}
