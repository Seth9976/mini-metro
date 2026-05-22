using System;

namespace System.Collections.Generic
{
	// Token: 0x02000765 RID: 1893
	[Serializable]
	internal class ByteEqualityComparer : EqualityComparer<byte>
	{
		// Token: 0x06003D37 RID: 15671 RVA: 0x000E98FE File Offset: 0x000E7AFE
		public override bool Equals(byte x, byte y)
		{
			return x == y;
		}

		// Token: 0x06003D38 RID: 15672 RVA: 0x000E9904 File Offset: 0x000E7B04
		public override int GetHashCode(byte b)
		{
			return b.GetHashCode();
		}

		// Token: 0x06003D39 RID: 15673 RVA: 0x000E9910 File Offset: 0x000E7B10
		internal unsafe override int IndexOf(byte[] array, byte value, int startIndex, int count)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			if (startIndex < 0)
			{
				throw new ArgumentOutOfRangeException("startIndex", Environment.GetResourceString("Index was out of range. Must be non-negative and less than the size of the collection."));
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count", Environment.GetResourceString("Count must be positive and count must refer to a location within the string/array/collection."));
			}
			if (count > array.Length - startIndex)
			{
				throw new ArgumentException(Environment.GetResourceString("Offset and length were out of bounds for the array or count is greater than the number of elements from index to the end of the source collection."));
			}
			if (count == 0)
			{
				return -1;
			}
			byte* ptr;
			if (array == null || array.Length == 0)
			{
				ptr = null;
			}
			else
			{
				ptr = &array[0];
			}
			return Buffer.IndexOfByte(ptr, value, startIndex, count);
		}

		// Token: 0x06003D3A RID: 15674 RVA: 0x000E99A0 File Offset: 0x000E7BA0
		internal override int LastIndexOf(byte[] array, byte value, int startIndex, int count)
		{
			int num = startIndex - count + 1;
			for (int i = startIndex; i >= num; i--)
			{
				if (array[i] == value)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06003D3B RID: 15675 RVA: 0x000E99C9 File Offset: 0x000E7BC9
		public override bool Equals(object obj)
		{
			return obj is ByteEqualityComparer;
		}

		// Token: 0x06003D3C RID: 15676 RVA: 0x000E925A File Offset: 0x000E745A
		public override int GetHashCode()
		{
			return base.GetType().Name.GetHashCode();
		}
	}
}
