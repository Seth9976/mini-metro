using System;
using System.Collections.Generic;

namespace UnityEngine.UIElements.StyleSheets
{
	// Token: 0x020003FC RID: 1020
	internal static class InitialStyle
	{
		// Token: 0x06001AEE RID: 6894 RVA: 0x0007B288 File Offset: 0x00079488
		public static ref ComputedStyle Get()
		{
			return ref InitialStyle.s_InitialStyle;
		}

		// Token: 0x06001AEF RID: 6895 RVA: 0x0007B2A0 File Offset: 0x000794A0
		public static ComputedStyle Acquire()
		{
			return InitialStyle.s_InitialStyle.Acquire();
		}

		// Token: 0x06001AF0 RID: 6896 RVA: 0x0007B2BC File Offset: 0x000794BC
		static InitialStyle()
		{
			InitialStyle.s_InitialStyle.layoutData.Write().alignContent = Align.FlexStart;
			InitialStyle.s_InitialStyle.layoutData.Write().alignItems = Align.Stretch;
			InitialStyle.s_InitialStyle.layoutData.Write().alignSelf = Align.Auto;
			InitialStyle.s_InitialStyle.visualData.Write().backgroundColor = Color.clear;
			InitialStyle.s_InitialStyle.visualData.Write().backgroundImage = default(Background);
			InitialStyle.s_InitialStyle.visualData.Write().backgroundPositionX = BackgroundPosition.Initial();
			InitialStyle.s_InitialStyle.visualData.Write().backgroundPositionY = BackgroundPosition.Initial();
			InitialStyle.s_InitialStyle.visualData.Write().backgroundRepeat = BackgroundRepeat.Initial();
			InitialStyle.s_InitialStyle.visualData.Write().backgroundSize = BackgroundSize.Initial();
			InitialStyle.s_InitialStyle.visualData.Write().borderBottomColor = Color.clear;
			InitialStyle.s_InitialStyle.visualData.Write().borderBottomLeftRadius = 0f;
			InitialStyle.s_InitialStyle.visualData.Write().borderBottomRightRadius = 0f;
			InitialStyle.s_InitialStyle.layoutData.Write().borderBottomWidth = 0f;
			InitialStyle.s_InitialStyle.visualData.Write().borderLeftColor = Color.clear;
			InitialStyle.s_InitialStyle.layoutData.Write().borderLeftWidth = 0f;
			InitialStyle.s_InitialStyle.visualData.Write().borderRightColor = Color.clear;
			InitialStyle.s_InitialStyle.layoutData.Write().borderRightWidth = 0f;
			InitialStyle.s_InitialStyle.visualData.Write().borderTopColor = Color.clear;
			InitialStyle.s_InitialStyle.visualData.Write().borderTopLeftRadius = 0f;
			InitialStyle.s_InitialStyle.visualData.Write().borderTopRightRadius = 0f;
			InitialStyle.s_InitialStyle.layoutData.Write().borderTopWidth = 0f;
			InitialStyle.s_InitialStyle.layoutData.Write().bottom = StyleKeyword.Auto.ToLength();
			InitialStyle.s_InitialStyle.inheritedData.Write().color = Color.black;
			InitialStyle.s_InitialStyle.rareData.Write().cursor = default(Cursor);
			InitialStyle.s_InitialStyle.layoutData.Write().display = DisplayStyle.Flex;
			InitialStyle.s_InitialStyle.layoutData.Write().flexBasis = StyleKeyword.Auto.ToLength();
			InitialStyle.s_InitialStyle.layoutData.Write().flexDirection = FlexDirection.Column;
			InitialStyle.s_InitialStyle.layoutData.Write().flexGrow = 0f;
			InitialStyle.s_InitialStyle.layoutData.Write().flexShrink = 1f;
			InitialStyle.s_InitialStyle.layoutData.Write().flexWrap = Wrap.NoWrap;
			InitialStyle.s_InitialStyle.inheritedData.Write().fontSize = 0f;
			InitialStyle.s_InitialStyle.layoutData.Write().height = StyleKeyword.Auto.ToLength();
			InitialStyle.s_InitialStyle.layoutData.Write().justifyContent = Justify.FlexStart;
			InitialStyle.s_InitialStyle.layoutData.Write().left = StyleKeyword.Auto.ToLength();
			InitialStyle.s_InitialStyle.inheritedData.Write().letterSpacing = 0f;
			InitialStyle.s_InitialStyle.layoutData.Write().marginBottom = 0f;
			InitialStyle.s_InitialStyle.layoutData.Write().marginLeft = 0f;
			InitialStyle.s_InitialStyle.layoutData.Write().marginRight = 0f;
			InitialStyle.s_InitialStyle.layoutData.Write().marginTop = 0f;
			InitialStyle.s_InitialStyle.layoutData.Write().maxHeight = StyleKeyword.None.ToLength();
			InitialStyle.s_InitialStyle.layoutData.Write().maxWidth = StyleKeyword.None.ToLength();
			InitialStyle.s_InitialStyle.layoutData.Write().minHeight = StyleKeyword.Auto.ToLength();
			InitialStyle.s_InitialStyle.layoutData.Write().minWidth = StyleKeyword.Auto.ToLength();
			InitialStyle.s_InitialStyle.visualData.Write().opacity = 1f;
			InitialStyle.s_InitialStyle.visualData.Write().overflow = OverflowInternal.Visible;
			InitialStyle.s_InitialStyle.layoutData.Write().paddingBottom = 0f;
			InitialStyle.s_InitialStyle.layoutData.Write().paddingLeft = 0f;
			InitialStyle.s_InitialStyle.layoutData.Write().paddingRight = 0f;
			InitialStyle.s_InitialStyle.layoutData.Write().paddingTop = 0f;
			InitialStyle.s_InitialStyle.layoutData.Write().position = Position.Relative;
			InitialStyle.s_InitialStyle.layoutData.Write().right = StyleKeyword.Auto.ToLength();
			InitialStyle.s_InitialStyle.transformData.Write().rotate = StyleKeyword.None.ToRotate();
			InitialStyle.s_InitialStyle.transformData.Write().scale = StyleKeyword.None.ToScale();
			InitialStyle.s_InitialStyle.rareData.Write().textOverflow = TextOverflow.Clip;
			InitialStyle.s_InitialStyle.inheritedData.Write().textShadow = default(TextShadow);
			InitialStyle.s_InitialStyle.layoutData.Write().top = StyleKeyword.Auto.ToLength();
			InitialStyle.s_InitialStyle.transformData.Write().transformOrigin = TransformOrigin.Initial();
			InitialStyle.s_InitialStyle.transitionData.Write().transitionDelay = new List<TimeValue> { 0f };
			InitialStyle.s_InitialStyle.transitionData.Write().transitionDuration = new List<TimeValue> { 0f };
			InitialStyle.s_InitialStyle.transitionData.Write().transitionProperty = new List<StylePropertyName> { "all" };
			InitialStyle.s_InitialStyle.transitionData.Write().transitionTimingFunction = new List<EasingFunction> { EasingMode.Ease };
			InitialStyle.s_InitialStyle.transformData.Write().translate = StyleKeyword.None.ToTranslate();
			InitialStyle.s_InitialStyle.rareData.Write().unityBackgroundImageTintColor = Color.white;
			InitialStyle.s_InitialStyle.inheritedData.Write().unityFont = null;
			InitialStyle.s_InitialStyle.inheritedData.Write().unityFontDefinition = default(FontDefinition);
			InitialStyle.s_InitialStyle.inheritedData.Write().unityFontStyleAndWeight = FontStyle.Normal;
			InitialStyle.s_InitialStyle.rareData.Write().unityOverflowClipBox = OverflowClipBox.PaddingBox;
			InitialStyle.s_InitialStyle.inheritedData.Write().unityParagraphSpacing = 0f;
			InitialStyle.s_InitialStyle.rareData.Write().unitySliceBottom = 0;
			InitialStyle.s_InitialStyle.rareData.Write().unitySliceLeft = 0;
			InitialStyle.s_InitialStyle.rareData.Write().unitySliceRight = 0;
			InitialStyle.s_InitialStyle.rareData.Write().unitySliceScale = 1f;
			InitialStyle.s_InitialStyle.rareData.Write().unitySliceTop = 0;
			InitialStyle.s_InitialStyle.inheritedData.Write().unityTextAlign = TextAnchor.UpperLeft;
			InitialStyle.s_InitialStyle.inheritedData.Write().unityTextOutlineColor = Color.clear;
			InitialStyle.s_InitialStyle.inheritedData.Write().unityTextOutlineWidth = 0f;
			InitialStyle.s_InitialStyle.rareData.Write().unityTextOverflowPosition = TextOverflowPosition.End;
			InitialStyle.s_InitialStyle.inheritedData.Write().visibility = Visibility.Visible;
			InitialStyle.s_InitialStyle.inheritedData.Write().whiteSpace = WhiteSpace.Normal;
			InitialStyle.s_InitialStyle.layoutData.Write().width = StyleKeyword.Auto.ToLength();
			InitialStyle.s_InitialStyle.inheritedData.Write().wordSpacing = 0f;
		}

