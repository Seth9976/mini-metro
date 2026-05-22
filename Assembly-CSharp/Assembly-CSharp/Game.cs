using System;
using System.Collections.Generic;
using Metro;
using UI;
using UnityEngine;

// Token: 0x020001A2 RID: 418
public class Game : FSmartTouchableInterface, FCapturedTouchableInterface, FMultiTouchableInterface, ILocalized
{
	// Token: 0x17000535 RID: 1333
	// (get) Token: 0x06001269 RID: 4713 RVA: 0x0006A799 File Offset: 0x00068999
	// (set) Token: 0x0600126A RID: 4714 RVA: 0x0006A7A1 File Offset: 0x000689A1
	public bool IsDailyChallenge { get; private set; }

	// Token: 0x17000536 RID: 1334
	// (get) Token: 0x0600126B RID: 4715 RVA: 0x0006A7AA File Offset: 0x000689AA
	// (set) Token: 0x0600126C RID: 4716 RVA: 0x0006A7B2 File Offset: 0x000689B2
	public bool CanStationsOvercrowd { get; set; }

	// Token: 0x17000537 RID: 1335
	// (get) Token: 0x0600126D RID: 4717 RVA: 0x0006A7BB File Offset: 0x000689BB
	// (set) Token: 0x0600126E RID: 4718 RVA: 0x0006A7C3 File Offset: 0x000689C3
	public CityGrid EditModeGrid { get; private set; }

	// Token: 0x17000538 RID: 1336
	// (get) Token: 0x0600126F RID: 4719 RVA: 0x0006A7CC File Offset: 0x000689CC
	// (set) Token: 0x06001270 RID: 4720 RVA: 0x0006A7DD File Offset: 0x000689DD
	public bool HasTouchOffset
	{
		get
		{
			return this.hasTouchOffset && Main.IsTouch;
		}
		set
		{
			this.hasTouchOffset = value;
		}
	}

	// Token: 0x17000539 RID: 1337
	// (get) Token: 0x06001271 RID: 4721 RVA: 0x0006A7E6 File Offset: 0x000689E6
	// (set) Token: 0x06001272 RID: 4722 RVA: 0x0006A7EE File Offset: 0x000689EE
	public AchievementDefinition ActiveAchievementModeDefinition
	{
		get
		{
			return this.activeAchievementModeDefinition;
		}
		set
		{
			this.activeAchievementModeDefinition = value;
			if (this.HudScreen != null)
			{
				this.HudScreen.UpdateChallengeModeButtonState(false);
			}
		}
	}

	// Token: 0x06001273 RID: 4723 RVA: 0x0006A80C File Offset: 0x00068A0C
	public Game(GameMode mode, Scenario scenario, City city, Randomator randomator, bool isDailyChallenge = false)
	{
		for (int i = 0; i < AchievementDatabase.Instance.Count; i++)
		{
			AchievementDatabase.Instance[i].HasLoggedFailure = false;
		}
		if (mode == GameMode.EXTREME)
		{
			Profile.Instance.SetTipRequired(ExtremeTip.Type, true);
		}
		this.IsDailyChallenge = isDailyChallenge;
		if (this.IsDailyChallenge)
		{
			this.dailyChallengeLeaderboard = DailyChallenge.Instance.CurrentLeaderboard;
			this.dailyChallengeExpiry = DailyChallenge.Instance.Expiry;
			this.isFirstDailyChallengeAttempt = !DailyChallenge.Instance.HasBeenPlayedLocally;
		}
		else
		{
			this.dailyChallengeExpiry = -1;
			this.isFirstDailyChallengeAttempt = false;
		}
		if (randomator == null)
		{
			this.randomator = new Randomator();
		}
		else
		{
			this.randomator = randomator;
		}
		if (GoogleAnalytics.instance)
		{
			GoogleAnalytics.instance.Screen = city.Definition.Id;
		}
		this.layer = new GameLayer();
		this.assetDatabase = new AssetDatabase(this);
		this.movie = new TimelapseGif(city.Definition);
		this.mode = mode;
		this.originalMode = (this.IsDailyChallenge ? Profile.Instance.GameMode : mode);
		this.city = city;
		this.city.Game = this;
		this.city.CityLayer.container = this.layer;
		this.city.RegisterAssets(null);
		this.RegisterModeAssets();
		this.city.StartAudio(null, false);
		this.hudScreen = new HudScreen(this);
		this.isShowingAssetPanel = true;
		this.isSnappingAssetPanel = Profile.Instance.IsSkippingTransitions;
		this.IsAutoZoomEnabled = true;
		this.IsAutoStationSpawningEnabled = true;
		this.IsAutoPassengerSpawningEnabled = true;
		this.CanStationsOvercrowd = true;
		this.tipSystem = new TipSystem(this);
		this.AchievementHelper = new AchievementHelperSystem(this);
		this.scenario = scenario;
		if (this.scenario != null)
		{
			this.scenario.Update(this);
		}
		if (this.IsAutoZoomEnabled)
		{
			this.reachedEndZoom = false;
			this.zoom.Min = this.city.Definition.StartZoom;
			this.zoom.Max = this.City.Definition.MaxZoom;
			this.zoom.RawValue = this.city.Definition.StartZoom;
			this.BeginZoom(this.city.Definition.EndZoom, (float)this.city.Definition.ZoomDuration * 20f, (float)this.city.Definition.ZoomDelay * 20f, this.city.Definition.EarlyZoomCoefficient, this.city.Definition.LateZoomCoefficient);
		}
		this.city.Start(!Profile.Instance.IsSkippingTransitions);
		this.RecordStatistics();
		this.scoreController = new ScoreController(this.City.Clock, null);
		if (this.mode != GameMode.FAQ)
		{
			this.hudScreen.UpdateTransform();
		}
		else
		{
			this.HudScreen.AssetPanel.IsForcedUp = false;
			this.HudScreen.AssetPanel.IsUp = false;
			this.HudScreen.ClockWidget.IsForcedHidden = true;
			this.HudScreen.Hide(false);
			this.isShowingAssetPanel = false;
			for (int j = 0; j < 5; j++)
			{
				this.assetDatabase.AddAsset(AssetType.Crossing, true);
			}
		}
		this.lastHourScheduled = Mathf.FloorToInt(this.city.Clock.GetAbsoluteHour(0f));
		this.day = this.city.Clock.Day;
		this.week = this.city.Clock.Week;
		this.lineBuilder = new LineBuilder(this);
		this.assetBuilder = new AssetBuilder(this);
		this.stationEditor = new StationEditor(this);
		if (!this.AreAssetsEnabled)
		{
			this.assetBuilder.IsEnabled = false;
		}
		this.BuildScreens();
		this.spawnController = new SpawnController(this);
		DevPathfindView.Instance.City = this.city;
		DevLineView.Instance.City = this.city;
		DevStationView.Instance.City = this.city;
		this.InitialiseAchievementsView();
		AudioSystem.Instance.SignalPulse += this.OnPulse;
		for (int k = 0; k < 7; k++)
		{
			this.restrictedAssetMaximum[k] = new int[5];
			this.restrictedAssetMinimum[k] = new int[5];
			for (int l = 0; l < 5; l++)
			{
				this.restrictedAssetMinimum[k][l] = int.MaxValue;
			}
		}
		this.nextPulseHour = Mathf.RoundToInt(this.city.Clock.Hour);
		if (this.City.StationCount > 0 && this.DoesAllowMovies)
		{
			this.movie.AddFrame(this.City, this.city.Clock.Time);
		}
		this.PrepareMode(true);
	}

	// Token: 0x06001274 RID: 4724 RVA: 0x0006AE2C File Offset: 0x0006902C
	public Game(GameArchive archive, bool isAutoResume = false)
	{
		for (int i = 0; i < AchievementDatabase.Instance.Count; i++)
		{
			AchievementDatabase.Instance[i].HasLoggedFailure = false;
		}
		this.randomator = new Randomator();
		this.layer = new GameLayer();
		this.assetDatabase = new AssetDatabase(this);
		this.movie = new TimelapseGif(archive.City.Definition, archive.Movie);
		this.mode = archive.Mode;
		this.originalMode = archive.Mode;
		this.city = new City(this, archive.City);
		this.city.CityLayer.container = this.layer;
		if (this.mode == GameMode.EXTREME)
		{
			Profile.Instance.SetTipRequired(ExtremeTip.Type, true);
		}
		this.dailyChallengeExpiry = archive.DailyChallengeExpiry;
		if (this.dailyChallengeExpiry > -1)
		{
			this.IsDailyChallenge = true;
			this.dailyChallengeLeaderboard = null;
			this.isFirstDailyChallengeAttempt = archive.IsFirstDailyChallengeAttempt;
		}
		bool flag = Profile.Instance.IsSkippingTransitions || isAutoResume;
		this.hudScreen = new HudScreen(this);
		this.isShowingAssetPanel = true;
		this.isSnappingAssetPanel = flag;
		this.city.RegisterAssets(archive);
		this.city.StartAudio(null, false);
		if (this.city.AudioEnvironment != null)
		{
			this.city.AudioEnvironment.WeekIndex = archive.HarmonyIndex;
			this.city.AudioEnvironment.BassIndex = archive.BassIndex;
		}
		if (GoogleAnalytics.instance)
		{
			GoogleAnalytics.instance.Screen = this.city.Definition.Id;
		}
		if (archive.ActiveChallengeAchievementId != "" && AchievementDatabase.Instance.ContainsAchievement(archive.ActiveChallengeAchievementId))
		{
			this.ActiveAchievementModeDefinition = AchievementDatabase.Instance[archive.ActiveChallengeAchievementId];
		}
		this.IsAutoZoomEnabled = true;
		this.IsAutoStationSpawningEnabled = true;
		this.IsAutoPassengerSpawningEnabled = true;
		this.CanStationsOvercrowd = true;
		this.tipSystem = new TipSystem(this);
		if (this.city.LineCount > 0)
		{
			this.tipSystem.HandleLineAdded(this.city.GetLine(0));
		}
		this.AchievementHelper = new AchievementHelperSystem(this);
		if (this.IsAutoZoomEnabled)
		{
			this.reachedEndZoom = archive.ReachedEndZoom;
			this.zoom.Min = archive.ZoomStart;
			this.zoom.Max = this.City.Definition.MaxZoom;
			this.zoom.RawValue = archive.ZoomStart;
			float num = ((archive.ZoomEnd > 0f) ? archive.ZoomEnd : this.city.Definition.EndZoom);
			this.BeginZoom(num, (float)this.city.Definition.ZoomDuration * 20f, (float)this.city.Definition.ZoomDelay * 20f, archive.ZoomEarlyCoefficient, archive.ZoomLateCoefficient);
			this.zoomStartTime = archive.ZoomStartTime;
			this.zoomEndTime = archive.ZoomEndTime;
			this.zoom.Min = this.GetZoomAtTime(this.city.Clock.Time);
			this.zoom.RawValue = this.zoom.Min;
			this.City.Zoom = this.zoom.Min;
		}
		this.hudScreen.UpdateTransform();
		this.lastHourScheduled = Mathf.FloorToInt(this.city.Clock.GetAbsoluteHour(0f));
		this.day = this.city.Clock.Day;
		this.week = this.city.Clock.Week;
		this.lineBuilder = new LineBuilder(this);
		this.assetBuilder = new AssetBuilder(this);
		this.stationEditor = new StationEditor(this);
		this.BuildScreens();
		this.spawnController = new SpawnController(this);
		DevPathfindView.Instance.City = this.city;
		DevLineView.Instance.City = this.city;
		DevStationView.Instance.City = this.city;
		this.InitialiseAchievementsView();
		AudioSystem.Instance.SignalPulse += this.OnPulse;
		this.nextMilestone = archive.NextMilestone;
		this.pendingAssetCount = archive.PendingAssetCount;
		this.lastWeekAwardsProcessed = archive.LastWeekAwardsProcessed;
		for (int j = 0; j < 7; j++)
		{
			this.restrictedAssetMinimum[j] = archive.RestrictedAssetMinimum[j];
			this.restrictedAssetMaximum[j] = archive.RestrictedAssetMaximum[j];
		}
		this.statistics.FromArchive(archive.StatisticsArchive);
		this.trackedDaysCount = this.city.Clock.Day;
		this.hudScreen.ClockWidget.Show(false, flag);
		ScoreWidget scoreWidget = this.hudScreen.ScoreWidget;
		if (scoreWidget != null)
		{
			scoreWidget.Show(flag);
		}
		ZenScoreWidget zenScoreWidget = this.hudScreen.ZenScoreWidget;
		if (zenScoreWidget != null)
		{
			zenScoreWidget.Show(flag);
		}
		this.scoreController = new ScoreController(this.City.Clock, archive);
		this.HudScreen.Score = this.Score;
		this.HudScreen.SetZenScore(this.scoreController.RollingScore, this.NextMilestone, this.PreviousMilestone);
		this.hudScreen.Sync();
		this.PrepareMode(true);
		this.nextMapId = ((archive.NextMapId.Length > 0) ? archive.NextMapId : null);
		this.nextPulseHour = Mathf.CeilToInt(this.city.Clock.Hour);
		this.sync.Reset(AudioSyncState.ResumeClock);
	}

	// Token: 0x06001275 RID: 4725 RVA: 0x0006B500 File Offset: 0x00069700
	private void InitialiseAchievementsView()
	{
		DevAchievementsView.Instance.Initialise(this, this.restrictedAssetMinimum, this.restrictedAssetMaximum);
		for (int i = 0; i < AchievementDatabase.Instance.Count; i++)
		{
			AchievementDefinition achievementDefinition = AchievementDatabase.Instance[i];
			if (!(achievementDefinition.CityId != this.City.Definition.Id) || !(achievementDefinition.CityId != this.City.Definition.BaseCityId))
			{
				DevAchievementsView.Instance.AddAchievement(achievementDefinition);
			}
		}
	}

	// Token: 0x06001276 RID: 4726 RVA: 0x0006B58C File Offset: 0x0006978C
	public void HandleOrientationChanged()
	{
		if (this.HudScreen != null)
		{
			this.HudScreen.HandleOrientationChanged();
		}
		for (int i = 0; i < this.screens.Length; i++)
		{
			if (this.screens[i] != null)
			{
				this.screens[i].HandleOrientationChanged();
			}
		}
	}

	// Token: 0x06001277 RID: 4727 RVA: 0x0006B5D8 File Offset: 0x000697D8
	private void BuildScreens()
	{
		if (this.screens == null)
		{
			this.screens = new global::UI.Screen[12];
		}
		this.screens[0] = new PauseScreen(this);
		this.screens[1] = new GameOverScreen(this);
		this.screens[2] = new NewAssetScreen(this);
		this.screens[3] = (Main.IsDemo ? null : new PhotoScreen(this));
		this.screens[4] = ((Main.IsMobile || Main.IsDemo) ? null : new StatisticsScreen(this));
		this.screens[5] = (Main.IsDemo ? new IntroScreen(this) : null);
		this.screens[6] = (Main.IsDemo ? null : new SigilScreen(this));
		this.screens[7] = (Main.IsDemo ? new BuyScreen(this) : null);
		this.screens[8] = ((Main.IsDemo || this.Mode == GameMode.FAQ) ? null : new InGameFAQScreen(this));
		this.screens[9] = (Main.IsDemo ? null : new InGameAchievementScreen(this));
		this.screens[10] = (Main.IsDemo ? null : new CompletedAchievementScreen(this));
		this.screens[11] = (Main.IsDemo ? null : new GifCaptureScreen(this));
	}

	// Token: 0x06001278 RID: 4728 RVA: 0x0006B70F File Offset: 0x0006990F
	private void ResumeAudio()
	{
		this.city.ResumeAudio();
	}

	// Token: 0x06001279 RID: 4729 RVA: 0x0006B71C File Offset: 0x0006991C
	public float GetZoom()
	{
		return this.zoom.RawValue;
	}

	// Token: 0x0600127A RID: 4730 RVA: 0x0006B729 File Offset: 0x00069929
	public float GetMinZoom()
	{
		return this.zoom.Min;
	}

	// Token: 0x0600127B RID: 4731 RVA: 0x0006B736 File Offset: 0x00069936
	public void GetDefaultOffsetPosition(out Vector2 position, out float scale)
	{
		scale = this.zoom.Min;
		position = this.City.GetOffsetAtZoom(this.zoom.Min * Main.Instance.AspectScale);
	}

	// Token: 0x0600127C RID: 4732 RVA: 0x0006B729 File Offset: 0x00069929
	public float GetDefaultZoomScale()
	{
		return this.zoom.Min;
	}

	// Token: 0x0600127D RID: 4733 RVA: 0x0006B76C File Offset: 0x0006996C
	public void RestoreZoom(bool updateZoomScales = false)
	{
		this.zoom.RawValue = this.zoom.Min;
		this.isGesturing = false;
		this.isScrolling = false;
		if (updateZoomScales)
		{
			this.City.UpdateZoomScales(this.zoom.Min);
		}
	}

	// Token: 0x0600127E RID: 4734 RVA: 0x0006B7AC File Offset: 0x000699AC
	public void Release()
	{
		AudioSystem.Instance.SignalPulse -= this.OnPulse;
		this.IsDebuggingAudio = false;
		this.IsDebuggingPathfind = false;
		DevPathfindView.Instance.City = null;
		this.IsDebuggingLines = false;
		DevLineView.Instance.City = null;
		this.IsDebuggingStationService = false;
		DevStationView.Instance.City = null;
		this.IsDebuggingAchievements = false;
		DevAchievementsView.Instance.Initialise(null, null, null);
		this.city.Release();
		this.city = null;
		this.movie.Release();
		this.movie = null;
		this.layer.Release(true);
		for (int i = 0; i < this.screens.Length; i++)
		{
			global::UI.Screen screen = this.screens[i];
			if (screen != null)
			{
				screen.Release();
			}
		}
		this.hudScreen.Release();
	}

	// Token: 0x0600127F RID: 4735 RVA: 0x0006B880 File Offset: 0x00069A80
	public void ResetScenario()
	{
		this.IsAutoStationSpawningEnabled = true;
		this.IsAutoPassengerSpawningEnabled = true;
		this.IsAutoZoomEnabled = true;
		this.HudScreen.IsBackVisible = true;
		this.HudScreen.ClockWidget.IsForcedHidden = false;
		this.HudScreen.AssetPanel.IsHandleVisible = true;
		this.HudScreen.AssetPanel.AreLinesVisible = true;
		this.HudScreen.AssetPanel.AreUnavailableLinesVisible = true;
		this.HudScreen.AssetPanel.AreAssetsVisible = true;
		this.CanStationsOvercrowd = true;
	}

