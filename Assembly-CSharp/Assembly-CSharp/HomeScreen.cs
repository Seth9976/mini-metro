using System;
using System.Collections.Generic;
using UI;
using UnityEngine;

// Token: 0x02000272 RID: 626
public class HomeScreen : MenuScreen, ILocalized
{
	// Token: 0x1700072E RID: 1838
	// (get) Token: 0x06001B2E RID: 6958 RVA: 0x000B9155 File Offset: 0x000B7355
	private Vector2 AchievementPosition
	{
		get
		{
			return this.unmodifiedAchievementPosition + Platform.Instance.GetSafeAreaOffset(CardinalDirection.EAST) / Main.Instance.AspectScale;
		}
	}

	// Token: 0x06001B2F RID: 6959 RVA: 0x000B917C File Offset: 0x000B737C
	public HomeScreen(Menu menu)
		: base(menu)
	{
		if (!Main.IsRetailDemo)
		{
			base.SetBackOption(MenuOption.Credits, CardinalDirection.WEST, KeyCode.None);
		}
		this.buttonPanel = new Panel(this.theme, 0f, false, null);
		this.buttonPanel.AddWhitespace(40f);
		if (!Main.IsMobile)
		{
			this.titleLabel = this.buttonPanel.AddTitle(StringId.MINI_METRO, FontDatabase.Helvetica110Bold, TextHeight.CHARACTER, 10f, 10f, 0);
			this.defaultTitleLabelLength = this.titleLabel.textRect.width;
		}
		else if (Main.Instance.DeviceTraits == DeviceTraits.Tablet)
		{
			base.Scale = 0.36f;
		}
		else
		{
			base.Scale = 0.35f;
		}
		this.buttons.Add(this.buttonPanel.AddButton(StringId.PLAY, ButtonFlags.XLARGE, new Icon(this.theme, CardinalDirection.EAST, global::UI.Constants.BLACK, -1f, 0), new Button.TouchEventDelegate(this.OnPlay), 0f, KeyCode.Return, 0, true));
		this.resumeButton = this.buttonPanel.AddButton(StringId.RESUME, ButtonFlags.XLARGE, new Icon(this.theme, CardinalDirection.NORTHEAST, global::UI.Constants.BLACK, -1f, 0), new Button.TouchEventDelegate(this.OnResume), 0f, KeyCode.None, 0, true);
		this.resumeButton.isVisible = Profile.Instance.HasAnySavedGames;
		this.buttons.Add(this.resumeButton);
		if (!Main.IsExhibition)
		{
			CardinalDirection cardinalDirection = (Main.IsMobile ? CardinalDirection.SOUTHEAST : CardinalDirection.EAST);
			this.dailyChallengeButton = this.buttonPanel.AddButton(this.DailyChallengeLabel, ButtonFlags.XLARGE, new Icon(this.theme, cardinalDirection, global::UI.Constants.BLACK, -1f, 0), new Button.TouchEventDelegate(this.OnDailyChallenge), 0f, KeyCode.None, 0, true);
			this.buttons.Add(this.dailyChallengeButton);
		}
		this.buttons.Add(this.buttonPanel.AddButton(StringId.OPTIONS, ButtonFlags.XLARGE, new Icon(this.theme, CardinalDirection.SOUTH, global::UI.Constants.BLACK, -1f, 0), new Button.TouchEventDelegate(this.OnOptions), 0f, KeyCode.None, 0, true));
		if (Platform.Instance.SupportsAntiAddictionProfiles)
		{
			this.buttons.Add(this.buttonPanel.AddButton(StringId.AAK_LOGOUT, ButtonFlags.XLARGE, new Icon(this.theme, CardinalDirection.NORTH, global::UI.Constants.BLACK, -1f, 0), new Button.TouchEventDelegate(this.OnLogout), 0f, KeyCode.None, 0, true));
		}
		if (!Main.IsMobile && !Main.IsExhibition)
		{
			LabelButton labelButton = this.buttonPanel.AddButton(StringId.EXIT, ButtonFlags.XLARGE, new Icon(this.theme, CardinalDirection.SOUTHWEST, global::UI.Constants.BLACK, -1f, 0), new Button.TouchEventDelegate(this.OnExit), 0f, KeyCode.None, 0, true);
			this.buttons.Add(labelButton);
			labelButton.AudioProfile = UIAudioProfile.None;
		}
		this.buttonPanel.Build(HomeScreen.PanelAnchorX, 0.5f);
		base.LocalFrame.AddPanel(this.buttonPanel, HomeScreen.PanelPosition);
		if (this.titleLabel != null)
		{
			this.defaultTitleLabelY = this.titleLabel.GetPosition().y;
			Locale fallbackLocale = LocaleDatabase.Instance.FallbackLocale;
			FLetterQuadLine fletterQuadLine = FontDatabase.Helvetica110Bold.GetFFont(fallbackLocale).GetQuadInfoForText(fallbackLocale.GetString(StringId.MINI_METRO).localString, new FTextParams(0f, 0f), fallbackLocale.TextDirection)[0];
			FLetterQuad fletterQuad = fletterQuadLine.quads[fletterQuadLine.letterCount - 1];
			FCharInfo charInfo = fletterQuadLine.quads[0].charInfo;
			this.defaultTitleLabelHeight = charInfo.offsetY + charInfo.height;
			float height = fletterQuad.rect.height;
			float num = 43f;
			if (height > 0f)
			{
				base.Scale = 1f / (height / num);
			}
			Vector2 center = fletterQuad.rect.center;
			center.y -= 1f * Main.Instance.AspectScale;
			this.IsVisible = true;
			base.Position = -this.titleLabel.LocalToStage(center);
			this.IsVisible = false;
			this.SetTitleText(this.titleLabel.GetText(), this.titleLabel.GetDirection());
		}
		if (!Main.IsRetailDemo)
		{
			this.achievementPanel = new Panel(this.theme, -1f, false, null);
			bool isMobile = Main.IsMobile;
			bool hasMiniversaryLink = Platform.Instance.HasMiniversaryLink;
			if (isMobile)
			{
				this.achievementButton = this.achievementPanel.AddButton(new Icon(this.theme, Icon.Type.ACHIEVEMENT, global::UI.Constants.PERSISTENT_WHITE, false, -1f, 0), ButtonFlags.LARGE, null, new Button.TouchEventDelegate(this.OnShowAchievements), 0.5f, 0, global::UI.Screen.MARGIN);
			}
			if (hasMiniversaryLink)
			{
				this._miniversaryCrossPromoPopup = new ConfirmationPopupScreen(menu, base.Scale, Platform.Instance.MiniversaryCrossPromoStringId, new Action(this.OnCrossPromoConfirmed), new Action(this.OnCrossPromoCanceled));
				this._miniversaryButton = this.achievementPanel.AddButton(new Icon(this.theme, Icon.Type.MOTORWAYS_PIN, global::UI.Constants.PERSISTENT_WHITE, false, -1f, 0), ButtonFlags.LARGE, null, new Button.TouchEventDelegate(this.OnMiniversaryButton), 0.5f, 0, global::UI.Screen.MARGIN);
				this._miniversaryButton.BackgroundColor = global::UI.Constants.MOTORWAYS_YELLOW;
			}
			this.achievementPanel.AddButton(new Icon(this.theme, Icon.Type.DPC, global::UI.Constants.PERSISTENT_WHITE, false, -1f, 0), ButtonFlags.LARGE, null, new Button.TouchEventDelegate(this.OnStudio), 0.5f, 0, global::UI.Screen.MARGIN).AudioProfile = UIAudioProfile.Button;
			this.achievementPanel.Build(1f, 1f);
			this.achievementPanel.scale = Main.AspectRatioDelta;
			this.unmodifiedAchievementPosition = new Vector2((Futile.screen.halfWidth - global::UI.Screen.MARGIN) / Main.Instance.AspectScale, -(Futile.screen.halfHeight - global::UI.Screen.MARGIN) / Main.Instance.AspectScale);
			base.LocalFrame.AddPanel(this.achievementPanel, this.AchievementPosition);
		}
		Panel panel = null;
		if (panel != null)
		{
			panel.Build(0.5f, 0.5f);
			base.LocalFrame.AddPanel(panel, new Vector2((Futile.screen.halfWidth - panel.Dimensions.width * 0.5f - global::UI.Screen.MARGIN) / -Main.Instance.AspectScale, -(Futile.screen.halfHeight - panel.Dimensions.height * 0.5f - global::UI.Screen.MARGIN) / Main.Instance.AspectScale));
		}
		Panel panel2 = Main.Instance.SubscriptionPlatform.BuildHomeScreenPanel(this);
		if (panel2 != null)
		{
			panel2.Build(0.5f, 0.5f);
			base.LocalFrame.AddPanel(panel2, new Vector2((Futile.screen.halfWidth - panel2.Dimensions.width * 0.5f - global::UI.Screen.MARGIN) / Main.Instance.AspectScale, (Futile.screen.halfHeight - panel2.Dimensions.height * 0.5f - global::UI.Screen.MARGIN) / Main.Instance.AspectScale));
		}
		this.UpdateDailyChallengeState();
		DailyChallenge.Instance.SignalChange += this.OnDailyChallengeChange;
		this.UpdateAchievementState();
		Platform.Instance.SignalConnectionChange += this.OnPlatformConnectionChange;
		Platform.Instance.SignalInternetConnectivityChange += this.OnInternetConnectivityChange;
		LocaleDatabase.Instance.AddLocalizedObject(this);
		this.buttonOrigin = this.buttons[0].GetPosition();
		this.buttonHeight = this.buttons[1].GetPosition().y - this.buttonOrigin.y;
		this.RepositionButtons();
	}

