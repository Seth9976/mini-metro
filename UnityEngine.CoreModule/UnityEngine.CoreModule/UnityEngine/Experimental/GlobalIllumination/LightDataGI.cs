using System;
using UnityEngine.Scripting;

namespace UnityEngine.Experimental.GlobalIllumination
{
	// Token: 0x02000298 RID: 664
	[UsedByNativeCode]
	public struct LightDataGI
	{
		// Token: 0x060009A0 RID: 2464 RVA: 0x00016330 File Offset: 0x00014530
		public void Init(ref DirectionalLight light, ref Cookie cookie)
		{
			this.instanceID = light.instanceID;
			this.cookieID = cookie.instanceID;
			this.cookieScale = cookie.scale;
			this.color = light.color;
			this.indirectColor = light.indirectColor;
			this.orientation = light.orientation;
			this.position = light.position;
			this.range = 0f;
			this.coneAngle = cookie.sizes.x;
			this.innerConeAngle = cookie.sizes.y;
			this.shape0 = light.penumbraWidthRadian;
			this.shape1 = 0f;
			this.type = LightType.Directional;
			this.mode = light.mode;
			this.shadow = (light.shadow ? 1 : 0);
			this.falloff = FalloffType.Undefined;
		}

		// Token: 0x060009A1 RID: 2465 RVA: 0x00016404 File Offset: 0x00014604
		public void Init(ref PointLight light, ref Cookie cookie)
		{
			this.instanceID = light.instanceID;
			this.cookieID = cookie.instanceID;
			this.cookieScale = cookie.scale;
			this.color = light.color;
			this.indirectColor = light.indirectColor;
			this.orientation = light.orientation;
			this.position = light.position;
			this.range = light.range;
			this.coneAngle = 0f;
			this.innerConeAngle = 0f;
			this.shape0 = light.sphereRadius;
			this.shape1 = 0f;
			this.type = LightType.Point;
			this.mode = light.mode;
			this.shadow = (light.shadow ? 1 : 0);
			this.falloff = light.falloff;
		}

		// Token: 0x060009A2 RID: 2466 RVA: 0x000164D4 File Offset: 0x000146D4
		public void Init(ref SpotLight light, ref Cookie cookie)
		{
			this.instanceID = light.instanceID;
			this.cookieID = cookie.instanceID;
			this.cookieScale = cookie.scale;
			this.color = light.color;
			this.indirectColor = light.indirectColor;
			this.orientation = light.orientation;
			this.position = light.position;
			this.range = light.range;
			this.coneAngle = light.coneAngle;
			this.innerConeAngle = light.innerConeAngle;
			this.shape0 = light.sphereRadius;
			this.shape1 = (float)light.angularFalloff;
			this.type = LightType.Spot;
			this.mode = light.mode;
			this.shadow = (light.shadow ? 1 : 0);
			this.falloff = light.falloff;
		}

		// Token: 0x060009A3 RID: 2467 RVA: 0x000165A8 File Offset: 0x000147A8
		public void Init(ref RectangleLight light, ref Cookie cookie)
		{
			this.instanceID = light.instanceID;
			this.cookieID = cookie.instanceID;
			this.cookieScale = cookie.scale;
			this.color = light.color;
			this.indirectColor = light.indirectColor;
			this.orientation = light.orientation;
			this.position = light.position;
			this.range = light.range;
			this.coneAngle = 0f;
			this.innerConeAngle = 0f;
			this.shape0 = light.width;
			this.shape1 = light.height;
			this.type = LightType.Rectangle;
			this.mode = light.mode;
			this.shadow = (light.shadow ? 1 : 0);
			this.falloff = light.falloff;
		}

		// Token: 0x060009A4 RID: 2468 RVA: 0x00016678 File Offset: 0x00014878
		public void Init(ref DiscLight light, ref Cookie cookie)
		{
			this.instanceID = light.instanceID;
			this.cookieID = cookie.instanceID;
			this.cookieScale = cookie.scale;
			this.color = light.color;
			this.indirectColor = light.indirectColor;
			this.orientation = light.orientation;
			this.position = light.position;
			this.range = light.range;
			this.coneAngle = 0f;
			this.innerConeAngle = 0f;
			this.shape0 = light.radius;
			this.shape1 = 0f;
			this.type = LightType.Disc;
			this.mode = light.mode;
			this.shadow = (light.shadow ? 1 : 0);
			this.falloff = light.falloff;
		}

		// Token: 0x060009A5 RID: 2469 RVA: 0x00016745 File Offset: 0x00014945
		public void InitNoBake(int lightInstanceID)
		{
			this.instanceID = lightInstanceID;
			this.mode = LightMode.Unknown;
		}

		// Token: 0x040007D0 RID: 2000
		public int instanceID;

		// Token: 0x040007D1 RID: 2001
		public int cookieID;

		// Token: 0x040007D2 RID: 2002
		public float cookieScale;

		// Token: 0x040007D3 RID: 2003
		public LinearColor color;

		// Token: 0x040007D4 RID: 2004
		public LinearColor indirectColor;

		// Token: 0x040007D5 RID: 2005
		public Quaternion orientation;

		// Token: 0x040007D6 RID: 2006
		public Vector3 position;

		// Token: 0x040007D7 RID: 2007
		public float range;

		// Token: 0x040007D8 RID: 2008
		public float coneAngle;

		// Token: 0x040007D9 RID: 2009
		public float innerConeAngle;

		// Token: 0x040007DA RID: 2010
		public float shape0;

		// Token: 0x040007DB RID: 2011
		public float shape1;

		// Token: 0x040007DC RID: 2012
		public LightType type;

		// Token: 0x040007DD RID: 2013
		public LightMode mode;

		// Token: 0x040007DE RID: 2014
		public byte shadow;

		// Token: 0x040007DF RID: 2015
		public FalloffType falloff;
	}
}
