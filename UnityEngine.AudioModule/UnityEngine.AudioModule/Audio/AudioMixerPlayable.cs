using System;
using UnityEngine.Bindings;
using UnityEngine.Playables;
using UnityEngine.Scripting;

namespace UnityEngine.Audio
{
	// Token: 0x0200000E RID: 14
	[RequiredByNativeCode]
	[StaticAccessor("AudioMixerPlayableBindings", StaticAccessorType.DoubleColon)]
	[NativeHeader("Runtime/Director/Core/HPlayable.h")]
	[NativeHeader("Modules/Audio/Public/Director/AudioMixerPlayable.h")]
	[NativeHeader("Modules/Audio/Public/ScriptBindings/AudioMixerPlayable.bindings.h")]
	public struct AudioMixerPlayable : IEquatable<AudioMixerPlayable>
	{
		// Token: 0x06000030 RID: 48 RVA: 0x00002280 File Offset: 0x00000480
		public PlayableHandle GetHandle()
		{
			return this.m_Handle;
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00002298 File Offset: 0x00000498
		public bool Equals(AudioMixerPlayable other)
		{
			return this.GetHandle() == other.GetHandle();
		}

		// Token: 0x04000012 RID: 18
		private PlayableHandle m_Handle;
	}
}