	// Token: 0x06001B30 RID: 6960 RVA: 0x000B99A5 File Offset: 0x000B7BA5
	private void OnMiniversaryButton(Button button, FTouch touch)
	{
		this._miniversaryCrossPromoPopup.Show();
	}

	// Token: 0x06001B31 RID: 6961 RVA: 0x000B99B2 File Offset: 0x000B7BB2
	private void OnCrossPromoConfirmed()
	{
		this._miniversaryButton.CancelTouch();
		Platform.Instance.FollowMiniversaryLink();
		this._miniversaryCrossPromoPopup.Hide();
	}

	// Token: 0x06001B32 RID: 6962 RVA: 0x000B99D4 File Offset: 0x000B7BD4
	private void OnCrossPromoCanceled()
	{
		this._miniversaryButton.CancelTouch();
		this._miniversaryCrossPromoPopup.Hide();
	}

	// Token: 0x06001B33 RID: 6963 RVA: 0x000B99EC File Offset: 0x000B7BEC
	private void RepositionButtons()
	{
		float num = 0f;
		float num2 = 1f;
		if (this.titleLabel != null)
		{
			num2 = 0f;
		}
		TextDirection textDirection = LocaleDatabase.Instance.CurrentLocale.TextDirection;
		if (textDirection == TextDirection.RIGHT_TO_LEFT)
		{
			num = 1f;
			num2 *= -1f;
		}
		foreach (LabelButton labelButton in this.buttons)
		{
			labelButton.AnchorX = num;
		}
		float num3 = 0f;
		int num4 = 0;
		foreach (LabelButton labelButton2 in this.buttons)
		{
			if (labelButton2.isVisible)
			{
				num4++;
				num3 = Mathf.Max((textDirection == TextDirection.LEFT_TO_RIGHT) ? (labelButton2.Dimensions.width + labelButton2.Dimensions.x) : labelButton2.Dimensions.width, num3);
			}
		}
		float num5 = (float)(this.buttons.Count - num4) * this.buttonHeight * 0.5f;
		Vector2 vector = new Vector2(this.buttonOrigin.x - num3 * 0.5f * num2, this.buttonOrigin.y + num5);
		if (textDirection == TextDirection.RIGHT_TO_LEFT && this.titleLabel != null)
		{
			vector.x += this.titleLabel.textRect.width;
		}
		foreach (LabelButton labelButton3 in this.buttons)
		{
			if (labelButton3.isVisible)
			{
				labelButton3.SetPosition(vector);
				vector = new Vector2(vector.x, vector.y + this.buttonHeight);
			}
		}
	}

