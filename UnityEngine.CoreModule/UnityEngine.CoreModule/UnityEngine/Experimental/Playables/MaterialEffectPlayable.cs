using System;
using UnityEngine.Bindings;
using UnityEngine.Playables;
using UnityEngine.Scripting;

namespace UnityEngine.Experimental.Playables
{
	// Token: 0x0200029E RID: 670
	[NativeHeader("Runtime/Shaders/Director/MaterialEffectPlayable.h")]
	[NativeHeader("Runtime/Director/Core/HPlayable.h")]
	[RequiredByNativeCode]
	[NativeHeader("Runtime/Export/Director/MaterialEffectPlayable.bindings.h")]
	[StaticAccessor("MaterialEffectPlayableBindings", StaticAccessorType.DoubleColon)]
	public struct MaterialEffectPlayable : IEquatable<MaterialEffectPlayable>
	{
		// Token: 0x060009BD RID: 2493 RVA: 0x00016EF4 File Offset: 0x000150F4
		public PlayableHandle GetHandle()
		{
			return this.m_Handle;
		}

		// Token: 0x060009BE RID: 2494 RVA: 0x00016F0C File Offset: 0x0001510C
		public bool Equals(MaterialEffectPlayable other)
		{
			return this.GetHandle() == other.GetHandle();
		}

		// Token: 0x040007E4 RID: 2020
		private PlayableHandle m_Handle;
	}
}
