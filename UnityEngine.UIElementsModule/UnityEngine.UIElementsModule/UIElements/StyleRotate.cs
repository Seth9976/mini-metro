using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020002AA RID: 682
	public struct StyleRotate : IStyleValue<Rotate>, IEquatable<StyleRotate>
	{
		// Token: 0x170004E1 RID: 1249
		// (get) Token: 0x060013C1 RID: 5057 RVA: 0x00056BE8 File Offset: 0x00054DE8
		public Rotate value
		{
			get
			{
				StyleKeyword keyword = this.m_Keyword;
				if (!true)
				{
				}
				Rotate rotate;
				switch (keyword)
				{
				case StyleKeyword.Undefined:
					rotate = this.m_Value;
					goto IL_004F;
				case StyleKeyword.Null:
					rotate = Rotate.None();
					goto IL_004F;
				case StyleKeyword.None:
					rotate = Rotate.None();
					goto IL_004F;
				case StyleKeyword.Initial:
					rotate = Rotate.Initial();
					goto IL_004F;
				}
				throw new NotImplementedException();
				IL_004F:
				if (!true)
				{
				}
				return rotate;
			}
		}

		// Token: 0x170004E2 RID: 1250
		// (get) Token: 0x060013C2 RID: 5058 RVA: 0x00056C50 File Offset: 0x00054E50
		public StyleKeyword keyword
		{
			get
			{
				return this.m_Keyword;
			}
		}

		// Token: 0x060013C3 RID: 5059 RVA: 0x00056C68 File Offset: 0x00054E68
		public StyleRotate(StyleKeyword keyword)
		{
			this = new StyleRotate(default(Rotate), keyword);
		}

		// Token: 0x060013C4 RID: 5060 RVA: 0x00056C87 File Offset: 0x00054E87
		internal StyleRotate(Rotate v, StyleKeyword keyword)
		{
			this.m_Keyword = keyword;
			this.m_Value = v;
		}

		// Token: 0x060013C5 RID: 5061 RVA: 0x00056C98 File Offset: 0x00054E98
		public static bool operator ==(StyleRotate lhs, StyleRotate rhs)
		{
			return lhs.m_Keyword == rhs.m_Keyword && lhs.m_Value == rhs.m_Value;
		}

		// Token: 0x060013C6 RID: 5062 RVA: 0x00056CCC File Offset: 0x00054ECC
		public static implicit operator StyleRotate(StyleKeyword keyword)
		{
			return new StyleRotate(keyword);
		}

		// Token: 0x060013C7 RID: 5063 RVA: 0x00056CE4 File Offset: 0x00054EE4
		public bool Equals(StyleRotate other)
		{
			return other == this;
		}

		// Token: 0x060013C8 RID: 5064 RVA: 0x00056D04 File Offset: 0x00054F04
		public override bool Equals(object obj)
		{
			bool flag;
			if (obj is StyleRotate)
			{
				StyleRotate styleRotate = (StyleRotate)obj;
				flag = this.Equals(styleRotate);
			}
			else
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x060013C9 RID: 5065 RVA: 0x00056D30 File Offset: 0x00054F30
		public override int GetHashCode()
		{
			return (this.m_Value.GetHashCode() * 397) ^ (int)this.m_Keyword;
		}

		// Token: 0x060013CA RID: 5066 RVA: 0x00056D64 File Offset: 0x00054F64
		public override string ToString()
		{
			return this.DebugString<Rotate>();
		}

		// Token: 0x040009AA RID: 2474
		private Rotate m_Value;

		// Token: 0x040009AB RID: 2475
		private StyleKeyword m_Keyword;
	}
}
