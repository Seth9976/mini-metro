using System;
using UnityEngine.UIElements.UIR;

namespace UnityEngine.UIElements
{
	// Token: 0x0200025E RID: 606
	internal class DynamicAtlasPage : IDisposable
	{
		// Token: 0x1700032E RID: 814
		// (get) Token: 0x06000F45 RID: 3909 RVA: 0x0003BE28 File Offset: 0x0003A028
		// (set) Token: 0x06000F46 RID: 3910 RVA: 0x0003BE30 File Offset: 0x0003A030
		public TextureId textureId { get; private set; }

		// Token: 0x1700032F RID: 815
		// (get) Token: 0x06000F47 RID: 3911 RVA: 0x0003BE39 File Offset: 0x0003A039
		// (set) Token: 0x06000F48 RID: 3912 RVA: 0x0003BE41 File Offset: 0x0003A041
		public RenderTexture atlas { get; private set; }

		// Token: 0x17000330 RID: 816
		// (get) Token: 0x06000F49 RID: 3913 RVA: 0x0003BE4A File Offset: 0x0003A04A
		public RenderTextureFormat format { get; }

		// Token: 0x17000331 RID: 817
		// (get) Token: 0x06000F4A RID: 3914 RVA: 0x0003BE52 File Offset: 0x0003A052
		public FilterMode filterMode { get; }

		// Token: 0x06000F4B RID: 3915 RVA: 0x0003BE5C File Offset: 0x0003A05C
		public DynamicAtlasPage(RenderTextureFormat format, FilterMode filterMode, Vector2Int minSize, Vector2Int maxSize)
		{
			this.textureId = TextureRegistry.instance.AllocAndAcquireDynamic();
			this.format = format;
			this.filterMode = filterMode;
			this.<minSize>k__BackingField = minSize;
			this.<maxSize>k__BackingField = maxSize;
			this.m_Allocator = new Allocator2D(minSize, maxSize, this.m_2Padding);
			this.m_Blitter = new TextureBlitter(64);
		}

		// Token: 0x17000332 RID: 818
		// (get) Token: 0x06000F4C RID: 3916 RVA: 0x0003BECE File Offset: 0x0003A0CE
		// (set) Token: 0x06000F4D RID: 3917 RVA: 0x0003BED6 File Offset: 0x0003A0D6
		private protected bool disposed { protected get; private set; }

		// Token: 0x06000F4E RID: 3918 RVA: 0x0003BEDF File Offset: 0x0003A0DF
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06000F4F RID: 3919 RVA: 0x0003BEF4 File Offset: 0x0003A0F4
		protected virtual void Dispose(bool disposing)
		{
			bool disposed = this.disposed;
			if (!disposed)
			{
				if (disposing)
				{
					bool flag = this.atlas != null;
					if (flag)
					{
						UIRUtility.Destroy(this.atlas);
						this.atlas = null;
					}
					bool flag2 = this.m_Allocator != null;
					if (flag2)
					{
						this.m_Allocator = null;
					}
					bool flag3 = this.m_Blitter != null;
					if (flag3)
					{
						this.m_Blitter.Dispose();
						this.m_Blitter = null;
					}
					bool flag4 = this.textureId != TextureId.invalid;
					if (flag4)
					{
						TextureRegistry.instance.Release(this.textureId);
						this.textureId = TextureId.invalid;
					}
				}
				this.disposed = true;
			}
		}

