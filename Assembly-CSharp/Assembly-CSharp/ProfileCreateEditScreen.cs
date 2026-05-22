using System;
using UI;
using UnityEngine;

// Token: 0x02000279 RID: 633
public class ProfileCreateEditScreen : MenuScreen, ILocalized
{
	// Token: 0x06001B97 RID: 7063 RVA: 0x000BCC68 File Offset: 0x000BAE68
	public ProfileCreateEditScreen(Menu menu, Vector2 selectPosition, float selectRotation, float selectScale)
		: base(menu)
	{
		base.SetBackOption(MenuOption.SelectProfile, CardinalDirection.SOUTH, KeyCode.Escape);
		base.Scale = selectScale;
		base.Rotation = selectRotation;
		float num = Mathf.Min(Futile.screen.height / selectScale, 600f);
		base.Position = selectPosition + new Vector2(num, num);
		this.leftPanel = new Panel(this.theme, -1f, false, null);
		this.profileIconHeading = new Label(this.theme, StringId.AAK_PROFILE_ICON, ProfileCreateEditScreen.HeadingFont, global::UI.Constants.BLACK, TextJustification.Center, -1f, Main.Instance.Scene.MenuDetailPartitionId, 0, null);
		this.leftPanel.AddLabel(this.profileIconHeading);
		this.profileIconSelect = this.leftPanel.AddSelect(StringId.NONE, new Select.SignalDelegate(this.OnProfileIcon), true, true, 0, 230f, true);
		for (int i = 1; i < 10; i++)
		{
			if (i != 5)
			{
				this.profileIconSelect.AddOption(StringId.NONE, i, i == 1);
			}
		}
		this.leftPanel.AddWhitespace(50f);
		this.colorHeading = new Label(this.theme, StringId.AAK_PROFILE_COLOR, ProfileCreateEditScreen.HeadingFont, global::UI.Constants.BLACK, TextJustification.Center, -1f, Main.Instance.Scene.MenuDetailPartitionId, 0, null);
		this.leftPanel.AddLabel(this.colorHeading);
		this.colorSelect = this.leftPanel.AddSelect(StringId.NONE, new Select.SignalDelegate(this.OnColor), true, true, 0, 230f, true);
		for (int j = 0; j < global::UI.Constants.PROFILE_COLORS.Length; j++)
		{
			this.colorSelect.AddOption(StringId.NONE, j, j == 0);
		}
		this.profileConfigHeight = this.leftPanel.Cursor;
		this.leftPanel.AddWhitespace(40f);
		this.dividerLine = new FInstancedGeoSprite(GeoFactory.Instance.UnitSquare, Main.Instance.Scene.MenuDetailPartitionId, 0, FInstancedGeoShader.Standard);
		this.dividerLine.color = this.theme.UiGreyColor;
		this.dividerLine.scaleX = ProfileCreateEditScreen.HeaderDimensions.x * 0.7f;
		this.dividerLine.scaleY = 4f;
		this.dividerLine.y = -90f;
		this.leftPanel.AddChild(this.dividerLine);
		this.leftPanel.AddWhitespace(40f);
		this.aaIdHeading = new Label(this.theme, StringId.AAK_ACCOUNT_ID, ProfileCreateEditScreen.HeadingFont, global::UI.Constants.BLACK, TextJustification.Center, -1f, Main.Instance.Scene.MenuDetailPartitionId, 0, null);
		this.leftPanel.AddLabel(this.aaIdHeading);
		this.leftPanel.AddWhitespace(10f);
		this.aaIdTextField = new TextField(this.theme, base.Menu, FontDatabase.Helvetica22, 500f, 4f, StringId.NONE, StringId.NONE, 1);
		this.leftPanel.Body.AddChild(this.aaIdTextField);
		this.aaIdTextField.SetPosition(0f, -this.leftPanel.Cursor);
		base.LocalFrame.AddPanel(this.leftPanel);
		this.rightPanel = new Panel(this.theme, -1f, false, null);
		this.header = new FInstancedGeoSprite(GeoFactory.Instance.UnitSquare, Main.Instance.Scene.MenuGeoPartitionId, 0, FInstancedGeoShader.Standard);
		this.header.scaleX = ProfileCreateEditScreen.HeaderDimensions.x * 0.5f;
		this.header.scaleY = ProfileCreateEditScreen.HeaderDimensions.y * 0.5f;
		this.rightPanel.AddChild(this.header);
		base.LocalFrame.AddPanel(this.rightPanel);
		this.playPanel = new Panel(this.theme, -1f, false, null);
		ButtonFlags buttonFlags = this.GetButtonFlags(ButtonFlags.MEDIUM);
		this.confirmButton = this.playPanel.AddButton(StringId.PLAY, buttonFlags, new Icon(this.theme, CardinalDirection.SOUTH, global::UI.Constants.BLACK, -1f, 0), new Button.TouchEventDelegate(this.OnConfirm), 1f, KeyCode.Return, 0, true);
		this.confirmButton.AudioProfile = UIAudioProfile.Save;
		this.confirmButton.TouchPriorityOverride = global::UI.Constants.HIGH_TOUCH_PRIORITY;
		base.LocalFrame.AddPanel(this.playPanel);
		this.RepositionPanels();
		this.OnColor(this.colorSelect);
		this.OnProfileIcon(this.profileIconSelect);
	}