		// Token: 0x1700060E RID: 1550
		// (get) Token: 0x06001AF1 RID: 6897 RVA: 0x0007BB0B File Offset: 0x00079D0B
		public static Align alignContent
		{
			get
			{
				return InitialStyle.s_InitialStyle.layoutData.Read().alignContent;
			}
		}

		// Token: 0x1700060F RID: 1551
		// (get) Token: 0x06001AF2 RID: 6898 RVA: 0x0007BB21 File Offset: 0x00079D21
		public static Align alignItems
		{
			get
			{
				return InitialStyle.s_InitialStyle.layoutData.Read().alignItems;
			}
		}

		// Token: 0x17000610 RID: 1552
		// (get) Token: 0x06001AF3 RID: 6899 RVA: 0x0007BB37 File Offset: 0x00079D37
		public static Align alignSelf
		{
			get
			{
				return InitialStyle.s_InitialStyle.layoutData.Read().alignSelf;
			}
		}

		// Token: 0x17000611 RID: 1553
		// (get) Token: 0x06001AF4 RID: 6900 RVA: 0x0007BB4D File Offset: 0x00079D4D
		public static Color backgroundColor
		{
			get
			{
				return InitialStyle.s_InitialStyle.visualData.Read().backgroundColor;
			}
		}

		// Token: 0x17000612 RID: 1554
		// (get) Token: 0x06001AF5 RID: 6901 RVA: 0x0007BB63 File Offset: 0x00079D63
		public static Background backgroundImage
		{
			get
			{
				return InitialStyle.s_InitialStyle.visualData.Read().backgroundImage;
			}
		}