	// Token: 0x06001280 RID: 4736 RVA: 0x0006B90C File Offset: 0x00069B0C
	public void Restart()
	{
		uint seed = this.randomator.GetSeed();
		this.Mode = this.originalMode;
		this.pulseTimes.Clear();
		this.audioTimeScale = 1f;
		this.sync.Reset(AudioSyncState.StartClock);
		this.scheduledTimeScale = TimeScale.Single;
		AudioSystem.Instance.ScheduledPulseTimeScale = TimeScale.Single;
		this.overcrowdedStation = null;
		this.pendingTouchedObject = null;
		if (this.nextMapId != null)
		{
			CityDefinition cityDefinition = CityDatabase.Instance[this.nextMapId];
			if (cityDefinition != null)
			{
				this.ResetScenario();
				if (this.nextScenarioId != null)
				{
					ScenarioDefinition scenarioDefinition = ScenarioDatabase.Instance[this.nextScenarioId];
					if (scenarioDefinition != null)
					{
						this.scenario = new Scenario(scenarioDefinition);
					}
					else
					{
						this.scenario = null;
					}
				}
				else
				{
					this.scenario = null;
				}
				this.city.Release();
				this.city = new City(cityDefinition, null, 0, false, true);
				this.city.Game = this;
				this.city.CityLayer.container = this.layer;
				this.city.CityLayer.IsTransformingStage = true;
				this.city.StartAudio(null, false);
				this.AssetBuilder.HandleGameCityChanged();
				this.hudScreen.HandleGameCityChanged();
				for (int i = 0; i < this.screens.Length; i++)
				{
					global::UI.Screen screen = this.screens[i];
					if (screen != null)
					{
						screen.HandleGameCityChanged();
					}
				}
			}
		}
		for (int j = 0; j < this.screens.Length; j++)
		{
			global::UI.Screen screen2 = this.screens[j];
			if (screen2 != null)
			{
				screen2.HandleGameRestarted();
			}
		}
		this.city.Restart();
		this.movie.Reset(this.city.Definition);
		this.assetDatabase.Reset();
		this.city.RegisterAssets(null);
		this.RegisterModeAssets();
		this.isGesturing = false;
		this.isPanning = false;
		this.isZooming = false;
		this.isScrolling = false;
		this.zoom.Hold();
		this.x.Hold();
		this.y.Hold();
		if (this.IsAutoZoomEnabled)
		{
			this.reachedEndZoom = false;
			this.zoom.Min = this.city.Definition.StartZoom;
			this.zoom.Max = this.city.Definition.MaxZoom;
			this.zoom.RawValue = this.city.Definition.StartZoom;
			this.BeginZoom(this.city.Definition.EndZoom, (float)this.city.Definition.ZoomDuration * 20f, (float)this.city.Definition.ZoomDelay * 20f, this.city.Definition.EarlyZoomCoefficient, this.city.Definition.LateZoomCoefficient);
		}
		else
		{
			this.reachedEndZoom = true;
		}
		this.hudScreen.Restart(this.city.Clock);
		this.hudScreen.UpdateTransform();
		this.isShowingAssetPanel = true;
		this.isSnappingAssetPanel = Profile.Instance.IsSkippingTransitions;
		this.CanStationsOvercrowd = true;
		this.forcedUpgrades = null;
		if (this.scenario != null)
		{
			this.scenario.Restart();
			this.scenario.Update(this);
		}
		this.city.Start(!Profile.Instance.IsSkippingTransitions);
		this.statistics.Reset();
		this.trackedDaysCount = 0;
		this.totalTime = 0f;
		this.RecordStatistics();
		this.lastHourScheduled = Mathf.FloorToInt(this.city.Clock.GetAbsoluteHour(0f));
		this.day = this.city.Clock.Day;
		this.week = this.city.Clock.Week;
		this.tipSystem.Reset();
		this.AchievementHelper.HideAchievement(true);
		this.achievementsAccomplishedThisGame.Clear();
		if (this.ActiveAchievementModeDefinition == null)
		{
			this.HudScreen.UpdateChallengeModeButtonState(true);
		}
		this.nextMilestone = 0;
		this.pendingAssetCount = 0;
		this.lastWeekAwardsProcessed = 0;
		this.scoreController.Reset();
		this.isOver = false;
		for (int k = 0; k < 7; k++)
		{
			for (int l = 0; l < 5; l++)
			{
				this.restrictedAssetMinimum[k][l] = int.MaxValue;
				this.restrictedAssetMaximum[k][l] = 0;
			}
		}
		if (this.City.StationCount > 0 && this.DoesAllowMovies)
		{
			this.movie.AddFrame(this.City, this.city.Clock.Time);
		}
		if (this.City.StationCount != 3)
		{
			global::Metro.Debug.LogWarning(string.Format("Seed {0} has only {1} stations.", seed, this.City.StationCount), Array.Empty<object>());
		}
		this.PrepareMode(true);
		this.nextPulseHour = Mathf.RoundToInt(this.city.Clock.Hour) + 1;
		AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateEvent(AudioSystem.Instance.DspTime, AudioEventType.GameRestart, this.city.Clock, 0.5f, 1f, null, -1f));
	}

	// Token: 0x06001281 RID: 4737 RVA: 0x0006BE44 File Offset: 0x0006A044
	public void PrepareMode(bool changeCityZoom = true)
	{
		if (this.mode == GameMode.SANDBOX)
		{
			this.previousZoom = this.city.Definition.EndZoom;
			this.zoomStartTime = 0f;
			this.zoomEndTime = 0f;
			this.zoom.Min = this.city.Definition.EndZoom;
			this.zoom.Max = this.city.Definition.StartZoom;
			this.zoom.RawValue = this.city.Definition.EndZoom;
			this.reachedEndZoom = true;
			if (this.EditModeGrid != null)
			{
				this.EditModeGrid.Release();
			}
			Rect playableArea = this.city.GetPlayableArea(-1f);
			this.EditModeGrid = new CityGrid(50f, 0.1f, this.city.Theme.SandboxGridColor, 255, playableArea, this.city.Layer, true, this.city);
			this.isEditModeActive = false;
			this.city.CityLayer.ObstacleLayer.AddChild(this.EditModeGrid);
			this.EditModeGrid.Hide(false);
			if (changeCityZoom)
			{
				this.City.Zoom = this.zoom.Min;
			}
			this.City.RemoveInactiveStations();
			this.HudScreen.SetEditModeButton(false);
			this.hudScreen.UpdateTransform();
			this.TipSystem.ShowSandboxEditButtonTip();
		}
	}

	// Token: 0x06001282 RID: 4738 RVA: 0x0006BFB8 File Offset: 0x0006A1B8
	public void RegisterModeAssets()
	{
		if (this.mode == GameMode.SANDBOX)
		{
			for (int i = 0; i < this.city.Definition.LineCount; i++)
			{
				this.assetDatabase.AddAsset(AssetType.Line, false);
			}
			this.assetDatabase.AddAsset(AssetType.Interchange, true);
			for (int j = 0; j <= 1; j++)
			{
				for (int k = 0; k < this.city.Definition.GetUnlockableUpgradeCount(j); k++)
				{
					AssetType type = this.city.Definition.GetUnlockableUpgrade(j, k).Type;
					this.assetDatabase.AddAsset(type, true);
				}
			}
		}
	}

	// Token: 0x1700053A RID: 1338
	// (get) Token: 0x06001283 RID: 4739 RVA: 0x0006C053 File Offset: 0x0006A253
	public bool CanArchive
	{
		get
		{
			return !Main.IsExpo && !this.IsOver && (this.scenario == null || !this.scenario.AnyEventsRemaining);
		}
	}

	// Token: 0x06001284 RID: 4740 RVA: 0x0006C080 File Offset: 0x0006A280
	public GameArchive CreateArchive(GameArchiveMotive motive)
	{
		if (this.scenario != null && this.scenario.AnyEventsRemaining)
		{
			return null;
		}
		this.lineBuilder.HandleTouchCanceled();
		this.assetBuilder.HandleTouchCanceled();
		this.stationEditor.HandleTouchCanceled();
		this.pendingTouchedObject = null;
		GameArchive gameArchive = new GameArchive();
		gameArchive.Motive = motive;
		gameArchive.Mode = this.mode;
		gameArchive.DailyChallengeExpiry = this.dailyChallengeExpiry;
		gameArchive.IsFirstDailyChallengeAttempt = this.isFirstDailyChallengeAttempt;
		gameArchive.City = this.city.CreateArchive();
		gameArchive.Movie = this.movie.CreateArchive();
		this.scoreController.SaveToArchive(gameArchive);
		gameArchive.NextMilestone = this.nextMilestone;
		gameArchive.PendingAssetCount = this.pendingAssetCount;
		gameArchive.LastWeekAwardsProcessed = this.lastWeekAwardsProcessed;
		gameArchive.NextMapId = ((this.nextMapId == null) ? "" : this.nextMapId);
		gameArchive.ReachedEndZoom = this.reachedEndZoom;
		gameArchive.ZoomStart = this.zoomStart;
		gameArchive.ZoomEnd = this.zoomEnd;
		gameArchive.ZoomStartTime = this.zoomStartTime;
		gameArchive.ZoomEndTime = this.zoomEndTime;
		gameArchive.ZoomEarlyCoefficient = this.zoomEarlyCoefficient;
		gameArchive.ZoomLateCoefficient = this.zoomLateCoefficient;
		NewAssetScreen newAssetScreen = null;
		if (this.currentScreen == GameScreen.NewAsset)
		{
			newAssetScreen = this.screens[2] as NewAssetScreen;
		}
		gameArchive.TotalAssets = new List<int>();
		for (int i = 0; i < 10; i++)
		{
			AssetType assetType = (AssetType)i;
			int num = this.assetDatabase.GetTotalAssets(assetType);
			if (newAssetScreen != null)
			{
				num -= newAssetScreen.GetChosenAssetCount(assetType);
			}
			gameArchive.TotalAssets.Add(num);
		}
		gameArchive.StatisticsArchive = this.statistics.CreateArchive();
		gameArchive.RestrictedAssetMinimum = new int[7][];
		gameArchive.RestrictedAssetMaximum = new int[7][];
		for (int j = 0; j < 7; j++)
		{
			gameArchive.RestrictedAssetMinimum[j] = (int[])this.restrictedAssetMinimum[j].Clone();
			gameArchive.RestrictedAssetMaximum[j] = (int[])this.restrictedAssetMaximum[j].Clone();
		}
		AudioEnvironment audioEnvironment = this.city.AudioEnvironment;
		if (audioEnvironment != null)
		{
			gameArchive.HarmonyIndex = audioEnvironment.WeekIndex;
			gameArchive.BassIndex = audioEnvironment.BassIndex;
		}
		if (this.ActiveAchievementModeDefinition != null)
		{
			gameArchive.ActiveChallengeAchievementId = this.ActiveAchievementModeDefinition.Id;
		}
		return gameArchive;
	}

	// Token: 0x1700053B RID: 1339
	// (get) Token: 0x06001285 RID: 4741 RVA: 0x0006C2D0 File Offset: 0x0006A4D0
	public bool IsGifCaptureAvailable
	{
		get
		{
			GifCaptureScreen gifCaptureScreen = this.screens[11] as GifCaptureScreen;
			return gifCaptureScreen != null && gifCaptureScreen.IsAvailable;
		}
	}

	// Token: 0x06001286 RID: 4742 RVA: 0x0006C2F8 File Offset: 0x0006A4F8
	public void Update(float deltaTime)
	{
		if (deltaTime > 0f && this.isShowingAssetPanel)
		{
			this.HudScreen.AssetPanel.Show(this.isSnappingAssetPanel);
			this.HudScreen.ShowEditModeButton();
			this.isShowingAssetPanel = false;
		}
		bool isSchedulingAudioEvents = this.IsSchedulingAudioEvents;
		this.sync.SyncTime(deltaTime, (this.pulseTimes.Count > 0) ? this.pulseTimes[this.pulseTimes.Count - 1] : (-1.0), this.City.Clock, this.time);
		if (!isSchedulingAudioEvents && this.IsSchedulingAudioEvents)
		{
			this.ResumeAudio();
		}
		if (!this.time.IsPaused)
		{
			this.totalTime += this.time.UnsyncedDelta;
		}
		bool flag = false;
		if (this.pulseTimes.Count > 0)
		{
			int num = 0;
			double num2 = -1.0;
			int num3 = 0;
			while (this.pulseTimes.Count > 0 && AudioSystem.Instance.DspTime >= this.pulseTimes[0])
			{
				num2 = this.pulseTimes[0];
				num3 = this.pulseSteps[0];
				this.pulseTimes.RemoveAt(0);
				this.pulseSteps.RemoveAt(0);
				num++;
			}
			if (num > 0)
			{
				flag = true;
				this.HudScreen.AssetPanel.Pulse();
				this.City.Pulse(this.time);
				if (this.time.Scale != this.scheduledTimeScale && this.scheduledTimeScale == AudioSystem.Instance.ActivePulseTimeScale)
				{
					float num4 = (float)(AudioSystem.Instance.DspTime - num2);
					float num5 = this.time.Delta - num4;
					float num6 = this.time.Scale.ScaleTime(Mathf.Max(0f, num5)) + this.scheduledTimeScale.ScaleTime(num4);
					this.time.Delta = num6 / this.scheduledTimeScale.Scale;
					this.time.Scale = this.scheduledTimeScale;
				}
				this.city.OnPulse((float)this.nextPulseHour * 0.8333333f, num3);
				if ((this.sync.State == AudioSyncState.Scale || this.sync.State == AudioSyncState.Synced) && !this.IsPaused)
				{
					if (num > 1)
					{
						this.nextPulseHour += num - 1;
					}
					float hour = this.City.Clock.Hour;
					float num7 = (float)(this.nextPulseHour % 24) - hour;
					float num8 = (float)(this.nextPulseHour % 24 + 24) - hour;
					num7 = ((Mathf.Abs(num7) < Mathf.Abs(num8)) ? num7 : num8);
					if (Mathf.Abs(num7) > 0.1f)
					{
						if (!this.hasPulsedSinceUnpause && num7 > 0.7f)
						{
							this.nextPulseHour--;
						}
						else
						{
							float num9 = 0.8333333f / this.time.Scale.Scale;
							float num10 = num7 * num9;
							this.audioTimeScale = (num9 + num10) / num9;
							this.audioTimeScale = Mathf.Clamp(this.audioTimeScale, 0.67f, 1.5f);
							global::Metro.Debug.Log("Game: audioTimeScale set to {0} (hit pulse {1} at hour {2}).", new object[]
							{
								this.audioTimeScale,
								this.nextPulseHour % 24,
								hour
							});
						}
					}
					else
					{
						this.audioTimeScale = 1f;
					}
					this.hasPulsedSinceUnpause = true;
					this.nextPulseHour++;
				}
			}
		}
		this.time.Delta *= this.audioTimeScale;
		if (this.IsSchedulingAudioEvents)
		{
			this.ScheduleAudioEvents(this.time);
		}
		if ((this.lineBuilder.IsBuilding || this.assetBuilder.IsBuilding) && !Input.GetMouseButton(0) && !this.isCurrentTouchPen)
		{
			this.HandleSmartTouchEnded(-1, null);
		}
		if (this.scenario != null)
		{
			this.scenario.Update(this);
		}
		for (int i = 0; i < this.screens.Length; i++)
		{
			global::UI.Screen screen = this.screens[i];
			if (screen != null)
			{
				screen.Update(this.time);
			}
		}
		this.city.Update(this.time);
		if (!this.IsLocked && this.sync.State != AudioSyncState.WaitForFirstPulse && this.sync.State != AudioSyncState.StartClock && this.AreShortcutsEnabled)
		{
			if (Input.GetKeyDown(KeyCode.Space))
			{
				this.HudScreen.ClockWidget.TogglePause();
			}
			else if (Input.GetKeyDown(KeyCode.RightArrow))
			{
				this.HudScreen.ClockWidget.IncreaseSpeed();
			}
			else if (Input.GetKeyDown(KeyCode.LeftArrow))
			{
				this.HudScreen.ClockWidget.DecreaseSpeed();
			}
		}
		if (this.city.Clock.Day > this.day)
		{
			this.day = this.city.Clock.Day;
			this.CheckAchievements(AchievementType.Day);
			if (this.DoesAllowMovies)
			{
				this.movie.AddFrame(this.City, this.city.Clock.Time);
			}
		}
		if (this.city.Clock.Week > this.week && !this.IsLocked)
		{
			this.week = this.city.Clock.Week;
			if (GoogleAnalytics.instance)
			{
				GoogleAnalytics.instance.Event("Week", string.Format("{0}", this.week), "", -1);
			}
		}
		while (this.city.Clock.Day > this.trackedDaysCount)
		{
			this.trackedDaysCount++;
			this.statistics.NextDay();
			this.RecordStatistics();
		}
		if (flag && this.currentScreen == GameScreen.None && this.scheduledScreen != GameScreen.None)
		{
			this.Screen = this.scheduledScreen;
			this.scheduledScreen = GameScreen.None;
		}
		if (this.doubleTapTimer > 0f)
		{
			this.doubleTapTimer -= this.time.Delta;
			if (this.doubleTapTimer <= 0f)
			{
				this.doubleTapTimer = 0f;
				this.tappedObject = null;
			}
		}
		if (!this.reachedEndZoom)
		{
			float zoomAtTime = this.GetZoomAtTime(this.city.Clock.ZoomTime);
			if (zoomAtTime != this.zoom.Min)
			{
				bool flag2 = Mathf.Abs(this.zoom.RawValue - this.zoom.Min) < 0.001f && !this.isZooming;
				this.zoom.Min = zoomAtTime;
				if (flag2)
				{
					this.zoom.RawValue = zoomAtTime;
				}
			}
			if (zoomAtTime <= this.zoomEnd)
			{
				this.reachedEndZoom = true;
			}
		}
		if (this.isFocusing)
		{
			bool flag3 = Mathf.Approximately(this.x.RawValue, this.focusPoint.x);
			bool flag4 = Mathf.Approximately(this.y.RawValue, this.focusPoint.y);
			if (!flag3 && !flag4)
			{
				this.x.RawValue += (this.focusPoint.x - this.x.RawValue) * 0.1f;
				this.y.RawValue += (this.focusPoint.y - this.y.RawValue) * 0.1f;
				if (this.zoom.RawValue < global::Constants.FOCUS_ZOOM_AMOUNT)
				{
					this.zoom.RawValue += (global::Constants.FOCUS_ZOOM_AMOUNT - this.zoom.RawValue) * 0.1f;
				}
			}
			else if (flag3 && flag4)
			{
				this.x.RawValue = this.focusPoint.x;
				this.y.RawValue = this.focusPoint.y;
			}
		}
		else if (!this.isFocusing && this.shouldReturnZoom)
		{
			this.x.RawValue += (this.gestureBounds.center.x - this.x.RawValue) * 0.1f;
			this.y.RawValue += (this.gestureBounds.center.y - this.y.RawValue) * 0.1f;
			this.zoom.RawValue += (this.previousZoom - this.zoom.RawValue) * 0.2f;
			if (Mathf.Approximately(this.zoom.RawValue, this.previousZoom))
			{
				this.shouldReturnZoom = false;
				this.zoom.RawValue = this.previousZoom;
			}
		}
		if (this.isScrolling)
		{
			Vector2 zero = Vector2.zero;
			if (this.scrollingDirection.x < 0f && this.x.RawValue < this.x.Min)
			{
				zero.x = this.x.Min - this.x.RawValue;
			}
			else if (this.scrollingDirection.x > 0f && this.x.RawValue > this.x.Max)
			{
				zero.x = this.x.RawValue - this.x.Max;
			}
			if (this.scrollingDirection.y < 0f && this.y.RawValue < this.y.Min)
			{
				zero.y = this.y.Min - this.y.RawValue;
			}
			else if (this.scrollingDirection.y > 0f && this.y.RawValue > this.y.Max)
			{
				zero.y = this.y.RawValue - this.y.Max;
			}
			Vector2 vector = new Vector2(1f, 1f);
			vector.x = GoEaseSinusoidal.EaseInOut(Mathf.Clamp01(zero.x / 100f), 1f, -1f, 1f);
			vector.y = GoEaseSinusoidal.EaseInOut(Mathf.Clamp01(zero.y / 100f), 1f, -1f, 1f);
			float num11 = 1f / this.zoom.ConstrainedValue;
			this.x.RawValue += this.scrollingDirection.x * (0.2f * this.bufferDistance) * vector.x * num11;
			this.y.RawValue += this.scrollingDirection.y * (0.2f * this.bufferDistance) * vector.y * num11;
			if (this.cachePosition != Vector2.zero)
			{
				this.lineBuilder.HandleTouchMove(this.cachePosition);
			}
		}
		if (!this.IsLocked)
		{
			if (this.isGesturing || this.isScrolling)
			{
				this.zoom.Update(this.time);
			}
			this.UpdateGestureBounds();
			Vector2 center = this.gestureBounds.center;
			if (!this.isGesturing && !this.isScrolling)
			{
				if (this.zoom.RawValue <= this.zoom.Min)
				{
					this.x.RawValue = center.x;
					this.y.RawValue = center.y;
				}
			}
			else
			{
				this.x.SpringTargetAbsolute = center.x;
				this.y.SpringTargetAbsolute = center.y;
				this.x.Update(this.time);
				this.y.Update(this.time);
				this.isGesturing = this.isPanning || this.isZooming || this.zoom.IsSpringing || !this.zoom.IsWithinConstraints || !this.x.IsWithinConstraints || !this.y.IsWithinConstraints;
			}
			this.city.Zoom = this.zoom.ConstrainedValue;
			Vector2 vector2 = new Vector2(this.x.ConstrainedValue, this.y.ConstrainedValue) * (this.city.Zoom * Main.Instance.AspectScale);
			Vector2 vector3 = this.City.GetOffsetAtZoom(this.city.Zoom * Main.Instance.AspectScale) * (this.city.Zoom * Main.Instance.AspectScale);
			this.city.Offset = vector2 - vector3;
		}
		this.scoreController.Update();
		if (this.IsScoreRolling)
		{
			float rollingScore = this.scoreController.RollingScore;
			this.HudScreen.SetZenScore(rollingScore, this.NextMilestone, this.PreviousMilestone);
			if (this.AreAwardsBasedOnMilestones)
			{
				while (this.scoreController.DiscreteRollingScore >= global::Constants.ZenMilestone(this.nextMilestone))
				{
					this.ReachMilestone();
				}
			}
		}
		if (this.Mode != GameMode.FAQ)
		{
			int num12 = (this.IsScoreRolling ? this.scoreController.DiscreteRollingScore : this.Score);
			if (this.Mode == GameMode.SANDBOX)
			{
				num12 = 0;
			}
			Platform.Instance.SetRichPresenceString(this.City.Definition.IsUgc ? this.City.Definition.CustomName.localString : this.City.Definition.NameId.ToString(), !this.City.Definition.IsUgc, this.ModeString, num12);
			this.hudScreen.Update(this.time);
			this.tipSystem.Update(this.time, this.isOver);
			this.AchievementHelper.Update(this.time);
			if (!this.isOver && this.spawnController != null)
			{
				this.spawnController.Update(this.time);
			}
		}
		if (!this.shownSigil && this.City.Definition.Id == "canberra" && !this.IsLocked && this.IsSigilComplete)
		{
			this.Screen = GameScreen.Sigil;
			this.shownSigil = true;
		}
		this.lineBuilder.Update(this.time);
		this.stationEditor.Update(this.time);
	}

	// Token: 0x1700053C RID: 1340
	// (get) Token: 0x06001287 RID: 4743 RVA: 0x0006D18B File Offset: 0x0006B38B
	public bool IsAudioSynced
	{
		get
		{
			return this.sync.IsSynced;
		}
	}

	// Token: 0x1700053D RID: 1341
	// (get) Token: 0x06001288 RID: 4744 RVA: 0x0006D198 File Offset: 0x0006B398
	private bool IsSigilComplete
	{
		get
		{
			List<int> list = new List<int>();
			int num = this.GetLineId("outer.8", "outer.7", list);
			if (num == -1 || num != this.GetLineId("outer.7", "outer.4", list) || num != this.GetLineId("outer.4", "outer.5", list) || num != this.GetLineId("outer.4", "outer.3", list) || num != this.GetLineId("outer.3", "outer.2", list))
			{
				return false;
			}
			num = this.GetLineId("inner.5", "inner.4", list);
			if (num == -1 || num != this.GetLineId("inner.4", "inner.3", list) || num != this.GetLineId("inner.3", "inner.6", list) || num != this.GetLineId("inner.3", "inner.2", list) || num != this.GetLineId("inner.2", "inner.1", list) || num != this.GetLineId("inner.1", "inner.0", list))
			{
				return false;
			}
			num = this.GetLineId("c.1", "c.2", list);
			if (num == -1 || num != this.GetLineId("c.2", "c.3", list) || num != this.GetLineId("c.3", "c.4", list) || num != this.GetLineId("c.4", "c.5", list) || num != this.GetLineId("c.5", "c.6", list) || num != this.GetLineId("c.6", "c.7", list))
			{
				return false;
			}
			num = this.GetLineId("loop0.0", "loop0.1", list);
			if (num == -1 || num != this.GetLineId("loop0.1", "loop0.2", list) || num != this.GetLineId("loop0.2", "loop0.3", list) || num != this.GetLineId("loop0.3", "loop0.0", list))
			{
				return false;
			}
			num = this.GetLineId("loop1.0", "loop1.1", list);
			if (num == -1 || num != this.GetLineId("loop1.1", "loop1.2", list) || num != this.GetLineId("loop1.2", "loop1.3", list) || num != this.GetLineId("loop1.3", "loop1.0", list))
			{
				return false;
			}
			num = this.GetLineId("loop2.0", "loop2.1", list);
			if (num == -1 || num != this.GetLineId("loop2.1", "loop2.2", list) || num != this.GetLineId("loop2.2", "loop2.3", list) || num != this.GetLineId("loop2.3", "loop2.0", list))
			{
				return false;
			}
			num = this.GetLineId("loop3.0", "loop3.1", list);
			if (num == -1 || num != this.GetLineId("loop3.1", "loop3.2", list) || num != this.GetLineId("loop3.2", "loop3.3", list) || num != this.GetLineId("loop3.3", "loop3.0", list))
			{
				return false;
			}
			for (int i = 0; i < this.City.LineCount; i++)
			{
				Line line = this.City.GetLine(i);
				for (int j = 0; j < line.Count; j++)
				{
					Link link = line[j];
					if (!list.Contains(link.Id))
					{
						return false;
					}
				}
			}
			return true;
		}
	}

	// Token: 0x06001289 RID: 4745 RVA: 0x0006D4B0 File Offset: 0x0006B6B0
	public void ResetFocusPoint()
	{
		this.focusPoint = Vector2.zero;
		if (this.shouldReturnZoom)
		{
			this.x.SpringTo(this.gestureBounds.center.x);
			this.y.SpringTo(this.gestureBounds.center.y);
		}
		this.isFocusing = false;
	}

	// Token: 0x0600128A RID: 4746 RVA: 0x0006D510 File Offset: 0x0006B710
	public void SetFocusPoint(Vector2 point, bool overwritePreviousZoom = true)
	{
		if (this.focusPoint == point)
		{
			return;
		}
		this.focusPoint = point;
		if (overwritePreviousZoom)
		{
			this.previousZoom = this.zoom.RawValue;
		}
		this.isFocusing = true;
		this.shouldReturnZoom = this.previousZoom <= global::Constants.FOCUS_ZOOM_AMOUNT;
	}

	// Token: 0x0600128B RID: 4747 RVA: 0x0006D564 File Offset: 0x0006B764
	private int GetLineId(string station0Id, string station1Id, List<int> linkIds)
	{
		for (int i = 0; i < this.City.LineCount; i++)
		{
			Line line = this.City.GetLine(i);
			for (int j = 0; j < line.Count; j++)
			{
				Link link = line[j];
				if (link.GetStop(0).Station != null && link.GetStop(1).Station != null && ((link.GetStop(0).Station.Tag == station0Id && link.GetStop(1).Station.Tag == station1Id) || (link.GetStop(1).Station.Tag == station0Id && link.GetStop(0).Station.Tag == station1Id)))
				{
					linkIds.Add(link.Id);
					return line.Index;
				}
			}
		}
		return -1;
	}

	// Token: 0x0600128C RID: 4748 RVA: 0x0006D650 File Offset: 0x0006B850
	public void LateUpdate()
	{
		this.hudScreen.LateUpdate();
		this.assetBuilder.LateUpdate();
	}

	// Token: 0x0600128D RID: 4749 RVA: 0x0006D668 File Offset: 0x0006B868
	public void OnAssetApplied(AssetType asset)
	{
		if (asset == AssetType.Locomotive)
		{
			this.CountRestriction(RestrictionType.Locomotive, null, true);
			return;
		}
		if (asset != AssetType.Carriage)
		{
			return;
		}
		this.CountRestriction(RestrictionType.Carriage, null, true);
	}

	// Token: 0x0600128E RID: 4750 RVA: 0x0006D688 File Offset: 0x0006B888
	public bool HasBreachedTrackedAchievementRestriction(AchievementDefinition achievementToTestAgainst = null, bool showTipsOnFailure = true)
	{
		if (achievementToTestAgainst == null)
		{
			achievementToTestAgainst = this.ActiveAchievementModeDefinition;
		}
		return false | !this.CountRestriction(RestrictionType.Carriage, achievementToTestAgainst, showTipsOnFailure) | !this.CountRestriction(RestrictionType.Crossing, achievementToTestAgainst, showTipsOnFailure) | !this.CountRestriction(RestrictionType.Hub, achievementToTestAgainst, showTipsOnFailure) | !this.CountRestriction(RestrictionType.Line, achievementToTestAgainst, showTipsOnFailure) | !this.CountRestriction(RestrictionType.Locomotive, achievementToTestAgainst, showTipsOnFailure) | !this.CountRestriction(RestrictionType.Loop, achievementToTestAgainst, showTipsOnFailure) | !this.CountRestriction(RestrictionType.Station, achievementToTestAgainst, showTipsOnFailure);
	}

	// Token: 0x0600128F RID: 4751 RVA: 0x0006D6FC File Offset: 0x0006B8FC
	private void HandleAchievementModeTip(Vector2 anchorPosition, StringId messageStringId, bool hollowTip, AssetToolbarButton button = null, IMessageAnchor optionalMessageAnchor = null, float duration = -1f)
	{
		this.HudScreen.ClockWidget.TriggerVCRButtonPress(VCRButtonType.PAUSE);
		this.AchievementHelper.SetAchievement(anchorPosition, messageStringId, hollowTip, button, optionalMessageAnchor, 1f, duration);
		global::Metro.Debug.Log("We've failed an achievement so we're pausing!  Achievement failed message is {0}.", new object[] { messageStringId.ToString() });
	}

	// Token: 0x06001290 RID: 4752 RVA: 0x0006D754 File Offset: 0x0006B954
	public void OnLineEditComplete()
	{
		this.CountRestriction(RestrictionType.Crossing, null, true);
		this.CountRestriction(RestrictionType.Hub, null, true);
		this.CountRestriction(RestrictionType.Line, null, true);
		this.CountRestriction(RestrictionType.Locomotive, null, true);
		this.CountRestriction(RestrictionType.Loop, null, true);
		this.CountRestriction(RestrictionType.Station, null, true);
		for (int i = 0; i < this.City.LineCount; i++)
		{
			Line line = this.City.GetLine(i);
			if (!line.IsMothballed && !line.IsBeingEdited)
			{
				line.UpdateCrossings();
				line.GenerateTerminators();
			}
		}
	}

	// Token: 0x06001291 RID: 4753 RVA: 0x0006D7DC File Offset: 0x0006B9DC
	private AchievementRestrictionDefinition GetRestrictionDefinitionMatchingType(RestrictionType typeToCount, AchievementDefinition achievementToTestAgainst)
	{
		if (achievementToTestAgainst != null)
		{
			for (int i = 0; i < achievementToTestAgainst.RestrictionCount; i++)
			{
				AchievementRestrictionDefinition restriction = achievementToTestAgainst.GetRestriction(i);
				if (restriction.Type == typeToCount)
				{
					return restriction;
				}
			}
		}
		return null;
	}

	// Token: 0x06001292 RID: 4754 RVA: 0x0006D814 File Offset: 0x0006BA14
	private bool CountRestriction(RestrictionType typeToCount, AchievementDefinition achievementToTestAgainst = null, bool showTipsOnFailure = true)
	{
		if (achievementToTestAgainst == null)
		{
			achievementToTestAgainst = this.ActiveAchievementModeDefinition;
		}
		AchievementRestrictionDefinition restrictionDefinitionMatchingType = this.GetRestrictionDefinitionMatchingType(typeToCount, achievementToTestAgainst);
		bool flag = true;
		switch (typeToCount)
		{
		case RestrictionType.Carriage:
			flag = this.CountCarriages(restrictionDefinitionMatchingType, -1, showTipsOnFailure, null);
			break;
		case RestrictionType.Crossing:
			flag = this.CountCrossings(restrictionDefinitionMatchingType, showTipsOnFailure);
			break;
		case RestrictionType.Hub:
			flag = this.CountHubs(restrictionDefinitionMatchingType, showTipsOnFailure);
			break;
		case RestrictionType.Line:
			flag = this.CountLines(restrictionDefinitionMatchingType, showTipsOnFailure);
			break;
		case RestrictionType.Locomotive:
			flag = this.CountLocomotives(restrictionDefinitionMatchingType, -1, showTipsOnFailure, null);
			break;
		case RestrictionType.Loop:
			flag = this.CountLoops(restrictionDefinitionMatchingType, showTipsOnFailure);
			break;
		case RestrictionType.Station:
			flag = this.CountStations(restrictionDefinitionMatchingType, showTipsOnFailure);
			break;
		default:
			global::Metro.Debug.Log("Attempting to count unkown restriction {1}!", new object[] { typeToCount.ToString() });
			global::Metro.Debug.Assert(false);
			break;
		}
		return flag;
	}

	// Token: 0x06001293 RID: 4755 RVA: 0x0006D8E4 File Offset: 0x0006BAE4
	private bool CountCarriages(AchievementRestrictionDefinition restrictionToTestAgainst = null, int extraCarriageTrainId = -1, bool showTipsOnFailure = true, Vector2? messagePositionOverrideParam = null)
	{
		if (this.IsPaused && restrictionToTestAgainst == null)
		{
			return true;
		}
		bool flag = false;
		bool flag2 = restrictionToTestAgainst != null && restrictionToTestAgainst.Type == RestrictionType.Carriage;
		bool flag3 = flag2 && restrictionToTestAgainst.Scope == RestrictionScope.Line;
		int num = 0;
		for (int i = 0; i < this.City.LineCount; i++)
		{
			Line line = this.City.GetLine(i);
			if (!line.IsMothballed)
			{
				int num2 = 0;
				for (int j = 0; j < line.TrainCount; j++)
				{
					Train train = line.GetTrain(j);
					int num3 = 0;
					int num4 = ((extraCarriageTrainId == train.Id) ? 1 : 0);
					for (int k = 0; k < train.RailcarCount; k++)
					{
						Railcar railcar = train.GetRailcar(k);
						if (railcar.State != RailcarState.MOTHBALLED)
						{
							num3++;
							if (flag2)
							{
								if (flag3)
								{
									if (num3 + num4 - 1 + num2 > restrictionToTestAgainst.Maximum)
									{
										if (showTipsOnFailure)
										{
											Vector2 vector = messagePositionOverrideParam ?? railcar.GetPosition();
											this.HandleAchievementModeTip(vector, StringId.ACHIEVEMENT_FAIL_MAX_CARRIAGE_PER_LINE, true, null, null, global::Constants.ACHIEVEMENT_MODE_TIP_DURATION);
										}
										flag = true;
									}
								}
								else if (num3 + num4 - 1 + num > restrictionToTestAgainst.Maximum)
								{
									if (showTipsOnFailure)
									{
										Vector2 vector2 = messagePositionOverrideParam ?? railcar.GetPosition();
										this.HandleAchievementModeTip(vector2, StringId.ACHIEVEMENT_FAIL_MAX_CARRIAGE_GLOBAL, true, null, null, global::Constants.ACHIEVEMENT_MODE_TIP_DURATION);
									}
									flag = true;
								}
							}
						}
					}
					num3--;
					num += num3;
					num2 += num3;
					this.RecordRestrictedAsset(RestrictionType.Carriage, RestrictionScope.Train, num3);
				}
				this.RecordRestrictedAsset(RestrictionType.Carriage, RestrictionScope.Line, num2);
			}
		}
		this.RecordRestrictedAsset(RestrictionType.Carriage, RestrictionScope.Global, num);
		return !flag;
	}

	// Token: 0x06001294 RID: 4756 RVA: 0x0006DAAC File Offset: 0x0006BCAC
	private bool CountCrossings(AchievementRestrictionDefinition restrictionToTestAgainst = null, bool showTipsOnFailure = true)
	{
		if (this.IsPaused && restrictionToTestAgainst == null)
		{
			return true;
		}
		bool flag = false;
		bool flag2 = restrictionToTestAgainst != null && restrictionToTestAgainst.Type == RestrictionType.Crossing;
		bool flag3 = flag2 && restrictionToTestAgainst.Scope == RestrictionScope.Line;
		int num = 0;
		for (int i = 0; i < this.City.LineCount; i++)
		{
			Line line = this.City.GetLine(i);
			if (!line.IsMothballed)
			{
				Vector2? vector = null;
				int assetCount = line.GetAssetCount(AssetType.Crossing, num, out vector, restrictionToTestAgainst);
				if (flag2 && vector != null)
				{
					if (flag3)
					{
						if (showTipsOnFailure)
						{
							this.HandleAchievementModeTip(vector.Value, StringId.ACHIEVEMENT_FAIL_MAX_CROSSING_PER_LINE, true, null, null, -1f);
						}
						flag = true;
					}
					else
					{
						if (showTipsOnFailure)
						{
							this.HandleAchievementModeTip(vector.Value, StringId.ACHIEVEMENT_FAIL_MAX_CROSSING_GLOBAL, true, null, null, -1f);
						}
						flag = true;
					}
				}
				num += assetCount;
				this.RecordRestrictedAsset(RestrictionType.Crossing, RestrictionScope.Line, assetCount);
			}
		}
		this.RecordRestrictedAsset(RestrictionType.Crossing, RestrictionScope.Global, num);
		return !flag;
	}

	// Token: 0x06001295 RID: 4757 RVA: 0x0006DBA4 File Offset: 0x0006BDA4
	private bool CountLines(AchievementRestrictionDefinition restrictionToTestAgainst = null, bool showTipsOnFailure = true)
	{
		if (this.IsPaused && restrictionToTestAgainst == null)
		{
			return true;
		}
		bool flag = false;
		bool flag2 = restrictionToTestAgainst != null && restrictionToTestAgainst.Type == RestrictionType.Line;
		bool flag3 = flag2 && restrictionToTestAgainst.Scope == RestrictionScope.Square;
		bool flag4 = flag2 && restrictionToTestAgainst.Scope == RestrictionScope.Crossing;
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		for (int i = 0; i < this.city.LineCount; i++)
		{
			Line line = this.City.GetLine(i);
			if (!line.IsMothballed)
			{
				num++;
				if (flag2 && restrictionToTestAgainst.Scope == RestrictionScope.Global && num > restrictionToTestAgainst.Maximum)
				{
					if (showTipsOnFailure)
					{
						AssetToolbarButton button = this.HudScreen.AssetPanel.GetButton(this.City.GetLine(this.City.LineCount - 1).Index);
						this.HandleAchievementModeTip(button.NewAssetPosition, StringId.ACHIEVEMENT_FAIL_MAX_LINE_GLOBAL, false, button, null, -1f);
					}
					flag = true;
				}
				bool flag5 = false;
				bool flag6 = false;
				for (int j = 0; j < line.Count; j++)
				{
					Link link = line[j];
					if (link.State == LinkState.ACTIVE)
					{
						bool flag7 = link.GetStop(0).Station.Type == StationType.SQUARE;
						if (flag7 || link.GetStop(1).Station.Type == StationType.SQUARE)
						{
							flag5 = true;
							if (flag3 && num2 + 1 > restrictionToTestAgainst.Maximum)
							{
								if (showTipsOnFailure)
								{
									Station station = link.GetStop(flag7 ? 0 : 1).Station;
									this.HandleAchievementModeTip(station.Position, StringId.ACHIEVEMENT_FAIL_MAX_LINE_SQUARE, true, null, station, -1f);
								}
								flag = true;
							}
						}
						if (link.HasCrossing)
						{
							flag6 = true;
							if (flag4 && num3 + 1 > restrictionToTestAgainst.Maximum)
							{
								if (showTipsOnFailure)
								{
									Vector2 vector;
									link.GetCrossingPosition(out vector);
									this.HandleAchievementModeTip(vector, StringId.ACHIEVEMENT_FAIL_MAX_LINE_CROSSING, true, null, null, -1f);
								}
								flag = true;
							}
						}
					}
				}
				if (flag5)
				{
					num2++;
				}
				if (flag6)
				{
					num3++;
				}
			}
		}
		this.RecordRestrictedAsset(RestrictionType.Line, RestrictionScope.Global, num);
		this.RecordRestrictedAsset(RestrictionType.Line, RestrictionScope.Square, num2);
		this.RecordRestrictedAsset(RestrictionType.Line, RestrictionScope.Crossing, num3);
		return !flag;
	}

	// Token: 0x06001296 RID: 4758 RVA: 0x0006DDC8 File Offset: 0x0006BFC8
	private bool CountLocomotives(AchievementRestrictionDefinition restrictionToTestAgainst = null, int extraLocomotiveLineId = -1, bool showTipsOnFailure = true, Vector2? messagePositionOverrideParam = null)
	{
		if (this.IsPaused && restrictionToTestAgainst == null)
		{
			return true;
		}
		bool flag = false;
		bool flag2 = restrictionToTestAgainst != null && restrictionToTestAgainst.Type == RestrictionType.Locomotive;
		bool flag3 = flag2 && restrictionToTestAgainst.Scope == RestrictionScope.Line;
		int num = 0;
		for (int i = 0; i < this.City.LineCount; i++)
		{
			Line line = this.City.GetLine(i);
			if (!line.IsMothballed)
			{
				if (flag2)
				{
					int num2 = restrictionToTestAgainst.Maximum;
					if (extraLocomotiveLineId == line.Index)
					{
						num2--;
					}
					if (!flag3)
					{
						num2 -= num;
					}
					if (flag2 && line.ActiveTrainCount > num2)
					{
						Locomotive locomotive = line.GetTrain(num2).Locomotive;
						if (flag3)
						{
							if (showTipsOnFailure)
							{
								Vector2 vector = messagePositionOverrideParam ?? locomotive.GetPosition();
								this.HandleAchievementModeTip(vector, StringId.ACHIEVEMENT_FAIL_MAX_LOCOS_PER_LINE, true, null, null, global::Constants.ACHIEVEMENT_MODE_TIP_DURATION);
							}
							flag = true;
						}
						else
						{
							if (showTipsOnFailure)
							{
								Vector2 vector2 = messagePositionOverrideParam ?? locomotive.GetPosition();
								this.HandleAchievementModeTip(vector2, StringId.ACHIEVEMENT_FAIL_MAX_LOCOS_GLOBAL, true, null, null, global::Constants.ACHIEVEMENT_MODE_TIP_DURATION);
							}
							flag = true;
						}
					}
				}
				num += line.ActiveTrainCount;
				this.RecordRestrictedAsset(RestrictionType.Locomotive, RestrictionScope.Line, line.ActiveTrainCount);
			}
		}
		this.RecordRestrictedAsset(RestrictionType.Locomotive, RestrictionScope.Global, num);
		return !flag;
	}

	// Token: 0x06001297 RID: 4759 RVA: 0x0006DF2C File Offset: 0x0006C12C
	private bool CountLoops(AchievementRestrictionDefinition restrictionToTestAgainst = null, bool showTipsOnFailure = true)
	{
		if (this.IsPaused && restrictionToTestAgainst == null)
		{
			return true;
		}
		bool flag = false;
		bool flag2 = restrictionToTestAgainst != null && restrictionToTestAgainst.Type == RestrictionType.Loop;
		bool flag3 = flag2 && restrictionToTestAgainst.Scope == RestrictionScope.Line;
		int num = 0;
		for (int i = 0; i < this.city.LineCount; i++)
		{
			Line line = this.City.GetLine(i);
			if (!line.IsMothballed)
			{
				int num2 = (line.IsLooping ? 1 : 0);
				num += num2;
				if (flag2)
				{
					if (flag3)
					{
						if (num2 < restrictionToTestAgainst.Minimum)
						{
							if (showTipsOnFailure)
							{
								this.HandleAchievementModeTip(line.GetTerminator(0).HandleCentre, StringId.ACHIEVEMENT_FAIL_MIN_LOOPS_PER_LINE, true, null, null, -1f);
							}
							flag = true;
						}
					}
					else if (num > restrictionToTestAgainst.Maximum)
					{
						if (showTipsOnFailure)
						{
							this.HandleAchievementModeTip(line.GetTerminator(0).HandleCentre, StringId.ACHIEVEMENT_FAIL_MAX_LOOPS_GLOBAL, true, null, null, -1f);
						}
						flag = true;
					}
				}
				this.RecordRestrictedAsset(RestrictionType.Loop, RestrictionScope.Line, num2);
			}
		}
		this.RecordRestrictedAsset(RestrictionType.Loop, RestrictionScope.Global, num);
		return !flag;
	}

	// Token: 0x06001298 RID: 4760 RVA: 0x0006E038 File Offset: 0x0006C238
	private bool CountStations(AchievementRestrictionDefinition restrictionToTestAgainst = null, bool showTipsOnFailure = true)
	{
		if (this.IsPaused && restrictionToTestAgainst == null)
		{
			return true;
		}
		bool flag = false;
		bool flag2 = restrictionToTestAgainst != null && restrictionToTestAgainst.Type == RestrictionType.Station;
		bool flag3 = flag2 && restrictionToTestAgainst.Scope == RestrictionScope.Line;
		for (int i = 0; i < this.city.LineCount; i++)
		{
			Line line = this.City.GetLine(i);
			int num = line.LiveLinkCount;
			if (!line.IsMothballed && num != 0)
			{
				if (!line.IsLooping)
				{
					num++;
				}
				if (flag2 && flag3 && num > restrictionToTestAgainst.Maximum)
				{
					if (showTipsOnFailure)
					{
						AssetToolbarButton button = this.HudScreen.AssetPanel.GetButton(line.Index);
						this.HandleAchievementModeTip(button.NewAssetPosition, StringId.ACHIEVEMENT_FAIL_MAX_STATIONS_PER_LINE, false, button, null, -1f);
					}
					flag = true;
				}
				this.RecordRestrictedAsset(RestrictionType.Station, RestrictionScope.Line, num);
			}
		}
		return !flag;
	}

	// Token: 0x06001299 RID: 4761 RVA: 0x0006E11C File Offset: 0x0006C31C
	private bool CountHubs(AchievementRestrictionDefinition restrictionToTestAgainst = null, bool showTipsOnFailure = true)
	{
		if (this.IsPaused && restrictionToTestAgainst == null)
		{
			return true;
		}
		bool flag = false;
		bool flag2 = restrictionToTestAgainst != null && restrictionToTestAgainst.Type == RestrictionType.Hub;
		int num = 0;
		Station station = null;
		int num2 = 0;
		for (int i = 0; i < this.city.StationCount; i++)
		{
			Station station2 = this.city.GetStation(i);
			bool flag3 = true;
			int num3 = 0;
			for (int j = 0; j < this.city.LineCount; j++)
			{
				Line line = this.City.GetLine(j);
				int liveLinkCount = line.LiveLinkCount;
				if (!line.IsMothballed && liveLinkCount != 0)
				{
					if (!station2.IsConnectedToLine(line))
					{
						flag3 = false;
						if (!flag2)
						{
							break;
						}
					}
					else if (flag2)
					{
						num3++;
					}
				}
			}
			if (flag3)
			{
				num++;
			}
			else if (num == 0 && num2 < num3)
			{
				num2 = num3;
				station = station2;
			}
		}
		if (flag2 && num < restrictionToTestAgainst.Minimum && station != null)
		{
			if (showTipsOnFailure)
			{
				this.HandleAchievementModeTip(station.Position, StringId.ACHIEVEMENT_FAIL_MIN_HUBS_GLOBAL, true, null, station, -1f);
			}
			flag = true;
		}
		this.RecordRestrictedAsset(RestrictionType.Hub, RestrictionScope.Global, num);
		return !flag;
	}

	// Token: 0x0600129A RID: 4762 RVA: 0x0006E234 File Offset: 0x0006C434
	private void RecordRestrictedAsset(RestrictionType type, RestrictionScope scope, int value)
	{
		if (!this.IsPaused)
		{
			if (value < this.restrictedAssetMinimum[(int)type][(int)scope])
			{
				this.restrictedAssetMinimum[(int)type][(int)scope] = value;
				global::Metro.Debug.Log("New minimum {0} / {1}: {2}.", new object[] { type, scope, value });
			}
			if (value > this.restrictedAssetMaximum[(int)type][(int)scope])
			{
				this.restrictedAssetMaximum[(int)type][(int)scope] = value;
				global::Metro.Debug.Log("New maximum {0} / {1}: {2}.", new object[] { type, scope, value });
			}
		}
	}

	// Token: 0x0600129B RID: 4763 RVA: 0x0006E2D4 File Offset: 0x0006C4D4
	public void IncreaseScore()
	{
		if (!this.IsOver)
		{
			if (this.Score == 0)
			{
				if (this.IsScoreRolling && this.mode == GameMode.ZEN)
				{
					this.TipSystem.ShowEfficiencyTips();
				}
				else if (this.mode == GameMode.SANDBOX)
				{
					this.TipSystem.ShowSandboxTips();
				}
				else if (this.IsDailyChallenge)
				{
					if (this.dailyChallengeLeaderboard != null && !this.dailyChallengeLeaderboard.HasLocalScore())
					{
						this.TipSystem.ShowDailyChallengeTips();
					}
					else
					{
						this.TipSystem.ShowDailyChallengeScoreTip();
					}
				}
				else if (this.activeAchievementModeDefinition != null)
				{
					this.TipSystem.ShowAchievementModeTips();
				}
			}
			this.scoreController.IncreaseScore();
			if (!this.IsScoreRolling)
			{
				this.HudScreen.Score = this.Score;
				AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateEvent(AudioSystem.Instance.DspTime, AudioEventType.ScoreMilestone, this.City.Clock, 0.5f, 1f, null, -1f));
				if (this.AreAwardsBasedOnMilestones && this.Score >= global::Constants.ZenMilestone(this.nextMilestone))
				{
					this.ReachMilestone();
				}
			}
			this.CheckAchievements(AchievementType.Score);
		}
	}

	// Token: 0x0600129C RID: 4764 RVA: 0x0006E3F8 File Offset: 0x0006C5F8
	private void CheckAchievements(AchievementType type)
	{
		AchievementFailureDetails achievementFailureDetails;
		this.CheckAchievementsAndGetFailureReason(type, null, out achievementFailureDetails, true);
	}

	// Token: 0x0600129D RID: 4765 RVA: 0x0006E411 File Offset: 0x0006C611
	public bool CurrentAchievementPassesIfAssetAdded(AssetType assetBeingAdded, int parentId, Vector2 dropPosition)
	{
		return this.AchievementPassesIfAssetAdded(this.activeAchievementModeDefinition, assetBeingAdded, parentId, dropPosition);
	}

	// Token: 0x0600129E RID: 4766 RVA: 0x0006E424 File Offset: 0x0006C624
	public bool CurrentAchievementPassesIfCarriagesAddedToLine(Line line, int numberOfCarriages, Vector2 dropPosition)
	{
		if (this.IsPaused && this.activeAchievementModeDefinition == null)
		{
			return true;
		}
		AchievementRestrictionDefinition restrictionDefinitionMatchingType = this.GetRestrictionDefinitionMatchingType(RestrictionType.Carriage, this.activeAchievementModeDefinition);
		if (restrictionDefinitionMatchingType != null && line.CarriageCount + numberOfCarriages > restrictionDefinitionMatchingType.Maximum)
		{
			this.HandleAchievementModeTip(dropPosition, StringId.ACHIEVEMENT_FAIL_MAX_CARRIAGE_PER_LINE, true, null, null, global::Constants.ACHIEVEMENT_MODE_TIP_DURATION);
			return false;
		}
		return true;
	}

	// Token: 0x0600129F RID: 4767 RVA: 0x0006E47C File Offset: 0x0006C67C
	public bool AchievementPassesIfAssetAdded(AchievementDefinition achievementToCheck, AssetType assetBeingAdded, int parentId, Vector2 dropPosition)
	{
		bool flag = true;
		if (assetBeingAdded == AssetType.Carriage)
		{
			if (!this.CountCarriages(this.GetRestrictionDefinitionMatchingType(RestrictionType.Carriage, achievementToCheck), parentId, true, new Vector2?(dropPosition)))
			{
				flag = false;
			}
		}
		else if (assetBeingAdded == AssetType.Locomotive && !this.CountLocomotives(this.GetRestrictionDefinitionMatchingType(RestrictionType.Locomotive, achievementToCheck), parentId, true, new Vector2?(dropPosition)))
		{
			flag = false;
		}
		this.CountRestriction(RestrictionType.Carriage, null, true);
		this.CountRestriction(RestrictionType.Locomotive, null, true);
		return flag;
	}

	// Token: 0x060012A0 RID: 4768 RVA: 0x0006E4E0 File Offset: 0x0006C6E0
	public bool CheckIfAchievementCanBeCompleted(AchievementDefinition achievementToCheck)
	{
		if (achievementToCheck.RestrictionCount != 0)
		{
			AchievementFailureDetails achievementFailureDetails;
			this.CheckAchievementsAndGetFailureReason(achievementToCheck.Type, achievementToCheck, out achievementFailureDetails, false);
			if (achievementFailureDetails.failureReason == AchievementFailureReason.Restriction)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x060012A1 RID: 4769 RVA: 0x0006E514 File Offset: 0x0006C714
	public bool CheckIfAchievementWasCompletedThisGame(AchievementDefinition achievementToCheck)
	{
		AchievementFailureDetails achievementFailureDetails;
		return (this.achievementsAccomplishedThisGame.ContainsKey(achievementToCheck) && this.achievementsAccomplishedThisGame[achievementToCheck]) || this.CheckAchievementsAndGetFailureReason(achievementToCheck.Type, achievementToCheck, out achievementFailureDetails, false);
	}

	// Token: 0x060012A2 RID: 4770 RVA: 0x0006E554 File Offset: 0x0006C754
	private bool CheckAchievementsAndGetFailureReason(AchievementType type, AchievementDefinition achievementToCheck, out AchievementFailureDetails failureDetails, bool recordFailure)
	{
		failureDetails = null;
		if (achievementToCheck != null)
		{
			failureDetails = new AchievementFailureDetails();
			failureDetails.failureReason = AchievementFailureReason.Unknown;
		}
		if (this.mode == GameMode.ZEN || this.mode == GameMode.SANDBOX)
		{
			if (failureDetails != null)
			{
				failureDetails.failureReason = AchievementFailureReason.Mode;
			}
			return false;
		}
		bool flag = false;
		bool flag2 = false;
		for (int i = 0; i < AchievementDatabase.Instance.Count; i++)
		{
			AchievementDefinition achievementDefinition = AchievementDatabase.Instance[i];
			bool flag3 = Profile.Instance.IsAchievementCompleted(achievementDefinition.Id, false);
			if (achievementDefinition.Type != type)
			{
				if (achievementDefinition == achievementToCheck && failureDetails != null)
				{
					global::Metro.Debug.Log("The requested achievement will not match because the type is wrong.  Achievement type is {0} and we are only checking {1}.", new object[] { achievementDefinition.Type, type });
					global::Metro.Debug.Assert(false);
				}
			}
			else if (achievementDefinition.CityId != this.City.Definition.Id && achievementDefinition.CityId != this.City.Definition.BaseCityId)
			{
				if (achievementDefinition == achievementToCheck && failureDetails != null)
				{
					failureDetails.failureReason = AchievementFailureReason.Mode;
				}
			}
			else
			{
				bool flag4 = false;
				if (type == AchievementType.Score)
				{
					if (this.Score < achievementDefinition.Score)
					{
						if (achievementDefinition != achievementToCheck || failureDetails == null)
						{
							goto IL_02FF;
						}
						failureDetails.failureReason = AchievementFailureReason.Score;
						flag4 = true;
					}
				}
				else if (type == AchievementType.Day && this.city.Clock.Day < achievementDefinition.Day)
				{
					if (achievementDefinition != achievementToCheck || failureDetails == null)
					{
						goto IL_02FF;
					}
					failureDetails.failureReason = AchievementFailureReason.Day;
					flag4 = true;
				}
				if (!flag3 && !achievementDefinition.HasLoggedFailure)
				{
					global::Metro.Debug.Log("Met goal for achievement {0}, checking restrictions ...", new object[] { achievementDefinition.Id });
				}
				bool flag5 = true;
				for (int j = 0; j < achievementDefinition.RestrictionCount; j++)
				{
					AchievementRestrictionDefinition restriction = achievementDefinition.GetRestriction(j);
					int num = this.restrictedAssetMinimum[(int)restriction.Type][(int)restriction.Scope];
					int num2 = this.restrictedAssetMaximum[(int)restriction.Type][(int)restriction.Scope];
					if (!restriction.IsMet(num, num2))
					{
						if (!flag3 && !achievementDefinition.HasLoggedFailure)
						{
							global::Metro.Debug.Log(" ... failed for {0} / {1}, needed {2} >= {3}, {4} <= {5}.", new object[] { restriction.Type, restriction.Scope, num, restriction.Minimum, num2, restriction.Maximum });
						}
						flag5 = false;
						if (achievementDefinition == achievementToCheck && failureDetails != null)
						{
							failureDetails.failureReason = AchievementFailureReason.Restriction;
							failureDetails.specificRestriction = restriction;
							break;
						}
					}
				}
				if (!flag5)
				{
					if (achievementDefinition != achievementToCheck || recordFailure)
					{
						achievementDefinition.HasLoggedFailure = true;
					}
				}
				else if (!flag4)
				{
					if (!flag3)
					{
						global::Metro.Debug.Log(" ... succeeded! Awarding achievement.");
					}
					if (achievementDefinition == this.ActiveAchievementModeDefinition && (!this.achievementsAccomplishedThisGame.ContainsKey(achievementDefinition) || !this.achievementsAccomplishedThisGame[achievementDefinition]))
					{
						this.achievementsAccomplishedThisGame[achievementDefinition] = true;
						this.Screen = GameScreen.CompletedChallenge;
						this.AchievementHelper.CompletedAchievement();
					}
					Profile.Instance.CompleteAchievement(achievementDefinition.Id, true, false);
					flag = true;
					if (achievementDefinition == achievementToCheck)
					{
						flag2 = true;
					}
				}
			}
			IL_02FF:;
		}
		if (achievementToCheck != null)
		{
			return flag2;
		}
		return flag;
	}

	// Token: 0x1700053E RID: 1342
	// (get) Token: 0x060012A3 RID: 4771 RVA: 0x0006E87A File Offset: 0x0006CA7A
	public TimelapseGif Movie
	{
		get
		{
			return this.movie;
		}
	}

	// Token: 0x060012A4 RID: 4772 RVA: 0x0006E884 File Offset: 0x0006CA84
	private void ReachMilestone()
	{
		this.nextMilestone++;
		if (this.City.Definition.IsUgc && this.City.Definition.CustomUpgradeDefinitions != null)
		{
			this.pendingAssetCount += Mathf.Max(1, this.City.Definition.CustomUpgradeDefinitions.Count - 1);
			return;
		}
		this.pendingAssetCount++;
	}

	// Token: 0x060012A5 RID: 4773 RVA: 0x0006E8FC File Offset: 0x0006CAFC
	public void HandleLocaleChanged(Locale newLocale)
	{
		this.HudScreen.HandleLocaleChanged(newLocale);
		for (int i = 0; i < this.screens.Length; i++)
		{
			global::UI.Screen screen = this.screens[i];
			if (screen != null)
			{
				screen.HandleLocaleChanged(newLocale);
			}
		}
	}

	// Token: 0x060012A6 RID: 4774 RVA: 0x0006E93B File Offset: 0x0006CB3B
	public void HandleStationOverflowStart(Station station)
	{
		if (!this.IsOver && this.spawnController != null)
		{
			this.spawnController.HandleStationOverflow(station);
		}
	}

	// Token: 0x060012A7 RID: 4775 RVA: 0x0006E959 File Offset: 0x0006CB59
	public void HandleStationOverflowEnd(Station station)
	{
		if (this.IsScreenChangeScheduled)
		{
			return;
		}
		bool flag = this.IsOver;
	}

	// Token: 0x1700053F RID: 1343
	// (get) Token: 0x060012A8 RID: 4776 RVA: 0x0006E96B File Offset: 0x0006CB6B
	// (set) Token: 0x060012A9 RID: 4777 RVA: 0x0006E973 File Offset: 0x0006CB73
	public int PendingAssetCount
	{
		get
		{
			return this.pendingAssetCount;
		}
		set
		{
			this.pendingAssetCount = value;
		}
	}

	// Token: 0x17000540 RID: 1344
	// (get) Token: 0x060012AA RID: 4778 RVA: 0x0006E97C File Offset: 0x0006CB7C
	public int PendingLocomotiveCount
	{
		get
		{
			if (this.AreAwardsBasedOnMilestones)
			{
				int num = 0;
				for (int i = 0; i < 10; i++)
				{
					AssetType assetType = (AssetType)i;
					if (Asset.IsLocomotive(assetType))
					{
						num += this.assetDatabase.GetChosenAssets(assetType);
					}
				}
				return this.nextMilestone - num;
			}
			if (this.city.Definition.IsUgc)
			{
				return Mathf.Max(1, this.PendingAssetCount);
			}
			return this.PendingAssetCount;
		}
	}

	// Token: 0x17000541 RID: 1345
	// (get) Token: 0x060012AB RID: 4779 RVA: 0x0006E9E7 File Offset: 0x0006CBE7
	// (set) Token: 0x060012AC RID: 4780 RVA: 0x0006E9EF File Offset: 0x0006CBEF
	public List<AssetType> ForcedAssets
	{
		get
		{
			return this.forcedUpgrades;
		}
		set
		{
			this.forcedUpgrades = value;
		}
	}

	// Token: 0x17000542 RID: 1346
	// (get) Token: 0x060012AD RID: 4781 RVA: 0x0006E9F8 File Offset: 0x0006CBF8
	// (set) Token: 0x060012AE RID: 4782 RVA: 0x0006EA00 File Offset: 0x0006CC00
	public bool IsOver
	{
		get
		{
			return this.isOver;
		}
		set
		{
			if (this.isOver == value)
			{
				return;
			}
			this.isOver = value;
			if (this.isOver && this.EditModeGrid != null)
			{
				this.EditModeGrid.Release();
				this.EditModeGrid = null;
			}
			if (this.isOver)
			{
				this.SubmitScore();
				return;
			}
			this.overcrowdedStation = null;
		}
	}

	// Token: 0x060012AF RID: 4783 RVA: 0x0006EA58 File Offset: 0x0006CC58
	public void OnExitToMenu()
	{
		if (Main.AreGamesArchivedOnExit && this.CanArchive)
		{
			Profile.Instance.LocalSavedGame = this.CreateArchive(GameArchiveMotive.PlayerQuit);
		}
		this.IsOver = true;
		this.HudScreen.Hide(false);
		Main.Instance.StartMenu(this);
		Platform.Instance.StopPlaytimeTracking();
		ReplayKit.stopRecording(false);
	}

	// Token: 0x060012B0 RID: 4784 RVA: 0x0006EAB4 File Offset: 0x0006CCB4
	public void HandleLineOpened(Line line)
	{
		this.hudScreen.AssetPanel.SetLineOpen(line.Index, true);
	}

	// Token: 0x060012B1 RID: 4785 RVA: 0x0006EACD File Offset: 0x0006CCCD
	public void HandleLineClosed(Line line)
	{
		this.hudScreen.AssetPanel.SetLineOpen(line.Index, false);
	}

	// Token: 0x060012B2 RID: 4786 RVA: 0x0006EACD File Offset: 0x0006CCCD
	public void HandleLineMothballed(Line line)
	{
		this.hudScreen.AssetPanel.SetLineOpen(line.Index, false);
	}

	// Token: 0x060012B3 RID: 4787 RVA: 0x0006EAE6 File Offset: 0x0006CCE6
	public void HandleAssetApplied(bool isNewAsset)
	{
		this.tipSystem.HandleAssetApplied(isNewAsset);
	}

	// Token: 0x060012B4 RID: 4788 RVA: 0x0006EAF4 File Offset: 0x0006CCF4
	public void HandleLinkErrorAdded(LinkError error)
	{
		this.tipSystem.HandleLinkErrorAdded(error);
	}

	// Token: 0x060012B5 RID: 4789 RVA: 0x0006EB02 File Offset: 0x0006CD02
	public void HandleApplicationPaused()
	{
		this.unpauseOnApplicationResumed = !this.IsPaused;
		this.IsPaused = true;
	}

	// Token: 0x060012B6 RID: 4790 RVA: 0x0006EB1A File Offset: 0x0006CD1A
	public void HandleApplicationResumed()
	{
		if (this.unpauseOnApplicationResumed)
		{
			this.IsPaused = false;
		}
	}

	// Token: 0x17000543 RID: 1347
	// (get) Token: 0x060012B7 RID: 4791 RVA: 0x0006EB2B File Offset: 0x0006CD2B
	public int Week
	{
		get
		{
			return this.week;
		}
	}

	// Token: 0x060012B8 RID: 4792 RVA: 0x0006EB34 File Offset: 0x0006CD34
	public void StartWeek()
	{
		this.pendingAssetCount = 0;
		for (int i = 0; i < this.city.StationCount; i++)
		{
			this.city.GetStation(i).ExtendExpiryTime(5f);
		}
	}

	// Token: 0x17000544 RID: 1348
	// (get) Token: 0x060012B9 RID: 4793 RVA: 0x0006EB74 File Offset: 0x0006CD74
	public HudScreen HudScreen
	{
		get
		{
			return this.hudScreen;
		}
	}

	// Token: 0x17000545 RID: 1349
	// (get) Token: 0x060012BA RID: 4794 RVA: 0x0006EB7C File Offset: 0x0006CD7C
	// (set) Token: 0x060012BB RID: 4795 RVA: 0x0006EB84 File Offset: 0x0006CD84
	public GameScreen Screen
	{
		get
		{
			return this.currentScreen;
		}
		set
		{
			if (this.currentScreen == value)
			{
				return;
			}
			global::UI.Screen screen = null;
			if (this.currentScreen != GameScreen.None)
			{
				screen = this.screens[(int)this.currentScreen];
			}
			global::UI.Screen screen2 = null;
			if (value != GameScreen.None)
			{
				screen2 = this.screens[(int)value];
				this.AchievementHelper.HideMessage(0.15f, false);
			}
			if (screen != null)
			{
				this.screens[(int)this.currentScreen].HandleTransitionOut(screen2);
			}
			if (screen2 != null)
			{
				screen2.HandleTransitionIn(screen);
			}
			this.currentScreen = value;
			if (this.hudScreen != null)
			{
				this.hudScreen.HandleScreenTransition(screen, screen2);
				if (screen2 == null && screen == this.screens[9])
				{
					this.HasBreachedTrackedAchievementRestriction(null, true);
				}
			}
		}
	}

	// Token: 0x17000546 RID: 1350
	// (get) Token: 0x060012BC RID: 4796 RVA: 0x0006EC28 File Offset: 0x0006CE28
	public bool IsScreenChangeScheduled
	{
		get
		{
			return this.scheduledScreen != GameScreen.None;
		}
	}

	// Token: 0x060012BD RID: 4797 RVA: 0x0006EC38 File Offset: 0x0006CE38
	public void HandleThemeChanged()
	{
		if (this.CanChangeBackground)
		{
			Go.killAllTweensWithTarget(Futile.instance.camera);
			Go.to(Futile.instance.camera, global::Constants.THEME_TWEEN_DURATION, new GoTweenConfig().colorProp("backgroundColor", this.City.Theme.BackgroundColor, false).setEaseType(global::Constants.THEME_TWEEN_EASE_TYPE));
		}
		for (int i = 0; i < this.city.CityLayer.BackgroundLayer.GetChildCount(); i++)
		{
			FNode childAt = this.city.CityLayer.BackgroundLayer.GetChildAt(i);
			Go.killAllTweensWithTarget(childAt);
			Go.to(childAt, global::Constants.THEME_TWEEN_DURATION, new GoTweenConfig().color32Prop("color", this.City.Theme.BackgroundColor, false).setEaseType(global::Constants.THEME_TWEEN_EASE_TYPE));
		}
		this.city.HandleThemeChanged();
		this.movie.HandleThemeChanged();
		for (int j = 0; j < this.screens.Length; j++)
		{
			global::UI.Screen screen = this.screens[j];
			if (screen != null)
			{
				screen.HandleThemeChanged(this.City.Theme);
			}
		}
		this.hudScreen.HandleThemeChanged(this.City.Theme);
		this.tipSystem.HandleThemeChanged(this.City.Theme);
		if (this.EditModeGrid != null)
		{
			this.EditModeGrid.HandleThemeChanged(this.City.Theme, true);
		}
	}

	// Token: 0x060012BE RID: 4798 RVA: 0x0006EDAC File Offset: 0x0006CFAC
	public void HandleProfileChanged()
	{
		for (int i = 0; i < this.screens.Length; i++)
		{
			global::UI.Screen screen = this.screens[i];
			if (screen != null)
			{
				screen.HandleProfileChanged();
			}
		}
	}

	// Token: 0x060012BF RID: 4799 RVA: 0x0006EDE0 File Offset: 0x0006CFE0
	public void HandleMultiTouch(FTouch[] multiTouches)
	{
		if (this.IsOver || this.IsLocked || !this.AreShortcutsEnabled)
		{
			this.EndGesture();
			this.isZooming = false;
			return;
		}
		int num = -1;
		int num2 = -1;
		for (int i = 0; i < multiTouches.Length; i++)
		{
			if (multiTouches[i].fingerId == 0)
			{
				num = i;
			}
			else if (multiTouches[i].fingerId == 1)
			{
				num2 = i;
			}
		}
		bool flag = num != -1 && num2 != -1;
		if (this.isZooming)
		{
			int num3 = -1;
			Vector2 vector = Vector2.zero;
			bool flag2 = true;
			for (int j = 0; j < multiTouches.Length; j++)
			{
				if (multiTouches[j].phase != TouchPhase.Ended && multiTouches[j].phase != TouchPhase.Canceled)
				{
					num3 = multiTouches[j].fingerId;
					vector = multiTouches[j].position;
					flag2 = false;
					break;
				}
			}
			if (flag2)
			{
				this.EndGesture();
				this.isZooming = false;
				return;
			}
			if (!flag)
			{
				this.isZooming = false;
				if (!this.touches.Contains(num3))
				{
					this.touches.Add(num3);
				}
				this.BeginPanGesture(vector);
				return;
			}
		}
		if (flag)
		{
			if (!this.isZooming && multiTouches.Length >= 2)
			{
				this.HandleTouchCanceled();
				this.touches.Clear();
				this.BeginGesture((multiTouches[num].position + multiTouches[num2].position) * 0.5f);
				this.shouldReturnZoom = false;
				this.isZooming = true;
				this.isPanning = false;
				this.pinchZoomScreenDistance = (multiTouches[num2].position - multiTouches[num].position).magnitude;
				this.rawZoomAtStartOfPinchZoom = this.zoom.RawValue;
				return;
			}
			if (this.isZooming)
			{
				if (multiTouches[num].phase != TouchPhase.Moved && multiTouches[num2].phase != TouchPhase.Moved)
				{
					return;
				}
				float magnitude = (multiTouches[num].position - multiTouches[num2].position).magnitude;
				float num4 = this.rawZoomAtStartOfPinchZoom * magnitude / this.pinchZoomScreenDistance;
				this.zoom.RawValue = num4;
				this.UpdateGesture((multiTouches[num].position + multiTouches[num2].position) * 0.5f);
			}
		}
	}

	// Token: 0x060012C0 RID: 4800 RVA: 0x0006F014 File Offset: 0x0006D214
	public bool HandleSmartTouchBegan(int slotIndex, FTouch touch)
	{
		this.isCurrentTouchPen = touch.source == FTouchSource.Pen;
		if (this.isZooming)
		{
			return true;
		}
		if (this.touches.Contains(touch.fingerId))
		{
			return true;
		}
		this.touches.Add(touch.fingerId);
		if (this.touches.Count > 1)
		{
			this.HandleTouchCanceled();
		}
		return this.IsOver || this.IsLocked || this.hudScreen.HandleSingleTouchBegan(touch) || this.HandleTouchBegan(touch.position);
	}

	// Token: 0x060012C1 RID: 4801 RVA: 0x0006F0A4 File Offset: 0x0006D2A4
	public void HandleSmartTouchMoved(int slotIndex, FTouch touch)
	{
		this.isCurrentTouchPen = touch.source == FTouchSource.Pen;
		if (this.isZooming)
		{
			return;
		}
		if (!this.touches.Contains(touch.fingerId))
		{
			return;
		}
		if (this.IsOver || this.IsLocked)
		{
			return;
		}
		Vector2 vector = (this.HasTouchOffset ? this.TouchOffset : Vector2.zero);
		if (this.isPanning)
		{
			this.UpdateGesture(touch.position + vector);
			return;
		}
		Vector2 position = touch.position;
		touch.position += vector;
		this.hudScreen.HandleSingleTouchMoved(touch);
		this.HandleTouchMoved(touch.position);
		touch.position = position;
	}

	// Token: 0x060012C2 RID: 4802 RVA: 0x0006F158 File Offset: 0x0006D358
	public void HandleSmartTouchEnded(int slotIndex, FTouch touch)
	{
		if (this.isZooming)
		{
			return;
		}
		if (touch == null)
		{
			this.touches.Clear();
		}
		else
		{
			if (!this.touches.Contains(touch.fingerId))
			{
				return;
			}
			this.touches.Remove(touch.fingerId);
		}
		if (this.isPanning)
		{
			this.EndGesture();
			this.isPanning = false;
			if (Vector2.Distance(this.firstTouchPosition, touch.position) > global::Constants.TAP_DISTANCE_THRESHOLD)
			{
				return;
			}
		}
		this.hudScreen.HandleSingleTouchEnded(touch);
		this.HandleTouchEnded((touch == null) ? Vector2.zero : touch.position);
	}

	// Token: 0x060012C3 RID: 4803 RVA: 0x0006F1F4 File Offset: 0x0006D3F4
	public void HandleSmartTouchCanceled(int slotIndex, FTouch touch)
	{
		if (this.isZooming)
		{
			return;
		}
		if (!this.touches.Contains(touch.fingerId))
		{
			return;
		}
		if (this.isPanning)
		{
			this.EndGesture();
			this.isPanning = false;
			return;
		}
		this.hudScreen.HandleSingleTouchCanceled(touch);
		this.HandleTouchCanceled();
		this.touches.Remove(touch.fingerId);
	}

	// Token: 0x17000547 RID: 1351
	// (get) Token: 0x060012C4 RID: 4804 RVA: 0x0006F258 File Offset: 0x0006D458
	int FCapturedTouchableInterface.touchPriority
	{
		get
		{
			return -1;
		}
	}

	// Token: 0x060012C5 RID: 4805 RVA: 0x0006F25C File Offset: 0x0006D45C
	public bool HandleTouchBegan(Vector2 position)
	{
		if (this.isZooming || this.isPanning)
		{
			return true;
		}
		this.ambiguouslyTouchedStation = null;
		ITouchable touchableAt = this.GetTouchableAt(position);
		if (touchableAt != null)
		{
			if (this.tappedObject != null && this.tappedObject != touchableAt)
			{
				this.tappedObject = null;
				this.doubleTapTimer = 0f;
			}
			if (touchableAt.OnlyTouchOnMove)
			{
				this.pendingTouchedObject = touchableAt;
				this.pendingTouchOrigin = position;
				this.pendingTouchPosition = position;
				this.pendingTouchMovement = 0f;
			}
			else
			{
				this.pendingTouchedObject = null;
				this.SetActiveObject(touchableAt, position);
			}
			if (touchableAt is Line || touchableAt is Terminator)
			{
				this.ambiguouslyTouchedStation = this.city.GetTouchableAt(position, 1, false, null, true, null) as Station;
			}
		}
		else
		{
			this.stationEditor.HandleTouchCanceled();
			if (Main.IsTouch)
			{
				this.BeginPanGesture(position);
			}
		}
		this.lastTouchPosition = position;
		this.firstTouchPosition = position;
		return true;
	}

	// Token: 0x060012C6 RID: 4806 RVA: 0x0006F344 File Offset: 0x0006D544
	public void HandleTouchMoved(Vector2 position)
	{
		if (this.pendingTouchedObject != null)
		{
			this.pendingTouchMovement += (position - this.pendingTouchPosition).magnitude;
			this.pendingTouchPosition = position;
			if (this.pendingTouchMovement >= 5f)
			{
				this.SetActiveObject(this.pendingTouchedObject, this.pendingTouchOrigin);
				this.pendingTouchedObject = null;
			}
		}
		if (this.focusObject != null)
		{
			this.focusObject.HandleTouchMoved(this, position);
		}
		ITouchable touchable = this.GetTouchableAt(position);
		if (this.ambiguouslyTouchedStation != null)
		{
			if (touchable == this.ambiguouslyTouchedStation)
			{
				Vector2 normalized = (position - this.lastTouchPosition).normalized;
				Vector2 normalized2 = (this.city.CityLayer.LocalToGlobal(this.ambiguouslyTouchedStation.Position) - this.lastTouchPosition).normalized;
				if (Vector2.Dot(normalized, normalized2) < 0.75f)
				{
					touchable = null;
				}
				else
				{
					this.ambiguouslyTouchedStation = null;
				}
			}
			else if (this.pendingTouchedObject != touchable)
			{
				this.ambiguouslyTouchedStation = null;
			}
		}
		if (this.focusObject != touchable)
		{
			if (this.focusObject != null)
			{
				this.focusObject.HandleTouchOut(this, position);
			}
			if (touchable != null)
			{
				touchable.HandleTouchOver(this, position);
			}
			this.focusObject = touchable;
		}
		bool flag = false;
		if (this.lineBuilder.IsBuilding)
		{
			this.lineBuilder.HandleTouchMove(position);
			flag = true;
		}
		else if (this.assetBuilder.IsBuilding)
		{
			this.assetBuilder.HandleTouchMove(position);
			flag = true;
		}
		if (this.zoom.RawValue <= this.zoom.Min)
		{
			flag = false;
		}
		if (flag && Main.IsTouch)
		{
			if (this.HasTouchOffset)
			{
				position -= this.TouchOffset;
			}
			Rect rect = new Rect(-Futile.screen.halfWidth, -Futile.screen.halfHeight, Futile.screen.width, Futile.screen.height);
			float num = rect.width * 0.06f;
			float num2 = rect.xMin + num;
			float num3 = rect.xMax - num;
			float num4 = rect.yMin + num;
			float num5 = rect.yMax - num;
			this.bufferDistance = Mathf.Max(new float[]
			{
				0f,
				num2 - position.x,
				position.x - num3,
				num4 - position.y,
				position.y - num5
			});
			if (this.bufferDistance > 0f)
			{
				if (!this.hasMovedFinger)
				{
					if (this.cachePosition == Vector2.zero)
					{
						this.cachePosition = position;
					}
					if ((this.cachePosition.x < num2 && position.x < this.cachePosition.x) || (this.cachePosition.x > num3 && position.x > this.cachePosition.x) || (this.cachePosition.y < num4 && position.y < this.cachePosition.y) || (this.cachePosition.y > num5 && position.y > this.cachePosition.y))
					{
						this.hasMovedFinger = true;
					}
				}
				if (this.hasMovedFinger)
				{
					this.scrollingDirection = new Vector2(position.x, position.y);
					this.scrollingDirection.Normalize();
					this.cachePosition = position;
					this.isScrolling = true;
				}
			}
			else
			{
				this.scrollingDirection = Vector2.zero;
				this.cachePosition = Vector2.zero;
			}
		}
		this.lastTouchPosition = position;
	}

	// Token: 0x060012C7 RID: 4807 RVA: 0x0006F6B8 File Offset: 0x0006D8B8
	public void HandleTouchEnded(Vector2 position)
	{
		if (!this.didAction && !this.didDoubleTap && this.focusObject == null && Vector2.Distance(this.firstTouchPosition, position) <= global::Constants.TAP_DISTANCE_THRESHOLD)
		{
			this.StationEditor.HandleEmptyTap(position);
		}
		this.focusObject = null;
		this.hasMovedFinger = false;
		if (this.isScrolling)
		{
			this.isScrolling = false;
			this.x.SpringBackToExtents();
			this.y.SpringBackToExtents();
		}
		this.lineBuilder.HandleTouchEnded();
		this.assetBuilder.HandleTouchEnded(position);
		this.CountRestriction(RestrictionType.Carriage, null, true);
		if (this.IsOver || this.IsLocked)
		{
			return;
		}
		if (this.activeObject != null && this.activeObject == this.GetTouchableAt(position))
		{
			if (this.tappedObject == null)
			{
				this.tappedObject = this.activeObject;
				this.tappedObject.HandleSingleTap(this);
				this.doubleTapTimer = global::Constants.DOUBLE_TAP_DELAY;
			}
			else if (this.tappedObject == this.activeObject)
			{
				this.tappedObject.HandleDoubleTap(this);
				this.tappedObject = null;
				this.doubleTapTimer = 0f;
			}
		}
		this.didAction = false;
	}

	// Token: 0x060012C8 RID: 4808 RVA: 0x0006F7DA File Offset: 0x0006D9DA
	public void HandleTouchCanceled()
	{
		this.focusObject = null;
		this.lineBuilder.HandleTouchCanceled();
		this.assetBuilder.HandleTouchCanceled();
		this.stationEditor.HandleTouchCanceled();
		this.pendingTouchedObject = null;
	}

	// Token: 0x17000548 RID: 1352
	// (get) Token: 0x060012C9 RID: 4809 RVA: 0x0006F80B File Offset: 0x0006DA0B
	// (set) Token: 0x060012CA RID: 4810 RVA: 0x0006F814 File Offset: 0x0006DA14
	public bool IsLocked
	{
		get
		{
			return this.isLocked;
		}
		set
		{
			if (this.isLocked == value)
			{
				return;
			}
			this.isLocked = value;
			if (this.isLocked)
			{
				this.lineBuilder.HandleTouchCanceled();
				this.assetBuilder.HandleTouchCanceled();
				this.stationEditor.HandleTouchCanceled();
				this.pendingTouchedObject = null;
				this.hudScreen.Frame.IsLocked = true;
				if (this.hudScreen.ChallengeModeButton != null)
				{
					this.hudScreen.ChallengeModeButton.IsLocked = true;
				}
				this.hudScreen.ClockWidget.IsLocked = true;
				return;
			}
			this.hudScreen.Frame.IsLocked = false;
			if (this.hudScreen.ChallengeModeButton != null)
			{
				this.hudScreen.ChallengeModeButton.IsLocked = false;
			}
			this.hudScreen.ClockWidget.IsLocked = false;
		}
	}

	// Token: 0x17000549 RID: 1353
	// (get) Token: 0x060012CB RID: 4811 RVA: 0x0006F8E3 File Offset: 0x0006DAE3
	// (set) Token: 0x060012CC RID: 4812 RVA: 0x0006F8EC File Offset: 0x0006DAEC
	public bool IsPaused
	{
		get
		{
			return this.isPaused;
		}
		set
		{
			if (this.isPaused == value)
			{
				return;
			}
			this.isPaused = value;
			if (this.IsEditModeActive && !this.isPaused)
			{
				this.IsEditModeActive = false;
				this.HudScreen.SetEditModeButton(false);
			}
			if (this.isPaused)
			{
				this.time.IsPaused = true;
				this.sync.State = AudioSyncState.Synced;
				for (int i = 0; i < this.screens.Length; i++)
				{
					global::UI.Screen screen = this.screens[i];
					if (screen != null)
					{
						screen.HandlePause();
					}
				}
			}
			else
			{
				this.sync.State = AudioSyncState.ResumeClock;
				if (this.IsDebuggingPathfind)
				{
					this.IsDebuggingPathfind = false;
				}
				if (AudioSystem.Instance.ScheduledPulseTimeScale == TimeScale.SingleSlow)
				{
					AudioSystem.Instance.ScheduledPulseTimeScale = TimeScale.Single;
				}
				else if (AudioSystem.Instance.ScheduledPulseTimeScale == TimeScale.DoubleSlow)
				{
					AudioSystem.Instance.ScheduledPulseTimeScale = TimeScale.Double;
				}
				this.hasPulsedSinceUnpause = false;
				this.CountRestriction(RestrictionType.Carriage, null, true);
				this.CountRestriction(RestrictionType.Crossing, null, true);
				this.CountRestriction(RestrictionType.Hub, null, true);
				this.CountRestriction(RestrictionType.Line, null, true);
				this.CountRestriction(RestrictionType.Locomotive, null, true);
				this.CountRestriction(RestrictionType.Loop, null, true);
				this.CountRestriction(RestrictionType.Station, null, true);
			}
			AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateTimeScaleEvent(AudioSystem.Instance.ScheduledPulseTimeScale, value));
			Platform.Instance.IsIdleTimerDisabled = !this.isPaused;
		}
	}

	// Token: 0x1700054A RID: 1354
	// (get) Token: 0x060012CD RID: 4813 RVA: 0x0006FA4E File Offset: 0x0006DC4E
	public bool IsAudioMuted
	{
		get
		{
			return this.isPaused || this.scheduledScreen == GameScreen.GameOver;
		}
	}

	// Token: 0x1700054B RID: 1355
	// (get) Token: 0x060012CE RID: 4814 RVA: 0x0006FA63 File Offset: 0x0006DC63
	// (set) Token: 0x060012CF RID: 4815 RVA: 0x0006FA6C File Offset: 0x0006DC6C
	public bool IsDebuggingAudio
	{
		get
		{
			return this.isDebuggingAudio;
		}
		set
		{
			if (this.isDebuggingAudio == value)
			{
				return;
			}
			this.isDebuggingAudio = value;
			if (this.isDebuggingAudio)
			{
				this.IsDebuggingPathfind = false;
				this.IsDebuggingAchievements = false;
				this.IsDebuggingStationService = false;
				this.IsDebuggingLines = false;
				this.IsDebuggingTrains = false;
				DevAudioView.Instance.StartDebugging();
				return;
			}
			DevAudioView.Instance.StopDebugging();
		}
	}

	// Token: 0x1700054C RID: 1356
	// (get) Token: 0x060012D0 RID: 4816 RVA: 0x0006FACA File Offset: 0x0006DCCA
	// (set) Token: 0x060012D1 RID: 4817 RVA: 0x0006FAD4 File Offset: 0x0006DCD4
	public bool IsDebuggingPathfind
	{
		get
		{
			return this.isDebuggingPathfind;
		}
		set
		{
			if (this.isDebuggingPathfind == value)
			{
				return;
			}
			this.isDebuggingPathfind = value;
			if (this.isDebuggingPathfind)
			{
				this.IsDebuggingAudio = false;
				this.IsDebuggingAchievements = false;
				this.IsDebuggingStationService = false;
				this.IsDebuggingLines = false;
				this.IsDebuggingTrains = false;
				DevPathfindView.Instance.StartDebugging();
				return;
			}
			DevPathfindView.Instance.StopDebugging();
		}
	}

	// Token: 0x1700054D RID: 1357
	// (get) Token: 0x060012D2 RID: 4818 RVA: 0x0006FB32 File Offset: 0x0006DD32
	// (set) Token: 0x060012D3 RID: 4819 RVA: 0x0006FB3C File Offset: 0x0006DD3C
	public bool IsDebuggingLines
	{
		get
		{
			return this.isDebuggingLines;
		}
		set
		{
			if (this.isDebuggingLines == value)
			{
				return;
			}
			this.isDebuggingLines = value;
			if (this.isDebuggingLines)
			{
				this.IsDebuggingAudio = false;
				this.IsDebuggingAchievements = false;
				this.IsDebuggingPathfind = false;
				this.IsDebuggingStationService = false;
				this.IsDebuggingTrains = false;
				DevLineView.Instance.StartDebugging();
				return;
			}
			DevLineView.Instance.StopDebugging();
		}
	}

	// Token: 0x1700054E RID: 1358
	// (get) Token: 0x060012D4 RID: 4820 RVA: 0x0006FB9A File Offset: 0x0006DD9A
	// (set) Token: 0x060012D5 RID: 4821 RVA: 0x0006FBA4 File Offset: 0x0006DDA4
	public bool IsDebuggingStationService
	{
		get
		{
			return this.isDebuggingStationService;
		}
		set
		{
			if (this.isDebuggingStationService == value)
			{
				return;
			}
			this.isDebuggingStationService = value;
			if (this.isDebuggingStationService)
			{
				this.IsDebuggingAudio = false;
				this.IsDebuggingAchievements = false;
				this.IsDebuggingPathfind = false;
				this.IsDebuggingLines = false;
				this.IsDebuggingTrains = false;
				DevStationView.Instance.StartDebugging();
				return;
			}
			DevStationView.Instance.StopDebugging();
		}
	}

	// Token: 0x1700054F RID: 1359
	// (get) Token: 0x060012D6 RID: 4822 RVA: 0x0006FC02 File Offset: 0x0006DE02
	// (set) Token: 0x060012D7 RID: 4823 RVA: 0x0006FC0C File Offset: 0x0006DE0C
	public bool IsDebuggingAchievements
	{
		get
		{
			return this.isDebuggingAchievements;
		}
		set
		{
			if (this.isDebuggingAchievements == value)
			{
				return;
			}
			this.isDebuggingAchievements = value;
			if (this.isDebuggingAchievements)
			{
				this.IsDebuggingAudio = false;
				this.IsDebuggingPathfind = false;
				this.IsDebuggingLines = false;
				this.IsDebuggingStationService = false;
				this.IsDebuggingTrains = false;
				DevAchievementsView.Instance.StartDebugging();
				return;
			}
			DevAchievementsView.Instance.StopDebugging();
		}
	}

	// Token: 0x17000550 RID: 1360
	// (get) Token: 0x060012D8 RID: 4824 RVA: 0x0006FC6A File Offset: 0x0006DE6A
	// (set) Token: 0x060012D9 RID: 4825 RVA: 0x0006FC74 File Offset: 0x0006DE74
	public bool IsDebuggingTrains
	{
		get
		{
			return this.isDebuggingTrains;
		}
		set
		{
			if (this.isDebuggingTrains == value)
			{
				return;
			}
			this.isDebuggingTrains = value;
			if (this.isDebuggingTrains)
			{
				this.IsDebuggingAudio = false;
				this.IsDebuggingPathfind = false;
				this.IsDebuggingLines = false;
				this.IsDebuggingStationService = false;
				this.IsDebuggingAchievements = false;
				DevTrainView.Instance.StartDebugging();
				return;
			}
			DevTrainView.Instance.StopDebugging();
		}
	}

	// Token: 0x17000551 RID: 1361
	// (get) Token: 0x060012DB RID: 4827 RVA: 0x0006FDE9 File Offset: 0x0006DFE9
	// (set) Token: 0x060012DA RID: 4826 RVA: 0x0006FCD4 File Offset: 0x0006DED4
	public GameMode Mode
	{
		get
		{
			return this.mode;
		}
		set
		{
			if (this.mode != value)
			{
				bool canRemoveTracks = this.CanRemoveTracks;
				bool isPlayableAreaLimited = this.IsPlayableAreaLimited;
				bool areAwardsBasedOnMilestones = this.AreAwardsBasedOnMilestones;
				this.mode = value;
				if (canRemoveTracks != this.CanRemoveTracks)
				{
					this.City.RefreshLoopTerminators();
				}
				if (isPlayableAreaLimited != this.IsPlayableAreaLimited)
				{
					this.City.RescheduleStationSpawns(-1);
				}
				if (!areAwardsBasedOnMilestones && this.AreAwardsBasedOnMilestones)
				{
					this.nextMilestone = this.City.Clock.Week;
				}
				for (int i = 0; i < this.City.StationCount; i++)
				{
					Station station = this.City.GetStation(i);
					station.AreEmbarksAllowed = true;
					int peepCount = station.PeepCount;
					for (int j = 0; j < peepCount; j++)
					{
						station.GetPeep(j).ResetStationAbandonTime(this.City.Clock.Time);
					}
				}
				for (int k = 0; k < this.screens.Length; k++)
				{
					global::UI.Screen screen = this.screens[k];
					if (screen != null)
					{
						screen.HandleGameModeChanged();
					}
				}
				this.hudScreen.HandleGameModeChanged();
			}
		}
	}

	// Token: 0x17000552 RID: 1362
	// (get) Token: 0x060012DC RID: 4828 RVA: 0x0006FDF1 File Offset: 0x0006DFF1
	public bool CanRestart
	{
		get
		{
			return !this.IsDailyChallenge;
		}
	}

	// Token: 0x17000553 RID: 1363
	// (get) Token: 0x060012DD RID: 4829 RVA: 0x0006FDFC File Offset: 0x0006DFFC
	public bool CanChangeBackground
	{
		get
		{
			return this.Mode != GameMode.FAQ;
		}
	}

	// Token: 0x17000554 RID: 1364
	// (get) Token: 0x060012DE RID: 4830 RVA: 0x0006FE0A File Offset: 0x0006E00A
	public bool DoCarriagesEmbarkInParallel
	{
		get
		{
			return this.Mode == GameMode.ZEN || this.Mode == GameMode.SANDBOX;
		}
	}

	// Token: 0x17000555 RID: 1365
	// (get) Token: 0x060012DF RID: 4831 RVA: 0x0006FE20 File Offset: 0x0006E020
	public bool ArePeepsVerbose
	{
		get
		{
			return this.Mode != GameMode.ZEN && this.Mode != GameMode.SANDBOX && this.Mode != GameMode.FAQ;
		}
	}

	// Token: 0x17000556 RID: 1366
	// (get) Token: 0x060012E0 RID: 4832 RVA: 0x0006FDFC File Offset: 0x0006DFFC
	public bool DoStationsDoWarnings
	{
		get
		{
			return this.Mode != GameMode.FAQ;
		}
	}

	// Token: 0x17000557 RID: 1367
	// (get) Token: 0x060012E1 RID: 4833 RVA: 0x0006FE0A File Offset: 0x0006E00A
	public bool DoPeepsExpire
	{
		get
		{
			return this.Mode == GameMode.ZEN || this.Mode == GameMode.SANDBOX;
		}
	}

	// Token: 0x17000558 RID: 1368
	// (get) Token: 0x060012E2 RID: 4834 RVA: 0x0006FDFC File Offset: 0x0006DFFC
	public bool AreShortcutsEnabled
	{
		get
		{
			return this.Mode != GameMode.FAQ;
		}
	}

	// Token: 0x17000559 RID: 1369
	// (get) Token: 0x060012E3 RID: 4835 RVA: 0x0006FDFC File Offset: 0x0006DFFC
	public bool AreAssetsEnabled
	{
		get
		{
			return this.Mode != GameMode.FAQ;
		}
	}

	// Token: 0x1700055A RID: 1370
	// (get) Token: 0x060012E4 RID: 4836 RVA: 0x0006FE42 File Offset: 0x0006E042
	public bool DoesAllowMovies
	{
		get
		{
			return this.Mode != GameMode.SANDBOX;
		}
	}

	// Token: 0x1700055B RID: 1371
	// (get) Token: 0x060012E5 RID: 4837 RVA: 0x0006FE50 File Offset: 0x0006E050
	public bool DoStationsOvercrowd
	{
		get
		{
			return this.Mode != GameMode.ZEN && this.Mode != GameMode.SANDBOX;
		}
	}

	// Token: 0x1700055C RID: 1372
	// (get) Token: 0x060012E6 RID: 4838 RVA: 0x0006FE69 File Offset: 0x0006E069
	public bool AreSpawnsRestricted
	{
		get
		{
			return this.Mode == GameMode.ZEN || !this.CanStationsOvercrowd;
		}
	}

	// Token: 0x1700055D RID: 1373
	// (get) Token: 0x060012E7 RID: 4839 RVA: 0x0006FDFC File Offset: 0x0006DFFC
	public bool DoesModeShowTextTips
	{
		get
		{
			return this.Mode != GameMode.FAQ;
		}
	}

	// Token: 0x1700055E RID: 1374
	// (get) Token: 0x060012E8 RID: 4840 RVA: 0x0006FE7F File Offset: 0x0006E07F
	public bool DoesModeShowAnchoredTips
	{
		get
		{
			return this.Mode != GameMode.FAQ && this.Mode != GameMode.SANDBOX && this.ActiveAchievementModeDefinition == null;
		}
	}

	// Token: 0x1700055F RID: 1375
	// (get) Token: 0x060012E9 RID: 4841 RVA: 0x0006FE9E File Offset: 0x0006E09E
	public bool IsStationCapacityLimited
	{
		get
		{
			return this.Mode == GameMode.FAQ;
		}
	}

	// Token: 0x17000560 RID: 1376
	// (get) Token: 0x060012EA RID: 4842 RVA: 0x0006FEAC File Offset: 0x0006E0AC
	public string ModeString
	{
		get
		{
			if (!this.IsDailyChallenge)
			{
				return this.Mode.ToString();
			}
			return StringId.DAILY_CHALLENGE.ToString();
		}
	}

	// Token: 0x17000561 RID: 1377
	// (get) Token: 0x060012EB RID: 4843 RVA: 0x0006FEE9 File Offset: 0x0006E0E9
	public float StationSpawnPreviewTime
	{
		get
		{
			if (this.Mode != GameMode.EXTREME)
			{
				return 1.333f;
			}
			return 20f;
		}
	}

	// Token: 0x17000562 RID: 1378
	// (get) Token: 0x060012EC RID: 4844 RVA: 0x0006FEFF File Offset: 0x0006E0FF
	public int MaxStationOverflow
	{
		get
		{
			if (this.Mode == GameMode.ZEN || this.Mode == GameMode.SANDBOX)
			{
				return global::Constants.ZEN_STATION_OVERFLOW;
			}
			if (!this.CanStationsOvercrowd)
			{
				return 0;
			}
			return -1;
		}
	}

	// Token: 0x17000563 RID: 1379
	// (get) Token: 0x060012ED RID: 4845 RVA: 0x0006FF24 File Offset: 0x0006E124
	public bool IsScoreRolling
	{
		get
		{
			return this.mode == GameMode.ZEN;
		}
	}

	// Token: 0x17000564 RID: 1380
	// (get) Token: 0x060012EE RID: 4846 RVA: 0x0006FF2F File Offset: 0x0006E12F
	public bool IsPlayableAreaLimited
	{
		get
		{
			return this.IsDailyChallenge || Platform.Instance.CanResumeForeignArchives;
		}
	}

	// Token: 0x17000565 RID: 1381
	// (get) Token: 0x060012EF RID: 4847 RVA: 0x0006FF24 File Offset: 0x0006E124
	public bool AreAwardsBasedOnMilestones
	{
		get
		{
			return this.mode == GameMode.ZEN;
		}
	}

	// Token: 0x17000566 RID: 1382
	// (get) Token: 0x060012F0 RID: 4848 RVA: 0x0006FF45 File Offset: 0x0006E145
	public bool HasInfiniteAssets
	{
		get
		{
			return this.mode == GameMode.SANDBOX;
		}
	}

	// Token: 0x17000567 RID: 1383
	// (get) Token: 0x060012F1 RID: 4849 RVA: 0x0006FF50 File Offset: 0x0006E150
	public int MaxLocomotivesPerRoute
	{
		get
		{
			int num = ((this.city != null) ? (7 - this.city.MaxLineCount) : 0);
			if (this.mode == GameMode.SANDBOX)
			{
				return Mathf.Max(global::Constants.MAX_LOCOMOTIVES_PER_ROUTE_SANDBOX, 4 + num);
			}
			return 4 + num;
		}
	}

	// Token: 0x17000568 RID: 1384
	// (get) Token: 0x060012F2 RID: 4850 RVA: 0x0006FF90 File Offset: 0x0006E190
	public bool CanContinueInScenicMode
	{
		get
		{
			return Main.IsModeSupported(GameMode.ZEN) && this.mode != GameMode.ZEN && this.scenario == null && !this.IsDailyChallenge;
		}
	}

	// Token: 0x17000569 RID: 1385
	// (get) Token: 0x060012F3 RID: 4851 RVA: 0x0006FFB6 File Offset: 0x0006E1B6
	public bool CanRemoveTracks
	{
		get
		{
			return this.mode != GameMode.EXTREME;
		}
	}

	// Token: 0x1700056A RID: 1386
	// (get) Token: 0x060012F4 RID: 4852 RVA: 0x0006FFB6 File Offset: 0x0006E1B6
	public bool CanMoveAssets
	{
		get
		{
			return this.mode != GameMode.EXTREME;
		}
	}

	// Token: 0x1700056B RID: 1387
	// (get) Token: 0x060012F5 RID: 4853 RVA: 0x0006FFC4 File Offset: 0x0006E1C4
	public float AdditionalMarginBounds
	{
		get
		{
			if (this.Mode != GameMode.SANDBOX)
			{
				return 0f;
			}
			return global::Constants.FOCUS_BOUND_MARGIN;
		}
	}

	// Token: 0x1700056C RID: 1388
	// (get) Token: 0x060012F6 RID: 4854 RVA: 0x0006FFDA File Offset: 0x0006E1DA
	public bool DoesServiceAffectPeepSpawns
	{
		get
		{
			return this.mode == GameMode.ZEN || this.mode == GameMode.SANDBOX;
		}
	}

	// Token: 0x1700056D RID: 1389
	// (get) Token: 0x060012F7 RID: 4855 RVA: 0x0006FFF0 File Offset: 0x0006E1F0
	public bool DoesPeepPickupAffectService
	{
		get
		{
			return this.mode != GameMode.FAQ;
		}
	}

	// Token: 0x1700056E RID: 1390
	// (get) Token: 0x060012F8 RID: 4856 RVA: 0x0006FFFE File Offset: 0x0006E1FE
	// (set) Token: 0x060012F9 RID: 4857 RVA: 0x00070006 File Offset: 0x0006E206
	public bool IsAutoZoomEnabled { get; private set; }

	// Token: 0x1700056F RID: 1391
	// (get) Token: 0x060012FA RID: 4858 RVA: 0x0007000F File Offset: 0x0006E20F
	// (set) Token: 0x060012FB RID: 4859 RVA: 0x00070017 File Offset: 0x0006E217
	public bool IsAutoStationSpawningEnabled { get; private set; }

	// Token: 0x17000570 RID: 1392
	// (get) Token: 0x060012FC RID: 4860 RVA: 0x00070020 File Offset: 0x0006E220
	// (set) Token: 0x060012FD RID: 4861 RVA: 0x00070028 File Offset: 0x0006E228
	public bool IsAutoPassengerSpawningEnabled { get; set; }

	// Token: 0x17000571 RID: 1393
	// (get) Token: 0x060012FE RID: 4862 RVA: 0x00070031 File Offset: 0x0006E231
	public bool DoesPeepSpawnScale
	{
		get
		{
			return this.City.Game.IsAutoStationSpawningEnabled && this.City.Game.Mode != GameMode.SANDBOX;
		}
	}

	// Token: 0x17000572 RID: 1394
	// (get) Token: 0x060012FF RID: 4863 RVA: 0x0007005D File Offset: 0x0006E25D
	public bool SpawnNewStations
	{
		get
		{
			return this.IsAutoStationSpawningEnabled;
		}
	}

	// Token: 0x17000573 RID: 1395
	// (get) Token: 0x06001300 RID: 4864 RVA: 0x0007006A File Offset: 0x0006E26A
	// (set) Token: 0x06001301 RID: 4865 RVA: 0x00070074 File Offset: 0x0006E274
	public bool IsEditModeActive
	{
		get
		{
			return this.isEditModeActive;
		}
		set
		{
			if (this.isEditModeActive == value)
			{
				return;
			}
			this.isEditModeActive = value;
			if (this.IsEditModeActive)
			{
				this.EditModeGrid.GenerateObstacleMask(this);
				this.EditModeGrid.Show(true);
				this.wasPausedBeforeEditMode = this.IsPaused;
				if (!this.IsPaused)
				{
					this.HudScreen.ClockWidget.TogglePause();
				}
				if (this.City.CityGrid != null)
				{
					this.City.CityGrid.Hide(true);
				}
				this.HudScreen.AssetPanel.Hide();
			}
			else
			{
				this.EditModeGrid.Hide(true);
				if (this.IsPaused && !this.wasPausedBeforeEditMode)
				{
					this.HudScreen.ClockWidget.TogglePause();
				}
				if (this.City.CityGrid != null)
				{
					this.City.CityGrid.Show(true);
				}
				this.HudScreen.AssetPanel.Show(false);
			}
			this.lineBuilder.HandleTouchCanceled();
			this.assetBuilder.HandleTouchCanceled();
			this.stationEditor.HandleTouchCanceled();
			this.pendingTouchedObject = null;
		}
	}

	// Token: 0x17000574 RID: 1396
	// (get) Token: 0x06001302 RID: 4866 RVA: 0x00070189 File Offset: 0x0006E389
	public float PassengerSpawnBoost
	{
		get
		{
			if (this.mode == GameMode.ZEN)
			{
				return 0.01f;
			}
			return 0.05f;
		}
	}

	// Token: 0x17000575 RID: 1397
	// (get) Token: 0x06001303 RID: 4867 RVA: 0x0007019F File Offset: 0x0006E39F
	public int NextMilestone
	{
		get
		{
			return global::Constants.ZenMilestone(this.nextMilestone);
		}
	}

	// Token: 0x17000576 RID: 1398
	// (get) Token: 0x06001304 RID: 4868 RVA: 0x000701AC File Offset: 0x0006E3AC
	public int PreviousMilestone
	{
		get
		{
			if (this.nextMilestone <= 0)
			{
				return 0;
			}
			return global::Constants.ZenMilestone(this.nextMilestone - 1);
		}
	}

	// Token: 0x17000577 RID: 1399
	// (get) Token: 0x06001305 RID: 4869 RVA: 0x000701C6 File Offset: 0x0006E3C6
	public GameLayer Layer
	{
		get
		{
			return this.layer;
		}
	}

	// Token: 0x17000578 RID: 1400
	// (get) Token: 0x06001306 RID: 4870 RVA: 0x000701CE File Offset: 0x0006E3CE
	public Randomator Random
	{
		get
		{
			return this.randomator;
		}
	}

	// Token: 0x17000579 RID: 1401
	// (get) Token: 0x06001307 RID: 4871 RVA: 0x000701D6 File Offset: 0x0006E3D6
	public int Score
	{
		get
		{
			return this.scoreController.Score;
		}
	}

	// Token: 0x1700057A RID: 1402
	// (get) Token: 0x06001308 RID: 4872 RVA: 0x000701E3 File Offset: 0x0006E3E3
	public City City
	{
		get
		{
			return this.city;
		}
	}

	// Token: 0x1700057B RID: 1403
	// (get) Token: 0x06001309 RID: 4873 RVA: 0x000701EB File Offset: 0x0006E3EB
	public LineBuilder LineBuilder
	{
		get
		{
			return this.lineBuilder;
		}
	}

	// Token: 0x1700057C RID: 1404
	// (get) Token: 0x0600130A RID: 4874 RVA: 0x000701F3 File Offset: 0x0006E3F3
	public StationEditor StationEditor
	{
		get
		{
			return this.stationEditor;
		}
	}

	// Token: 0x1700057D RID: 1405
	// (get) Token: 0x0600130B RID: 4875 RVA: 0x000701FB File Offset: 0x0006E3FB
	public AssetBuilder AssetBuilder
	{
		get
		{
			return this.assetBuilder;
		}
	}

	// Token: 0x1700057E RID: 1406
	// (get) Token: 0x0600130C RID: 4876 RVA: 0x00070203 File Offset: 0x0006E403
	public AssetDatabase AssetDatabase
	{
		get
		{
			return this.assetDatabase;
		}
	}

	// Token: 0x1700057F RID: 1407
	// (get) Token: 0x0600130D RID: 4877 RVA: 0x0007020B File Offset: 0x0006E40B
	public TipSystem TipSystem
	{
		get
		{
			return this.tipSystem;
		}
	}

	// Token: 0x17000580 RID: 1408
	// (get) Token: 0x0600130E RID: 4878 RVA: 0x00070213 File Offset: 0x0006E413
	public Station OvercrowdedStation
	{
		get
		{
			return this.overcrowdedStation;
		}
	}

	// Token: 0x0600130F RID: 4879 RVA: 0x0007021B File Offset: 0x0006E41B
	public void ResetOvercrowdedStation()
	{
		this.overcrowdedStation = null;
	}

	// Token: 0x17000581 RID: 1409
	// (get) Token: 0x06001310 RID: 4880 RVA: 0x00070224 File Offset: 0x0006E424
	public bool HasScenario
	{
		get
		{
			return this.scenario != null;
		}
	}

	// Token: 0x17000582 RID: 1410
	// (get) Token: 0x06001311 RID: 4881 RVA: 0x0007022F File Offset: 0x0006E42F
	public Scenario Scenario
	{
		get
		{
			return this.scenario;
		}
	}

	// Token: 0x17000583 RID: 1411
	// (get) Token: 0x06001312 RID: 4882 RVA: 0x00070237 File Offset: 0x0006E437
	// (set) Token: 0x06001313 RID: 4883 RVA: 0x0007023F File Offset: 0x0006E43F
	public AchievementHelperSystem AchievementHelper { get; private set; }

	// Token: 0x06001314 RID: 4884 RVA: 0x00070248 File Offset: 0x0006E448
	public bool RunEvent(ScenarioEvent scenarioEvent, float eventTime)
	{
		switch (scenarioEvent.Type)
		{
		case ScenarioEventType.ANALYTICS_EVENT:
			if (GoogleAnalytics.instance != null)
			{
				GoogleAnalytics.instance.Event(scenarioEvent.Category, scenarioEvent.Action, scenarioEvent.Label, scenarioEvent.Value);
			}
			return true;
		case ScenarioEventType.SET_ORIGIN:
			this.City.Origin = scenarioEvent.Position;
			return true;
		case ScenarioEventType.SET_CITY_CENTRE:
			this.City.CityCentre = scenarioEvent.Position;
			return true;
		case ScenarioEventType.SET_ZOOM:
			this.zoom.Min = scenarioEvent.Zoom;
			this.zoom.Max = Mathf.Max(scenarioEvent.Zoom, this.City.Definition.MaxZoom);
			this.zoom.RawValue = scenarioEvent.Zoom;
			this.zoomEnd = scenarioEvent.Zoom;
			this.IsAutoZoomEnabled = false;
			this.zoomStartTime = -1f;
			this.zoomEndTime = -1f;
			this.City.Zoom = scenarioEvent.Zoom;
			return true;
		case ScenarioEventType.SET_ZOOM_TARGET:
			this.BeginZoom(scenarioEvent.Zoom, scenarioEvent.Time, 0f, 0.9f, 0.9f);
			return true;
		case ScenarioEventType.SET_BACK_VISIBILITY:
		{
			bool isBackVisible = this.HudScreen.IsBackVisible;
			this.HudScreen.IsBackVisible = scenarioEvent.IsVisible;
			if (!isBackVisible && scenarioEvent.IsVisible)
			{
				this.HudScreen.SlideOnBackPanel();
			}
			return true;
		}
		case ScenarioEventType.RESET_TIPS:
			Profile.Instance.ResetTips();
			this.TipSystem.Reset();
			return true;
		case ScenarioEventType.RESET_CHOSEN_ASSETS:
			Profile.Instance.ResetChosenAssets();
			return true;
		case ScenarioEventType.SET_BUILD_TIP_TIMER:
			this.TipSystem.SetBuildLinkTimer(scenarioEvent.Time);
			return true;
		case ScenarioEventType.SET_EXTEND_LINE_TIP_TIMER:
			this.TipSystem.SetExtendLineTimer(scenarioEvent.Time);
			return true;
		case ScenarioEventType.SET_MIDDLE_EDIT_TIP_TIMER:
			this.TipSystem.SetMiddleEditTimer(scenarioEvent.Time);
			return true;
		case ScenarioEventType.SET_PLACE_ASSET_TIP_TIMER:
			this.TipSystem.SetPlaceAssetTimer(scenarioEvent.Time);
			return true;
		case ScenarioEventType.SET_CLOCK_VISIBILITY:
			this.HudScreen.ClockWidget.IsForcedHidden = !scenarioEvent.IsVisible;
			if (scenarioEvent.IsVisible && !this.HudScreen.IsCondensed)
			{
				this.HudScreen.ScoreWidget.SlideTo();
			}
			return true;
		case ScenarioEventType.SET_VCR_CONTROLS_VISIBILITY:
			this.HudScreen.ClockWidget.AreVCRControlsVisible = scenarioEvent.IsVisible;
			return true;
		case ScenarioEventType.SET_CLOCK:
			this.City.Clock.IsPaused = scenarioEvent.IsPaused;
			return true;
		case ScenarioEventType.SET_SCORE_POSITION:
			if (this.HudScreen.ScoreWidget != null && !this.HudScreen.IsCondensed)
			{
				this.HudScreen.ScoreWidget.SetXPosition(scenarioEvent.Position.x);
			}
			return true;
		case ScenarioEventType.SET_SCORE_VISIBILITY:
			if (this.HudScreen.ScoreWidget != null && !this.HudScreen.IsCondensed)
			{
				this.HudScreen.ScoreWidget.Show(false);
			}
			return true;
		case ScenarioEventType.SET_ASSET_PANEL_LOCKED:
			Profile.Instance.IsAssetPanelLocked = scenarioEvent.IsEnabled;
			this.HudScreen.AssetPanel.IsPinned = scenarioEvent.IsEnabled;
			return true;
		case ScenarioEventType.SET_HUD_HANDLE_VISIBILITY:
			this.HudScreen.AssetPanel.IsHandleVisible = scenarioEvent.IsVisible;
			return true;
		case ScenarioEventType.SET_HUD_LINES_VISIBILITY:
			this.HudScreen.AssetPanel.AreLinesVisible = scenarioEvent.IsVisible;
			return true;
		case ScenarioEventType.SET_HUD_UNAVAILABLE_LINES_VISIBILITY:
			this.HudScreen.AssetPanel.AreUnavailableLinesVisible = scenarioEvent.IsVisible;
			return true;
		case ScenarioEventType.SET_HUD_ASSETS_VISIBILITY:
			if (scenarioEvent.Assets == null)
			{
				this.HudScreen.AssetPanel.AreAssetsVisible = scenarioEvent.IsVisible;
			}
			else
			{
				foreach (AssetType assetType in scenarioEvent.Assets)
				{
					this.HudScreen.AssetPanel.SetAssetVisible(assetType, scenarioEvent.IsVisible, scenarioEvent.IsImmediate);
				}
			}
			return true;
		case ScenarioEventType.SET_HUD_PAUSE_VISIBILITY:
			return true;
		case ScenarioEventType.FORCE_HUD_DOWN:
			this.HudScreen.AssetPanel.IsForcedUp = false;
			this.HudScreen.AssetPanel.IsUp = false;
			this.isSnappingAssetPanel = true;
			return true;
		case ScenarioEventType.FORCE_HUD_UP_ON_NEXT_LINE_OPEN:
			this.HudScreen.AssetPanel.ForceUpOnNextLineOpen();
			return true;
		case ScenarioEventType.FORCE_UPGRADES:
			this.forcedUpgrades = scenarioEvent.Assets;
			return true;
		case ScenarioEventType.PULSE_ASSET:
			this.HudScreen.AssetPanel.PulseAsset(scenarioEvent.Asset, scenarioEvent.StartCount, scenarioEvent.EndCount);
			this.tipSystem.PulseAssetTip(scenarioEvent.Asset);
			return true;
		case ScenarioEventType.SET_AUTOMATIC_STATION_SPAWNING:
			this.IsAutoStationSpawningEnabled = scenarioEvent.IsEnabled;
			if (this.IsAutoStationSpawningEnabled)
			{
				this.City.RescheduleStationSpawns(Mathf.CeilToInt(this.city.Clock.GetAbsoluteHour(0f)));
			}
			return true;
		case ScenarioEventType.SET_AUTOMATIC_PASSENGER_SPAWNING:
			this.IsAutoPassengerSpawningEnabled = scenarioEvent.IsEnabled;
			return true;
		case ScenarioEventType.SET_OVERCROWDING_ENABLED:
			this.CanStationsOvercrowd = scenarioEvent.IsEnabled;
			return true;
		case ScenarioEventType.SKIP_TO_END_OF_WEEK:
			this.City.Clock.SkipToEndOfWeek();
			this.lastHourScheduled = Mathf.FloorToInt(this.City.Clock.GetAbsoluteHour(0f));
			return true;
		case ScenarioEventType.SPAWN_STATION:
		{
			int num = Mathf.CeilToInt(this.City.Clock.GetAbsoluteHour(0f)) + 1;
			Station station = this.City.AddStation(scenarioEvent.StationType, num, scenarioEvent.Position, true, scenarioEvent.StationId, false);
			if (scenarioEvent.ShowAlert)
			{
				station.ScheduleAlert();
			}
			return true;
		}
		case ScenarioEventType.SPAWN_PASSENGER:
		{
			Station stationById = this.City.GetStationById(scenarioEvent.StationId);
			if (stationById != null)
			{
				stationById.AddPeepSpawn(new PeepSpawn(this.City, scenarioEvent.StationType, Mathf.CeilToInt(this.City.Clock.GetAbsoluteHour(0f)) + 2)
				{
					IsForced = true,
					IsComplaintForced = scenarioEvent.IsComplaining
				});
			}
			return true;
		}
		case ScenarioEventType.WAIT:
			if (scenarioEvent.ConnectedStationCount > 0f)
			{
				int num2 = 0;
				for (int i = 0; i < this.City.StationCount; i++)
				{
					Station station2 = this.City.GetStation(i);
					for (int j = 0; j < station2.LinkStops.Count; j++)
					{
						if (station2.LinkStops[j].Link.State == LinkState.ACTIVE)
						{
							num2++;
							break;
						}
					}
				}
				if (num2 == 0)
				{
					this.tipSystem.ResetBuildLinkTimer();
					this.tipSystem.ResetExtendLineTimer();
					this.tipSystem.ResetMiddleEditTimer();
					this.tipSystem.ResetUnconnectedStationTip();
					return false;
				}
				if ((float)num2 < scenarioEvent.ConnectedStationCount)
				{
					if (num2 >= 3)
					{
						this.tipSystem.SetExtendLineTimer(-1f);
					}
					this.tipSystem.ResetUnconnectedStationTip();
					return false;
				}
				this.tipSystem.SetUnconnectedStationTip(-1f);
			}
			if (scenarioEvent.Time >= 0f)
			{
				float num3 = this.City.Clock.Time;
				if (scenarioEvent.IsRelative)
				{
					num3 -= eventTime;
				}
				if (num3 < scenarioEvent.Time)
				{
					return false;
				}
			}
			if (scenarioEvent.Week >= 0)
			{
				int num4 = this.City.Clock.Week;
				if (scenarioEvent.IsRelative)
				{
					num4 -= this.City.Clock.GetWeekFromTime(eventTime);
				}
				if (num4 < scenarioEvent.Week)
				{
					return false;
				}
			}
			if (scenarioEvent.Score >= 0f && (float)this.Score < scenarioEvent.Score)
			{
				return false;
			}
			if (scenarioEvent.ActiveLineCount > 0f)
			{
				int num5 = 0;
				for (int k = 0; k < this.City.LineCount; k++)
				{
					if (this.City.GetLine(k).FirstActiveLink != null)
					{
						num5++;
					}
				}
				if ((float)num5 < scenarioEvent.ActiveLineCount)
				{
					return false;
				}
			}
			if (scenarioEvent.Zoom > 0f && this.zoom.Min > scenarioEvent.Zoom)
			{
				return false;
			}
			if (scenarioEvent.CrossingsOnActiveLinks > -1f)
			{
				int num6 = 0;
				for (int l = 0; l < this.City.LineCount; l++)
				{
					Line line = this.City.GetLine(l);
					if (!line.IsMothballed)
					{
						for (int m = 0; m < line.Count; m++)
						{
							Link link = line[m];
							if (link.HasCrossing && link.State == LinkState.ACTIVE)
							{
								num6++;
							}
						}
					}
				}
				if ((float)num6 < scenarioEvent.CrossingsOnActiveLinks)
				{
					return false;
				}
			}
			if (scenarioEvent.LocomotiveCount > 0 && this.AssetDatabase.GetTotalAssets(AssetType.Locomotive) < scenarioEvent.LocomotiveCount)
			{
				return false;
			}
			if (scenarioEvent.GameScreen != GameScreen.None && this.currentScreen != scenarioEvent.GameScreen)
			{
				return false;
			}
			this.tipSystem.SetUnconnectedStationTip(-1f);
			return true;
		case ScenarioEventType.SET_SCENARIO_ON_RESTART:
			if (!Main.IsExpo)
			{
				this.nextMapId = scenarioEvent.MapId;
				this.nextScenarioId = scenarioEvent.ScenarioId;
			}
			return true;
		case ScenarioEventType.TUTORIAL_COMPLETE:
			Profile.Instance.HasPlayedTutorial = true;
			Profile.Instance.Save();
			return true;
		default:
			return true;
		}
	}

	// Token: 0x17000584 RID: 1412
	// (get) Token: 0x06001315 RID: 4885 RVA: 0x00070B20 File Offset: 0x0006ED20
	public float ZoomEndTime
	{
		get
		{
			return this.zoomEndTime;
		}
	}

	// Token: 0x06001316 RID: 4886 RVA: 0x00070B28 File Offset: 0x0006ED28
	public float GetZoomAtTime(float time)
	{
		float num = this.zoomEndTime - this.zoomStartTime;
		if (num <= 0f)
		{
			return this.zoomEnd;
		}
		float num2 = Mathf.Clamp01((time - this.zoomStartTime) / num);
		float num3 = -(this.zoomEnd - this.zoomStart) / 2f * (Mathf.Cos(3.1415927f * (float)Math.Pow((double)num2, (double)this.zoomEarlyCoefficient)) - 1f) + this.zoomStart;
		float num4 = -(this.zoomEnd - this.zoomStart) / 2f * (Mathf.Cos(3.1415927f * (float)Math.Pow((double)num2, (double)this.zoomLateCoefficient)) - 1f) + this.zoomStart;
		float num5 = Math.Min(num2 / 0.1f, 1f);
		return num3 * (1f - num5) + num4 * num5;
	}

	// Token: 0x06001317 RID: 4887 RVA: 0x00070BF9 File Offset: 0x0006EDF9
	public Rect GetSafeVisibleArea(float time = -1f)
	{
		if (time < 0f)
		{
			time = this.City.Clock.Time;
		}
		return this.City.GetSafeVisibleArea(this.GetZoomAtTime(time));
	}

	// Token: 0x06001318 RID: 4888 RVA: 0x00070C27 File Offset: 0x0006EE27
	private void SetActiveObject(ITouchable touchable, Vector2 position)
	{
		this.activeObject = touchable;
		this.focusObject = touchable;
		this.focusObject.HandleTouchBegan(this, position);
		this.focusObject.HandleTouchOver(this, position);
		this.didAction = true;
	}

	// Token: 0x06001319 RID: 4889 RVA: 0x00070C58 File Offset: 0x0006EE58
	public void BeginZoom(float target, float duration, float delay = 0f, float earlyCoefficient = 0.8f, float lateCoefficient = 0.425f)
	{
		this.reachedEndZoom = false;
		this.zoomStartTime = this.city.Clock.ZoomTime + delay;
		this.zoomEndTime = this.zoomStartTime + duration;
		this.zoomStart = this.zoom.Min;
		this.zoomEnd = target;
		this.zoomEarlyCoefficient = earlyCoefficient;
		this.zoomLateCoefficient = lateCoefficient;
		this.City.Zoom = this.zoomStart;
	}

	// Token: 0x0600131A RID: 4890 RVA: 0x00070CCB File Offset: 0x0006EECB
	private void BeginPanGesture(Vector2 gesturePosition)
	{
		this.BeginGesture(gesturePosition);
		this.isPanning = true;
	}

	// Token: 0x0600131B RID: 4891 RVA: 0x00070CDC File Offset: 0x0006EEDC
	private void BeginGesture(Vector2 gesturePosition)
	{
		this.isGesturing = true;
		this.hasGestureMoved = false;
		this.currentGestureStartTime = Time.realtimeSinceStartup;
		this.zoom.Hold();
		this.x.Hold();
		this.y.Hold();
		this.gestureScreenCentre = gesturePosition;
		this.constrainedZoomAtStartOfGesture = this.zoom.ConstrainedValue;
		this.rawOffsetAtStartOfGesture = new Vector2(this.x.RawValue, this.y.RawValue);
	}

	// Token: 0x0600131C RID: 4892 RVA: 0x00070D5C File Offset: 0x0006EF5C
	private void UpdateGesture(Vector2 gesturePosition)
	{
		Vector2 vector = (this.gestureScreenCentre / this.constrainedZoomAtStartOfGesture - gesturePosition / this.zoom.ConstrainedValue) / Main.AspectRatioDelta + this.rawOffsetAtStartOfGesture;
		if (Mathf.Abs(this.x.RawValue - vector.x) > 5f || Mathf.Abs(this.y.RawValue - vector.y) > 5f)
		{
			this.hasGestureMoved = true;
		}
		this.x.RawValue = vector.x;
		this.y.RawValue = vector.y;
	}

	// Token: 0x0600131D RID: 4893 RVA: 0x00070E0C File Offset: 0x0006F00C
	private void EndGesture()
	{
		object obj = !this.hasGestureMoved && !this.isZooming;
		float num = Time.realtimeSinceStartup - this.currentGestureStartTime;
		object obj2 = obj;
		if (obj2 != null && num <= Game.DoubleTapLength && this.previousGestureLength <= Game.DoubleTapLength && Time.realtimeSinceStartup - (this.previousGestureEndTime + num) <= Game.DoubleTapGap)
		{
			this.didDoubleTap = true;
			this.zoom.SpringToMin();
			this.x.SpringTo(this.gestureBounds.center.x);
			this.y.SpringTo(this.gestureBounds.center.y);
		}
		else if (this.zoom.RawValue <= this.zoom.Min)
		{
			this.didDoubleTap = false;
			this.zoom.SpringToMin();
			this.x.SpringTo(this.gestureBounds.center.x);
			this.y.SpringTo(this.gestureBounds.center.y);
		}
		else
		{
			this.didDoubleTap = false;
			this.zoom.SpringBackToExtents();
			this.x.SpringBackToExtents();
			this.y.SpringBackToExtents();
		}
		if (obj2 != null)
		{
			this.previousGestureLength = num;
			this.previousGestureEndTime = Time.realtimeSinceStartup;
		}
	}

	// Token: 0x0600131E RID: 4894 RVA: 0x00070F54 File Offset: 0x0006F154
	private void UpdateGestureBounds()
	{
		this.gestureBounds = this.City.GetLayerRectAtZoom(this.zoom.Min);
		Rect layerRectAtZoom = this.City.GetLayerRectAtZoom(this.zoom.Min);
		Rect layerRectAtZoom2 = this.City.GetLayerRectAtZoom(this.zoom.ConstrainedValue);
		float num = Mathf.Max(0f, layerRectAtZoom.width - layerRectAtZoom2.width) * 0.5f;
		this.x.Min = this.gestureBounds.center.x - num - this.AdditionalMarginBounds;
		this.x.Max = this.gestureBounds.center.x + num + this.AdditionalMarginBounds;
		float num2 = Mathf.Max(0f, layerRectAtZoom.height - layerRectAtZoom2.height) * 0.5f;
		this.y.Min = this.gestureBounds.center.y - num2 - this.AdditionalMarginBounds;
		this.y.Max = this.gestureBounds.center.y + num2 + this.AdditionalMarginBounds;
	}

	// Token: 0x17000585 RID: 1413
	// (get) Token: 0x0600131F RID: 4895 RVA: 0x0007107C File Offset: 0x0006F27C
	private Vector2 GestureAspectOffset
	{
		get
		{
			return new Vector2((1f - Main.Instance.AspectScale) * this.city.Origin.x * Futile.screen.width, (1f - Main.Instance.AspectScale) * this.city.Origin.y * Futile.screen.height / Main.Instance.AspectScale);
		}
	}

	// Token: 0x06001320 RID: 4896 RVA: 0x000710F4 File Offset: 0x0006F2F4
	private void SubmitScore()
	{
		Profile.Instance.RecordGame(this.City.Definition.Id, this.mode, this.Score, this.scoreController.PeakRollingScore, this.City.Clock.Day, (int)this.totalTime);
		Leaderboard.ScoreType scoreType = Leaderboard.ScoreType.Interim;
		if (this.overcrowdedStation != null)
		{
			scoreType = Leaderboard.ScoreType.GameOver;
		}
		Leaderboard leaderboard = this.City.Definition.GetLeaderboard(this.mode);
		if (leaderboard != null)
		{
			leaderboard.UploadScore(this.Score, this.City.Clock.Day, scoreType, false);
		}
		if (this.IsDailyChallenge)
		{
			if (this.dailyChallengeLeaderboard == null && DailyChallenge.Instance.Expiry == this.dailyChallengeExpiry)
			{
				this.dailyChallengeLeaderboard = DailyChallenge.Instance.CurrentLeaderboard;
			}
			if (this.dailyChallengeLeaderboard != null)
			{
				int expiry = DailyChallenge.Instance.Expiry;
				int num = this.dailyChallengeExpiry;
				if (expiry - num <= 86400)
				{
					DailyChallenge.Instance.SubmitScore(this.Score, this.City.Clock.Day, this.dailyChallengeLeaderboard, this.isFirstDailyChallengeAttempt);
				}
			}
		}
	}

	// Token: 0x06001321 RID: 4897 RVA: 0x00071210 File Offset: 0x0006F410
	private ITouchable GetTouchableAt(Vector2 touchPosition)
	{
		int num = 15;
		bool flag = true;
		if (this.assetBuilder.IsBuilding)
		{
			num = this.assetBuilder.TouchableType;
			flag = this.assetBuilder.FavourSelectedLine;
		}
		return this.city.GetTouchableAt(touchPosition, num, this.assetBuilder.IsBuilding, this.focusObject, flag, this.LineBuilder);
	}

	// Token: 0x06001322 RID: 4898 RVA: 0x0007126C File Offset: 0x0006F46C
	private void OnPulse(double pulseTime, int pulseStep, int pulseCount)
	{
		this.pulseTimes.Add(pulseTime);
		this.pulseSteps.Add(pulseCount);
	}

	// Token: 0x06001323 RID: 4899 RVA: 0x00071288 File Offset: 0x0006F488
	private void RecordStatistics()
	{
		this.statistics.SetStatistic(Statistic.TRIPS, (float)this.City.NewTripCount);
		this.statistics.SetStatistic(Statistic.TOTAL_TRIPS, (float)this.City.TripCount);
		this.statistics.SetStatistic(Statistic.IMPATIENT_PASSENGERS, (float)this.City.ImpatientPeepCount);
		this.statistics.SetStatistic(Statistic.TOTAL_PASSENGERS, (float)this.City.MaxPeepCount);
		this.statistics.SetStatistic(Statistic.TOTAL_STATIONS, (float)this.City.StationCount);
		this.statistics.SetStatistic(Statistic.TRACK_LENGTH, this.City.TrackLength * 0.15f);
		this.statistics.SetStatistic(Statistic.TOTAL_CAPACITY, (float)this.City.TotalCapacity);
		this.statistics.SetStatistic(Statistic.USED_CAPACITY, this.City.PassengersInTransit);
		int newTripCount = this.City.NewTripCount;
		if (newTripCount == 0)
		{
			this.statistics.SetStatistic(Statistic.AVERAGE_TRIP_DISTANCE, 0f);
			this.statistics.SetStatistic(Statistic.AVERAGE_NUM_TRANSFERS, 0f);
		}
		else
		{
			this.statistics.SetStatistic(Statistic.AVERAGE_TRIP_DISTANCE, this.City.TotalDistanceTravelled / (float)newTripCount * 0.15f);
			this.statistics.SetStatistic(Statistic.AVERAGE_NUM_TRANSFERS, (float)this.City.TotalNumTransfers / (float)newTripCount);
		}
		if (this.City.MaxPeepCount == 0)
		{
			this.statistics.SetStatistic(Statistic.AVERAGE_WAITING_TIME, 0f);
		}
		else
		{
			this.statistics.SetStatistic(Statistic.AVERAGE_WAITING_TIME, this.City.TotalWaitingTime / (float)this.City.MaxPeepCount);
		}
		this.City.ResetStatistics();
		if (this.screens.Length > 4)
		{
			StatisticsScreen statisticsScreen = this.screens[4] as StatisticsScreen;
			if (statisticsScreen != null)
			{
				statisticsScreen.RebuildGraphs();
			}
		}
	}

	// Token: 0x17000586 RID: 1414
	// (get) Token: 0x06001324 RID: 4900 RVA: 0x0007143A File Offset: 0x0006F63A
	public GameStatistics Statistics
	{
		get
		{
			return this.statistics;
		}
	}

	// Token: 0x06001325 RID: 4901 RVA: 0x00071442 File Offset: 0x0006F642
	public static StringId GameModeString(GameMode mode)
	{
		switch (mode)
		{
		case GameMode.CLASSIC:
			return StringId.CLASSIC;
		case GameMode.ZEN:
			return StringId.ZEN;
		case GameMode.EXTREME:
			return StringId.EXTREME;
		case GameMode.SANDBOX:
			return StringId.SANDBOX;
		default:
			return StringId.NONE;
		}
	}

	// Token: 0x17000587 RID: 1415
	// (get) Token: 0x06001326 RID: 4902 RVA: 0x00071475 File Offset: 0x0006F675
	public bool IsSchedulingAudioEvents
	{
		get
		{
			return this.sync.State > AudioSyncState.WaitForFirstPulse;
		}
	}

	// Token: 0x17000588 RID: 1416
	// (get) Token: 0x06001327 RID: 4903 RVA: 0x00071485 File Offset: 0x0006F685
	// (set) Token: 0x06001328 RID: 4904 RVA: 0x0007148D File Offset: 0x0006F68D
	public TimeScale ScheduledTimeScale
	{
		get
		{
			return this.scheduledTimeScale;
		}
		set
		{
			if (this.scheduledTimeScale == value)
			{
				return;
			}
			this.scheduledTimeScale = value;
			AudioSystem.Instance.ScheduledPulseTimeScale = value;
		}
	}

	// Token: 0x06001329 RID: 4905 RVA: 0x000714AC File Offset: 0x0006F6AC
	private void ScheduleAudioEvents(TimeInterval time)
	{
		if (time.IsPaused)
		{
			return;
		}
		float num = time.Scale.ScaleTime(AudioSystem.Instance.PulseLatency);
		int num2 = Mathf.FloorToInt(this.City.Clock.GetAbsoluteHour(num));
		while (this.lastHourScheduled < num2)
		{
			this.lastHourScheduled++;
			this.HudScreen.AssetPanel.ScheduleAudioEvents(num);
			int num3 = this.lastHourScheduled / 24;
			int num4 = num3 / 7;
			bool flag = num3 - num4 * 7 == 0 && this.lastHourScheduled % 24 == 0;
			if (!this.City.Clock.IsPaused && flag && this.lastWeekAwardsProcessed < num4)
			{
				if (!this.AreAwardsBasedOnMilestones && this.AreAssetsEnabled && !this.HasInfiniteAssets)
				{
					if (this.City.Definition.IsUgc && this.City.Definition.CustomUpgradeDefinitions != null)
					{
						this.pendingAssetCount += Mathf.Max(1, this.City.Definition.CustomUpgradeDefinitions.Count - 1);
					}
					else
					{
						this.pendingAssetCount++;
					}
				}
				this.lastWeekAwardsProcessed = num4;
			}
			if (this.isLocked)
			{
				return;
			}
			if (this.DoStationsOvercrowd && this.overcrowdedStation == null)
			{
				this.overcrowdedStation = this.City.OvercrowdedStation;
				if (this.overcrowdedStation != null && this.Mode != GameMode.FAQ)
				{
					global::Metro.Debug.Log("Station overflow; game over at station {0}", new object[] { this.overcrowdedStation.Type });
					this.overcrowdedStation.AreEmbarksAllowed = false;
					this.tipSystem.HandleGameOver();
					this.lineBuilder.HandleGameOver();
					this.assetBuilder.HandleGameOver();
					for (int i = 0; i < this.screens.Length; i++)
					{
						global::UI.Screen screen = this.screens[i];
						if (screen != null)
						{
							screen.HandleGameOver();
						}
					}
					this.scheduledScreen = GameScreen.GameOver;
					AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateStationEvent(AudioSystem.Instance.DspTime, AudioEventType.GameOver, this.overcrowdedStation, StationType.NONE));
					if (this.DoesAllowMovies)
					{
						this.movie.AddFrame(this.City, this.city.Clock.Time);
					}
				}
			}
			if (!this.isLocked && !this.lineBuilder.IsBuilding && !this.assetBuilder.IsBuilding && this.scheduledScreen == GameScreen.None && this.pendingAssetCount > 0)
			{
				AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateEvent(AudioSystem.Instance.DspTime, AudioEventType.NewAsset, this.City.Clock, 0.5f, 1f, null, -1f));
				this.scheduledScreen = GameScreen.NewAsset;
			}
		}
		this.City.ScheduleAudioEvents(num);
	}

	// Token: 0x17000589 RID: 1417
	// (get) Token: 0x0600132A RID: 4906 RVA: 0x00071781 File Offset: 0x0006F981
	public Vector2 TouchOffset
	{
		get
		{
			return new Vector2(25f, 50f);
		}
	}

	// Token: 0x04000AC8 RID: 2760
	private TimeInterval time = new TimeInterval();

	// Token: 0x04000AC9 RID: 2761
	private City city;

	// Token: 0x04000ACA RID: 2762
	private GameMode mode;

	// Token: 0x04000ACB RID: 2763
	private GameMode originalMode;

	// Token: 0x04000ACD RID: 2765
	private Leaderboard dailyChallengeLeaderboard;

	// Token: 0x04000ACE RID: 2766
	private int dailyChallengeExpiry;

	// Token: 0x04000ACF RID: 2767
	private bool isFirstDailyChallengeAttempt;

	// Token: 0x04000AD0 RID: 2768
	private Scenario scenario;

	// Token: 0x04000AD1 RID: 2769
	private Randomator randomator;

	// Token: 0x04000AD2 RID: 2770
	private int day;

	// Token: 0x04000AD3 RID: 2771
	private int week;

	// Token: 0x04000AD4 RID: 2772
	private GameLayer layer;

	// Token: 0x04000AD5 RID: 2773
	private LineBuilder lineBuilder;

	// Token: 0x04000AD6 RID: 2774
	private StationEditor stationEditor;

	// Token: 0x04000AD7 RID: 2775
	private ITouchable activeObject;

	// Token: 0x04000AD8 RID: 2776
	private ITouchable focusObject;

	// Token: 0x04000AD9 RID: 2777
	private ITouchable tappedObject;

	// Token: 0x04000ADA RID: 2778
	private float doubleTapTimer;

	// Token: 0x04000ADB RID: 2779
	private bool isCurrentTouchPen;

	// Token: 0x04000ADC RID: 2780
	private AssetBuilder assetBuilder;

	// Token: 0x04000ADD RID: 2781
	private AssetDatabase assetDatabase;

	// Token: 0x04000ADE RID: 2782
	private global::UI.Screen[] screens = new global::UI.Screen[12];

	// Token: 0x04000ADF RID: 2783
	private GameScreen currentScreen = GameScreen.None;

	// Token: 0x04000AE0 RID: 2784
	private GameScreen scheduledScreen = GameScreen.None;

	// Token: 0x04000AE1 RID: 2785
	private HudScreen hudScreen;

	// Token: 0x04000AE2 RID: 2786
	private bool isShowingAssetPanel;

	// Token: 0x04000AE3 RID: 2787
	private bool isSnappingAssetPanel;

	// Token: 0x04000AE4 RID: 2788
	private int lastHourScheduled = -1;

	// Token: 0x04000AE5 RID: 2789
	private int pendingAssetCount;

	// Token: 0x04000AE6 RID: 2790
	private int lastWeekAwardsProcessed = -1;

	// Token: 0x04000AE7 RID: 2791
	private List<AssetType> forcedUpgrades;

	// Token: 0x04000AE8 RID: 2792
	private TipSystem tipSystem;

	// Token: 0x04000AE9 RID: 2793
	private SpawnController spawnController;

	// Token: 0x04000AEA RID: 2794
	private InertialValue zoom = new InertialValue(0f, 1f, 0.5f);

	// Token: 0x04000AEB RID: 2795
	private bool reachedEndZoom;

	// Token: 0x04000AEC RID: 2796
	private float zoomStart = -1f;

	// Token: 0x04000AED RID: 2797
	private float zoomEnd = -1f;

	// Token: 0x04000AEE RID: 2798
	private float zoomStartTime = -1f;

	// Token: 0x04000AEF RID: 2799
	private float zoomEndTime = -1f;

	// Token: 0x04000AF0 RID: 2800
	private float zoomEarlyCoefficient;

	// Token: 0x04000AF1 RID: 2801
	private float zoomLateCoefficient;

	// Token: 0x04000AF2 RID: 2802
	private ScoreController scoreController;

	// Token: 0x04000AF3 RID: 2803
	private int nextMilestone;

	// Token: 0x04000AF4 RID: 2804
	private bool isOver;

	// Token: 0x04000AF5 RID: 2805
	private Station overcrowdedStation;

	// Token: 0x04000AF7 RID: 2807
	private bool isLocked;

	// Token: 0x04000AF8 RID: 2808
	private bool isPaused;

	// Token: 0x04000AF9 RID: 2809
	private bool hasPulsedSinceUnpause;

	// Token: 0x04000AFB RID: 2811
	private bool isDebuggingAudio;

	// Token: 0x04000AFC RID: 2812
	private bool isDebuggingPathfind;

	// Token: 0x04000AFD RID: 2813
	private bool isDebuggingLines;

	// Token: 0x04000AFE RID: 2814
	private bool isDebuggingStationService;

	// Token: 0x04000AFF RID: 2815
	private bool isDebuggingAchievements;

	// Token: 0x04000B00 RID: 2816
	private bool isDebuggingTrains;

	// Token: 0x04000B01 RID: 2817
	private bool isInvincible;

	// Token: 0x04000B02 RID: 2818
	private AudioSync sync = new AudioSync();

	// Token: 0x04000B03 RID: 2819
	private List<double> pulseTimes = new List<double>();

	// Token: 0x04000B04 RID: 2820
	private List<int> pulseSteps = new List<int>();

	// Token: 0x04000B05 RID: 2821
	private int nextPulseHour = -1;

	// Token: 0x04000B06 RID: 2822
	private TimeScale scheduledTimeScale = TimeScale.Single;

	// Token: 0x04000B07 RID: 2823
	private GameStatistics statistics = new GameStatistics();

	// Token: 0x04000B08 RID: 2824
	private int trackedDaysCount;

	// Token: 0x04000B09 RID: 2825
	private float totalTime;

	// Token: 0x04000B0A RID: 2826
	private int[][] restrictedAssetMinimum = new int[7][];

	// Token: 0x04000B0B RID: 2827
	private int[][] restrictedAssetMaximum = new int[7][];

	// Token: 0x04000B0C RID: 2828
	private HashSet<int> touches = new HashSet<int>();

	// Token: 0x04000B0D RID: 2829
	private Vector2 lastTouchPosition = Vector2.zero;

	// Token: 0x04000B0E RID: 2830
	private Vector2 firstTouchPosition = Vector2.zero;

	// Token: 0x04000B0F RID: 2831
	private Station ambiguouslyTouchedStation;

	// Token: 0x04000B10 RID: 2832
	private ITouchable pendingTouchedObject;

	// Token: 0x04000B11 RID: 2833
	private float pendingTouchMovement;

	// Token: 0x04000B12 RID: 2834
	private Vector2 pendingTouchOrigin;

	// Token: 0x04000B13 RID: 2835
	private Vector2 pendingTouchPosition;

	// Token: 0x04000B14 RID: 2836
	private const float TouchMovementThreshold = 5f;

	// Token: 0x04000B15 RID: 2837
	private Rect gestureBounds;

	// Token: 0x04000B16 RID: 2838
	private bool isGesturing;

	// Token: 0x04000B17 RID: 2839
	private bool hasGestureMoved;

	// Token: 0x04000B18 RID: 2840
	private bool isPanning;

	// Token: 0x04000B19 RID: 2841
	private bool isZooming;

	// Token: 0x04000B1A RID: 2842
	private bool isScrolling;

	// Token: 0x04000B1B RID: 2843
	private const float ScrollDamping = 100f;

	// Token: 0x04000B1C RID: 2844
	private float currentGestureStartTime;

	// Token: 0x04000B1D RID: 2845
	private float previousGestureLength = -1f;

	// Token: 0x04000B1E RID: 2846
	private float previousGestureEndTime = -1f;

	// Token: 0x04000B1F RID: 2847
	private static float DoubleTapLength = 0.25f;

	// Token: 0x04000B20 RID: 2848
	private static float DoubleTapGap = 0.5f;

	// Token: 0x04000B21 RID: 2849
	private InertialValue x = new InertialValue(0f, 0f, 150f);

	// Token: 0x04000B22 RID: 2850
	private InertialValue y = new InertialValue(0f, 0f, 150f);

	// Token: 0x04000B23 RID: 2851
	private bool isFocusing;

	// Token: 0x04000B24 RID: 2852
	private bool shouldReturnZoom;

	// Token: 0x04000B25 RID: 2853
	private float previousZoom;

	// Token: 0x04000B26 RID: 2854
	private Vector2 focusPoint;

	// Token: 0x04000B27 RID: 2855
	private float pinchZoomScreenDistance;

	// Token: 0x04000B28 RID: 2856
	private Vector2 gestureScreenCentre;

	// Token: 0x04000B29 RID: 2857
	private bool didDoubleTap;

	// Token: 0x04000B2A RID: 2858
	private bool didAction;

	// Token: 0x04000B2B RID: 2859
	private Vector2 rawOffsetAtStartOfGesture;

	// Token: 0x04000B2C RID: 2860
	private float rawZoomAtStartOfPinchZoom;

	// Token: 0x04000B2D RID: 2861
	private float constrainedZoomAtStartOfGesture;

	// Token: 0x04000B2E RID: 2862
	private TimelapseGif movie;

	// Token: 0x04000B2F RID: 2863
	private bool shownSigil;

	// Token: 0x04000B30 RID: 2864
	private string nextMapId;

	// Token: 0x04000B31 RID: 2865
	private string nextScenarioId;

	// Token: 0x04000B32 RID: 2866
	private float audioTimeScale = 1f;

	// Token: 0x04000B33 RID: 2867
	private const float MaxPulseDelta = 0.1f;

	// Token: 0x04000B34 RID: 2868
	private const float threshold = 0.06f;

	// Token: 0x04000B35 RID: 2869
	private float bufferDistance;

	// Token: 0x04000B36 RID: 2870
	private Vector2 scrollingDirection;

	// Token: 0x04000B37 RID: 2871
	private Vector2 cachePosition;

	// Token: 0x04000B38 RID: 2872
	private bool unpauseOnApplicationResumed;

	// Token: 0x04000B39 RID: 2873
	private bool hasTouchOffset;

	// Token: 0x04000B3A RID: 2874
	private bool hasMovedFinger;

	// Token: 0x04000B3B RID: 2875
	private AchievementDefinition activeAchievementModeDefinition;

	// Token: 0x04000B3C RID: 2876
	private Dictionary<AchievementDefinition, bool> achievementsAccomplishedThisGame = new Dictionary<AchievementDefinition, bool>();

	// Token: 0x04000B40 RID: 2880
	private bool wasPausedBeforeEditMode;

	// Token: 0x04000B41 RID: 2881
	private bool isEditModeActive;
}
