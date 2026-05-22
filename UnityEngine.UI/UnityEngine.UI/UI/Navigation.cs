using System;

namespace UnityEngine.UI
{
	// Token: 0x0200004F RID: 79
	[Serializable]
	public struct Navigation : IEquatable<Navigation>
	{
		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x06000335 RID: 821 RVA: 0x0000F341 File Offset: 0x0000D541
		// (set) Token: 0x06000336 RID: 822 RVA: 0x0000F349 File Offset: 0x0000D549
		public Navigation.Mode mode
		{
			get
			{
				return this.m_Mode;
			}
			set
			{
				this.m_Mode = value;
			}
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x06000337 RID: 823 RVA: 0x0000F352 File Offset: 0x0000D552
		public bool wrapAround
		{
			get
			{
				return this.m_WrapAround;
			}
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x06000338 RID: 824 RVA: 0x0000F35A File Offset: 0x0000D55A
		// (set) Token: 0x06000339 RID: 825 RVA: 0x0000F362 File Offset: 0x0000D562
		public Selectable selectOnUp
		{
			get
			{
				return this.m_SelectOnUp;
			}
			set
			{
				this.m_SelectOnUp = value;
			}
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x0600033A RID: 826 RVA: 0x0000F36B File Offset: 0x0000D56B
		// (set) Token: 0x0600033B RID: 827 RVA: 0x0000F373 File Offset: 0x0000D573
		public Selectable selectOnDown
		{
			get
			{
				return this.m_SelectOnDown;
			}
			set
			{
				this.m_SelectOnDown = value;
			}
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x0600033C RID: 828 RVA: 0x0000F37C File Offset: 0x0000D57C
		// (set) Token: 0x0600033D RID: 829 RVA: 0x0000F384 File Offset: 0x0000D584
		public Selectable selectOnLeft
		{
			get
			{
				return this.m_SelectOnLeft;
			}
			set
			{
				this.m_SelectOnLeft = value;
			}
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x0600033E RID: 830 RVA: 0x0000F38D File Offset: 0x0000D58D
		// (set) Token: 0x0600033F RID: 831 RVA: 0x0000F395 File Offset: 0x0000D595
		public Selectable selectOnRight
		{
			get
			{
				return this.m_SelectOnRight;
			}
			set
			{
				this.m_SelectOnRight = value;
			}
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x06000340 RID: 832 RVA: 0x0000F3A0 File Offset: 0x0000D5A0
		public static Navigation defaultNavigation
		{
			get
			{
				return new Navigation
				{
					m_Mode = Navigation.Mode.Automatic,
					m_WrapAround = false
				};
			}
		}

		// Token: 0x06000341 RID: 833 RVA: 0x0000F3C8 File Offset: 0x0000D5C8
		public bool Equals(Navigation other)
		{
			return this.mode == other.mode && this.selectOnUp == other.selectOnUp && this.selectOnDown == other.selectOnDown && this.selectOnLeft == other.selectOnLeft && this.selectOnRight == other.selectOnRight;
		}

		// Token: 0x04000178 RID: 376
		[SerializeField]
		private Navigation.Mode m_Mode;

		// Token: 0x04000179 RID: 377
		[SerializeField]
		[Tooltip("Enables navigation to wrap around from last to first or first to last element. Does not work for automatic grid navigation")]
		private bool m_WrapAround;

		// Token: 0x0400017A RID: 378
		[SerializeField]
		private Selectable m_SelectOnUp;

		// Token: 0x0400017B RID: 379
		[SerializeField]
		private Selectable m_SelectOnDown;

		// Token: 0x0400017C RID: 380
		[SerializeField]
		private Selectable m_SelectOnLeft;

		// Token: 0x0400017D RID: 381
		[SerializeField]
		private Selectable m_SelectOnRight;

		// Token: 0x02000050 RID: 80
		[Flags]
		public enum Mode
		{
			// Token: 0x0400017F RID: 383
			None = 0,
			// Token: 0x04000180 RID: 384
			Horizontal = 1,
			// Token: 0x04000181 RID: 385
			Vertical = 2,
			// Token: 0x04000182 RID: 386
			Automatic = 3,
			// Token: 0x04000183 RID: 387
			Explicit = 4
		}
	}
}