		// Token: 0x17000613 RID: 1555
		// (get) Token: 0x06001AF6 RID: 6902 RVA: 0x0007BB79 File Offset: 0x00079D79
		public static BackgroundPosition backgroundPositionX
		{
			get
			{
				return InitialStyle.s_InitialStyle.visualData.Read().backgroundPositionX;
			}
		}

		// Token: 0x17000614 RID: 1556
		// (get) Token: 0x06001AF7 RID: 6903 RVA: 0x0007BB8F File Offset: 0x00079D8F
		public static BackgroundPosition backgroundPositionY
		{
			get
			{
				return InitialStyle.s_InitialStyle.visualData.Read().backgroundPositionY;
			}
		}

		// Token: 0x17000615 RID: 1557
		// (get) Token: 0x06001AF8 RID: 6904 RVA: 0x0007BBA5 File Offset: 0x00079DA5
		public static BackgroundRepeat backgroundRepeat
		{
			get
			{
				return InitialStyle.s_InitialStyle.visualData.Read().backgroundRepeat;
			}
		}

		// Token: 0x17000616 RID: 1558
		// (get) Token: 0x06001AF9 RID: 6905 RVA: 0x0007BBBB File Offset: 0x00079DBB
		public static BackgroundSize backgroundSize
		{
			get
			{
				return InitialStyle.s_InitialStyle.visualData.Read().backgroundSize;
			}
		}

		// Token: 0x17000617 RID: 1559
		// (get) Token: 0x06001AFA RID: 6906 RVA: 0x0007BBD1 File Offset: 0x00079DD1
		public static Color borderBottomColor
		{
			get
			{
				return InitialStyle.s_InitialStyle.visualData.Read().borderBottomColor;
			}
		}

		// Token: 0x17000618 RID: 1560
		// (get) Token: 0x06001AFB RID: 6907 RVA: 0x0007BBE7 File Offset: 0x00079DE7
		public static Length borderBottomLeftRadius
		{
			get
			{
				return InitialStyle.s_InitialStyle.visualData.Read().borderBottomLeftRadius;
			}
		}

		// Token: 0x17000619 RID: 1561
		// (get) Token: 0x06001AFC RID: 6908 RVA: 0x0007BBFD File Offset: 0x00079DFD
		public static Length borderBottomRightRadius
		{
			get
			{
				return InitialStyle.s_InitialStyle.visualData.Read().borderBottomRightRadius;
			}
		}

		// Token: 0x1700061A RID: 1562
		// (get) Token: 0x06001AFD RID: 6909 RVA: 0x0007BC13 File Offset: 0x00079E13
		public static float borderBottomWidth
		{
			get
			{
				return InitialStyle.s_InitialStyle.layoutData.Read().borderBottomWidth;
			}
		}

