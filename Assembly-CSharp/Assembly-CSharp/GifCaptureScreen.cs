using System;
using System.Collections.Generic;
using UI;
using UnityEngine;

// Token: 0x020001C4 RID: 452
public class GifCaptureScreen : PostGameScreen
{
	// Token: 0x170005EE RID: 1518
	// (get) Token: 0x060014EA RID: 5354 RVA: 0x0007CB98 File Offset: 0x0007AD98
	private GifCapturer currentCapturer
	{
		get
		{
			GifCaptureScreen.Mode mode = this.currentMode;
			if (mode == GifCaptureScreen.Mode.TrainLoop)
			{
				return this.trainLoop;
			}
			if (mode != GifCaptureScreen.Mode.Timelapse)
			{
				throw new ArgumentException(string.Format("Unexpected value for currentMode in GifCaptureScreen: {0}", this.currentMode));
			}
			return this.timelapse;
		}
	}

	// Token: 0x060014EB RID: 5355 RVA: 0x0007CBE0 File Offset: 0x0007ADE0
	public GifCaptureScreen(Game game)
		: base(game)
	{
		this.vcrButtonContext = new ButtonContext();
		float num = PostGameScreen.SidebarPanelButtonSize / Main.AspectRatioDelta;
		this.trainLoopButton = new PhotoSidebarButton(this.theme, Icon.Type.CLOCK_SHORT, num, true);
		this.trainLoopButton.SignalRelease += this.OnTrainLoopPressed;
		this.timelapseButton = new PhotoSidebarButton(this.theme, Icon.Type.CLOCK_LONG, num, true);
		this.timelapseButton.SignalRelease += this.OnTimelapsePressed;
		base.BuildLeftSidebar(new List<IconCircleButton> { this.trainLoopButton, this.timelapseButton });
		if (!Main.IsExpo && !Main.IsRetailDemo && !Main.Instance.HasReceievedMemoryWarning)
		{
			this.shareButton = new IconCircleButton(this.theme, GifCaptureScreen.ShareIcon, global::UI.Constants.WHITE, null, true, 1, num, 2.2f);
			this.shareButton.AudioProfile = UIAudioProfile.Save;
			this.shareButton.SignalRelease += this.OnShare;
			base.SetRightButton(this.shareButton);
		}
		this.SetupSharedPanel();
		this.SetupTrainLoopPanel();
		this.SetupTimelapsePanel();
		base.AddBackgroundSprite();
		this.HandleThemeChanged(this.theme);
	}

	// Token: 0x170005EF RID: 1519
	// (get) Token: 0x060014EC RID: 5356 RVA: 0x0007CD2C File Offset: 0x0007AF2C
	private bool IsTrainLoopAvailable
	{
		get
		{
			for (int i = 0; i < this.subject.City.LineCount; i++)
			{
				Line line = this.subject.City.GetLine(i);
				if (!line.IsMothballed && line.TrainCount > 0)
				{
					return true;
				}
			}
			return false;
		}
	}

	// Token: 0x170005F0 RID: 1520
	// (get) Token: 0x060014ED RID: 5357 RVA: 0x0007CD7A File Offset: 0x0007AF7A
	private bool IsTimelapseAvailable
	{
		get
		{
			return this.subject.Movie.FrameCount >= 5;
		}
	}

	// Token: 0x170005F1 RID: 1521
	// (get) Token: 0x060014EE RID: 5358 RVA: 0x0007CD92 File Offset: 0x0007AF92
	public bool IsAvailable
	{
		get
		{
			return this.IsTrainLoopAvailable || this.IsTimelapseAvailable;
		}
	}

