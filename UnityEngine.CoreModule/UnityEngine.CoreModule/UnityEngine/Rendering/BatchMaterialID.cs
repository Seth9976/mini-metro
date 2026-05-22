using System;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.Rendering
{
	// Token: 0x0200025F RID: 607
	[NativeClass("BatchMaterialID")]
	[NativeHeader("Runtime/Camera/BatchRendererGroup.h")]
	[RequiredByNativeCode(Optional = true, GenerateProxy = true)]
	public struct BatchMaterialID : IEquatable<BatchMaterialID>
	{
		// Token: 0x060008E7 RID: 2279 RVA: 0x00014D88 File Offset: 0x00012F88
		public override int GetHashCode()
		{
			return this.value.GetHashCode();
		}

		// Token: 0x060008E8 RID: 2280 RVA: 0x00014DA8 File Offset: 0x00012FA8
		public override bool Equals(object obj)
		{
			bool flag = obj is BatchMaterialID;
			return flag && this.Equals((BatchMaterialID)obj);
		}

		// Token: 0x060008E9 RID: 2281 RVA: 0x00014DD8 File Offset: 0x00012FD8
		public bool Equals(BatchMaterialID other)
		{
			return this.value == other.value;
		}

		// Token: 0x040006A2 RID: 1698
		public static readonly BatchMaterialID Null = new BatchMaterialID
		{
			value = 0U
		};

		// Token: 0x040006A3 RID: 1699
		public uint value;
	}
}
