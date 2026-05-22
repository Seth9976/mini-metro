using System;
using System.Collections.Generic;
using System.Globalization;
using Metro;
using UI;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02000253 RID: 595
public class Main : MonoBehaviour
{
	// Token: 0x060019AA RID: 6570 RVA: 0x000AC664 File Offset: 0x000AA864
	private void Awake()
	{
		Main.instance = this;
		this.PreventCodeStripping();
		global::Metro.Debug.Awake();
		NativeExtensions.Start();
		bool flag = true;
		this.api = new RemoteApi(flag);
		this.AssignGraphicsProperties();
		foreach (string text in Environment.GetCommandLineArgs())
		{
			if (!(text == "-ignore-platform"))
			{
				if (text == "-ignore-profile")
				{
					Profile.Instance.IsIsolating = true;
				}
			}
			else
			{
				Profile.Instance.IsIgnoringPlatform = true;
			}
		}
		if (Main.IsMobile)
		{
			this.platformGroup = "mobile";
			if (Application.isEditor)
			{
				if ((float)global::UnityEngine.Screen.width / (float)global::UnityEngine.Screen.height > 1.55f)
				{
					this.traits = DeviceTraits.Phone;
				}
				else
				{
					this.traits = DeviceTraits.Tablet;
				}
			}
			else if (Application.platform == RuntimePlatform.IPhonePlayer)
			{
				this.traits = (SystemInfo.deviceModel.StartsWith("iPad") ? DeviceTraits.Tablet : DeviceTraits.Phone);
			}
			else
			{
				global::Metro.Debug.Log("Main: Approximating physical device size for {0}x{1} resolution at {2} DPI.", new object[]
				{
					global::UnityEngine.Screen.width,
					global::UnityEngine.Screen.height,
					global::UnityEngine.Screen.dpi
				});
				if (global::UnityEngine.Screen.dpi > 0f)
				{
					float num = Mathf.Sqrt((float)(global::UnityEngine.Screen.width * global::UnityEngine.Screen.width + global::UnityEngine.Screen.height * global::UnityEngine.Screen.height)) / global::UnityEngine.Screen.dpi;
					this.traits = ((num > 6f) ? DeviceTraits.Tablet : DeviceTraits.Phone);
					global::Metro.Debug.Log("Main: Approximate physical size is {0}\", adopting DeviceTraits.{1}.", new object[] { num, this.traits });
				}
				else
				{
					this.traits = DeviceTraits.Phone;
				}
			}
		}
		else
		{
			this.platformGroup = "desktop";
			this.traits = DeviceTraits.Desktop;
		}
		global::Metro.Debug.Log("Version: {0} ({1})", new object[]
		{
			global::Version.Timestamp,
			global::Version.Name
		});
		global::Metro.Debug.Log("Main: Starting platform.");
		this.platform = new SteamPlatform();
		if (this.platform == null)
		{
			this.platform = new DRMFreePlatform();
		}
		this.platform.Start();
		this.platform.SetRichPresenceString("Menu", true, "", 0);
		if (this.subscriptionPlatform == null)
		{
			this.subscriptionPlatform = new DefaultSubscriptionPlatform();
		}
		this.subscriptionPlatform.Start();
		this.dataPath = Application.dataPath;
		this.deeplink = new DeepLinkProcessor();
		this.Begin();
	}

