using System;

namespace System.Collections.Generic
{
	// Token: 0x02000762 RID: 1890
	[Serializable]
	internal class GenericEqualityComparer<T> : EqualityComparer<T> where T : IEquatable<T>
	{
		// Token: 0x06003D22 RID: 15650 RVA: 0x000E9554 File Offset: 0x000E7754
		public override bool Equals(T x, T y)
		{
			if (x != null)
			{
				return y != null && x.Equals(y);
			}
			return y == null;
		}

		// Token: 0x06003D23 RID: 15651 RVA: 0x000E9582 File Offset: 0x000E7782
		public override int GetHashCode(T obj)
		{
			if (obj == null)
			{
				return 0;
			}
			return obj.GetHashCode();
		}

		// Token: 0x06003D24 RID: 15652 RVA: 0x000E959C File Offset: 0x000E779C
		internal override int IndexOf(T[] array, T value, int startIndex, int count)
		{
			int num = startIndex + count;
			if (value == null)
			{
				for (int i = startIndex; i < num; i++)
				{
					if (array[i] == null)
					{
						return i;
					}
				}
			}
			else
			{
				for (int j = startIndex; j < num; j++)
				{
					if (array[j] != null && array[j].Equals(value))
					{
						return j;
					}
				}
			}
			return -1;
		}

		// Token: 0x06003D25 RID: 15653 RVA: 0x000E9608 File Offset: 0x000E7808
		internal override int LastIndexOf(T[] array, T value, int startIndex, int count)
		{
			int num = startIndex - count + 1;
			if (value == null)
			{
				for (int i = startIndex; i >= num; i--)
				{
					if (array[i] == null)
					{
						return i;
					}
				}
			}
			else
			{
				for (int j = startIndex; j >= num; j--)
				{
					if (array[j] != null && array[j].Equals(value))
					{
						return j;
					}
				}
			}
			return -1;
		}

		// Token: 0x06003D26 RID: 15654 RVA: 0x000E9676 File Offset: 0x000E7876
		public override bool Equals(object obj)
		{
			return obj is GenericEqualityComparer<T>;
		}

		// Token: 0x06003D27 RID: 15655 RVA: 0x000E925A File Offset: 0x000E745A
		public override int GetHashCode()
		{
			return base.GetType().Name.GetHashCode();
		}
	}
}
