using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020002A2 RID: 674
	internal struct StyleDataRef<T> : IEquatable<StyleDataRef<T>> where T : struct, IEquatable<T>, IStyleDataGroup<T>
	{
		// Token: 0x0600136D RID: 4973 RVA: 0x0005608C File Offset: 0x0005428C
		public StyleDataRef<T> Acquire()
		{
			this.m_Ref.Acquire();
			return this;
		}

		// Token: 0x0600136E RID: 4974 RVA: 0x000560B0 File Offset: 0x000542B0
		public void Release()
		{
			this.m_Ref.Release();
			this.m_Ref = null;
		}

		// Token: 0x0600136F RID: 4975 RVA: 0x000560C8 File Offset: 0x000542C8
		public void CopyFrom(StyleDataRef<T> other)
		{
			bool flag = this.m_Ref.refCount == 1;
			if (flag)
			{
				this.m_Ref.value.CopyFrom(ref other.m_Ref.value);
			}
			else
			{
				this.m_Ref.Release();
				this.m_Ref = other.m_Ref;
				this.m_Ref.Acquire();
			}
		}

		// Token: 0x06001370 RID: 4976 RVA: 0x00056134 File Offset: 0x00054334
		public readonly ref T Read()
		{
			return ref this.m_Ref.value;
		}

		// Token: 0x06001371 RID: 4977 RVA: 0x00056144 File Offset: 0x00054344
		public ref T Write()
		{
			bool flag = this.m_Ref.refCount == 1;
			ref T ptr;
			if (flag)
			{
				ptr = ref this.m_Ref.value;
			}
			else
			{
				StyleDataRef<T>.RefCounted @ref = this.m_Ref;
				this.m_Ref = this.m_Ref.Copy();
				@ref.Release();
				ptr = ref this.m_Ref.value;
			}
			return ref ptr;
		}

		// Token: 0x06001372 RID: 4978 RVA: 0x000561A0 File Offset: 0x000543A0
		public static StyleDataRef<T> Create()
		{
			return new StyleDataRef<T>
			{
				m_Ref = new StyleDataRef<T>.RefCounted()
			};
		}

		// Token: 0x06001373 RID: 4979 RVA: 0x000561C8 File Offset: 0x000543C8
		public override int GetHashCode()
		{
			return (this.m_Ref != null) ? this.m_Ref.value.GetHashCode() : 0;
		}

		// Token: 0x06001374 RID: 4980 RVA: 0x000561FC File Offset: 0x000543FC
		public static bool operator ==(StyleDataRef<T> lhs, StyleDataRef<T> rhs)
		{
			return lhs.m_Ref == rhs.m_Ref || lhs.m_Ref.value.Equals(rhs.m_Ref.value);
		}

		// Token: 0x06001375 RID: 4981 RVA: 0x00056240 File Offset: 0x00054440
		public bool Equals(StyleDataRef<T> other)
		{
			return other == this;
		}

		// Token: 0x06001376 RID: 4982 RVA: 0x00056260 File Offset: 0x00054460
		public override bool Equals(object obj)
		{
			bool flag;
			if (obj is StyleDataRef<T>)
			{
				StyleDataRef<T> styleDataRef = (StyleDataRef<T>)obj;
				flag = this.Equals(styleDataRef);
			}
			else
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x06001377 RID: 4983 RVA: 0x0005628C File Offset: 0x0005448C
		public bool ReferenceEquals(StyleDataRef<T> other)
		{
			return this.m_Ref == other.m_Ref;
		}

		// Token: 0x04000999 RID: 2457
		private StyleDataRef<T>.RefCounted m_Ref;

		// Token: 0x020002A3 RID: 675
		private class RefCounted
		{
			// Token: 0x170004D4 RID: 1236
			// (get) Token: 0x06001378 RID: 4984 RVA: 0x000562AC File Offset: 0x000544AC
			public int refCount
			{
				get
				{
					return this.m_RefCount;
				}
			}

			// Token: 0x06001379 RID: 4985 RVA: 0x000562B4 File Offset: 0x000544B4
			public RefCounted()
			{
				this.m_RefCount = 1;
				this.m_Id = (StyleDataRef<T>.RefCounted.m_NextId += 1U);
			}

			// Token: 0x0600137A RID: 4986 RVA: 0x000562D8 File Offset: 0x000544D8
			public void Acquire()
			{
				this.m_RefCount++;
			}

			// Token: 0x0600137B RID: 4987 RVA: 0x000562E8 File Offset: 0x000544E8
			public void Release()
			{
				this.m_RefCount--;
			}

			// Token: 0x0600137C RID: 4988 RVA: 0x000562FC File Offset: 0x000544FC
			public StyleDataRef<T>.RefCounted Copy()
			{
				return new StyleDataRef<T>.RefCounted
				{
					value = this.value.Copy()
				};
			}

			// Token: 0x0400099A RID: 2458
			private static uint m_NextId = 1U;

			// Token: 0x0400099B RID: 2459
			private int m_RefCount;

			// Token: 0x0400099C RID: 2460
			private readonly uint m_Id;

			// Token: 0x0400099D RID: 2461
			public T value;
		}
	}
}
