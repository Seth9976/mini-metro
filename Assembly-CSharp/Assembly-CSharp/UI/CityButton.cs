using System;
using System.Collections.Generic;

namespace UI
{
	// Token: 0x0200039F RID: 927
	public class CityButton : CityScreenButton, IGameModeListener
	{
		// Token: 0x0600263B RID: 9787 RVA: 0x000E9258 File Offset: 0x000E7458
		public CityButton(Theme theme, CityDefinition city, ButtonContext context = null)
			: base(context)
		{
			this.skins.Add(new CityButtonSkin(theme, city, false));
			this.currentSkinIndex = 0;
			this.AddChild(this.skins[0]);
			Profile.Instance.AddGameModeListener(this);
			this.HandleGameModeChanged(Profile.Instance.GameMode);
		}

		// Token: 0x0600263C RID: 9788 RVA: 0x000E92CC File Offset: 0x000E74CC
		public CityButton(Theme theme, GameArchive gameArchive, ButtonContext context = null)
			: base(context)
		{
			this.gameArchive = gameArchive;
			this.isAlternate = !string.IsNullOrEmpty(this.gameArchive.City.Definition.BaseCityId);
			this.skins.Add(new CityButtonSkin(theme, gameArchive, this.isAlternate));
			this.currentSkinIndex = 0;
			this.AddChild(this.skins[0]);
			this.HandleGameModeChanged(gameArchive.Mode);
		}

		// Token: 0x0600263D RID: 9789 RVA: 0x000E9360 File Offset: 0x000E7560
		public void AddAlternateCity(Theme theme, CityDefinition city)
		{
			CityButtonSkin cityButtonSkin = new CityButtonSkin(theme, city, true);
			cityButtonSkin.UpdateLockState(Profile.Instance.GameMode);
			this.skins.Add(cityButtonSkin);
		}

		// Token: 0x1700096B RID: 2411
		// (get) Token: 0x0600263E RID: 9790 RVA: 0x000E9392 File Offset: 0x000E7592
		public GameArchive GameArchive
		{
			get
			{
				return this.gameArchive;
			}
		}

		// Token: 0x1700096C RID: 2412
		// (get) Token: 0x0600263F RID: 9791 RVA: 0x000E939A File Offset: 0x000E759A
		public override bool HasAlternate
		{
			get
			{
				return this.skins.Count > 1;
			}
		}

		// Token: 0x1700096D RID: 2413
		// (get) Token: 0x06002640 RID: 9792 RVA: 0x000E93AA File Offset: 0x000E75AA
		public override bool IsAlternate
		{
			get
			{
				return this.currentSkinIndex > 0 || (this.gameArchive != null && this.isAlternate);
			}
		}

