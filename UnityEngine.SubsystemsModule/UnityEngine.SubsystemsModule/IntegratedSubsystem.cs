using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000002 RID: 2
	[UsedByNativeCode]
	[NativeHeader("Modules/Subsystems/Subsystem.h")]
	[StructLayout(0)]
	public class IntegratedSubsystem
	{
		// Token: 0x06000001 RID: 1
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal extern void SetHandle(IntegratedSubsystem subsystem);

		// Token: 0x04000001 RID: 1
		internal IntPtr m_Ptr;

		// Token: 0x04000002 RID: 2
		internal ISubsystemDescriptor m_SubsystemDescriptor;
	}
}
