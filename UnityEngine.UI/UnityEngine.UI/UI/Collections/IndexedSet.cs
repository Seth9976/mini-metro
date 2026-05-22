using System;
using System.Collections;
using System.Collections.Generic;

namespace UnityEngine.UI.Collections
{
	// Token: 0x0200007A RID: 122
	internal class IndexedSet<T> : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable
	{
		// Token: 0x060004FA RID: 1274 RVA: 0x00015D99 File Offset: 0x00013F99
		public void Add(T item)
		{
			this.Add(item, true);
		}

		// Token: 0x060004FB RID: 1275 RVA: 0x00015DA3 File Offset: 0x00013FA3
		public void Add(T item, bool isActive)
		{
			this.m_List.Add(item);
			this.m_Dictionary.Add(item, this.m_List.Count - 1);
			if (isActive)
			{
				this.EnableItem(item);
			}
		}

		// Token: 0x060004FC RID: 1276 RVA: 0x00015DD5 File Offset: 0x00013FD5
		public bool AddUnique(T item, bool isActive = true)
		{
			if (this.m_Dictionary.ContainsKey(item))
			{
				if (isActive)
				{
					this.EnableItem(item);
				}
				else
				{
					this.DisableItem(item);
				}
				return false;
			}
			this.Add(item, isActive);
			return true;
		}

		// Token: 0x060004FD RID: 1277 RVA: 0x00015E08 File Offset: 0x00014008
		public bool EnableItem(T item)
		{
			int num;
			if (!this.m_Dictionary.TryGetValue(item, out num))
			{
				return false;
			}
			if (num < this.m_EnabledObjectCount)
			{
				return true;
			}
			if (num > this.m_EnabledObjectCount)
			{
				this.Swap(this.m_EnabledObjectCount, num);
			}
			this.m_EnabledObjectCount++;
			return true;
		}

		// Token: 0x060004FE RID: 1278 RVA: 0x00015E58 File Offset: 0x00014058
		public bool DisableItem(T item)
		{
			int num;
			if (!this.m_Dictionary.TryGetValue(item, out num))
			{
				return false;
			}
			if (num >= this.m_EnabledObjectCount)
			{
				return true;
			}
			if (num < this.m_EnabledObjectCount - 1)
			{
				this.Swap(num, this.m_EnabledObjectCount - 1);
			}
			this.m_EnabledObjectCount--;
			return true;
		}

		// Token: 0x060004FF RID: 1279 RVA: 0x00015EAC File Offset: 0x000140AC
		public bool Remove(T item)
		{
			int num = -1;
			if (!this.m_Dictionary.TryGetValue(item, out num))
			{
				return false;
			}
			this.RemoveAt(num);
			return true;
		}

		// Token: 0x06000500 RID: 1280 RVA: 0x00015ED5 File Offset: 0x000140D5
		public IEnumerator<T> GetEnumerator()
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000501 RID: 1281 RVA: 0x00015EDC File Offset: 0x000140DC
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x06000502 RID: 1282 RVA: 0x00015EE4 File Offset: 0x000140E4
		public void Clear()
		{
			this.m_List.Clear();
			this.m_Dictionary.Clear();
			this.m_EnabledObjectCount = 0;
		}

		// Token: 0x06000503 RID: 1283 RVA: 0x00015F03 File Offset: 0x00014103
		public bool Contains(T item)
		{
			return this.m_Dictionary.ContainsKey(item);
		}

		// Token: 0x06000504 RID: 1284 RVA: 0x00015F11 File Offset: 0x00014111
		public void CopyTo(T[] array, int arrayIndex)
		{
			this.m_List.CopyTo(array, arrayIndex);
		}

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x06000505 RID: 1285 RVA: 0x00015F20 File Offset: 0x00014120
		public int Count
		{
			get
			{
				return this.m_EnabledObjectCount;
			}
		}

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x06000506 RID: 1286 RVA: 0x00015F28 File Offset: 0x00014128
		public int Capacity
		{
			get
			{
				return this.m_List.Count;
			}
		}

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x06000507 RID: 1287 RVA: 0x00007E76 File Offset: 0x00006076
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000508 RID: 1288 RVA: 0x00015F38 File Offset: 0x00014138
		public int IndexOf(T item)
		{
			int num = -1;
			if (this.m_Dictionary.TryGetValue(item, out num))
			{
				return num;
			}
			return -1;
		}

		// Token: 0x06000509 RID: 1289 RVA: 0x00015F5A File Offset: 0x0001415A
		public void Insert(int index, T item)
		{
			throw new NotSupportedException("Random Insertion is semantically invalid, since this structure does not guarantee ordering.");
		}

		// Token: 0x0600050A RID: 1290 RVA: 0x00015F68 File Offset: 0x00014168
		public void RemoveAt(int index)
		{
			T t = this.m_List[index];
			if (index == this.m_List.Count - 1)
			{
				if (this.m_EnabledObjectCount == this.m_List.Count)
				{
					this.m_EnabledObjectCount--;
				}
				this.m_List.RemoveAt(index);
			}
			else
			{
				int num = this.m_List.Count - 1;
				if (index < this.m_EnabledObjectCount - 1)
				{
					int num2 = this.m_EnabledObjectCount - 1;
					this.m_EnabledObjectCount = num2;
					this.Swap(num2, index);
					index = this.m_EnabledObjectCount;
				}
				else if (index == this.m_EnabledObjectCount - 1)
				{
					this.m_EnabledObjectCount--;
				}
				this.Swap(num, index);
				this.m_List.RemoveAt(num);
			}
			this.m_Dictionary.Remove(t);
		}

		// Token: 0x0600050B RID: 1291 RVA: 0x00016038 File Offset: 0x00014238
		private void Swap(int index1, int index2)
		{
			if (index1 == index2)
			{
				return;
			}
			T t = this.m_List[index1];
			T t2 = this.m_List[index2];
			this.m_List[index1] = t2;
			this.m_List[index2] = t;
			this.m_Dictionary[t2] = index1;
			this.m_Dictionary[t] = index2;
		}

		// Token: 0x17000157 RID: 343
		public T this[int index]
		{
			get
			{
				if (index >= this.m_EnabledObjectCount)
				{
					throw new IndexOutOfRangeException();
				}
				return this.m_List[index];
			}
			set
			{
				T t = this.m_List[index];
				this.m_Dictionary.Remove(t);
				this.m_List[index] = value;
				this.m_Dictionary.Add(value, index);
			}
		}

		// Token: 0x0600050E RID: 1294 RVA: 0x000160FC File Offset: 0x000142FC
		public void Sort(Comparison<T> sortLayoutFunction)
		{
			this.m_List.Sort(sortLayoutFunction);
			for (int i = 0; i < this.m_List.Count; i++)
			{
				T t = this.m_List[i];
				this.m_Dictionary[t] = i;
			}
		}

		// Token: 0x04000246 RID: 582
		private readonly List<T> m_List = new List<T>();

		// Token: 0x04000247 RID: 583
		private Dictionary<T, int> m_Dictionary = new Dictionary<T, int>();

		// Token: 0x04000248 RID: 584
		private int m_EnabledObjectCount;
	}
}
