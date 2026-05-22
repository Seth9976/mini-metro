using System;
using Metro;
using UI;
using UnityEngine;

// Token: 0x02000274 RID: 628
public class LoadingScreen : MenuScreen
{
	// Token: 0x06001B58 RID: 7000 RVA: 0x000BA380 File Offset: 0x000B8580
	public LoadingScreen(Menu menu, Vector2 homePosition, float homeScale, float homeRotation)
		: base(menu)
	{
		this.loadingSprite = new FSprite("Atlases/loading", Main.Instance.Scene.MenuGeoPartitionId, 0);
		this.loadingSprite.color = this.Color;
		global::Metro.Debug.Log("Set loading sprite text color to {0}", new object[] { this.loadingSprite.color });
		this.loadingSprite.scale = Futile.screen.width / this.loadingSprite.width / Main.Instance.AspectScale * 0.74f / FScreen.loadingScaleModifier;
		base.Frame.AddChild(this.loadingSprite);
		this.peepPosition = new Vector2(527f, 50f) * 0.74f / Main.Instance.AspectScale;
		this.peepSpacing = new Vector2(36f / Main.Instance.AspectScale, 0f);
		this.peepScale = 2f / Main.Instance.AspectScale;
		this.peepContainer = new PeepContainer(2, 2, this.peepSpacing, false, 0, true);
		this.peepContainer.PartitionId = Main.Instance.Scene.PeepPartitionId;
		base.Frame.AddChild(this.peepContainer);
		this.peepContainer.SetPosition(this.peepPosition);
		Vector2 rotatedVector = new Vector2(homePosition.x - Futile.screen.width * 2.2f * (homeScale / 0.67185f), 0f);
		rotatedVector = rotatedVector.GetRotatedVector(-homeRotation);
		base.Position = homePosition + rotatedVector;
		base.Scale = homeScale;
		base.Rotation = homeRotation;
		if (Main.IsRetailDemo)
		{
			float num = (((Main.Instance.DeviceTraits & DeviceTraits.Tablet) == DeviceTraits.Tablet) ? 560f : (-1f));
			Label label = new Label(base.Theme, StringId.DEMO_INTRO, FontDatabase.Helvetica28, global::UI.Constants.BLACK, TextJustification.Center, num, Main.Instance.Scene.MenuDetailPartitionId, 1, null);
			label.anchorY = 1f;
			label.y = (Futile.screen.halfHeight - 50f) / Main.Instance.AspectScale;
			base.Frame.AddChild(label);
		}
	}

	// Token: 0x06001B59 RID: 7001 RVA: 0x000BA5E0 File Offset: 0x000B87E0
	public override void HandleTransitionIn(global::UI.Screen previousScreen)
	{
		base.HandleTransitionIn(previousScreen);
		this.totalTime = 0f;
		if (this.waitingForPlatformSync)
		{
			Main.Instance.PostFx.Blackout = true;
			this.syncingLabel = new Label(this.theme, StringId.SYNCING_WITH_ICLOUD, TextMessage.MessageFont, global::UI.Constants.PERSISTENT_LIGHT_GREY, TextJustification.Center, 400f, Main.Instance.Scene.EffectPartitionId, 1, null);
			this.syncingLabel.SetPosition(new Vector2(0f, LoadingScreen.SyncLabelY));
			this.syncingLabel.alpha = 0;
			Main.Instance.Scene.OverlayStage.AddChild(this.syncingLabel);
			this.timeSyncMessageFadeStarted = -1f;
		}
	}

	// Token: 0x06001B5A RID: 7002 RVA: 0x000BA6AC File Offset: 0x000B88AC
	public override void HandleThemeChanged(Theme theme)
	{
		if (this.loadingSprite != null)
		{
			this.loadingSprite.color = this.Color;
			global::Metro.Debug.Log("Updated loading sprite text color to {0}", new object[] { this.loadingSprite.color });
		}
		if (this.peeps != null)
		{
			for (int i = 0; i < this.peeps.Length; i++)
			{
				Peep peep = this.peeps[i];
				if (peep != null)
				{
					peep.Color = theme.PeepColor;
				}
			}
		}
	}