	// Token: 0x06001B34 RID: 6964 RVA: 0x000B9BEC File Offset: 0x000B7DEC
	public override void Release()
	{
		DailyChallenge.Instance.SignalChange -= this.OnDailyChallengeChange;
		Platform.Instance.SignalConnectionChange -= this.OnPlatformConnectionChange;
		Platform.Instance.SignalInternetConnectivityChange -= this.OnInternetConnectivityChange;
	}

	// Token: 0x06001B35 RID: 6965 RVA: 0x000B9C3B File Offset: 0x000B7E3B
	public override void HandleOrientationChanged()
	{
		base.HandleOrientationChanged();
		if (this.achievementPanel != null)
		{
			this.achievementPanel.SetPosition(this.AchievementPosition);
		}
	}

	// Token: 0x06001B36 RID: 6966 RVA: 0x000B9C5C File Offset: 0x000B7E5C
	public override void HandleThemeChanged(Theme newTheme)
	{
		base.HandleThemeChanged(newTheme);
		ConfirmationPopupScreen miniversaryCrossPromoPopup = this._miniversaryCrossPromoPopup;
		if (miniversaryCrossPromoPopup == null)
		{
			return;
		}
		miniversaryCrossPromoPopup.HandleThemeChanged(newTheme);
	}

	// Token: 0x06001B37 RID: 6967 RVA: 0x000B9C78 File Offset: 0x000B7E78
	public override void HandleLocaleChanged(Locale newLocale)
	{
		if (this.titleLabel != null)
		{
			LocalizedString @string = newLocale.GetString(StringId.MINI_METRO);
			this.SetTitleText(@string.localString, @string.locale.TextDirection);
		}
		if (this.dailyChallengeButton != null)
		{
			this.dailyChallengeButton.StringKey = this.DailyChallengeLabel;
		}
		ConfirmationPopupScreen miniversaryCrossPromoPopup = this._miniversaryCrossPromoPopup;
		if (miniversaryCrossPromoPopup != null)
		{
			miniversaryCrossPromoPopup.HandleLocaleChanged(newLocale);
		}
		this.RepositionButtons();
	}

