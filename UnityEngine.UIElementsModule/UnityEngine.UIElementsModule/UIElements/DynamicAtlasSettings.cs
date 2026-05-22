using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000215 RID: 533
	[Serializable]
	public class DynamicAtlasSettings
	{
		// Token: 0x170002A9 RID: 681
		// (get) Token: 0x06000D3B RID: 3387 RVA: 0x00035981 File Offset: 0x00033B81
		// (set) Token: 0x06000D3C RID: 3388 RVA: 0x00035989 File Offset: 0x00033B89
		public int minAtlasSize
		{
			get
			{
				return this.m_MinAtlasSize;
			}
			set
			{
				this.m_MinAtlasSize = value;
			}
		}

		// Token: 0x170002AA RID: 682
		// (get) Token: 0x06000D3D RID: 3389 RVA: 0x00035992 File Offset: 0x00033B92
		// (set) Token: 0x06000D3E RID: 3390 RVA: 0x0003599A File Offset: 0x00033B9A
		public int maxAtlasSize
		{
			get
			{
				return this.m_MaxAtlasSize;
			}
			set
			{
				this.m_MaxAtlasSize = value;
			}
		}

		// Token: 0x170002AB RID: 683
		// (get) Token: 0x06000D3F RID: 3391 RVA: 0x000359A3 File Offset: 0x00033BA3
		// (set) Token: 0x06000D40 RID: 3392 RVA: 0x000359AB File Offset: 0x00033BAB
		public int maxSubTextureSize
		{
			get
			{
				return this.m_MaxSubTextureSize;
			}
			set
			{
				this.m_MaxSubTextureSize = value;
			}
		}

		// Token: 0x170002AC RID: 684
		// (get) Token: 0x06000D41 RID: 3393 RVA: 0x000359B4 File Offset: 0x00033BB4
		// (set) Token: 0x06000D42 RID: 3394 RVA: 0x000359BC File Offset: 0x00033BBC
		public DynamicAtlasFilters activeFilters
		{
			get
			{
				return this.m_ActiveFilters;
			}
			set
			{
				this.m_ActiveFilters = value;
			}
		}

		// Token: 0x170002AD RID: 685
		// (get) Token: 0x06000D43 RID: 3395 RVA: 0x000359C5 File Offset: 0x00033BC5
		public static DynamicAtlasFilters defaultFilters
		{
			get
			{
				return DynamicAtlas.defaultFilters;
			}
		}

		// Token: 0x170002AE RID: 686
		// (get) Token: 0x06000D44 RID: 3396 RVA: 0x000359CC File Offset: 0x00033BCC
		// (set) Token: 0x06000D45 RID: 3397 RVA: 0x000359D4 File Offset: 0x00033BD4
		public DynamicAtlasCustomFilter customFilter
		{
			get
			{
				return this.m_CustomFilter;
			}
			set
			{
				this.m_CustomFilter = value;
			}
		}

		// Token: 0x170002AF RID: 687
		// (get) Token: 0x06000D46 RID: 3398 RVA: 0x000359DD File Offset: 0x00033BDD
		public static DynamicAtlasSettings defaults
		{
			get
			{
				return new DynamicAtlasSettings
				{
					minAtlasSize = 64,
					maxAtlasSize = 4096,
					maxSubTextureSize = 64,
					activeFilters = DynamicAtlasSettings.defaultFilters,
					customFilter = null
				};
			}
		}

		// Token: 0x04000681 RID: 1665
		[SerializeField]
		[HideInInspector]
		private int m_MinAtlasSize;

		// Token: 0x04000682 RID: 1666
		[HideInInspector]
		[SerializeField]
		private int m_MaxAtlasSize;

		// Token: 0x04000683 RID: 1667
		[HideInInspector]
		[SerializeField]
		private int m_MaxSubTextureSize;

		// Token: 0x04000684 RID: 1668
		[HideInInspector]
		[SerializeField]
		private DynamicAtlasFilters m_ActiveFilters;

		// Token: 0x04000685 RID: 1669
		private DynamicAtlasCustomFilter m_CustomFilter;
	}
}
