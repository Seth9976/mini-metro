using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000111 RID: 273
	[RequiredByNativeCode]
	[NativeHeader("Runtime/Mono/Coroutine.h")]
	[StructLayout(0)]
	public sealed class Coroutine : YieldInstruction
	{
		// Token: 0x060005E2 RID: 1506 RVA: 0x0000EB16 File Offset: 0x0000CD16
		private Coroutine()
		{
		}

		// Token: 0x060005E3 RID: 1507 RVA: 0x0000EB20 File Offset: 0x0000CD20
		~Coroutine()
		{
			Coroutine.ReleaseCoroutine(this.m_Ptr);
		}

		// Token: 0x060005E4 RID: 1508
		[FreeFunction("Coroutine::CleanupCoroutineGC", true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void ReleaseCoroutine(IntPtr ptr);

		// Token: 0x040004AE RID: 1198
		internal IntPtr m_Ptr;
	}
}
