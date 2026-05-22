using System;
using UnityEngine.UIElements.StyleSheets;

namespace UnityEngine.UIElements.Experimental
{
	// Token: 0x0200042F RID: 1071
	internal static class Lerp
	{
		// Token: 0x06001C79 RID: 7289 RVA: 0x00085CB8 File Offset: 0x00083EB8
		public static float Interpolate(float start, float end, float ratio)
		{
			return Mathf.LerpUnclamped(start, end, ratio);
		}

		// Token: 0x06001C7A RID: 7290 RVA: 0x00085CD4 File Offset: 0x00083ED4
		public static Color Interpolate(Color start, Color end, float ratio)
		{
			return Color.LerpUnclamped(start, end, ratio);
		}

		// Token: 0x06001C7B RID: 7291 RVA: 0x00085CF0 File Offset: 0x00083EF0
		internal static StyleValues Interpolate(StyleValues start, StyleValues end, float ratio)
		{
			StyleValues styleValues = default(StyleValues);
			bool flag = end.m_StyleValues != null;
			if (flag)
			{
				foreach (StyleValue styleValue in end.m_StyleValues.m_Values)
				{
					StyleValue styleValue2 = default(StyleValue);
					bool flag2 = !start.m_StyleValues.TryGetStyleValue(styleValue.id, ref styleValue2);
					if (flag2)
					{
						throw new ArgumentException("Start StyleValues must contain the same values as end values. Missing property:" + styleValue.id.ToString());
					}
					StylePropertyId id = styleValue.id;
					StylePropertyId stylePropertyId = id;
					if (stylePropertyId <= StylePropertyId.Width)
					{
						if (stylePropertyId - StylePropertyId.Custom <= 1)
						{
							goto IL_0281;
						}
						switch (stylePropertyId)
						{
						case StylePropertyId.Color:
							goto IL_025C;
						case StylePropertyId.FontSize:
							goto IL_0237;
						case StylePropertyId.LetterSpacing:
						case StylePropertyId.TextShadow:
						case StylePropertyId.UnityFont:
						case StylePropertyId.UnityFontDefinition:
						case StylePropertyId.UnityFontStyleAndWeight:
						case StylePropertyId.UnityParagraphSpacing:
						case StylePropertyId.UnityTextAlign:
						case StylePropertyId.UnityTextOutlineColor:
						case StylePropertyId.UnityTextOutlineWidth:
						case StylePropertyId.Visibility:
						case StylePropertyId.WhiteSpace:
							goto IL_0281;
						default:
							switch (stylePropertyId)
							{
							case StylePropertyId.AlignContent:
							case StylePropertyId.AlignItems:
							case StylePropertyId.AlignSelf:
							case StylePropertyId.Display:
							case StylePropertyId.FlexDirection:
							case StylePropertyId.FlexWrap:
							case StylePropertyId.JustifyContent:
							case StylePropertyId.Position:
								goto IL_0281;
							case StylePropertyId.BorderBottomWidth:
							case StylePropertyId.BorderLeftWidth:
							case StylePropertyId.BorderRightWidth:
							case StylePropertyId.BorderTopWidth:
							case StylePropertyId.Bottom:
							case StylePropertyId.FlexBasis:
							case StylePropertyId.FlexGrow:
							case StylePropertyId.FlexShrink:
							case StylePropertyId.Height:
							case StylePropertyId.Left:
							case StylePropertyId.MarginBottom:
							case StylePropertyId.MarginLeft:
							case StylePropertyId.MarginRight:
							case StylePropertyId.MarginTop:
							case StylePropertyId.MaxHeight:
							case StylePropertyId.MaxWidth:
							case StylePropertyId.MinHeight:
							case StylePropertyId.MinWidth:
							case StylePropertyId.PaddingBottom:
							case StylePropertyId.PaddingLeft:
							case StylePropertyId.PaddingRight:
							case StylePropertyId.PaddingTop:
							case StylePropertyId.Right:
							case StylePropertyId.Top:
							case StylePropertyId.Width:
								goto IL_0237;
							default:
								goto IL_0281;
							}
							break;
						}
					}
					else
					{
						switch (stylePropertyId)
						{
						case StylePropertyId.Cursor:
						case StylePropertyId.TextOverflow:
						case StylePropertyId.UnityOverflowClipBox:
						case StylePropertyId.UnitySliceBottom:
						case StylePropertyId.UnitySliceLeft:
						case StylePropertyId.UnitySliceRight:
						case StylePropertyId.UnitySliceScale:
						case StylePropertyId.UnitySliceTop:
						case StylePropertyId.UnityTextOverflowPosition:
							goto IL_0281;
						case StylePropertyId.UnityBackgroundImageTintColor:
							goto IL_025C;
						default:
							switch (stylePropertyId)
							{
							case StylePropertyId.BackgroundPosition:
							case StylePropertyId.BorderRadius:
							case StylePropertyId.BorderWidth:
							case StylePropertyId.Flex:
							case StylePropertyId.Margin:
							case StylePropertyId.Padding:
							case StylePropertyId.Transition:
							case StylePropertyId.UnityBackgroundScaleMode:
								goto IL_0281;
							case StylePropertyId.BorderColor:
								goto IL_025C;
							default:
								switch (stylePropertyId)
								{
								case StylePropertyId.BackgroundColor:
									goto IL_025C;
								case StylePropertyId.BackgroundImage:
								case StylePropertyId.BackgroundPositionX:
								case StylePropertyId.BackgroundPositionY:
								case StylePropertyId.BackgroundRepeat:
								case StylePropertyId.BackgroundSize:
								case StylePropertyId.BorderBottomColor:
								case StylePropertyId.BorderLeftColor:
								case StylePropertyId.BorderRightColor:
								case StylePropertyId.BorderTopColor:
								case StylePropertyId.Overflow:
									goto IL_0281;
								case StylePropertyId.BorderBottomLeftRadius:
								case StylePropertyId.BorderBottomRightRadius:
								case StylePropertyId.BorderTopLeftRadius:
								case StylePropertyId.BorderTopRightRadius:
								case StylePropertyId.Opacity:
									goto IL_0237;
								default:
									goto IL_0281;
								}
								break;
							}
							break;
						}
					}
					continue;
					IL_0237:
					styleValues.SetValue(styleValue.id, Lerp.Interpolate(styleValue2.number, styleValue.number, ratio));
					continue;
					IL_025C:
					styleValues.SetValue(styleValue.id, Lerp.Interpolate(styleValue2.color, styleValue.color, ratio));
					continue;
					IL_0281:
					throw new ArgumentException("Style Value can't be animated");
				}
			}
			return styleValues;
		}
	}
}
