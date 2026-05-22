using System;
using UnityEngine.Bindings;
using UnityEngine.Playables;
using UnityEngine.Scripting;

namespace UnityEngine.Animations
{
	// Token: 0x0200001A RID: 26
	[NativeHeader("Modules/Animation/ScriptBindings/AnimationPosePlayable.bindings.h")]
	[NativeHeader("Modules/Animation/Director/AnimationPosePlayable.h")]
	[StaticAccessor("AnimationPosePlayableBindings", StaticAccessorType.DoubleColon)]
	[NativeHeader("Runtime/Director/Core/HPlayable.h")]
	[RequiredByNativeCode]
	internal struct AnimationPosePlayable : IEquatable<AnimationPosePlayable>
	{
		// Token: 0x0600002C RID: 44 RVA: 0x00002378 File Offset: 0x00000578
		internal AnimationPosePlayable(PlayableHandle handle)
		{
			bool flag = handle.IsValid();
			if (flag)
			{
				bool flag2 = !handle.IsPlayableOfType<AnimationPosePlayable>();
				if (flag2)
				{
					throw new InvalidCastException("Can't set handle: the playable is not an AnimationPosePlayable.");
				}
			}
			this.m_Handle = handle;
		}

		// Token: 0x0600002D RID: 45 RVA: 0x000023B4 File Offset: 0x000005B4
		public PlayableHandle GetHandle()
		{
			return this.m_Handle;
		}

		// Token: 0x0600002E RID: 46 RVA: 0x000023CC File Offset: 0x000005CC
		public bool Equals(AnimationPosePlayable other)
		{
			return this.Equals(other.GetHandle());
		}

		// Token: 0x0400003C RID: 60
		private PlayableHandle m_Handle;

		// Token: 0x0400003D RID: 61
		private static readonly AnimationPosePlayable m_NullPlayable = new AnimationPosePlayable(PlayableHandle.Null);
	}
}
