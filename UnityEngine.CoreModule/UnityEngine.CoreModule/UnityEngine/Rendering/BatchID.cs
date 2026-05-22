using System;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.Rendering
{
	// Token: 0x0200025E RID: 606
	[RequiredByNativeCode(Optional = true, GenerateProxy = true)]
	[NativeClass("BatchID")]
	[NativeHeader("Runtime/Camera/BatchRendererGroup.h")]
	public struct BatchID : IEquatable<BatchID>
	{
		// Token: 0x060008E3 RID: 2275 RVA: 0x00014CF4 File Offset: 0x00012EF4
		public override int GetHashCode()
		{
			return this.value.GetHashCode();
		}

		// Token: 0x060008E4 RID: 2276 RVA: 0x00014D14 File Offset: 0x00012F14
		public override bool Equals(object obj)
		{
			bool flag = obj is BatchID;
			return flag && this.Equals((BatchID)obj);
		}

		// Token: 0x060008E5 RID: 2277 RVA: 0x00014D44 File Offset: 0x00012F44
		public bool Equals(BatchID other)
		{
			return this.value == other.value;
		}

		// Token: 0x040006A0 RID: 1696
		public static readonly BatchID Null = new BatchID
		{
			value = 0U
		};

		// Token: 0x040006A1 RID: 1697
		public uint value;
	}
}
