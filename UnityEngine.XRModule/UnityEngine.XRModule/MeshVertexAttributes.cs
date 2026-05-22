using System;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.XR
{
	// Token: 0x0200001A RID: 26
	[NativeHeader("Modules/XR/Subsystems/Meshing/XRMeshBindings.h")]
	[UsedByNativeCode]
	[Flags]
	public enum MeshVertexAttributes
	{
		// Token: 0x0400006F RID: 111
		None = 0,
		// Token: 0x04000070 RID: 112
		Normals = 1,
		// Token: 0x04000071 RID: 113
		Tangents = 2,
		// Token: 0x04000072 RID: 114
		UVs = 4,
		// Token: 0x04000073 RID: 115
		Colors = 8
	}
}
