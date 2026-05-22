using System;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;

namespace System.Collections.Generic
{
	// Token: 0x02000767 RID: 1895
	[Serializable]
	internal sealed class SByteEnumEqualityComparer<T> : EnumEqualityComparer<T>, ISerializable where T : struct
	{
		// Token: 0x06003D45 RID: 15685 RVA: 0x000E9A4C File Offset: 0x000E7C4C
		public SByteEnumEqualityComparer()
		{
		}

		// Token: 0x06003D46 RID: 15686 RVA: 0x000E9A4C File Offset: 0x000E7C4C
		public SByteEnumEqualityComparer(SerializationInfo information, StreamingContext context)
		{
		}

		// Token: 0x06003D47 RID: 15687 RVA: 0x000E9A54 File Offset: 0x000E7C54
		public override int GetHashCode(T obj)
		{
			return ((sbyte)JitHelpers.UnsafeEnumCast<T>(obj)).GetHashCode();
		}
	}
}
