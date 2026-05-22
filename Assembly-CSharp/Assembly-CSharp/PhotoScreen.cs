using System;
using System.Collections.Generic;
using UI;
using UnityEngine;

// Token: 0x020001D6 RID: 470
public class PhotoScreen : PostGameScreen
{
	// Token: 0x060015DC RID: 5596 RVA: 0x000841C0 File Offset: 0x000823C0
	public PhotoScreen(Game game)
		: base(game)
	{
		float num = PostGameScreen.SidebarPanelButtonSize / Main.AspectRatioDelta;
		if (!Main.IsExpo && !Main.IsRetailDemo)
		{
			this.shareButton = new IconCircleButton(this.theme, Icon.Type.CAMERA, global::UI.Constants.WHITE, null, true, 1, num, 1.7f);
			this.shareButton.SignalRelease += this.OnShare;
			this.shareButton.AudioProfile = UIAudioProfile.Save;
			base.SetRightButton(this.shareButton);
		}
		this.textColor = new CircadianColor(global::UI.Constants.BLACK.DayColor, global::UI.Constants.BLACK.NightColor);
		this.SetupFramePanels();
		this.SetupTextPanels();
		this.passengersButton = new IconCircleButton(this.theme, Icon.Type.PERSON_HEAD, global::UI.Constants.WHITE, null, true, 1, num, 2.2f);
		this.passengersButton.SignalRelease += this.OnChangePassengers;
		this.textButton = new IconCircleCountButton(this.theme, Icon.Type.TEXT, global::UI.Constants.WHITE, null, true, 1, num);
		this.textButton.SignalRelease += this.OnChangeText;
		this.frameButton = new IconCircleCountButton(this.theme, Icon.Type.PHOTO_FRAME, global::UI.Constants.WHITE, null, true, 1, num);
		this.frameButton.SignalRelease += this.OnChangeFrame;
		base.BuildLeftSidebar(new List<IconCircleButton> { this.passengersButton, this.textButton, this.frameButton });
		this.HandleThemeChanged(this.theme);
	}

	// Token: 0x060015DD RID: 5597 RVA: 0x00084358 File Offset: 0x00082558
	public override void Update(TimeInterval time)
	{
		if (this.isTakingScreenshot)
		{
			this.isTakingScreenshot = false;
			this.SetPhotoUiVisible(false);
			bool isVisible = this.subject.HudScreen.Frame.isVisible;
			this.subject.HudScreen.Frame.isVisible = false;
			Main.Instance.PostFx.ConfigureVignette(1f, 0f, 0f);
			Main.Instance.PostFx.ConfigureBlur(0f, PostFx.MaskState.RETAIN, 1f, 0f, 0f);
			string text = string.Format("{0} {1}", this.subject.City.Definition.LocalizedName.localString, LocaleDatabase.Instance.CurrentLocale.GetString(StringId.CLASSIC + (int)this.subject.Mode).localString);
			bool flag = this.TakeScreenshot(string.Format("{0} ({1})", text, this.subject.Score));
			this.subject.HudScreen.Frame.isVisible = isVisible;
			this.SetPhotoUiVisible(true);
			if (Platform.Instance.ScreenshotMessage.localString != null)
			{
				LocalizedString localizedString = (flag ? Platform.Instance.ScreenshotMessage : LocaleDatabase.Instance.CurrentLocale.GetString(StringId.SCREENSHOT_SAVE_ERROR));
				NotificationSystem.Instance.AddNotification(localizedString, NotificationSystem.Position.TOP_CENTRE, null);
			}
			Main.Instance.PostFx.DoFlash();
		}
	}

	// Token: 0x060015DE RID: 5598 RVA: 0x00079E27 File Offset: 0x00078027
	public override void HandleOrientationChanged()
	{
		base.HandleOrientationChanged();
	}

