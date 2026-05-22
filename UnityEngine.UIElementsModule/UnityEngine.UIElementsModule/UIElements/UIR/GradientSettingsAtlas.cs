using System;
using Unity.Profiling;

namespace UnityEngine.UIElements.UIR
{
	// Token: 0x020003BF RID: 959
	internal class GradientSettingsAtlas : IDisposable
	{
		// Token: 0x170005DF RID: 1503
		// (get) Token: 0x0600197B RID: 6523 RVA: 0x0006D70C File Offset: 0x0006B90C
		internal int length
		{
			get
			{
				return this.m_Length;
			}
		}

		// Token: 0x170005E0 RID: 1504
		// (get) Token: 0x0600197C RID: 6524 RVA: 0x0006D724 File Offset: 0x0006B924
		// (set) Token: 0x0600197D RID: 6525 RVA: 0x0006D72C File Offset: 0x0006B92C
		private protected bool disposed { protected get; private set; }

		// Token: 0x0600197E RID: 6526 RVA: 0x0006D735 File Offset: 0x0006B935
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x0600197F RID: 6527 RVA: 0x0006D748 File Offset: 0x0006B948
		protected virtual void Dispose(bool disposing)
		{
			bool disposed = this.disposed;
			if (!disposed)
			{
				if (disposing)
				{
					UIRUtility.Destroy(this.m_Atlas);
				}
				this.disposed = true;
			}
		}

		// Token: 0x06001980 RID: 6528 RVA: 0x0006D77F File Offset: 0x0006B97F
		public GradientSettingsAtlas(int length = 4096)
		{
			this.m_Length = length;
			this.m_ElemWidth = 3;
			this.Reset();
		}

		// Token: 0x06001981 RID: 6529 RVA: 0x0006D7A0 File Offset: 0x0006B9A0
		public void Reset()
		{
			bool disposed = this.disposed;
			if (disposed)
			{
				DisposeHelper.NotifyDisposedUsed(this);
			}
			else
			{
				this.m_Allocator = new BestFitAllocator((uint)this.m_Length);
				UIRUtility.Destroy(this.m_Atlas);
				this.m_RawAtlas = default(GradientSettingsAtlas.RawTexture);
				this.MustCommit = false;
			}
		}

		// Token: 0x170005E1 RID: 1505
		// (get) Token: 0x06001982 RID: 6530 RVA: 0x0006D7F4 File Offset: 0x0006B9F4
		public Texture2D atlas
		{
			get
			{
				return this.m_Atlas;
			}
		}

		// Token: 0x06001983 RID: 6531 RVA: 0x0006D80C File Offset: 0x0006BA0C
		public Alloc Add(int count)
		{
			Debug.Assert(count > 0);
			bool disposed = this.disposed;
			Alloc alloc;
			if (disposed)
			{
				DisposeHelper.NotifyDisposedUsed(this);
				alloc = default(Alloc);
			}
			else
			{
				Alloc alloc2 = this.m_Allocator.Allocate((uint)count);
				alloc = alloc2;
			}
			return alloc;
		}

		// Token: 0x06001984 RID: 6532 RVA: 0x0006D854 File Offset: 0x0006BA54
		public void Write(Alloc alloc, GradientSettings[] settings, GradientRemap remap)
		{
			bool disposed = this.disposed;
			if (disposed)
			{
				DisposeHelper.NotifyDisposedUsed(this);
			}
			else
			{
				bool flag = this.m_RawAtlas.rgba == null;
				if (flag)
				{
					this.m_RawAtlas = new GradientSettingsAtlas.RawTexture
					{
						rgba = new Color32[this.m_ElemWidth * this.m_Length],
						width = this.m_ElemWidth,
						height = this.m_Length
					};
					int num = this.m_ElemWidth * this.m_Length;
					for (int i = 0; i < num; i++)
					{
						this.m_RawAtlas.rgba[i] = Color.black;
					}
				}
				int num2 = (int)alloc.start;
				int j = 0;
				int num3 = settings.Length;
				while (j < num3)
				{
					int num4 = 0;
					GradientSettings gradientSettings = settings[j];
					Debug.Assert(remap == null || num2 == remap.destIndex);
					bool flag2 = gradientSettings.gradientType == GradientType.Radial;
					if (flag2)
					{
						Vector2 vector = gradientSettings.radialFocus;
						vector += Vector2.one;
						vector /= 2f;
						vector.y = 1f - vector.y;
						this.m_RawAtlas.WriteRawFloat4Packed(0.003921569f, (float)gradientSettings.addressMode / 255f, vector.x, vector.y, num4++, num2);
					}
					else
					{
						bool flag3 = gradientSettings.gradientType == GradientType.Linear;
						if (flag3)
						{
							this.m_RawAtlas.WriteRawFloat4Packed(0f, (float)gradientSettings.addressMode / 255f, 0f, 0f, num4++, num2);
						}
					}
					Vector2Int vector2Int = new Vector2Int(gradientSettings.location.x, gradientSettings.location.y);
					Vector2 vector2 = new Vector2((float)(gradientSettings.location.width - 1), (float)(gradientSettings.location.height - 1));
					bool flag4 = remap != null;
					if (flag4)
					{
						vector2Int = new Vector2Int(remap.location.x, remap.location.y);
						vector2 = new Vector2((float)(remap.location.width - 1), (float)(remap.location.height - 1));
					}
					this.m_RawAtlas.WriteRawInt2Packed(vector2Int.x, vector2Int.y, num4++, num2);
					this.m_RawAtlas.WriteRawInt2Packed((int)vector2.x, (int)vector2.y, num4++, num2);
					remap = ((remap != null) ? remap.next : null);
					num2++;
					j++;
				}
				this.MustCommit = true;
			}
		}

