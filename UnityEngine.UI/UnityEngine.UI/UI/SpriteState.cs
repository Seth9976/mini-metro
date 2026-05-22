using System;
using UnityEngine.Serialization;

namespace UnityEngine.UI
{
	// Token: 0x02000064 RID: 100
	[Serializable]
	public struct SpriteState : IEquatable<SpriteState>
	{
		// Token: 0x1700012F RID: 303
		// (get) Token: 0x0600045F RID: 1119 RVA: 0x00013B0A File Offset: 0x00011D0A
		public Sprite highlightedSprite
		{
			get
			{
				return this.m_HighlightedSprite;
			}
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x06000460 RID: 1120 RVA: 0x00013B12 File Offset: 0x00011D12
		public Sprite pressedSprite
		{
			get
			{
				return this.m_PressedSprite;
			}
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x06000461 RID: 1121 RVA: 0x00013B1A File Offset: 0x00011D1A
		public Sprite selectedSprite
		{
			get
			{
				return this.m_SelectedSprite;
			}
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x06000462 RID: 1122 RVA: 0x00013B22 File Offset: 0x00011D22
		public Sprite disabledSprite
		{
			get
			{
				return this.m_DisabledSprite;
			}
		}

		// Token: 0x06000463 RID: 1123 RVA: 0x00013B2C File Offset: 0x00011D2C
		public bool Equals(SpriteState other)
		{
			return this.highlightedSprite == other.highlightedSprite && this.pressedSprite == other.pressedSprite && this.selectedSprite == other.selectedSprite && this.disabledSprite == other.disabledSprite;
		}

		// Token: 0x0400020B RID: 523
		[SerializeField]
		private Sprite m_HighlightedSprite;

		// Token: 0x0400020C RID: 524
		[SerializeField]
		private Sprite m_PressedSprite;

		// Token: 0x0400020D RID: 525
		[SerializeField]
		[FormerlySerializedAs("m_HighlightedSprite")]
		private Sprite m_SelectedSprite;

		// Token: 0x0400020E RID: 526
		[SerializeField]
		private Sprite m_DisabledSprite;
	}
}
