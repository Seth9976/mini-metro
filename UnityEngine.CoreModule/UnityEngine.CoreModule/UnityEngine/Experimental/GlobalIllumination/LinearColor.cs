using System;
using UnityEngine.Rendering;

namespace UnityEngine.Experimental.GlobalIllumination
{
	// Token: 0x02000291 RID: 657
	public struct LinearColor
	{
		// Token: 0x170001CE RID: 462
		// (get) Token: 0x06000998 RID: 2456 RVA: 0x0001609C File Offset: 0x0001429C
		// (set) Token: 0x06000999 RID: 2457 RVA: 0x000160B4 File Offset: 0x000142B4
		public float red
		{
			get
			{
				return this.m_red;
			}
			set
			{
				bool flag = value < 0f || value > 1f;
				if (flag)
				{
					throw new ArgumentOutOfRangeException("Red color (" + value.ToString() + ") must be in range [0;1].");
				}
				this.m_red = value;
			}
		}

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x0600099A RID: 2458 RVA: 0x000160FC File Offset: 0x000142FC
		// (set) Token: 0x0600099B RID: 2459 RVA: 0x00016114 File Offset: 0x00014314
		public float green
		{
			get
			{
				return this.m_green;
			}
			set
			{
				bool flag = value < 0f || value > 1f;
				if (flag)
				{
					throw new ArgumentOutOfRangeException("Green color (" + value.ToString() + ") must be in range [0;1].");
				}
				this.m_green = value;
			}
		}

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x0600099C RID: 2460 RVA: 0x0001615C File Offset: 0x0001435C
		// (set) Token: 0x0600099D RID: 2461 RVA: 0x00016174 File Offset: 0x00014374
		public float blue
		{
			get
			{
				return this.m_blue;
			}
			set
			{
				bool flag = value < 0f || value > 1f;
				if (flag)
				{
					throw new ArgumentOutOfRangeException("Blue color (" + value.ToString() + ") must be in range [0;1].");
				}
				this.m_blue = value;
			}
		}

		// Token: 0x0600099E RID: 2462 RVA: 0x000161BC File Offset: 0x000143BC
		public static LinearColor Convert(Color color, float intensity)
		{
			Color color2 = (GraphicsSettings.lightsUseLinearIntensity ? color.linear.RGBMultiplied(intensity) : color.RGBMultiplied(intensity).linear);
			float maxColorComponent = color2.maxColorComponent;
			bool flag = color2.r < 0f || color2.g < 0f || color2.b < 0f;
			if (flag)
			{
				throw new ArgumentOutOfRangeException(string.Concat(new string[]
				{
					"The input color to be converted must not contain negative values (red: ",
					color2.r.ToString(),
					", green: ",
					color2.g.ToString(),
					", blue: ",
					color2.b.ToString(),
					")."
				}));
			}
			bool flag2 = maxColorComponent <= 1E-20f;
			LinearColor linearColor;
			if (flag2)
			{
				linearColor = LinearColor.Black();
			}
			else
			{
				float num = 1f / color2.maxColorComponent;
				LinearColor linearColor2;
				linearColor2.m_red = color2.r * num;
				linearColor2.m_green = color2.g * num;
				linearColor2.m_blue = color2.b * num;
				linearColor2.m_intensity = maxColorComponent;
				linearColor = linearColor2;
			}
			return linearColor;
		}

		// Token: 0x0600099F RID: 2463 RVA: 0x000162F0 File Offset: 0x000144F0
		public static LinearColor Black()
		{
			LinearColor linearColor;
			linearColor.m_red = (linearColor.m_green = (linearColor.m_blue = (linearColor.m_intensity = 0f)));
			return linearColor;
		}

		// Token: 0x04000794 RID: 1940
		private float m_red;

		// Token: 0x04000795 RID: 1941
		private float m_green;

		// Token: 0x04000796 RID: 1942
		private float m_blue;

		// Token: 0x04000797 RID: 1943
		private float m_intensity;
	}
}
