using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Unity;

namespace System.Text.RegularExpressions
{
	/// <summary>Represents the set of captures made by a single capturing group. </summary>
	// Token: 0x02000170 RID: 368
	[DebuggerTypeProxy(typeof(CollectionDebuggerProxy<Capture>))]
	[DebuggerDisplay("Count = {Count}")]
	public class CaptureCollection : IList<Capture>, ICollection<Capture>, IEnumerable<Capture>, IEnumerable, IReadOnlyList<Capture>, IReadOnlyCollection<Capture>, IList, ICollection
	{
		/// <summary>Gets a value that indicates whether the collection is read only.</summary>
		/// <returns>true in all cases.</returns>
		// Token: 0x17000177 RID: 375
		// (get) Token: 0x0600076B RID: 1899 RVA: 0x00003C98 File Offset: 0x00001E98
		public bool IsReadOnly
		{
			get
			{
				return true;
			}
		}

		/// <summary>Gets the number of substrings captured by the group.</summary>
		/// <returns>The number of items in the <see cref="T:System.Text.RegularExpressions.CaptureCollection" />.</returns>
		// Token: 0x17000178 RID: 376
		// (get) Token: 0x0600076C RID: 1900 RVA: 0x00021D73 File Offset: 0x0001FF73
		public int Count
		{
			get
			{
				return this._capcount;
			}
		}

		/// <summary>Gets an individual member of the collection.</summary>
		/// <returns>The captured substring at position <paramref name="i" /> in the collection.</returns>
		/// <param name="i">Index into the capture collection. </param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="i" /> is less than 0 or greater than <see cref="P:System.Text.RegularExpressions.CaptureCollection.Count" />. </exception>
		// Token: 0x17000179 RID: 377
		public Capture this[int i]
		{
			get
			{
				return this.GetCapture(i);
			}
		}

		/// <summary>Provides an enumerator that iterates through the collection.</summary>
		/// <returns>An object that contains all <see cref="T:System.Text.RegularExpressions.Capture" /> objects within the <see cref="T:System.Text.RegularExpressions.CaptureCollection" />.</returns>
		// Token: 0x0600076E RID: 1902 RVA: 0x00021D84 File Offset: 0x0001FF84
		public IEnumerator GetEnumerator()
		{
			return new CaptureCollection.Enumerator(this);
		}

		// Token: 0x0600076F RID: 1903 RVA: 0x00021D84 File Offset: 0x0001FF84
		IEnumerator<Capture> IEnumerable<Capture>.GetEnumerator()
		{
			return new CaptureCollection.Enumerator(this);
		}

		// Token: 0x06000770 RID: 1904 RVA: 0x00021D8C File Offset: 0x0001FF8C
		private Capture GetCapture(int i)
		{
			if (i == this._capcount - 1 && i >= 0)
			{
				return this._group;
			}
			if (i >= this._capcount || i < 0)
			{
				throw new ArgumentOutOfRangeException("i");
			}
			if (this._captures == null)
			{
				this.ForceInitialized();
			}
			return this._captures[i];
		}

		// Token: 0x06000771 RID: 1905 RVA: 0x00021DE0 File Offset: 0x0001FFE0
		internal void ForceInitialized()
		{
			this._captures = new Capture[this._capcount];
			for (int i = 0; i < this._capcount - 1; i++)
			{
				this._captures[i] = new Capture(this._group.Text, this._group._caps[i * 2], this._group._caps[i * 2 + 1]);
			}
		}

		/// <summary>Gets a value that indicates whether access to the collection is synchronized (thread-safe).</summary>
		/// <returns>false in all cases.</returns>
		// Token: 0x1700017A RID: 378
		// (get) Token: 0x06000772 RID: 1906 RVA: 0x0000297A File Offset: 0x00000B7A
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets an object that can be used to synchronize access to the collection.</summary>
		/// <returns>An object that can be used to synchronize access to the collection.</returns>
		// Token: 0x1700017B RID: 379
		// (get) Token: 0x06000773 RID: 1907 RVA: 0x00021E49 File Offset: 0x00020049
		public object SyncRoot
		{
			get
			{
				return this._group;
			}
		}

		/// <summary>Copies all the elements of the collection to the given array beginning at the given index.</summary>
		/// <param name="array">The array the collection is to be copied into. </param>
		/// <param name="arrayIndex">The position in the destination array where copying is to begin. </param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array " />is null.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="arrayIndex" /> is outside the bounds of <paramref name="array" />. -or-<paramref name="arrayIndex" /> plus <see cref="P:System.Text.RegularExpressions.CaptureCollection.Count" /> is outside the bounds of <paramref name="array" />. </exception>
		// Token: 0x06000774 RID: 1908 RVA: 0x00021E54 File Offset: 0x00020054
		public void CopyTo(Array array, int arrayIndex)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			int num = arrayIndex;
			for (int i = 0; i < this.Count; i++)
			{
				array.SetValue(this[i], num);
				num++;
			}
		}