		// Token: 0x1700061B RID: 1563
		// (get) Token: 0x06001AFE RID: 6910 RVA: 0x0007BC29 File Offset: 0x00079E29
		public static Color borderLeftColor
		{
			get
			{
				return InitialStyle.s_InitialStyle.visualData.Read().borderLeftColor;
			}
		}

		// Token: 0x1700061C RID: 1564
		// (get) Token: 0x06001AFF RID: 6911 RVA: 0x0007BC3F File Offset: 0x00079E3F
		public static float borderLeftWidth
		{
			get
			{
				return InitialStyle.s_InitialStyle.layoutData.Read().borderLeftWidth;
			}
		}

		// Token: 0x1700061D RID: 1565
		// (get) Token: 0x06001B00 RID: 6912 RVA: 0x0007BC55 File Offset: 0x00079E55
		public static Color borderRightColor
		{
			get
			{
				return InitialStyle.s_InitialStyle.visualData.Read().borderRightColor;
			}
		}

		// Token: 0x1700061E RID: 1566
		// (get) Token: 0x06001B01 RID: 6913 RVA: 0x0007BC6B File Offset: 0x00079E6B
		public static float borderRightWidth
		{
			get
			{
				return InitialStyle.s_InitialStyle.layoutData.Read().borderRightWidth;
			}
		}

		// Token: 0x1700061F RID: 1567
		// (get) Token: 0x06001B02 RID: 6914 RVA: 0x0007BC81 File Offset: 0x00079E81
		public static Color borderTopColor
		{
			get
			{
				return InitialStyle.s_InitialStyle.visualData.Read().borderTopColor;
			}
		}

		// Token: 0x17000620 RID: 1568
		// (get) Token: 0x06001B03 RID: 6915 RVA: 0x0007BC97 File Offset: 0x00079E97
		public static Length borderTopLeftRadius
		{
			get
			{
				return InitialStyle.s_InitialStyle.visualData.Read().borderTopLeftRadius;
			}
		}

		// Token: 0x17000621 RID: 1569
		// (get) Token: 0x06001B04 RID: 6916 RVA: 0x0007BCAD File Offset: 0x00079EAD
		public static Length borderTopRightRadius
		{
			get
			{
				return InitialStyle.s_InitialStyle.visualData.Read().borderTopRightRadius;
			}
		}

		// Token: 0x17000622 RID: 1570
		// (get) Token: 0x06001B05 RID: 6917 RVA: 0x0007BCC3 File Offset: 0x00079EC3
		public static float borderTopWidth
		{
			get
			{
				return InitialStyle.s_InitialStyle.layoutData.Read().borderTopWidth;
			}
		}

		// Token: 0x17000623 RID: 1571
		// (get) Token: 0x06001B06 RID: 6918 RVA: 0x0007BCD9 File Offset: 0x00079ED9
		public static Length bottom
		{
			get
			{
				return InitialStyle.s_InitialStyle.layoutData.Read().bottom;
			}
		}

		// Token: 0x17000624 RID: 1572
		// (get) Token: 0x06001B07 RID: 6919 RVA: 0x0007BCEF File Offset: 0x00079EEF
		public static Color color
		{
			get
			{
				return InitialStyle.s_InitialStyle.inheritedData.Read().color;
			}
		}

		// Token: 0x17000625 RID: 1573
		// (get) Token: 0x06001B08 RID: 6920 RVA: 0x0007BD05 File Offset: 0x00079F05
		public static Cursor cursor
		{
			get
			{
				return InitialStyle.s_InitialStyle.rareData.Read().cursor;
			}
		}

		// Token: 0x17000626 RID: 1574
		// (get) Token: 0x06001B09 RID: 6921 RVA: 0x0007BD1B File Offset: 0x00079F1B
		public static DisplayStyle display
		{
			get
			{
				return InitialStyle.s_InitialStyle.layoutData.Read().display;
			}
		}

		// Token: 0x17000627 RID: 1575
		// (get) Token: 0x06001B0A RID: 6922 RVA: 0x0007BD31 File Offset: 0x00079F31
		public static Length flexBasis
		{
			get
			{
				return InitialStyle.s_InitialStyle.layoutData.Read().flexBasis;
			}
		}

