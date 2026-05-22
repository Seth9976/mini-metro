using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Unity;

namespace System.Text.RegularExpressions
{
	/// <summary>Returns the set of captured groups in a single match.</summary>
	// Token: 0x02000176 RID: 374
	[DebuggerTypeProxy(typeof(CollectionDebuggerProxy<Group>))]
	[DebuggerDisplay("Count = {Count}")]
	[Serializable]
	public class GroupCollection : IList<Group>, ICollection<Group>, IEnumerable<Group>, IEnumerable, IReadOnlyList<Group>, IReadOnlyCollection<Group>, IList, ICollection
	{
		// Token: 0x0600079B RID: 1947 RVA: 0x00022152 File Offset: 0x00020352
		internal GroupCollection(Match match, Hashtable caps)
		{
			this._match = match;
			this._captureMap = caps;
		}

		/// <summary>Gets a value that indicates whether the collection is read-only.</summary>
		/// <returns>true in all cases.</returns>
		// Token: 0x17000182 RID: 386
		// (get) Token: 0x0600079C RID: 1948 RVA: 0x00003C98 File Offset: 0x00001E98
		public bool IsReadOnly
		{
			get
			{
				return true;
			}
		}

		/// <summary>Returns the number of groups in the collection.</summary>
		/// <returns>The number of groups in the collection.</returns>
		// Token: 0x17000183 RID: 387
		// (get) Token: 0x0600079D RID: 1949 RVA: 0x00022168 File Offset: 0x00020368
		public int Count
		{
			get
			{
				return this._match._matchcount.Length;
			}
		}

		/// <summary>Enables access to a member of the collection by integer index.</summary>
		/// <returns>The member of the collection specified by <paramref name="groupnum" />.</returns>
		/// <param name="groupnum">The zero-based index of the collection member to be retrieved. </param>
		// Token: 0x17000184 RID: 388
		public Group this[int groupnum]
		{
			get
			{
				return this.GetGroup(groupnum);
			}
		}

		/// <summary>Enables access to a member of the collection by string index.</summary>
		/// <returns>The member of the collection specified by <paramref name="groupname" />.</returns>
		/// <param name="groupname">The name of a capturing group. </param>
		// Token: 0x17000185 RID: 389
		public Group this[string groupname]
		{
			get
			{
				if (this._match._regex != null)
				{
					return this.GetGroup(this._match._regex.GroupNumberFromName(groupname));
				}
				return Group.s_emptyGroup;
			}
		}

		/// <summary>Provides an enumerator that iterates through the collection.</summary>
		/// <returns>An enumerator that contains all <see cref="T:System.Text.RegularExpressions.Group" /> objects in the <see cref="T:System.Text.RegularExpressions.GroupCollection" />.</returns>
		// Token: 0x060007A0 RID: 1952 RVA: 0x000221AC File Offset: 0x000203AC
		public IEnumerator GetEnumerator()
		{
			return new GroupCollection.Enumerator(this);
		}

		// Token: 0x060007A1 RID: 1953 RVA: 0x000221AC File Offset: 0x000203AC
		IEnumerator<Group> IEnumerable<Group>.GetEnumerator()
		{
			return new GroupCollection.Enumerator(this);
		}

		// Token: 0x060007A2 RID: 1954 RVA: 0x000221B4 File Offset: 0x000203B4
		private Group GetGroup(int groupnum)
		{
			if (this._captureMap != null)
			{
				int num;
				if (this._captureMap.TryGetValue(groupnum, out num))
				{
					return this.GetGroupImpl(num);
				}
			}
			else if (groupnum < this._match._matchcount.Length && groupnum >= 0)
			{
				return this.GetGroupImpl(groupnum);
			}
			return Group.s_emptyGroup;
		}

		// Token: 0x060007A3 RID: 1955 RVA: 0x00022208 File Offset: 0x00020408
		private Group GetGroupImpl(int groupnum)
		{
			if (groupnum == 0)
			{
				return this._match;
			}
			if (this._groups == null)
			{
				this._groups = new Group[this._match._matchcount.Length - 1];
				for (int i = 0; i < this._groups.Length; i++)
				{
					string text = this._match._regex.GroupNameFromNumber(i + 1);
					this._groups[i] = new Group(this._match.Text, this._match._matches[i + 1], this._match._matchcount[i + 1], text);
				}
			}
			return this._groups[groupnum - 1];
		}

		/// <summary>Gets a value that indicates whether access to the <see cref="T:System.Text.RegularExpressions.GroupCollection" /> is synchronized (thread-safe).</summary>
		/// <returns>false in all cases.</returns>
		// Token: 0x17000186 RID: 390
		// (get) Token: 0x060007A4 RID: 1956 RVA: 0x0000297A File Offset: 0x00000B7A
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets an object that can be used to synchronize access to the <see cref="T:System.Text.RegularExpressions.GroupCollection" />.</summary>
		/// <returns>A copy of the <see cref="T:System.Text.RegularExpressions.Match" /> object to synchronize.</returns>
		// Token: 0x17000187 RID: 391
		// (get) Token: 0x060007A5 RID: 1957 RVA: 0x000222A9 File Offset: 0x000204A9
		public object SyncRoot
		{
			get
			{
				return this._match;
			}
		}

		/// <summary>Copies all the elements of the collection to the given array beginning at the given index.</summary>
		/// <param name="array">The array the collection is to be copied into. </param>
		/// <param name="arrayIndex">The position in the destination array where the copying is to begin. </param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is null.</exception>
		/// <exception cref="T:System.IndexOutOfRangeException">
		///   <paramref name="arrayIndex" /> is outside the bounds of <paramref name="array" />.-or-<paramref name="arrayIndex" /> plus <see cref="P:System.Text.RegularExpressions.GroupCollection.Count" /> is outside the bounds of <paramref name="array" />.</exception>
		// Token: 0x060007A6 RID: 1958 RVA: 0x000222B4 File Offset: 0x000204B4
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