	// Token: 0x06001B98 RID: 7064 RVA: 0x000BD128 File Offset: 0x000BB328
	public void SetupForProfile()
	{
		AaProfileData activeAaProfile = Profile.Instance.ActiveAaProfile;
		if (activeAaProfile.IsSaved)
		{
			this.profileIconSelect.SelectOptionWithData((int)activeAaProfile.ProfileIcon);
			this.colorSelect.SelectOptionWithData(activeAaProfile.ProfileColorIndex);
			this.confirmButton.StringKey = StringId.AAK_SAVE_PROFILE;
			this.OnProfileIcon(this.profileIconSelect);
			this.OnColor(this.colorSelect);
		}
		else
		{
			this.profileIconSelect.SelectRandomOption();
			this.colorSelect.SelectRandomOption();
			this.confirmButton.StringKey = StringId.AAK_CREATE_PROFILE;
		}
		this.aaIdTextField.SetValue(activeAaProfile.RealNameId);
		this.aaIdTextField.IsEnabled = false;
	}

	// Token: 0x06001B99 RID: 7065 RVA: 0x000BD1ED File Offset: 0x000BB3ED
	public override void Update(TimeInterval time)
	{
		base.Update(time);
		this.confirmButton.IsEnabled = Profile.Instance.ActiveAaProfile.IsSaved || Profile.Instance.ActiveAaProfile.RealNameId != null;
	}

	// Token: 0x06001B9A RID: 7066 RVA: 0x000BD227 File Offset: 0x000BB427
	public override void HandleOrientationChanged()
	{
		base.HandleOrientationChanged();
		this.RepositionPanels();
	}

	// Token: 0x06001B9B RID: 7067 RVA: 0x000BD235 File Offset: 0x000BB435
	public override void HandleThemeChanged(Theme theme)
	{
		base.HandleThemeChanged(theme);
		this.OnProfileIcon(this.profileIconSelect);
	}

	// Token: 0x06001B9C RID: 7068 RVA: 0x000BD24C File Offset: 0x000BB44C
	private void OnProfileIcon(Select select)
	{
		AssetType assetType = (AssetType)select.Selection.Data;
		if (this.profileIcon != null)
		{
			this.rightPanel.RemoveChild(this.profileIcon);
			this.profileIcon = null;
		}
		this.profileIcon = GeoFactory.Instance.GetAssetIcon(assetType, ProfileCreateEditScreen.IconSize, global::UI.Constants.WHITE, Main.Instance.Scene.MenuDetailPartitionId, 0);
		if (this.profileIcon != null)
		{
			this.rightPanel.AddChild(this.profileIcon);
		}
	}

	// Token: 0x06001B9D RID: 7069 RVA: 0x000BD2D8 File Offset: 0x000BB4D8
	private void OnColor(Select select)
	{
		this.header.color = global::UI.Constants.PROFILE_COLORS[(int)select.Selection.Data];
		this.OnProfileIcon(this.profileIconSelect);
	}

	// Token: 0x06001B9E RID: 7070 RVA: 0x000BD30C File Offset: 0x000BB50C
	private void OnConfirm(Button button, FTouch touch)
	{
		Profile.Instance.ActiveAaProfile.UpdateLastPlayedTimestamp();
		Profile.Instance.ActiveAaProfile.ProfileIcon = (AssetType)this.profileIconSelect.Selection.Data;
		Profile.Instance.ActiveAaProfile.ProfileColorIndex = (int)this.colorSelect.Selection.Data;
		if (!Profile.Instance.AllAaProfiles().Contains(Profile.Instance.ActiveAaProfile))
		{
			Profile.Instance.CreateNewAaProfile(Profile.Instance.ActiveAaProfile);
		}
		Profile.Instance.SaveLocal();
		Profile.Instance.LogoutAaProfile();
		base.Menu.Option = MenuOption.SelectProfile;
	}

