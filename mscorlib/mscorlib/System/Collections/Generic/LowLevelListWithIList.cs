using System;

namespace System.Collections.Generic
{
	// Token: 0x02000757 RID: 1879
	internal sealed class LowLevelListWithIList<T> : LowLevelList<T>, IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable
	{
		// Token: 0x06003CDC RID: 15580 RVA: 0x000E86D2 File Offset: 0x000E68D2
		public LowLevelListWithIList()
		{
		}

		// Token: 0x06003CDD RID: 15581 RVA: 0x000E86DA File Offset: 0x000E68DA
		public LowLevelListWithIList(int capacity)
			: base(capacity)
		{
		}

		// Token: 0x17000A21 RID: 2593
		// (get) Token: 0x06003CDE RID: 15582 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		bool ICollection<T>.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06003CDF RID: 15583 RVA: 0x000E86E3 File Offset: 0x000E68E3
		IEnumerator<T> IEnumerable<T>.GetEnumerator()
		{
			return new LowLevelListWithIList<T>.Enumerator(this);
		}

		// Token: 0x06003CE0 RID: 15584 RVA: 0x000E86E3 File Offset: 0x000E68E3
		IEnumerator IEnumerable.GetEnumerator()
		{
			return new LowLevelListWithIList<T>.Enumerator(this);
		}

		// Token: 0x02000758 RID: 1880
		private struct Enumerator : IEnumerator<T>, IDisposable, IEnumerator
		{
			// Token: 0x06003CE1 RID: 15585 RVA: 0x000E86F0 File Offset: 0x000E68F0
			internal Enumerator(LowLevelListWithIList<T> list)
			{
				this._list = list;
				this._index = 0;
				this._version = list._version;
				this._current = default(T);
			}

			// Token: 0x06003CE2 RID: 15586 RVA: 0x00002BF5 File Offset: 0x00000DF5
			public void Dispose()
			{
			}

			// Token: 0x06003CE3 RID: 15587 RVA: 0x000E8718 File Offset: 0x000E6918
			public bool MoveNext()
			{
				LowLevelListWithIList<T> list = this._list;
				if (this._version == list._version && this._index < list._size)
				{
					this._current = list._items[this._index];
					this._index++;
					return true;
				}
				return this.MoveNextRare();
			}

			// Token: 0x06003CE4 RID: 15588 RVA: 0x000E8775 File Offset: 0x000E6975
			private bool MoveNextRare()
			{
				if (this._version != this._list._version)
				{
					throw new InvalidOperationException();
				}
				this._index = this._list._size + 1;
				this._current = default(T);
				return false;
			}

			// Token: 0x17000A22 RID: 2594
			// (get) Token: 0x06003CE5 RID: 15589 RVA: 0x000E87B0 File Offset: 0x000E69B0
			public T Current
			{
				get
				{
					return this._current;
				}
			}

			// Token: 0x17000A23 RID: 2595
			// (get) Token: 0x06003CE6 RID: 15590 RVA: 0x000E87B8 File Offset: 0x000E69B8
			object IEnumerator.Current
			{
				get
				{
					if (this._index == 0 || this._index == this._list._size + 1)
					{
						throw new InvalidOperationException();
					}
					return this.Current;
				}
			}

			// Token: 0x06003CE7 RID: 15591 RVA: 0x000E87E8 File Offset: 0x000E69E8
			void IEnumerator.Reset()
			{
				if (this._version != this._list._version)
				{
					throw new InvalidOperationException();
				}
				this._index = 0;
				this._current = default(T);
			}

			// Token: 0x0400206A RID: 8298
			private LowLevelListWithIList<T> _list;

			// Token: 0x0400206B RID: 8299
			private int _index;

			// Token: 0x0400206C RID: 8300
			private int _version;

			// Token: 0x0400206D RID: 8301
			private T _current;
		}
	}
}
