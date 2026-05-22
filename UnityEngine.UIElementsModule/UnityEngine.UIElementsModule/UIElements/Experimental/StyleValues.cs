using System;
using UnityEngine.UIElements.StyleSheets;

namespace UnityEngine.UIElements.Experimental
{
	// Token: 0x0200042D RID: 1069
	public struct StyleValues
	{
		// Token: 0x17000678 RID: 1656
		// (set) Token: 0x06001C57 RID: 7255 RVA: 0x00085A2E File Offset: 0x00083C2E
		public float top
		{
			set
			{
				this.SetValue(StylePropertyId.Top, value);
			}
		}

		// Token: 0x17000679 RID: 1657
		// (set) Token: 0x06001C58 RID: 7256 RVA: 0x00085A3E File Offset: 0x00083C3E
		public float left
		{
			set
			{
				this.SetValue(StylePropertyId.Left, value);
			}
		}

		// Token: 0x1700067A RID: 1658
		// (set) Token: 0x06001C59 RID: 7257 RVA: 0x00085A4E File Offset: 0x00083C4E
		public float width
		{
			set
			{
				this.SetValue(StylePropertyId.Width, value);
			}
		}

		// Token: 0x1700067B RID: 1659
		// (set) Token: 0x06001C5A RID: 7258 RVA: 0x00085A5E File Offset: 0x00083C5E
		public float height
		{
			set
			{
				this.SetValue(StylePropertyId.Height, value);
			}
		}

		// Token: 0x1700067C RID: 1660
		// (set) Token: 0x06001C5B RID: 7259 RVA: 0x00085A6E File Offset: 0x00083C6E
		public float right
		{
			set
			{
				this.SetValue(StylePropertyId.Right, value);
			}
		}

		// Token: 0x1700067D RID: 1661
		// (set) Token: 0x06001C5C RID: 7260 RVA: 0x00085A7E File Offset: 0x00083C7E
		public float bottom
		{
			set
			{
				this.SetValue(StylePropertyId.Bottom, value);
			}
		}

		// Token: 0x1700067E RID: 1662
		// (set) Token: 0x06001C5D RID: 7261 RVA: 0x00085A8E File Offset: 0x00083C8E
		public Color color
		{
			set
			{
				this.SetValue(StylePropertyId.Color, value);
			}
		}

		// Token: 0x1700067F RID: 1663
		// (set) Token: 0x06001C5E RID: 7262 RVA: 0x00085A9E File Offset: 0x00083C9E
		public Color backgroundColor
		{
			set
			{
				this.SetValue(StylePropertyId.BackgroundColor, value);
			}
		}

		// Token: 0x17000680 RID: 1664
		// (set) Token: 0x06001C5F RID: 7263 RVA: 0x00085AAE File Offset: 0x00083CAE
		public Color unityBackgroundImageTintColor
		{
			set
			{
				this.SetValue(StylePropertyId.UnityBackgroundImageTintColor, value);
			}
		}

		// Token: 0x17000681 RID: 1665
		// (set) Token: 0x06001C60 RID: 7264 RVA: 0x00085ABE File Offset: 0x00083CBE
		public Color borderColor
		{
			set
			{
				this.SetValue(StylePropertyId.BorderColor, value);
			}
		}

		// Token: 0x17000682 RID: 1666
		// (set) Token: 0x06001C61 RID: 7265 RVA: 0x00085ACE File Offset: 0x00083CCE
		public float marginLeft
		{
			set
			{
				this.SetValue(StylePropertyId.MarginLeft, value);
			}
		}

		// Token: 0x17000683 RID: 1667
		// (set) Token: 0x06001C62 RID: 7266 RVA: 0x00085ADE File Offset: 0x00083CDE
		public float marginTop
		{
			set
			{
				this.SetValue(StylePropertyId.MarginTop, value);
			}
		}

		// Token: 0x17000684 RID: 1668
		// (set) Token: 0x06001C63 RID: 7267 RVA: 0x00085AEE File Offset: 0x00083CEE
		public float marginRight
		{
			set
			{
				this.SetValue(StylePropertyId.MarginRight, value);
			}
		}

		// Token: 0x17000685 RID: 1669
		// (set) Token: 0x06001C64 RID: 7268 RVA: 0x00085AFE File Offset: 0x00083CFE
		public float marginBottom
		{
			set
			{
				this.SetValue(StylePropertyId.MarginBottom, value);
			}
		}

		// Token: 0x17000686 RID: 1670
		// (set) Token: 0x06001C65 RID: 7269 RVA: 0x00085B0E File Offset: 0x00083D0E
		public float paddingLeft
		{
			set
			{
				this.SetValue(StylePropertyId.PaddingLeft, value);
			}
		}

		// Token: 0x17000687 RID: 1671
		// (get) Token: 0x06001C66 RID: 7270 RVA: 0x00085B20 File Offset: 0x00083D20
		// (set) Token: 0x06001C67 RID: 7271 RVA: 0x00085B4A File Offset: 0x00083D4A
		public float paddingTop
		{
			get
			{
				return this.Values().GetStyleFloat(StylePropertyId.PaddingTop).value;
			}
			set
			{
				this.SetValue(StylePropertyId.PaddingTop, value);
			}
		}

