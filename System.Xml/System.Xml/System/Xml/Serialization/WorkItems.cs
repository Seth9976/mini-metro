using System;
using System.Collections;

namespace System.Xml.Serialization
{
	// Token: 0x02000162 RID: 354
	internal class WorkItems
	{
		// Token: 0x170004AD RID: 1197
		internal ImportStructWorkItem this[int index]
		{
			get
			{
				return (ImportStructWorkItem)this.list[index];
			}
			set
			{
				this.list[index] = value;
			}
		}

		// Token: 0x170004AE RID: 1198
		// (get) Token: 0x060011EC RID: 4588 RVA: 0x000530AC File Offset: 0x000512AC
		internal int Count
		{
			get
			{
				return this.list.Count;
			}
		}

		// Token: 0x060011ED RID: 4589 RVA: 0x000530B9 File Offset: 0x000512B9
		internal void Add(ImportStructWorkItem item)
		{
			this.list.Add(item);
		}

		// Token: 0x060011EE RID: 4590 RVA: 0x000530C8 File Offset: 0x000512C8
		internal bool Contains(StructMapping mapping)
		{
			return this.IndexOf(mapping) >= 0;
		}

		// Token: 0x060011EF RID: 4591 RVA: 0x000530D8 File Offset: 0x000512D8
		internal int IndexOf(StructMapping mapping)
		{
			for (int i = 0; i < this.Count; i++)
			{
				if (this[i].Mapping == mapping)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x060011F0 RID: 4592 RVA: 0x00053108 File Offset: 0x00051308
		internal void RemoveAt(int index)
		{
			this.list.RemoveAt(index);
		}

		// Token: 0x04000735 RID: 1845
		private ArrayList list = new ArrayList();
	}
}
