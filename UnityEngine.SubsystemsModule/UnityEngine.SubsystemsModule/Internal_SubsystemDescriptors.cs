using System;
using UnityEngine.Scripting;
using UnityEngine.SubsystemsImplementation;

namespace UnityEngine
{
	// Token: 0x0200000A RID: 10
	internal static class Internal_SubsystemDescriptors
	{
		// Token: 0x0600000C RID: 12 RVA: 0x00002080 File Offset: 0x00000280
		[RequiredByNativeCode]
		internal static void Internal_AddDescriptor(SubsystemDescriptor descriptor)
		{
			SubsystemDescriptorStore.RegisterDeprecatedDescriptor(descriptor);
		}
	}
}