	// Token: 0x060015DF RID: 5599 RVA: 0x000844D4 File Offset: 0x000826D4
	public override void HandleTransitionIn(global::UI.Screen previousScreen)
	{
		base.HandleTransitionIn(previousScreen);
		this.subject.City.AreMessagesVisible = false;
		this.subject.City.AreStationWarningsVisible = false;
		this.availableTextPanels.Clear();
		this.availableTextPanels.Add(this.textPanels[0]);
		this.availableTextPanels.Add(this.textPanels[1]);
		if ((this.subject.Mode == GameMode.CLASSIC || this.subject.Mode == GameMode.EXTREME) && this.subject.Score > 0)
		{
			this.availableTextPanels.Add(this.textPanels[2]);
		}
		this.availableTextPanels.Add(this.textPanels[3]);
		if (this.subject.Mode == GameMode.CLASSIC || this.subject.Mode == GameMode.EXTREME || this.subject.Mode == GameMode.ZEN)
		{
			this.availableTextPanels.Add(this.textPanels[4]);
		}
		this.SetText(0);
		this.SetFrame(0);
		string text = LocaleDatabase.Instance.CurrentLocale.FormatNumber(this.subject.Score);
		this.scoreLabel.SetText(text, LocaleDatabase.Instance.CurrentLocale.TextDirection);
		int num = this.subject.City.Clock.ClosestWeek + 1;
		this.weekLabel.StringKey = new StringKey(StringId.WEEK, new Dictionary<StringParameterId, string> { 
		{
			StringParameterId.WEEK,
			num.ToString()
		} });
		if (Profile.Instance.IsSkippingTransitions)
		{
			Main.Instance.PostFx.ConfigureVignette(1f, 0f, 0f);
			Main.Instance.PostFx.ConfigureBlur(0f, PostFx.MaskState.RETAIN, 1f, 0f, 0f);
		}
		else
		{
			float num2 = 2f;
			if (previousScreen is PauseScreen)
			{
				num2 = 1f;
			}
			Main.Instance.PostFx.ConfigureVignette(1f, num2, 0f);
			Main.Instance.PostFx.ConfigureBlur(0f, PostFx.MaskState.RETAIN, 1f, num2, 0f);
		}
		if (GoogleAnalytics.instance)
		{
			GoogleAnalytics.instance.Event("Photo", "Enter", "", -1);
		}
	}

	// Token: 0x060015E0 RID: 5600 RVA: 0x0008470F File Offset: 0x0008290F
	public override void HandleTransitionOut(global::UI.Screen nextScreen)
	{
		base.HandleTransitionOut(nextScreen);
		this.subject.City.AreMessagesVisible = true;
		this.subject.City.AreStationWarningsVisible = true;
		this.subject.City.IsGameVisible = true;
	}

	// Token: 0x060015E1 RID: 5601 RVA: 0x0008474C File Offset: 0x0008294C
	public override void HandleThemeChanged(Theme theme)
	{
		base.HandleThemeChanged(theme);
		this.shareButton.Color = global::UI.Constants.BLACK.GetColor(this.theme);
		this.passengersButton.Color = global::UI.Constants.BLACK.GetColor(this.theme);
		this.textButton.Color = global::UI.Constants.BLACK.GetColor(this.theme);
		this.frameButton.Color = global::UI.Constants.BLACK.GetColor(this.theme);
		for (int i = 1; i < this.framePanels.Length; i++)
		{
			this.framePanels[i].HandleThemeChanged(theme);
		}
		for (int j = 1; j < this.textPanels.Length; j++)
		{
			this.textPanels[j].HandleThemeChanged(theme);
		}
	}

	// Token: 0x060015E2 RID: 5602 RVA: 0x0007DC6F File Offset: 0x0007BE6F
	protected override void OnBack(Button button, FTouch touch)
	{
		base.OnBack(button, touch);
		NotificationSystem.Instance.DismissNotifications();
	}

	// Token: 0x17000618 RID: 1560
	// (get) Token: 0x060015E3 RID: 5603 RVA: 0x0008480E File Offset: 0x00082A0E
	public override float CityScaleDelta
	{
		get
		{
			return 0.85f;
		}
	}

	// Token: 0x060015E4 RID: 5604 RVA: 0x00084815 File Offset: 0x00082A15
	private void OnShare(Button button, FTouch touch)
	{
		this.isTakingScreenshot = true;
	}

	// Token: 0x060015E5 RID: 5605 RVA: 0x0008481E File Offset: 0x00082A1E
	private void OnChangePassengers(Button button, FTouch touch)
	{
		this.subject.City.IsGameVisible = !this.subject.City.IsGameVisible;
		this.subject.City.AreStationWarningsVisible = false;
	}

	// Token: 0x060015E6 RID: 5606 RVA: 0x00084854 File Offset: 0x00082A54
	private void OnChangeText(Button button, FTouch touch)
	{
		this.SetText((this.currentTextPanelIndex + 1) % this.availableTextPanels.Count);
	}

	// Token: 0x060015E7 RID: 5607 RVA: 0x00084870 File Offset: 0x00082A70
	private void OnChangeFrame(Button button, FTouch touch)
	{
		this.SetFrame((this.currentFramePanelIndex + 1) % this.framePanels.Length);
	}

