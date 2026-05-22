using System;
using System.Runtime.CompilerServices;
using Unity.Profiling;
using UnityEngine.Assertions;

namespace UnityEngine.UIElements
{
	// Token: 0x02000259 RID: 601
	internal class UIRAtlasAllocator : IDisposable
	{
		// Token: 0x17000322 RID: 802
		// (get) Token: 0x06000F19 RID: 3865 RVA: 0x0003B68A File Offset: 0x0003988A
		public int maxAtlasSize { get; }

		// Token: 0x17000323 RID: 803
		// (get) Token: 0x06000F1A RID: 3866 RVA: 0x0003B692 File Offset: 0x00039892
		public int maxImageWidth { get; }

		// Token: 0x17000324 RID: 804
		// (get) Token: 0x06000F1B RID: 3867 RVA: 0x0003B69A File Offset: 0x0003989A
		public int maxImageHeight { get; }

		// Token: 0x17000325 RID: 805
		// (get) Token: 0x06000F1C RID: 3868 RVA: 0x0003B6A2 File Offset: 0x000398A2
		// (set) Token: 0x06000F1D RID: 3869 RVA: 0x0003B6AA File Offset: 0x000398AA
		public int virtualWidth { get; private set; }

		// Token: 0x17000326 RID: 806
		// (get) Token: 0x06000F1E RID: 3870 RVA: 0x0003B6B3 File Offset: 0x000398B3
		// (set) Token: 0x06000F1F RID: 3871 RVA: 0x0003B6BB File Offset: 0x000398BB
		public int virtualHeight { get; private set; }

		// Token: 0x17000327 RID: 807
		// (get) Token: 0x06000F20 RID: 3872 RVA: 0x0003B6C4 File Offset: 0x000398C4
		// (set) Token: 0x06000F21 RID: 3873 RVA: 0x0003B6CC File Offset: 0x000398CC
		public int physicalWidth { get; private set; }

		// Token: 0x17000328 RID: 808
		// (get) Token: 0x06000F22 RID: 3874 RVA: 0x0003B6D5 File Offset: 0x000398D5
		// (set) Token: 0x06000F23 RID: 3875 RVA: 0x0003B6DD File Offset: 0x000398DD
		public int physicalHeight { get; private set; }

		// Token: 0x17000329 RID: 809
		// (get) Token: 0x06000F24 RID: 3876 RVA: 0x0003B6E6 File Offset: 0x000398E6
		// (set) Token: 0x06000F25 RID: 3877 RVA: 0x0003B6EE File Offset: 0x000398EE
		private protected bool disposed { protected get; private set; }

		// Token: 0x06000F26 RID: 3878 RVA: 0x0003B6F7 File Offset: 0x000398F7
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06000F27 RID: 3879 RVA: 0x0003B70C File Offset: 0x0003990C
		protected virtual void Dispose(bool disposing)
		{
			bool disposed = this.disposed;
			if (!disposed)
			{
				if (disposing)
				{
					for (int i = 0; i < this.m_OpenRows.Length; i++)
					{
						UIRAtlasAllocator.Row row = this.m_OpenRows[i];
						bool flag = row != null;
						if (flag)
						{
							row.Release();
						}
					}
					this.m_OpenRows = null;
					UIRAtlasAllocator.AreaNode next;
					for (UIRAtlasAllocator.AreaNode areaNode = this.m_FirstUnpartitionedArea; areaNode != null; areaNode = next)
					{
						next = areaNode.next;
						areaNode.Release();
					}
					this.m_FirstUnpartitionedArea = null;
				}
				this.disposed = true;
			}
		}

		// Token: 0x06000F28 RID: 3880 RVA: 0x0003B7A4 File Offset: 0x000399A4
		private static int GetLog2OfNextPower(int n)
		{
			float num = (float)Mathf.NextPowerOfTwo(n);
			float num2 = Mathf.Log(num, 2f);
			return Mathf.RoundToInt(num2);
		}

		// Token: 0x06000F29 RID: 3881 RVA: 0x0003B7D0 File Offset: 0x000399D0
		public UIRAtlasAllocator(int initialAtlasSize, int maxAtlasSize, int sidePadding = 1)
		{
			Assert.IsTrue(initialAtlasSize > 0 && initialAtlasSize <= maxAtlasSize);
			Assert.IsTrue(initialAtlasSize == Mathf.NextPowerOfTwo(initialAtlasSize));
			Assert.IsTrue(maxAtlasSize == Mathf.NextPowerOfTwo(maxAtlasSize));
			this.m_1SidePadding = sidePadding;
			this.m_2SidePadding = sidePadding << 1;
			this.maxAtlasSize = maxAtlasSize;
			this.maxImageWidth = maxAtlasSize;
			this.maxImageHeight = ((initialAtlasSize == maxAtlasSize) ? (maxAtlasSize / 2 + this.m_2SidePadding) : (maxAtlasSize / 4 + this.m_2SidePadding));
			this.virtualWidth = initialAtlasSize;
			this.virtualHeight = initialAtlasSize;
			int num = UIRAtlasAllocator.GetLog2OfNextPower(maxAtlasSize) + 1;
			this.m_OpenRows = new UIRAtlasAllocator.Row[num];
			RectInt rectInt = new RectInt(0, 0, initialAtlasSize, initialAtlasSize);
			this.m_FirstUnpartitionedArea = UIRAtlasAllocator.AreaNode.Acquire(rectInt);
			this.BuildAreas();
		}

