using System;

namespace System.Collections.Generic
{
	// Token: 0x0200074B RID: 1867
	internal class LowLevelDictionary<TKey, TValue>
	{
		// Token: 0x06003C89 RID: 15497 RVA: 0x000E73A1 File Offset: 0x000E55A1
		public LowLevelDictionary()
			: this(17, new LowLevelDictionary<TKey, TValue>.DefaultComparer<TKey>())
		{
		}

		// Token: 0x06003C8A RID: 15498 RVA: 0x000E73B0 File Offset: 0x000E55B0
		public LowLevelDictionary(int capacity, IEqualityComparer<TKey> comparer)
		{
			this._comparer = comparer;
			this.Clear(capacity);
		}

		// Token: 0x17000A13 RID: 2579
		public TValue this[TKey key]
		{
			set
			{
				if (key == null)
				{
					throw new ArgumentNullException("key");
				}
				this._version++;
				LowLevelDictionary<TKey, TValue>.Entry entry = this.Find(key);
				if (entry != null)
				{
					entry._value = value;
					return;
				}
				this.UncheckedAdd(key, value);
			}
		}

		// Token: 0x06003C8C RID: 15500 RVA: 0x000E7412 File Offset: 0x000E5612
		public void Clear(int capacity = 17)
		{
			this._version++;
			this._buckets = new LowLevelDictionary<TKey, TValue>.Entry[capacity];
			this._numEntries = 0;
		}

		// Token: 0x06003C8D RID: 15501 RVA: 0x000E7438 File Offset: 0x000E5638
		public bool Remove(TKey key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			int bucket = this.GetBucket(key, 0);
			LowLevelDictionary<TKey, TValue>.Entry entry = null;
			for (LowLevelDictionary<TKey, TValue>.Entry entry2 = this._buckets[bucket]; entry2 != null; entry2 = entry2._next)
			{
				if (this._comparer.Equals(key, entry2._key))
				{
					if (entry == null)
					{
						this._buckets[bucket] = entry2._next;
					}
					else
					{
						entry._next = entry2._next;
					}
					this._version++;
					this._numEntries--;
					return true;
				}
				entry = entry2;
			}
			return false;
		}

		// Token: 0x06003C8E RID: 15502 RVA: 0x000E74CC File Offset: 0x000E56CC
		private LowLevelDictionary<TKey, TValue>.Entry Find(TKey key)
		{
			int bucket = this.GetBucket(key, 0);
			for (LowLevelDictionary<TKey, TValue>.Entry entry = this._buckets[bucket]; entry != null; entry = entry._next)
			{
				if (this._comparer.Equals(key, entry._key))
				{
					return entry;
				}
			}
			return null;
		}

		// Token: 0x06003C8F RID: 15503 RVA: 0x000E7510 File Offset: 0x000E5710
		private LowLevelDictionary<TKey, TValue>.Entry UncheckedAdd(TKey key, TValue value)
		{
			LowLevelDictionary<TKey, TValue>.Entry entry = new LowLevelDictionary<TKey, TValue>.Entry();
			entry._key = key;
			entry._value = value;
			int bucket = this.GetBucket(key, 0);
			entry._next = this._buckets[bucket];
			this._buckets[bucket] = entry;
			this._numEntries++;
			if (this._numEntries > this._buckets.Length * 2)
			{
				this.ExpandBuckets();
			}
			return entry;
		}

		// Token: 0x06003C90 RID: 15504 RVA: 0x000E7578 File Offset: 0x000E5778
		private void ExpandBuckets()
		{
			try
			{
				int num = this._buckets.Length * 2 + 1;
				LowLevelDictionary<TKey, TValue>.Entry[] array = new LowLevelDictionary<TKey, TValue>.Entry[num];
				for (int i = 0; i < this._buckets.Length; i++)
				{
					LowLevelDictionary<TKey, TValue>.Entry next;
					for (LowLevelDictionary<TKey, TValue>.Entry entry = this._buckets[i]; entry != null; entry = next)
					{
						next = entry._next;
						int bucket = this.GetBucket(entry._key, num);
						entry._next = array[bucket];
						array[bucket] = entry;
					}
				}
				this._buckets = array;
			}
			catch (OutOfMemoryException)
			{
			}
		}

		// Token: 0x06003C91 RID: 15505 RVA: 0x000E75FC File Offset: 0x000E57FC
		private int GetBucket(TKey key, int numBuckets = 0)
		{
			return (this._comparer.GetHashCode(key) & int.MaxValue) % ((numBuckets == 0) ? this._buckets.Length : numBuckets);
		}

		// Token: 0x04002048 RID: 8264
		private LowLevelDictionary<TKey, TValue>.Entry[] _buckets;

		// Token: 0x04002049 RID: 8265
		private int _numEntries;

		// Token: 0x0400204A RID: 8266
		private int _version;

		// Token: 0x0400204B RID: 8267
		private IEqualityComparer<TKey> _comparer;

		// Token: 0x0200074C RID: 1868
		private sealed class Entry
		{
			// Token: 0x0400204C RID: 8268
			public TKey _key;

			// Token: 0x0400204D RID: 8269
			public TValue _value;

			// Token: 0x0400204E RID: 8270
			public LowLevelDictionary<TKey, TValue>.Entry _next;
		}

		// Token: 0x0200074D RID: 1869
		private sealed class DefaultComparer<T> : IEqualityComparer<T>
		{
			// Token: 0x06003C93 RID: 15507 RVA: 0x000E7620 File Offset: 0x000E5820
			public bool Equals(T x, T y)
			{
				if (x == null)
				{
					return y == null;
				}
				IEquatable<T> equatable = x as IEquatable<T>;
				if (equatable != null)
				{
					return equatable.Equals(y);
				}
				return x.Equals(y);
			}

			// Token: 0x06003C94 RID: 15508 RVA: 0x000E7667 File Offset: 0x000E5867
			public int GetHashCode(T obj)
			{
				return obj.GetHashCode();
			}
		}
	}
}
