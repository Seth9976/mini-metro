using System;
using System.Collections.Generic;
using Metro;
using UI;
using UnityEngine;

// Token: 0x0200027A RID: 634
public class ProfileSelectScreen : MenuScreen, ILocalized
{
	// Token: 0x06001BA4 RID: 7076 RVA: 0x000BD60C File Offset: 0x000BB80C
	public ProfileSelectScreen(Menu menu)
		: base(menu)
	{
		if (ProfileSelectScreen.ageRatingIcon == null)
		{
			ProfileSelectScreen.ageRatingIcon = GameObject.Find("CADPA Age Icon");
			ProfileSelectScreen.ageRatingSprite = ProfileSelectScreen.ageRatingIcon.GetComponent<SpriteRenderer>();
		}
		ProfileSelectScreen.ageRatingIcon.transform.SetParent(Main.Instance.Scene.OverlayStage.transform);
		this.ageRatingLogoPosition = new Vector3(Futile.screen.halfWidth - 25f + Platform.Instance.GetSafeAreaOffset(CardinalDirection.EAST).x, Futile.screen.halfHeight - 25f, 0f);
		ProfileSelectScreen.ageRatingIcon.transform.localPosition = this.ageRatingLogoPosition;
		ProfileSelectScreen.ageRatingIcon.SetActive(false);
		Locale currentLocale = LocaleDatabase.Instance.CurrentLocale;
		this.textColor = new CircadianColor(global::UI.Constants.BLACK.DayColor, global::UI.Constants.BLACK.NightColor);
		this.backgroundColor = new CircadianColor(global::UI.Constants.CITY_BACKGROUND.DayColor, global::UI.Constants.CITY_BACKGROUND.NightColor);
		this.iconColor = new CircadianColor(global::UI.Constants.WHITE.DayColor, global::UI.Constants.WHITE.NightColor);
		base.Scale = 0.65f;
		base.Rotation = 45f;
		this.highlightRectangle = new FInstancedGeoSprite(GeoFactory.Instance.UnitSquare, Main.Instance.Scene.MenuBackgroundPartitionId, 0, FInstancedGeoShader.Standard);
		this.highlightRectangle.color = global::UI.Constants.CITY_BACKGROUND;
		this.highlightRectangle.scaleX = ProfileSelectScreen.HighlightDimensions.x;
		this.highlightRectangle.scaleY = ProfileSelectScreen.HighlightDimensions.y;
		this.highlightRectangle.x = ProfileSelectScreen.HighlightPosition.x;
		this.highlightRectangle.y = ProfileSelectScreen.HighlightPosition.y;
		base.LocalFrame.AddChild(this.highlightRectangle);
		TextDirection textDirection = currentLocale.TextDirection;
		this.infoPanel = new FContainer();
		this.infoPanel.SetPosition(ProfileSelectScreen.InfoPanelPosition);
		this.metadataFont = ProfileSelectScreen.MetadataFont;
		this.metadataValueFont = ProfileSelectScreen.MetadataValueFont;
		this.isbnWarningFont = ProfileSelectScreen.IsbnWarningFont;
		this.isbnInfoFont = ProfileSelectScreen.IsbnInfoFont;
		this.ageRatingHeadingFont = ProfileSelectScreen.AgeRatingHeadingFont;
		this.ageRatingFont = ProfileSelectScreen.AgeRatingFont;
		this.lastPlayedHeading = new Label(this.theme, StringId.AAK_LAST_PLAYED, this.metadataFont, this.textColor, TextJustification.Left, -1f, Main.Instance.Scene.MenuDetailPartitionId, 0, null);
		this.lastPlayedHeading.anchorX = 0f;
		this.lastPlayedHeading.BackgroundColor = this.backgroundColor;
		this.lastPlayedHeading.SetPosition(ProfileSelectScreen.LastPlayedHeadingPosition);
		this.infoPanel.AddChild(this.lastPlayedHeading);
		this.lastPlayedValue = new Label(this.theme, new LocalizedString(currentLocale, "datetime"), this.metadataValueFont, this.textColor, TextJustification.Left, -1f, Main.Instance.Scene.MenuDetailPartitionId, 0, null);
		this.lastPlayedValue.anchorX = 0f;
		this.lastPlayedValue.BackgroundColor = this.backgroundColor;
		this.lastPlayedValue.SetPosition(ProfileSelectScreen.LastPlayedValuePosition);
		this.infoPanel.AddChild(this.lastPlayedValue);
		this.UpdateMetadataLabels();
		this.editButton = new IconCircleButton(this.theme, Icon.Type.EDIT, this.iconColor, this.buttonContext, true, 0, 1f, 2.2f);
		this.editButton.SetPosition(ProfileSelectScreen.ProfileButtonPosition - ProfileSelectScreen.ProfileButtonOffset);
		this.editButton.scale = ProfileSelectScreen.ProfileButtonScale;
		this.editButton.Color = global::UI.Constants.BLACK;
		this.editButton.SignalPress += this.OnEdit;
		this.infoPanel.AddChild(this.editButton);
		this.deleteButton = new IconCircleButton(this.theme, Icon.Type.DELETE_RUBBISH_BIN, this.iconColor, this.buttonContext, true, 0, 1f, 2.2f);
		this.deleteButton.SetPosition(ProfileSelectScreen.ProfileButtonPosition);
		this.deleteButton.scale = ProfileSelectScreen.ProfileButtonScale;
		this.deleteButton.Color = global::UI.Constants.BLACK;
		this.deleteButton.SignalPress += this.OnDelete;
		this.infoPanel.AddChild(this.deleteButton);
		base.LocalFrame.AddChild(this.infoPanel);
		this.playPanel = new Panel(this.theme, -1f, false, null);
		ButtonFlags buttonFlags = this.GetButtonFlags(ButtonFlags.MEDIUM);
		this.loginButton = this.playPanel.AddButton(StringId.AAK_LOGIN, buttonFlags, new Icon(this.theme, CardinalDirection.SOUTH, global::UI.Constants.BLACK, -1f, 0), new Button.TouchEventDelegate(this.OnSelect), 1f, KeyCode.Return, 0, true);
		this.loginButton.AudioProfile = UIAudioProfile.StartGame;
		this.loginButton.SignalMouseIn += this.OnButtonOver;
		this.loginButton.SignalMouseOut += this.OnButtonOut;
		this.loginButton.TouchPriorityOverride = global::UI.Constants.HIGH_TOUCH_PRIORITY;
		this.createButton = this.playPanel.AddButton(StringId.AAK_CREATE_PROFILE, buttonFlags, new Icon(this.theme, CardinalDirection.EAST, global::UI.Constants.BLACK, -1f, 0), new Button.TouchEventDelegate(this.OnSelect), 1f, KeyCode.Return, 0, false);
		this.createButton.AudioProfile = UIAudioProfile.StartGame;
		this.createButton.SignalMouseIn += this.OnButtonOver;
		this.createButton.SignalMouseOut += this.OnButtonOut;
		this.createButton.TouchPriorityOverride = global::UI.Constants.HIGH_TOUCH_PRIORITY;
		Vector2 vector = new Vector2(-100f, Futile.screen.height - 200f) / Main.Instance.AspectScale;
		Rect rect = new Rect(vector, ProfileSelectScreen.AgeRatingButtonSize);
		this.ageRatingButton = new HitboxButton(rect, 0f, this.buttonContext);
		this.ageRatingButton.SignalRelease += this.OnAgeRating;
		this.playPanel.AddChild(this.ageRatingButton);
		this.isbnPanel = new Panel(this.theme, -1f, false, null);
		Locale locale = LocaleDatabase.Instance.GetLocale("zh_CN");
		this.isbnWarning = new Label(this.theme, locale.GetString(StringId.AAK_ISBN_WARNING), this.isbnWarningFont, global::UI.Constants.BLACK, TextJustification.Center, -1f, Main.Instance.Scene.MenuDetailPartitionId, 0, null);
		this.isbnPanel.AddLabel(this.isbnWarning);
		this.isbnInfo = new Label(this.theme, locale.GetString(StringId.AAK_ISBN_INFO), this.isbnInfoFont, global::UI.Constants.BLACK, TextJustification.Left, -1f, Main.Instance.Scene.MenuDetailPartitionId, 0, null);
		this.isbnInfo.anchorX = 0f;
		this.isbnPanel.AddLabel(this.isbnInfo, ProfileSelectScreen.IsbnInfoPosition);
		List<Vector2> profileCityButtonLocations = base.Menu.City.GetProfileCityButtonLocations();
		Vector2 localPosition = base.GetLocalPosition(profileCityButtonLocations[0], ProfileSelectScreen.stationOffset);
		Vector2 localPosition2 = base.GetLocalPosition(profileCityButtonLocations[1], ProfileSelectScreen.stationOffset);
		this.scrollPanel = this.playPanel.AddScrollPanel(localPosition, localPosition2);
		this.scrollPanel.SignalPosition += this.UpdatePosition;
		this.scrollPanel.SignalDocking += this.OnDock;
		this.scrollPanel.SignalScrollStart += this.OnScrollStart;
		this.scrollPanel.SignalScrollEnd += this.OnScrollEnd;
		this.playPanel.Build(0.5f, 0.5f);
		base.LocalFrame.AddPanel(this.playPanel);
		this.isbnPanel.Build(0.5f, 0.5f);
		base.LocalFrame.AddPanel(this.isbnPanel, ProfileSelectScreen.IsbnPanelPosition + new Vector2(-300f, 0f) / (Main.Instance.AspectScale * 2f));
		this.isbnPanel.scale = 0.6f / Main.Instance.AspectScale;
		this.RepositionPanels();
		Station hostStation = base.Menu.City.GetHostStation(MenuOption.SelectProfile);
		base.SetPosition(hostStation, ProfileSelectScreen.stationOffset);
		this.origin = base.Position;
		LocaleDatabase.Instance.AddLocalizedObject(this);
		this.deleteConfirmationPopup = new ConfirmationPopupScreen(menu, base.Scale, StringId.AAK_DELETE_PROFILE_CONFIRM, new Action(this.OnDeleteConfirmed), new Action(this.OnDeleteCanceled));
		Panel panel = new Panel(base.Theme, ProfileSelectScreen.AgeRatingPopupWidth, false, null);
		panel.AddLabel(new Label(base.Theme, locale.GetString(StringId.AAK_AGE_NOTICE_HEADING), this.ageRatingHeadingFont, global::UI.Constants.BLACK, TextJustification.Center, -1f, Main.Instance.Scene.MenuDetailPartitionId, 1, null)
		{
			anchorX = 0.5f
		}, new Vector2(ProfileSelectScreen.AgeRatingPopupWidth * 0.5f, 220f));
		Label label = panel.AddParagraph(locale.GetString(StringId.AAK_AGE_NOTICE), this.ageRatingFont, TextJustification.Left, 4f, 4f);
		label.anchorX = 0f;
		label.SetPosition(new Vector2(0f, 170f));
		panel.AddTickButton(70f, 1, new Button.TouchEventDelegate(this.OnAgeRatingDismissed)).SetPosition(new Vector2(panel.Width * 0.5f, -200f));
		panel.Build(0.5f, 0f);
		this.ageRatingPopup = new PopupScreen(menu);
		this.ageRatingPopup.Frame.AddPanel(panel);
		this.ageRatingPopup.Scale = base.Scale;
	}

