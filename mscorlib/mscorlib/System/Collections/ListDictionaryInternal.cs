using System;
using System.Threading;

namespace System.Collections
{
	// Token: 0x020006FE RID: 1790
	[Serializable]
	internal class ListDictionaryInternal : IDictionary, ICollection, IEnumerable
	{
		// Token: 0x1700092A RID: 2346
		public object this[object key]
		{
			get
			{
				if (key == null)
				{
					throw new ArgumentNullException("key", "Key cannot be null.");
				}
				for (ListDictionaryInternal.DictionaryNode next = this.head; next != null; next = next.next)
				{
					if (next.key.Equals(key))
					{
						return next.value;
					}
				}
				return null;
			}
			set
			{
				if (key == null)
				{
					throw new ArgumentNullException("key", "Key cannot be null.");
				}
				this.version++;
				ListDictionaryInternal.DictionaryNode dictionaryNode = null;
				ListDictionaryInternal.DictionaryNode next = this.head;
				while (next != null && !next.key.Equals(key))
				{
					dictionaryNode = next;
					next = next.next;
				}
				if (next != null)
				{
					next.value = value;
					return;
				}
				ListDictionaryInternal.DictionaryNode dictionaryNode2 = new ListDictionaryInternal.DictionaryNode();
				dictionaryNode2.key = key;
				dictionaryNode2.value = value;
				if (dictionaryNode != null)
				{
					dictionaryNode.next = dictionaryNode2;
				}
				else
				{
					this.head = dictionaryNode2;
				}
				this.count++;
			}
		}

		// Token: 0x1700092B RID: 2347
		// (get) Token: 0x06003940 RID: 14656 RVA: 0x000DD487 File Offset: 0x000DB687
		public int Count
		{
			get
			{
				return this.count;
			}
		}

		// Token: 0x1700092C RID: 2348
		// (get) Token: 0x06003941 RID: 14657 RVA: 0x000DD48F File Offset: 0x000DB68F
		public ICollection Keys
		{
			get
			{
				return new ListDictionaryInternal.NodeKeyValueCollection(this, true);
			}
		}

		// Token: 0x1700092D RID: 2349
		// (get) Token: 0x06003942 RID: 14658 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700092E RID: 2350
		// (get) Token: 0x06003943 RID: 14659 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		public bool IsFixedSize
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700092F RID: 2351
		// (get) Token: 0x06003944 RID: 14660 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000930 RID: 2352
		// (get) Token: 0x06003945 RID: 14661 RVA: 0x000DD498 File Offset: 0x000DB698
		public object SyncRoot
		{
			get
			{
				if (this._syncRoot == null)
				{
					Interlocked.CompareExchange<object>(ref this._syncRoot, new object(), null);
				}
				return this._syncRoot;
			}
		}

		// Token: 0x17000931 RID: 2353
		// (get) Token: 0x06003946 RID: 14662 RVA: 0x000DD4BA File Offset: 0x000DB6BA
		public ICollection Values
		{
			get
			{
				return new ListDictionaryInternal.NodeKeyValueCollection(this, false);
			}
		}