		// Token: 0x06000F2A RID: 3882 RVA: 0x0003B898 File Offset: 0x00039A98
		public bool TryAllocate(int width, int height, out RectInt location)
		{
			bool flag;
			using (UIRAtlasAllocator.s_MarkerTryAllocate.Auto())
			{
				location = default(RectInt);
				bool disposed = this.disposed;
				if (disposed)
				{
					flag = false;
				}
				else
				{
					bool flag2 = width < 1 || height < 1;
					if (flag2)
					{
						flag = false;
					}
					else
					{
						bool flag3 = width > this.maxImageWidth || height > this.maxImageHeight;
						if (flag3)
						{
							flag = false;
						}
						else
						{
							int log2OfNextPower = UIRAtlasAllocator.GetLog2OfNextPower(Mathf.Max(height - this.m_2SidePadding, 1));
							int num = (1 << log2OfNextPower) + this.m_2SidePadding;
							UIRAtlasAllocator.Row row = this.m_OpenRows[log2OfNextPower];
							bool flag4 = row != null && row.width - row.Cursor < width;
							if (flag4)
							{
								row = null;
							}
							bool flag5 = row == null;
							if (flag5)
							{
								for (UIRAtlasAllocator.AreaNode areaNode = this.m_FirstUnpartitionedArea; areaNode != null; areaNode = areaNode.next)
								{
									bool flag6 = this.TryPartitionArea(areaNode, log2OfNextPower, num, width);
									if (flag6)
									{
										row = this.m_OpenRows[log2OfNextPower];
										break;
									}
								}
								bool flag7 = row == null;
								if (flag7)
								{
									return false;
								}
							}
							location = new RectInt(row.offsetX + row.Cursor, row.offsetY, width, height);
							row.Cursor += width;
							Assert.IsTrue(row.Cursor <= row.width);
							this.physicalWidth = Mathf.NextPowerOfTwo(Mathf.Max(this.physicalWidth, location.xMax));
							this.physicalHeight = Mathf.NextPowerOfTwo(Mathf.Max(this.physicalHeight, location.yMax));
							flag = true;
						}
					}
				}
			}
			return flag;
		}

		// Token: 0x06000F2B RID: 3883 RVA: 0x0003BA60 File Offset: 0x00039C60
		private bool TryPartitionArea(UIRAtlasAllocator.AreaNode areaNode, int rowIndex, int rowHeight, int minWidth)
		{
			RectInt rect = areaNode.rect;
			bool flag = rect.height < rowHeight || rect.width < minWidth;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				UIRAtlasAllocator.Row row = this.m_OpenRows[rowIndex];
				bool flag3 = row != null;
				if (flag3)
				{
					row.Release();
				}
				row = UIRAtlasAllocator.Row.Acquire(rect.x, rect.y, rect.width, rowHeight);
				this.m_OpenRows[rowIndex] = row;
				rect.y += rowHeight;
				rect.height -= rowHeight;
				bool flag4 = rect.height == 0;
				if (flag4)
				{
					bool flag5 = areaNode == this.m_FirstUnpartitionedArea;
					if (flag5)
					{
						this.m_FirstUnpartitionedArea = areaNode.next;
					}
					areaNode.RemoveFromChain();
					areaNode.Release();
				}
				else
				{
					areaNode.rect = rect;
				}
				flag2 = true;
			}
			return flag2;
		}

		// Token: 0x06000F2C RID: 3884 RVA: 0x0003BB40 File Offset: 0x00039D40
		private void BuildAreas()
		{
			UIRAtlasAllocator.AreaNode areaNode = this.m_FirstUnpartitionedArea;
			while (this.virtualWidth < this.maxAtlasSize || this.virtualHeight < this.maxAtlasSize)
			{
				bool flag = this.virtualWidth > this.virtualHeight;
				RectInt rectInt;
				if (flag)
				{
					rectInt = new RectInt(0, this.virtualHeight, this.virtualWidth, this.virtualHeight);
					this.virtualHeight *= 2;
				}
				else
				{
					rectInt = new RectInt(this.virtualWidth, 0, this.virtualWidth, this.virtualHeight);
					this.virtualWidth *= 2;
				}
				UIRAtlasAllocator.AreaNode areaNode2 = UIRAtlasAllocator.AreaNode.Acquire(rectInt);
				areaNode2.AddAfter(areaNode);
				areaNode = areaNode2;
			}
		}

		// Token: 0x040007C2 RID: 1986
		private UIRAtlasAllocator.AreaNode m_FirstUnpartitionedArea;

		// Token: 0x040007C3 RID: 1987
		private UIRAtlasAllocator.Row[] m_OpenRows;

		// Token: 0x040007C4 RID: 1988
		private int m_1SidePadding;