	// Token: 0x060015E8 RID: 5608 RVA: 0x0008488C File Offset: 0x00082A8C
	private void SetText(int selectedTextIndex)
	{
		Panel panel = this.availableTextPanels[selectedTextIndex];
		foreach (Panel panel2 in this.textPanels)
		{
			if (panel2 != null)
			{
				panel2.isVisible = panel2 == panel;
			}
		}
		this.currentTextPanelIndex = selectedTextIndex;
		this.textButton.Count = this.currentTextPanelIndex + 1;
	}

	// Token: 0x060015E9 RID: 5609 RVA: 0x000848E8 File Offset: 0x00082AE8
	private void SetFrame(int selectedFrameIndex)
	{
		for (int i = 0; i < this.framePanels.Length; i++)
		{
			if (this.framePanels[i] != null)
			{
				this.framePanels[i].isVisible = i == selectedFrameIndex;
			}
		}
		this.currentFramePanelIndex = selectedFrameIndex;
		this.frameButton.Count = this.currentFramePanelIndex + 1;
	}

	// Token: 0x060015EA RID: 5610 RVA: 0x00084940 File Offset: 0x00082B40
	private bool TakeScreenshot(string tag)
	{
		Camera camera = Futile.instance.camera;
		RenderTexture temporary = RenderTexture.GetTemporary(global::UnityEngine.Screen.width, global::UnityEngine.Screen.height);
		RenderTexture active = RenderTexture.active;
		RenderTexture.active = temporary;
		camera.targetTexture = temporary;
		Futile.instance.Redraw();
		camera.Render();
		Texture2D texture2D = new Texture2D(camera.targetTexture.width, camera.targetTexture.height);
		texture2D.ReadPixels(new Rect(0f, 0f, (float)camera.targetTexture.width, (float)camera.targetTexture.height), 0, 0);
		texture2D.Apply();
		bool flag = Platform.Instance.SaveScreenshot(texture2D, this.subject.City.Definition, tag);
		camera.targetTexture = active;
		RenderTexture.active = active;
		return flag;
	}

	// Token: 0x060015EB RID: 5611 RVA: 0x00084A05 File Offset: 0x00082C05
	private void SetPhotoUiVisible(bool visible)
	{
		this.backPanel.isVisible = visible;
		this.rightButtonPanel.isVisible = visible;
		this.leftSidebarPanel.isVisible = visible;
	}

	// Token: 0x060015EC RID: 5612 RVA: 0x00084A2C File Offset: 0x00082C2C
	private static void LoadFrames()
	{
		PhotoScreen.Frames = new PhotoFrame[]
		{
			new PhotoFrame("straight", new Vector2(2414f, 1358f), Color.white),
			new PhotoFrame("rounded", new Vector2(2414f, 1358f), Color.white),
			new PhotoFrame("cloud", new Vector2(2414f, 1358f), Color.white)
		};
		PhotoScreen.FrameDropShadows = new PhotoFrame[]
		{
			null,
			new PhotoFrame("roundedShadow", new Vector2(2414f, 1358f), Color.black),
			new PhotoFrame("cloudShadow", new Vector2(2414f, 1358f), Color.black)
		};
	}

	// Token: 0x060015ED RID: 5613 RVA: 0x00084B10 File Offset: 0x00082D10
	private void SetupFramePanels()
	{
		if (PhotoScreen.Frames == null)
		{
			PhotoScreen.LoadFrames();
		}
		this.framePanels = new Panel[PhotoScreen.Frames.Length + 1];
		this.framePanels[0] = null;
		Vector2 vector = new Vector2(Futile.screen.width + 1f, Futile.screen.height + 1f);
		for (int i = 0; i < PhotoScreen.Frames.Length; i++)
		{
			Panel panel = new Panel(this.theme, -1f, false, null);
			if (PhotoScreen.FrameDropShadows[i] != null)
			{
				FContainer fcontainer = PhotoScreen.FrameDropShadows[i].GenerateFrame(vector, Main.Instance.Scene.PhotoFramePartitionId, 1);
				panel.AddChild(fcontainer);
			}
			FContainer fcontainer2 = PhotoScreen.Frames[i].GenerateFrame(vector, Main.Instance.Scene.PhotoFramePartitionId, 1);
			panel.AddChild(fcontainer2);
			panel.Build(0.5f, 0.5f);
			this.framePanels[i + 1] = panel;
			base.Frame.AddPanel(panel);
			panel.isVisible = false;
		}
	}

