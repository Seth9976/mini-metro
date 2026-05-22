using System;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;

namespace System.Collections.Generic
{
	// Token: 0x02000768 RID: 1896
	[Serializable]
	internal sealed class ShortEnumEqualityComparer<T> : EnumEqualityComparer<T>, ISerializable where T : struct
	{
		// Token: 0x06003D48 RID: 15688 RVA: 0x000E9A4C File Offset: 0x000E7C4C
		public ShortEnumEqualityComparer()
		{
		}

		// Token: 0x06003D49 RID: 15689 RVA: 0x000E9A4C File Offset: 0x000E7C4C
		public ShortEnumEqualityComparer(SerializationInfo information, StreamingContext context)
		{
		}

		// Token: 0x06003D4A RID: 15690 RVA: 0x000E9A70 File Offset: 0x000E7C70
		public override int GetHashCode(T obj)
		{
			return ((short)JitHelpers.UnsafeEnumCast<T>(obj)).GetHashCode();
		}
	}
}
