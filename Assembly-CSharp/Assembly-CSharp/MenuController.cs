using System;
using Metro;

// Token: 0x02000259 RID: 601
public class MenuController : IController
{
	// Token: 0x06001A3D RID: 6717 RVA: 0x000B0318 File Offset: 0x000AE518
	public MenuController(Game game)
	{
		Debug.Log("MenuController: Starting menu.");
		Platform.Instance.IsIdleTimerDisabled = false;
		this.menu = new Menu(null);
		Main.Instance.Scene.CityStage.AddChild(this.menu.City.GameLayer);
		Futile.touchManager.AddSingleTouchTarget(this.menu);
		Main.Instance.ClearSprite.HandleThemeChanged(this.menu.City.City.Theme, true);
		this.menu.Start(game);
		AudioSystem.Instance.ScheduledPulseTimeScale = TimeScale.Single;
		Platform.Instance.SetRichPresenceString("Menu", true, "", 0);
		MessageSystem.Instance.OnEnterMenu();
	}

	// Token: 0x06001A3E RID: 6718 RVA: 0x000B03E0 File Offset: 0x000AE5E0
	public void Release()
	{
		Futile.touchManager.RemoveSingleTouchTarget(this.menu);
		this.menu.Release();
		this.menu = null;
	}

	// Token: 0x06001A3F RID: 6719 RVA: 0x000B0404 File Offset: 0x000AE604
	public void Update(float deltaTime)
	{
		this.menu.Update(deltaTime);
	}

	// Token: 0x06001A40 RID: 6720 RVA: 0x00004B87 File Offset: 0x00002D87
	public void LateUpdate(float deltaTime)
	{
	}

	// Token: 0x06001A41 RID: 6721 RVA: 0x000B0412 File Offset: 0x000AE612
	public void FixedUpdate(float deltaTime)
	{
		this.menu.FixedUpdate(deltaTime);
	}

	// Token: 0x06001A42 RID: 6722 RVA: 0x000B0420 File Offset: 0x000AE620
	public void HandleThemeChanged()
	{
		this.menu.HandleThemeChanged();
	}

	// Token: 0x06001A43 RID: 6723 RVA: 0x000B042D File Offset: 0x000AE62D
	public void HandleProfileChanged()
	{
		this.menu.HandleProfileChanged();
	}

	// Token: 0x06001A44 RID: 6724 RVA: 0x000B043A File Offset: 0x000AE63A
	public void HandleGameArchivesChanged()
	{
		this.menu.HandleGameArchivesChanged();
	}

	// Token: 0x06001A45 RID: 6725 RVA: 0x000B0447 File Offset: 0x000AE647
	public void HandleOrientationChanged()
	{
		this.menu.HandleOrientationChanged();
	}

	// Token: 0x06001A46 RID: 6726 RVA: 0x000B0454 File Offset: 0x000AE654
	public void HandleResolutionChanged(int width, int height)
	{
		Futile.touchManager.RemoveSingleTouchTarget(this.menu);
		this.menu.Release();
		this.menu = null;
		this.menu = new Menu(null);
		Main.Instance.Scene.CityStage.AddChild(this.menu.City.GameLayer);
		Futile.touchManager.AddSingleTouchTarget(this.menu);
		this.menu.Start(null);
		this.menu.SetOption(MenuOption.Options, false, true);
	}

	// Token: 0x06001A47 RID: 6727 RVA: 0x000B04E0 File Offset: 0x000AE6E0
	public void HandleAaAsyncFunctionStart()
	{
		Main.Instance.PostFx.ConfigureBlur(1f, PostFx.MaskState.DISABLE, 1f, 0.5f, 0f);
		this.menu.CurrentScreen.Frame.IsLocked = true;
		this.menu.CurrentScreen.GlobalFrame.IsLocked = true;
	}

	// Token: 0x06001A48 RID: 6728 RVA: 0x000B0540 File Offset: 0x000AE740
	public void HandleAaAsyncFunctionEnd()
	{
		Main.Instance.PostFx.ConfigureBlur(0f, PostFx.MaskState.DISABLE, 1f, 0.5f, 0f);
		this.menu.CurrentScreen.Frame.IsLocked = false;
		this.menu.CurrentScreen.GlobalFrame.IsLocked = false;
	}

	// Token: 0x06001A49 RID: 6729 RVA: 0x000B059D File Offset: 0x000AE79D
	public void HandleNewAaProfileCreate()
	{
		((ProfileCreateEditScreen)this.menu.GetScreen(MenuOption.CreateEditProfile)).SetupForProfile();
		this.menu.Option = MenuOption.CreateEditProfile;
	}

	// Token: 0x06001A4A RID: 6730 RVA: 0x000B05C4 File Offset: 0x000AE7C4
	public void HandleAaProfileLogin()
	{
		if (Main.Instance.DeepLink.hasChallengeToUse)
		{
			this.menu.StartChallenge();
			return;
		}
		if (!Profile.Instance.HasPlayedTutorial)
		{
			this.menu.StartGame(new Game(GameMode.CLASSIC, new Scenario(ScenarioDatabase.Instance["tutorial"]), new City(CityDatabase.Instance["tutorial"], null, 0, false, true), null, false));
			return;
		}
		Debug.Log("MenuController: Moving to the home screen because the player has already played the tutorial.");
		this.menu.Option = MenuOption.Home;
	}

	// Token: 0x06001A4B RID: 6731 RVA: 0x000B0650 File Offset: 0x000AE850
	public void HandleChallengeActivated(ChallengeDatabase.ChallengeDefinition challenge)
	{
		this.menu.HandleChallengeActivated();
	}

	// Token: 0x06001A4C RID: 6732 RVA: 0x000B059D File Offset: 0x000AE79D
	public void HandleAaProfileEdit()
	{
		((ProfileCreateEditScreen)this.menu.GetScreen(MenuOption.CreateEditProfile)).SetupForProfile();
		this.menu.Option = MenuOption.CreateEditProfile;
	}

	// Token: 0x06001A4D RID: 6733 RVA: 0x00004B87 File Offset: 0x00002D87
	public void HandleApplicationResumed()
	{
	}

	// Token: 0x06001A4E RID: 6734 RVA: 0x00004B87 File Offset: 0x00002D87
	public void HandleApplicationPaused()
	{
	}

	// Token: 0x06001A4F RID: 6735 RVA: 0x000B065D File Offset: 0x000AE85D
	public void HandleApplicationLostFocus()
	{
		this.menu.HandleApplicationLostFocus();
	}

	// Token: 0x040011F6 RID: 4598
	private Menu menu;
}
