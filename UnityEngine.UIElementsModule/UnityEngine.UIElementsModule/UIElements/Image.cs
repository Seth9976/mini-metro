using System;
using System.Runtime.CompilerServices;
using UnityEngine.UIElements.StyleSheets;

namespace UnityEngine.UIElements
{
	// Token: 0x020000B1 RID: 177
	public class Image : VisualElement
	{
		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x0600050B RID: 1291 RVA: 0x00016A36 File Offset: 0x00014C36
		// (set) Token: 0x0600050C RID: 1292 RVA: 0x00016A40 File Offset: 0x00014C40
		public Texture image
		{
			get
			{
				return this.m_Image;
			}
			set
			{
				bool flag = this.m_Image == value && this.m_ImageIsInline;
				if (!flag)
				{
					this.m_ImageIsInline = value != null;
					this.SetProperty<Texture, Sprite, VectorImage>(value, ref this.m_Image, ref this.m_Sprite, ref this.m_VectorImage);
				}
			}
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x0600050D RID: 1293 RVA: 0x00016A92 File Offset: 0x00014C92
		// (set) Token: 0x0600050E RID: 1294 RVA: 0x00016A9C File Offset: 0x00014C9C
		public Sprite sprite
		{
			get
			{
				return this.m_Sprite;
			}
			set
			{
				bool flag = this.m_Sprite == value && this.m_ImageIsInline;
				if (!flag)
				{
					this.m_ImageIsInline = value != null;
					this.SetProperty<Sprite, Texture, VectorImage>(value, ref this.m_Sprite, ref this.m_Image, ref this.m_VectorImage);
				}
			}
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x0600050F RID: 1295 RVA: 0x00016AEE File Offset: 0x00014CEE
		// (set) Token: 0x06000510 RID: 1296 RVA: 0x00016AF8 File Offset: 0x00014CF8
		public VectorImage vectorImage
		{
			get
			{
				return this.m_VectorImage;
			}
			set
			{
				bool flag = this.m_VectorImage == value && this.m_ImageIsInline;
				if (!flag)
				{
					this.m_ImageIsInline = value != null;
					this.SetProperty<VectorImage, Texture, Sprite>(value, ref this.m_VectorImage, ref this.m_Image, ref this.m_Sprite);
				}
			}
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x06000511 RID: 1297 RVA: 0x00016B4A File Offset: 0x00014D4A
		public Rect sourceRect
		{
			get
			{
				return this.GetSourceRect();
			}
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x06000512 RID: 1298 RVA: 0x00016B52 File Offset: 0x00014D52
		// (set) Token: 0x06000513 RID: 1299 RVA: 0x00016B5C File Offset: 0x00014D5C
		public Rect uv
		{
			get
			{
				return this.m_UV;
			}
			set
			{
				bool flag = this.m_UV == value;
				if (!flag)
				{
					this.m_UV = value;
				}
			}
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x06000514 RID: 1300 RVA: 0x00016B83 File Offset: 0x00014D83
		public ScaleMode scaleMode
		{
			get
			{
				return this.m_ScaleMode;
			}
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x06000515 RID: 1301 RVA: 0x00016B8B File Offset: 0x00014D8B
		public Color tintColor
		{
			get
			{
				return this.m_TintColor;
			}
		}

		// Token: 0x06000516 RID: 1302 RVA: 0x00016B94 File Offset: 0x00014D94
		public Image()
		{
			base.AddToClassList(Image.ussClassName);
			this.m_ScaleMode = ScaleMode.ScaleToFit;
			this.m_TintColor = Color.white;
			this.m_UV = new Rect(0f, 0f, 1f, 1f);
			base.requireMeasureFunction = true;
			base.RegisterCallback<CustomStyleResolvedEvent>(new EventCallback<CustomStyleResolvedEvent>(this.OnCustomStyleResolved), TrickleDown.NoTrickleDown);
			base.generateVisualContent = (Action<MeshGenerationContext>)Delegate.Combine(base.generateVisualContent, new Action<MeshGenerationContext>(this.OnGenerateVisualContent));
		}

		// Token: 0x06000517 RID: 1303 RVA: 0x00016C28 File Offset: 0x00014E28
		private Vector2 GetTextureDisplaySize(Texture texture)
		{
			Vector2 zero = Vector2.zero;
			bool flag = texture != null;
			if (flag)
			{
				zero = new Vector2((float)texture.width, (float)texture.height);
			}
			return zero;
		}

		// Token: 0x06000518 RID: 1304 RVA: 0x00016C64 File Offset: 0x00014E64
		private Vector2 GetTextureDisplaySize(Sprite sprite)
		{
			Vector2 vector = Vector2.zero;
			bool flag = sprite != null;
			if (flag)
			{
				float num = UIElementsUtility.PixelsPerUnitScaleForElement(this, sprite);
				vector = sprite.bounds.size * sprite.pixelsPerUnit * num;
			}
			return vector;
		}

		// Token: 0x06000519 RID: 1305 RVA: 0x00016CBC File Offset: 0x00014EBC
		protected internal override Vector2 DoMeasure(float desiredWidth, VisualElement.MeasureMode widthMode, float desiredHeight, VisualElement.MeasureMode heightMode)
		{
			float num = float.NaN;
			float num2 = float.NaN;
			bool flag = this.image == null && this.sprite == null && this.vectorImage == null;
			Vector2 vector;
			if (flag)
			{
				vector = new Vector2(num, num2);
			}
			else
			{
				Vector2 vector2 = Vector2.zero;
				bool flag2 = this.image != null;
				if (flag2)
				{
					vector2 = this.GetTextureDisplaySize(this.image);
				}
				else
				{
					bool flag3 = this.sprite != null;
					if (flag3)
					{
						vector2 = this.GetTextureDisplaySize(this.sprite);
					}
					else
					{
						vector2 = this.vectorImage.size;
					}
				}
				Rect sourceRect = this.sourceRect;
				bool flag4 = sourceRect != Rect.zero;
				num = (flag4 ? Mathf.Abs(sourceRect.width) : vector2.x);
				num2 = (flag4 ? Mathf.Abs(sourceRect.height) : vector2.y);
				bool flag5 = widthMode == VisualElement.MeasureMode.AtMost;
				if (flag5)
				{
					num = Mathf.Min(num, desiredWidth);
				}
				bool flag6 = heightMode == VisualElement.MeasureMode.AtMost;
				if (flag6)
				{
					num2 = Mathf.Min(num2, desiredHeight);
				}
				vector = new Vector2(num, num2);
			}
			return vector;
		}

		// Token: 0x0600051A RID: 1306 RVA: 0x00016DE8 File Offset: 0x00014FE8
		private void OnGenerateVisualContent(MeshGenerationContext mgc)
		{
			bool flag = this.image == null && this.sprite == null && this.vectorImage == null;
			if (!flag)
			{
				Rect rect = GUIUtility.AlignRectToDevice(base.contentRect);
				MeshGenerationContextUtils.RectangleParams rectangleParams = default(MeshGenerationContextUtils.RectangleParams);
				bool flag2 = this.image != null;
				if (flag2)
				{
					rectangleParams = MeshGenerationContextUtils.RectangleParams.MakeTextured(rect, this.uv, this.image, this.scaleMode, base.panel.contextType);
				}
				else
				{
					bool flag3 = this.sprite != null;
					if (flag3)
					{
						Vector4 zero = Vector4.zero;
						rectangleParams = MeshGenerationContextUtils.RectangleParams.MakeSprite(rect, this.uv, this.sprite, this.scaleMode, base.panel.contextType, false, ref zero, false);
					}
					else
					{
						bool flag4 = this.vectorImage != null;
						if (flag4)
						{
							rectangleParams = MeshGenerationContextUtils.RectangleParams.MakeVectorTextured(rect, this.uv, this.vectorImage, this.scaleMode, base.panel.contextType);
						}
					}
				}
				rectangleParams.color = this.tintColor;
				mgc.Rectangle(rectangleParams);
			}
		}

		// Token: 0x0600051B RID: 1307 RVA: 0x00016F04 File Offset: 0x00015104
		private void OnCustomStyleResolved(CustomStyleResolvedEvent e)
		{
			this.ReadCustomProperties(e.customStyle);
		}

		// Token: 0x0600051C RID: 1308 RVA: 0x00016F14 File Offset: 0x00015114
		private void ReadCustomProperties(ICustomStyle customStyleProvider)
		{
			bool flag = !this.m_ImageIsInline;
			if (flag)
			{
				Texture2D texture2D;
				bool flag2 = customStyleProvider.TryGetValue(Image.s_ImageProperty, out texture2D);
				if (flag2)
				{
					this.SetProperty<Texture, Sprite, VectorImage>(texture2D, ref this.m_Image, ref this.m_Sprite, ref this.m_VectorImage);
				}
				else
				{
					Sprite sprite;
					bool flag3 = customStyleProvider.TryGetValue(Image.s_SpriteProperty, out sprite);
					if (flag3)
					{
						this.SetProperty<Sprite, Texture, VectorImage>(sprite, ref this.m_Sprite, ref this.m_Image, ref this.m_VectorImage);
					}
					else
					{
						VectorImage vectorImage;
						bool flag4 = customStyleProvider.TryGetValue(Image.s_VectorImageProperty, out vectorImage);
						if (flag4)
						{
							this.SetProperty<VectorImage, Texture, Sprite>(vectorImage, ref this.m_VectorImage, ref this.m_Image, ref this.m_Sprite);
						}
						else
						{
							this.ClearProperty();
						}
					}
				}
			}
			string text;
			bool flag5 = !this.m_ScaleModeIsInline && customStyleProvider.TryGetValue(Image.s_ScaleModeProperty, out text);
			if (flag5)
			{
				int num;
				StylePropertyUtil.TryGetEnumIntValue(StyleEnumType.ScaleMode, text, out num);
				this.SetScaleMode((ScaleMode)num);
			}
			Color color;
			bool flag6 = !this.m_TintColorIsInline && customStyleProvider.TryGetValue(Image.s_TintColorProperty, out color);
			if (flag6)
			{
				this.SetTintColor(color);
			}
		}

		// Token: 0x0600051D RID: 1309 RVA: 0x00017030 File Offset: 0x00015230
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private void SetProperty<T0, T1, T2>(T0 src, ref T0 dst, ref T1 alt0, ref T2 alt1) where T0 : Object where T1 : Object where T2 : Object
		{
			bool flag = src == dst;
			if (!flag)
			{
				dst = src;
				bool flag2 = dst != null;
				if (flag2)
				{
					alt0 = default(T1);
					alt1 = default(T2);
				}
				bool flag3 = dst == null;
				if (flag3)
				{
					this.uv = new Rect(0f, 0f, 1f, 1f);
					this.ReadCustomProperties(base.customStyle);
				}
				base.IncrementVersion(VersionChangeType.Layout | VersionChangeType.Repaint);
			}
		}

		// Token: 0x0600051E RID: 1310 RVA: 0x000170D8 File Offset: 0x000152D8
		private void ClearProperty()
		{
			bool imageIsInline = this.m_ImageIsInline;
			if (!imageIsInline)
			{
				this.image = null;
				this.sprite = null;
				this.vectorImage = null;
			}
		}

		// Token: 0x0600051F RID: 1311 RVA: 0x0001710C File Offset: 0x0001530C
		private void SetScaleMode(ScaleMode mode)
		{
			bool flag = this.m_ScaleMode != mode;
			if (flag)
			{
				this.m_ScaleMode = mode;
				base.IncrementVersion(VersionChangeType.Repaint);
			}
		}

		// Token: 0x06000520 RID: 1312 RVA: 0x00017140 File Offset: 0x00015340
		private void SetTintColor(Color color)
		{
			bool flag = this.m_TintColor != color;
			if (flag)
			{
				this.m_TintColor = color;
				base.IncrementVersion(VersionChangeType.Repaint);
			}
		}

		// Token: 0x06000521 RID: 1313 RVA: 0x00017174 File Offset: 0x00015374
		private Rect GetSourceRect()
		{
			Rect zero = Rect.zero;
			Vector2 vector = Vector2.zero;
			Texture image = this.image;
			bool flag = image != null;
			if (flag)
			{
				vector = this.GetTextureDisplaySize(image);
			}
			VectorImage vectorImage = this.vectorImage;
			bool flag2 = vectorImage != null;
			if (flag2)
			{
				vector = vectorImage.size;
			}
			bool flag3 = vector != Vector2.zero;
			if (flag3)
			{
				zero.x = this.uv.x * vector.x;
				zero.width = this.uv.width * vector.x;
				zero.y = (1f - this.uv.y - this.uv.height) * vector.y;
				zero.height = this.uv.height * vector.y;
			}
			return zero;
		}

		// Token: 0x040002B5 RID: 693
		private ScaleMode m_ScaleMode;

		// Token: 0x040002B6 RID: 694
		private Texture m_Image;

		// Token: 0x040002B7 RID: 695
		private Sprite m_Sprite;

		// Token: 0x040002B8 RID: 696
		private VectorImage m_VectorImage;

		// Token: 0x040002B9 RID: 697
		private Rect m_UV;

		// Token: 0x040002BA RID: 698
		private Color m_TintColor;

		// Token: 0x040002BB RID: 699
		internal bool m_ImageIsInline;

		// Token: 0x040002BC RID: 700
		private bool m_ScaleModeIsInline;

		// Token: 0x040002BD RID: 701
		private bool m_TintColorIsInline;

		// Token: 0x040002BE RID: 702
		public static readonly string ussClassName = "unity-image";

		// Token: 0x040002BF RID: 703
		private static CustomStyleProperty<Texture2D> s_ImageProperty = new CustomStyleProperty<Texture2D>("--unity-image");

		// Token: 0x040002C0 RID: 704
		private static CustomStyleProperty<Sprite> s_SpriteProperty = new CustomStyleProperty<Sprite>("--unity-image");

		// Token: 0x040002C1 RID: 705
		private static CustomStyleProperty<VectorImage> s_VectorImageProperty = new CustomStyleProperty<VectorImage>("--unity-image");

		// Token: 0x040002C2 RID: 706
		private static CustomStyleProperty<string> s_ScaleModeProperty = new CustomStyleProperty<string>("--unity-image-size");

		// Token: 0x040002C3 RID: 707
		private static CustomStyleProperty<Color> s_TintColorProperty = new CustomStyleProperty<Color>("--unity-image-tint-color");

		// Token: 0x020000B2 RID: 178
		public new class UxmlFactory : UxmlFactory<Image, Image.UxmlTraits>
		{
		}

		// Token: 0x020000B3 RID: 179
		public new class UxmlTraits : VisualElement.UxmlTraits
		{
		}
	}
}
