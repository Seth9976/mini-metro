using System;
using UnityEngine.Bindings;
using UnityEngine.Playables;
using UnityEngine.Scripting;

namespace UnityEngine.Audio
{
	// Token: 0x0200000D RID: 13
	[RequiredByNativeCode]
	[NativeHeader("Modules/Audio/Public/ScriptBindings/AudioClipPlayable.bindings.h")]
	[NativeHeader("Modules/Audio/Public/Director/AudioClipPlayable.h")]
	[NativeHeader("Runtime/Director/Core/HPlayable.h")]
	[StaticAccessor("AudioClipPlayableBindings", StaticAccessorType.DoubleColon)]
	public struct AudioClipPlayable : IEquatable<AudioClipPlayable>
	{
		// Token: 0x0600002E RID: 46 RVA: 0x00002244 File Offset: 0x00000444
		public PlayableHandle GetHandle()
		{
			return this.m_Handle;
		}

		// Token: 0x0600002F RID: 47 RVA: 0x0000225C File Offset: 0x0000045C
		public bool Equals(AudioClipPlayable other)
		{
			return this.GetHandle() == other.GetHandle();
		}

		// Token: 0x04000011 RID: 17
		private PlayableHandle m_Handle;
	}
}