		// Token: 0x060007A7 RID: 1959 RVA: 0x000222F4 File Offset: 0x000204F4
		public void CopyTo(Group[] array, int arrayIndex)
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

		// Token: 0x060007A8 RID: 1960 RVA: 0x00022360 File Offset: 0x00020560
		int IList<Group>.IndexOf(Group item)
		{
			EqualityComparer<Group> @default = EqualityComparer<Group>.Default;
			for (int i = 0; i < this.Count; i++)
			{
				if (@default.Equals(this[i], item))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x060007A9 RID: 1961 RVA: 0x00021F35 File Offset: 0x00020135
		void IList<Group>.Insert(int index, Group item)
		{
			throw new NotSupportedException("Collection is read-only.");
		}

		// Token: 0x060007AA RID: 1962 RVA: 0x00021F35 File Offset: 0x00020135
		void IList<Group>.RemoveAt(int index)
		{
			throw new NotSupportedException("Collection is read-only.");
		}

		// Token: 0x17000188 RID: 392
		Group IList<Group>.this[int index]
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

		// Token: 0x060007AD RID: 1965 RVA: 0x00021F35 File Offset: 0x00020135
		void ICollection<Group>.Add(Group item)
		{
			throw new NotSupportedException("Collection is read-only.");
		}

		// Token: 0x060007AE RID: 1966 RVA: 0x00021F35 File Offset: 0x00020135
		void ICollection<Group>.Clear()
		{
			throw new NotSupportedException("Collection is read-only.");
		}

		// Token: 0x060007AF RID: 1967 RVA: 0x000223A0 File Offset: 0x000205A0
		bool ICollection<Group>.Contains(Group item)
		{
			return ((IList<Group>)this).IndexOf(item) >= 0;
		}

		// Token: 0x060007B0 RID: 1968 RVA: 0x00021F35 File Offset: 0x00020135
		bool ICollection<Group>.Remove(Group item)
		{
			throw new NotSupportedException("Collection is read-only.");
		}

		// Token: 0x060007B1 RID: 1969 RVA: 0x00021F35 File Offset: 0x00020135
		int IList.Add(object value)
		{
			throw new NotSupportedException("Collection is read-only.");
		}

		// Token: 0x060007B2 RID: 1970 RVA: 0x00021F35 File Offset: 0x00020135
		void IList.Clear()
		{
			throw new NotSupportedException("Collection is read-only.");
		}

		// Token: 0x060007B3 RID: 1971 RVA: 0x000223AF File Offset: 0x000205AF
		bool IList.Contains(object value)
		{
			return value is Group && ((ICollection<Group>)this).Contains((Group)value);
		}

		// Token: 0x060007B4 RID: 1972 RVA: 0x000223C7 File Offset: 0x000205C7
		int IList.IndexOf(object value)
		{
			if (!(value is Group))
			{
				return -1;
			}
			return ((IList<Group>)this).IndexOf((Group)value);
		}

		// Token: 0x060007B5 RID: 1973 RVA: 0x00021F35 File Offset: 0x00020135
		void IList.Insert(int index, object value)
		{
			throw new NotSupportedException("Collection is read-only.");
		}

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x060007B6 RID: 1974 RVA: 0x00003C98 File Offset: 0x00001E98
		bool IList.IsFixedSize
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060007B7 RID: 1975 RVA: 0x00021F35 File Offset: 0x00020135
		void IList.Remove(object value)
		{
			throw new NotSupportedException("Collection is read-only.");
		}

		// Token: 0x060007B8 RID: 1976 RVA: 0x00021F35 File Offset: 0x00020135
		void IList.RemoveAt(int index)
		{
			throw new NotSupportedException("Collection is read-only.");
		}

		// Token: 0x1700018A RID: 394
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

		// Token: 0x060007BB RID: 1979 RVA: 0x00021D6C File Offset: 0x0001FF6C
		internal GroupCollection()
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x040005E0 RID: 1504
		private readonly Match _match;

		// Token: 0x040005E1 RID: 1505
		private readonly Hashtable _captureMap;

		// Token: 0x040005E2 RID: 1506
		private Group[] _groups;

		// Token: 0x02000177 RID: 375
		private sealed class Enumerator : IEnumerator<Group>, IDisposable, IEnumerator
		{
			// Token: 0x060007BC RID: 1980 RVA: 0x000223DF File Offset: 0x000205DF
			internal Enumerator(GroupCollection collection)
			{
				this._collection = collection;
				this._index = -1;
			}

			// Token: 0x060007BD RID: 1981 RVA: 0x000223F8 File Offset: 0x000205F8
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

			// Token: 0x1700018B RID: 395
			// (get) Token: 0x060007BE RID: 1982 RVA: 0x00022433 File Offset: 0x00020633
			public Group Current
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

			// Token: 0x1700018C RID: 396
			// (get) Token: 0x060007BF RID: 1983 RVA: 0x0002246D File Offset: 0x0002066D
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x060007C0 RID: 1984 RVA: 0x00022475 File Offset: 0x00020675
			void IEnumerator.Reset()
			{
				this._index = -1;
			}

			// Token: 0x060007C1 RID: 1985 RVA: 0x0000306C File Offset: 0x0000126C
			void IDisposable.Dispose()
			{
			}

			// Token: 0x040005E3 RID: 1507
			private readonly GroupCollection _collection;

			// Token: 0x040005E4 RID: 1508
			private int _index;
		}
	}
}