	// Token: 0x060014EF RID: 5359 RVA: 0x0007CDA4 File Offset: 0x0007AFA4
	private void SetupSharedPanel()
	{
		float bottomSafeAreaOffset = this.GetBottomSafeAreaOffset();
		this.playbackPanel = new Panel(this.theme, -1f, false, null);
		this.playbackPanel.scale = Main.AspectRatioDelta;
		this.scrubber = new Scrubber(this.theme, 520f / Main.AspectRatioDelta);
		this.scrubber.SignalPosition += this.OnScrub;
		this.scrubber.SignalStop += this.OnScrubberPause;
		this.scrubber.SignalPause += this.OnScrubberPause;
		this.playbackPanel.AddElement(this.scrubber, new Vector2(0f, -256f / Main.AspectRatioDelta + bottomSafeAreaOffset));
		float num = 1.9f / Main.AspectRatioDelta;
		float num2 = 95f / Main.AspectRatioDelta;
		Panel panel = new Panel(this.theme, -1f, false, null);
		this.vcrButtonContext = new ButtonContext();
		this.vcrButtons[0] = new VCRButton(VCRButtonType.SKIP_PREVIOUS, this.theme, this.vcrButtonContext, num, 1, false, false);
		this.vcrButtons[0].AudioProfile = UIAudioProfile.MovieControl;
		this.vcrButtons[0].SignalRelease += this.OnGoToStart;
		panel.AddElement(this.vcrButtons[0], new Vector2(-num2, 0f));
		this.vcrButtons[1] = new VCRButton(VCRButtonType.PAUSE, this.theme, this.vcrButtonContext, num, 1, false, false);
		this.vcrButtons[1].SignalRelease += this.OnPause;
		this.vcrButtons[1].isVisible = false;
		this.vcrButtons[1].AudioProfile = UIAudioProfile.MovieControl;
		panel.AddElement(this.vcrButtons[1], new Vector2(0f, 0f));
		this.vcrButtons[2] = new VCRButton(VCRButtonType.PLAY, this.theme, this.vcrButtonContext, num, 1, false, false);
		this.vcrButtons[2].SignalRelease += this.OnPlay;
		this.vcrButtons[2].AudioProfile = UIAudioProfile.MovieControl;
		panel.AddElement(this.vcrButtons[2], new Vector2(0f, 0f));
		this.vcrButtons[3] = new VCRButton(VCRButtonType.SKIP_NEXT, this.theme, this.vcrButtonContext, num, 1, false, false);
		this.vcrButtons[3].AudioProfile = UIAudioProfile.MovieControl;
		this.vcrButtons[3].SignalRelease += this.OnGoToEnd;
		panel.AddElement(this.vcrButtons[3], new Vector2(num2, 0f));
		panel.y = -322f / Main.AspectRatioDelta + bottomSafeAreaOffset;
		this.playbackPanel.AddChild(panel);
		this.playbackPanel.Build(0.5f, 0.5f);
		base.Frame.AddPanel(this.playbackPanel);
	}

	// Token: 0x060014F0 RID: 5360 RVA: 0x0007D084 File Offset: 0x0007B284
	private void SetupTrainLoopPanel()
	{
		this.trainLoopPanel = new Panel(this.theme, -1f, false, null);
		this.trainLoopContainer = new FContainer();
		this.trainLoopContainer.scale = 0.6f / (Main.Instance.AspectScale * Main.AspectRatioDelta);
		this.trainLoopContainer.y = 19.2f / Main.AspectRatioDelta + this.GetBottomSafeAreaOffset();
		this.trainLoopPanel.AddChild(this.trainLoopContainer);
		FGeoSprite fgeoSprite = new FGeoSprite(GeoFactory.Instance.UnitSquare, Main.Instance.Scene.MaskPartitionId, 1, FShader.Mask, -1, null);
		fgeoSprite.scale = 10000f;
		this.trainLoopContainer.AddChild(fgeoSprite);
		this.trainLoopBackgroundSprite = new FGeoSprite(GeoFactory.Instance.UnitSquare, Main.Instance.Scene.BackgroundPartitionId, 1, FShader.Canvas, -1, null);
		this.trainLoopBackgroundSprite.color = this.subject.City.Definition.Theme.BackgroundColor;
		this.trainLoopContainer.AddChild(this.trainLoopBackgroundSprite);
		this.trainLoopPanel.Build(0.5f, 0.5f);
		this.trainLoopPanel.scale = Main.AspectRatioDelta;
		base.Frame.AddPanel(this.trainLoopPanel);
	}

