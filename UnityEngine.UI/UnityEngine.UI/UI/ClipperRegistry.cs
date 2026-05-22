using System;
using UnityEngine.UI.Collections;

namespace UnityEngine.UI
{
	// Token: 0x0200000A RID: 10
	public class ClipperRegistry
	{
		// Token: 0x0600003C RID: 60 RVA: 0x000028EF File Offset: 0x00000AEF
		protected ClipperRegistry()
		{
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600003D RID: 61 RVA: 0x00002902 File Offset: 0x00000B02
		public static ClipperRegistry instance
		{
			get
			{
				if (ClipperRegistry.s_Instance == null)
				{
					ClipperRegistry.s_Instance = new ClipperRegistry();
				}
				return ClipperRegistry.s_Instance;
			}
		}

		// Token: 0x0600003E RID: 62 RVA: 0x0000291C File Offset: 0x00000B1C
		public void Cull()
		{
			int count = this.m_Clippers.Count;
			for (int i = 0; i < count; i++)
			{
				this.m_Clippers[i].PerformClipping();
			}
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00002952 File Offset: 0x00000B52
		public static void Register(IClipper c)
		{
			if (c == null)
			{
				return;
			}
			ClipperRegistry.instance.m_Clippers.AddUnique(c, true);
		}

		// Token: 0x06000040 RID: 64 RVA: 0x0000296A File Offset: 0x00000B6A
		public static void Unregister(IClipper c)
		{
			ClipperRegistry.instance.m_Clippers.Remove(c);
		}

		// Token: 0x06000041 RID: 65 RVA: 0x0000297D File Offset: 0x00000B7D
		public static void Disable(IClipper c)
		{
			ClipperRegistry.instance.m_Clippers.DisableItem(c);
		}

		// Token: 0x04000027 RID: 39
		private static ClipperRegistry s_Instance;

		// Token: 0x04000028 RID: 40
		private readonly IndexedSet<IClipper> m_Clippers = new IndexedSet<IClipper>();
	}
}
