using System;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Playables;
using UnityEngine.Scripting;

namespace UnityEngine.Animations
{
	// Token: 0x02000015 RID: 21
	[NativeHeader("Modules/Animation/ScriptBindings/AnimationLayerMixerPlayable.bindings.h")]
	[StaticAccessor("AnimationLayerMixerPlayableBindings", StaticAccessorType.DoubleColon)]
	[NativeHeader("Runtime/Director/Core/HPlayable.h")]
	[RequiredByNativeCode]
	[NativeHeader("Modules/Animation/Director/AnimationLayerMixerPlayable.h")]
	public struct AnimationLayerMixerPlayable : IEquatable<AnimationLayerMixerPlayable>
	{
		// Token: 0x0600001B RID: 27 RVA: 0x0000213C File Offset: 0x0000033C
		internal AnimationLayerMixerPlayable(PlayableHandle handle, bool singleLayerOptimization = true)
		{
			bool flag = handle.IsValid();
			if (flag)
			{
				bool flag2 = !handle.IsPlayableOfType<AnimationLayerMixerPlayable>();
				if (flag2)
				{
					throw new InvalidCastException("Can't set handle: the playable is not an AnimationLayerMixerPlayable.");
				}
				AnimationLayerMixerPlayable.SetSingleLayerOptimizationInternal(ref handle, singleLayerOptimization);
			}
			this.m_Handle = handle;
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00002180 File Offset: 0x00000380
		public PlayableHandle GetHandle()
		{
			return this.m_Handle;
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00002198 File Offset: 0x00000398
		public bool Equals(AnimationLayerMixerPlayable other)
		{
			return this.GetHandle() == other.GetHandle();
		}

		// Token: 0x0600001E RID: 30
		[NativeThrows]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void SetSingleLayerOptimizationInternal(ref PlayableHandle handle, bool value);

		// Token: 0x04000033 RID: 51
		private PlayableHandle m_Handle;

		// Token: 0x04000034 RID: 52
		private static readonly AnimationLayerMixerPlayable m_NullPlayable = new AnimationLayerMixerPlayable(PlayableHandle.Null, true);
	}
}
