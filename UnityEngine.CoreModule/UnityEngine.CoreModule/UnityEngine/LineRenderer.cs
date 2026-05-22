using System;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x020000A4 RID: 164
	[NativeHeader("Runtime/Graphics/GraphicsScriptBindings.h")]
	[NativeHeader("Runtime/Graphics/LineRenderer.h")]
	public sealed class LineRenderer : Renderer
	{
		// Token: 0x17000082 RID: 130
		// (set) Token: 0x06000260 RID: 608
		public extern float startWidth
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x17000083 RID: 131
		// (set) Token: 0x06000261 RID: 609
		public extern float endWidth
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x17000084 RID: 132
		// (set) Token: 0x06000262 RID: 610
		public extern bool useWorldSpace
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x17000085 RID: 133
		// (set) Token: 0x06000263 RID: 611 RVA: 0x00006A02 File Offset: 0x00004C02
		public Color startColor
		{
			set
			{
				this.set_startColor_Injected(ref value);
			}
		}

		// Token: 0x17000086 RID: 134
		// (set) Token: 0x06000264 RID: 612 RVA: 0x00006A0C File Offset: 0x00004C0C
		public Color endColor
		{
			set
			{
				this.set_endColor_Injected(ref value);
			}
		}

		// Token: 0x17000087 RID: 135
		// (set) Token: 0x06000265 RID: 613
		[NativeProperty("PositionsCount")]
		public extern int positionCount
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x06000266 RID: 614 RVA: 0x00006A16 File Offset: 0x00004C16
		public void SetPosition(int index, Vector3 position)
		{
			this.SetPosition_Injected(index, ref position);
		}

		// Token: 0x06000268 RID: 616
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void set_startColor_Injected(ref Color value);

		// Token: 0x06000269 RID: 617
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void set_endColor_Injected(ref Color value);

		// Token: 0x0600026A RID: 618
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void SetPosition_Injected(int index, ref Vector3 position);
	}
}