		// Token: 0x17000628 RID: 1576
		// (get) Token: 0x06001B0B RID: 6923 RVA: 0x0007BD47 File Offset: 0x00079F47
		public static FlexDirection flexDirection
		{
			get
			{
				return InitialStyle.s_InitialStyle.layoutData.Read().flexDirection;
			}
		}

		// Token: 0x17000629 RID: 1577
		// (get) Token: 0x06001B0C RID: 6924 RVA: 0x0007BD5D File Offset: 0x00079F5D
		public static float flexGrow
		{
			get
			{
				return InitialStyle.s_InitialStyle.layoutData.Read().flexGrow;
			}
		}

		// Token: 0x1700062A RID: 1578
		// (get) Token: 0x06001B0D RID: 6925 RVA: 0x0007BD73 File Offset: 0x00079F73
		public static float flexShrink
		{
			get
			{
				return InitialStyle.s_InitialStyle.layoutData.Read().flexShrink;
			}
		}

		// Token: 0x1700062B RID: 1579
		// (get) Token: 0x06001B0E RID: 6926 RVA: 0x0007BD89 File Offset: 0x00079F89
		public static Wrap flexWrap
		{
			get
			{
				return InitialStyle.s_InitialStyle.layoutData.Read().flexWrap;
			}
		}

		// Token: 0x1700062C RID: 1580
		// (get) Token: 0x06001B0F RID: 6927 RVA: 0x0007BD9F File Offset: 0x00079F9F
		public static Length fontSize
		{
			get
			{
				return InitialStyle.s_InitialStyle.inheritedData.Read().fontSize;
			}
		}

		// Token: 0x1700062D RID: 1581
		// (get) Token: 0x06001B10 RID: 6928 RVA: 0x0007BDB5 File Offset: 0x00079FB5
		public static Length height
		{
			get
			{
				return InitialStyle.s_InitialStyle.layoutData.Read().height;
			}
		}

		// Token: 0x1700062E RID: 1582
		// (get) Token: 0x06001B11 RID: 6929 RVA: 0x0007BDCB File Offset: 0x00079FCB
		public static Justify justifyContent
		{
			get
			{
				return InitialStyle.s_InitialStyle.layoutData.Read().justifyContent;
			}
		}

		// Token: 0x1700062F RID: 1583
		// (get) Token: 0x06001B12 RID: 6930 RVA: 0x0007BDE1 File Offset: 0x00079FE1
		public static Length left
		{
			get
			{
				return InitialStyle.s_InitialStyle.layoutData.Read().left;
			}
		}

		// Token: 0x17000630 RID: 1584
		// (get) Token: 0x06001B13 RID: 6931 RVA: 0x0007BDF7 File Offset: 0x00079FF7
		public static Length letterSpacing
		{
			get
			{
				return InitialStyle.s_InitialStyle.inheritedData.Read().letterSpacing;
			}
		}

		// Token: 0x17000631 RID: 1585
		// (get) Token: 0x06001B14 RID: 6932 RVA: 0x0007BE0D File Offset: 0x0007A00D
		public static Length marginBottom
		{
			get
			{
				return InitialStyle.s_InitialStyle.layoutData.Read().marginBottom;
			}
		}

		// Token: 0x17000632 RID: 1586
		// (get) Token: 0x06001B15 RID: 6933 RVA: 0x0007BE23 File Offset: 0x0007A023
		public static Length marginLeft
		{
			get
			{
				return InitialStyle.s_InitialStyle.layoutData.Read().marginLeft;
			}
		}

		// Token: 0x17000633 RID: 1587
		// (get) Token: 0x06001B16 RID: 6934 RVA: 0x0007BE39 File Offset: 0x0007A039
		public static Length marginRight
		{
			get
			{
				return InitialStyle.s_InitialStyle.layoutData.Read().marginRight;
			}
		}

		// Token: 0x17000634 RID: 1588
		// (get) Token: 0x06001B17 RID: 6935 RVA: 0x0007BE4F File Offset: 0x0007A04F
		public static Length marginTop
		{
			get
			{
				return InitialStyle.s_InitialStyle.layoutData.Read().marginTop;
			}
		}

		// Token: 0x17000635 RID: 1589
		// (get) Token: 0x06001B18 RID: 6936 RVA: 0x0007BE65 File Offset: 0x0007A065
		public static Length maxHeight
		{
			get
			{
				return InitialStyle.s_InitialStyle.layoutData.Read().maxHeight;
			}
		}

		// Token: 0x17000636 RID: 1590
		// (get) Token: 0x06001B19 RID: 6937 RVA: 0x0007BE7B File Offset: 0x0007A07B
		public static Length maxWidth
		{
			get
			{
				return InitialStyle.s_InitialStyle.layoutData.Read().maxWidth;
			}
		}