		// Token: 0x06002641 RID: 9793 RVA: 0x000E93C8 File Offset: 0x000E75C8
		public override bool HasCity(CityDefinition city)
		{
			for (int i = 0; i < this.skins.Count; i++)
			{
				if (this.skins[i].City == city)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06002642 RID: 9794 RVA: 0x000E9402 File Offset: 0x000E7602
		public override void SwitchCity()
		{
			this.SelectCity(this.skins[1 - this.currentSkinIndex].City);
		}

		// Token: 0x06002643 RID: 9795 RVA: 0x000E9424 File Offset: 0x000E7624
		public override bool SelectCity(CityDefinition city)
		{
			for (int i = 0; i < this.skins.Count; i++)
			{
				if (this.skins[i].City == city)
				{
					if (this.currentSkinIndex != i)
					{
						base.RemoveChild(this.skins[this.currentSkinIndex]);
						this.currentSkinIndex = i;
						this.AddChild(this.skins[this.currentSkinIndex]);
					}
					return true;
				}
			}
			return false;
		}

		// Token: 0x1700096E RID: 2414
		// (get) Token: 0x06002644 RID: 9796 RVA: 0x000E949C File Offset: 0x000E769C
		public override CityDefinition City
		{
			get
			{
				return this.skins[this.currentSkinIndex].City;
			}
		}

		// Token: 0x1700096F RID: 2415
		// (get) Token: 0x06002645 RID: 9797 RVA: 0x000E94B4 File Offset: 0x000E76B4
		// (set) Token: 0x06002646 RID: 9798 RVA: 0x000E94BC File Offset: 0x000E76BC
		public float TextScale
		{
			get
			{
				return this.textScale;
			}
			set
			{
				this.textScale = value;
				base.UpdateFocus();
			}
		}

		// Token: 0x06002647 RID: 9799 RVA: 0x000E94CB File Offset: 0x000E76CB
		public override void HandleProfileChanged()
		{
			this.UpdateLockState(Profile.Instance.GameMode);
		}

		// Token: 0x06002648 RID: 9800 RVA: 0x000E94E0 File Offset: 0x000E76E0
		public override void HandleThemeChanged(Theme theme)
		{
			for (int i = 0; i < this.skins.Count; i++)
			{
				this.skins[i].HandleThemeChanged(theme);
			}
			base.HandleThemeChanged(theme);
		}

		// Token: 0x06002649 RID: 9801 RVA: 0x000E951C File Offset: 0x000E771C
		public override void HandleLocaleChanged(Locale newLocale)
		{
			for (int i = 0; i < this.skins.Count; i++)
			{
				this.skins[i].HandleLocaleChanged(newLocale);
			}
		}

		// Token: 0x0600264A RID: 9802 RVA: 0x000E9551 File Offset: 0x000E7751
		public void HandleGameModeChanged(GameMode newGameMode)
		{
			this.UpdateLockState(newGameMode);
		}

		// Token: 0x0600264B RID: 9803 RVA: 0x000E9551 File Offset: 0x000E7751
		public override void HandleTransitionIn(GameMode mode)
		{
			this.UpdateLockState(mode);
		}

		// Token: 0x0600264C RID: 9804 RVA: 0x000E955C File Offset: 0x000E775C
		public override void HandleTransitionedIn()
		{
			for (int i = 0; i < this.skins.Count; i++)
			{
				this.skins[i].HandleTransitionedIn();
			}
		}

		// Token: 0x0600264D RID: 9805 RVA: 0x000E9590 File Offset: 0x000E7790
		public override void HandleTransitionOut()
		{
			for (int i = 0; i < this.skins.Count; i++)
			{
				this.skins[i].HandleTransitionOut();
			}
		}

		// Token: 0x0600264E RID: 9806 RVA: 0x000E95C4 File Offset: 0x000E77C4
		private void UpdateLockState(GameMode gameMode)
		{
			for (int i = 0; i < this.skins.Count; i++)
			{
				this.skins[i].UpdateLockState(gameMode);
			}
			base.UpdateFocus();
		}

		// Token: 0x0600264F RID: 9807 RVA: 0x000E95FF File Offset: 0x000E77FF
		public override string ToString()
		{
			return string.Format("[UI.CityButton: City={0}]", this.City.Id);
		}

		// Token: 0x06002650 RID: 9808 RVA: 0x000E9618 File Offset: 0x000E7818
		public override void HandleOverChanged(bool isOver)
		{
			if (base.IsEnabled)
			{
				this.StopTextAnim();
				if (isOver)
				{
					GoTweenChain goTweenChain = new GoTweenChain();
					goTweenChain.append(new GoTween(this, 0.1f, CityButton.textOverAnimPrimary, null));
					goTweenChain.append(new GoTween(this, 0.333f, CityButton.textOverAnimSecondary, null));
					goTweenChain.play();
					this.textTween = goTweenChain;
					return;
				}
				GoTween goTween = Go.to(this, 0.1f, CityButton.textOutAnim);
				this.textTween = goTween;
			}
		}

		// Token: 0x06002651 RID: 9809 RVA: 0x00004B87 File Offset: 0x00002D87
		protected override void HandlePressedChanged(bool isPressed)
		{
		}

		// Token: 0x06002652 RID: 9810 RVA: 0x00004B87 File Offset: 0x00002D87
		protected override void HandleClick()
		{
		}

		// Token: 0x06002653 RID: 9811 RVA: 0x000E9692 File Offset: 0x000E7892
		protected override bool IsEventSuppressed(UIEventType type)
		{
			return type == UIEventType.MouseOver && base.IsSelected;
		}

		// Token: 0x06002654 RID: 9812 RVA: 0x000E96A3 File Offset: 0x000E78A3
		protected override void OnDocked()
		{
			Profile.Instance.GetCityProfile(this.City.Id).SetNewlyUnlocked(Profile.Instance.GameMode, false);
		}

		// Token: 0x06002655 RID: 9813 RVA: 0x000E96CA File Offset: 0x000E78CA
		protected override void OnDockCompleted()
		{
			this.skins[this.currentSkinIndex].OnDockTweenComplete();
		}

		// Token: 0x06002656 RID: 9814 RVA: 0x000E96E4 File Offset: 0x000E78E4
		protected override void OnFocusChanged(float focalScale, float dockProgress)
		{
			for (int i = 0; i < this.skins.Count; i++)
			{
				this.skins[i].UpdateFocus(this.TextScale, base.AlphaScale, focalScale, dockProgress);
			}
		}

		// Token: 0x06002657 RID: 9815 RVA: 0x000E9726 File Offset: 0x000E7926
		private void StopTextAnim()
		{
			if (this.textTween != null)
			{
				this.textTween.destroy();
				this.textTween = null;
			}
		}

		// Token: 0x040019B2 RID: 6578
		private int currentSkinIndex;

		// Token: 0x040019B3 RID: 6579
		private List<CityButtonSkin> skins = new List<CityButtonSkin>();

		// Token: 0x040019B4 RID: 6580
		private GameArchive gameArchive;

		// Token: 0x040019B5 RID: 6581
		private bool isAlternate;

		// Token: 0x040019B6 RID: 6582
		private float textScale = 1f;

		// Token: 0x040019B7 RID: 6583
		private AbstractGoTween textTween;

		// Token: 0x040019B8 RID: 6584
		private static GoTweenConfig textOverAnimPrimary = new GoTweenConfig().floatProp("TextScale", 1.05f, false).setEaseType(GoEaseType.QuadIn);

		// Token: 0x040019B9 RID: 6585
		private static GoTweenConfig textOverAnimSecondary = new GoTweenConfig().floatProp("TextScale", 1.05f, false).setEaseType(GoEaseType.QuadOut);

		// Token: 0x040019BA RID: 6586
		private static GoTweenConfig textOutAnim = new GoTweenConfig().floatProp("TextScale", 1f, false).setEaseType(GoEaseType.QuadInOut);
	}
}
