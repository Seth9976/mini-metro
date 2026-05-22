using System;
using System.Runtime.CompilerServices;

namespace System
{
	// Token: 0x020000F5 RID: 245
	public struct HashCode
	{
		// Token: 0x0600083D RID: 2109 RVA: 0x00027100 File Offset: 0x00025300
		private unsafe static uint GenerateGlobalSeed()
		{
			uint num;
			Interop.GetRandomBytes((byte*)(&num), 4);
			return num;
		}

		// Token: 0x0600083E RID: 2110 RVA: 0x00027118 File Offset: 0x00025318
		public static int Combine<T1, T2, T3, T4>(T1 value1, T2 value2, T3 value3, T4 value4)
		{
			uint num = (uint)((value1 != null) ? value1.GetHashCode() : 0);
			uint num2 = (uint)((value2 != null) ? value2.GetHashCode() : 0);
			uint num3 = (uint)((value3 != null) ? value3.GetHashCode() : 0);
			uint num4 = (uint)((value4 != null) ? value4.GetHashCode() : 0);
			uint num5;
			uint num6;
			uint num7;
			uint num8;
			HashCode.Initialize(out num5, out num6, out num7, out num8);
			num5 = HashCode.Round(num5, num);
			num6 = HashCode.Round(num6, num2);
			num7 = HashCode.Round(num7, num3);
			num8 = HashCode.Round(num8, num4);
			return (int)HashCode.MixFinal(HashCode.MixState(num5, num6, num7, num8) + 16U);
		}

		// Token: 0x0600083F RID: 2111 RVA: 0x000271D3 File Offset: 0x000253D3
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static uint Rol(uint value, int count)
		{
			return (value << count) | (value >> 32 - count);
		}

		// Token: 0x06000840 RID: 2112 RVA: 0x000271E5 File Offset: 0x000253E5
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static void Initialize(out uint v1, out uint v2, out uint v3, out uint v4)
		{
			v1 = HashCode.s_seed + 2654435761U + 2246822519U;
			v2 = HashCode.s_seed + 2246822519U;
			v3 = HashCode.s_seed;
			v4 = HashCode.s_seed - 2654435761U;
		}

		// Token: 0x06000841 RID: 2113 RVA: 0x0002721B File Offset: 0x0002541B
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static uint Round(uint hash, uint input)
		{
			hash += input * 2246822519U;
			hash = HashCode.Rol(hash, 13);
			hash *= 2654435761U;
			return hash;
		}

		// Token: 0x06000842 RID: 2114 RVA: 0x0002723C File Offset: 0x0002543C
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static uint QueueRound(uint hash, uint queuedValue)
		{
			hash += queuedValue * 3266489917U;
			return HashCode.Rol(hash, 17) * 668265263U;
		}

		// Token: 0x06000843 RID: 2115 RVA: 0x00027257 File Offset: 0x00025457
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static uint MixState(uint v1, uint v2, uint v3, uint v4)
		{
			return HashCode.Rol(v1, 1) + HashCode.Rol(v2, 7) + HashCode.Rol(v3, 12) + HashCode.Rol(v4, 18);
		}

		// Token: 0x06000844 RID: 2116 RVA: 0x0002727A File Offset: 0x0002547A
		private static uint MixEmptyState()
		{
			return HashCode.s_seed + 374761393U;
		}

		// Token: 0x06000845 RID: 2117 RVA: 0x00027287 File Offset: 0x00025487
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static uint MixFinal(uint hash)
		{
			hash ^= hash >> 15;
			hash *= 2246822519U;
			hash ^= hash >> 13;
			hash *= 3266489917U;
			hash ^= hash >> 16;
			return hash;
		}

		// Token: 0x06000846 RID: 2118 RVA: 0x000272B4 File Offset: 0x000254B4
		public void Add<T>(T value)
		{
			this.Add((value != null) ? value.GetHashCode() : 0);
		}

		// Token: 0x06000847 RID: 2119 RVA: 0x000272D4 File Offset: 0x000254D4
		private void Add(int value)
		{
			uint length = this._length;
			this._length = length + 1U;
			uint num = length;
			uint num2 = num % 4U;
			if (num2 == 0U)
			{
				this._queue1 = (uint)value;
				return;
			}
			if (num2 == 1U)
			{
				this._queue2 = (uint)value;
				return;
			}
			if (num2 == 2U)
			{
				this._queue3 = (uint)value;
				return;
			}
			if (num == 3U)
			{
				HashCode.Initialize(out this._v1, out this._v2, out this._v3, out this._v4);
			}
			this._v1 = HashCode.Round(this._v1, this._queue1);
			this._v2 = HashCode.Round(this._v2, this._queue2);
			this._v3 = HashCode.Round(this._v3, this._queue3);
			this._v4 = HashCode.Round(this._v4, (uint)value);
		}

		// Token: 0x06000848 RID: 2120 RVA: 0x00027394 File Offset: 0x00025594
		public int ToHashCode()
		{
			uint length = this._length;
			uint num = length % 4U;
			uint num2 = ((length < 4U) ? HashCode.MixEmptyState() : HashCode.MixState(this._v1, this._v2, this._v3, this._v4));
			num2 += length * 4U;
			if (num > 0U)
			{
				num2 = HashCode.QueueRound(num2, this._queue1);
				if (num > 1U)
				{
					num2 = HashCode.QueueRound(num2, this._queue2);
					if (num > 2U)
					{
						num2 = HashCode.QueueRound(num2, this._queue3);
					}
				}
			}
			return (int)HashCode.MixFinal(num2);
		}

		// Token: 0x06000849 RID: 2121 RVA: 0x00027416 File Offset: 0x00025616
		[Obsolete("HashCode is a mutable struct and should not be compared with other HashCodes. Use ToHashCode to retrieve the computed hash code.", true)]
		public override int GetHashCode()
		{
			throw new NotSupportedException("HashCode is a mutable struct and should not be compared with other HashCodes. Use ToHashCode to retrieve the computed hash code.");
		}

		// Token: 0x0600084A RID: 2122 RVA: 0x00027422 File Offset: 0x00025622
		[Obsolete("HashCode is a mutable struct and should not be compared with other HashCodes.", true)]
		public override bool Equals(object obj)
		{
			throw new NotSupportedException("HashCode is a mutable struct and should not be compared with other HashCodes.");
		}

		// Token: 0x0400041F RID: 1055
		private static readonly uint s_seed = HashCode.GenerateGlobalSeed();

		// Token: 0x04000420 RID: 1056
		private uint _v1;

		// Token: 0x04000421 RID: 1057
		private uint _v2;

		// Token: 0x04000422 RID: 1058
		private uint _v3;

		// Token: 0x04000423 RID: 1059
		private uint _v4;

		// Token: 0x04000424 RID: 1060
		private uint _queue1;

		// Token: 0x04000425 RID: 1061
		private uint _queue2;

		// Token: 0x04000426 RID: 1062
		private uint _queue3;

		// Token: 0x04000427 RID: 1063
		private uint _length;
	}
}
