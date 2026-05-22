using System;
using UnityEngine.Bindings;
using UnityEngine.Scripting;
using UnityEngine.Scripting.APIUpdating;

namespace UnityEngine.AI
{
	// Token: 0x02000002 RID: 2
	[StaticAccessor("NavMeshBindings", StaticAccessorType.DoubleColon)]
	[MovedFrom("UnityEngine")]
	[NativeHeader("Modules/AI/NavMeshManager.h")]
	[NativeHeader("Modules/AI/NavMesh/NavMesh.bindings.h")]
	public static class NavMesh
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		[RequiredByNativeCode]
		private static void Internal_CallOnNavMeshPreUpdate()
		{
			bool flag = NavMesh.onPreUpdate != null;
			if (flag)
			{
				NavMesh.onPreUpdate();
			}
		}

		// Token: 0x04000001 RID: 1
		public static NavMesh.OnNavMeshPreUpdate onPreUpdate;

		// Token: 0x02000003 RID: 3
		// (Invoke) Token: 0x06000003 RID: 3
		public delegate void OnNavMeshPreUpdate();
	}
}
