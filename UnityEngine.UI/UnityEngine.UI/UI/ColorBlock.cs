using System;
using UnityEngine.Serialization;

namespace UnityEngine.UI
{
	// Token: 0x02000009 RID: 9
	[Serializable]
	public struct ColorBlock : IEquatable<ColorBlock>
	{
		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600002F RID: 47 RVA: 0x000026FE File Offset: 0x000008FE
		public Color normalColor
		{
			get
			{
				return this.m_NormalColor;
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000030 RID: 48 RVA: 0x00002706 File Offset: 0x00000906
		public Color highlightedColor
		{
			get
			{
				return this.m_HighlightedColor;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000031 RID: 49 RVA: 0x0000270E File Offset: 0x0000090E
		public Color pressedColor
		{
			get
			{
				return this.m_PressedColor;
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000032 RID: 50 RVA: 0x00002716 File Offset: 0x00000916
		public Color selectedColor
		{
			get
			{
				return this.m_SelectedColor;
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000033 RID: 51 RVA: 0x0000271E File Offset: 0x0000091E
		public Color disabledColor
		{
			get
			{
				return this.m_DisabledColor;
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000034 RID: 52 RVA: 0x00002726 File Offset: 0x00000926
		// (set) Token: 0x06000035 RID: 53 RVA: 0x0000272E File Offset: 0x0000092E
		public float colorMultiplier
		{
			get
			{
				return this.m_ColorMultiplier;
			}
			set
			{
				this.m_ColorMultiplier = value;
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000036 RID: 54 RVA: 0x00002737 File Offset: 0x00000937
		// (set) Token: 0x06000037 RID: 55 RVA: 0x0000273F File Offset: 0x0000093F
		public float fadeDuration
		{
			get
			{
				return this.m_FadeDuration;
			}
			set
			{
				this.m_FadeDuration = value;
			}
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00002834 File Offset: 0x00000A34
		public override bool Equals(object obj)
		{
			return obj is ColorBlock && this.Equals((ColorBlock)obj);
		}

		// Token: 0x0600003A RID: 58 RVA: 0x0000284C File Offset: 0x00000A4C
		public bool Equals(ColorBlock other)
		{
			return this.normalColor == other.normalColor && this.highlightedColor == other.highlightedColor && this.pressedColor == other.pressedColor && this.selectedColor == other.selectedColor && this.disabledColor == other.disabledColor && this.colorMultiplier == other.colorMultiplier && this.fadeDuration == other.fadeDuration;
		}

		// Token: 0x0600003B RID: 59 RVA: 0x000028DD File Offset: 0x00000ADD
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x0400001F RID: 31
		[FormerlySerializedAs("normalColor")]
		[SerializeField]
		private Color m_NormalColor;

		// Token: 0x04000020 RID: 32
		[FormerlySerializedAs("highlightedColor")]
		[SerializeField]
		private Color m_HighlightedColor;

		// Token: 0x04000021 RID: 33
		[FormerlySerializedAs("pressedColor")]
		[SerializeField]
		private Color m_PressedColor;

		// Token: 0x04000022 RID: 34
		[FormerlySerializedAs("m_HighlightedColor")]
		[SerializeField]
		private Color m_SelectedColor;

		// Token: 0x04000023 RID: 35
		[FormerlySerializedAs("disabledColor")]
		[SerializeField]
		private Color m_DisabledColor;

		// Token: 0x04000024 RID: 36
		[Range(1f, 5f)]
		[SerializeField]
		private float m_ColorMultiplier;

		// Token: 0x04000025 RID: 37
		[FormerlySerializedAs("fadeDuration")]
		[SerializeField]
		private float m_FadeDuration;

		// Token: 0x04000026 RID: 38
		public static ColorBlock defaultColorBlock = new ColorBlock
		{
			m_NormalColor = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue),
			m_HighlightedColor = new Color32(245, 245, 245, byte.MaxValue),
			m_PressedColor = new Color32(200, 200, 200, byte.MaxValue),
			m_SelectedColor = new Color32(245, 245, 245, byte.MaxValue),
			m_DisabledColor = new Color32(200, 200, 200, 128),
			colorMultiplier = 1f,
			fadeDuration = 0.1f
		};
	}
}
