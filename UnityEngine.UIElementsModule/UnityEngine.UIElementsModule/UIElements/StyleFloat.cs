using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020002A5 RID: 677
	public struct StyleFloat : IStyleValue<float>, IEquatable<StyleFloat>
	{
		// Token: 0x170004D7 RID: 1239
		// (get) Token: 0x0600138B RID: 5003 RVA: 0x000564D0 File Offset: 0x000546D0
		public float value
		{
			get
			{
				return (this.m_Keyword == StyleKeyword.Undefined) ? this.m_Value : 0f;
			}
		}

		// Token: 0x170004D8 RID: 1240
		// (get) Token: 0x0600138C RID: 5004 RVA: 0x000564F8 File Offset: 0x000546F8
		public StyleKeyword keyword
		{
			get
			{
				return this.m_Keyword;
			}
		}

		// Token: 0x0600138D RID: 5005 RVA: 0x00056510 File Offset: 0x00054710
		public StyleFloat(float v)
		{
			this = new StyleFloat(v, StyleKeyword.Undefined);
		}

		// Token: 0x0600138E RID: 5006 RVA: 0x0005651C File Offset: 0x0005471C
		public StyleFloat(StyleKeyword keyword)
		{
			this = new StyleFloat(0f, keyword);
		}

		// Token: 0x0600138F RID: 5007 RVA: 0x0005652C File Offset: 0x0005472C
		internal StyleFloat(float v, StyleKeyword keyword)
		{
			this.m_Keyword = keyword;
			this.m_Value = v;
		}

		// Token: 0x06001390 RID: 5008 RVA: 0x00056540 File Offset: 0x00054740
		public static bool operator ==(StyleFloat lhs, StyleFloat rhs)
		{
			return lhs.m_Keyword == rhs.m_Keyword && lhs.m_Value == rhs.m_Value;
		}

		// Token: 0x06001391 RID: 5009 RVA: 0x00056574 File Offset: 0x00054774
		public static implicit operator StyleFloat(StyleKeyword keyword)
		{
			return new StyleFloat(keyword);
		}

		// Token: 0x06001392 RID: 5010 RVA: 0x0005658C File Offset: 0x0005478C
		public static implicit operator StyleFloat(float v)
		{
			return new StyleFloat(v);
		}

		// Token: 0x06001393 RID: 5011 RVA: 0x000565A4 File Offset: 0x000547A4
		public bool Equals(StyleFloat other)
		{
			return other == this;
		}

		// Token: 0x06001394 RID: 5012 RVA: 0x000565C4 File Offset: 0x000547C4
		public override bool Equals(object obj)
		{
			bool flag;
			if (obj is StyleFloat)
			{
				StyleFloat styleFloat = (StyleFloat)obj;
				flag = this.Equals(styleFloat);
			}
			else
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x06001395 RID: 5013 RVA: 0x000565F0 File Offset: 0x000547F0
		public override int GetHashCode()
		{
			return (this.m_Value.GetHashCode() * 397) ^ (int)this.m_Keyword;
		}

		// Token: 0x06001396 RID: 5014 RVA: 0x0005661C File Offset: 0x0005481C
		public override string ToString()
		{
			return this.DebugString<float>();
		}

		// Token: 0x040009A0 RID: 2464
		private float m_Value;

		// Token: 0x040009A1 RID: 2465
		private StyleKeyword m_Keyword;
	}
}
