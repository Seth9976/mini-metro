using System;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.XR
{
	// Token: 0x02000016 RID: 22
	[NativeHeader("Modules/XR/Subsystems/Meshing/XRMeshBindings.h")]
	[UsedByNativeCode]
	public struct MeshId : IEquatable<MeshId>
	{
		// Token: 0x06000026 RID: 38 RVA: 0x00002648 File Offset: 0x00000848
		public override string ToString()
		{
			return string.Format("{0}-{1}", this.m_SubId1.ToString("X16"), this.m_SubId2.ToString("X16"));
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00002684 File Offset: 0x00000884
		public override int GetHashCode()
		{
			return this.m_SubId1.GetHashCode() ^ this.m_SubId2.GetHashCode();
		}

		// Token: 0x06000028 RID: 40 RVA: 0x000026B0 File Offset: 0x000008B0
		public override bool Equals(object obj)
		{
			return obj is MeshId && this.Equals((MeshId)obj);
		}

		// Token: 0x06000029 RID: 41 RVA: 0x000026DC File Offset: 0x000008DC
		public bool Equals(MeshId other)
		{
			return this.m_SubId1 == other.m_SubId1 && this.m_SubId2 == other.m_SubId2;
		}

		// Token: 0x0400005C RID: 92
		private static MeshId s_InvalidId = default(MeshId);

		// Token: 0x0400005D RID: 93
		private ulong m_SubId1;

		// Token: 0x0400005E RID: 94
		private ulong m_SubId2;
	}
}