		// Token: 0x06003947 RID: 14663 RVA: 0x000DD4C4 File Offset: 0x000DB6C4
		public void Add(object key, object value)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key", "Key cannot be null.");
			}
			this.version++;
			ListDictionaryInternal.DictionaryNode dictionaryNode = null;
			ListDictionaryInternal.DictionaryNode next;
			for (next = this.head; next != null; next = next.next)
			{
				if (next.key.Equals(key))
				{
					throw new ArgumentException(SR.Format("Item has already been added. Key in dictionary: '{0}'  Key being added: '{1}'", next.key, key));
				}
				dictionaryNode = next;
			}
			if (next != null)
			{
				next.value = value;
				return;
			}
			ListDictionaryInternal.DictionaryNode dictionaryNode2 = new ListDictionaryInternal.DictionaryNode();
			dictionaryNode2.key = key;
			dictionaryNode2.value = value;
			if (dictionaryNode != null)
			{
				dictionaryNode.next = dictionaryNode2;
			}
			else
			{
				this.head = dictionaryNode2;
			}
			this.count++;
		}

		// Token: 0x06003948 RID: 14664 RVA: 0x000DD56E File Offset: 0x000DB76E
		public void Clear()
		{
			this.count = 0;
			this.head = null;
			this.version++;
		}

		// Token: 0x06003949 RID: 14665 RVA: 0x000DD58C File Offset: 0x000DB78C
		public bool Contains(object key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key", "Key cannot be null.");
			}
			for (ListDictionaryInternal.DictionaryNode next = this.head; next != null; next = next.next)
			{
				if (next.key.Equals(key))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600394A RID: 14666 RVA: 0x000DD5D0 File Offset: 0x000DB7D0
		public void CopyTo(Array array, int index)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			if (array.Rank != 1)
			{
				throw new ArgumentException("Only single dimensional arrays are supported for the requested action.");
			}
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException("index", "Non-negative number required.");
			}
			if (array.Length - index < this.Count)
			{
				throw new ArgumentException("Index was out of range. Must be non-negative and less than the size of the collection.", "index");
			}
			for (ListDictionaryInternal.DictionaryNode next = this.head; next != null; next = next.next)
			{
				array.SetValue(new DictionaryEntry(next.key, next.value), index);
				index++;
			}
		}

		// Token: 0x0600394B RID: 14667 RVA: 0x000DD668 File Offset: 0x000DB868
		public IDictionaryEnumerator GetEnumerator()
		{
			return new ListDictionaryInternal.NodeEnumerator(this);
		}

		// Token: 0x0600394C RID: 14668 RVA: 0x000DD668 File Offset: 0x000DB868
		IEnumerator IEnumerable.GetEnumerator()
		{
			return new ListDictionaryInternal.NodeEnumerator(this);
		}

		// Token: 0x0600394D RID: 14669 RVA: 0x000DD670 File Offset: 0x000DB870
		public void Remove(object key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key", "Key cannot be null.");
			}
			this.version++;
			ListDictionaryInternal.DictionaryNode dictionaryNode = null;
			ListDictionaryInternal.DictionaryNode next = this.head;
			while (next != null && !next.key.Equals(key))
			{
				dictionaryNode = next;
				next = next.next;
			}
			if (next == null)
			{
				return;
			}
			if (next == this.head)
			{
				this.head = next.next;
			}
			else
			{
				dictionaryNode.next = next.next;
			}
			this.count--;
		}

		// Token: 0x04001F79 RID: 8057
		private ListDictionaryInternal.DictionaryNode head;

		// Token: 0x04001F7A RID: 8058
		private int version;

		// Token: 0x04001F7B RID: 8059
		private int count;

		// Token: 0x04001F7C RID: 8060
		[NonSerialized]
		private object _syncRoot;

		// Token: 0x020006FF RID: 1791
		private class NodeEnumerator : IDictionaryEnumerator, IEnumerator
		{
			// Token: 0x0600394E RID: 14670 RVA: 0x000DD6F8 File Offset: 0x000DB8F8
			public NodeEnumerator(ListDictionaryInternal list)
			{
				this.list = list;
				this.version = list.version;
				this.start = true;
				this.current = null;
			}

			// Token: 0x17000932 RID: 2354
			// (get) Token: 0x0600394F RID: 14671 RVA: 0x000DD721 File Offset: 0x000DB921
			public object Current
			{
				get
				{
					return this.Entry;
				}
			}

			// Token: 0x17000933 RID: 2355
			// (get) Token: 0x06003950 RID: 14672 RVA: 0x000DD72E File Offset: 0x000DB92E
			public DictionaryEntry Entry
			{
				get
				{
					if (this.current == null)
					{
						throw new InvalidOperationException("Enumeration has either not started or has already finished.");
					}
					return new DictionaryEntry(this.current.key, this.current.value);
				}
			}

			// Token: 0x17000934 RID: 2356
			// (get) Token: 0x06003951 RID: 14673 RVA: 0x000DD75E File Offset: 0x000DB95E
			public object Key
			{
				get
				{
					if (this.current == null)
					{
						throw new InvalidOperationException("Enumeration has either not started or has already finished.");
					}
					return this.current.key;
				}
			}

			// Token: 0x17000935 RID: 2357
			// (get) Token: 0x06003952 RID: 14674 RVA: 0x000DD77E File Offset: 0x000DB97E
			public object Value
			{
				get
				{
					if (this.current == null)
					{
						throw new InvalidOperationException("Enumeration has either not started or has already finished.");
					}
					return this.current.value;
				}
			}

			// Token: 0x06003953 RID: 14675 RVA: 0x000DD7A0 File Offset: 0x000DB9A0
			public bool MoveNext()
			{
				if (this.version != this.list.version)
				{
					throw new InvalidOperationException("Collection was modified; enumeration operation may not execute.");
				}
				if (this.start)
				{
					this.current = this.list.head;
					this.start = false;
				}
				else if (this.current != null)
				{
					this.current = this.current.next;
				}
				return this.current != null;
			}

			// Token: 0x06003954 RID: 14676 RVA: 0x000DD80F File Offset: 0x000DBA0F
			public void Reset()
			{
				if (this.version != this.list.version)
				{
					throw new InvalidOperationException("Collection was modified; enumeration operation may not execute.");
				}
				this.start = true;
				this.current = null;
			}

			// Token: 0x04001F7D RID: 8061
			private ListDictionaryInternal list;

			// Token: 0x04001F7E RID: 8062
			private ListDictionaryInternal.DictionaryNode current;

			// Token: 0x04001F7F RID: 8063
			private int version;

			// Token: 0x04001F80 RID: 8064
			private bool start;
		}

		// Token: 0x02000700 RID: 1792
		private class NodeKeyValueCollection : ICollection, IEnumerable
		{
			// Token: 0x06003955 RID: 14677 RVA: 0x000DD83D File Offset: 0x000DBA3D
			public NodeKeyValueCollection(ListDictionaryInternal list, bool isKeys)
			{
				this.list = list;
				this.isKeys = isKeys;
			}

			// Token: 0x06003956 RID: 14678 RVA: 0x000DD854 File Offset: 0x000DBA54
			void ICollection.CopyTo(Array array, int index)
			{
				if (array == null)
				{
					throw new ArgumentNullException("array");
				}
				if (array.Rank != 1)
				{
					throw new ArgumentException("Only single dimensional arrays are supported for the requested action.");
				}
				if (index < 0)
				{
					throw new ArgumentOutOfRangeException("index", "Non-negative number required.");
				}
				if (array.Length - index < this.list.Count)
				{
					throw new ArgumentException("Index was out of range. Must be non-negative and less than the size of the collection.", "index");
				}
				for (ListDictionaryInternal.DictionaryNode dictionaryNode = this.list.head; dictionaryNode != null; dictionaryNode = dictionaryNode.next)
				{
					array.SetValue(this.isKeys ? dictionaryNode.key : dictionaryNode.value, index);
					index++;
				}
			}

			// Token: 0x17000936 RID: 2358
			// (get) Token: 0x06003957 RID: 14679 RVA: 0x000DD8F8 File Offset: 0x000DBAF8
			int ICollection.Count
			{
				get
				{
					int num = 0;
					for (ListDictionaryInternal.DictionaryNode dictionaryNode = this.list.head; dictionaryNode != null; dictionaryNode = dictionaryNode.next)
					{
						num++;
					}
					return num;
				}
			}

			// Token: 0x17000937 RID: 2359
			// (get) Token: 0x06003958 RID: 14680 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
			bool ICollection.IsSynchronized
			{
				get
				{
					return false;
				}
			}

			// Token: 0x17000938 RID: 2360
			// (get) Token: 0x06003959 RID: 14681 RVA: 0x000DD924 File Offset: 0x000DBB24
			object ICollection.SyncRoot
			{
				get
				{
					return this.list.SyncRoot;
				}
			}

			// Token: 0x0600395A RID: 14682 RVA: 0x000DD931 File Offset: 0x000DBB31
			IEnumerator IEnumerable.GetEnumerator()
			{
				return new ListDictionaryInternal.NodeKeyValueCollection.NodeKeyValueEnumerator(this.list, this.isKeys);
			}

			// Token: 0x04001F81 RID: 8065
			private ListDictionaryInternal list;

			// Token: 0x04001F82 RID: 8066
			private bool isKeys;

			// Token: 0x02000701 RID: 1793
			private class NodeKeyValueEnumerator : IEnumerator
			{
				// Token: 0x0600395B RID: 14683 RVA: 0x000DD944 File Offset: 0x000DBB44
				public NodeKeyValueEnumerator(ListDictionaryInternal list, bool isKeys)
				{
					this.list = list;
					this.isKeys = isKeys;
					this.version = list.version;
					this.start = true;
					this.current = null;
				}

				// Token: 0x17000939 RID: 2361
				// (get) Token: 0x0600395C RID: 14684 RVA: 0x000DD974 File Offset: 0x000DBB74
				public object Current
				{
					get
					{
						if (this.current == null)
						{
							throw new InvalidOperationException("Enumeration has either not started or has already finished.");
						}
						if (!this.isKeys)
						{
							return this.current.value;
						}
						return this.current.key;
					}
				}

				// Token: 0x0600395D RID: 14685 RVA: 0x000DD9A8 File Offset: 0x000DBBA8
				public bool MoveNext()
				{
					if (this.version != this.list.version)
					{
						throw new InvalidOperationException("Collection was modified; enumeration operation may not execute.");
					}
					if (this.start)
					{
						this.current = this.list.head;
						this.start = false;
					}
					else if (this.current != null)
					{
						this.current = this.current.next;
					}
					return this.current != null;
				}

				// Token: 0x0600395E RID: 14686 RVA: 0x000DDA17 File Offset: 0x000DBC17
				public void Reset()
				{
					if (this.version != this.list.version)
					{
						throw new InvalidOperationException("Collection was modified; enumeration operation may not execute.");
					}
					this.start = true;
					this.current = null;
				}

				// Token: 0x04001F83 RID: 8067
				private ListDictionaryInternal list;

				// Token: 0x04001F84 RID: 8068
				private ListDictionaryInternal.DictionaryNode current;

				// Token: 0x04001F85 RID: 8069
				private int version;

				// Token: 0x04001F86 RID: 8070
				private bool isKeys;

				// Token: 0x04001F87 RID: 8071
				private bool start;
			}
		}

		// Token: 0x02000702 RID: 1794
		[Serializable]
		private class DictionaryNode
		{
			// Token: 0x04001F88 RID: 8072
			public object key;

			// Token: 0x04001F89 RID: 8073
			public object value;

			// Token: 0x04001F8A RID: 8074
			public ListDictionaryInternal.DictionaryNode next;
		}
	}
}
