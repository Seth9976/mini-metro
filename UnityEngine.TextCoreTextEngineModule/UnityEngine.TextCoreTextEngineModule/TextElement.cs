using System;

namespace UnityEngine.TextCore.Text
{
	// Token: 0x0200001D RID: 29
	[Serializable]
	public abstract class TextElement
	{
		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060000E5 RID: 229 RVA: 0x00007DB8 File Offset: 0x00005FB8
		public TextElementType elementType
		{
			get
			{
				return this.m_ElementType;
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060000E6 RID: 230 RVA: 0x00007DD0 File Offset: 0x00005FD0
		// (set) Token: 0x060000E7 RID: 231 RVA: 0x00007DE8 File Offset: 0x00005FE8
		public uint unicode
		{
			get
			{
				return this.m_Unicode;
			}
			set
			{
				this.m_Unicode = value;
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060000E8 RID: 232 RVA: 0x00007DF4 File Offset: 0x00005FF4
		// (set) Token: 0x060000E9 RID: 233 RVA: 0x00007E0C File Offset: 0x0000600C
		public TextAsset textAsset
		{
			get
			{
				return this.m_TextAsset;
			}
			set
			{
				this.m_TextAsset = value;
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000EA RID: 234 RVA: 0x00007E18 File Offset: 0x00006018
		// (set) Token: 0x060000EB RID: 235 RVA: 0x00007E30 File Offset: 0x00006030
		public Glyph glyph
		{
			get
			{
				return this.m_Glyph;
			}
			set
			{
				this.m_Glyph = value;
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000EC RID: 236 RVA: 0x00007E3C File Offset: 0x0000603C
		// (set) Token: 0x060000ED RID: 237 RVA: 0x00007E54 File Offset: 0x00006054
		public uint glyphIndex
		{
			get
			{
				return this.m_GlyphIndex;
			}
			set
			{
				this.m_GlyphIndex = value;
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000EE RID: 238 RVA: 0x00007E60 File Offset: 0x00006060
		// (set) Token: 0x060000EF RID: 239 RVA: 0x00007E78 File Offset: 0x00006078
		public float scale
		{
			get
			{
				return this.m_Scale;
			}
			set
			{
				this.m_Scale = value;
			}
		}

		// Token: 0x040000D4 RID: 212
		[SerializeField]
		protected TextElementType m_ElementType;

		// Token: 0x040000D5 RID: 213
		[SerializeField]
		internal uint m_Unicode;

		// Token: 0x040000D6 RID: 214
		internal TextAsset m_TextAsset;

		// Token: 0x040000D7 RID: 215
		internal Glyph m_Glyph;

		// Token: 0x040000D8 RID: 216
		[SerializeField]
		internal uint m_GlyphIndex;

		// Token: 0x040000D9 RID: 217
		[SerializeField]
		internal float m_Scale;
	}
}