	// Token: 0x06001B5B RID: 7003 RVA: 0x000BA734 File Offset: 0x000B8934
	private LoadingScreen.PlatformSyncState UpdatePlatformSync(float timeDelta)
	{
		this.platformSyncTimer += timeDelta;
		bool canGameStart = Platform.Instance.CanGameStart;
		if (canGameStart)
		{
			this.framesSincePlatformSync++;
			if (!this.isSyncMessageVisible && this.framesSincePlatformSync > 2)
			{
				return LoadingScreen.PlatformSyncState.Synced;
			}
		}
		else if (!this.isSyncMessageVisible && this.platformSyncTimer > 2.5f)
		{
			this.isSyncMessageVisible = true;
		}
		if (this.isSyncMessageVisible)
		{
			float num = (this.platformSyncTimer - 2.5f) % 4f;
			if (canGameStart && this.timeSyncMessageFadeStarted < 0f)
			{
				this.timeSyncMessageFadeStarted = this.platformSyncTimer;
				this.syncMessageFadeOrigin = this.syncingLabel.alpha;
				this.syncMessageFadeDuration = 4f - num;
			}
			if (this.syncingSpinner != null)
			{
				this.syncingSpinner.RemoveFromContainer();
				this.syncingSpinner = null;
			}
			float num2 = num / 4f;
			if (canGameStart && num2 < this.lastSpinnerT)
			{
				this.isSyncMessageVisible = false;
			}
			else
			{
				this.syncingSpinner = GeoFactory.Instance.GetLoadingIndicator(LoadingScreen.SyncIndicatorSize, num2, Main.Instance.Scene.EffectPartitionId, 1);
				this.syncingSpinner.color = global::UI.Constants.PERSISTENT_LIGHT_GREY;
				this.syncingSpinner.SetPosition(0f, LoadingScreen.SyncIndicatorY);
				Main.Instance.Scene.OverlayStage.AddChild(this.syncingSpinner);
				this.lastSpinnerT = num2;
			}
			if (!canGameStart)
			{
				if (this.syncingLabel.alpha < 255)
				{
					float num3 = Mathf.Min((this.platformSyncTimer - 2.5f) / 0.25f, 1f);
					this.syncingLabel.alpha = (int)Mathf.Lerp(0f, 255f, num3);
				}
			}
			else if (this.syncMessageFadeDuration <= 0f)
			{
				this.syncingLabel.alpha = 0;
			}
			else
			{
				float num4 = (this.platformSyncTimer - this.timeSyncMessageFadeStarted) / this.syncMessageFadeDuration;
				this.syncingLabel.alpha = (int)Mathf.Lerp((float)this.syncMessageFadeOrigin, 0f, num4);
			}
		}
		return LoadingScreen.PlatformSyncState.Syncing;
	}

