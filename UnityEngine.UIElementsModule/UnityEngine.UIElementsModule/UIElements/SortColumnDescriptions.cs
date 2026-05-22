using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;

namespace UnityEngine.UIElements
{
	// Token: 0x020000F0 RID: 240
	[DefaultMember("Item")]
	[Serializable]
	public class SortColumnDescriptions : ICollection<SortColumnDescription>, IEnumerable<SortColumnDescription>, IEnumerable
	{
		// Token: 0x1400001D RID: 29
		// (add) Token: 0x060006FF RID: 1791 RVA: 0x0001FEF8 File Offset: 0x0001E0F8
		// (remove) Token: 0x06000700 RID: 1792 RVA: 0x0001FF30 File Offset: 0x0001E130
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		internal event Action changed;

		// Token: 0x06000701 RID: 1793 RVA: 0x0001FF68 File Offset: 0x0001E168
		public IEnumerator<SortColumnDescription> GetEnumerator()
		{
			return this.m_Descriptions.GetEnumerator();
		}

		// Token: 0x06000702 RID: 1794 RVA: 0x0001FF88 File Offset: 0x0001E188
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x06000703 RID: 1795 RVA: 0x0001FFA0 File Offset: 0x0001E1A0
		public void Add(SortColumnDescription item)
		{
			this.Insert(this.m_Descriptions.Count, item);
		}

		// Token: 0x06000704 RID: 1796 RVA: 0x0001FFB8 File Offset: 0x0001E1B8
		public void Clear()
		{
			while (this.m_Descriptions.Count > 0)
			{
				this.Remove(this.m_Descriptions[0]);
			}
		}

		// Token: 0x06000705 RID: 1797 RVA: 0x0001FFF0 File Offset: 0x0001E1F0
		public bool Contains(SortColumnDescription item)
		{
			return this.m_Descriptions.Contains(item);
		}

		// Token: 0x06000706 RID: 1798 RVA: 0x0002000E File Offset: 0x0001E20E
		public void CopyTo(SortColumnDescription[] array, int arrayIndex)
		{
			this.m_Descriptions.CopyTo(array, arrayIndex);
		}

		// Token: 0x06000707 RID: 1799 RVA: 0x00020020 File Offset: 0x0001E220
		public bool Remove(SortColumnDescription desc)
		{
			bool flag = desc == null;
			if (flag)
			{
				throw new ArgumentException("Cannot remove null description");
			}
			bool flag2 = this.m_Descriptions.Remove(desc);
			bool flag3;
			if (flag2)
			{
				desc.column = null;
				desc.changed -= this.OnDescriptionChanged;
				Action action = this.changed;
				if (action != null)
				{
					action();
				}
				flag3 = true;
			}
			else
			{
				flag3 = false;
			}
			return flag3;
		}

		// Token: 0x06000708 RID: 1800 RVA: 0x00020088 File Offset: 0x0001E288
		private void OnDescriptionChanged(SortColumnDescription desc)
		{
			Action action = this.changed;
			if (action != null)
			{
				action();
			}
		}

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x06000709 RID: 1801 RVA: 0x0002009D File Offset: 0x0001E29D
		public int Count
		{
			get
			{
				return this.m_Descriptions.Count;
			}
		}

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x0600070A RID: 1802 RVA: 0x000200AA File Offset: 0x0001E2AA
		public bool IsReadOnly
		{
			get
			{
				return this.m_Descriptions.IsReadOnly;
			}
		}

		// Token: 0x0600070B RID: 1803 RVA: 0x000200B8 File Offset: 0x0001E2B8
		public void Insert(int index, SortColumnDescription desc)
		{
			bool flag = desc == null;
			if (flag)
			{
				throw new ArgumentException("Cannot insert null description");
			}
			bool flag2 = this.Contains(desc);
			if (flag2)
			{
				throw new ArgumentException("Already contains this description");
			}
			this.m_Descriptions.Insert(index, desc);
			desc.changed += this.OnDescriptionChanged;
			Action action = this.changed;
			if (action != null)
			{
				action();
			}
		}

		// Token: 0x040003D6 RID: 982
		[SerializeField]
		private readonly IList<SortColumnDescription> m_Descriptions = new List<SortColumnDescription>();

		// Token: 0x020000F1 RID: 241
		internal class UxmlObjectFactory<T> : UxmlObjectFactory<T, SortColumnDescriptions.UxmlObjectTraits<T>> where T : SortColumnDescriptions, new()
		{
		}

		// Token: 0x020000F2 RID: 242
		internal class UxmlObjectTraits<T> : UnityEngine.UIElements.UxmlObjectTraits<T> where T : SortColumnDescriptions
		{
			// Token: 0x0600070E RID: 1806 RVA: 0x00020140 File Offset: 0x0001E340
			public override void Init(ref T obj, IUxmlAttributes bag, CreationContext cc)
			{
				base.Init(ref obj, bag, cc);
				List<SortColumnDescription> valueFromBag = this.m_SortColumnDescriptions.GetValueFromBag(bag, cc);
				bool flag = valueFromBag != null;
				if (flag)
				{
					foreach (SortColumnDescription sortColumnDescription in valueFromBag)
					{
						obj.Add(sortColumnDescription);
					}
				}
			}

			// Token: 0x040003D8 RID: 984
			private readonly UxmlObjectListAttributeDescription<SortColumnDescription> m_SortColumnDescriptions = new UxmlObjectListAttributeDescription<SortColumnDescription>();
		}
	}
}