		// Token: 0x17000637 RID: 1591
		// (get) Token: 0x06001B1A RID: 6938 RVA: 0x0007BE91 File Offset: 0x0007A091
		public static Length minHeight
		{
			get
			{
				return InitialStyle.s_InitialStyle.layoutData.Read().minHeight;
			}
		}

		// Token: 0x17000638 RID: 1592
		// (get) Token: 0x06001B1B RID: 6939 RVA: 0x0007BEA7 File Offset: 0x0007A0A7
		public static Length minWidth
		{
			get
			{
				return InitialStyle.s_InitialStyle.layoutData.Read().minWidth;
			}
		}

		// Token: 0x17000639 RID: 1593
		// (get) Token: 0x06001B1C RID: 6940 RVA: 0x0007BEBD File Offset: 0x0007A0BD
		public static float opacity
		{
			get
			{
				return InitialStyle.s_InitialStyle.visualData.Read().opacity;
			}
		}

		// Token: 0x1700063A RID: 1594
		// (get) Token: 0x06001B1D RID: 6941 RVA: 0x0007BED3 File Offset: 0x0007A0D3
		public static OverflowInternal overflow
		{
			get
			{
				return InitialStyle.s_InitialStyle.visualData.Read().overflow;
			}
		}

		// Token: 0x1700063B RID: 1595
		// (get) Token: 0x06001B1E RID: 6942 RVA: 0x0007BEE9 File Offset: 0x0007A0E9
		public static Length paddingBottom
		{
			get
			{
				return InitialStyle.s_InitialStyle.layoutData.Read().paddingBottom;
			}
		}

		// Token: 0x1700063C RID: 1596
		// (get) Token: 0x06001B1F RID: 6943 RVA: 0x0007BEFF File Offset: 0x0007A0FF
		public static Length paddingLeft
		{
			get
			{
				return InitialStyle.s_InitialStyle.layoutData.Read().paddingLeft;
			}
		}

		// Token: 0x1700063D RID: 1597
		// (get) Token: 0x06001B20 RID: 6944 RVA: 0x0007BF15 File Offset: 0x0007A115
		public static Length paddingRight
		{
			get
			{
				return InitialStyle.s_InitialStyle.layoutData.Read().paddingRight;
			}
		}

		// Token: 0x1700063E RID: 1598
		// (get) Token: 0x06001B21 RID: 6945 RVA: 0x0007BF2B File Offset: 0x0007A12B
		public static Length paddingTop
		{
			get
			{
				return InitialStyle.s_InitialStyle.layoutData.Read().paddingTop;
			}
		}

		// Token: 0x1700063F RID: 1599
		// (get) Token: 0x06001B22 RID: 6946 RVA: 0x0007BF41 File Offset: 0x0007A141
		public static Position position
		{
			get
			{
				return InitialStyle.s_InitialStyle.layoutData.Read().position;
			}
		}

		// Token: 0x17000640 RID: 1600
		// (get) Token: 0x06001B23 RID: 6947 RVA: 0x0007BF57 File Offset: 0x0007A157
		public static Length right
		{
			get
			{
				return InitialStyle.s_InitialStyle.layoutData.Read().right;
			}
		}

		// Token: 0x17000641 RID: 1601
		// (get) Token: 0x06001B24 RID: 6948 RVA: 0x0007BF6D File Offset: 0x0007A16D
		public static Rotate rotate
		{
			get
			{
				return InitialStyle.s_InitialStyle.transformData.Read().rotate;
			}
		}

		// Token: 0x17000642 RID: 1602
		// (get) Token: 0x06001B25 RID: 6949 RVA: 0x0007BF83 File Offset: 0x0007A183
		public static Scale scale
		{
			get
			{
				return InitialStyle.s_InitialStyle.transformData.Read().scale;
			}
		}

		// Token: 0x17000643 RID: 1603
		// (get) Token: 0x06001B26 RID: 6950 RVA: 0x0007BF99 File Offset: 0x0007A199
		public static TextOverflow textOverflow
		{
			get
			{
				return InitialStyle.s_InitialStyle.rareData.Read().textOverflow;
			}
		}

		// Token: 0x17000644 RID: 1604
		// (get) Token: 0x06001B27 RID: 6951 RVA: 0x0007BFAF File Offset: 0x0007A1AF
		public static TextShadow textShadow
		{
			get
			{
				return InitialStyle.s_InitialStyle.inheritedData.Read().textShadow;
			}
		}

