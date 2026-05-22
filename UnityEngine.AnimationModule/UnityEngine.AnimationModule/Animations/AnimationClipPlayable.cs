using System;
using UnityEngine.Bindings;
using UnityEngine.Playables;
using UnityEngine.Scripting;

namespace UnityEngine.Animations
{
	// Token: 0x02000013 RID: 19
	[RequiredByNativeCode]
	[NativeHeader("Modules/Animation/Director/AnimationClipPlayable.h")]
	[StaticAccessor("AnimationClipPlayableBindings", StaticAccessorType.DoubleColon)]
	[NativeHeader("Modules/Animation/ScriptBindings/AnimationClipPlayable.bindings.h")]
	public struct AnimationClipPlayable : IEquatable<AnimationClipPlayable>
	{
		// Token: 0x06000019 RID: 25 RVA: 0x00002100 File Offset: 0x00000300
		public PlayableHandle GetHandle()
		{
			return this.m_Handle;
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00002118 File Offset: 0x00000318
		public bool Equals(AnimationClipPlayable other)
		{
			return this.GetHandle() == other.GetHandle();
		}

		// Token: 0x04000031 RID: 49
		private PlayableHandle m_Handle;
	}
}