	// Token: 0x06001B38 RID: 6968 RVA: 0x000B9CE4 File Offset: 0x000B7EE4
	public override void HandleGameArchivesChanged()
	{
		base.HandleGameArchivesChanged();
		bool hasAnySavedGames = Profile.Instance.HasAnySavedGames;
		if (hasAnySavedGames != this.resumeButton.isVisible)
		{
			this.resumeButton.isVisible = hasAnySavedGames;
			this.RepositionButtons();
		}
	}

	// Token: 0x06001B39 RID: 6969 RVA: 0x000B9D22 File Offset: 0x000B7F22
	public override void HandleTransitionIn(global::UI.Screen previousScreen)
	{
		base.HandleTransitionIn(previousScreen);
		this.RepositionButtons();
	}

	// Token: 0x06001B3A RID: 6970 RVA: 0x000B9D31 File Offset: 0x000B7F31
	public override void HandleTransitionedIn()
	{
		base.HandleTransitionedIn();
		Input.backButtonLeavesApp = true;
	}

	// Token: 0x06001B3B RID: 6971 RVA: 0x000B9D3F File Offset: 0x000B7F3F
	public override void HandleTransitionOut(global::UI.Screen nextScreen)
	{
		base.HandleTransitionOut(nextScreen);
		Input.backButtonLeavesApp = false;
	}

	// Token: 0x06001B3C RID: 6972 RVA: 0x000B9D50 File Offset: 0x000B7F50
	private void SetTitleText(string title, TextDirection direction)
	{
		if (this.titleLabel == null)
		{
			return;
		}
		if (title.Length > 0 && title[title.Length - 1] == 'o')
		{
			title = title.Substring(0, title.Length - 1);
		}
		this.titleLabel.SetText(title, direction);
		FCharInfo charInfo = this.titleLabel.letterQuadLines[0].quads[0].charInfo;
		float num = charInfo.offsetY + charInfo.height;
		this.titleLabel.SetPosition(this.titleLabel.GetPosition().x, this.defaultTitleLabelY + (num - this.defaultTitleLabelHeight));
	}

