using System;
using System.Globalization;

namespace UnityEngine.UIElements
{
	// Token: 0x020002B4 RID: 692
	public struct TransformOrigin : IEquatable<TransformOrigin>
	{
		// Token: 0x0600140A RID: 5130 RVA: 0x0005780C File Offset: 0x00055A0C
		public TransformOrigin(Length x, Length y, float z)
		{
			this.m_X = x;
			this.m_Y = y;
			this.m_Z = z;
		}

		// Token: 0x0600140B RID: 5131 RVA: 0x00057824 File Offset: 0x00055A24
		public static TransformOrigin Initial()
		{
			return new TransformOrigin(Length.Percent(50f), Length.Percent(50f), 0f);
		}

		// Token: 0x170004EF RID: 1263
		// (get) Token: 0x0600140C RID: 5132 RVA: 0x00057854 File Offset: 0x00055A54
		// (set) Token: 0x0600140D RID: 5133 RVA: 0x0005785C File Offset: 0x00055A5C
		public Length x
		{
			get
			{
				return this.m_X;
			}
			set
			{
				this.m_X = value;
			}
		}

		// Token: 0x170004F0 RID: 1264
		// (get) Token: 0x0600140E RID: 5134 RVA: 0x00057865 File Offset: 0x00055A65
		// (set) Token: 0x0600140F RID: 5135 RVA: 0x0005786D File Offset: 0x00055A6D
		public Length y
		{
			get
			{
				return this.m_Y;
			}
			set
			{
				this.m_Y = value;
			}
		}

		// Token: 0x170004F1 RID: 1265
		// (get) Token: 0x06001410 RID: 5136 RVA: 0x00057876 File Offset: 0x00055A76
		public float z
		{
			get
			{
				return this.m_Z;
			}
		}

		// Token: 0x06001411 RID: 5137 RVA: 0x00057880 File Offset: 0x00055A80
		public static bool operator ==(TransformOrigin lhs, TransformOrigin rhs)
		{
			return lhs.m_X == rhs.m_X && lhs.m_Y == rhs.m_Y && lhs.m_Z == rhs.m_Z;
		}

		// Token: 0x06001412 RID: 5138 RVA: 0x000578CC File Offset: 0x00055ACC
		public static bool operator !=(TransformOrigin lhs, TransformOrigin rhs)
		{
			return !(lhs == rhs);
		}

		// Token: 0x06001413 RID: 5139 RVA: 0x000578E8 File Offset: 0x00055AE8
		public bool Equals(TransformOrigin other)
		{
			return other == this;
		}

		// Token: 0x06001414 RID: 5140 RVA: 0x00057908 File Offset: 0x00055B08
		public override bool Equals(object obj)
		{
			bool flag;
			if (obj is TransformOrigin)
			{
				TransformOrigin transformOrigin = (TransformOrigin)obj;
				flag = this.Equals(transformOrigin);
			}
			else
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x06001415 RID: 5141 RVA: 0x00057934 File Offset: 0x00055B34
		public override int GetHashCode()
		{
			return (this.m_X.GetHashCode() * 793) ^ (this.m_Y.GetHashCode() * 791) ^ (this.m_Z.GetHashCode() * 571);
		}

		// Token: 0x06001416 RID: 5142 RVA: 0x00057988 File Offset: 0x00055B88
		public override string ToString()
		{
			string text = this.m_Z.ToString(CultureInfo.InvariantCulture.NumberFormat);
			return string.Concat(new string[]
			{
				this.m_X.ToString(),
				" ",
				this.m_Y.ToString(),
				" ",
				text
			});
		}

		// Token: 0x040009BF RID: 2495
		private Length m_X;

		// Token: 0x040009C0 RID: 2496
		private Length m_Y;

		// Token: 0x040009C1 RID: 2497
		private float m_Z;
	}
}