		// Token: 0x17000645 RID: 1605
		// (get) Token: 0x06001B28 RID: 6952 RVA: 0x0007BFC5 File Offset: 0x0007A1C5
		public static Length top
		{
			get
			{
				return InitialStyle.s_InitialStyle.layoutData.Read().top;
			}
		}

		// Token: 0x17000646 RID: 1606
		// (get) Token: 0x06001B29 RID: 6953 RVA: 0x0007BFDB File Offset: 0x0007A1DB
		public static TransformOrigin transformOrigin
		{
			get
			{
				return InitialStyle.s_InitialStyle.transformData.Read().transformOrigin;
			}
		}

		// Token: 0x17000647 RID: 1607
		// (get) Token: 0x06001B2A RID: 6954 RVA: 0x0007BFF1 File Offset: 0x0007A1F1
		public static List<TimeValue> transitionDelay
		{
			get
			{
				return InitialStyle.s_InitialStyle.transitionData.Read().transitionDelay;
			}
		}

		// Token: 0x17000648 RID: 1608
		// (get) Token: 0x06001B2B RID: 6955 RVA: 0x0007C007 File Offset: 0x0007A207
		public static List<TimeValue> transitionDuration
		{
			get
			{
				return InitialStyle.s_InitialStyle.transitionData.Read().transitionDuration;
			}
		}

		// Token: 0x17000649 RID: 1609
		// (get) Token: 0x06001B2C RID: 6956 RVA: 0x0007C01D File Offset: 0x0007A21D
		public static List<StylePropertyName> transitionProperty
		{
			get
			{
				return InitialStyle.s_InitialStyle.transitionData.Read().transitionProperty;
			}
		}

		// Token: 0x1700064A RID: 1610
		// (get) Token: 0x06001B2D RID: 6957 RVA: 0x0007C033 File Offset: 0x0007A233
		public static List<EasingFunction> transitionTimingFunction
		{
			get
			{
				return InitialStyle.s_InitialStyle.transitionData.Read().transitionTimingFunction;
			}
		}

		// Token: 0x1700064B RID: 1611
		// (get) Token: 0x06001B2E RID: 6958 RVA: 0x0007C049 File Offset: 0x0007A249
		public static Translate translate
		{
			get
			{
				return InitialStyle.s_InitialStyle.transformData.Read().translate;
			}
		}

		// Token: 0x1700064C RID: 1612
		// (get) Token: 0x06001B2F RID: 6959 RVA: 0x0007C05F File Offset: 0x0007A25F
		public static Color unityBackgroundImageTintColor
		{
			get
			{
				return InitialStyle.s_InitialStyle.rareData.Read().unityBackgroundImageTintColor;
			}
		}

		// Token: 0x1700064D RID: 1613
		// (get) Token: 0x06001B30 RID: 6960 RVA: 0x0007C075 File Offset: 0x0007A275
		public static Font unityFont
		{
			get
			{
				return InitialStyle.s_InitialStyle.inheritedData.Read().unityFont;
			}
		}

		// Token: 0x1700064E RID: 1614
		// (get) Token: 0x06001B31 RID: 6961 RVA: 0x0007C08B File Offset: 0x0007A28B
		public static FontDefinition unityFontDefinition
		{
			get
			{
				return InitialStyle.s_InitialStyle.inheritedData.Read().unityFontDefinition;
			}
		}

		// Token: 0x1700064F RID: 1615
		// (get) Token: 0x06001B32 RID: 6962 RVA: 0x0007C0A1 File Offset: 0x0007A2A1
		public static FontStyle unityFontStyleAndWeight
		{
			get
			{
				return InitialStyle.s_InitialStyle.inheritedData.Read().unityFontStyleAndWeight;
			}
		}

		// Token: 0x17000650 RID: 1616
		// (get) Token: 0x06001B33 RID: 6963 RVA: 0x0007C0B7 File Offset: 0x0007A2B7
		public static OverflowClipBox unityOverflowClipBox
		{
			get
			{
				return InitialStyle.s_InitialStyle.rareData.Read().unityOverflowClipBox;
			}
		}

		// Token: 0x17000651 RID: 1617
		// (get) Token: 0x06001B34 RID: 6964 RVA: 0x0007C0CD File Offset: 0x0007A2CD
		public static Length unityParagraphSpacing
		{
			get
			{
				return InitialStyle.s_InitialStyle.inheritedData.Read().unityParagraphSpacing;
			}
		}