	// Token: 0x060015EE RID: 5614 RVA: 0x00084C1C File Offset: 0x00082E1C
	private void SetupTextPanels()
	{
		this.textPanels = new Panel[5];
		int lineCount = this.subject.City.Definition.Theme.LineCount;
		float num = 22f * (float)lineCount + 12f * (float)(lineCount - 1);
		float num2 = -Futile.screen.halfHeight / (Main.Instance.AspectScale * Main.AspectRatioDelta);
		this.textPanels[0] = null;
		float num3 = 1f / Main.AspectRatioDelta;
		Panel panel = new Panel(this.theme, -1f, false, null);
		panel.AddLabel(new Label(this.theme, this.subject.City.Definition.LocalizedName, PhotoScreen.CityNameFont, this.textColor, TextJustification.DontBreak, -1f, Main.Instance.Scene.MenuGeoPartitionId, 0, null)
		{
			anchorY = 0.5f,
			scale = num3
		}, new Vector2(0f, num2 + 96f / Main.AspectRatioDelta));
		panel.Build(0.5f, 0.5f);
		panel.scale = Main.AspectRatioDelta;
		base.Frame.AddPanel(panel);
		this.textPanels[1] = panel;
		panel.isVisible = false;
		Panel panel2 = new Panel(this.theme, -1f, false, null);
		Label label = new Label(this.theme, this.subject.City.Definition.LocalizedName, PhotoScreen.CityNameFont, this.textColor, TextJustification.DontBreak, -1f, Main.Instance.Scene.MenuGeoPartitionId, 0, null);
		label.scale = num3;
		label.anchorY = 0f;
		panel2.AddLabel(label, new Vector2(0f, num2 + 102f / Main.AspectRatioDelta));
		float num4 = (Mathf.Max(label.textRect.width, num) + 40f) * num3;
		FGeoSprite fgeoSprite = this.AddLine(num4, new Vector2(0f, num2 + 96f / Main.AspectRatioDelta));
		panel2.AddChild(fgeoSprite);
		this.scoreLabel = new Label(this.theme, StringId.NONE, PhotoScreen.SubFont, this.textColor, TextJustification.DontBreak, -1f, Main.Instance.Scene.MenuGeoPartitionId, 0, null);
		this.scoreLabel.scale = num3;
		this.scoreLabel.anchorY = 1f;
		panel2.AddLabel(this.scoreLabel, new Vector2(0f, num2 + 82f / Main.AspectRatioDelta));
		panel2.Build(0.5f, 0.5f);
		panel2.scale = Main.AspectRatioDelta;
		base.Frame.AddPanel(panel2);
		this.textPanels[2] = panel2;
		panel2.isVisible = false;
		Panel panel3 = new Panel(this.theme, -1f, false, null);
		panel3.AddLabel(new Label(this.theme, this.subject.City.Definition.LocalizedName, PhotoScreen.CityNameFont, this.textColor, TextJustification.DontBreak, -1f, Main.Instance.Scene.MenuGeoPartitionId, 0, null)
		{
			scale = num3,
			anchorY = 0f
		}, new Vector2(0f, num2 + 102f / Main.AspectRatioDelta));
		FGeoSprite fgeoSprite2 = this.AddLine(num4, new Vector2(0f, num2 + 96f / Main.AspectRatioDelta));
		panel3.AddChild(fgeoSprite2);
		Vector2 vector = new Vector2(num * -0.5f + 11f, num2 + 71f / Main.AspectRatioDelta);
		for (int i = 0; i < lineCount; i++)
		{
			FInstancedGeoSprite finstancedGeoSprite = new FInstancedGeoSprite(GeoFactory.Instance.UnitCircle, Main.Instance.Scene.MenuGeoPartitionId, 0, FInstancedGeoShader.Standard);
			finstancedGeoSprite.scale = 11f * num3;
			finstancedGeoSprite.SetPosition(new Vector2(vector.x * num3, vector.y));
			finstancedGeoSprite.color = this.subject.City.Definition.Theme.GetLineColor(i, false);
			panel3.AddChild(finstancedGeoSprite);
			vector.x += 34f;
		}
		panel3.Build(0.5f, 0.5f);
		panel3.scale = Main.AspectRatioDelta;
		base.Frame.AddPanel(panel3);
		this.textPanels[3] = panel3;
		panel3.isVisible = false;
		Panel panel4 = new Panel(this.theme, -1f, false, null);
		panel4.AddLabel(new Label(this.theme, this.subject.City.Definition.LocalizedName, PhotoScreen.CityNameFont, this.textColor, TextJustification.DontBreak, -1f, Main.Instance.Scene.MenuGeoPartitionId, 0, null)
		{
			scale = num3,
			anchorY = 0f
		}, new Vector2(0f, num2 + 102f / Main.AspectRatioDelta));
		FGeoSprite fgeoSprite3 = this.AddLine(num4, new Vector2(0f, num2 + 96f / Main.AspectRatioDelta));
		panel4.AddChild(fgeoSprite3);
		this.weekLabel = new Label(this.theme, StringId.NONE, PhotoScreen.SubFont, this.textColor, TextJustification.DontBreak, -1f, Main.Instance.Scene.MenuGeoPartitionId, 0, null);
		this.weekLabel.scale = num3;
		this.weekLabel.anchorY = 1f;
		panel4.AddLabel(this.weekLabel, new Vector2(0f, num2 + 82f / Main.AspectRatioDelta));
		panel4.Build(0.5f, 0.5f);
		panel4.scale = Main.AspectRatioDelta;
		base.Frame.AddPanel(panel4);
		this.textPanels[4] = panel4;
		panel4.isVisible = false;
	}