	// Token: 0x060014F1 RID: 5361 RVA: 0x0007D1E0 File Offset: 0x0007B3E0
	private void SetupTimelapsePanel()
	{
		this.timelapsePanel = new Panel(this.theme, -1f, false, null);
		this.timelapseContainer = new FContainer();
		this.timelapseContainer.scale = 0.6f / (Main.Instance.AspectScale * Main.AspectRatioDelta);
		this.timelapseContainer.y = 19.2f / Main.AspectRatioDelta + this.GetBottomSafeAreaOffset();
		this.timelapsePanel.AddChild(this.timelapseContainer);
		FGeoSprite fgeoSprite = new FGeoSprite(GeoFactory.Instance.UnitSquare, Main.Instance.Scene.MaskPartitionId, 1, FShader.Mask, -1, null);
		fgeoSprite.scale = 10000f;
		this.timelapseContainer.AddChild(fgeoSprite);
		this.timelapseBackgroundSprite = new FGeoSprite(GeoFactory.Instance.UnitSquare, Main.Instance.Scene.BackgroundPartitionId, 1, FShader.Canvas, -1, null);
		this.timelapseBackgroundSprite.color = this.subject.City.Definition.Theme.BackgroundColor;
		this.timelapseContainer.AddChild(this.timelapseBackgroundSprite);
		this.timelapsePanel.Build(0.5f, 0.5f);
		this.timelapsePanel.scale = Main.AspectRatioDelta;
		base.Frame.AddPanel(this.timelapsePanel);
	}

	// Token: 0x060014F2 RID: 5362 RVA: 0x0007D33C File Offset: 0x0007B53C
	public override void HandleTransitionIn(global::UI.Screen previousScreen)
	{
		this.isFadingTransition = previousScreen is GameOverScreen;
		base.HandleTransitionIn(previousScreen);
		if (this.trainLoop != null)
		{
			this.trainLoop.Release();
		}
		this.trainLoop = new TrainLoopGif(this.subject.City.Definition);
		this.timelapse = this.subject.Movie;
		this.trainLoop.RenderCity.CityLayer.container = this.trainLoopContainer;
		this.timelapse.RenderCity.CityLayer.container = this.timelapseContainer;
		if (!this.subject.IsPlayableAreaLimited)
		{
			this.trainLoopBackgroundSprite.scaleX = Futile.screen.halfWidth;
			this.trainLoopBackgroundSprite.scaleY = Futile.screen.halfHeight;
			this.timelapseBackgroundSprite.scaleX = Futile.screen.halfWidth;
			this.timelapseBackgroundSprite.scaleY = Futile.screen.halfHeight;
		}
		else if (Main.Instance.AspectRatio > Main.DefaultAspectRatio)
		{
			this.trainLoopBackgroundSprite.scaleX = Futile.screen.halfHeight * Main.DefaultAspectRatio;
			this.trainLoopBackgroundSprite.scaleY = Futile.screen.halfHeight;
			this.timelapseBackgroundSprite.scaleX = Futile.screen.halfHeight * Main.DefaultAspectRatio;
			this.timelapseBackgroundSprite.scaleY = Futile.screen.halfHeight;
		}
		else
		{
			this.trainLoopBackgroundSprite.scaleX = Futile.screen.halfWidth;
			this.trainLoopBackgroundSprite.scaleY = Futile.screen.halfWidth / Main.DefaultAspectRatio;
			this.timelapseBackgroundSprite.scaleX = Futile.screen.halfWidth;
			this.timelapseBackgroundSprite.scaleY = Futile.screen.halfWidth / Main.DefaultAspectRatio;
		}
		this.ConfigureTrainLoopCity(this.subject.City, this.trainLoop.RenderCity);
		if (previousScreen is GameOverScreen && !Profile.Instance.IsSkippingTransitions)
		{
			this.trainLoopContainer.alpha = 0;
			this.timelapseContainer.alpha = 0;
		}
		else
		{
			this.trainLoopContainer.alpha = 255;
			this.timelapseContainer.alpha = 255;
		}
		this.trainLoopButton.IsEnabled = this.IsTrainLoopAvailable;
		this.timelapseButton.IsEnabled = this.IsTimelapseAvailable;
		if (this.trainLoopButton.IsEnabled)
		{
			this.trainLoopButton.IsSelected = true;
			this.SetMode(GifCaptureScreen.Mode.TrainLoop, true);
		}
		else
		{
			this.timelapseButton.IsSelected = true;
			this.SetMode(GifCaptureScreen.Mode.Timelapse, true);
		}
		this.isLeftSidebarVisible = this.trainLoopButton.IsEnabled && this.timelapseButton.IsEnabled;
		if (this.isLeftSidebarVisible)
		{
			base.Frame.AddPanel(this.leftSidebarPanel);
		}
		else
		{
			base.Frame.RemovePanel(this.leftSidebarPanel, true);
		}
		if (GoogleAnalytics.instance)
		{
			GoogleAnalytics.instance.Event("GifCapture", "Enter", "", -1);
		}
	}