		// Token: 0x170005E2 RID: 1506
		// (get) Token: 0x06001985 RID: 6533 RVA: 0x0006DB15 File Offset: 0x0006BD15
		// (set) Token: 0x06001986 RID: 6534 RVA: 0x0006DB1D File Offset: 0x0006BD1D
		public bool MustCommit { get; private set; }

		// Token: 0x06001987 RID: 6535 RVA: 0x0006DB28 File Offset: 0x0006BD28
		public void Commit()
		{
			bool disposed = this.disposed;
			if (disposed)
			{
				DisposeHelper.NotifyDisposedUsed(this);
			}
			else
			{
				bool flag = !this.MustCommit;
				if (!flag)
				{
					this.PrepareAtlas();
					this.m_Atlas.SetPixels32(this.m_RawAtlas.rgba);
					this.m_Atlas.Apply();
					this.MustCommit = false;
				}
			}
		}

		// Token: 0x06001988 RID: 6536 RVA: 0x0006DB8C File Offset: 0x0006BD8C
		private void PrepareAtlas()
		{
			bool flag = this.m_Atlas != null;
			if (!flag)
			{
				this.m_Atlas = new Texture2D(this.m_ElemWidth, this.m_Length, TextureFormat.ARGB32, 0, true)
				{
					hideFlags = HideFlags.HideAndDontSave,
					name = "GradientSettings " + GradientSettingsAtlas.s_TextureCounter++.ToString(),
					filterMode = FilterMode.Point
				};
			}
		}

		// Token: 0x04000D59 RID: 3417
		private static ProfilerMarker s_MarkerWrite = new ProfilerMarker("UIR.GradientSettingsAtlas.Write");

		// Token: 0x04000D5A RID: 3418
		private static ProfilerMarker s_MarkerCommit = new ProfilerMarker("UIR.GradientSettingsAtlas.Commit");

		// Token: 0x04000D5B RID: 3419
		private readonly int m_Length;

		// Token: 0x04000D5C RID: 3420
		private readonly int m_ElemWidth;

		// Token: 0x04000D5D RID: 3421
		private BestFitAllocator m_Allocator;

		// Token: 0x04000D5E RID: 3422
		private Texture2D m_Atlas;

		// Token: 0x04000D5F RID: 3423
		private GradientSettingsAtlas.RawTexture m_RawAtlas;

		// Token: 0x04000D60 RID: 3424
		private static int s_TextureCounter;

		// Token: 0x020003C0 RID: 960
		private struct RawTexture
		{
			// Token: 0x0600198A RID: 6538 RVA: 0x0006DC20 File Offset: 0x0006BE20
			public void WriteRawInt2Packed(int v0, int v1, int destX, int destY)
			{
				byte b = (byte)(v0 / 255);
				byte b2 = (byte)(v0 - (int)(b * byte.MaxValue));
				byte b3 = (byte)(v1 / 255);
				byte b4 = (byte)(v1 - (int)(b3 * byte.MaxValue));
				int num = destY * this.width + destX;
				this.rgba[num] = new Color32(b, b2, b3, b4);
			}

			// Token: 0x0600198B RID: 6539 RVA: 0x0006DC7C File Offset: 0x0006BE7C
			public void WriteRawFloat4Packed(float f0, float f1, float f2, float f3, int destX, int destY)
			{
				byte b = (byte)(f0 * 255f + 0.5f);
				byte b2 = (byte)(f1 * 255f + 0.5f);
				byte b3 = (byte)(f2 * 255f + 0.5f);
				byte b4 = (byte)(f3 * 255f + 0.5f);
				int num = destY * this.width + destX;
				this.rgba[num] = new Color32(b, b2, b3, b4);
			}

			// Token: 0x04000D63 RID: 3427
			public Color32[] rgba;

			// Token: 0x04000D64 RID: 3428
			public int width;

			// Token: 0x04000D65 RID: 3429
			public int height;
		}
	}
}