		// Token: 0x06000775 RID: 1909 RVA: 0x00021E94 File Offset: 0x00020094
		public void CopyTo(Capture[] array, int arrayIndex)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			if (arrayIndex < 0 || arrayIndex > array.Length)
			{
				throw new ArgumentOutOfRangeException("arrayIndex");
			}
			if (array.Length - arrayIndex < this.Count)
			{
				throw new ArgumentException("Destination array is not long enough to copy all the items in the collection. Check array index and length.");
			}
			int num = arrayIndex;
			for (int i = 0; i < this.Count; i++)
			{
				array[num] = this[i];
				num++;
			}
		}

		// Token: 0x06000776 RID: 1910 RVA: 0x00021F00 File Offset: 0x00020100
		int IList<Capture>.IndexOf(Capture item)
		{
			for (int i = 0; i < this.Count; i++)
			{
				if (EqualityComparer<Capture>.Default.Equals(this[i], item))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06000777 RID: 1911 RVA: 0x00021F35 File Offset: 0x00020135
		void IList<Capture>.Insert(int index, Capture item)
		{
			throw new NotSupportedException("Collection is read-only.");
		}

		// Token: 0x06000778 RID: 1912 RVA: 0x00021F35 File Offset: 0x00020135
		void IList<Capture>.RemoveAt(int index)
		{
			throw new NotSupportedException("Collection is read-only.");
		}

		// Token: 0x1700017C RID: 380
		Capture IList<Capture>.this[int index]
		{
			get
			{
				return this[index];
			}
			set
			{
				throw new NotSupportedException("Collection is read-only.");
			}
		}

		// Token: 0x0600077B RID: 1915 RVA: 0x00021F35 File Offset: 0x00020135
		void ICollection<Capture>.Add(Capture item)
		{
			throw new NotSupportedException("Collection is read-only.");
		}

		// Token: 0x0600077C RID: 1916 RVA: 0x00021F35 File Offset: 0x00020135
		void ICollection<Capture>.Clear()
		{
			throw new NotSupportedException("Collection is read-only.");
		}

		// Token: 0x0600077D RID: 1917 RVA: 0x00021F4A File Offset: 0x0002014A
		bool ICollection<Capture>.Contains(Capture item)
		{
			return ((IList<Capture>)this).IndexOf(item) >= 0;
		}

		// Token: 0x0600077E RID: 1918 RVA: 0x00021F35 File Offset: 0x00020135
		bool ICollection<Capture>.Remove(Capture item)
		{
			throw new NotSupportedException("Collection is read-only.");
		}

		// Token: 0x0600077F RID: 1919 RVA: 0x00021F35 File Offset: 0x00020135
		int IList.Add(object value)
		{
			throw new NotSupportedException("Collection is read-only.");
		}

		// Token: 0x06000780 RID: 1920 RVA: 0x00021F35 File Offset: 0x00020135
		void IList.Clear()
		{
			throw new NotSupportedException("Collection is read-only.");
		}

		// Token: 0x06000781 RID: 1921 RVA: 0x00021F59 File Offset: 0x00020159
		bool IList.Contains(object value)
		{
			return value is Capture && ((ICollection<Capture>)this).Contains((Capture)value);
		}

		// Token: 0x06000782 RID: 1922 RVA: 0x00021F71 File Offset: 0x00020171
		int IList.IndexOf(object value)
		{
			if (!(value is Capture))
			{
				return -1;
			}
			return ((IList<Capture>)this).IndexOf((Capture)value);
		}

		// Token: 0x06000783 RID: 1923 RVA: 0x00021F35 File Offset: 0x00020135
		void IList.Insert(int index, object value)
		{
			throw new NotSupportedException("Collection is read-only.");
		}

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x06000784 RID: 1924 RVA: 0x00003C98 File Offset: 0x00001E98
		bool IList.IsFixedSize
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000785 RID: 1925 RVA: 0x00021F35 File Offset: 0x00020135
		void IList.Remove(object value)
		{
			throw new NotSupportedException("Collection is read-only.");
		}

		// Token: 0x06000786 RID: 1926 RVA: 0x00021F35 File Offset: 0x00020135
		void IList.RemoveAt(int index)
		{
			throw new NotSupportedException("Collection is read-only.");
		}

		// Token: 0x1700017E RID: 382
		object IList.this[int index]
		{
			get
			{
				return this[index];
			}
			set
			{
				throw new NotSupportedException("Collection is read-only.");
			}
		}

		// Token: 0x06000789 RID: 1929 RVA: 0x00021D6C File Offset: 0x0001FF6C
		internal CaptureCollection()
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x040005D0 RID: 1488
		private readonly Group _group;

		// Token: 0x040005D1 RID: 1489
		private readonly int _capcount;

		// Token: 0x040005D2 RID: 1490
		private Capture[] _captures;

		// Token: 0x02000171 RID: 369
		[Serializable]
		private sealed class Enumerator : IEnumerator<Capture>, IDisposable, IEnumerator
		{
			// Token: 0x0600078A RID: 1930 RVA: 0x00021F89 File Offset: 0x00020189
			internal Enumerator(CaptureCollection collection)
			{
				this._collection = collection;
				this._index = -1;
			}

			// Token: 0x0600078B RID: 1931 RVA: 0x00021FA0 File Offset: 0x000201A0
			public bool MoveNext()
			{
				int count = this._collection.Count;
				if (this._index >= count)
				{
					return false;
				}
				this._index++;
				return this._index < count;
			}

			// Token: 0x1700017F RID: 383
			// (get) Token: 0x0600078C RID: 1932 RVA: 0x00021FDB File Offset: 0x000201DB
			public Capture Current
			{
				get
				{
					if (this._index < 0 || this._index >= this._collection.Count)
					{
						throw new InvalidOperationException("Enumeration has either not started or has already finished.");
					}
					return this._collection[this._index];
				}
			}

			// Token: 0x17000180 RID: 384
			// (get) Token: 0x0600078D RID: 1933 RVA: 0x00022015 File Offset: 0x00020215
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x0600078E RID: 1934 RVA: 0x0002201D File Offset: 0x0002021D
			void IEnumerator.Reset()
			{
				this._index = -1;
			}

			// Token: 0x0600078F RID: 1935 RVA: 0x0000306C File Offset: 0x0000126C
			void IDisposable.Dispose()
			{
			}

			// Token: 0x040005D3 RID: 1491
			private readonly CaptureCollection _collection;

			// Token: 0x040005D4 RID: 1492
			private int _index;
		}
	}
}
