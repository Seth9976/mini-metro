using System;

namespace UnityEngine
{
	// Token: 0x02000100 RID: 256
	public sealed class AddComponentMenu : Attribute
	{
		// Token: 0x060005AF RID: 1455 RVA: 0x0000E5A3 File Offset: 0x0000C7A3
		public AddComponentMenu(string menuName)
		{
			this.m_AddComponentMenu = menuName;
			this.m_Ordering = 0;
		}

		// Token: 0x060005B0 RID: 1456 RVA: 0x0000E5BB File Offset: 0x0000C7BB
		public AddComponentMenu(string menuName, int order)
		{
			this.m_AddComponentMenu = menuName;
			this.m_Ordering = order;
		}

		// Token: 0x04000499 RID: 1177
		private string m_AddComponentMenu;

		// Token: 0x0400049A RID: 1178
		private int m_Ordering;
	}
}
