using System;
using System.Collections.Generic;
using System.Linq;

namespace UnityEngine.UIElements
{
	// Token: 0x02000123 RID: 291
	internal readonly struct TreeItem
	{
		// Token: 0x1700018C RID: 396
		// (get) Token: 0x06000824 RID: 2084 RVA: 0x00025C98 File Offset: 0x00023E98
		public int id { get; }

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x06000825 RID: 2085 RVA: 0x00025CA0 File Offset: 0x00023EA0
		public int parentId { get; }

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x06000826 RID: 2086 RVA: 0x00025CA8 File Offset: 0x00023EA8
		public IEnumerable<int> childrenIds { get; }

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x06000827 RID: 2087 RVA: 0x00025CB0 File Offset: 0x00023EB0
		public bool hasChildren
		{
			get
			{
				return this.childrenIds != null && this.childrenIds.Any<int>();
			}
		}

		// Token: 0x06000828 RID: 2088 RVA: 0x00025CC8 File Offset: 0x00023EC8
		public TreeItem(int id, int parentId = -1, IEnumerable<int> childrenIds = null)
		{
			this.id = id;
			this.parentId = parentId;
			this.childrenIds = childrenIds;
		}
	}
}