	// Token: 0x06001BA5 RID: 7077 RVA: 0x000BE0B5 File Offset: 0x000BC2B5
	private ButtonFlags GetButtonFlags(ButtonFlags defaultFlags)
	{
		if ((Main.Instance.DeviceTraits & DeviceTraits.Tablet) == DeviceTraits.Tablet)
		{
			return ButtonFlags.SMALL;
		}
		return defaultFlags;
	}

	// Token: 0x06001BA6 RID: 7078 RVA: 0x000BE0CC File Offset: 0x000BC2CC
	private void UpdatePosition(Vector2 position, float percentage, bool overThreshold)
	{
		base.Menu.SetLocalPosition(position, false);
		if (overThreshold)
		{
			base.GlobalFrame.CancelButtonTouches();
			base.LocalFrame.CancelButtonTouches();
		}
		float num = 0f;
		CityScreenButton cityScreenButton = null;
		for (int i = 0; i < this.profileButtons.Count; i++)
		{
			float num2 = Math.Abs(base.GetLocalPosition(this.ButtonPositionToLocal(this.profileButtons[i].GetPosition()), ProfileSelectScreen.stationScrollOffset).x - position.x);
			if (cityScreenButton == null || num2 < num)
			{
				cityScreenButton = this.profileButtons[i];
				num = num2;
			}
		}
		if (cityScreenButton != null)
		{
			this.FocusProfile(cityScreenButton, true);
		}
	}

