using System;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;

namespace System.Collections.Generic
{
	// Token: 0x02000769 RID: 1897
	[Serializable]
	internal sealed class LongEnumEqualityComparer<T> : EqualityComparer<T>, ISerializable where T : struct
	{
		// Token: 0x06003D4B RID: 15691 RVA: 0x000E9A8C File Offset: 0x000E7C8C
		public override bool Equals(T x, T y)
		{
			long num = JitHelpers.UnsafeEnumCastLong<T>(x);
			long num2 = JitHelpers.UnsafeEnumCastLong<T>(y);
			return num == num2;
		}

		// Token: 0x06003D4C RID: 15692 RVA: 0x000E9AAC File Offset: 0x000E7CAC
		public override int GetHashCode(T obj)
		{
			return JitHelpers.UnsafeEnumCastLong<T>(obj).GetHashCode();
		}

		// Token: 0x06003D4D RID: 15693 RVA: 0x000E9AC7 File Offset: 0x000E7CC7
		public override bool Equals(object obj)
		{
			return obj is LongEnumEqualityComparer<T>;
		}

		// Token: 0x06003D4E RID: 15694 RVA: 0x000E925A File Offset: 0x000E745A
		public override int GetHashCode()
		{
			return base.GetType().Name.GetHashCode();
		}

		// Token: 0x06003D4F RID: 15695 RVA: 0x000E9681 File Offset: 0x000E7881
		public LongEnumEqualityComparer()
		{
		}

		// Token: 0x06003D50 RID: 15696 RVA: 0x000E9681 File Offset: 0x000E7881
		public LongEnumEqualityComparer(SerializationInfo information, StreamingContext context)
		{
		}

		// Token: 0x06003D51 RID: 15697 RVA: 0x000E9AD2 File Offset: 0x000E7CD2
		public void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(ObjectEqualityComparer<T>));
		}
	}
}
