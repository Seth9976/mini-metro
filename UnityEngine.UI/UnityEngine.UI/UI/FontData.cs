using System;
using UnityEngine.Serialization;

namespace UnityEngine.UI
{
	// Token: 0x02000016 RID: 22
	[Serializable]
	public class FontData : ISerializationCallbackReceiver
	{
		// Token: 0x17000026 RID: 38
		// (get) Token: 0x0600009A RID: 154 RVA: 0x00003DDC File Offset: 0x00001FDC
		public static FontData defaultFontData
		{
			get
			{
				return new FontData
				{
					m_FontSize = 14,
					m_LineSpacing = 1f,
					m_FontStyle = FontStyle.Normal,
					m_BestFit = false,
					m_MinSize = 10,
					m_MaxSize = 40,
					m_Alignment = TextAnchor.UpperLeft,
					m_HorizontalOverflow = HorizontalWrapMode.Wrap,
					m_VerticalOverflow = VerticalWrapMode.Truncate,
					m_RichText = true,
					m_AlignByGeometry = false
				};
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x0600009B RID: 155 RVA: 0x00003E42 File Offset: 0x00002042
		// (set) Token: 0x0600009C RID: 156 RVA: 0x00003E4A File Offset: 0x0000204A
		public Font font
		{
			get
			{
				return this.m_Font;
			}
			set
			{
				this.m_Font = value;
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x0600009D RID: 157 RVA: 0x00003E53 File Offset: 0x00002053
		// (set) Token: 0x0600009E RID: 158 RVA: 0x00003E5B File Offset: 0x0000205B
		public int fontSize
		{
			get
			{
				return this.m_FontSize;
			}
			set
			{
				this.m_FontSize = value;
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x0600009F RID: 159 RVA: 0x00003E64 File Offset: 0x00002064
		// (set) Token: 0x060000A0 RID: 160 RVA: 0x00003E6C File Offset: 0x0000206C
		public FontStyle fontStyle
		{
			get
			{
				return this.m_FontStyle;
			}
			set
			{
				this.m_FontStyle = value;
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060000A1 RID: 161 RVA: 0x00003E75 File Offset: 0x00002075
		// (set) Token: 0x060000A2 RID: 162 RVA: 0x00003E7D File Offset: 0x0000207D
		public bool bestFit
		{
			get
			{
				return this.m_BestFit;
			}
			set
			{
				this.m_BestFit = value;
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060000A3 RID: 163 RVA: 0x00003E86 File Offset: 0x00002086
		// (set) Token: 0x060000A4 RID: 164 RVA: 0x00003E8E File Offset: 0x0000208E
		public int minSize
		{
			get
			{
				return this.m_MinSize;
			}
			set
			{
				this.m_MinSize = value;
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060000A5 RID: 165 RVA: 0x00003E97 File Offset: 0x00002097
		// (set) Token: 0x060000A6 RID: 166 RVA: 0x00003E9F File Offset: 0x0000209F
		public int maxSize
		{
			get
			{
				return this.m_MaxSize;
			}
			set
			{
				this.m_MaxSize = value;
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060000A7 RID: 167 RVA: 0x00003EA8 File Offset: 0x000020A8
		// (set) Token: 0x060000A8 RID: 168 RVA: 0x00003EB0 File Offset: 0x000020B0
		public TextAnchor alignment
		{
			get
			{
				return this.m_Alignment;
			}
			set
			{
				this.m_Alignment = value;
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000A9 RID: 169 RVA: 0x00003EB9 File Offset: 0x000020B9
		// (set) Token: 0x060000AA RID: 170 RVA: 0x00003EC1 File Offset: 0x000020C1
		public bool alignByGeometry
		{
			get
			{
				return this.m_AlignByGeometry;
			}
			set
			{
				this.m_AlignByGeometry = value;
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000AB RID: 171 RVA: 0x00003ECA File Offset: 0x000020CA
		// (set) Token: 0x060000AC RID: 172 RVA: 0x00003ED2 File Offset: 0x000020D2
		public bool richText
		{
			get
			{
				return this.m_RichText;
			}
			set
			{
				this.m_RichText = value;
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000AD RID: 173 RVA: 0x00003EDB File Offset: 0x000020DB
		// (set) Token: 0x060000AE RID: 174 RVA: 0x00003EE3 File Offset: 0x000020E3
		public HorizontalWrapMode horizontalOverflow
		{
			get
			{
				return this.m_HorizontalOverflow;
			}
			set
			{
				this.m_HorizontalOverflow = value;
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000AF RID: 175 RVA: 0x00003EEC File Offset: 0x000020EC
		// (set) Token: 0x060000B0 RID: 176 RVA: 0x00003EF4 File Offset: 0x000020F4
		public VerticalWrapMode verticalOverflow
		{
			get
			{
				return this.m_VerticalOverflow;
			}
			set
			{
				this.m_VerticalOverflow = value;
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000B1 RID: 177 RVA: 0x00003EFD File Offset: 0x000020FD
		// (set) Token: 0x060000B2 RID: 178 RVA: 0x00003F05 File Offset: 0x00002105
		public float lineSpacing
		{
			get
			{
				return this.m_LineSpacing;
			}
			set
			{
				this.m_LineSpacing = value;
			}
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x00002169 File Offset: 0x00000369
		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x00003F10 File Offset: 0x00002110
		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
			this.m_FontSize = Mathf.Clamp(this.m_FontSize, 0, 300);
			this.m_MinSize = Mathf.Clamp(this.m_MinSize, 0, this.m_FontSize);
			this.m_MaxSize = Mathf.Clamp(this.m_MaxSize, this.m_FontSize, 300);
		}

		// Token: 0x04000048 RID: 72
		[SerializeField]
		[FormerlySerializedAs("font")]
		private Font m_Font;

		// Token: 0x04000049 RID: 73
		[SerializeField]
		[FormerlySerializedAs("fontSize")]
		private int m_FontSize;

		// Token: 0x0400004A RID: 74
		[FormerlySerializedAs("fontStyle")]
		[SerializeField]
		private FontStyle m_FontStyle;

		// Token: 0x0400004B RID: 75
		[SerializeField]
		private bool m_BestFit;

		// Token: 0x0400004C RID: 76
		[SerializeField]
		private int m_MinSize;

		// Token: 0x0400004D RID: 77
		[SerializeField]
		private int m_MaxSize;

		// Token: 0x0400004E RID: 78
		[FormerlySerializedAs("alignment")]
		[SerializeField]
		private TextAnchor m_Alignment;

		// Token: 0x0400004F RID: 79
		[SerializeField]
		private bool m_AlignByGeometry;

		// Token: 0x04000050 RID: 80
		[FormerlySerializedAs("richText")]
		[SerializeField]
		private bool m_RichText;

		// Token: 0x04000051 RID: 81
		[SerializeField]
		private HorizontalWrapMode m_HorizontalOverflow;

		// Token: 0x04000052 RID: 82
		[SerializeField]
		private VerticalWrapMode m_VerticalOverflow;

		// Token: 0x04000053 RID: 83
		[SerializeField]
		private float m_LineSpacing;
	}
}
