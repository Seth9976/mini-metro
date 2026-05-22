using System;
using UnityEngine.Bindings;
using UnityEngine.Playables;
using UnityEngine.Scripting;

namespace UnityEngine.Experimental.Playables
{
	// Token: 0x0200029F RID: 671
	[NativeHeader("Runtime/Director/Core/HPlayable.h")]
	[StaticAccessor("TextureMixerPlayableBindings", StaticAccessorType.DoubleColon)]
	[NativeHeader("Runtime/Export/Director/TextureMixerPlayable.bindings.h")]
	[RequiredByNativeCode]
	[NativeHeader("Runtime/Graphics/Director/TextureMixerPlayable.h")]
	public struct TextureMixerPlayable : IEquatable<TextureMixerPlayable>
	{
		// Token: 0x060009BF RID: 2495 RVA: 0x00016F30 File Offset: 0x00015130
		public PlayableHandle GetHandle()
		{
			return this.m_Handle;
		}

		// Token: 0x060009C0 RID: 2496 RVA: 0x00016F48 File Offset: 0x00015148
		public bool Equals(TextureMixerPlayable other)
		{
			return this.GetHandle() == other.GetHandle();
		}

		// Token: 0x040007E5 RID: 2021
		private PlayableHandle m_Handle;
	}
}