	// Token: 0x060014F3 RID: 5363 RVA: 0x0007D645 File Offset: 0x0007B845
	public override void HandleTransitionOut(global::UI.Screen nextScreen)
	{
		base.HandleTransitionOut(nextScreen);
		this.isFadingTransition = nextScreen is GameOverScreen;
	}

	// Token: 0x060014F4 RID: 5364 RVA: 0x0007D65D File Offset: 0x0007B85D
	protected override float GetAlphaTweenDurationTo(global::UI.Screen nextScreen)
	{
		if (nextScreen is GameOverScreen)
		{
			return PostGameScreen.TWEEN_DURATION * 0.5f;
		}
		return base.GetAlphaTweenDurationTo(nextScreen);
	}

	// Token: 0x060014F5 RID: 5365 RVA: 0x0007D67A File Offset: 0x0007B87A
	protected override void SetTweenAlpha(int tweenAlpha, int easedAlpha)
	{
		base.SetTweenAlpha(tweenAlpha, easedAlpha);
		if (this.isFadingTransition)
		{
			this.backgroundSprite.alpha = easedAlpha;
			this.trainLoopContainer.alpha = easedAlpha;
			this.timelapseContainer.alpha = easedAlpha;
		}
	}

	// Token: 0x060014F6 RID: 5366 RVA: 0x0007D6B0 File Offset: 0x0007B8B0
	public override void Update(TimeInterval time)
	{
		base.Update(time);
		if (this.IsVisible && !this.isFadingTransition)
		{
			float num = (Main.Instance.PostFx.BlurLevelsStrength - 1f) / 2f;
			this.backgroundSprite.alpha = Mathf.Clamp((int)(num * 255f), 0, 255);
		}
		if (this.currentCapturer != null && this.currentCapturer.IsSaving)
		{
			base.Frame.RemovePanel(this.backPanel, true);
			base.Frame.RemovePanel(this.playbackPanel, true);
			base.Frame.RemovePanel(this.rightButtonPanel, true);
			if (this.isLeftSidebarVisible)
			{
				base.Frame.RemovePanel(this.leftSidebarPanel, true);
			}
			float num2 = this.currentCapturer.ProcessSave(this.subject);
			base.Frame.AddPanel(this.backPanel);
			base.Frame.AddPanel(this.playbackPanel);
			base.Frame.AddPanel(this.rightButtonPanel);
			if (this.isLeftSidebarVisible)
			{
				base.Frame.AddPanel(this.leftSidebarPanel);
			}
			if (num2 >= 1f)
			{
				base.Frame.IsLocked = false;
				if (this.shareButton != null)
				{
					this.shareButton.IsEnabled = true;
				}
				this.SetVcrButtonsEnabled(true);
				this.scrubber.CursorPosition = 0f;
				LocalizedString gifmessage = Platform.Instance.GIFMessage;
				if (gifmessage.localString != null)
				{
					NotificationSystem.Instance.AddNotification(gifmessage, NotificationSystem.Position.TOP_CENTRE, null);
				}
			}
			else
			{
				this.scrubber.CursorPosition = num2;
			}
		}
		this.vcrButtonContext.Update();
	}

	// Token: 0x060014F7 RID: 5367 RVA: 0x0007D850 File Offset: 0x0007BA50
	private void SetMode(GifCaptureScreen.Mode mode, bool force = false)
	{
		if (mode != this.currentMode || force)
		{
			this.currentMode = mode;
			this.ResetScrubber();
			if (this.currentMode == GifCaptureScreen.Mode.TrainLoop)
			{
				base.Frame.RemovePanel(this.timelapsePanel, true);
				base.Frame.AddPanel(this.trainLoopPanel);
				return;
			}
			base.Frame.RemovePanel(this.trainLoopPanel, true);
			base.Frame.AddPanel(this.timelapsePanel);
		}
	}

