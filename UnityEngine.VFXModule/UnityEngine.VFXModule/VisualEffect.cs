using System;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.VFX
{
	// Token: 0x0200000D RID: 13
	[NativeHeader("Modules/VFX/Public/VisualEffect.h")]
	[RequireComponent(typeof(Transform))]
	[NativeHeader("Modules/VFX/Public/ScriptBindings/VisualEffectBindings.h")]
	public class VisualEffect : Behaviour
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x0600001E RID: 30
		public extern VisualEffectAsset visualEffectAsset
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00002388 File Offset: 0x00000588
		public VFXEventAttribute CreateVFXEventAttribute()
		{
			bool flag = this.visualEffectAsset == null;
			VFXEventAttribute vfxeventAttribute;
			if (flag)
			{
				vfxeventAttribute = null;
			}
			else
			{
				VFXEventAttribute vfxeventAttribute2 = VFXEventAttribute.Internal_InstanciateVFXEventAttribute(this.visualEffectAsset);
				vfxeventAttribute = vfxeventAttribute2;
			}
			return vfxeventAttribute;
		}

		// Token: 0x06000020 RID: 32 RVA: 0x000023BC File Offset: 0x000005BC
		[RequiredByNativeCode]
		private static VFXEventAttribute InvokeGetCachedEventAttributeForOutputEvent_Internal(VisualEffect source)
		{
			bool flag = source.outputEventReceived == null;
			VFXEventAttribute vfxeventAttribute;
			if (flag)
			{
				vfxeventAttribute = null;
			}
			else
			{
				bool flag2 = source.m_cachedEventAttribute == null;
				if (flag2)
				{
					source.m_cachedEventAttribute = source.CreateVFXEventAttribute();
				}
				vfxeventAttribute = source.m_cachedEventAttribute;
			}
			return vfxeventAttribute;
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00002400 File Offset: 0x00000600
		[RequiredByNativeCode]
		private static void InvokeOutputEventReceived_Internal(VisualEffect source, int eventNameId)
		{
			VFXOutputEventArgs vfxoutputEventArgs = new VFXOutputEventArgs(eventNameId, source.m_cachedEventAttribute);
			source.outputEventReceived(vfxoutputEventArgs);
		}

		// Token: 0x0400001B RID: 27
		private VFXEventAttribute m_cachedEventAttribute;

		// Token: 0x0400001C RID: 28
		public Action<VFXOutputEventArgs> outputEventReceived;
	}
}