	// Token: 0x06001B5C RID: 7004 RVA: 0x000BA950 File Offset: 0x000B8B50
	public override void Update(TimeInterval time)
	{
		base.Update(time);
		if (this.waitingForPlatformSync)
		{
			if (this.UpdatePlatformSync(time.UnsyncedDelta) != LoadingScreen.PlatformSyncState.Synced)
			{
				return;
			}
			this.syncingLabel.RemoveFromContainer();
			if (this.syncingSpinner != null)
			{
				this.syncingSpinner.RemoveFromContainer();
				this.syncingSpinner = null;
			}
			Main.Instance.PostFx.FadeOutBlackout(0.25f);
			this.waitingForPlatformSync = false;
		}
		City city = base.Menu.City.City;
		if (this.peepSpawns == null && time.Delta > 0f)
		{
			int num = Mathf.CeilToInt(city.Clock.GetAbsoluteHour(0f)) + 1;
			this.peepSpawns = new PeepSpawn[2];
			this.peepSpawns[0] = new PeepSpawn(city, StationType.SQUARE, num);
			this.peepSpawns[1] = new PeepSpawn(city, StationType.SQUARE, num);
			this.peepSpawns[1].PeepType = StationType.TRIANGLE;
			this.peeps = new Peep[2];
		}
		if (this.peepSpawns != null)
		{
			float num2 = time.Scale.ScaleTime(AudioSystem.Instance.PulseLatency);
			for (int i = 0; i < this.peepSpawns.Length; i++)
			{
				PeepSpawn peepSpawn = this.peepSpawns[i];
				if (peepSpawn != null)
				{
					if (!peepSpawn.IsScheduled && city.Clock.Time + num2 > peepSpawn.AudioScheduleTime)
					{
						Peep peep = peepSpawn.GetPeep(city);
						peep.Pop();
						base.Frame.AddChild(peep);
						AudioSystem.Instance.ScheduleEvent(AudioEvent.CreatePassengerEvent(AudioSystem.Instance.DspTime, AudioEventType.PeepAppears, city, peep, null, null, null, false));
						peepSpawn.IsScheduled = true;
					}
					if (peepSpawn.IsScheduled && city.Clock.Time >= peepSpawn.Time)
					{
						Peep peep2 = peepSpawn.GetPeep(city);
						peep2.Color = city.Theme.PeepColor;
						for (int j = 0; j < this.peeps.Length; j++)
						{
							if (this.peeps[j] == null)
							{
								this.peeps[j] = peep2;
								this.peepContainer.AddPeep(peep2, -1);
								break;
							}
						}
						this.peepSpawns[i] = null;
					}
				}
			}
		}
		if (this.peeps != null)
		{
			for (int k = 0; k < this.peeps.Length; k++)
			{
				Peep peep3 = this.peeps[k];
				if (peep3 != null)
				{
					peep3.Update(time, this.peepScale);
				}
			}
			if (this.totalTime >= 0f)
			{
				if (this.peepSpawns[1] == null)
				{
					this.totalTime += time.Delta;
				}
				if (this.totalTime >= 4f || Platform.Instance.CanGameStart)
				{
					if (!Profile.Instance.HasPlayedTutorial)
					{
						if (this.totalTime >= 0.4f)
						{
							global::Metro.Debug.Log("LoadingScreen: Transitioning out to tutorial after {0}s.", new object[] { this.totalTime });
							Theme theme = base.Menu.City.City.Theme;
							Panel panel = new Panel(theme, -1f, false, null);
							this.playButton = panel.AddIconButton(new Icon(theme, CardinalDirection.EAST, this.Color, 120f / Main.Instance.AspectScale, 1), new Button.TouchEventDelegate(this.OnPlay), 9999f, KeyCode.None);
							panel.Build(0f, 0.5f);
							base.Frame.AddPanel(panel, new Vector2(0f, -140f / Main.Instance.AspectScale));
							this.playButton.IconScale = 0f;
							this.totalTime = -1f;
						}
					}
					else if (this.totalTime >= 0.6f)
					{
						this.StartNextScreen();
					}
				}
			}
		}
		if (this.playButton != null)
		{
			if (this.syncingSpinner != null)
			{
				this.syncingSpinner.RemoveFromContainer();
				this.syncingSpinner = null;
			}
			if (!Platform.Instance.CanGameStart)
			{
				this.platformSyncTimer += time.UnsyncedDelta;
				float num3 = this.platformSyncTimer % 4f / 4f;
				this.syncingSpinner = GeoFactory.Instance.GetLoadingIndicator(LoadingScreen.SyncIndicatorSize, num3, Main.Instance.Scene.MenuGeoPartitionId, 1);
				this.syncingSpinner.color = global::UI.Constants.DARK_GREY;
				Vector2 vector = new Vector2(-(Futile.screen.halfWidth - global::UI.Screen.MARGIN - LoadingScreen.SyncIndicatorSize) / Main.Instance.AspectScale, -(Futile.screen.halfHeight - global::UI.Screen.MARGIN - LoadingScreen.SyncIndicatorSize) / Main.Instance.AspectScale);
				vector += Platform.Instance.GetSafeAreaOffset(CardinalDirection.WEST) / Main.Instance.AspectScale;
				this.syncingSpinner.SetPosition(vector);
				base.Frame.AddChild(this.syncingSpinner);
			}
			Clock clock = base.Menu.City.City.Clock;
			if (this.buttonPulseTime < 0f)
			{
				if (this.lastButtonPulse < 0)
				{
					this.lastButtonPulse = Mathf.CeilToInt(clock.GetAbsoluteHour(0f)) + 1;
				}
				else
				{
					this.lastButtonPulse += 3;
				}
				this.buttonPulseTime = (float)this.lastButtonPulse * 0.8333333f;
			}
			if (clock.Time >= this.buttonPulseTime)
			{
				if (this.playButton.IconScale <= 0f)
				{
					Go.to(this.playButton, 0.72f, new GoTweenConfig().floatProp("IconScale", 1f, false).setEaseType(GoEaseType.ElasticOut));
				}
				else
				{
					GoTweenFlow goTweenFlow = new GoTweenFlow();
					goTweenFlow.insert(0f, new GoTween(this.playButton, 0.12f, LoadingScreen.jumpAnim, null));
					goTweenFlow.insert(0.12f, new GoTween(this.playButton, 0.84f, LoadingScreen.landAnim, null));
					goTweenFlow.play();
				}
				this.buttonPulseTime = -1f;
			}
		}
	}

	// Token: 0x17000731 RID: 1841
	// (get) Token: 0x06001B5D RID: 7005 RVA: 0x000BAF52 File Offset: 0x000B9152
	private CircadianColor Color
	{
		get
		{
			return base.Menu.City.City.Theme.StationColor.OutlineColor;
		}
	}

	// Token: 0x06001B5E RID: 7006 RVA: 0x000BAF73 File Offset: 0x000B9173
	private void OnPlay(Button button, FTouch touch)
	{
		this.StartNextScreen();
	}