	// Token: 0x060019AB RID: 6571 RVA: 0x000AC8C4 File Offset: 0x000AAAC4
	private void Begin()
	{
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		if (GoogleAnalytics.instance != null)
		{
			GoogleAnalytics.instance.Event("Start", string.Format("{0}", SystemInfo.operatingSystem), "", -1);
			GoogleAnalytics.instance.Event("Platform", "steam", "", -1);
		}
		global::Metro.Debug.Log("Main: Starting Futile.");
		LocaleDatabase.Instance.Load();
		this.fontDatabase = new FontDatabase();
		FutileParams futileParams = new FutileParams(true, true, false, false, true);
		futileParams.shouldLerpToNearestResolutionLevel = true;
		futileParams.AddResolutionLevel(800f, 0.78125f, 0.78125f, "800");
		futileParams.AddResolutionLevel(1024f, 1f, 1f, "sd");
		futileParams.AddResolutionLevel(1200f, 1.171875f, 1.171875f, "1200");
		futileParams.AddResolutionLevel(1440f, 1.40625f, 1.40625f, "1440");
		futileParams.AddResolutionLevel(2048f, 2f, 2f, "hd");
		futileParams.AddResolutionLevel(2133f, 2.0830078f, 2.0830078f, "2133");
		futileParams.AddResolutionLevel(2400f, 2.34375f, 2.34375f, "2400");
		futileParams.backgroundColor = Color.white;
		futileParams.origin = new Vector2(0.5f, 0.5f);
		Futile.instance.Init(futileParams);
		Futile.screen.SignalResize += this.ScreenResizeDelegate;
		this.ConfigureResolution((int)Futile.screen.width, (int)Futile.screen.height);
		List<string> ugcPaths = this.platform.GetUgcPaths();
		global::Metro.Debug.Log("Main: DSP time: {0}", new object[] { AudioSettings.dspTime });
		AudioSystem.Instance.Start(AudioSettings.dspTime > 0.0);
		if (this.platform.SupportsUgc())
		{
			AudioSystem.Instance.Database.LoadUgc(ugcPaths);
		}
		Futile.atlasManager.LoadAtlas("Atlases/sprites", TextureFormat.Alpha8, true);
		Futile.atlasManager.LoadImage("Atlases/vignette", false);
		Futile.atlasManager.LoadImage("Atlases/NZoA_BlackText", false);
		Futile.atlasManager.LoadImage("Atlases/NZoA_WhiteText", false);
		if (Main.HasLoadingScreen)
		{
			Futile.atlasManager.LoadImage("Atlases/loading", false);
		}
		this.scene = new Scene();
		ThemeDatabase.Instance.Load();
		if (this.platform.SupportsUgc())
		{
			ThemeDatabase.Instance.LoadUgc(ugcPaths);
			TrainDatabase.InstantiateWithUgc(ugcPaths);
		}
		CityDatabase.Instance.Load(true);
		if (this.platform.SupportsUgc())
		{
			CityDatabase.Instance.LoadUgc(ugcPaths);
		}
		if (this.platform.SupportsUgc())
		{
			AudioSystem.Instance.Database.LoadUgc(ugcPaths);
		}
		AchievementDatabase.Instance.Load();
		if (this.platform.SupportsUgc())
		{
			AchievementDatabase.Instance.LoadUgc(ugcPaths);
		}
		ScenarioDatabase.Instance.Load();
		ChallengeDatabase.Instance.Load();
		Profile.Instance.LoadLocal();
		Profile.Instance.LoadRoaming();
		this.platform.RetroactivelyAwardScoreAchievements();
		this.platform.Update();
		global::Metro.Debug.Log("DailyChallenge: Loading challenge from Main.Start().");
		DailyChallenge.Instance.LoadChallenge();
		MessageSystem.Instance.LoadMessages();
		Futile.instance.SignalUpdate += this.FutileUpdate;
		Futile.instance.SignalLateUpdate += this.FutileLateUpdate;
		this.postFx = new PostFx();
		this.clearSprite = new FClearSprite();
		this.deeplink.Start();
		if (this.controller == null && this.deeplink.hasChallengeToUse)
		{
			this.StartMenu(null);
		}
		float realtimeSinceStartup2 = Time.realtimeSinceStartup;
		if (this.controller == null)
		{
			if ((!Platform.Instance.SupportsAntiAddictionProfiles || Profile.Instance.ActiveAaProfile != null) && Main.AreGamesArchivedOnLostFocus && Profile.Instance.LocalSavedGame != null)
			{
				Game game = null;
				try
				{
					game = new Game(Profile.Instance.LocalSavedGame, true);
				}
				catch (Exception ex)
				{
					global::Metro.Debug.LogWarning("Main: Failed to unarchive game.\n{0}", new object[] { ex });
					game = null;
				}
				Profile.Instance.LocalSavedGame = null;
				if (game != null)
				{
					this.StartGame(game);
				}
			}
			if (this.controller == null)
			{
				if (Main.HasLoadingScreen)
				{
					this.StartMenu(null);
				}
				else if (Main.IsDemo)
				{
					this.StartGame(GameMode.CLASSIC, null, CityDatabase.Instance["london"]);
				}
				else if (Platform.Instance.SupportsAntiAddictionProfiles && Profile.Instance.ActiveAaProfile == null)
				{
					this.StartMenu(null);
				}
				else if (!Profile.Instance.HasPlayedTutorial || Main.IsRetailDemo)
				{
					this.StartGame(GameMode.CLASSIC, ScenarioDatabase.Instance["tutorial"], CityDatabase.Instance["tutorial"]);
				}
				else
				{
					this.StartMenu(null);
				}
			}
		}
		Platform.Instance.SignalAaAsyncFunctionStart += this.HandleAaAsyncFunctionStart;
		Platform.Instance.SignalAaAsyncFunctionEnd += this.HandleAaAsyncFunctionEnd;
		Platform.Instance.SignalAaTimeLimitReached += this.HandleAaTimeLimitReached;
		Platform.Instance.SignalAaProfileCreated += this.HandleNewAaProfileCreate;
		Platform.Instance.SignalAaProfileLogin += this.HandleAaProfileLogin;
		Platform.Instance.SignalAaProfileEdit += this.HandleAaProfileEdit;
		this.deeplink.ChallengeActivated += this.HandleChallengeActived;
		float realtimeSinceStartup3 = Time.realtimeSinceStartup;
		global::Metro.Debug.Log("Main: Controller started in {0}s.", new object[] { realtimeSinceStartup3 - realtimeSinceStartup2 });
		global::Metro.Debug.Log("Main: Startup complete in {0}s.", new object[] { realtimeSinceStartup3 - realtimeSinceStartup });
	}