	// Token: 0x1700072F RID: 1839
	// (get) Token: 0x06001B3D RID: 6973 RVA: 0x000B9DFC File Offset: 0x000B7FFC
	private StringKey DailyChallengeLabel
	{
		get
		{
			if (Main.IsMobile)
			{
				return StringId.DAILY;
			}
			LocalizedString @string = LocaleDatabase.Instance.CurrentLocale.GetString(StringId.DAILY_CHALLENGE);
			FLetterQuadLine[] quadInfoForText = this.buttonPanel.GetButtonFont(ButtonFlags.XLARGE).GetFFont(@string.locale).GetQuadInfoForText(@string, null);
			if (quadInfoForText.Length != 0)
			{
				Rect bounds = quadInfoForText[0].bounds;
				float num = global::UI.Screen.MARGIN + bounds.height * 1.5f + bounds.width + global::UI.Screen.MARGIN;
				if (this.titleLabel != null && num > this.defaultTitleLabelLength * 1.1f)
				{
					return StringId.DAILY;
				}
			}
			return StringId.DAILY_CHALLENGE;
		}
	}

	// Token: 0x06001B3E RID: 6974 RVA: 0x000B9EB7 File Offset: 0x000B80B7
	private void OnPlay(Button button, FTouch position)
	{
		base.Menu.Option = MenuOption.City;
	}

	// Token: 0x06001B3F RID: 6975 RVA: 0x000B3A4D File Offset: 0x000B1C4D
	private void OnUgcPlay(Button button, FTouch position)
	{
		base.Menu.Option = MenuOption.UgcCity;
	}

