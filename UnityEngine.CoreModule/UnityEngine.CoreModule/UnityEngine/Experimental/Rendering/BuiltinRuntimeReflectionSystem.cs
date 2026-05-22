using System;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.Experimental.Rendering
{
	// Token: 0x020002A1 RID: 673
	[NativeHeader("Runtime/Camera/ReflectionProbes.h")]
	internal class BuiltinRuntimeReflectionSystem : IScriptableRuntimeReflectionSystem, IDisposable
	{
		// Token: 0x060009C1 RID: 2497 RVA: 0x00016F6C File Offset: 0x0001516C
		public bool TickRealtimeProbes()
		{
			return BuiltinRuntimeReflectionSystem.BuiltinUpdate();
		}

		// Token: 0x060009C2 RID: 2498 RVA: 0x00016F83 File Offset: 0x00015183
		public void Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x060009C3 RID: 2499 RVA: 0x00002D65 File Offset: 0x00000F65
		private void Dispose(bool disposing)
		{
		}

		// Token: 0x060009C4 RID: 2500
		[StaticAccessor("GetReflectionProbes()", Type = StaticAccessorType.Dot)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern bool BuiltinUpdate();

		// Token: 0x060009C5 RID: 2501 RVA: 0x00016F90 File Offset: 0x00015190
		[RequiredByNativeCode]
		private static BuiltinRuntimeReflectionSystem Internal_BuiltinRuntimeReflectionSystem_New()
		{
			return new BuiltinRuntimeReflectionSystem();
		}
	}
}
