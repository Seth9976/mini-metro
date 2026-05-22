using System;
using System.ComponentModel;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x020000A0 RID: 160
	[RequiredByNativeCode]
	public struct Resolution
	{
		// Token: 0x1700007C RID: 124
		// (get) Token: 0x06000257 RID: 599 RVA: 0x0000694C File Offset: 0x00004B4C
		public int width
		{
			get
			{
				return this.m_Width;
			}
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x06000258 RID: 600 RVA: 0x00006964 File Offset: 0x00004B64
		public int height
		{
			get
			{
				return this.m_Height;
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x06000259 RID: 601 RVA: 0x0000697C File Offset: 0x00004B7C
		[Obsolete("Resolution.refreshRate is obsolete. Use refreshRateRatio instead.", false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public int refreshRate
		{
			get
			{
				return (int)Math.Round(this.m_RefreshRate.value);
			}
		}

		// Token: 0x0600025A RID: 602 RVA: 0x000069A0 File Offset: 0x00004BA0
		public override string ToString()
		{
			return UnityString.Format("{0} x {1} @ {2}Hz", new object[] { this.m_Width, this.m_Height, this.m_RefreshRate });
		}

		// Token: 0x040001C8 RID: 456
		private int m_Width;

		// Token: 0x040001C9 RID: 457
		private int m_Height;

		// Token: 0x040001CA RID: 458
		private RefreshRate m_RefreshRate;
	}
}