	// Token: 0x060014F8 RID: 5368 RVA: 0x0007D8CC File Offset: 0x0007BACC
	private void ResetScrubber()
	{
		this.Pause();
		this.scrubber.CursorPosition = 0f;
		this.currentFrame = 0;
		this.trainLoop.SetFrame(this.subject, 0);
		this.timelapse.SetFrame(this.subject, 0);
	}

	// Token: 0x060014F9 RID: 5369 RVA: 0x0007D91A File Offset: 0x0007BB1A
	private void OnTrainLoopPressed(Button button, FTouch touch)
	{
		this.SetMode(GifCaptureScreen.Mode.TrainLoop, false);
	}

	// Token: 0x060014FA RID: 5370 RVA: 0x0007D924 File Offset: 0x0007BB24
	private void OnTimelapsePressed(Button button, FTouch touch)
	{
		this.SetMode(GifCaptureScreen.Mode.Timelapse, false);
	}

	// Token: 0x060014FB RID: 5371 RVA: 0x0007D930 File Offset: 0x0007BB30
	private void SetVcrButtonsEnabled(bool enabled)
	{
		for (int i = 0; i < this.vcrButtons.Length; i++)
		{
			if (this.vcrButtons[i] != null)
			{
				this.vcrButtons[i].IsEnabled = enabled;
			}
		}
	}

	// Token: 0x060014FC RID: 5372 RVA: 0x0007D968 File Offset: 0x0007BB68
	public override void HandleThemeChanged(Theme theme)
	{
		base.HandleThemeChanged(theme);
		this.trainLoopButton.UpdateColor();
		this.timelapseButton.UpdateColor();
		if (this.shareButton != null)
		{
			this.shareButton.Color = global::UI.Constants.BLACK.GetColor(this.theme);
		}
		this.trainLoopPanel.HandleThemeChanged(theme);
		this.timelapsePanel.HandleThemeChanged(theme);
		if (this.trainLoop != null)
		{
			this.trainLoop.HandleThemeChanged();
		}
		if (this.timelapse != null)
		{
			this.timelapse.HandleThemeChanged();
		}
		this.trainLoopBackgroundSprite.color = this.subject.City.Definition.Theme.BackgroundColor;
		this.timelapseBackgroundSprite.color = this.subject.City.Definition.Theme.BackgroundColor;
		for (int i = 0; i < this.vcrButtons.Length; i++)
		{
			this.vcrButtons[i].HandleThemeChanged(theme);
		}
	}

	// Token: 0x060014FD RID: 5373 RVA: 0x0007DA68 File Offset: 0x0007BC68
	private void OnShare(Button button, FTouch touch)
	{
		if (this.currentCapturer.IsSaving)
		{
			return;
		}
		if (this.currentCapturer.SaveGIF(this.subject, string.Format("{0} ({1})", this.subject.City.Definition.LocalizedName.localString, this.subject.Score)))
		{
			this.Pause();
			base.Frame.IsLocked = true;
			if (this.shareButton != null)
			{
				this.shareButton.IsEnabled = false;
			}
			this.SetVcrButtonsEnabled(false);
		}
		if (GoogleAnalytics.instance)
		{
			GoogleAnalytics.instance.Event("GifCapture", "Save", "", -1);
		}
	}

	// Token: 0x060014FE RID: 5374 RVA: 0x0007DB1E File Offset: 0x0007BD1E
	private void OnPlay(Button button, FTouch touch)
	{
		this.scrubber.Play(this.currentCapturer.GifDuration);
		this.ShowPauseButton();
	}

	// Token: 0x060014FF RID: 5375 RVA: 0x0007DB3C File Offset: 0x0007BD3C
	private void Pause()
	{
		this.scrubber.Pause();
		this.ShowPlayButton();
	}

	// Token: 0x06001500 RID: 5376 RVA: 0x0007DB4F File Offset: 0x0007BD4F
	private void OnPause(Button button, FTouch touch)
	{
		this.Pause();
	}

	// Token: 0x06001501 RID: 5377 RVA: 0x0007DB57 File Offset: 0x0007BD57
	private void OnGoToStart(Button button, FTouch touch)
	{
		this.scrubber.CursorPosition = 0f;
		this.scrubber.Pause();
		this.ShowPlayButton();
	}

