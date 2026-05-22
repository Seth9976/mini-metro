using System;
using Unity.Collections.LowLevel.Unsafe;

namespace UnityEngine.UIElements
{
	// Token: 0x020002A4 RID: 676
	public struct StyleEnum<T> : IStyleValue<T>, IEquatable<StyleEnum<T>> where T : struct, IConvertible
	{
		// Token: 0x170004D5 RID: 1237
		// (get) Token: 0x0600137E RID: 4990 RVA: 0x00056334 File Offset: 0x00054534
		public T value
		{
			get
			{
				return (this.m_Keyword == StyleKeyword.Undefined) ? this.m_Value : default(T);
			}
		}

		// Token: 0x170004D6 RID: 1238
		// (get) Token: 0x0600137F RID: 4991 RVA: 0x00056360 File Offset: 0x00054560
		public StyleKeyword keyword
		{
			get
			{
				return this.m_Keyword;
			}
		}

		// Token: 0x06001380 RID: 4992 RVA: 0x00056378 File Offset: 0x00054578
		public StyleEnum(T v)
		{
			this = new StyleEnum<T>(v, StyleKeyword.Undefined);
		}

		// Token: 0x06001381 RID: 4993 RVA: 0x00056384 File Offset: 0x00054584
		public StyleEnum(StyleKeyword keyword)
		{
			this = new StyleEnum<T>(default(T), keyword);
		}

		// Token: 0x06001382 RID: 4994 RVA: 0x000563A3 File Offset: 0x000545A3
		internal StyleEnum(T v, StyleKeyword keyword)
		{
			this.m_Keyword = keyword;
			this.m_Value = v;
		}

		// Token: 0x06001383 RID: 4995 RVA: 0x000563B4 File Offset: 0x000545B4
		public static bool operator ==(StyleEnum<T> lhs, StyleEnum<T> rhs)
		{
			return lhs.m_Keyword == rhs.m_Keyword && UnsafeUtility.EnumEquals<T>(lhs.m_Value, rhs.m_Value);
		}

		// Token: 0x06001384 RID: 4996 RVA: 0x000563E8 File Offset: 0x000545E8
		public static bool operator !=(StyleEnum<T> lhs, StyleEnum<T> rhs)
		{
			return !(lhs == rhs);
		}

		// Token: 0x06001385 RID: 4997 RVA: 0x00056404 File Offset: 0x00054604
		public static implicit operator StyleEnum<T>(StyleKeyword keyword)
		{
			return new StyleEnum<T>(keyword);
		}

		// Token: 0x06001386 RID: 4998 RVA: 0x0005641C File Offset: 0x0005461C
		public static implicit operator StyleEnum<T>(T v)
		{
			return new StyleEnum<T>(v);
		}

		// Token: 0x06001387 RID: 4999 RVA: 0x00056434 File Offset: 0x00054634
		public bool Equals(StyleEnum<T> other)
		{
			return other == this;
		}

		// Token: 0x06001388 RID: 5000 RVA: 0x00056454 File Offset: 0x00054654
		public override bool Equals(object obj)
		{
			bool flag;
			if (obj is StyleEnum<T>)
			{
				StyleEnum<T> styleEnum = (StyleEnum<T>)obj;
				flag = this.Equals(styleEnum);
			}
			else
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x06001389 RID: 5001 RVA: 0x00056480 File Offset: 0x00054680
		public override int GetHashCode()
		{
			return (UnsafeUtility.EnumToInt<T>(this.m_Value) * 397) ^ (int)this.m_Keyword;
		}

		// Token: 0x0600138A RID: 5002 RVA: 0x000564AC File Offset: 0x000546AC
		public override string ToString()
		{
			return this.DebugString<T>();
		}

		// Token: 0x0400099E RID: 2462
		private T m_Value;

		// Token: 0x0400099F RID: 2463
		private StyleKeyword m_Keyword;
	}
}