		// Token: 0x17000688 RID: 1672
		// (set) Token: 0x06001C68 RID: 7272 RVA: 0x00085B5A File Offset: 0x00083D5A
		public float paddingRight
		{
			set
			{
				this.SetValue(StylePropertyId.PaddingRight, value);
			}
		}

		// Token: 0x17000689 RID: 1673
		// (set) Token: 0x06001C69 RID: 7273 RVA: 0x00085B6A File Offset: 0x00083D6A
		public float paddingBottom
		{
			set
			{
				this.SetValue(StylePropertyId.PaddingBottom, value);
			}
		}

		// Token: 0x1700068A RID: 1674
		// (set) Token: 0x06001C6A RID: 7274 RVA: 0x00085B7A File Offset: 0x00083D7A
		public float borderLeftWidth
		{
			set
			{
				this.SetValue(StylePropertyId.BorderLeftWidth, value);
			}
		}

		// Token: 0x1700068B RID: 1675
		// (set) Token: 0x06001C6B RID: 7275 RVA: 0x00085B8A File Offset: 0x00083D8A
		public float borderRightWidth
		{
			set
			{
				this.SetValue(StylePropertyId.BorderRightWidth, value);
			}
		}

		// Token: 0x1700068C RID: 1676
		// (set) Token: 0x06001C6C RID: 7276 RVA: 0x00085B9A File Offset: 0x00083D9A
		public float borderTopWidth
		{
			set
			{
				this.SetValue(StylePropertyId.BorderTopWidth, value);
			}
		}

		// Token: 0x1700068D RID: 1677
		// (set) Token: 0x06001C6D RID: 7277 RVA: 0x00085BAA File Offset: 0x00083DAA
		public float borderBottomWidth
		{
			set
			{
				this.SetValue(StylePropertyId.BorderBottomWidth, value);
			}
		}

		// Token: 0x1700068E RID: 1678
		// (set) Token: 0x06001C6E RID: 7278 RVA: 0x00085BBA File Offset: 0x00083DBA
		public float borderTopLeftRadius
		{
			set
			{
				this.SetValue(StylePropertyId.BorderTopLeftRadius, value);
			}
		}

		// Token: 0x1700068F RID: 1679
		// (set) Token: 0x06001C6F RID: 7279 RVA: 0x00085BCA File Offset: 0x00083DCA
		public float borderTopRightRadius
		{
			set
			{
				this.SetValue(StylePropertyId.BorderTopRightRadius, value);
			}
		}

		// Token: 0x17000690 RID: 1680
		// (set) Token: 0x06001C70 RID: 7280 RVA: 0x00085BDA File Offset: 0x00083DDA
		public float borderBottomLeftRadius
		{
			set
			{
				this.SetValue(StylePropertyId.BorderBottomLeftRadius, value);
			}
		}

		// Token: 0x17000691 RID: 1681
		// (set) Token: 0x06001C71 RID: 7281 RVA: 0x00085BEA File Offset: 0x00083DEA
		public float borderBottomRightRadius
		{
			set
			{
				this.SetValue(StylePropertyId.BorderBottomRightRadius, value);
			}
		}

		// Token: 0x17000692 RID: 1682
		// (set) Token: 0x06001C72 RID: 7282 RVA: 0x00085BFA File Offset: 0x00083DFA
		public float opacity
		{
			set
			{
				this.SetValue(StylePropertyId.Opacity, value);
			}
		}

		// Token: 0x17000693 RID: 1683
		// (set) Token: 0x06001C73 RID: 7283 RVA: 0x00085C0A File Offset: 0x00083E0A
		public float flexGrow
		{
			set
			{
				this.SetValue(StylePropertyId.FlexGrow, value);
			}
		}

		// Token: 0x17000694 RID: 1684
		// (set) Token: 0x06001C74 RID: 7284 RVA: 0x00085C0A File Offset: 0x00083E0A
		public float flexShrink
		{
			set
			{
				this.SetValue(StylePropertyId.FlexGrow, value);
			}
		}

		// Token: 0x06001C75 RID: 7285 RVA: 0x00085C1C File Offset: 0x00083E1C
		internal void SetValue(StylePropertyId id, float value)
		{
			StyleValue styleValue = default(StyleValue);
			styleValue.id = id;
			styleValue.number = value;
			this.Values().SetStyleValue(styleValue);
		}

		// Token: 0x06001C76 RID: 7286 RVA: 0x00085C50 File Offset: 0x00083E50
		internal void SetValue(StylePropertyId id, Color value)
		{
			StyleValue styleValue = default(StyleValue);
			styleValue.id = id;
			styleValue.color = value;
			this.Values().SetStyleValue(styleValue);
		}

		// Token: 0x06001C77 RID: 7287 RVA: 0x00085C84 File Offset: 0x00083E84
		internal StyleValueCollection Values()
		{
			bool flag = this.m_StyleValues == null;
			if (flag)
			{
				this.m_StyleValues = new StyleValueCollection();
			}
			return this.m_StyleValues;
		}

		// Token: 0x0400101F RID: 4127
		internal StyleValueCollection m_StyleValues;
	}
}