	// Token: 0x06001502 RID: 5378 RVA: 0x0007DB7A File Offset: 0x0007BD7A
	private void OnGoToEnd(Button button, FTouch touch)
	{
		this.scrubber.CursorPosition = 1f;
		this.scrubber.Pause();
		this.ShowPlayButton();
	}

	// Token: 0x06001503 RID: 5379 RVA: 0x0007DB9D File Offset: 0x0007BD9D
	private void OnScrubberPause(Scrubber scrubber)
	{
		this.ShowPlayButton();
	}

	// Token: 0x06001504 RID: 5380 RVA: 0x0007DBA8 File Offset: 0x0007BDA8
	private void ShowPlayButton()
	{
		this.vcrButtons[1].isVisible = false;
		this.vcrButtons[2].isVisible = true;
		if (this.vcrButtons[1].IsOver)
		{
			this.vcrButtons[2].IsSuppressingNextEvent = !this.vcrButtons[2].IsOver;
			this.vcrButtons[2].IsOver = true;
		}
	}

	// Token: 0x06001505 RID: 5381 RVA: 0x0007DC0C File Offset: 0x0007BE0C
	private void ShowPauseButton()
	{
		this.vcrButtons[1].isVisible = true;
		this.vcrButtons[2].isVisible = false;
		if (this.vcrButtons[2].IsOver)
		{
			this.vcrButtons[1].IsSuppressingNextEvent = !this.vcrButtons[1].IsOver;
			this.vcrButtons[1].IsOver = true;
		}
	}

	// Token: 0x06001506 RID: 5382 RVA: 0x0007DC6F File Offset: 0x0007BE6F
	protected override void OnBack(Button button, FTouch touch)
	{
		base.OnBack(button, touch);
		NotificationSystem.Instance.DismissNotifications();
	}

	// Token: 0x06001507 RID: 5383 RVA: 0x0007DC83 File Offset: 0x0007BE83
	protected override void OnAlphaTweenOutComplete(AbstractGoTween tween)
	{
		base.OnAlphaTweenOutComplete(tween);
		if (this.trainLoop != null)
		{
			this.trainLoop.Release();
			this.trainLoop = null;
		}
	}

	// Token: 0x06001508 RID: 5384 RVA: 0x0007DCA8 File Offset: 0x0007BEA8
	private void OnScrub(Scrubber scrubber, float position)
	{
		if (this.currentCapturer != null && !this.currentCapturer.IsSaving)
		{
			int num = Mathf.Clamp(Mathf.FloorToInt(position * (float)this.currentCapturer.FrameCount), 0, this.currentCapturer.FrameCount - 1);
			if (this.currentFrame != num)
			{
				this.currentCapturer.SetFrame(this.subject, num);
				this.currentFrame = num;
			}
		}
	}

	// Token: 0x06001509 RID: 5385 RVA: 0x0007DD13 File Offset: 0x0007BF13
	private float GetBottomSafeAreaOffset()
	{
		return Platform.Instance.GetSafeAreaOffset(CardinalDirection.SOUTH).y / (Main.Instance.AspectScale * Main.AspectRatioDelta);
	}

