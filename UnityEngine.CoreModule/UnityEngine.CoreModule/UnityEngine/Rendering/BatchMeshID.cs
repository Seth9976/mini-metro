using System;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.Rendering
{
	// Token: 0x02000260 RID: 608
	[RequiredByNativeCode(Optional = true, GenerateProxy = true)]
	[NativeClass("BatchMeshID")]
	[NativeHeader("Runtime/Camera/BatchRendererGroup.h")]
	public struct BatchMeshID : IEquatable<BatchMeshID>
	{
		// Token: 0x060008EB RID: 2283 RVA: 0x00014E1C File Offset: 0x0001301C
		public override int GetHashCode()
		{
			return this.value.GetHashCode();
		}

		// Token: 0x060008EC RID: 2284 RVA: 0x00014E3C File Offset: 0x0001303C
		public override bool Equals(object obj)
		{
			bool flag = obj is BatchMeshID;
			return flag && this.Equals((BatchMeshID)obj);
		}

		// Token: 0x060008ED RID: 2285 RVA: 0x00014E6C File Offset: 0x0001306C
		public bool Equals(BatchMeshID other)
		{
			return this.value == other.value;
		}

		// Token: 0x040006A4 RID: 1700
		public static readonly BatchMeshID Null = new BatchMeshID
		{
			value = 0U
		};

		// Token: 0x040006A5 RID: 1701
		public uint value;
	}
}
