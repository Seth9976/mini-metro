using System;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x020000AB RID: 171
	[NativeHeader("Runtime/Export/Graphics/Light.bindings.h")]
	[NativeHeader("Runtime/Camera/Light.h")]
	[RequireComponent(typeof(Transform))]
	[RequireComponent(typeof(Transform))]
	public sealed class Light : Behaviour
	{
		// Token: 0x17000097 RID: 151
		// (get) Token: 0x060002BD RID: 701
		[NativeProperty("LightType")]
		public extern LightType type
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x060002BE RID: 702
		public extern float spotAngle
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x060002BF RID: 703 RVA: 0x00006EB8 File Offset: 0x000050B8
		public Color color
		{
			get
			{
				Color color;
				this.get_color_Injected(out color);
				return color;
			}
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x060002C0 RID: 704
		public extern float colorTemperature
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x060002C1 RID: 705
		public extern bool useColorTemperature
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x060002C2 RID: 706
		public extern float intensity
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x060002C3 RID: 707
		public extern float bounceIntensity
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x060002C4 RID: 708
		public extern float range
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x060002C5 RID: 709 RVA: 0x00006ED0 File Offset: 0x000050D0
		public LightBakingOutput bakingOutput
		{
			get
			{
				LightBakingOutput lightBakingOutput;
				this.get_bakingOutput_Injected(out lightBakingOutput);
				return lightBakingOutput;
			}
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x060002C6 RID: 710
		public extern LightShadows shadows
		{
			[NativeMethod("GetShadowType")]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x060002C7 RID: 711
		public extern float cookieSize
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x060002C8 RID: 712
		public extern Texture cookie
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x060002C9 RID: 713
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void get_color_Injected(out Color ret);

		// Token: 0x060002CA RID: 714
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void get_bakingOutput_Injected(out LightBakingOutput ret);

		// Token: 0x040001E7 RID: 487
		private int m_BakedIndex;
	}
}
