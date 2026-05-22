using System;
using System.Collections.Generic;

namespace System.Linq
{
	// Token: 0x02000027 RID: 39
	internal sealed class Set<TElement>
	{
		// Token: 0x0600012C RID: 300 RVA: 0x000073FB File Offset: 0x000055FB
		public Set(IEqualityComparer<TElement> comparer)
		{
			this._comparer = comparer ?? EqualityComparer<TElement>.Default;
			this._buckets = new int[7];
			this._slots = new Set<TElement>.Slot[7];
		}

		// Token: 0x0600012D RID: 301 RVA: 0x0000742C File Offset: 0x0000562C
		public bool Add(TElement value)
		{
			int num = this.InternalGetHashCode(value);
			for (int i = this._buckets[num % this._buckets.Length] - 1; i >= 0; i = this._slots[i]._next)
			{
				if (this._slots[i]._hashCode == num && this._comparer.Equals(this._slots[i]._value, value))
				{
					return false;
				}
			}
			if (this._count == this._slots.Length)
			{
				this.Resize();
			}
			int count = this._count;
			this._count++;
			int num2 = num % this._buckets.Length;
			this._slots[count]._hashCode = num;
			this._slots[count]._value = value;
			this._slots[count]._next = this._buckets[num2] - 1;
			this._buckets[num2] = count + 1;
			return true;
		}

		// Token: 0x0600012E RID: 302 RVA: 0x00007524 File Offset: 0x00005724
		private void Resize()
		{
			int num = checked(this._count * 2 + 1);
			int[] array = new int[num];
			Set<TElement>.Slot[] array2 = new Set<TElement>.Slot[num];
			Array.Copy(this._slots, 0, array2, 0, this._count);
			for (int i = 0; i < this._count; i++)
			{
				int num2 = array2[i]._hashCode % num;
				array2[i]._next = array[num2] - 1;
				array[num2] = i + 1;
			}
			this._buckets = array;
			this._slots = array2;
		}

		// Token: 0x0600012F RID: 303 RVA: 0x000075A8 File Offset: 0x000057A8
		public TElement[] ToArray()
		{
			TElement[] array = new TElement[this._count];
			for (int num = 0; num != array.Length; num++)
			{
				array[num] = this._slots[num]._value;
			}
			return array;
		}

		// Token: 0x06000130 RID: 304 RVA: 0x000075E8 File Offset: 0x000057E8
		public List<TElement> ToList()
		{
			int count = this._count;
			List<TElement> list = new List<TElement>(count);
			for (int num = 0; num != count; num++)
			{
				list.Add(this._slots[num]._value);
			}
			return list;
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000131 RID: 305 RVA: 0x00007627 File Offset: 0x00005827
		public int Count
		{
			get
			{
				return this._count;
			}
		}

		// Token: 0x06000132 RID: 306 RVA: 0x00007630 File Offset: 0x00005830
		public void UnionWith(IEnumerable<TElement> other)
		{
			foreach (TElement telement in other)
			{
				this.Add(telement);
			}
		}

		// Token: 0x06000133 RID: 307 RVA: 0x0000767C File Offset: 0x0000587C
		private int InternalGetHashCode(TElement value)
		{
			if (value != null)
			{
				return this._comparer.GetHashCode(value) & int.MaxValue;
			}
			return 0;
		}

		// Token: 0x04000059 RID: 89
		private readonly IEqualityComparer<TElement> _comparer;

		// Token: 0x0400005A RID: 90
		private int[] _buckets;

		// Token: 0x0400005B RID: 91
		private Set<TElement>.Slot[] _slots;

		// Token: 0x0400005C RID: 92
		private int _count;

		// Token: 0x02000028 RID: 40
		private struct Slot
		{
			// Token: 0x0400005D RID: 93
			internal int _hashCode;

			// Token: 0x0400005E RID: 94
			internal int _next;

			// Token: 0x0400005F RID: 95
			internal TElement _value;
		}
	}
}
