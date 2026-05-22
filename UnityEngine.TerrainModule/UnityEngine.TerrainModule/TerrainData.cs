using System;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000006 RID: 6
	[UsedByNativeCode]
	[NativeHeader("Modules/Terrain/Public/TerrainDataScriptingInterface.h")]
	[NativeHeader("TerrainScriptingClasses.h")]
	public sealed class TerrainData : Object
	{
		// Token: 0x0600000D RID: 13
		[StaticAccessor("TerrainDataScriptingInterface", StaticAccessorType.DoubleColon)]
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern int GetBoundaryValue(TerrainData.BoundaryValueType type);

		// Token: 0x0600000E RID: 14 RVA: 0x000020E5 File Offset: 0x000002E5
		public TerrainData()
		{
			TerrainData.Internal_Create(this);
		}

		// Token: 0x0600000F RID: 15
		[FreeFunction("TerrainDataScriptingInterface::Create")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void Internal_Create([Writable] TerrainData terrainData);

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000010 RID: 16 RVA: 0x000020F8 File Offset: 0x000002F8
		public Vector3 size
		{
			[NativeName("GetHeightmap().GetSize")]
			get
			{
				Vector3 vector;
				this.get_size_Injected(out vector);
				return vector;
			}
		}

		// Token: 0x06000011 RID: 17
		[RequiredByNativeCode]
		[NativeName("GetSplatDatabase().GetAlphamapResolution")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal extern float GetAlphamapResolutionInternal();

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000012 RID: 18
		internal extern Terrain[] users
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x06000014 RID: 20
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void get_size_Injected(out Vector3 ret);

		// Token: 0x04000003 RID: 3
		internal static readonly int k_MaximumResolution = TerrainData.GetBoundaryValue(TerrainData.BoundaryValueType.MaxHeightmapRes);

		// Token: 0x04000004 RID: 4
		internal static readonly int k_MinimumDetailResolutionPerPatch = TerrainData.GetBoundaryValue(TerrainData.BoundaryValueType.MinDetailResPerPatch);

		// Token: 0x04000005 RID: 5
		internal static readonly int k_MaximumDetailResolutionPerPatch = TerrainData.GetBoundaryValue(TerrainData.BoundaryValueType.MaxDetailResPerPatch);

		// Token: 0x04000006 RID: 6
		internal static readonly int k_MaximumDetailPatchCount = TerrainData.GetBoundaryValue(TerrainData.BoundaryValueType.MaxDetailPatchCount);

		// Token: 0x04000007 RID: 7
		internal static readonly int k_MinimumAlphamapResolution = TerrainData.GetBoundaryValue(TerrainData.BoundaryValueType.MinAlphamapRes);

		// Token: 0x04000008 RID: 8
		internal static readonly int k_MaximumAlphamapResolution = TerrainData.GetBoundaryValue(TerrainData.BoundaryValueType.MaxAlphamapRes);

		// Token: 0x04000009 RID: 9
		internal static readonly int k_MinimumBaseMapResolution = TerrainData.GetBoundaryValue(TerrainData.BoundaryValueType.MinBaseMapRes);

		// Token: 0x0400000A RID: 10
		internal static readonly int k_MaximumBaseMapResolution = TerrainData.GetBoundaryValue(TerrainData.BoundaryValueType.MaxBaseMapRes);

		// Token: 0x02000007 RID: 7
		private enum BoundaryValueType
		{
			// Token: 0x0400000C RID: 12
			MaxHeightmapRes,
			// Token: 0x0400000D RID: 13
			MinDetailResPerPatch,
			// Token: 0x0400000E RID: 14
			MaxDetailResPerPatch,
			// Token: 0x0400000F RID: 15
			MaxDetailPatchCount,
			// Token: 0x04000010 RID: 16
			MaxCoveragePerRes,
			// Token: 0x04000011 RID: 17
			MinAlphamapRes,
			// Token: 0x04000012 RID: 18
			MaxAlphamapRes,
			// Token: 0x04000013 RID: 19
			MinBaseMapRes,
			// Token: 0x04000014 RID: 20
			MaxBaseMapRes
		}
	}
}
