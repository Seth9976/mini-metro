using System;
using UnityEngine.Bindings;
using UnityEngine.Playables;
using UnityEngine.Scripting;

namespace UnityEngine.Experimental.Playables
{
	// Token: 0x0200029D RID: 669
	[NativeHeader("Runtime/Director/Core/HPlayable.h")]
	[NativeHeader("Runtime/Camera//Director/CameraPlayable.h")]
	[NativeHeader("Runtime/Export/Director/CameraPlayable.bindings.h")]
	[RequiredByNativeCode]
	[StaticAccessor("CameraPlayableBindings", StaticAccessorType.DoubleColon)]
	public struct CameraPlayable : IEquatable<CameraPlayable>
	{
		// Token: 0x060009BB RID: 2491 RVA: 0x00016EB8 File Offset: 0x000150B8
		public PlayableHandle GetHandle()
		{
			return this.m_Handle;
		}

		// Token: 0x060009BC RID: 2492 RVA: 0x00016ED0 File Offset: 0x000150D0
		public bool Equals(CameraPlayable other)
		{
			return this.GetHandle() == other.GetHandle();
		}

		// Token: 0x040007E3 RID: 2019
		private PlayableHandle m_Handle;
	}
}