	// Token: 0x06001BA7 RID: 7079 RVA: 0x000BE173 File Offset: 0x000BC373
	private void OnDock(int profileIndex)
	{
		this.profileButtons[profileIndex].Dock(true);
	}

	// Token: 0x06001BA8 RID: 7080 RVA: 0x000BE187 File Offset: 0x000BC387
	private void OnScrollStart()
	{
		if (this.editButton != null)
		{
			this.editButton.IsLocked = true;
		}
		if (this.deleteButton != null)
		{
			this.deleteButton.IsLocked = true;
		}
	}

	// Token: 0x06001BA9 RID: 7081 RVA: 0x000BE1B4 File Offset: 0x000BC3B4
	private void OnScrollEnd(bool organic)
	{
		if (this.editButton != null)
		{
			this.editButton.IsLocked = false;
		}
		if (this.deleteButton != null)
		{
			this.deleteButton.IsLocked = false;
		}
		if (organic)
		{
			AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateUIEvent(UIEventType.CitySelected, this.selection, null, -1f, GameScreen.None, false));
		}
	}

	// Token: 0x06001BAA RID: 7082 RVA: 0x000BE210 File Offset: 0x000BC410
	public override void Update(TimeInterval time)
	{
		base.Update(time);
		this.buttonContext.Update();
		if (this.selection == null && this.profileButtons.Count > 0)
		{
			this.SelectProfile(this.profileButtons[0], false);
		}
		this.UpdateInfoPanel();
		if (this.profileButtons.Count <= 0)
		{
			return;
		}
		CityScreenButton cityScreenButton = null;
		float num = -1f;
		Vector2 vector = this.origin - this.ButtonPositionToLocal(this.profileButtons[0].GetPosition());
		for (int i = 0; i < this.profileButtons.Count; i++)
		{
			CityScreenButton cityScreenButton2 = this.profileButtons[i];
			Vector2 vector2 = this.ButtonPositionToLocal(cityScreenButton2.GetPosition());
			float num2 = 1000f;
			if (this.scrollPanel.TargetSnapPoint == -1 || this.scrollPanel.TargetSnapPoint == i || cityScreenButton2.WasFocus)
			{
				num2 = (vector2 - base.Menu.City.Position + vector).magnitude;
			}
			if (this.lockFocusToSelection && this.selection == cityScreenButton2)
			{
				num2 = 0f;
			}
			cityScreenButton2.FocalDistance = num2;
			if (cityScreenButton == null || num > num2)
			{
				cityScreenButton = cityScreenButton2;
				num = num2;
			}
		}
		float num3 = 0f;
		if (cityScreenButton != null && cityScreenButton.IsAlternate)
		{
			num3 = cityScreenButton.AlphaScale;
		}
		CircadianColor.LerpInto(this.textColor, global::UI.Constants.BLACK, global::UI.Constants.ALTERNATE_CITY_WHITE, num3);
		CircadianColor.LerpInto(this.backgroundColor, global::UI.Constants.CITY_BACKGROUND, global::UI.Constants.ALTERNATE_CITY_BACKGROUND, num3);
		CircadianColor.LerpInto(this.iconColor, global::UI.Constants.WHITE, global::UI.Constants.BLACK, num3);
		this.highlightRectangle.color = this.backgroundColor;
		this.editButton.SetColor(Color32.Lerp(global::UI.Constants.BLACK, global::UI.Constants.ALTERNATE_CITY_WHITE, num3), false);
		this.editButton.UpdateIconColor();
		if (this.selection != null && !this.selection.IsLocked)
		{
			int num4 = 0;
			if (Input.GetKeyDown(KeyCode.LeftArrow))
			{
				num4 = -1;
			}
			else if (Input.GetKeyDown(KeyCode.RightArrow))
			{
				num4 = 1;
			}
			if (num4 != 0)
			{
				num4 += this.profileButtons.IndexOf(this.selection);
				if (num4 >= 0 && num4 < this.profileButtons.Count)
				{
					this.SelectProfile(this.profileButtons[num4], true);
					AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateUIEvent(UIEventType.CitySelected, this.profileButtons[num4], null, -1f, GameScreen.None, false));
				}
			}
		}
		if (this.scrollPanel != null)
		{
			this.scrollPanel.SetLocalPosition(base.Menu.City.Position);
		}
		this.deleteConfirmationPopup.Position = base.Position;
	}

	// Token: 0x06001BAB RID: 7083 RVA: 0x000BE4DC File Offset: 0x000BC6DC
	public override void FixedUpdate(TimeInterval time)
	{
		if (this.scrollPanel != null)
		{
			this.scrollPanel.Update(time);
		}
	}

	// Token: 0x06001BAC RID: 7084 RVA: 0x000BE4F4 File Offset: 0x000BC6F4
	public override void HandleTransitionIn(global::UI.Screen previousScreen)
	{
		Station hostStation = base.Menu.City.GetHostStation(MenuOption.SelectProfile);
		base.SetPosition(hostStation, ProfileSelectScreen.stationOffset);
		this.BuildProfilePanel(false);
		base.LocalFrame.IsLocked = true;
		base.HandleTransitionIn(previousScreen);
		this.UpdatePlayButtons(Profile.Instance.GameMode);
		this.lockFocusToSelection = true;
	}

	// Token: 0x06001BAD RID: 7085 RVA: 0x000BE558 File Offset: 0x000BC758
	public override void HandleTransitionedIn()
	{
		if (this.scrollPanel != null)
		{
			this.scrollPanel.SetTouchCoordinates(this.profileButtons[0].LocalToGlobal(new Vector2(0f, 0f)), this.profileButtons[this.profileButtons.Count - 1].LocalToGlobal(new Vector2(0f, 0f)));
			this.scrollPanel.SetNumSnapPoints(this.profileButtons.Count);
		}
		for (int i = 0; i < this.profileButtons.Count; i++)
		{
			this.profileButtons[i].IsEnabled = true;
			this.profileButtons[i].HandleTransitionedIn();
		}
		this.deleteButton.IsLocked = false;
		this.editButton.IsLocked = false;
		base.LocalFrame.IsLocked = false;
		this.lockFocusToSelection = false;
		ProfileSelectScreen.ageRatingSprite.enabled = true;
		ProfileSelectScreen.ageRatingIcon.SetActive(true);
		this.ageRatingButton.IsLocked = false;
	}

	// Token: 0x06001BAE RID: 7086 RVA: 0x000BE660 File Offset: 0x000BC860
	public override void HandleTransitionOut(global::UI.Screen nextScreen)
	{
		base.HandleTransitionOut(nextScreen);
		for (int i = 0; i < this.profileButtons.Count; i++)
		{
			this.profileButtons[i].IsEnabled = false;
			this.profileButtons[i].HandleTransitionOut();
		}
		base.LocalFrame.IsLocked = true;
		this.lockFocusToSelection = true;
		ProfileSelectScreen.ageRatingIcon.SetActive(false);
		this.ageRatingButton.IsLocked = true;
	}

	// Token: 0x06001BAF RID: 7087 RVA: 0x000BE6D7 File Offset: 0x000BC8D7
	public override void HandleOrientationChanged()
	{
		base.HandleOrientationChanged();
		this.RepositionPanels();
	}

	// Token: 0x06001BB0 RID: 7088 RVA: 0x000BE6E8 File Offset: 0x000BC8E8
	public override void HandleLocaleChanged(Locale newLocale)
	{
		base.HandleLocaleChanged(newLocale);
		this.lastPlayedHeading.HandleLocaleChanged(newLocale);
		this.lastPlayedValue.HandleLocaleChanged(newLocale);
		for (int i = 0; i < this.profileButtons.Count; i++)
		{
			this.profileButtons[i].HandleLocaleChanged(newLocale);
		}
		this.UpdateMetadataLabels();
	}

	// Token: 0x06001BB1 RID: 7089 RVA: 0x000BE742 File Offset: 0x000BC942
	public override void HandleApplicationLostFocus()
	{
		this.scrollPanel.CancelPress();
	}

	// Token: 0x06001BB2 RID: 7090 RVA: 0x000BE750 File Offset: 0x000BC950
	private void UpdateInfoPanel()
	{
		if (this.selection == null)
		{
			this.editButton.IsEnabled = false;
			this.deleteButton.IsEnabled = false;
			this.loginButton.isVisible = false;
			this.createButton.isVisible = true;
			return;
		}
		if (this.infoPanel.alpha == 0)
		{
			this.UpdateMetadataLabels();
		}
		if (this.selection.DockProgress > 0f)
		{
			int num = (int)(this.selection.DockProgress * 255f);
			this.lastPlayedHeading.Opacity = num;
			this.lastPlayedValue.Opacity = num;
			this.infoPanel.alpha = num;
		}
		else
		{
			this.infoPanel.alpha = 0;
		}
		if (this.selection is ProfileButton)
		{
			this.editButton.isVisible = true;
			this.editButton.IsEnabled = true;
			this.deleteButton.isVisible = true;
			this.deleteButton.IsEnabled = true;
			this.loginButton.isVisible = true;
			this.createButton.isVisible = false;
			return;
		}
		this.editButton.isVisible = false;
		this.editButton.IsEnabled = false;
		this.deleteButton.isVisible = false;
		this.deleteButton.IsEnabled = false;
		this.loginButton.isVisible = false;
		this.createButton.isVisible = true;
	}

	// Token: 0x06001BB3 RID: 7091 RVA: 0x000BE8A4 File Offset: 0x000BCAA4
	private bool BuildProfilePanel(bool hotload)
	{
		global::Metro.Debug.Log("Building the profile select screen's profile panel.");
		List<Vector2> profileCityButtonLocations = base.Menu.City.GetProfileCityButtonLocations();
		Vector2 vector = profileCityButtonLocations[0];
		Vector2 vector2 = this.LocalToButtonDisplacement(profileCityButtonLocations[1] - profileCityButtonLocations[0]);
		if (this.profileButtons.Count > 0)
		{
			vector = this.profileButtons[0].GetPosition();
		}
		else
		{
			vector = this.LocalToButtonPosition(vector);
		}
		for (int i = 0; i < this.profileButtons.Count; i++)
		{
			CityScreenButton cityScreenButton = this.profileButtons[i];
			CityScreenButton cityScreenButton2 = this.selection;
			this.buttonContext.RemoveButton(this.profileButtons[i]);
		}
		this.profileButtons.Clear();
		if (this.profilePanel != null)
		{
			base.GlobalFrame.RemovePanel(this.profilePanel, false);
		}
		this.profilePanel = new Panel(this.theme, -1f, false, this.buttonContext);
		List<AaProfileData> list = new List<AaProfileData>();
		foreach (AaProfileData aaProfileData in Profile.Instance.AllAaProfiles())
		{
			list.Add(aaProfileData);
		}
		AaProfileData activeProfile = Profile.Instance.ActiveAaProfile;
		list.Sort(delegate(AaProfileData a, AaProfileData b)
		{
			if (a == activeProfile)
			{
				return -1;
			}
			if (b == activeProfile)
			{
				return 1;
			}
			return -a.LastPlayedUtcTimestamp.CompareTo(b.LastPlayedUtcTimestamp);
		});
		foreach (AaProfileData aaProfileData2 in list)
		{
			ProfileButton profileButton = this.profilePanel.AddProfileButton(aaProfileData2, new Button.TouchEventDelegate(this.OnProfileButtonSelected));
			profileButton.SetPosition(vector + vector2 * (float)this.profileButtons.Count);
			profileButton.IsEnabled = false;
			this.profileButtons.Add(profileButton);
		}
		if (Profile.Instance.AllAaProfiles().Count < 2)
		{
			CreateProfileButton createProfileButton = this.profilePanel.AddCreateProfileButton(new Button.TouchEventDelegate(this.OnProfileButtonSelected));
			createProfileButton.SetPosition(vector + vector2 * (float)this.profileButtons.Count);
			createProfileButton.IsEnabled = false;
			this.profileButtons.Add(createProfileButton);
		}
		this.profilePanel.Build(0f, 0f);
		base.GlobalFrame.AddPanel(this.profilePanel, Vector2.zero);
		Vector2 localPosition = base.GetLocalPosition(profileCityButtonLocations[0], ProfileSelectScreen.stationOffset);
		Vector2 localPosition2 = base.GetLocalPosition(profileCityButtonLocations[0] + (profileCityButtonLocations[1] - profileCityButtonLocations[0]) * (float)(this.profileButtons.Count - 1), ProfileSelectScreen.stationOffset);
		this.scrollPanel.SetLocalCoordinates(localPosition, localPosition2);
		this.scrollPanel.Reset();
		if (hotload)
		{
			this.scrollPanel.SetTouchCoordinates(this.profileButtons[0].LocalToGlobal(new Vector2(0f, 0f)), this.profileButtons[this.profileButtons.Count - 1].LocalToGlobal(new Vector2(0f, 0f)));
			this.scrollPanel.SetNumSnapPoints(this.profileButtons.Count);
			for (int j = 0; j < this.profileButtons.Count; j++)
			{
				this.profileButtons[j].IsEnabled = true;
				this.profileButtons[j].HandleTransitionedIn();
			}
		}
		this.selection = null;
		return true;
	}

	// Token: 0x06001BB4 RID: 7092 RVA: 0x000BEC64 File Offset: 0x000BCE64
	private void UpdatePlayButtons(GameMode newGameMode)
	{
		this.loginButton.BackgroundColor = base.Menu.GetModeColor(newGameMode, false);
		if (this.selection != null)
		{
			this.loginButton.IsEnabled = true;
		}
	}

	// Token: 0x06001BB5 RID: 7093 RVA: 0x000B3088 File Offset: 0x000B1288
	private Vector2 LocalToButtonPosition(Vector2 localPosition)
	{
		return (localPosition - base.Position).GetRotatedVector(base.Rotation) / base.Scale;
	}

	// Token: 0x06001BB6 RID: 7094 RVA: 0x000BEC92 File Offset: 0x000BCE92
	private Vector2 LocalToButtonDisplacement(Vector2 localDisplacement)
	{
		return localDisplacement.GetRotatedVector(base.Rotation) / base.Scale;
	}

	// Token: 0x06001BB7 RID: 7095 RVA: 0x000BECAB File Offset: 0x000BCEAB
	private Vector2 ButtonPositionToLocal(Vector2 buttonPosition)
	{
		return (buttonPosition * base.Scale).GetRotatedVector(base.Rotation * -1f) + this.origin;
	}

	// Token: 0x06001BB8 RID: 7096 RVA: 0x000BECD8 File Offset: 0x000BCED8
	private void RepositionPanels()
	{
		Vector2 vector = (new Vector2(Futile.screen.halfWidth - this.playPanel.Dimensions.width * 0.5f * Main.Instance.AspectScale - global::UI.Screen.MARGIN, -Futile.screen.halfHeight + this.playPanel.Dimensions.height * 0.5f * Main.Instance.AspectScale + global::UI.Screen.MARGIN) + Platform.Instance.GetSafeAreaOffset(CardinalDirection.EAST)) / Main.Instance.AspectScale;
		this.playPanel.SetPosition(vector);
	}

	// Token: 0x06001BB9 RID: 7097 RVA: 0x000BED84 File Offset: 0x000BCF84
	public override void HandleThemeChanged(Theme theme)
	{
		base.HandleThemeChanged(theme);
		this.highlightRectangle.color = global::UI.Constants.LIGHT_BEIGE.GetColor(this.theme);
		this.lastPlayedHeading.HandleThemeChanged(theme);
		this.lastPlayedValue.HandleThemeChanged(theme);
		if (this.editButton != null)
		{
			this.editButton.HandleThemeChanged(theme);
			this.editButton.Color = global::UI.Constants.BLACK.GetColor(this.theme);
		}
		if (this.deleteButton != null)
		{
			this.deleteButton.HandleThemeChanged(theme);
			this.deleteButton.Color = global::UI.Constants.BLACK.GetColor(this.theme);
		}
		ConfirmationPopupScreen confirmationPopupScreen = this.deleteConfirmationPopup;
		if (confirmationPopupScreen == null)
		{
			return;
		}
		confirmationPopupScreen.HandleThemeChanged(theme);
	}

	// Token: 0x06001BBA RID: 7098 RVA: 0x000BEE3C File Offset: 0x000BD03C
	private void UpdateMetadataLabels()
	{
		ProfileButton profileButton = this.selection as ProfileButton;
		if (profileButton != null)
		{
			AaProfileData aaProfile = profileButton.AaProfile;
			Locale currentLocale = LocaleDatabase.Instance.CurrentLocale;
			this.metadataValueFont.GetFFont(currentLocale);
			this.lastPlayedHeading.SetText(LocaleDatabase.Instance.CurrentLocale.GetString(StringId.AAK_LAST_PLAYED));
			this.lastPlayedHeading.isVisible = true;
			LocalizedString @string;
			if (aaProfile.LastPlayedUtcTimestamp > DateTime.MinValue)
			{
				@string = new LocalizedString(currentLocale, currentLocale.FormatDateTime(aaProfile.LastPlayedUtcTimestamp.ToLocalTime()));
			}
			else
			{
				@string = LocaleDatabase.Instance.CurrentLocale.GetString(StringId.AAK_NEVER_PLAYED);
			}
			this.lastPlayedValue.SetText(@string);
			this.lastPlayedValue.isVisible = true;
			return;
		}
		if (this.selection is CreateProfileButton)
		{
			this.lastPlayedHeading.SetText(LocaleDatabase.Instance.CurrentLocale.GetString(StringId.AAK_NEW_PROFILE));
			this.lastPlayedHeading.isVisible = true;
			this.lastPlayedValue.isVisible = false;
			return;
		}
		this.lastPlayedHeading.isVisible = false;
		this.lastPlayedValue.isVisible = false;
	}

	// Token: 0x06001BBB RID: 7099 RVA: 0x000BEF6C File Offset: 0x000BD16C
	private bool FocusProfile(CityScreenButton button, bool tween = true)
	{
		if (this.selection == button)
		{
			return false;
		}
		if (this.selection != null)
		{
			this.selection.IsFocus = false;
		}
		button.IsFocus = true;
		this.selection = button;
		this.loginButton.IsEnabled = true;
		return true;
	}

	// Token: 0x06001BBC RID: 7100 RVA: 0x000BEFA8 File Offset: 0x000BD1A8
	private void SelectProfile(CityScreenButton button, bool tween = true)
	{
		int num = 0;
		for (int i = 0; i < this.profileButtons.Count; i++)
		{
			if (this.profileButtons[i] == button)
			{
				num = i;
				break;
			}
		}
		if (tween && this.scrollPanel.GetNumSnapPoints() > 0)
		{
			this.scrollPanel.ScrollToSnapPoint(num, 0.4f, false);
			this.scrollPanel.IgnoreInputOnFrame = Time.frameCount;
			return;
		}
		List<Vector2> profileCityButtonLocations = base.Menu.City.GetProfileCityButtonLocations();
		Vector2 localPosition = base.GetLocalPosition(profileCityButtonLocations[num], ProfileSelectScreen.stationOffset);
		this.UpdatePosition(localPosition, 0f, true);
		this.UpdateMetadataLabels();
		for (int j = 0; j < this.profileButtons.Count; j++)
		{
			if (j != num)
			{
				this.profileButtons[j].FocalDistance = 1000f;
				this.profileButtons[j].DockProgress = 0f;
			}
			else
			{
				this.profileButtons[j].FocalDistance = 0f;
				this.profileButtons[j].Dock(false);
			}
		}
	}

	// Token: 0x06001BBD RID: 7101 RVA: 0x000BF0CC File Offset: 0x000BD2CC
	private void OnSelect(Button button, FTouch touch)
	{
		if (base.Menu.IsTweening)
		{
			return;
		}
		this.scrollPanel.IgnoreInputOnFrame = Time.frameCount;
		if (this.selection != null)
		{
			if (this.selection is ProfileButton)
			{
				this.Select(((ProfileButton)this.selection).AaProfile);
				return;
			}
			if (this.selection is CreateProfileButton)
			{
				Platform.Instance.AttemptCreateNewProfile();
			}
		}
	}

	// Token: 0x06001BBE RID: 7102 RVA: 0x000BF13C File Offset: 0x000BD33C
	private void Select(AaProfileData aaProfile)
	{
		for (int i = 0; i < this.profileButtons.Count; i++)
		{
			this.profileButtons[i].WasFocus = false;
			this.profileButtons[i].IsEnabled = false;
		}
		this.editButton.IsLocked = true;
		this.deleteButton.IsLocked = true;
		this.ageRatingButton.IsLocked = true;
		Profile.Instance.SelectAaProfile(aaProfile);
		foreach (CityScreenButton cityScreenButton in this.profileButtons)
		{
			if (cityScreenButton is ProfileButton)
			{
				((ProfileButton)cityScreenButton).UpdateActiveIcon();
			}
		}
	}

	// Token: 0x06001BBF RID: 7103 RVA: 0x000BF204 File Offset: 0x000BD404
	private void OnProfileButtonSelected(Button button, FTouch touch)
	{
		CityScreenButton cityScreenButton = button as CityScreenButton;
		if (cityScreenButton == null)
		{
			return;
		}
		if (cityScreenButton == this.selection && cityScreenButton.IsDocked)
		{
			this.OnSelect(button, touch);
			return;
		}
		this.SelectProfile(cityScreenButton, true);
		AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateUIEvent(UIEventType.CitySelected, button, null, -1f, GameScreen.None, false));
	}

	// Token: 0x06001BC0 RID: 7104 RVA: 0x000BF25B File Offset: 0x000BD45B
	private void OnButtonOver(Button button, FTouch touch)
	{
		this.scrollPanel.InputBlocked = true;
	}

	// Token: 0x06001BC1 RID: 7105 RVA: 0x000BF269 File Offset: 0x000BD469
	private void OnButtonOut(Button button, FTouch touch)
	{
		this.scrollPanel.InputBlocked = false;
	}

	// Token: 0x06001BC2 RID: 7106 RVA: 0x000BF278 File Offset: 0x000BD478
	private void OnEdit(Button button, FTouch touch)
	{
		if (this.selection == null)
		{
			return;
		}
		if (this.selection is ProfileButton)
		{
			for (int i = 0; i < this.profileButtons.Count; i++)
			{
				this.profileButtons[i].WasFocus = false;
				this.profileButtons[i].IsEnabled = false;
			}
			this.editButton.IsLocked = true;
			this.deleteButton.IsLocked = true;
			this.ageRatingButton.IsLocked = true;
			AaProfileData aaProfile = ((ProfileButton)this.selection).AaProfile;
			aaProfile.UpdateLastPlayedTimestamp();
			aaProfile.IsEditing = true;
			Profile.Instance.SelectAaProfile(aaProfile);
		}
	}

	// Token: 0x06001BC3 RID: 7107 RVA: 0x000BF325 File Offset: 0x000BD525
	private void OnDelete(Button button, FTouch touch)
	{
		this.deleteButton.IsLocked = true;
		this.editButton.IsLocked = true;
		this.ageRatingButton.IsLocked = true;
		this.deleteConfirmationPopup.Show();
	}

	// Token: 0x06001BC4 RID: 7108 RVA: 0x000BF358 File Offset: 0x000BD558
	private void OnDeleteConfirmed()
	{
		this.deleteConfirmationPopup.Hide();
		this.deleteButton.IsLocked = false;
		this.editButton.IsLocked = false;
		this.ageRatingButton.IsLocked = false;
		ProfileButton profileButton = this.selection as ProfileButton;
		if (profileButton != null)
		{
			AaProfileData aaProfile = profileButton.AaProfile;
			Profile.Instance.LogoutAaProfile();
			if (Profile.Instance.AllAaProfiles().Contains(aaProfile))
			{
				Profile.Instance.DeleteAaProfile(aaProfile);
			}
		}
		this.BuildProfilePanel(true);
	}

	// Token: 0x06001BC5 RID: 7109 RVA: 0x000BF3D9 File Offset: 0x000BD5D9
	private void OnDeleteCanceled()
	{
		this.deleteConfirmationPopup.Hide();
		this.deleteButton.IsLocked = false;
		this.editButton.IsLocked = false;
		this.ageRatingButton.IsLocked = false;
	}

	// Token: 0x06001BC6 RID: 7110 RVA: 0x000BF40A File Offset: 0x000BD60A
	private void OnAgeRating(Button button, FTouch touch)
	{
		this.deleteButton.IsLocked = true;
		this.editButton.IsLocked = true;
		this.ageRatingButton.IsLocked = true;
		this.ageRatingPopup.Show();
	}

	// Token: 0x06001BC7 RID: 7111 RVA: 0x000BF43B File Offset: 0x000BD63B
	private void OnAgeRatingDismissed(Button button, FTouch touch)
	{
		this.ageRatingPopup.Hide();
		this.deleteButton.IsLocked = false;
		this.editButton.IsLocked = false;
		this.ageRatingButton.IsLocked = false;
	}

	// Token: 0x04001324 RID: 4900
	private Vector2 origin;

	// Token: 0x04001325 RID: 4901
	private ButtonContext buttonContext = new ButtonContext();

	// Token: 0x04001326 RID: 4902
	private Panel profilePanel;

	// Token: 0x04001327 RID: 4903
	private LabelButton loginButton;

	// Token: 0x04001328 RID: 4904
	private LabelButton createButton;

	// Token: 0x04001329 RID: 4905
	private List<CityScreenButton> profileButtons = new List<CityScreenButton>();

	// Token: 0x0400132A RID: 4906
	private CityScreenButton selection;

	// Token: 0x0400132B RID: 4907
	private bool lockFocusToSelection;

	// Token: 0x0400132C RID: 4908
	private FContainer infoPanel;

	// Token: 0x0400132D RID: 4909
	private Label isbnWarning;

	// Token: 0x0400132E RID: 4910
	private Label isbnInfo;

	// Token: 0x0400132F RID: 4911
	private Label lastPlayedHeading;

	// Token: 0x04001330 RID: 4912
	private Label lastPlayedValue;

	// Token: 0x04001331 RID: 4913
	private IconCircleButton editButton;

	// Token: 0x04001332 RID: 4914
	private IconCircleButton deleteButton;

	// Token: 0x04001333 RID: 4915
	private ConfirmationPopupScreen deleteConfirmationPopup;

	// Token: 0x04001334 RID: 4916
	private Panel playPanel;

	// Token: 0x04001335 RID: 4917
	private ScrollPanel scrollPanel;

	// Token: 0x04001336 RID: 4918
	private Panel isbnPanel;

	// Token: 0x04001337 RID: 4919
	private CircadianColor textColor;

	// Token: 0x04001338 RID: 4920
	private CircadianColor backgroundColor;

	// Token: 0x04001339 RID: 4921
	private CircadianColor iconColor;

	// Token: 0x0400133A RID: 4922
	private FInstancedGeoSprite highlightRectangle;

	// Token: 0x0400133B RID: 4923
	private global::Font metadataFont;

	// Token: 0x0400133C RID: 4924
	private global::Font metadataValueFont;

	// Token: 0x0400133D RID: 4925
	private global::Font isbnWarningFont;

	// Token: 0x0400133E RID: 4926
	private global::Font isbnInfoFont;

	// Token: 0x0400133F RID: 4927
	private global::Font ageRatingHeadingFont;

	// Token: 0x04001340 RID: 4928
	private global::Font ageRatingFont;

	// Token: 0x04001341 RID: 4929
	private static GameObject ageRatingIcon;

	// Token: 0x04001342 RID: 4930
	private static SpriteRenderer ageRatingSprite;

	// Token: 0x04001343 RID: 4931
	private Button ageRatingButton;

	// Token: 0x04001344 RID: 4932
	private PopupScreen ageRatingPopup;

	// Token: 0x04001345 RID: 4933
	private static DeviceVariable<Vector2> stationOffset = new DeviceVariable<Vector2>(new Vector2[]
	{
		new Vector2(109f, -148f),
		new Vector2(109f, -181f)
	});

	// Token: 0x04001346 RID: 4934
	private static Vector2 stationScrollOffset = new Vector2(0f, 0f);

	// Token: 0x04001347 RID: 4935
	private static DeviceVariable<Vector2> HighlightDimensions = new DeviceVariable<Vector2>(new Vector2[]
	{
		new Vector2(118f, 275f),
		new Vector2(140f, 238f)
	});

	// Token: 0x04001348 RID: 4936
	private static DeviceVariable<Vector2> HighlightPosition = new DeviceVariable<Vector2>(new Vector2[]
	{
		new Vector2(0f, 0f),
		new Vector2(0f, 4f)
	});

	// Token: 0x04001349 RID: 4937
	private static DeviceVariable<Vector2> InfoPanelPosition = new DeviceVariable<Vector2>(new Vector2[]
	{
		new Vector2(-102f, 0f),
		new Vector2(-118f, 0f)
	});

	// Token: 0x0400134A RID: 4938
	private static DeviceVariable<global::Font> MetadataFont = new DeviceVariable<global::Font>(new global::Font[]
	{
		FontDatabase.Helvetica22,
		FontDatabase.Helvetica22
	});

	// Token: 0x0400134B RID: 4939
	private static DeviceVariable<global::Font> MetadataValueFont = new DeviceVariable<global::Font>(new global::Font[]
	{
		FontDatabase.Helvetica22Bold,
		FontDatabase.Helvetica22Bold
	});

	// Token: 0x0400134C RID: 4940
	private static DeviceVariable<global::Font> IsbnWarningFont = new DeviceVariable<global::Font>(new global::Font[]
	{
		FontDatabase.Helvetica18,
		FontDatabase.Helvetica18
	});

	// Token: 0x0400134D RID: 4941
	private static DeviceVariable<global::Font> IsbnInfoFont = new DeviceVariable<global::Font>(new global::Font[]
	{
		FontDatabase.Helvetica14,
		FontDatabase.Helvetica14
	});

	// Token: 0x0400134E RID: 4942
	private static DeviceVariable<global::Font> AgeRatingHeadingFont = new DeviceVariable<global::Font>(new global::Font[]
	{
		FontDatabase.Helvetica28,
		FontDatabase.Helvetica28
	});

	// Token: 0x0400134F RID: 4943
	private static DeviceVariable<global::Font> AgeRatingFont = new DeviceVariable<global::Font>(new global::Font[]
	{
		FontDatabase.Helvetica18,
		FontDatabase.Helvetica18
	});

	// Token: 0x04001350 RID: 4944
	private static DeviceVariable<Vector2> LastPlayedHeadingPosition = new DeviceVariable<Vector2>(new Vector2[]
	{
		new Vector2(105f, -100f),
		new Vector2(5f, -55f)
	});

	// Token: 0x04001351 RID: 4945
	private static DeviceVariable<Vector2> LastPlayedValuePosition = new DeviceVariable<Vector2>(new Vector2[]
	{
		new Vector2(105f, -125f),
		new Vector2(5f, -80f)
	});

	// Token: 0x04001352 RID: 4946
	private static DeviceVariable<float> ProfileButtonScale = new DeviceVariable<float>(new float[] { 1.2f, 1.8f });

	// Token: 0x04001353 RID: 4947
	private static DeviceVariable<Vector2> ProfileButtonPosition = new DeviceVariable<Vector2>(new Vector2[]
	{
		new Vector2(175f, -220f),
		new Vector2(203f, -178f)
	});

	// Token: 0x04001354 RID: 4948
	private static DeviceVariable<Vector2> ProfileButtonOffset = new DeviceVariable<Vector2>(new Vector2[]
	{
		new Vector2(55f, 0f),
		new Vector2(80f, 0f)
	});

	// Token: 0x04001355 RID: 4949
	private static DeviceVariable<Vector2> IsbnPanelPosition = new DeviceVariable<Vector2>(new Vector2[]
	{
		new Vector2(0f, -300f),
		new Vector2(0f, -300f)
	});

	// Token: 0x04001356 RID: 4950
	private const float IsbnPanelX = -300f;

	// Token: 0x04001357 RID: 4951
	private const float IsbnPanelScale = 0.6f;

	// Token: 0x04001358 RID: 4952
	private static DeviceVariable<Vector2> IsbnInfoPosition = new DeviceVariable<Vector2>(new Vector2[]
	{
		new Vector2(-520f, -65f),
		new Vector2(-520f, -65f)
	});

	// Token: 0x04001359 RID: 4953
	private Vector2 ageRatingLogoPosition;

	// Token: 0x0400135A RID: 4954
	private const float AgeRatingLogoMargin = 25f;

	// Token: 0x0400135B RID: 4955
	private static Vector2 AgeRatingButtonSize = new Vector2(256f, 256f);

	// Token: 0x0400135C RID: 4956
	private static DeviceVariable<float> AgeRatingPopupWidth = new DeviceVariable<float>(new float[] { 625f, 625f });
}
