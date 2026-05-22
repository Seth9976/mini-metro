using System;
using System.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x02000124 RID: 292
	internal readonly struct TreeViewItemWrapper
	{
		// Token: 0x17000190 RID: 400
		// (get) Token: 0x06000829 RID: 2089 RVA: 0x00025CE0 File Offset: 0x00023EE0
		public int id
		{
			get
			{
				return this.item.id;
			}
		}

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x0600082A RID: 2090 RVA: 0x00025CED File Offset: 0x00023EED
		public IEnumerable<int> childrenIds
		{
			get
			{
				return this.item.childrenIds;
			}
		}

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x0600082B RID: 2091 RVA: 0x00025CFA File Offset: 0x00023EFA
		public bool hasChildren
		{
			get
			{
				return this.item.hasChildren;
			}
		}

		// Token: 0x0600082C RID: 2092 RVA: 0x00025D07 File Offset: 0x00023F07
		public TreeViewItemWrapper(TreeItem item, int depth)
		{
			this.item = item;
			this.depth = depth;
		}

		// Token: 0x0400049E RID: 1182
		public readonly TreeItem item;

		// Token: 0x0400049F RID: 1183
		public readonly int depth;
	}
}