	// Token: 0x060015EF RID: 5615 RVA: 0x0008522C File Offset: 0x0008342C
	private FGeoSprite AddLine(float width, Vector2 position)
	{
		FPath fpath = new FPath(2, false);
		fpath.SetPoint(0, new Vector2(-width / 2f, 0f));
		fpath.SetPoint(1, new Vector2(width / 2f, 0f));
		FGeoSprite fgeoSprite = new FGeoSprite(fpath.Stroke(new FSolidBrush(1f, -1f, -1f), FStrokePosition.CENTER, true, 0f, null, FStrokeAlphaFringeGeneration.All), Main.Instance.Scene.MenuGeoPartitionId, 0, null, -1, null);
		fgeoSprite.color = this.theme.UiGreyColor;
		fgeoSprite.SetPosition(position);
		fgeoSprite.y += fgeoSprite.height / 2f;
		return fgeoSprite;
	}

	// Token: 0x04000CF5 RID: 3317
	private const float CircleDiameter = 22f;

	// Token: 0x04000CF6 RID: 3318
	private const float CircleSpacing = 12f;

	// Token: 0x04000CF7 RID: 3319
	private const float DividerLineOverhang = 40f;

	// Token: 0x04000CF8 RID: 3320
	private const float TextPanelOffsetFromBottom = 96f;

	// Token: 0x04000CF9 RID: 3321
	private const float CityNameVerticalSpacing = 6f;

	// Token: 0x04000CFA RID: 3322
	private const float LineDotsVerticalSpacing = 25f;

	// Token: 0x04000CFB RID: 3323
	private const float SubTextVerticalSpacing = 14f;

	// Token: 0x04000CFC RID: 3324
	private static DeviceVariable<global::Font> CityNameFont = new DeviceVariable<global::Font>(new global::Font[]
	{
		FontDatabase.Helvetica45Bold,
		FontDatabase.Helvetica45Bold
	});

	// Token: 0x04000CFD RID: 3325
	private static DeviceVariable<global::Font> SubFont = new DeviceVariable<global::Font>(new global::Font[]
	{
		FontDatabase.Helvetica24,
		FontDatabase.Helvetica24
	});

	// Token: 0x04000CFE RID: 3326
	private static PhotoFrame[] Frames = null;

	// Token: 0x04000CFF RID: 3327
	private static PhotoFrame[] FrameDropShadows = null;

	// Token: 0x04000D00 RID: 3328
	private bool isTakingScreenshot;

	// Token: 0x04000D01 RID: 3329
	private CircadianColor textColor;

	// Token: 0x04000D02 RID: 3330
	private IconCircleButton shareButton;

	// Token: 0x04000D03 RID: 3331
	private IconCircleButton passengersButton;

	// Token: 0x04000D04 RID: 3332
	private IconCircleCountButton textButton;

	// Token: 0x04000D05 RID: 3333
	private IconCircleCountButton frameButton;

	// Token: 0x04000D06 RID: 3334
	private Panel[] framePanels;

	// Token: 0x04000D07 RID: 3335
	private int currentFramePanelIndex;

	// Token: 0x04000D08 RID: 3336
	private Panel[] textPanels;

	// Token: 0x04000D09 RID: 3337
	private List<Panel> availableTextPanels = new List<Panel>();

	// Token: 0x04000D0A RID: 3338
	private int currentTextPanelIndex;

	// Token: 0x04000D0B RID: 3339
	private Label scoreLabel;

	// Token: 0x04000D0C RID: 3340
	private Label weekLabel;
}