		// Token: 0x17000652 RID: 1618
		// (get) Token: 0x06001B35 RID: 6965 RVA: 0x0007C0E3 File Offset: 0x0007A2E3
		public static int unitySliceBottom
		{
			get
			{
				return InitialStyle.s_InitialStyle.rareData.Read().unitySliceBottom;
			}
		}

		// Token: 0x17000653 RID: 1619
		// (get) Token: 0x06001B36 RID: 6966 RVA: 0x0007C0F9 File Offset: 0x0007A2F9
		public static int unitySliceLeft
		{
			get
			{
				return InitialStyle.s_InitialStyle.rareData.Read().unitySliceLeft;
			}
		}

		// Token: 0x17000654 RID: 1620
		// (get) Token: 0x06001B37 RID: 6967 RVA: 0x0007C10F File Offset: 0x0007A30F
		public static int unitySliceRight
		{
			get
			{
				return InitialStyle.s_InitialStyle.rareData.Read().unitySliceRight;
			}
		}

		// Token: 0x17000655 RID: 1621
		// (get) Token: 0x06001B38 RID: 6968 RVA: 0x0007C125 File Offset: 0x0007A325
		public static float unitySliceScale
		{
			get
			{
				return InitialStyle.s_InitialStyle.rareData.Read().unitySliceScale;
			}
		}

		// Token: 0x17000656 RID: 1622
		// (get) Token: 0x06001B39 RID: 6969 RVA: 0x0007C13B File Offset: 0x0007A33B
		public static int unitySliceTop
		{
			get
			{
				return InitialStyle.s_InitialStyle.rareData.Read().unitySliceTop;
			}
		}

		// Token: 0x17000657 RID: 1623
		// (get) Token: 0x06001B3A RID: 6970 RVA: 0x0007C151 File Offset: 0x0007A351
		public static TextAnchor unityTextAlign
		{
			get
			{
				return InitialStyle.s_InitialStyle.inheritedData.Read().unityTextAlign;
			}
		}

		// Token: 0x17000658 RID: 1624
		// (get) Token: 0x06001B3B RID: 6971 RVA: 0x0007C167 File Offset: 0x0007A367
		public static Color unityTextOutlineColor
		{
			get
			{
				return InitialStyle.s_InitialStyle.inheritedData.Read().unityTextOutlineColor;
			}
		}

		// Token: 0x17000659 RID: 1625
		// (get) Token: 0x06001B3C RID: 6972 RVA: 0x0007C17D File Offset: 0x0007A37D
		public static float unityTextOutlineWidth
		{
			get
			{
				return InitialStyle.s_InitialStyle.inheritedData.Read().unityTextOutlineWidth;
			}
		}

		// Token: 0x1700065A RID: 1626
		// (get) Token: 0x06001B3D RID: 6973 RVA: 0x0007C193 File Offset: 0x0007A393
		public static TextOverflowPosition unityTextOverflowPosition
		{
			get
			{
				return InitialStyle.s_InitialStyle.rareData.Read().unityTextOverflowPosition;
			}
		}

		// Token: 0x1700065B RID: 1627
		// (get) Token: 0x06001B3E RID: 6974 RVA: 0x0007C1A9 File Offset: 0x0007A3A9
		public static Visibility visibility
		{
			get
			{
				return InitialStyle.s_InitialStyle.inheritedData.Read().visibility;
			}
		}

		// Token: 0x1700065C RID: 1628
		// (get) Token: 0x06001B3F RID: 6975 RVA: 0x0007C1BF File Offset: 0x0007A3BF
		public static WhiteSpace whiteSpace
		{
			get
			{
				return InitialStyle.s_InitialStyle.inheritedData.Read().whiteSpace;
			}
		}

		// Token: 0x1700065D RID: 1629
		// (get) Token: 0x06001B40 RID: 6976 RVA: 0x0007C1D5 File Offset: 0x0007A3D5
		public static Length width
		{
			get
			{
				return InitialStyle.s_InitialStyle.layoutData.Read().width;
			}
		}

		// Token: 0x1700065E RID: 1630
		// (get) Token: 0x06001B41 RID: 6977 RVA: 0x0007C1EB File Offset: 0x0007A3EB
		public static Length wordSpacing
		{
			get
			{
				return InitialStyle.s_InitialStyle.inheritedData.Read().wordSpacing;
			}
		}

		// Token: 0x04000F04 RID: 3844
		private static ComputedStyle s_InitialStyle = ComputedStyle.CreateInitial();
	}
}