	// Token: 0x06001B9F RID: 7071 RVA: 0x000BD3C4 File Offset: 0x000BB5C4
	private void RepositionPanels()
	{
		float num = (Futile.screen.halfWidth * 0.4f - Platform.Instance.GetSafeAreaOffset(CardinalDirection.WEST).x) / Main.Instance.AspectScale;
		this.leftPanel.SetPosition(new Vector2(-num, 0f));
		this.rightPanel.SetPosition(new Vector2(num, (this.leftPanel.Dimensions.height - this.profileConfigHeight) * 0.5f));
		Vector2 vector = (new Vector2(Futile.screen.halfWidth - this.playPanel.Dimensions.width * 0.5f * Main.Instance.AspectScale - global::UI.Screen.MARGIN, -Futile.screen.halfHeight + this.playPanel.Dimensions.height * 0.5f * Main.Instance.AspectScale + global::UI.Screen.MARGIN) + Platform.Instance.GetSafeAreaOffset(CardinalDirection.EAST)) / Main.Instance.AspectScale;
		this.playPanel.SetPosition(vector);
	}

	// Token: 0x06001BA0 RID: 7072 RVA: 0x000BD4E4 File Offset: 0x000BB6E4
	private ButtonFlags GetButtonFlags(ButtonFlags defaultFlags)
	{
		if ((Main.Instance.DeviceTraits & DeviceTraits.Tablet) == DeviceTraits.Tablet)
		{
			return ButtonFlags.SMALL;
		}
		Locale currentLocale = LocaleDatabase.Instance.CurrentLocale;
		global::Font buttonFont = this.playPanel.GetButtonFont(defaultFlags);
		float width = currentLocale.GetString(StringId.RESUME).GetWidth(buttonFont);
		float num = Futile.screen.halfWidth / Main.Instance.AspectScale;
		if (width <= num * 0.5f)
		{
			return defaultFlags;
		}
		return ButtonFlags.SMALL;
	}

	// Token: 0x06001BA1 RID: 7073 RVA: 0x000BD555 File Offset: 0x000BB755
	protected override void OnBack(Button button, FTouch touch)
	{
		Profile.Instance.LogoutAaProfile();
		base.OnBack(button, touch);
	}

	// Token: 0x06001BA2 RID: 7074 RVA: 0x000BD569 File Offset: 0x000BB769
	protected override Icon CreateBackIcon(CardinalDirection arrowDirection, float size, int layer)
	{
		return new Icon(this.theme, Icon.Type.CROSS, global::UI.Constants.BLACK, false, size, layer);
	}

	// Token: 0x04001312 RID: 4882
	private ButtonContext buttonContext = new ButtonContext();

	// Token: 0x04001313 RID: 4883
	private Panel leftPanel;

	// Token: 0x04001314 RID: 4884
	private Label profileIconHeading;

	// Token: 0x04001315 RID: 4885
	private Select profileIconSelect;

	// Token: 0x04001316 RID: 4886
	private FInstancedGeoSprite dividerLine;

	// Token: 0x04001317 RID: 4887
	private Label colorHeading;

	// Token: 0x04001318 RID: 4888
	private Select colorSelect;

	// Token: 0x04001319 RID: 4889
	private Label aaIdHeading;

	// Token: 0x0400131A RID: 4890
	private TextField aaIdTextField;

	// Token: 0x0400131B RID: 4891
	private float profileConfigHeight;

	// Token: 0x0400131C RID: 4892
	private Panel rightPanel;

	// Token: 0x0400131D RID: 4893
	private FInstancedGeoSprite header;

	// Token: 0x0400131E RID: 4894
	private FInstancedGeoSprite profileIcon;

	// Token: 0x0400131F RID: 4895
	private Panel playPanel;

	// Token: 0x04001320 RID: 4896
	private LabelButton confirmButton;

	// Token: 0x04001321 RID: 4897
	private static DeviceVariable<global::Font> HeadingFont = new DeviceVariable<global::Font>(new global::Font[]
	{
		FontDatabase.Helvetica30Bold,
		FontDatabase.Helvetica30Bold
	});

	// Token: 0x04001322 RID: 4898
	private static DeviceVariable<Vector2> HeaderDimensions = new DeviceVariable<Vector2>(new Vector2[]
	{
		new Vector2(294f, 294f),
		new Vector2(294f, 294f)
	});

	// Token: 0x04001323 RID: 4899
	private static DeviceVariable<float> IconSize = new DeviceVariable<float>(new float[] { 140f, 140f });
}
