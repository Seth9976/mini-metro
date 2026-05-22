using System;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.XR
{
	// Token: 0x02000017 RID: 23
	[RequiredByNativeCode]
	[NativeHeader("Modules/XR/Subsystems/Meshing/XRMeshBindings.h")]
	public enum MeshGenerationStatus
	{
		// Token: 0x04000060 RID: 96
		Success,
		// Token: 0x04000061 RID: 97
		InvalidMeshId,
		// Token: 0x04000062 RID: 98
		GenerationAlreadyInProgress,
		// Token: 0x04000063 RID: 99
		Canceled,
		// Token: 0x04000064 RID: 100
		UnknownError
	}
}
