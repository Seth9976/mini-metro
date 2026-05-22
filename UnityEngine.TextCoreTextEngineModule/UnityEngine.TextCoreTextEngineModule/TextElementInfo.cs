using System;

namespace UnityEngine.TextCore.Text
{
	// Token: 0x0200001F RID: 31
	internal struct TextElementInfo
	{
		// Token: 0x060000F1 RID: 241 RVA: 0x00007E84 File Offset: 0x00006084
		public override string ToString()
		{
			return string.Format("{0}: {1}\n{2}: {3}\n{4}: {5}\n{6}: {7}\n{8}: {9}\n{10}: {11}\n{12}: {13}\n{14}: {15}\n{16}: {17}\n{18}: {19}\n{20}: {21}\n{22}: {23}\n{24}: {25}\n{26}: {27}\n{28}: {29}\n{30}: {31}\n{32}: {33}\n{34}: {35}\n{36}: {37}\n{38}: {39}\n{40}: {41}\n{42}: {43}\n{44}: {45}\n{46}: {47}\n{48}: {49}\n{50}: {51}\n{52}: {53}\n{54}: {55}\n{56}: {57}\n{58}: {59}\n{60}: {61}\n{62}: {63}\n{64}: {65}\n{66}: {67}\n{68}: {69}\n{70}: {71}\n{72}: {73}\n{74}: {75}\n{76}: {77}\n{78}: {79}\n{80}: {81}\n{82}: {83}\n{84}: {85}", new object[]
			{
				"character", this.character, "index", this.index, "elementType", this.elementType, "stringLength", this.stringLength, "textElement", this.textElement,
				"alternativeGlyph", this.alternativeGlyph, "fontAsset", this.fontAsset, "spriteAsset", this.spriteAsset, "spriteIndex", this.spriteIndex, "material", this.material,
				"materialReferenceIndex", this.materialReferenceIndex, "isUsingAlternateTypeface", this.isUsingAlternateTypeface, "pointSize", this.pointSize, "lineNumber", this.lineNumber, "pageNumber", this.pageNumber,
				"vertexIndex", this.vertexIndex, "vertexTopLeft", this.vertexTopLeft, "vertexBottomLeft", this.vertexBottomLeft, "vertexTopRight", this.vertexTopRight, "vertexBottomRight", this.vertexBottomRight,
				"topLeft", this.topLeft, "bottomLeft", this.bottomLeft, "topRight", this.topRight, "bottomRight", this.bottomRight, "origin", this.origin,
				"ascender", this.ascender, "baseLine", this.baseLine, "descender", this.descender, "adjustedAscender", this.adjustedAscender, "adjustedDescender", this.adjustedDescender,
				"adjustedHorizontalAdvance", this.adjustedHorizontalAdvance, "xAdvance", this.xAdvance, "aspectRatio", this.aspectRatio, "scale", this.scale, "color", this.color,
				"underlineColor", this.underlineColor, "underlineVertexIndex", this.underlineVertexIndex, "strikethroughColor", this.strikethroughColor, "strikethroughVertexIndex", this.strikethroughVertexIndex, "highlightColor", this.highlightColor,
				"highlightState", this.highlightState, "style", this.style, "isVisible", this.isVisible
			});
		}

		// Token: 0x040000DE RID: 222
		public char character;

		// Token: 0x040000DF RID: 223
		public int index;

		// Token: 0x040000E0 RID: 224
		public TextElementType elementType;

		// Token: 0x040000E1 RID: 225
		public int stringLength;

		// Token: 0x040000E2 RID: 226
		public TextElement textElement;

		// Token: 0x040000E3 RID: 227
		public Glyph alternativeGlyph;

		// Token: 0x040000E4 RID: 228
		public FontAsset fontAsset;

		// Token: 0x040000E5 RID: 229
		public SpriteAsset spriteAsset;

		// Token: 0x040000E6 RID: 230
		public int spriteIndex;

		// Token: 0x040000E7 RID: 231
		public Material material;

		// Token: 0x040000E8 RID: 232
		public int materialReferenceIndex;

		// Token: 0x040000E9 RID: 233
		public bool isUsingAlternateTypeface;

		// Token: 0x040000EA RID: 234
		public float pointSize;

		// Token: 0x040000EB RID: 235
		public int lineNumber;

		// Token: 0x040000EC RID: 236
		public int pageNumber;

		// Token: 0x040000ED RID: 237
		public int vertexIndex;

		// Token: 0x040000EE RID: 238
		public TextVertex vertexTopLeft;

		// Token: 0x040000EF RID: 239
		public TextVertex vertexBottomLeft;

		// Token: 0x040000F0 RID: 240
		public TextVertex vertexTopRight;

		// Token: 0x040000F1 RID: 241
		public TextVertex vertexBottomRight;

		// Token: 0x040000F2 RID: 242
		public Vector3 topLeft;

		// Token: 0x040000F3 RID: 243
		public Vector3 bottomLeft;

		// Token: 0x040000F4 RID: 244
		public Vector3 topRight;

		// Token: 0x040000F5 RID: 245
		public Vector3 bottomRight;

		// Token: 0x040000F6 RID: 246
		public float origin;

		// Token: 0x040000F7 RID: 247
		public float ascender;

		// Token: 0x040000F8 RID: 248
		public float baseLine;

		// Token: 0x040000F9 RID: 249
		public float descender;

		// Token: 0x040000FA RID: 250
		internal float adjustedAscender;

		// Token: 0x040000FB RID: 251
		internal float adjustedDescender;

		// Token: 0x040000FC RID: 252
		internal float adjustedHorizontalAdvance;

		// Token: 0x040000FD RID: 253
		public float xAdvance;

		// Token: 0x040000FE RID: 254
		public float aspectRatio;

		// Token: 0x040000FF RID: 255
		public float scale;

		// Token: 0x04000100 RID: 256
		public Color32 color;

		// Token: 0x04000101 RID: 257
		public Color32 underlineColor;

		// Token: 0x04000102 RID: 258
		public int underlineVertexIndex;

		// Token: 0x04000103 RID: 259
		public Color32 strikethroughColor;

		// Token: 0x04000104 RID: 260
		public int strikethroughVertexIndex;

		// Token: 0x04000105 RID: 261
		public Color32 highlightColor;

		// Token: 0x04000106 RID: 262
		public HighlightState highlightState;

		// Token: 0x04000107 RID: 263
		public FontStyles style;

		// Token: 0x04000108 RID: 264
		public bool isVisible;
	}
}
