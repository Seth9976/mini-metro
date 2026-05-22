using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine.UIElements.UIR;

namespace UnityEngine.UIElements
{
	// Token: 0x0200001C RID: 28
	internal class DynamicAtlas : AtlasBase
	{
		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060000BE RID: 190 RVA: 0x00002FD4 File Offset: 0x000011D4
		internal bool isInitialized
		{
			get
			{
				return this.m_PointPage != null || this.m_BilinearPage != null;
			}
		}

		// Token: 0x060000BF RID: 191 RVA: 0x00002FEC File Offset: 0x000011EC
		protected override void OnAssignedToPanel(IPanel panel)
		{
			base.OnAssignedToPanel(panel);
			this.m_Panels.Add(panel);
			bool flag = this.m_Panels.Count == 1;
			if (flag)
			{
				this.m_ColorSpace = QualitySettings.activeColorSpace;
			}
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x0000302C File Offset: 0x0000122C
		protected override void OnRemovedFromPanel(IPanel panel)
		{
			this.m_Panels.Remove(panel);
			bool flag = this.m_Panels.Count == 0 && this.isInitialized;
			if (flag)
			{
				this.DestroyPages();
			}
			base.OnRemovedFromPanel(panel);
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x00003070 File Offset: 0x00001270
		public override void Reset()
		{
			bool isInitialized = this.isInitialized;
			if (isInitialized)
			{
				this.DestroyPages();
				int i = 0;
				int count = this.m_Panels.Count;
				while (i < count)
				{
					AtlasBase.RepaintTexturedElements(this.m_Panels[i]);
					i++;
				}
			}
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x000030C0 File Offset: 0x000012C0
		private void InitPages()
		{
			int num = Mathf.Max(this.m_MaxSubTextureSize, 1);
			num = Mathf.NextPowerOfTwo(num);
			int num2 = Mathf.Max(this.m_MaxAtlasSize, 1);
			num2 = Mathf.NextPowerOfTwo(num2);
			num2 = Mathf.Min(num2, SystemInfo.maxRenderTextureSize);
			int num3 = Mathf.Max(this.m_MinAtlasSize, 1);
			num3 = Mathf.NextPowerOfTwo(num3);
			num3 = Mathf.Min(num3, num2);
			Vector2Int vector2Int = new Vector2Int(num3, num3);
			Vector2Int vector2Int2 = new Vector2Int(num2, num2);
			this.m_PointPage = new DynamicAtlasPage(RenderTextureFormat.ARGB32, FilterMode.Point, vector2Int, vector2Int2);
			this.m_BilinearPage = new DynamicAtlasPage(RenderTextureFormat.ARGB32, FilterMode.Bilinear, vector2Int, vector2Int2);
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x00003150 File Offset: 0x00001350
		private void DestroyPages()
		{
			this.m_PointPage.Dispose();
			this.m_PointPage = null;
			this.m_BilinearPage.Dispose();
			this.m_BilinearPage = null;
			this.m_Database.Clear();
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x00003188 File Offset: 0x00001388
		public override bool TryGetAtlas(VisualElement ve, Texture2D src, out TextureId atlas, out RectInt atlasRect)
		{
			bool flag = this.m_Panels.Count == 0 || src == null;
			bool flag2;
			if (flag)
			{
				atlas = TextureId.invalid;
				atlasRect = default(RectInt);
				flag2 = false;
			}
			else
			{
				bool flag3 = !this.isInitialized;
				if (flag3)
				{
					this.InitPages();
				}
				DynamicAtlas.TextureInfo textureInfo;
				bool flag4 = this.m_Database.TryGetValue(src, out textureInfo);
				if (flag4)
				{
					atlas = textureInfo.page.textureId;
					atlasRect = textureInfo.rect;
					textureInfo.counter++;
					flag2 = true;
				}
				else
				{
					Allocator2D.Alloc2D alloc2D;
					bool flag5 = this.IsTextureValid(src, FilterMode.Bilinear) && this.m_BilinearPage.TryAdd(src, out alloc2D, out atlasRect);
					if (flag5)
					{
						textureInfo = DynamicAtlas.TextureInfo.pool.Get();
						textureInfo.alloc = alloc2D;
						textureInfo.counter = 1;
						textureInfo.page = this.m_BilinearPage;
						textureInfo.rect = atlasRect;
						this.m_Database[src] = textureInfo;
						atlas = this.m_BilinearPage.textureId;
						flag2 = true;
					}
					else
					{
						bool flag6 = this.IsTextureValid(src, FilterMode.Point) && this.m_PointPage.TryAdd(src, out alloc2D, out atlasRect);
						if (flag6)
						{
							textureInfo = DynamicAtlas.TextureInfo.pool.Get();
							textureInfo.alloc = alloc2D;
							textureInfo.counter = 1;
							textureInfo.page = this.m_PointPage;
							textureInfo.rect = atlasRect;
							this.m_Database[src] = textureInfo;
							atlas = this.m_PointPage.textureId;
							flag2 = true;
						}
						else
						{
							atlas = TextureId.invalid;
							atlasRect = default(RectInt);
							flag2 = false;
						}
					}
				}
			}
			return flag2;
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x00003338 File Offset: 0x00001538
		public override void ReturnAtlas(VisualElement ve, Texture2D src, TextureId atlas)
		{
			DynamicAtlas.TextureInfo textureInfo;
			bool flag = this.m_Database.TryGetValue(src, out textureInfo);
			if (flag)
			{
				textureInfo.counter--;
				bool flag2 = textureInfo.counter == 0;
				if (flag2)
				{
					textureInfo.page.Remove(textureInfo.alloc);
					this.m_Database.Remove(src);
					DynamicAtlas.TextureInfo.pool.Return(textureInfo);
				}
			}
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x000033A4 File Offset: 0x000015A4
		protected override void OnUpdateDynamicTextures(IPanel panel)
		{
			bool flag = this.m_PointPage != null;
			if (flag)
			{
				this.m_PointPage.Commit();
				base.SetDynamicTexture(this.m_PointPage.textureId, this.m_PointPage.atlas);
			}
			bool flag2 = this.m_BilinearPage != null;
			if (flag2)
			{
				this.m_BilinearPage.Commit();
				base.SetDynamicTexture(this.m_BilinearPage.textureId, this.m_BilinearPage.atlas);
			}
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x00003424 File Offset: 0x00001624
		internal static bool IsTextureFormatSupported(TextureFormat format)
		{
			switch (format)
			{
			case TextureFormat.Alpha8:
			case TextureFormat.ARGB4444:
			case TextureFormat.RGB24:
			case TextureFormat.RGBA32:
			case TextureFormat.ARGB32:
			case TextureFormat.RGB565:
			case TextureFormat.R16:
			case TextureFormat.DXT1:
			case TextureFormat.DXT5:
			case TextureFormat.RGBA4444:
			case TextureFormat.BGRA32:
			case TextureFormat.BC7:
			case TextureFormat.BC4:
			case TextureFormat.BC5:
			case TextureFormat.DXT1Crunched:
			case TextureFormat.DXT5Crunched:
			case TextureFormat.PVRTC_RGB2:
			case TextureFormat.PVRTC_RGBA2:
			case TextureFormat.PVRTC_RGB4:
			case TextureFormat.PVRTC_RGBA4:
			case TextureFormat.ETC_RGB4:
			case TextureFormat.EAC_R:
			case TextureFormat.EAC_R_SIGNED:
			case TextureFormat.EAC_RG:
			case TextureFormat.EAC_RG_SIGNED:
			case TextureFormat.ETC2_RGB:
			case TextureFormat.ETC2_RGBA1:
			case TextureFormat.ETC2_RGBA8:
			case TextureFormat.ASTC_4x4:
			case TextureFormat.ASTC_5x5:
			case TextureFormat.ASTC_6x6:
			case TextureFormat.ASTC_8x8:
			case TextureFormat.ASTC_10x10:
			case TextureFormat.ASTC_12x12:
			case TextureFormat.ASTC_RGBA_4x4:
			case TextureFormat.ASTC_RGBA_5x5:
			case TextureFormat.ASTC_RGBA_6x6:
			case TextureFormat.ASTC_RGBA_8x8:
			case TextureFormat.ASTC_RGBA_10x10:
			case TextureFormat.ASTC_RGBA_12x12:
			case TextureFormat.ETC_RGB4_3DS:
			case TextureFormat.ETC_RGBA8_3DS:
			case TextureFormat.RG16:
			case TextureFormat.R8:
			case TextureFormat.ETC_RGB4Crunched:
			case TextureFormat.ETC2_RGBA8Crunched:
				return true;
			case TextureFormat.RHalf:
			case TextureFormat.RGHalf:
			case TextureFormat.RGBAHalf:
			case TextureFormat.RFloat:
			case TextureFormat.RGFloat:
			case TextureFormat.RGBAFloat:
			case TextureFormat.YUY2:
			case TextureFormat.RGB9e5Float:
			case TextureFormat.BC6H:
			case TextureFormat.ASTC_HDR_4x4:
			case TextureFormat.ASTC_HDR_5x5:
			case TextureFormat.ASTC_HDR_6x6:
			case TextureFormat.ASTC_HDR_8x8:
			case TextureFormat.ASTC_HDR_10x10:
			case TextureFormat.ASTC_HDR_12x12:
			case TextureFormat.RG32:
			case TextureFormat.RGB48:
			case TextureFormat.RGBA64:
				return false;
			}
			return false;
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x00003578 File Offset: 0x00001778
		public virtual bool IsTextureValid(Texture2D texture, FilterMode atlasFilterMode)
		{
			DynamicAtlasFilters activeFilters = this.m_ActiveFilters;
			bool flag = this.m_CustomFilter != null && !this.m_CustomFilter(texture, ref activeFilters);
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = (activeFilters & DynamicAtlasFilters.Readability) > DynamicAtlasFilters.None;
				bool flag4 = (activeFilters & DynamicAtlasFilters.Size) > DynamicAtlasFilters.None;
				bool flag5 = (activeFilters & DynamicAtlasFilters.Format) > DynamicAtlasFilters.None;
				bool flag6 = (activeFilters & DynamicAtlasFilters.ColorSpace) > DynamicAtlasFilters.None;
				bool flag7 = (activeFilters & DynamicAtlasFilters.FilterMode) > DynamicAtlasFilters.None;
				bool flag8 = flag3 && texture.isReadable;
				if (flag8)
				{
					flag2 = false;
				}
				else
				{
					bool flag9 = flag4 && (texture.width > this.maxSubTextureSize || texture.height > this.maxSubTextureSize);
					if (flag9)
					{
						flag2 = false;
					}
					else
					{
						bool flag10 = flag5 && !DynamicAtlas.IsTextureFormatSupported(texture.format);
						if (flag10)
						{
							flag2 = false;
						}
						else
						{
							bool flag11 = flag6 && this.m_ColorSpace == ColorSpace.Linear && texture.activeTextureColorSpace > ColorSpace.Gamma;
							if (flag11)
							{
								flag2 = false;
							}
							else
							{
								bool flag12 = flag7 && texture.filterMode != atlasFilterMode;
								flag2 = !flag12;
							}
						}
					}
				}
			}
			return flag2;
		}

		// Token: 0x17000042 RID: 66
		// (set) Token: 0x060000C9 RID: 201 RVA: 0x00003690 File Offset: 0x00001890
		public int minAtlasSize
		{
			set
			{
				bool flag = this.m_MinAtlasSize == value;
				if (!flag)
				{
					this.m_MinAtlasSize = value;
					this.Reset();
				}
			}
		}

		// Token: 0x17000043 RID: 67
		// (set) Token: 0x060000CA RID: 202 RVA: 0x000036BC File Offset: 0x000018BC
		public int maxAtlasSize
		{
			set
			{
				bool flag = this.m_MaxAtlasSize == value;
				if (!flag)
				{
					this.m_MaxAtlasSize = value;
					this.Reset();
				}
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060000CB RID: 203 RVA: 0x000036E7 File Offset: 0x000018E7
		public static DynamicAtlasFilters defaultFilters
		{
			get
			{
				return DynamicAtlasFilters.Readability | DynamicAtlasFilters.Size | DynamicAtlasFilters.Format | DynamicAtlasFilters.ColorSpace | DynamicAtlasFilters.FilterMode;
			}
		}

		// Token: 0x17000045 RID: 69
		// (set) Token: 0x060000CC RID: 204 RVA: 0x000036EC File Offset: 0x000018EC
		public DynamicAtlasFilters activeFilters
		{
			set
			{
				bool flag = this.m_ActiveFilters == value;
				if (!flag)
				{
					this.m_ActiveFilters = value;
					this.Reset();
				}
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060000CD RID: 205 RVA: 0x00003718 File Offset: 0x00001918
		// (set) Token: 0x060000CE RID: 206 RVA: 0x00003730 File Offset: 0x00001930
		public int maxSubTextureSize
		{
			get
			{
				return this.m_MaxSubTextureSize;
			}
			set
			{
				bool flag = this.m_MaxSubTextureSize == value;
				if (!flag)
				{
					this.m_MaxSubTextureSize = value;
					this.Reset();
				}
			}
		}

		// Token: 0x17000047 RID: 71
		// (set) Token: 0x060000CF RID: 207 RVA: 0x0000375C File Offset: 0x0000195C
		public DynamicAtlasCustomFilter customFilter
		{
			set
			{
				bool flag = this.m_CustomFilter == value;
				if (!flag)
				{
					this.m_CustomFilter = value;
					this.Reset();
				}
			}
		}

		// Token: 0x04000057 RID: 87
		private Dictionary<Texture, DynamicAtlas.TextureInfo> m_Database = new Dictionary<Texture, DynamicAtlas.TextureInfo>();

		// Token: 0x04000058 RID: 88
		private DynamicAtlasPage m_PointPage;

		// Token: 0x04000059 RID: 89
		private DynamicAtlasPage m_BilinearPage;

		// Token: 0x0400005A RID: 90
		private ColorSpace m_ColorSpace;

		// Token: 0x0400005B RID: 91
		private List<IPanel> m_Panels = new List<IPanel>(1);

		// Token: 0x0400005C RID: 92
		private int m_MinAtlasSize = 64;

		// Token: 0x0400005D RID: 93
		private int m_MaxAtlasSize = 4096;

		// Token: 0x0400005E RID: 94
		private int m_MaxSubTextureSize = 64;

		// Token: 0x0400005F RID: 95
		private DynamicAtlasFilters m_ActiveFilters = DynamicAtlas.defaultFilters;

		// Token: 0x04000060 RID: 96
		private DynamicAtlasCustomFilter m_CustomFilter;

		// Token: 0x0200001D RID: 29
		private class TextureInfo : LinkedPoolItem<DynamicAtlas.TextureInfo>
		{
			// Token: 0x060000D1 RID: 209 RVA: 0x000037DD File Offset: 0x000019DD
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			private static DynamicAtlas.TextureInfo Create()
			{
				return new DynamicAtlas.TextureInfo();
			}

			// Token: 0x060000D2 RID: 210 RVA: 0x000037E4 File Offset: 0x000019E4
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			private static void Reset(DynamicAtlas.TextureInfo info)
			{
				info.page = null;
				info.counter = 0;
				info.alloc = default(Allocator2D.Alloc2D);
				info.rect = default(RectInt);
			}

			// Token: 0x04000061 RID: 97
			public DynamicAtlasPage page;

			// Token: 0x04000062 RID: 98
			public int counter;

			// Token: 0x04000063 RID: 99
			public Allocator2D.Alloc2D alloc;

			// Token: 0x04000064 RID: 100
			public RectInt rect;

			// Token: 0x04000065 RID: 101
			public static readonly LinkedPool<DynamicAtlas.TextureInfo> pool = new LinkedPool<DynamicAtlas.TextureInfo>(new Func<DynamicAtlas.TextureInfo>(DynamicAtlas.TextureInfo.Create), new Action<DynamicAtlas.TextureInfo>(DynamicAtlas.TextureInfo.Reset), 1024);
		}
	}
}
