using System;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Rendering;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x020000A6 RID: 166
	[NativeHeader("Runtime/Graphics/GraphicsScriptBindings.h")]
	[NativeHeader("Runtime/Graphics/Renderer.h")]
	[UsedByNativeCode]
	[RequireComponent(typeof(Transform))]
	public class Renderer : Component
	{
		// Token: 0x06000277 RID: 631
		[FreeFunction(Name = "RendererScripting::GetMaterial", HasExplicitThis = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern Material GetMaterial();

		// Token: 0x06000278 RID: 632
		[FreeFunction(Name = "RendererScripting::GetSharedMaterial", HasExplicitThis = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern Material GetSharedMaterial();

		// Token: 0x06000279 RID: 633
		[FreeFunction(Name = "RendererScripting::SetMaterial", HasExplicitThis = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void SetMaterial(Material m);

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x0600027A RID: 634
		// (set) Token: 0x0600027B RID: 635
		public extern bool enabled
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x17000089 RID: 137
		// (set) Token: 0x0600027C RID: 636
		public extern ShadowCastingMode shadowCastingMode
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x1700008A RID: 138
		// (set) Token: 0x0600027D RID: 637
		public extern bool receiveShadows
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x0600027E RID: 638
		public extern int sortingLayerID
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x0600027F RID: 639
		public extern int sortingOrder
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x06000280 RID: 640
		internal extern int sortingGroupID
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x06000281 RID: 641
		internal extern int sortingGroupOrder
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x06000282 RID: 642 RVA: 0x00006B34 File Offset: 0x00004D34
		// (set) Token: 0x06000283 RID: 643 RVA: 0x00006B4C File Offset: 0x00004D4C
		public Material material
		{
			get
			{
				return this.GetMaterial();
			}
			set
			{
				this.SetMaterial(value);
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x06000284 RID: 644 RVA: 0x00006B58 File Offset: 0x00004D58
		public Material sharedMaterial
		{
			get
			{
				return this.GetSharedMaterial();
			}
		}
	}
}
