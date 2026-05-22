using System;

namespace System.Collections.Generic
{
	// Token: 0x0200075E RID: 1886
	[Serializable]
	internal class NullableComparer<T> : Comparer<T?> where T : struct, IComparable<T>
	{
		// Token: 0x06003D0F RID: 15631 RVA: 0x000E9274 File Offset: 0x000E7474
		public override int Compare(T? x, T? y)
		{
			if (x != null)
			{
				if (y != null)
				{
					return x.value.CompareTo(y.value);
				}
				return 1;
			}
			else
			{
				if (y != null)
				{
					return -1;
				}
				return 0;
			}
		}

		// Token: 0x06003D10 RID: 15632 RVA: 0x000E92AF File Offset: 0x000E74AF
		public override bool Equals(object obj)
		{
			return obj is NullableComparer<T>;
		}

		// Token: 0x06003D11 RID: 15633 RVA: 0x000E925A File Offset: 0x000E745A
		public override int GetHashCode()
		{
			return base.GetType().Name.GetHashCode();
		}
	}
}