	// Token: 0x0600150A RID: 5386 RVA: 0x0007DD38 File Offset: 0x0007BF38
	private void ConfigureTrainLoopCity(City city, City renderCity)
	{
		renderCity.Origin = city.Origin;
		renderCity.Zoom = this.subject.GetZoomAtTime(city.Clock.Time);
		while (renderCity.LineCount > 0)
		{
			renderCity.RemoveLine(renderCity.GetLine(0));
		}
		for (int i = 0; i < city.StationCount; i++)
		{
			Station station = city.GetStation(i);
			StationType type = station.Type;
			Station stationById = renderCity.GetStationById(station.Id);
			if (stationById != null)
			{
				stationById.IsVisible = true;
				stationById.SetType(type, false);
			}
			else
			{
				renderCity.AddStation(type, 0, station.Position, false, station.Id, false);
			}
		}
		CityArchive cityArchive = city.CreateArchive();
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		for (int j = 0; j < cityArchive.LineCount; j++)
		{
			LineArchive line = cityArchive.GetLine(j);
			Dictionary<int, LinkArchive> dictionary2 = new Dictionary<int, LinkArchive>();
			for (int k = 0; k < line.LinkCount; k++)
			{
				LinkArchive link = line.GetLink(k);
				dictionary2[link.Id] = link;
			}
			for (int l = 0; l < line.LinkCount; l++)
			{
				LinkArchive link2 = line.GetLink(l);
				if (link2.State == LinkState.MOTHBALLED)
				{
					link2.State = LinkState.ACTIVE;
					for (int m = 0; m < 2; m++)
					{
						LinkStopArchive stop = link2.GetStop(m);
						int connectedLinkId = stop.ConnectedLinkId;
						if (connectedLinkId != -1)
						{
							LinkArchive linkArchive = dictionary2[connectedLinkId];
							for (int n = 0; n < 2; n++)
							{
								LinkStopArchive stop2 = linkArchive.GetStop(n);
								if (stop2.StationId == stop.StationId)
								{
									stop2.ConnectedLinkId = link2.Id;
								}
							}
						}
					}
					if (!dictionary.ContainsKey(line.Index))
					{
						dictionary.Add(line.Index, j);
					}
				}
			}
		}
		for (int num = 0; num < cityArchive.LineCount; num++)
		{
			LineArchive line2 = cityArchive.GetLine(num);
			if (!dictionary.ContainsKey(line2.Index) || dictionary[line2.Index] == num)
			{
				renderCity.AddLine(line2);
			}
		}
		this.trainLoop.GenerateFrames();
	}

	// Token: 0x04000C55 RID: 3157
	private const float ScrubberY = -256f;

	// Token: 0x04000C56 RID: 3158
	private const float ScrubberSize = 520f;

	// Token: 0x04000C57 RID: 3159
	private const float VCRButtonSize = 1.9f;

	// Token: 0x04000C58 RID: 3160
	private const float VCRButtonSpacing = 95f;

	// Token: 0x04000C59 RID: 3161
	private const float MovieY = 19.2f;

	// Token: 0x04000C5A RID: 3162
	private const float MovieScale = 0.6f;

	// Token: 0x04000C5B RID: 3163
	private const int MinTimelapseFrames = 5;

	// Token: 0x04000C5C RID: 3164
	private GifCaptureScreen.Mode currentMode;

	// Token: 0x04000C5D RID: 3165
	private TrainLoopGif trainLoop;

	// Token: 0x04000C5E RID: 3166
	private TimelapseGif timelapse;

	// Token: 0x04000C5F RID: 3167
	private int currentFrame;

	// Token: 0x04000C60 RID: 3168
	private PhotoSidebarButton trainLoopButton;

	// Token: 0x04000C61 RID: 3169
	private PhotoSidebarButton timelapseButton;

	// Token: 0x04000C62 RID: 3170
	private bool isLeftSidebarVisible;

	// Token: 0x04000C63 RID: 3171
	private Panel playbackPanel;

	// Token: 0x04000C64 RID: 3172
	private ButtonContext vcrButtonContext;

	// Token: 0x04000C65 RID: 3173
	private VCRButton[] vcrButtons = new VCRButton[4];

	// Token: 0x04000C66 RID: 3174
	private Scrubber scrubber;

	// Token: 0x04000C67 RID: 3175
	private IconCircleButton shareButton;

	// Token: 0x04000C68 RID: 3176
	private Panel trainLoopPanel;

	// Token: 0x04000C69 RID: 3177
	private FContainer trainLoopContainer;

	// Token: 0x04000C6A RID: 3178
	private FGeoSprite trainLoopBackgroundSprite;

	// Token: 0x04000C6B RID: 3179
	private Panel timelapsePanel;

	// Token: 0x04000C6C RID: 3180
	private FContainer timelapseContainer;

	// Token: 0x04000C6D RID: 3181
	private FGeoSprite timelapseBackgroundSprite;

	// Token: 0x04000C6E RID: 3182
	private bool isFadingTransition;

	// Token: 0x04000C6F RID: 3183
	private static Icon.Type ShareIcon = Icon.Type.DOWNLOAD_GIF;

	// Token: 0x020001C5 RID: 453
	private enum Mode
	{
		// Token: 0x04000C71 RID: 3185
		TrainLoop,
		// Token: 0x04000C72 RID: 3186
		Timelapse
	}
}