	// Token: 0x06001B5F RID: 7007 RVA: 0x000BAF7C File Offset: 0x000B917C
	private void StartNextScreen()
	{
		if (Platform.Instance.SupportsAntiAddictionProfiles && Profile.Instance.ActiveAaProfile == null)
		{
			global::Metro.Debug.Log("LoadingScreen: Moving to the select profile screen.");
			base.Menu.Option = MenuOption.SelectProfile;
			return;
		}
		if (Main.Instance.DeepLink.hasChallengeToUse)
		{
			base.Menu.StartChallenge();
			return;
		}
		if (!Profile.Instance.HasPlayedTutorial)
		{
			base.Menu.StartGame(new Game(GameMode.CLASSIC, new Scenario(ScenarioDatabase.Instance["tutorial"]), new City(CityDatabase.Instance["tutorial"], null, 0, false, true), null, false));
			return;
		}
		global::Metro.Debug.Log("LoadingScreen: Moving to the home screen because the player has already played the tutorial.");
		base.Menu.Option = MenuOption.Home;
	}

	// Token: 0x040012C6 RID: 4806
	private const float MinTutorialDuration = 0.4f;

	// Token: 0x040012C7 RID: 4807
	private const float MinTransitionDuration = 0.6f;

	// Token: 0x040012C8 RID: 4808
	private const float MaxDuration = 4f;

	// Token: 0x040012C9 RID: 4809
	private const float MaxHiddenSyncTime = 2.5f;

	// Token: 0x040012CA RID: 4810
	private const float SyncSpinnerPeriod = 4f;

	// Token: 0x040012CB RID: 4811
	private static readonly DeviceVariable<float> SyncIndicatorSize = new DeviceVariable<float>(new float[] { 30f, 40f });

	// Token: 0x040012CC RID: 4812
	private static readonly DeviceVariable<float> SyncIndicatorY = new DeviceVariable<float>(new float[] { -30f, -45f });

	// Token: 0x040012CD RID: 4813
	private static readonly DeviceVariable<float> SyncLabelY = new DeviceVariable<float>(new float[] { 30f, 45f });

	// Token: 0x040012CE RID: 4814
	private const int MinFramesSincePlatformSyncBeforeContinue = 2;

	// Token: 0x040012CF RID: 4815
	private const float ArrowSize = 120f;

	// Token: 0x040012D0 RID: 4816
	private const float ArrowPosition = -140f;

	// Token: 0x040012D1 RID: 4817
	private float totalTime;

	// Token: 0x040012D2 RID: 4818
	private FSprite loadingSprite;

	// Token: 0x040012D3 RID: 4819
	private IconButton playButton;

	// Token: 0x040012D4 RID: 4820
	private int lastButtonPulse = -1;

	// Token: 0x040012D5 RID: 4821
	private float buttonPulseTime = -1f;

	// Token: 0x040012D6 RID: 4822
	private static GoTweenConfig jumpAnim = new GoTweenConfig().floatProp("IconScale", 1.2f, false).setEaseType(GoEaseType.Linear);

	// Token: 0x040012D7 RID: 4823
	private static GoTweenConfig landAnim = new GoTweenConfig().floatProp("IconScale", 1f, false).setEaseType(GoEaseType.ElasticOut);

	// Token: 0x040012D8 RID: 4824
	private Vector2 peepPosition;

	// Token: 0x040012D9 RID: 4825
	private Vector2 peepSpacing;

	// Token: 0x040012DA RID: 4826
	private float peepScale;

	// Token: 0x040012DB RID: 4827
	private PeepSpawn[] peepSpawns;

	// Token: 0x040012DC RID: 4828
	private Peep[] peeps;

	// Token: 0x040012DD RID: 4829
	private PeepContainer peepContainer;

	// Token: 0x040012DE RID: 4830
	private bool waitingForPlatformSync;

	// Token: 0x040012DF RID: 4831
	private bool isSyncMessageVisible;

	// Token: 0x040012E0 RID: 4832
	private float platformSyncTimer;

	// Token: 0x040012E1 RID: 4833
	private float timeSyncMessageFadeStarted;

	// Token: 0x040012E2 RID: 4834
	private int syncMessageFadeOrigin;

	// Token: 0x040012E3 RID: 4835
	private float syncMessageFadeDuration;

	// Token: 0x040012E4 RID: 4836
	private float lastSpinnerT;

	// Token: 0x040012E5 RID: 4837
	private Label syncingLabel;

	// Token: 0x040012E6 RID: 4838
	private FGeoSprite syncingSpinner;

	// Token: 0x040012E7 RID: 4839
	private int framesSincePlatformSync;

	// Token: 0x02000275 RID: 629
	private enum PlatformSyncState
	{
		// Token: 0x040012E9 RID: 4841
		Syncing,
		// Token: 0x040012EA RID: 4842
		Synced
	}
}