	// Token: 0x06001B40 RID: 6976 RVA: 0x000B9EC8 File Offset: 0x000B80C8
	private void OnResume(Button button, FTouch position)
	{
		Profile instance = Profile.Instance;
		if (!instance.HasAnySavedGames)
		{
			return;
		}
		if (instance.ForeignSavedGames.Count > 0)
		{
			base.Menu.Option = MenuOption.Resume;
			return;
		}
		if (instance.LocalSavedGame != null)
		{
			base.Menu.StartGame(new Game(instance.LocalSavedGame, false));
			AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateEvent(AudioSystem.Instance.DspTime, AudioEventType.StartGame, base.Menu.City.City.Clock, 0.5f, 1f, null, -1f));
		}
	}

	// Token: 0x06001B41 RID: 6977 RVA: 0x000B9F66 File Offset: 0x000B8166
	private void OnDailyChallenge(Button button, FTouch position)
	{
		base.Menu.Option = MenuOption.DailyChallenge;
	}

	// Token: 0x06001B42 RID: 6978 RVA: 0x000B9F74 File Offset: 0x000B8174
	private void OnDailyChallengeChange(DailyChallenge challenge)
	{
		this.UpdateDailyChallengeState();
	}

	// Token: 0x06001B43 RID: 6979 RVA: 0x000B9F7C File Offset: 0x000B817C
	private void UpdateDailyChallengeState()
	{
		if (this.dailyChallengeButton == null)
		{
			return;
		}
		if (Main.IsRetailDemo)
		{
			return;
		}
		bool flag = DailyChallenge.Instance.CanPlay && !DailyChallenge.Instance.HasBeenPlayedLocally;
		if (DailyChallenge.Instance.State == DailyChallengeState.PollingLeaderboard)
		{
			flag = false;
		}
		this.dailyChallengeButton.IsNewIndicatorVisible = flag;
	}

	// Token: 0x06001B44 RID: 6980 RVA: 0x000B9FD2 File Offset: 0x000B81D2
	private void OnOptions(Button button, FTouch position)
	{
		base.Menu.Option = MenuOption.Options;
	}

	// Token: 0x06001B45 RID: 6981 RVA: 0x000B9FE0 File Offset: 0x000B81E0
	private void OnLogout(Button button, FTouch position)
	{
		Profile.Instance.LogoutAaProfile();
		base.Menu.Option = MenuOption.SelectProfile;
	}

	// Token: 0x06001B46 RID: 6982 RVA: 0x000B9FF9 File Offset: 0x000B81F9
	private void OnExit(Button button, FTouch position)
	{
		Main.Instance.Exit();
	}

	// Token: 0x06001B47 RID: 6983 RVA: 0x000BA005 File Offset: 0x000B8205
	private void OnStudio(Button button, FTouch position)
	{
		base.Menu.Option = MenuOption.Studio;
	}

	// Token: 0x06001B48 RID: 6984 RVA: 0x000BA014 File Offset: 0x000B8214
	private void OnShowAchievements(Button button, FTouch position)
	{
		Platform.Instance.ShowAchievementsUI();
	}

	// Token: 0x06001B49 RID: 6985 RVA: 0x000BA020 File Offset: 0x000B8220
	private void OnPlatformConnectionChange(Platform platform)
	{
		this.UpdateAchievementState();
	}

	// Token: 0x06001B4A RID: 6986 RVA: 0x000BA020 File Offset: 0x000B8220
	private void OnInternetConnectivityChange(Platform platform, bool hasInternetConnectivity)
	{
		this.UpdateAchievementState();
	}

	// Token: 0x06001B4B RID: 6987 RVA: 0x000BA028 File Offset: 0x000B8228
	private void UpdateAchievementState()
	{
		LabelButton labelButton = this.achievementButton;
	}

	// Token: 0x06001B4C RID: 6988 RVA: 0x000BA034 File Offset: 0x000B8234
	// Note: this type is marked as 'beforefieldinit'.
	static HomeScreen()
	{
		float[] array = new float[2];
		array[0] = 0.5f;
		HomeScreen.PanelAnchorX = new DeviceVariable<float>(array);
		HomeScreen.PanelPosition = new DeviceVariable<Vector2>(new Vector2[]
		{
			new Vector2(50f, 40f),
			new Vector2(0f, 40f)
		});
	}

	// Token: 0x040012AB RID: 4779
	private Panel buttonPanel;

	// Token: 0x040012AC RID: 4780
	private Label titleLabel;

	// Token: 0x040012AD RID: 4781
	private float defaultTitleLabelLength;

	// Token: 0x040012AE RID: 4782
	private float defaultTitleLabelHeight;

	// Token: 0x040012AF RID: 4783
	private float defaultTitleLabelY;

	// Token: 0x040012B0 RID: 4784
	private List<LabelButton> buttons = new List<LabelButton>();

	// Token: 0x040012B1 RID: 4785
	private LabelButton resumeButton;

	// Token: 0x040012B2 RID: 4786
	private LabelButton dailyChallengeButton;

	// Token: 0x040012B3 RID: 4787
	private LabelButton achievementButton;

	// Token: 0x040012B4 RID: 4788
	private Panel achievementPanel;

	// Token: 0x040012B5 RID: 4789
	private ConfirmationPopupScreen _miniversaryCrossPromoPopup;

	// Token: 0x040012B6 RID: 4790
	private LabelButton _miniversaryButton;

	// Token: 0x040012B7 RID: 4791
	private string _miniversaryAtlasName;

	// Token: 0x040012B8 RID: 4792
	private Vector2 buttonOrigin;

	// Token: 0x040012B9 RID: 4793
	private float buttonHeight;

	// Token: 0x040012BA RID: 4794
	private static DeviceVariable<float> MiniversaryButtonScale = new DeviceVariable<float>(new float[] { 0.2f, 0.4f });

	// Token: 0x040012BB RID: 4795
	private static readonly DateTime MiniversaryCutOffDate = new DateTime(2024, 1, 1);

	// Token: 0x040012BC RID: 4796
	private Vector2 unmodifiedAchievementPosition = Vector2.zero;

	// Token: 0x040012BD RID: 4797
	private static DeviceVariable<float> PanelAnchorX;

	// Token: 0x040012BE RID: 4798
	private static DeviceVariable<Vector2> PanelPosition;
}