	// Token: 0x060019AC RID: 6572 RVA: 0x000ACEA8 File Offset: 0x000AB0A8
	private void HandleAaAsyncFunctionStart(Platform platform)
	{
		if (this.controller is MenuController)
		{
			((MenuController)this.controller).HandleAaAsyncFunctionStart();
		}
	}

	// Token: 0x060019AD RID: 6573 RVA: 0x000ACEC7 File Offset: 0x000AB0C7
	private void HandleAaAsyncFunctionEnd(Platform platform)
	{
		if (this.controller is MenuController)
		{
			((MenuController)this.controller).HandleAaAsyncFunctionEnd();
		}
	}

	// Token: 0x060019AE RID: 6574 RVA: 0x000ACEE6 File Offset: 0x000AB0E6
	private void HandleAaTimeLimitReached(Platform platform)
	{
		if (this.IsInGame)
		{
			((GameController)this.controller).HandleAaTimeLimitReached();
		}
	}

	// Token: 0x060019AF RID: 6575 RVA: 0x000ACF00 File Offset: 0x000AB100
	private void HandleNewAaProfileCreate(Platform platform)
	{
		if (this.controller is MenuController)
		{
			((MenuController)this.controller).HandleNewAaProfileCreate();
		}
	}

	// Token: 0x060019B0 RID: 6576 RVA: 0x000ACF1F File Offset: 0x000AB11F
	private void HandleAaProfileLogin(Platform platform)
	{
		if (this.controller is MenuController)
		{
			((MenuController)this.controller).HandleAaProfileLogin();
		}
	}

	// Token: 0x060019B1 RID: 6577 RVA: 0x000ACF3E File Offset: 0x000AB13E
	private void HandleAaProfileEdit(Platform platform)
	{
		if (this.controller is MenuController)
		{
			((MenuController)this.controller).HandleAaProfileEdit();
		}
	}

	// Token: 0x060019B2 RID: 6578 RVA: 0x000ACF5D File Offset: 0x000AB15D
	private void HandleChallengeActived(ChallengeDatabase.ChallengeDefinition challenge)
	{
		if (this.controller != null)
		{
			this.controller.HandleChallengeActivated(challenge);
		}
	}

	// Token: 0x060019B3 RID: 6579 RVA: 0x000ACF73 File Offset: 0x000AB173
	public void Exit()
	{
		if (AudioSystem.Instance.IsRunning)
		{
			if (!this.isExitScheduled)
			{
				AudioSystem.Instance.Stop();
				this.exitTimer = 0.1f;
				this.isExitScheduled = true;
				return;
			}
		}
		else
		{
			Application.Quit();
		}
	}

	// Token: 0x060019B4 RID: 6580 RVA: 0x000ACFAB File Offset: 0x000AB1AB
	public void OnApplicationFocus(bool hasFocus)
	{
		if (this.controller != null && !hasFocus)
		{
			this.controller.HandleApplicationLostFocus();
		}
	}

	// Token: 0x060019B5 RID: 6581 RVA: 0x000ACFC4 File Offset: 0x000AB1C4
	public void OnApplicationPause(bool isPaused)
	{
		if (this.controller != null)
		{
			if (isPaused)
			{
				this.controller.HandleApplicationPaused();
			}
			else
			{
				this.controller.HandleApplicationResumed();
			}
			if (!isPaused && Profile.Instance.LocalSavedGame != null && Profile.Instance.LocalSavedGame.Motive == GameArchiveMotive.AppDeactivated)
			{
				Profile.Instance.LocalSavedGame = null;
			}
		}
		if (Platform.Instance != null)
		{
			Platform.Instance.OnActiveChange(!isPaused);
		}
	}

	// Token: 0x060019B6 RID: 6582 RVA: 0x000AD035 File Offset: 0x000AB235
	public void OnApplicationQuit()
	{
		global::Metro.Debug.Log("Main.OnApplicationQuit().");
	}

	// Token: 0x060019B7 RID: 6583 RVA: 0x000AD041 File Offset: 0x000AB241
	public void OnMemoryWarning(string message)
	{
		global::Metro.Debug.Log("Main.OnMemoryWarning().");
		this.receivedMemoryWarning = true;
	}