		// Token: 0x06000F50 RID: 3920 RVA: 0x0003BFBC File Offset: 0x0003A1BC
		public bool TryAdd(Texture2D image, out Allocator2D.Alloc2D alloc, out RectInt rect)
		{
			bool disposed = this.disposed;
			bool flag;
			if (disposed)
			{
				DisposeHelper.NotifyDisposedUsed(this);
				alloc = default(Allocator2D.Alloc2D);
				rect = default(RectInt);
				flag = false;
			}
			else
			{
				bool flag2 = !this.m_Allocator.TryAllocate(image.width + this.m_2Padding, image.height + this.m_2Padding, out alloc);
				if (flag2)
				{
					rect = default(RectInt);
					flag = false;
				}
				else
				{
					this.m_CurrentSize.x = Mathf.Max(this.m_CurrentSize.x, UIRUtility.GetNextPow2(alloc.rect.xMax));
					this.m_CurrentSize.y = Mathf.Max(this.m_CurrentSize.y, UIRUtility.GetNextPow2(alloc.rect.yMax));
					rect = new RectInt(alloc.rect.xMin + this.m_1Padding, alloc.rect.yMin + this.m_1Padding, image.width, image.height);
					this.Update(image, rect);
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x06000F51 RID: 3921 RVA: 0x0003C0D4 File Offset: 0x0003A2D4
		public void Update(Texture2D image, RectInt rect)
		{
			bool disposed = this.disposed;
			if (disposed)
			{
				DisposeHelper.NotifyDisposedUsed(this);
			}
			else
			{
				Debug.Assert(image != null && rect.width > 0 && rect.height > 0);
				this.m_Blitter.QueueBlit(image, new RectInt(0, 0, image.width, image.height), new Vector2Int(rect.x, rect.y), true, Color.white);
			}
		}

		// Token: 0x06000F52 RID: 3922 RVA: 0x0003C158 File Offset: 0x0003A358
		public void Remove(Allocator2D.Alloc2D alloc)
		{
			bool disposed = this.disposed;
			if (disposed)
			{
				DisposeHelper.NotifyDisposedUsed(this);
			}
			else
			{
				Debug.Assert(alloc.rect.width > 0 && alloc.rect.height > 0);
				this.m_Allocator.Free(alloc);
			}
		}

		// Token: 0x06000F53 RID: 3923 RVA: 0x0003C1B0 File Offset: 0x0003A3B0
		public void Commit()
		{
			bool disposed = this.disposed;
			if (disposed)
			{
				DisposeHelper.NotifyDisposedUsed(this);
			}
			else
			{
				this.UpdateAtlasTexture();
				this.m_Blitter.Commit(this.atlas);
			}
		}

		// Token: 0x06000F54 RID: 3924 RVA: 0x0003C1EC File Offset: 0x0003A3EC
		private void UpdateAtlasTexture()
		{
			bool flag = this.atlas == null;
			if (flag)
			{
				this.atlas = this.CreateAtlasTexture();
			}
			else
			{
				bool flag2 = this.atlas.width != this.m_CurrentSize.x || this.atlas.height != this.m_CurrentSize.y;
				if (flag2)
				{
					RenderTexture renderTexture = this.CreateAtlasTexture();
					bool flag3 = renderTexture == null;
					if (flag3)
					{
						Debug.LogErrorFormat("Failed to allocate a render texture for the dynamic atlas. Current Size = {0}x{1}. Requested Size = {2}x{3}.", new object[]
						{
							this.atlas.width,
							this.atlas.height,
							this.m_CurrentSize.x,
							this.m_CurrentSize.y
						});
					}
					else
					{
						this.m_Blitter.BlitOneNow(renderTexture, this.atlas, new RectInt(0, 0, this.atlas.width, this.atlas.height), new Vector2Int(0, 0), false, Color.white);
					}
					UIRUtility.Destroy(this.atlas);
					this.atlas = renderTexture;
				}
			}
		}

		// Token: 0x06000F55 RID: 3925 RVA: 0x0003C320 File Offset: 0x0003A520
		private RenderTexture CreateAtlasTexture()
		{
			bool flag = this.m_CurrentSize.x == 0 || this.m_CurrentSize.y == 0;
			RenderTexture renderTexture;
			if (flag)
			{
				renderTexture = null;
			}
			else
			{
				renderTexture = new RenderTexture(this.m_CurrentSize.x, this.m_CurrentSize.y, 0, this.format)
				{
					hideFlags = HideFlags.HideAndDontSave,
					name = "UIR Dynamic Atlas Page " + DynamicAtlasPage.s_TextureCounter++.ToString(),
					filterMode = this.filterMode
				};
			}
			return renderTexture;
		}

		// Token: 0x040007DA RID: 2010
		private readonly int m_1Padding = 1;

		// Token: 0x040007DB RID: 2011
		private readonly int m_2Padding = 2;

		// Token: 0x040007DC RID: 2012
		private Allocator2D m_Allocator;

		// Token: 0x040007DD RID: 2013
		private TextureBlitter m_Blitter;

		// Token: 0x040007DE RID: 2014
		private Vector2Int m_CurrentSize;

		// Token: 0x040007DF RID: 2015
		private static int s_TextureCounter;
	}
}
