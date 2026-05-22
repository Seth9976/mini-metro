using System;

namespace System.Collections.Generic
{
	// Token: 0x02000763 RID: 1891
	[Serializable]
	internal class NullableEqualityComparer<T> : EqualityComparer<T?> where T : struct, IEquatable<T>
	{
		// Token: 0x06003D29 RID: 15657 RVA: 0x000E9689 File Offset: 0x000E7889
		public override bool Equals(T? x, T? y)
		{
			if (x != null)
			{
				return y != null && x.value.Equals(y.value);
			}
			return y == null;
		}

		// Token: 0x06003D2A RID: 15658 RVA: 0x000E96C4 File Offset: 0x000E78C4
		public override int GetHashCode(T? obj)
		{
			return obj.GetHashCode();
		}

		// Token: 0x06003D2B RID: 15659 RVA: 0x000E96D4 File Offset: 0x000E78D4
		internal override int IndexOf(T?[] array, T? value, int startIndex, int count)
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
					if (array[j] != null && array[j].value.Equals(value.value))
					{
						return j;
					}
				}
			}
			return -1;
		}

		// Token: 0x06003D2C RID: 15660 RVA: 0x000E974C File Offset: 0x000E794C
		internal override int LastIndexOf(T?[] array, T? value, int startIndex, int count)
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
					if (array[j] != null && array[j].value.Equals(value.value))
					{
						return j;
					}
				}
			}
			return -1;
		}

		// Token: 0x06003D2D RID: 15661 RVA: 0x000E97C3 File Offset: 0x000E79C3
		public override bool Equals(object obj)
		{
			return obj is NullableEqualityComparer<T>;
		}

		// Token: 0x06003D2E RID: 15662 RVA: 0x000E925A File Offset: 0x000E745A
		public override int GetHashCode()
		{
			return base.GetType().Name.GetHashCode();
		}
	}
}
