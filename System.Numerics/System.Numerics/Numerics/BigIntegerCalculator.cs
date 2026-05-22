using System;

namespace System.Numerics
{
	// Token: 0x02000004 RID: 4
	internal static class BigIntegerCalculator
	{
		// Token: 0x0600001E RID: 30 RVA: 0x00002EC4 File Offset: 0x000010C4
		public static uint[] Add(uint[] left, uint right)
		{
			uint[] array = new uint[left.Length + 1];
			long num = (long)((ulong)left[0] + (ulong)right);
			array[0] = (uint)num;
			long num2 = num >> 32;
			for (int i = 1; i < left.Length; i++)
			{
				num = (long)((ulong)left[i] + (ulong)num2);
				array[i] = (uint)num;
				num2 = num >> 32;
			}
			array[left.Length] = (uint)num2;
			return array;
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00002F18 File Offset: 0x00001118
		public unsafe static uint[] Add(uint[] left, uint[] right)
		{
			uint[] array = new uint[left.Length + 1];
			fixed (uint[] array2 = left)
			{
				uint* ptr;
				if (left == null || array2.Length == 0)
				{
					ptr = null;
				}
				else
				{
					ptr = &array2[0];
				}
				fixed (uint[] array3 = right)
				{
					uint* ptr2;
					if (right == null || array3.Length == 0)
					{
						ptr2 = null;
					}
					else
					{
						ptr2 = &array3[0];
					}
					fixed (uint* ptr3 = &array[0])
					{
						uint* ptr4 = ptr3;
						BigIntegerCalculator.Add(ptr, left.Length, ptr2, right.Length, ptr4, array.Length);
						array2 = null;
						array3 = null;
					}
					return array;
				}
			}
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00002F90 File Offset: 0x00001190
		private unsafe static void Add(uint* left, int leftLength, uint* right, int rightLength, uint* bits, int bitsLength)
		{
			int i = 0;
			long num = 0L;
			while (i < rightLength)
			{
				long num2 = (long)((ulong)left[i] + (ulong)num + (ulong)right[i]);
				bits[i] = (uint)num2;
				num = num2 >> 32;
				i++;
			}
			while (i < leftLength)
			{
				long num3 = (long)((ulong)left[i] + (ulong)num);
				bits[i] = (uint)num3;
				num = num3 >> 32;
				i++;
			}
			bits[i] = (uint)num;
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00003000 File Offset: 0x00001200
		public static uint[] Subtract(uint[] left, uint right)
		{
			uint[] array = new uint[left.Length];
			long num = (long)((ulong)left[0] - (ulong)right);
			array[0] = (uint)num;
			long num2 = num >> 32;
			for (int i = 1; i < left.Length; i++)
			{
				num = (long)((ulong)left[i] + (ulong)num2);
				array[i] = (uint)num;
				num2 = num >> 32;
			}
			return array;
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00003048 File Offset: 0x00001248
		public unsafe static uint[] Subtract(uint[] left, uint[] right)
		{
			uint[] array = new uint[left.Length];
			fixed (uint[] array2 = left)
			{
				uint* ptr;
				if (left == null || array2.Length == 0)
				{
					ptr = null;
				}
				else
				{
					ptr = &array2[0];
				}
				uint[] array4;
				fixed (uint[] array3 = right)
				{
					uint* ptr2;
					if (right == null || array3.Length == 0)
					{
						ptr2 = null;
					}
					else
					{
						ptr2 = &array3[0];
					}
					uint* ptr3;
					if ((array4 = array) == null || array4.Length == 0)
					{
						ptr3 = null;
					}
					else
					{
						ptr3 = &array4[0];
					}
					BigIntegerCalculator.Subtract(ptr, left.Length, ptr2, right.Length, ptr3, array.Length);
					array2 = null;
				}
				array4 = null;
				return array;
			}
		}

		// Token: 0x06000023 RID: 35 RVA: 0x000030CC File Offset: 0x000012CC
		private unsafe static void Subtract(uint* left, int leftLength, uint* right, int rightLength, uint* bits, int bitsLength)
		{
			int i = 0;
			long num = 0L;
			while (i < rightLength)
			{
				long num2 = (long)((ulong)left[i] + (ulong)num - (ulong)right[i]);
				bits[i] = (uint)num2;
				num = num2 >> 32;
				i++;
			}
			while (i < leftLength)
			{
				long num3 = (long)((ulong)left[i] + (ulong)num);
				bits[i] = (uint)num3;
				num = num3 >> 32;
				i++;
			}
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00003130 File Offset: 0x00001330
		public static int Compare(uint[] left, uint[] right)
		{
			if (left.Length < right.Length)
			{
				return -1;
			}
			if (left.Length > right.Length)
			{
				return 1;
			}
			for (int i = left.Length - 1; i >= 0; i--)
			{
				if (left[i] < right[i])
				{
					return -1;
				}
				if (left[i] > right[i])
				{
					return 1;
				}
			}
			return 0;
		}

		// Token: 0x0400000C RID: 12
		private static int ReducerThreshold = 32;

		// Token: 0x0400000D RID: 13
		private static int SquareThreshold = 32;

		// Token: 0x0400000E RID: 14
		private static int AllocationThreshold = 256;

		// Token: 0x0400000F RID: 15
		private static int MultiplyThreshold = 32;
	}
}
