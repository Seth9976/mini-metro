using System;
using Metro;
using UnityEngine;

// Token: 0x020001A3 RID: 419
public class GameController : IController
{
	// Token: 0x0600132C RID: 4908 RVA: 0x000717A8 File Offset: 0x0006F9A8
	public GameController(GameMode mode, ScenarioDefinition scenarioDefinition, CityDefinition cityDefinition)
		: this(mode, (scenarioDefinition == null) ? null : new Scenario(scenarioDefinition), new City(cityDefinition, null, 0, false, true))
	{
	}

	// Token: 0x0600132D RID: 4909 RVA: 0x000717C8 File Offset: 0x0006F9C8
	public GameController(Game game)
	{
		global::Metro.Debug.Log("GameController: Starting {1} game on {0}.", new object[]
		{
			game.City.Definition.Id,
			game.Mode
		});
		Platform.Instance.IsIdleTimerDisabled = true;
		this.game = game;
		this.game.HudScreen.IsAttachedToGame = false;
		this.game.HudScreen.Frame.IsLocked = false;
		if (Profile.Instance.IsAssetPanelLocked && !game.HasScenario)
		{
			if (Profile.Instance.IsSkippingTransitions)
			{
				this.game.HudScreen.AssetPanel.SnapUp();
			}
			else
			{
				this.game.HudScreen.AssetPanel.IsUp = true;
			}
		}
		Main.Instance.ClearSprite.HandleThemeChanged(this.game.City.Theme, true);
		this.game.City.IsInTransition = false;
		this.game.Layer.RemoveFromContainer();
		this.game.Layer.SetPosition(Vector2.zero);
		this.game.Layer.rotation = 0f;
		this.game.Layer.scale = 1f;
		this.game.City.AreObstaclesVisible = true;
		Main.Instance.Scene.CityStage.AddChild(this.game.Layer);
		this.game.City.CityLayer.IsTransformingStage = true;
		Futile.touchManager.AddSmartTouchTarget(this.game);
		if (Main.IsTouch)
		{
			Futile.touchManager.AddMultiTouchTarget(this.game);
		}
		Futile.instance.camera.backgroundColor = game.City.Theme.BackgroundColor;
		Main.Instance.PostFx.HandleThemeChanged(game.City.Theme, true);
		AudioSystem.Instance.ScheduledPulseTimeScale = TimeScale.Single;
		Platform.Instance.SetRichPresenceString(game.City.Definition.IsUgc ? game.City.Definition.CustomName.localString : game.City.Definition.NameId.ToString(), !game.City.Definition.IsUgc, game.ModeString, 0);
		if (Main.IsDemo)
		{
			this.game.Screen = GameScreen.Intro;
		}
		ReplayKit.discardRecording();
		if (!game.HasScenario)
		{
			MessageSystem.Instance.OnEnterGame();
		}
		if (this.game.ActiveAchievementModeDefinition != null)
		{
			this.game.IsPaused = true;
			if (!this.game.HasBreachedTrackedAchievementRestriction(null, true))
			{
				this.game.IsPaused = false;
			}
		}
		Platform.Instance.StartPlaytimeTracking(this.game.City.Definition);
	}

	// Token: 0x0600132E RID: 4910 RVA: 0x00071AB5 File Offset: 0x0006FCB5
	public void Release()
	{
		Futile.touchManager.RemoveSmartTouchTarget(this.game);
		if (Main.IsTouch)
		{
			Futile.touchManager.RemoveMultiTouchTarget(this.game);
		}
		this.game = null;
	}

	// Token: 0x0600132F RID: 4911 RVA: 0x00071AE8 File Offset: 0x0006FCE8
	public void Update(float deltaTime)
	{
		if (Time.frameCount > 2)
		{
			this.game.Update(deltaTime);
			if (Main.Instance.DeepLink.hasChallengeToUse)
			{
				this.game.IsPaused = true;
				this.game.IsLocked = true;
				this.game.TipSystem.HideTouchTip();
				this.game.TipSystem.IsTransformLocked = true;
				this.game.OnExitToMenu();
			}
		}
	}

	// Token: 0x06001330 RID: 4912 RVA: 0x00071B5E File Offset: 0x0006FD5E
	public void LateUpdate(float deltaTime)
	{
		this.game.LateUpdate();
	}

	// Token: 0x06001331 RID: 4913 RVA: 0x00004B87 File Offset: 0x00002D87
	public void FixedUpdate(float deltaTime)
	{
	}

	// Token: 0x06001332 RID: 4914 RVA: 0x00071B6C File Offset: 0x0006FD6C
	public void HandleThemeChanged()
	{
		this.game.HandleThemeChanged();
		Main.Instance.PostFx.HandleThemeChanged(this.game.City.Theme, true);
		Main.Instance.ClearSprite.HandleThemeChanged(this.game.City.Theme, false);
	}

	// Token: 0x06001333 RID: 4915 RVA: 0x00071BC4 File Offset: 0x0006FDC4
	public void HandleProfileChanged()
	{
		this.game.HandleProfileChanged();
	}

	// Token: 0x06001334 RID: 4916 RVA: 0x00004B87 File Offset: 0x00002D87
	public void HandleGameArchivesChanged()
	{
	}

	// Token: 0x06001335 RID: 4917 RVA: 0x00071BD1 File Offset: 0x0006FDD1
	public void HandleOrientationChanged()
	{
		if (this.game != null)
		{
			this.game.HandleOrientationChanged();
		}
	}

	// Token: 0x06001336 RID: 4918 RVA: 0x00004B87 File Offset: 0x00002D87
	public void HandleResolutionChanged(int width, int height)
	{
	}

	// Token: 0x06001337 RID: 4919 RVA: 0x00071BE6 File Offset: 0x0006FDE6
	public void HandleApplicationResumed()
	{
		this.game.HandleApplicationResumed();
	}

	// Token: 0x06001338 RID: 4920 RVA: 0x00071BF3 File Offset: 0x0006FDF3
	public void HandleApplicationPaused()
	{
		if (Main.AreGamesArchivedOnLostFocus && this.game.CanArchive)
		{
			Profile.Instance.LocalSavedGame = this.game.CreateArchive(GameArchiveMotive.AppDeactivated);
		}
		this.game.HandleApplicationPaused();
	}

	// Token: 0x06001339 RID: 4921 RVA: 0x00004B87 File Offset: 0x00002D87
	public void HandleApplicationLostFocus()
	{
	}

	// Token: 0x0600133A RID: 4922 RVA: 0x00071C2A File Offset: 0x0006FE2A
	public void HandleAaTimeLimitReached()
	{
		this.game.OnExitToMenu();
	}

	// Token: 0x0600133B RID: 4923 RVA: 0x00004B87 File Offset: 0x00002D87
	public void HandleChallengeActivated(ChallengeDatabase.ChallengeDefinition challenge)
	{
	}

	// Token: 0x0600133C RID: 4924 RVA: 0x00071C37 File Offset: 0x0006FE37
	public void Restart()
	{
		this.game.IsOver = true;
		this.game.Restart();
	}

	// Token: 0x0600133D RID: 4925 RVA: 0x00071C50 File Offset: 0x0006FE50
	private GameController(GameMode mode, Scenario scenario, City city)
		: this(new Game(mode, scenario, city, null, false))
	{
	}

	// Token: 0x04000B43 RID: 2883
	private Game game;
}