	// Token: 0x170006EF RID: 1775
	// (get) Token: 0x060019B8 RID: 6584 RVA: 0x000AD054 File Offset: 0x000AB254
	public bool HasReceievedMemoryWarning
	{
		get
		{
			return this.receivedMemoryWarning;
		}
	}

	// Token: 0x060019B9 RID: 6585 RVA: 0x000AD05C File Offset: 0x000AB25C
	public void FutileUpdate()
	{
		if (Profile.Instance.FxSupport == FxSupport.Testing)
		{
			global::Metro.Debug.Log("Main: Assuming BlurEffect is supported, frame {0}", new object[] { Time.frameCount });
			Profile.Instance.FxSupport = FxSupport.Supported;
		}
		float deltaTime = Time.deltaTime;
		this.api.Update(deltaTime);
		AudioSystem.Instance.Update(deltaTime);
		this.ClearSprite.Update();
		if (this.isExitScheduled)
		{
			this.exitTimer -= deltaTime;
			if (this.exitTimer <= 0f)
			{
				if (!this.platform.CanStop && -this.exitTimer < 10f)
				{
					global::Metro.Debug.Log("Waiting for platform to allow us to stop. {0}s overdue.", new object[] { -this.exitTimer });
					return;
				}
				this.platform.Stop();
				PlayerPrefs.Save();
				Application.Quit();
			}
			return;
		}
		DailyChallenge.Instance.Update(deltaTime);
		if (this.resolutionChange != null)
		{
			this.resolutionChange.Update();
			if (this.resolutionChange.HasChanged)
			{
				Profile.Instance.ScreenWidth = this.resolutionChange.Width;
				Profile.Instance.ScreenHeight = this.resolutionChange.Height;
				Profile.Instance.IsScreenWindowed = !this.resolutionChange.IsFullscreen;
				Profile.Instance.DisplayIndex = NativeExtensions.getActiveDisplayIndex();
				Profile.Instance.SaveLocal();
				if (this.resolutionChange.DidResolutionChange)
				{
					this.HandleResolutionChanged(this.resolutionChange.Width, this.resolutionChange.Height);
				}
				this.resolutionChange = null;
				this.postFx.Blackout = false;
			}
		}
		else if (!NativeExtensions.getWindowMoving() && !Main.IsMobile)
		{
			int activeDisplayIndex = NativeExtensions.getActiveDisplayIndex();
			if (activeDisplayIndex >= 0 && activeDisplayIndex != Profile.Instance.DisplayIndex)
			{
				Profile.Instance.DisplayIndex = activeDisplayIndex;
				this.SetResolution(Profile.Instance.ScreenWidth, Profile.Instance.ScreenHeight, !Profile.Instance.IsScreenWindowed, activeDisplayIndex);
			}
		}
		if (this.controller != null)
		{
			this.controller.Update(deltaTime);
		}
		this.SubscriptionPlatform.Update();
		if ((Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl)) && !Platform.Instance.HasOverlay && (this.cursorPulseTween == null || this.cursorPulseTween.state == GoTweenState.Complete))
		{
			if (this.cursorPulseSprite == null)
			{
				this.cursorPulseSprite = new FInstancedGeoSprite(GeoFactory.Instance.UnitCircle, Main.Instance.Scene.PointerPartitionId, 1, FInstancedGeoShader.Standard);
				this.cursorPulseSprite.color = global::UI.Constants.ERROR_RED;
				Main.Instance.Scene.OverlayStage.AddChild(this.cursorPulseSprite);
			}
			this.cursorPulseSprite.scale = 1f;
			this.cursorPulseSprite.alpha = 155;
			this.cursorPulseSprite.SetPosition(Futile.touchManager.MouseToFutile(Input.mousePosition, true));
			GoTweenFlow goTweenFlow = new GoTweenFlow();
			goTweenFlow.insert(0f, new GoTween(this.cursorPulseSprite, 0.8f, new GoTweenConfig().floatProp("scale", 128f, false).setEaseType(GoEaseType.ExpoOut), null));
			goTweenFlow.insert(0f, new GoTween(this.cursorPulseSprite, 0.8f, new GoTweenConfig().intProp("alpha", 0, false).setEaseType(GoEaseType.CubicOut), null));
			goTweenFlow.play();
			this.cursorPulseTween = goTweenFlow;
		}
		MessageSystem.Instance.Update(deltaTime);
		NotificationSystem.Instance.Update(deltaTime);
		this.diagnosticsTimer -= deltaTime;
		if (this.diagnosticsTimer <= 0f)
		{
			this.diagnosticsTimer = 60f;
			global::Metro.Debug.Log("RAM: {0}MiB", new object[] { GC.GetTotalMemory(false) / 1048576L });
			FTriangleRenderLayer.PruneMeshPool();
			FQuadRenderLayer.PruneMeshPool();
			AudioDataBank.PruneSampleBuffers();
		}
		this.gcTimer -= deltaTime;
		if (this.gcTimer <= 0f)
		{
			this.ForceGarbageCollection();
		}
		ButtonContext.ClearHandledKeys();
	}

	// Token: 0x060019BA RID: 6586 RVA: 0x000AD472 File Offset: 0x000AB672
	public void FutileLateUpdate()
	{
		if (this.controller != null)
		{
			this.controller.LateUpdate(Time.deltaTime);
		}
	}

	// Token: 0x060019BB RID: 6587 RVA: 0x000AD48C File Offset: 0x000AB68C
	public void FixedUpdate()
	{
		this.platform.Update();
		if (this.controller != null)
		{
			this.controller.FixedUpdate(Time.deltaTime);
		}
	}

	// Token: 0x060019BC RID: 6588 RVA: 0x000AD4B1 File Offset: 0x000AB6B1
	private void AssignGraphicsProperties()
	{
		if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.OpenGLES2)
		{
			this.graphicsProperties |= DeviceGraphicsProperties.FastMemoryAccess;
			return;
		}
		this.graphicsProperties |= DeviceGraphicsProperties.FastMemoryAccess;
	}

	// Token: 0x060019BD RID: 6589 RVA: 0x000AD4D8 File Offset: 0x000AB6D8
	public void StartGame(GameMode mode, ScenarioDefinition scenarioDefinition, CityDefinition cityDefinition)
	{
		this.ReleaseController();
		this.controller = new GameController(mode, scenarioDefinition, cityDefinition);
	}

	// Token: 0x060019BE RID: 6590 RVA: 0x000AD4EE File Offset: 0x000AB6EE
	public void StartGame(Game game)
	{
		this.ReleaseController();
		this.controller = new GameController(game);
	}

	// Token: 0x060019BF RID: 6591 RVA: 0x000AD502 File Offset: 0x000AB702
	public void StartMenu(Game game = null)
	{
		this.ReleaseController();
		this.controller = new MenuController(game);
	}

	// Token: 0x170006F0 RID: 1776
	// (get) Token: 0x060019C0 RID: 6592 RVA: 0x000AD516 File Offset: 0x000AB716
	public bool IsInGame
	{
		get
		{
			return this.controller != null && this.controller is GameController;
		}
	}

	// Token: 0x060019C1 RID: 6593 RVA: 0x000AD530 File Offset: 0x000AB730
	public void SetResolution(int width, int height, bool fullscreen, int display)
	{
		global::Metro.Debug.Log("Setting resolution to {0}x{1} {2} on display {3}.", new object[]
		{
			width,
			height,
			fullscreen ? "fullscreen" : "windowed",
			display
		});
		this.resolutionChange = new ResolutionChange(width, height, fullscreen, display);
		this.postFx.Blackout = true;
	}

	// Token: 0x060019C2 RID: 6594 RVA: 0x000AD597 File Offset: 0x000AB797
	public void ForceGarbageCollection()
	{
		Futile.instance.ForceGarbageCollectionNextUpdate();
		this.gcTimer = 300f;
	}

	// Token: 0x060019C3 RID: 6595 RVA: 0x000AD5AE File Offset: 0x000AB7AE
	public void HandleThemeChanged()
	{
		if (this.controller != null)
		{
			this.controller.HandleThemeChanged();
		}
	}

	// Token: 0x060019C4 RID: 6596 RVA: 0x000AD5C3 File Offset: 0x000AB7C3
	public void HandleProfileChanged()
	{
		if (this.controller != null)
		{
			this.controller.HandleProfileChanged();
		}
	}

	// Token: 0x060019C5 RID: 6597 RVA: 0x000AD5D8 File Offset: 0x000AB7D8
	public void HandleSavedGamesChanged()
	{
		if (this.controller != null)
		{
			this.controller.HandleGameArchivesChanged();
		}
	}

	// Token: 0x060019C6 RID: 6598 RVA: 0x000AD5ED File Offset: 0x000AB7ED
	public void ScreenResizeDelegate(bool wasResizedDueToOrientationChange)
	{
		if (wasResizedDueToOrientationChange)
		{
			this.HandleOrientationChanged();
		}
	}

	// Token: 0x060019C7 RID: 6599 RVA: 0x000AD5F8 File Offset: 0x000AB7F8
	public void HandleOrientationChanged()
	{
		if (this.controller != null)
		{
			this.controller.HandleOrientationChanged();
		}
		if (this.postFx != null)
		{
			this.postFx.HandleResolutionChanged((int)Futile.screen.pixelWidth, (int)Futile.screen.pixelHeight);
		}
	}

	// Token: 0x060019C8 RID: 6600 RVA: 0x000AD636 File Offset: 0x000AB836
	public void HandleResolutionChanged(int width, int height)
	{
		Futile.instance.Resize(width, height);
		this.ConfigureResolution(width, height);
		GeoFactory.Instance.HandleResolutionChanged();
		if (this.controller != null)
		{
			this.controller.HandleResolutionChanged(width, height);
		}
		this.clearSprite.HandleResolutionChanged();
	}

	// Token: 0x060019C9 RID: 6601 RVA: 0x000AD678 File Offset: 0x000AB878
	public void ConfigureResolution(int width, int height)
	{
		if (this.postFx != null)
		{
			this.postFx.HandleResolutionChanged(width, height);
		}
		global::Metro.Debug.Log("Main: resourceSuffix = {0}", new object[] { Futile.resourceSuffix });
		this.aspectRatio = Futile.screen.width / Futile.screen.height;
		if (this.aspectRatio > Main.DefaultAspectRatio)
		{
			this.aspectScale = Futile.screen.pixelHeight / 768f;
		}
		else
		{
			this.aspectScale = Futile.screen.pixelWidth / 1024f;
		}
		this.aspectScale *= Futile.displayScaleInverse;
		global::Constants.CIRCLE_RESOLUTION = (int)(32f * Mathf.Max(1f, Futile.displayScale));
		this.fontDatabase.LoadFonts();
	}

	// Token: 0x170006F1 RID: 1777
	// (get) Token: 0x060019CA RID: 6602 RVA: 0x000AD740 File Offset: 0x000AB940
	public string ApplicationDataPath
	{
		get
		{
			return this.dataPath;
		}
	}

	// Token: 0x170006F2 RID: 1778
	// (get) Token: 0x060019CB RID: 6603 RVA: 0x000AD748 File Offset: 0x000AB948
	public DeviceTraits DeviceTraits
	{
		get
		{
			return this.traits;
		}
	}

	// Token: 0x170006F3 RID: 1779
	// (get) Token: 0x060019CC RID: 6604 RVA: 0x000AD750 File Offset: 0x000AB950
	public DeviceGraphicsProperties DeviceGraphicsProperties
	{
		get
		{
			return this.graphicsProperties;
		}
	}

	// Token: 0x170006F4 RID: 1780
	// (get) Token: 0x060019CD RID: 6605 RVA: 0x000AD758 File Offset: 0x000AB958
	public string PlatformGroup
	{
		get
		{
			return this.platformGroup;
		}
	}

	// Token: 0x170006F5 RID: 1781
	// (get) Token: 0x060019CE RID: 6606 RVA: 0x000AD760 File Offset: 0x000AB960
	public float AspectRatio
	{
		get
		{
			return this.aspectRatio;
		}
	}

	// Token: 0x170006F6 RID: 1782
	// (get) Token: 0x060019CF RID: 6607 RVA: 0x000AD768 File Offset: 0x000AB968
	public static float DefaultAspectRatio
	{
		get
		{
			return 1.3333334f;
		}
	}

	// Token: 0x170006F7 RID: 1783
	// (get) Token: 0x060019D0 RID: 6608 RVA: 0x000AD76F File Offset: 0x000AB96F
	public static float AspectRatioDelta
	{
		get
		{
			if (Main.aspectDelta == -1f)
			{
				Main.aspectDelta = 1f;
			}
			return Main.aspectDelta;
		}
	}

	// Token: 0x170006F8 RID: 1784
	// (get) Token: 0x060019D1 RID: 6609 RVA: 0x000AD78C File Offset: 0x000AB98C
	public float AspectScale
	{
		get
		{
			return this.aspectScale;
		}
	}

	// Token: 0x170006F9 RID: 1785
	// (get) Token: 0x060019D2 RID: 6610 RVA: 0x000AD794 File Offset: 0x000AB994
	public SubscriptionPlatform SubscriptionPlatform
	{
		get
		{
			return this.subscriptionPlatform;
		}
	}

	// Token: 0x170006FA RID: 1786
	// (get) Token: 0x060019D3 RID: 6611 RVA: 0x000AD79C File Offset: 0x000AB99C
	public Scene Scene
	{
		get
		{
			return this.scene;
		}
	}

	// Token: 0x170006FB RID: 1787
	// (get) Token: 0x060019D4 RID: 6612 RVA: 0x000AD7A4 File Offset: 0x000AB9A4
	public FClearSprite ClearSprite
	{
		get
		{
			return this.clearSprite;
		}
	}

	// Token: 0x170006FC RID: 1788
	// (get) Token: 0x060019D5 RID: 6613 RVA: 0x000AD7AC File Offset: 0x000AB9AC
	public PostFx PostFx
	{
		get
		{
			return this.postFx;
		}
	}

	// Token: 0x170006FD RID: 1789
	// (get) Token: 0x060019D6 RID: 6614 RVA: 0x000AD7B4 File Offset: 0x000AB9B4
	public RemoteApi RemoteApi
	{
		get
		{
			return this.api;
		}
	}

	// Token: 0x170006FE RID: 1790
	// (get) Token: 0x060019D7 RID: 6615 RVA: 0x00003D18 File Offset: 0x00001F18
	public static bool IsExpo
	{
		get
		{
			return false;
		}
	}

	// Token: 0x170006FF RID: 1791
	// (get) Token: 0x060019D8 RID: 6616 RVA: 0x00003D18 File Offset: 0x00001F18
	public static bool IsExhibition
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000700 RID: 1792
	// (get) Token: 0x060019D9 RID: 6617 RVA: 0x00003D18 File Offset: 0x00001F18
	public static bool IsDemo
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000701 RID: 1793
	// (get) Token: 0x060019DA RID: 6618 RVA: 0x00003D18 File Offset: 0x00001F18
	public static bool IsRetailDemo
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000702 RID: 1794
	// (get) Token: 0x060019DB RID: 6619 RVA: 0x000AD7BC File Offset: 0x000AB9BC
	public static bool IsTouch
	{
		get
		{
			return Main.IsMobile;
		}
	}

	// Token: 0x17000703 RID: 1795
	// (get) Token: 0x060019DC RID: 6620 RVA: 0x00003D18 File Offset: 0x00001F18
	public static bool IsMobile
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000704 RID: 1796
	// (get) Token: 0x060019DD RID: 6621 RVA: 0x000AD7C3 File Offset: 0x000AB9C3
	public bool IsTablet
	{
		get
		{
			return Main.IsMobile && (this.traits & DeviceTraits.Tablet) == DeviceTraits.Tablet;
		}
	}

	// Token: 0x17000705 RID: 1797
	// (get) Token: 0x060019DE RID: 6622 RVA: 0x000AD7D9 File Offset: 0x000AB9D9
	public static bool SupportsPressureTouch
	{
		get
		{
			return Main.IsMobile && Input.touchPressureSupported;
		}
	}

	// Token: 0x17000706 RID: 1798
	// (get) Token: 0x060019DF RID: 6623 RVA: 0x000AD7BC File Offset: 0x000AB9BC
	public static bool HasLoadingScreen
	{
		get
		{
			return Main.IsMobile;
		}
	}

	// Token: 0x17000707 RID: 1799
	// (get) Token: 0x060019E0 RID: 6624 RVA: 0x000AD7BC File Offset: 0x000AB9BC
	public static bool AreGamesArchivedOnLostFocus
	{
		get
		{
			return Main.IsMobile;
		}
	}

	// Token: 0x17000708 RID: 1800
	// (get) Token: 0x060019E1 RID: 6625 RVA: 0x0000F230 File Offset: 0x0000D430
	public static bool AreGamesArchivedOnExit
	{
		get
		{
			return true;
		}
	}

	// Token: 0x060019E2 RID: 6626 RVA: 0x000AD7E9 File Offset: 0x000AB9E9
	public static bool IsModeSupported(GameMode mode)
	{
		return !Main.IsRetailDemo || mode == GameMode.CLASSIC;
	}

	// Token: 0x17000709 RID: 1801
	// (get) Token: 0x060019E3 RID: 6627 RVA: 0x0000F230 File Offset: 0x0000D430
	public static bool IsLocaleSettingManual
	{
		get
		{
			return true;
		}
	}

	// Token: 0x1700070A RID: 1802
	// (get) Token: 0x060019E4 RID: 6628 RVA: 0x000AD7F8 File Offset: 0x000AB9F8
	public static bool IsBuilding
	{
		get
		{
			return Futile.instance == null;
		}
	}

	// Token: 0x1700070B RID: 1803
	// (get) Token: 0x060019E5 RID: 6629 RVA: 0x000AD805 File Offset: 0x000ABA05
	public static Main Instance
	{
		get
		{
			return Main.instance;
		}
	}

	// Token: 0x1700070C RID: 1804
	// (get) Token: 0x060019E6 RID: 6630 RVA: 0x000AD80C File Offset: 0x000ABA0C
	public DeepLinkProcessor DeepLink
	{
		get
		{
			return this.deeplink;
		}
	}

	// Token: 0x1700070D RID: 1805
	// (get) Token: 0x060019E7 RID: 6631 RVA: 0x000AD814 File Offset: 0x000ABA14
	public static int CurrentTimestamp
	{
		get
		{
			return Main.ConvertDateTimeToSecondsSinceUnixEpoch(DateTime.UtcNow);
		}
	}

	// Token: 0x060019E8 RID: 6632 RVA: 0x000AD820 File Offset: 0x000ABA20
	public static int ConvertDateTimeToSecondsSinceUnixEpoch(DateTime dateTime)
	{
		return (int)((dateTime.Ticks - 621355968000000000L) / 10000000L);
	}

	// Token: 0x060019E9 RID: 6633 RVA: 0x000AD83B File Offset: 0x000ABA3B
	private void ReleaseController()
	{
		if (this.controller != null)
		{
			this.controller.Release();
			this.controller = null;
		}
	}

	// Token: 0x060019EA RID: 6634 RVA: 0x000AD858 File Offset: 0x000ABA58
	private void PreventCodeStripping()
	{
		if (!Main._preventCodeStripping)
		{
			return;
		}
		this._calendars = new List<Calendar>();
		this._calendars.Add(new ChineseLunisolarCalendar());
		this._calendars.Add(new JapaneseLunisolarCalendar());
		this._calendars.Add(new KoreanLunisolarCalendar());
		this._calendars.Add(new TaiwanLunisolarCalendar());
		this._calendars.Add(new GregorianCalendar());
		this._calendars.Add(new HebrewCalendar());
		this._calendars.Add(new HijriCalendar());
		this._calendars.Add(new JapaneseCalendar());
		this._calendars.Add(new JulianCalendar());
		this._calendars.Add(new KoreanCalendar());
		this._calendars.Add(new PersianCalendar());
		this._calendars.Add(new TaiwanCalendar());
		this._calendars.Add(new ThaiBuddhistCalendar());
		this._calendars.Add(new UmAlQuraCalendar());
		foreach (Calendar calendar in this._calendars)
		{
			global::UnityEngine.Debug.LogFormat("Prevented code-stripping of {0}.", new object[] { calendar });
		}
	}

	// Token: 0x040011A0 RID: 4512
	private string platformGroup;

	// Token: 0x040011A1 RID: 4513
	private DeviceTraits traits;

	// Token: 0x040011A2 RID: 4514
	private DeviceGraphicsProperties graphicsProperties;

	// Token: 0x040011A3 RID: 4515
	private RemoteApi api;

	// Token: 0x040011A4 RID: 4516
	private Scene scene;

	// Token: 0x040011A5 RID: 4517
	private PostFx postFx;

	// Token: 0x040011A6 RID: 4518
	private FClearSprite clearSprite;

	// Token: 0x040011A7 RID: 4519
	private IController controller;

	// Token: 0x040011A8 RID: 4520
	private Platform platform;

	// Token: 0x040011A9 RID: 4521
	private SubscriptionPlatform subscriptionPlatform;

	// Token: 0x040011AA RID: 4522
	private FontDatabase fontDatabase;

	// Token: 0x040011AB RID: 4523
	private float aspectRatio;

	// Token: 0x040011AC RID: 4524
	private float aspectScale;

	// Token: 0x040011AD RID: 4525
	private ResolutionChange resolutionChange;

	// Token: 0x040011AE RID: 4526
	private FInstancedGeoSprite cursorPulseSprite;

	// Token: 0x040011AF RID: 4527
	private AbstractGoTween cursorPulseTween;

	// Token: 0x040011B0 RID: 4528
	private DeepLinkProcessor deeplink;

	// Token: 0x040011B1 RID: 4529
	private string dataPath;

	// Token: 0x040011B2 RID: 4530
	private bool isExitScheduled;

	// Token: 0x040011B3 RID: 4531
	private float exitTimer = -1f;

	// Token: 0x040011B4 RID: 4532
	private const float MaxPlatformWaitTimeBeforeAppTermination = 10f;

	// Token: 0x040011B5 RID: 4533
	private float diagnosticsTimer = 60f;

	// Token: 0x040011B6 RID: 4534
	private const float DIAGNOSTICS_PERIOD = 60f;

	// Token: 0x040011B7 RID: 4535
	private float gcTimer = 300f;

	// Token: 0x040011B8 RID: 4536
	private const float GC_PERIOD = 300f;

	// Token: 0x040011B9 RID: 4537
	private static Main instance;

	// Token: 0x040011BA RID: 4538
	private bool receivedMemoryWarning;

	// Token: 0x040011BB RID: 4539
	private static float aspectDelta = -1f;

	// Token: 0x040011BC RID: 4540
	private static volatile bool _preventCodeStripping = false;

	// Token: 0x040011BD RID: 4541
	private List<Calendar> _calendars;
}
