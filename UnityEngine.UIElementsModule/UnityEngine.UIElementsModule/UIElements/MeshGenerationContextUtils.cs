using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000263 RID: 611
	internal static class MeshGenerationContextUtils
	{
		// Token: 0x06000F69 RID: 3945 RVA: 0x0003CAC7 File Offset: 0x0003ACC7
		public static void Rectangle(this MeshGenerationContext mgc, MeshGenerationContextUtils.RectangleParams rectParams)
		{
			mgc.painter.DrawRectangle(rectParams);
		}

		// Token: 0x06000F6A RID: 3946 RVA: 0x0003CAD8 File Offset: 0x0003ACD8
		public static void Text(this MeshGenerationContext mgc, TextElement te)
		{
			bool flag = TextUtilities.IsFontAssigned(te);
			if (flag)
			{
				mgc.painter.DrawText(te);
			}
		}

		// Token: 0x06000F6B RID: 3947 RVA: 0x0003CB00 File Offset: 0x0003AD00
		private static Vector2 ConvertBorderRadiusPercentToPoints(Vector2 borderRectSize, Length length)
		{
			float num = length.value;
			float num2 = length.value;
			bool flag = length.unit == LengthUnit.Percent;
			if (flag)
			{
				num = borderRectSize.x * length.value / 100f;
				num2 = borderRectSize.y * length.value / 100f;
			}
			num = Mathf.Max(num, 0f);
			num2 = Mathf.Max(num2, 0f);
			return new Vector2(num, num2);
		}

		// Token: 0x06000F6C RID: 3948 RVA: 0x0003CB7C File Offset: 0x0003AD7C
		public unsafe static void GetVisualElementRadii(VisualElement ve, out Vector2 topLeft, out Vector2 bottomLeft, out Vector2 topRight, out Vector2 bottomRight)
		{
			IResolvedStyle resolvedStyle = ve.resolvedStyle;
			Vector2 vector = new Vector2(resolvedStyle.width, resolvedStyle.height);
			ComputedStyle computedStyle = *ve.computedStyle;
			topLeft = MeshGenerationContextUtils.ConvertBorderRadiusPercentToPoints(vector, computedStyle.borderTopLeftRadius);
			bottomLeft = MeshGenerationContextUtils.ConvertBorderRadiusPercentToPoints(vector, computedStyle.borderBottomLeftRadius);
			topRight = MeshGenerationContextUtils.ConvertBorderRadiusPercentToPoints(vector, computedStyle.borderTopRightRadius);
			bottomRight = MeshGenerationContextUtils.ConvertBorderRadiusPercentToPoints(vector, computedStyle.borderBottomRightRadius);
		}

		// Token: 0x06000F6D RID: 3949 RVA: 0x0003CC00 File Offset: 0x0003AE00
		public static void AdjustBackgroundSizeForBorders(VisualElement visualElement, ref MeshGenerationContextUtils.RectangleParams rectParams)
		{
			IResolvedStyle resolvedStyle = visualElement.resolvedStyle;
			Vector4 zero = Vector4.zero;
			bool flag = resolvedStyle.borderLeftWidth >= 1f && resolvedStyle.borderLeftColor.a >= 1f;
			if (flag)
			{
				zero.x = 0.5f;
			}
			bool flag2 = resolvedStyle.borderTopWidth >= 1f && resolvedStyle.borderTopColor.a >= 1f;
			if (flag2)
			{
				zero.y = 0.5f;
			}
			bool flag3 = resolvedStyle.borderRightWidth >= 1f && resolvedStyle.borderRightColor.a >= 1f;
			if (flag3)
			{
				zero.z = 0.5f;
			}
			bool flag4 = resolvedStyle.borderBottomWidth >= 1f && resolvedStyle.borderBottomColor.a >= 1f;
			if (flag4)
			{
				zero.w = 0.5f;
			}
			rectParams.rectInset = zero;
		}

		// Token: 0x02000264 RID: 612
		public struct BorderParams
		{
			// Token: 0x06000F6E RID: 3950 RVA: 0x0003CD04 File Offset: 0x0003AF04
			internal MeshBuilderNative.NativeBorderParams ToNativeParams()
			{
				return new MeshBuilderNative.NativeBorderParams
				{
					rect = this.rect,
					leftColor = this.leftColor,
					topColor = this.topColor,
					rightColor = this.rightColor,
					bottomColor = this.bottomColor,
					leftWidth = this.leftWidth,
					topWidth = this.topWidth,
					rightWidth = this.rightWidth,
					bottomWidth = this.bottomWidth,
					topLeftRadius = this.topLeftRadius,
					topRightRadius = this.topRightRadius,
					bottomRightRadius = this.bottomRightRadius,
					bottomLeftRadius = this.bottomLeftRadius,
					leftColorPage = this.leftColorPage.ToNativeColorPage(),
					topColorPage = this.topColorPage.ToNativeColorPage(),
					rightColorPage = this.rightColorPage.ToNativeColorPage(),
					bottomColorPage = this.bottomColorPage.ToNativeColorPage()
				};
			}

			// Token: 0x040007F6 RID: 2038
			public Rect rect;

			// Token: 0x040007F7 RID: 2039
			public Color playmodeTintColor;

			// Token: 0x040007F8 RID: 2040
			public Color leftColor;

			// Token: 0x040007F9 RID: 2041
			public Color topColor;

			// Token: 0x040007FA RID: 2042
			public Color rightColor;

			// Token: 0x040007FB RID: 2043
			public Color bottomColor;

			// Token: 0x040007FC RID: 2044
			public float leftWidth;

			// Token: 0x040007FD RID: 2045
			public float topWidth;

			// Token: 0x040007FE RID: 2046
			public float rightWidth;

			// Token: 0x040007FF RID: 2047
			public float bottomWidth;

			// Token: 0x04000800 RID: 2048
			public Vector2 topLeftRadius;

			// Token: 0x04000801 RID: 2049
			public Vector2 topRightRadius;

			// Token: 0x04000802 RID: 2050
			public Vector2 bottomRightRadius;

			// Token: 0x04000803 RID: 2051
			public Vector2 bottomLeftRadius;

			// Token: 0x04000804 RID: 2052
			public Material material;

			// Token: 0x04000805 RID: 2053
			internal ColorPage leftColorPage;

			// Token: 0x04000806 RID: 2054
			internal ColorPage topColorPage;

			// Token: 0x04000807 RID: 2055
			internal ColorPage rightColorPage;

			// Token: 0x04000808 RID: 2056
			internal ColorPage bottomColorPage;
		}

		// Token: 0x02000265 RID: 613
		public struct RectangleParams
		{
			// Token: 0x06000F6F RID: 3951 RVA: 0x0003CE10 File Offset: 0x0003B010
			private static void AdjustUVsForScaleMode(Rect rect, Rect uv, Texture texture, ScaleMode scaleMode, out Rect rectOut, out Rect uvOut)
			{
				float num = Mathf.Abs((float)texture.width * uv.width / ((float)texture.height * uv.height));
				float num2 = rect.width / rect.height;
				switch (scaleMode)
				{
				case ScaleMode.StretchToFill:
					break;
				case ScaleMode.ScaleAndCrop:
				{
					bool flag = num2 > num;
					if (flag)
					{
						float num3 = uv.height * (num / num2);
						float num4 = (uv.height - num3) * 0.5f;
						uv = new Rect(uv.x, uv.y + num4, uv.width, num3);
					}
					else
					{
						float num5 = uv.width * (num2 / num);
						float num6 = (uv.width - num5) * 0.5f;
						uv = new Rect(uv.x + num6, uv.y, num5, uv.height);
					}
					break;
				}
				case ScaleMode.ScaleToFit:
				{
					bool flag2 = num2 > num;
					if (flag2)
					{
						float num7 = num / num2;
						rect = new Rect(rect.xMin + rect.width * (1f - num7) * 0.5f, rect.yMin, num7 * rect.width, rect.height);
					}
					else
					{
						float num8 = num2 / num;
						rect = new Rect(rect.xMin, rect.yMin + rect.height * (1f - num8) * 0.5f, rect.width, num8 * rect.height);
					}
					break;
				}
				default:
					throw new NotImplementedException();
				}
				rectOut = rect;
				uvOut = uv;
			}

			// Token: 0x06000F70 RID: 3952 RVA: 0x0003CFB4 File Offset: 0x0003B1B4
			private static void AdjustSpriteUVsForScaleMode(Rect containerRect, Rect srcRect, Rect spriteGeomRect, Sprite sprite, ScaleMode scaleMode, out Rect rectOut, out Rect uvOut)
			{
				float num = sprite.rect.width / sprite.rect.height;
				float num2 = containerRect.width / containerRect.height;
				Rect rect = spriteGeomRect;
				rect.position -= sprite.bounds.min;
				rect.position /= sprite.bounds.size;
				rect.size /= sprite.bounds.size;
				Vector2 position = rect.position;
				position.y = 1f - rect.size.y - position.y;
				rect.position = position;
				switch (scaleMode)
				{
				case ScaleMode.StretchToFill:
				{
					Vector2 size = containerRect.size;
					containerRect.position = rect.position * size;
					containerRect.size = rect.size * size;
					break;
				}
				case ScaleMode.ScaleAndCrop:
				{
					Rect rect2 = containerRect;
					bool flag = num2 > num;
					if (flag)
					{
						rect2.height = rect2.width / num;
						rect2.position = new Vector2(rect2.position.x, -(rect2.height - containerRect.height) / 2f);
					}
					else
					{
						rect2.width = rect2.height * num;
						rect2.position = new Vector2(-(rect2.width - containerRect.width) / 2f, rect2.position.y);
					}
					Vector2 size2 = rect2.size;
					rect2.position += rect.position * size2;
					rect2.size = rect.size * size2;
					Rect rect3 = MeshGenerationContextUtils.RectangleParams.RectIntersection(containerRect, rect2);
					bool flag2 = rect3.width < 1E-30f || rect3.height < 1E-30f;
					if (flag2)
					{
						rect3 = Rect.zero;
					}
					else
					{
						Rect rect4 = rect3;
						rect4.position -= rect2.position;
						rect4.position /= rect2.size;
						rect4.size /= rect2.size;
						Vector2 position2 = rect4.position;
						position2.y = 1f - rect4.size.y - position2.y;
						rect4.position = position2;
						srcRect.position += rect4.position * srcRect.size;
						srcRect.size *= rect4.size;
					}
					containerRect = rect3;
					break;
				}
				case ScaleMode.ScaleToFit:
				{
					bool flag3 = num2 > num;
					if (flag3)
					{
						float num3 = num / num2;
						containerRect = new Rect(containerRect.xMin + containerRect.width * (1f - num3) * 0.5f, containerRect.yMin, num3 * containerRect.width, containerRect.height);
					}
					else
					{
						float num4 = num2 / num;
						containerRect = new Rect(containerRect.xMin, containerRect.yMin + containerRect.height * (1f - num4) * 0.5f, containerRect.width, num4 * containerRect.height);
					}
					containerRect.position += rect.position * containerRect.size;
					containerRect.size *= rect.size;
					break;
				}
				default:
					throw new NotImplementedException();
				}
				rectOut = containerRect;
				uvOut = srcRect;
			}

			// Token: 0x06000F71 RID: 3953 RVA: 0x0003D3C8 File Offset: 0x0003B5C8
			internal static Rect RectIntersection(Rect a, Rect b)
			{
				Rect zero = Rect.zero;
				zero.min = Vector2.Max(a.min, b.min);
				zero.max = Vector2.Min(a.max, b.max);
				zero.size = Vector2.Max(zero.size, Vector2.zero);
				return zero;
			}

			// Token: 0x06000F72 RID: 3954 RVA: 0x0003D430 File Offset: 0x0003B630
			private static Rect ComputeGeomRect(Sprite sprite)
			{
				Vector2 vector = new Vector2(float.MaxValue, float.MaxValue);
				Vector2 vector2 = new Vector2(float.MinValue, float.MinValue);
				foreach (Vector2 vector3 in sprite.vertices)
				{
					vector = Vector2.Min(vector, vector3);
					vector2 = Vector2.Max(vector2, vector3);
				}
				return new Rect(vector, vector2 - vector);
			}

			// Token: 0x06000F73 RID: 3955 RVA: 0x0003D4A8 File Offset: 0x0003B6A8
			private static Rect ComputeUVRect(Sprite sprite)
			{
				Vector2 vector = new Vector2(float.MaxValue, float.MaxValue);
				Vector2 vector2 = new Vector2(float.MinValue, float.MinValue);
				foreach (Vector2 vector3 in sprite.uv)
				{
					vector = Vector2.Min(vector, vector3);
					vector2 = Vector2.Max(vector2, vector3);
				}
				return new Rect(vector, vector2 - vector);
			}

			// Token: 0x06000F74 RID: 3956 RVA: 0x0003D520 File Offset: 0x0003B720
			private static Rect ApplyPackingRotation(Rect uv, SpritePackingRotation rotation)
			{
				switch (rotation)
				{
				case SpritePackingRotation.FlipHorizontal:
				{
					uv.position += new Vector2(uv.size.x, 0f);
					Vector2 size = uv.size;
					size.x = -size.x;
					uv.size = size;
					break;
				}
				case SpritePackingRotation.FlipVertical:
				{
					uv.position += new Vector2(0f, uv.size.y);
					Vector2 size2 = uv.size;
					size2.y = -size2.y;
					uv.size = size2;
					break;
				}
				case SpritePackingRotation.Rotate180:
					uv.position += uv.size;
					uv.size = -uv.size;
					break;
				}
				return uv;
			}

			// Token: 0x06000F75 RID: 3957 RVA: 0x0003D624 File Offset: 0x0003B824
			public static MeshGenerationContextUtils.RectangleParams MakeTextured(Rect rect, Rect uv, Texture texture, ScaleMode scaleMode, ContextType panelContext)
			{
				Color color = ((panelContext == ContextType.Editor) ? UIElementsUtility.editorPlayModeTintColor : Color.white);
				MeshGenerationContextUtils.RectangleParams.AdjustUVsForScaleMode(rect, uv, texture, scaleMode, out rect, out uv);
				Vector2 vector = new Vector2((float)texture.width, (float)texture.height);
				return new MeshGenerationContextUtils.RectangleParams
				{
					rect = rect,
					subRect = new Rect(0f, 0f, 1f, 1f),
					uv = uv,
					color = Color.white,
					texture = texture,
					contentSize = vector,
					textureSize = vector,
					scaleMode = scaleMode,
					playmodeTintColor = color
				};
			}

			// Token: 0x06000F76 RID: 3958 RVA: 0x0003D6DC File Offset: 0x0003B8DC
			public static MeshGenerationContextUtils.RectangleParams MakeSprite(Rect containerRect, Rect subRect, Sprite sprite, ScaleMode scaleMode, ContextType panelContext, bool hasRadius, ref Vector4 slices, bool useForRepeat = false)
			{
				bool flag = sprite == null || sprite.bounds.size.x < 1E-30f || sprite.bounds.size.y < 1E-30f;
				MeshGenerationContextUtils.RectangleParams rectangleParams2;
				if (flag)
				{
					MeshGenerationContextUtils.RectangleParams rectangleParams = default(MeshGenerationContextUtils.RectangleParams);
					rectangleParams2 = rectangleParams;
				}
				else
				{
					bool flag2 = sprite.texture == null;
					if (flag2)
					{
						Debug.LogWarning("Ignoring textureless sprite named \"" + sprite.name + "\", please import as a VectorImage instead");
						MeshGenerationContextUtils.RectangleParams rectangleParams = default(MeshGenerationContextUtils.RectangleParams);
						rectangleParams2 = rectangleParams;
					}
					else
					{
						Color color = ((panelContext == ContextType.Editor) ? UIElementsUtility.editorPlayModeTintColor : Color.white);
						Rect rect = MeshGenerationContextUtils.RectangleParams.ComputeGeomRect(sprite);
						Rect rect2 = MeshGenerationContextUtils.RectangleParams.ComputeUVRect(sprite);
						Vector4 border = sprite.border;
						bool flag3 = border != Vector4.zero || slices != Vector4.zero;
						bool flag4 = subRect != new Rect(0f, 0f, 1f, 1f);
						bool flag5 = scaleMode == ScaleMode.ScaleAndCrop || flag3 || hasRadius || useForRepeat || flag4;
						bool flag6 = flag5 && sprite.packed && sprite.packingRotation > SpritePackingRotation.None;
						if (flag6)
						{
							rect2 = MeshGenerationContextUtils.RectangleParams.ApplyPackingRotation(rect2, sprite.packingRotation);
						}
						bool flag7 = flag4;
						Rect rect3;
						if (flag7)
						{
							rect3 = subRect;
							rect3.position *= rect2.size;
							rect3.position += rect2.position;
							rect3.size *= rect2.size;
						}
						else
						{
							rect3 = rect2;
						}
						Rect rect4;
						Rect rect5;
						MeshGenerationContextUtils.RectangleParams.AdjustSpriteUVsForScaleMode(containerRect, rect3, rect, sprite, scaleMode, out rect4, out rect5);
						Rect rect6 = rect;
						rect6.size /= sprite.bounds.size;
						rect6.position -= sprite.bounds.min;
						rect6.position /= sprite.bounds.size;
						rect6.position = new Vector2(rect6.position.x, 1f - (rect6.position.y + rect6.height));
						MeshGenerationContextUtils.RectangleParams rectangleParams = new MeshGenerationContextUtils.RectangleParams
						{
							rect = rect4,
							uv = rect5,
							subRect = rect6,
							color = Color.white,
							texture = (flag5 ? sprite.texture : null),
							sprite = (flag5 ? null : sprite),
							contentSize = sprite.rect.size,
							textureSize = new Vector2((float)sprite.texture.width, (float)sprite.texture.height),
							spriteGeomRect = rect,
							scaleMode = scaleMode,
							playmodeTintColor = color,
							meshFlags = (sprite.packed ? MeshGenerationContext.MeshFlags.SkipDynamicAtlas : MeshGenerationContext.MeshFlags.None)
						};
						MeshGenerationContextUtils.RectangleParams rectangleParams3 = rectangleParams;
						Vector4 vector = new Vector4(border.x, border.w, border.z, border.y);
						bool flag8 = slices != Vector4.zero && vector != Vector4.zero && vector != slices;
						if (flag8)
						{
							Debug.LogWarning(string.Format("Sprite \"{0}\" borders {1} are overridden by style slices {2}", sprite.name, vector, slices));
						}
						else
						{
							bool flag9 = slices == Vector4.zero;
							if (flag9)
							{
								slices = vector;
							}
						}
						rectangleParams2 = rectangleParams3;
					}
				}
				return rectangleParams2;
			}

			// Token: 0x06000F77 RID: 3959 RVA: 0x0003DAAC File Offset: 0x0003BCAC
			public static MeshGenerationContextUtils.RectangleParams MakeVectorTextured(Rect rect, Rect uv, VectorImage vectorImage, ScaleMode scaleMode, ContextType panelContext)
			{
				Color color = ((panelContext == ContextType.Editor) ? UIElementsUtility.editorPlayModeTintColor : Color.white);
				return new MeshGenerationContextUtils.RectangleParams
				{
					rect = rect,
					subRect = new Rect(0f, 0f, 1f, 1f),
					uv = uv,
					color = Color.white,
					vectorImage = vectorImage,
					contentSize = new Vector2(vectorImage.width, vectorImage.height),
					scaleMode = scaleMode,
					playmodeTintColor = color
				};
			}

			// Token: 0x06000F78 RID: 3960 RVA: 0x0003DB48 File Offset: 0x0003BD48
			internal bool HasRadius(float epsilon)
			{
				return (this.topLeftRadius.x > epsilon && this.topLeftRadius.y > epsilon) || (this.topRightRadius.x > epsilon && this.topRightRadius.y > epsilon) || (this.bottomRightRadius.x > epsilon && this.bottomRightRadius.y > epsilon) || (this.bottomLeftRadius.x > epsilon && this.bottomLeftRadius.y > epsilon);
			}

			// Token: 0x06000F79 RID: 3961 RVA: 0x0003DBD0 File Offset: 0x0003BDD0
			internal bool HasSlices(float epsilon)
			{
				return (float)this.leftSlice > epsilon || (float)this.topSlice > epsilon || (float)this.rightSlice > epsilon || (float)this.bottomSlice > epsilon;
			}

			// Token: 0x06000F7A RID: 3962 RVA: 0x0003DC10 File Offset: 0x0003BE10
			internal MeshBuilderNative.NativeRectParams ToNativeParams(Rect uvRegion)
			{
				return new MeshBuilderNative.NativeRectParams
				{
					rect = this.rect,
					subRect = this.subRect,
					backgroundRepeatRect = this.backgroundRepeatRect,
					uv = this.uv,
					uvRegion = uvRegion,
					color = this.color,
					scaleMode = this.scaleMode,
					topLeftRadius = this.topLeftRadius,
					topRightRadius = this.topRightRadius,
					bottomRightRadius = this.bottomRightRadius,
					bottomLeftRadius = this.bottomLeftRadius,
					contentSize = this.contentSize,
					textureSize = this.textureSize,
					texturePixelsPerPoint = 1f,
					leftSlice = this.leftSlice,
					topSlice = this.topSlice,
					rightSlice = this.rightSlice,
					bottomSlice = this.bottomSlice,
					sliceScale = this.sliceScale,
					rectInset = this.rectInset,
					colorPage = this.colorPage.ToNativeColorPage()
				};
			}

			// Token: 0x04000809 RID: 2057
			public Rect rect;

			// Token: 0x0400080A RID: 2058
			public Rect uv;

			// Token: 0x0400080B RID: 2059
			public Color color;

			// Token: 0x0400080C RID: 2060
			public Rect subRect;

			// Token: 0x0400080D RID: 2061
			public Rect backgroundRepeatRect;

			// Token: 0x0400080E RID: 2062
			public BackgroundPosition backgroundPositionX;

			// Token: 0x0400080F RID: 2063
			public BackgroundPosition backgroundPositionY;

			// Token: 0x04000810 RID: 2064
			public BackgroundRepeat backgroundRepeat;

			// Token: 0x04000811 RID: 2065
			public BackgroundSize backgroundSize;

			// Token: 0x04000812 RID: 2066
			public Texture texture;

			// Token: 0x04000813 RID: 2067
			public Sprite sprite;

			// Token: 0x04000814 RID: 2068
			public VectorImage vectorImage;

			// Token: 0x04000815 RID: 2069
			public Material material;

			// Token: 0x04000816 RID: 2070
			public ScaleMode scaleMode;

			// Token: 0x04000817 RID: 2071
			public Color playmodeTintColor;

			// Token: 0x04000818 RID: 2072
			public Vector2 topLeftRadius;

			// Token: 0x04000819 RID: 2073
			public Vector2 topRightRadius;

			// Token: 0x0400081A RID: 2074
			public Vector2 bottomRightRadius;

			// Token: 0x0400081B RID: 2075
			public Vector2 bottomLeftRadius;

			// Token: 0x0400081C RID: 2076
			public Vector2 contentSize;

			// Token: 0x0400081D RID: 2077
			public Vector2 textureSize;

			// Token: 0x0400081E RID: 2078
			public int leftSlice;

			// Token: 0x0400081F RID: 2079
			public int topSlice;

			// Token: 0x04000820 RID: 2080
			public int rightSlice;

			// Token: 0x04000821 RID: 2081
			public int bottomSlice;

			// Token: 0x04000822 RID: 2082
			public float sliceScale;

			// Token: 0x04000823 RID: 2083
			internal Rect spriteGeomRect;

			// Token: 0x04000824 RID: 2084
			public Vector4 rectInset;

			// Token: 0x04000825 RID: 2085
			internal ColorPage colorPage;

			// Token: 0x04000826 RID: 2086
			internal MeshGenerationContext.MeshFlags meshFlags;
		}
	}
}
