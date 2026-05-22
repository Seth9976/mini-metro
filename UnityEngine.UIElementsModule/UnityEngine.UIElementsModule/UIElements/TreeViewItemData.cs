using System;
using System.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x02000125 RID: 293
	public readonly struct TreeViewItemData<T>
	{
		// Token: 0x17000193 RID: 403
		// (get) Token: 0x0600082D RID: 2093 RVA: 0x00025D18 File Offset: 0x00023F18
		public int id { get; }

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x0600082E RID: 2094 RVA: 0x00025D20 File Offset: 0x00023F20
		public T data
		{
			get
			{
				return this.m_Data;
			}
		}

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x0600082F RID: 2095 RVA: 0x00025D28 File Offset: 0x00023F28
		public IEnumerable<TreeViewItemData<T>> children
		{
			get
			{
				return this.m_Children;
			}
		}

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x06000830 RID: 2096 RVA: 0x00025D30 File Offset: 0x00023F30
		public bool hasChildren
		{
			get
			{
				return this.m_Children != null && this.m_Children.Count > 0;
			}
		}

		// Token: 0x06000831 RID: 2097 RVA: 0x00025D4C File Offset: 0x00023F4C
		internal void InsertChild(TreeViewItemData<T> child, int index)
		{
			bool flag = index < 0 || index >= this.m_Children.Count;
			if (flag)
			{
				this.m_Children.Add(child);
			}
			else
			{
				this.m_Children.Insert(index, child);
			}
		}

		// Token: 0x06000832 RID: 2098 RVA: 0x00025D94 File Offset: 0x00023F94
		internal void RemoveChild(int childId)
		{
			bool flag = this.m_Children == null;
			if (!flag)
			{
				for (int i = 0; i < this.m_Children.Count; i++)
				{
					bool flag2 = childId == this.m_Children[i].id;
					if (flag2)
					{
						this.m_Children.RemoveAt(i);
						break;
					}
				}
			}
		}

		// Token: 0x06000833 RID: 2099 RVA: 0x00025DFC File Offset: 0x00023FFC
		internal int GetChildIndex(int itemId)
		{
			int num = 0;
			foreach (TreeViewItemData<T> treeViewItemData in this.m_Children)
			{
				bool flag = treeViewItemData.id == itemId;
				if (flag)
				{
					return num;
				}
				num++;
			}
			return -1;
		}

		// Token: 0x06000834 RID: 2100 RVA: 0x00025E68 File Offset: 0x00024068
		internal void ReplaceChild(TreeViewItemData<T> newChild)
		{
			bool flag = !this.hasChildren;
			if (!flag)
			{
				int num = 0;
				foreach (TreeViewItemData<T> treeViewItemData in this.m_Children)
				{
					bool flag2 = treeViewItemData.id == newChild.id;
					if (flag2)
					{
						this.m_Children.RemoveAt(num);
						this.m_Children.Insert(num, newChild);
						break;
					}
					num++;
				}
			}
		}

		// Token: 0x040004A1 RID: 1185
		private readonly T m_Data;

		// Token: 0x040004A2 RID: 1186
		private readonly IList<TreeViewItemData<T>> m_Children;
	}
}
