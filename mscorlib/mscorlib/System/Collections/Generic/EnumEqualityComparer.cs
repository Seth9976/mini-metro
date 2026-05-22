using System;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;

namespace System.Collections.Generic
{
	// Token: 0x02000766 RID: 1894
	[Serializable]
	internal class EnumEqualityComparer<T> : EqualityComparer<T>, ISerializable where T : struct
	{
		// Token: 0x06003D3E RID: 15678 RVA: 0x000E99DC File Offset: 0x000E7BDC
		public override bool Equals(T x, T y)
		{
			int num = JitHelpers.UnsafeEnumCast<T>(x);
			int num2 = JitHelpers.UnsafeEnumCast<T>(y);
			return num == num2;
		}

		// Token: 0x06003D3F RID: 15679 RVA: 0x000E99FC File Offset: 0x000E7BFC
		public override int GetHashCode(T obj)
		{
			return JitHelpers.UnsafeEnumCast<T>(obj).GetHashCode();
		}

		// Token: 0x06003D40 RID: 15680 RVA: 0x000E9681 File Offset: 0x000E7881
		public EnumEqualityComparer()
		{
		}

		// Token: 0x06003D41 RID: 15681 RVA: 0x000E9681 File Offset: 0x000E7881
		protected EnumEqualityComparer(SerializationInfo information, StreamingContext context)
		{
		}

		// Token: 0x06003D42 RID: 15682 RVA: 0x000E9A17 File Offset: 0x000E7C17
		public void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (Type.GetTypeCode(Enum.GetUnderlyingType(typeof(T))) != TypeCode.Int32)
			{
				info.SetType(typeof(ObjectEqualityComparer<T>));
			}
		}

		// Token: 0x06003D43 RID: 15683 RVA: 0x000E9A41 File Offset: 0x000E7C41
		public override bool Equals(object obj)
		{
			return obj is EnumEqualityComparer<T>;
		}

		// Token: 0x06003D44 RID: 15684 RVA: 0x000E925A File Offset: 0x000E745A
		public override int GetHashCode()
		{
			return base.GetType().Name.GetHashCode();
		}
	}
}
