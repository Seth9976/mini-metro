using System;
using System.Collections.Generic;
using UnityEngine;

namespace GAudio
{
	// Token: 0x0200040C RID: 1036
	[Serializable]
	public class GATFiltersHandler : ScriptableObject
	{
		// Token: 0x17000A32 RID: 2610
		// (get) Token: 0x06002A22 RID: 10786 RVA: 0x000FEC94 File Offset: 0x000FCE94
		public bool HasFilters
		{
			get
			{
				return this._filters.Count != 0;
			}
		}

		// Token: 0x17000A33 RID: 2611
		// (get) Token: 0x06002A23 RID: 10787 RVA: 0x000FECA4 File Offset: 0x000FCEA4
		public int NbOfFilteredChannels
		{
			get
			{
				return this._nbOfChannelsToFilter;
			}
		}

		// Token: 0x06002A24 RID: 10788 RVA: 0x000FECAC File Offset: 0x000FCEAC
		public void InitFiltersHandler(int nbOfChannelsToFilter)
		{
			this._nbOfChannelsToFilter = nbOfChannelsToFilter;
			this._filters = new List<AGATMonoFilter>(4);
		}

		// Token: 0x06002A25 RID: 10789 RVA: 0x000FECC4 File Offset: 0x000FCEC4
		public bool ApplyFilters(float[] data, int offset, int length, bool emptyData)
		{
			bool flag = false;
			object @lock = this._lock;
			lock (@lock)
			{
				for (int i = 0; i < this._filters.Count; i++)
				{
					if (!this._filters[i].Bypass && this._filters[i].ProcessChunk(data, offset, length, emptyData))
					{
						flag = true;
					}
				}
			}
			return flag;
		}

		// Token: 0x06002A26 RID: 10790 RVA: 0x000FED44 File Offset: 0x000FCF44
		public AGATMonoFilter AddFilter<T>(int slotIndex) where T : AGATMonoFilter
		{
			int num;
			if (this._filters.Count == 0)
			{
				num = 0;
			}
			else
			{
				num = this._filters.Count;
				for (int i = 0; i < this._filters.Count; i++)
				{
					if (this._filters[i].SlotIndex == slotIndex)
					{
						return null;
					}
					if (this._filters[i].SlotIndex > slotIndex)
					{
						num = i;
						break;
					}
				}
			}
			T t = ScriptableObject.CreateInstance<T>();
			if (t == null)
			{
				Debug.LogWarning("Failed to instantiate");
			}
			t.InitFilter(slotIndex);
			object obj;
			if (t.NbOfFilterableChannels == 1 && this._nbOfChannelsToFilter > 1)
			{
				AGATMonoFilter multiChannelWrapper = t.GetMultiChannelWrapper<T>(this._nbOfChannelsToFilter);
				multiChannelWrapper.InitFilter(slotIndex);
				obj = this._lock;
				lock (obj)
				{
					this._filters.Insert(num, multiChannelWrapper);
				}
				return multiChannelWrapper;
			}
			obj = this._lock;
			lock (obj)
			{
				this._filters.Insert(num, t);
			}
			return t;
		}

		// Token: 0x06002A27 RID: 10791 RVA: 0x000FEE94 File Offset: 0x000FD094
		public void RemoveFilterAtSlot(int slotIndex)
		{
			AGATMonoFilter agatmonoFilter = null;
			if (this._filters.Count == 0)
			{
				return;
			}
			for (int i = 0; i < this._filters.Count; i++)
			{
				if (this._filters[i].SlotIndex == slotIndex)
				{
					agatmonoFilter = this._filters[i];
					break;
				}
			}
			if (agatmonoFilter == null)
			{
				return;
			}
			object @lock = this._lock;
			lock (@lock)
			{
				this._filters.Remove(agatmonoFilter);
			}
			if (Application.isPlaying)
			{
				global::UnityEngine.Object.Destroy(agatmonoFilter);
				return;
			}
			global::UnityEngine.Object.DestroyImmediate(agatmonoFilter);
		}

		// Token: 0x06002A28 RID: 10792 RVA: 0x000FEF44 File Offset: 0x000FD144
		public AGATMonoFilter GetFilterAtSlot(int slotIndex)
		{
			if (this._filters.Count == 0)
			{
				return null;
			}
			for (int i = 0; i < this._filters.Count; i++)
			{
				if (this._filters[i].SlotIndex == slotIndex)
				{
					return this._filters[i];
				}
			}
			return null;
		}

		// Token: 0x06002A29 RID: 10793 RVA: 0x000FEF98 File Offset: 0x000FD198
		private void OnDestroy()
		{
			object obj;
			if (Application.isPlaying)
			{
				obj = this._lock;
				lock (obj)
				{
					for (int i = 0; i < this._filters.Count; i++)
					{
						global::UnityEngine.Object.Destroy(this._filters[i]);
					}
					this._filters.Clear();
					return;
				}
			}
			obj = this._lock;
			lock (obj)
			{
				for (int i = 0; i < this._filters.Count; i++)
				{
					global::UnityEngine.Object.DestroyImmediate(this._filters[i]);
				}
				this._filters.Clear();
			}
		}

		// Token: 0x04001CE7 RID: 7399
		[SerializeField]
		protected List<AGATMonoFilter> _filters;

		// Token: 0x04001CE8 RID: 7400
		[SerializeField]
		protected int _nbOfChannelsToFilter;

		// Token: 0x04001CE9 RID: 7401
		protected object _lock = new object();
	}
}