		// Token: 0x040007C5 RID: 1989
		private int m_2SidePadding;

		// Token: 0x040007C6 RID: 1990
		private static ProfilerMarker s_MarkerTryAllocate = new ProfilerMarker("UIRAtlasAllocator.TryAllocate");

		// Token: 0x0200025A RID: 602
		private class Row
		{
			// Token: 0x1700032A RID: 810
			// (get) Token: 0x06000F2E RID: 3886 RVA: 0x0003BC0D File Offset: 0x00039E0D
			// (set) Token: 0x06000F2F RID: 3887 RVA: 0x0003BC15 File Offset: 0x00039E15
			public int offsetX { get; private set; }

			// Token: 0x1700032B RID: 811
			// (get) Token: 0x06000F30 RID: 3888 RVA: 0x0003BC1E File Offset: 0x00039E1E
			// (set) Token: 0x06000F31 RID: 3889 RVA: 0x0003BC26 File Offset: 0x00039E26
			public int offsetY { get; private set; }

			// Token: 0x1700032C RID: 812
			// (get) Token: 0x06000F32 RID: 3890 RVA: 0x0003BC2F File Offset: 0x00039E2F
			// (set) Token: 0x06000F33 RID: 3891 RVA: 0x0003BC37 File Offset: 0x00039E37
			public int width { get; private set; }

			// Token: 0x1700032D RID: 813
			// (set) Token: 0x06000F34 RID: 3892 RVA: 0x0003BC40 File Offset: 0x00039E40
			private int height
			{
				[CompilerGenerated]
				set
				{
					this.<height>k__BackingField = value;
				}
			}

			// Token: 0x06000F35 RID: 3893 RVA: 0x0003BC4C File Offset: 0x00039E4C
			public static UIRAtlasAllocator.Row Acquire(int offsetX, int offsetY, int width, int height)
			{
				UIRAtlasAllocator.Row row = UIRAtlasAllocator.Row.s_Pool.Get();
				row.offsetX = offsetX;
				row.offsetY = offsetY;
				row.width = width;
				row.height = height;
				row.Cursor = 0;
				return row;
			}

			// Token: 0x06000F36 RID: 3894 RVA: 0x0003BC91 File Offset: 0x00039E91
			public void Release()
			{
				UIRAtlasAllocator.Row.s_Pool.Release(this);
				this.offsetX = -1;
				this.offsetY = -1;
				this.width = -1;
				this.height = -1;
				this.Cursor = -1;
			}

			// Token: 0x040007C8 RID: 1992
			private static ObjectPool<UIRAtlasAllocator.Row> s_Pool = new ObjectPool<UIRAtlasAllocator.Row>(() => new UIRAtlasAllocator.Row(), 100);

			// Token: 0x040007CD RID: 1997
			public int Cursor;
		}

		// Token: 0x0200025C RID: 604
		private class AreaNode
		{
			// Token: 0x06000F3C RID: 3900 RVA: 0x0003BCF8 File Offset: 0x00039EF8
			public static UIRAtlasAllocator.AreaNode Acquire(RectInt rect)
			{
				UIRAtlasAllocator.AreaNode areaNode = UIRAtlasAllocator.AreaNode.s_Pool.Get();
				areaNode.rect = rect;
				areaNode.previous = null;
				areaNode.next = null;
				return areaNode;
			}

			// Token: 0x06000F3D RID: 3901 RVA: 0x0003BD2B File Offset: 0x00039F2B
			public void Release()
			{
				UIRAtlasAllocator.AreaNode.s_Pool.Release(this);
			}

			// Token: 0x06000F3E RID: 3902 RVA: 0x0003BD3C File Offset: 0x00039F3C
			public void RemoveFromChain()
			{
				bool flag = this.previous != null;
				if (flag)
				{
					this.previous.next = this.next;
				}
				bool flag2 = this.next != null;
				if (flag2)
				{
					this.next.previous = this.previous;
				}
				this.previous = null;
				this.next = null;
			}

			// Token: 0x06000F3F RID: 3903 RVA: 0x0003BD94 File Offset: 0x00039F94
			public void AddAfter(UIRAtlasAllocator.AreaNode previous)
			{
				Assert.IsNull<UIRAtlasAllocator.AreaNode>(this.previous);
				Assert.IsNull<UIRAtlasAllocator.AreaNode>(this.next);
				this.previous = previous;
				bool flag = previous != null;
				if (flag)
				{
					this.next = previous.next;
					previous.next = this;
				}
				bool flag2 = this.next != null;
				if (flag2)
				{
					this.next.previous = this;
				}
			}

			// Token: 0x040007CF RID: 1999
			private static ObjectPool<UIRAtlasAllocator.AreaNode> s_Pool = new ObjectPool<UIRAtlasAllocator.AreaNode>(() => new UIRAtlasAllocator.AreaNode(), 100);

			// Token: 0x040007D0 RID: 2000
			public RectInt rect;

			// Token: 0x040007D1 RID: 2001
			public UIRAtlasAllocator.AreaNode previous;

			// Token: 0x040007D2 RID: 2002
			public UIRAtlasAllocator.AreaNode next;
		}
	}
}
