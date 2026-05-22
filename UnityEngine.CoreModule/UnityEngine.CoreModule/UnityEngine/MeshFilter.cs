using System;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x020000AC RID: 172
	[NativeHeader("Runtime/Graphics/Mesh/MeshFilter.h")]
	[RequireComponent(typeof(Transform))]
	public sealed class MeshFilter : Component
	{
		// Token: 0x060002CB RID: 715 RVA: 0x00002D65 File Offset: 0x00000F65
		[RequiredByNativeCode]
		private void DontStripMeshFilter()
		{
		}

		// Token: 0x170000A3 RID: 163
		// (set) Token: 0x060002CC RID: 716
		public extern Mesh sharedMesh
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x060002CD RID: 717
		public extern Mesh mesh
		{
			[NativeName("GetInstantiatedMeshFromScript")]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}
	}
}
