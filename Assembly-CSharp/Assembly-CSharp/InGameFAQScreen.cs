using System;
using UI;
using UnityEngine;

// Token: 0x020001CA RID: 458
public class InGameFAQScreen : global::UI.Screen
{
	// Token: 0x06001551 RID: 5457 RVA: 0x0007F65C File Offset: 0x0007D85C
	public InGameFAQScreen(Game game)
		: base(game.City.Theme)
	{
		this.game = game;
		base.AddToCity(game.City);
		this.layer = new GameLayer();
		this.infoPanel = new FAQInfoPanel(this.theme, this.layer, InGameFAQScreen.FAQ_MAP_POSITION);
		base.LocalFrame.AddPanel(this.infoPanel, FAQInfoPanel.INFO_PANEL_POSITION);
		this.PositionScreen();
		this.ConfigureBackButton(CardinalDirection.WEST, KeyCode.Escape, 1, -1f, KeyCode.None);
	}

	// Token: 0x06001552 RID: 5458 RVA: 0x0007F6E0 File Offset: 0x0007D8E0
	public override void HandleTransitionIn(global::UI.Screen previousScreen)
	{
		base.HandleTransitionIn(previousScreen);
		Profile.Instance.SetTipRequired(FAQTip.Type, false);
		this.infoPanel.ResetFAQ();
		FAQInfoPanel.SetFAQCityTouchEnabled(true, this.game);
		if (previousScreen is PauseScreen)
		{
			this.previousScreen = GameScreen.Pause;
		}
		Go.killAllTweensWithTarget(Futile.instance.camera);
		if (Profile.Instance.IsSkippingTransitions)
		{
			base.Frame.alpha = 255;
			this.OnAlphaTweenInComplete(null);
			this.game.City.CityLayer.ObstacleLayer.alpha = 0;
			this.game.City.CityLayer.BackgroundLayer.alpha = 0;
			Futile.instance.camera.backgroundColor = FAQInfoPanel.City.Theme.BackgroundColor;
			return;
		}
		base.Frame.alpha = 0;
		this.alphaTween = Go.to(base.Frame, 2f, new GoTweenConfig().intProp("alpha", 255, false).setEaseType(GoEaseType.Linear));
		this.alphaTween.setOnCompleteHandler(new Action<AbstractGoTween>(this.OnAlphaTweenInComplete));
		Go.to(this.game.City.CityLayer.ObstacleLayer, 1f, new GoTweenConfig().intProp("alpha", 0, false).setEaseType(GoEaseType.Linear));
		Go.to(this.game.City.CityLayer.BackgroundLayer, 1f, new GoTweenConfig().intProp("alpha", 0, false).setEaseType(GoEaseType.Linear));
		Go.to(Futile.instance.camera, 2f, new GoTweenConfig().colorProp("backgroundColor", FAQInfoPanel.City.Theme.BackgroundColor, false).setEaseType(global::Constants.THEME_TWEEN_EASE_TYPE));
		AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateUIEvent(UIEventType.Transition, null, null, 2f, GameScreen.None, false));
	}

	// Token: 0x06001553 RID: 5459 RVA: 0x0007F8E4 File Offset: 0x0007DAE4
	public override void HandleTransitionOut(global::UI.Screen nextScreen)
	{
		base.HandleTransitionOut(nextScreen);
		this.infoPanel.HandleTransitionOut();
		FAQInfoPanel.SetFAQCityTouchEnabled(false, this.game);
		Go.killAllTweensWithTarget(Futile.instance.camera);
		if (Profile.Instance.IsSkippingTransitions)
		{
			base.Frame.alpha = 0;
			this.OnAlphaTweenOutComplete(null);
			this.game.City.CityLayer.ObstacleLayer.alpha = 255;
			this.game.City.CityLayer.BackgroundLayer.alpha = 255;
			Futile.instance.camera.backgroundColor = this.game.City.Theme.BackgroundColor;
			return;
		}
		base.Frame.alpha = 255;
		this.alphaTween = Go.to(base.Frame, 2f, new GoTweenConfig().intProp("alpha", 0, false).setEaseType(GoEaseType.Linear));
		this.alphaTween.setOnCompleteHandler(new Action<AbstractGoTween>(this.OnAlphaTweenOutComplete));
		Go.to(this.game.City.CityLayer.ObstacleLayer, 1f, new GoTweenConfig().intProp("alpha", 255, false).setEaseType(GoEaseType.Linear));
		Go.to(this.game.City.CityLayer.BackgroundLayer, 1f, new GoTweenConfig().intProp("alpha", 255, false).setEaseType(GoEaseType.Linear));
		Go.to(Futile.instance.camera, 2f, new GoTweenConfig().colorProp("backgroundColor", this.game.City.Theme.BackgroundColor, false).setEaseType(global::Constants.THEME_TWEEN_EASE_TYPE));
		AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateUIEvent(UIEventType.Transition, null, null, 2f, GameScreen.None, false));
	}

	// Token: 0x06001554 RID: 5460 RVA: 0x0007FAE2 File Offset: 0x0007DCE2
	protected override void OnChangeVisibility(bool isVisible)
	{
		base.OnChangeVisibility(isVisible);
		if (!isVisible)
		{
			this.layer.Release(false);
			return;
		}
		Main.Instance.Scene.CityStage.AddChild(this.layer);
	}

	// Token: 0x06001555 RID: 5461 RVA: 0x0007FB15 File Offset: 0x0007DD15
	public override void HandlePause()
	{
		this.PositionScreen();
	}

	// Token: 0x06001556 RID: 5462 RVA: 0x0007FB1D File Offset: 0x0007DD1D
	private void PositionScreen()
	{
		base.Position = InGameFAQScreen.FAQ_MAP_POSITION;
		base.Scale = FAQScreen.FAQ_SCALE;
	}

	// Token: 0x06001557 RID: 5463 RVA: 0x0007FB35 File Offset: 0x0007DD35
	public override void Update(TimeInterval time)
	{
		if (this.IsVisible)
		{
			this.infoPanel.Update(time);
		}
	}

	// Token: 0x06001558 RID: 5464 RVA: 0x0007FB4B File Offset: 0x0007DD4B
	public override void HandleThemeChanged(Theme theme)
	{
		base.HandleThemeChanged(theme);
		this.infoPanel.HandleThemeChanged(theme);
	}

	// Token: 0x06001559 RID: 5465 RVA: 0x0007FB60 File Offset: 0x0007DD60
	public override void HandleGameCityChanged()
	{
		base.AddToCity(this.game.City);
	}

	// Token: 0x0600155A RID: 5466 RVA: 0x0007FB73 File Offset: 0x0007DD73
	protected override void OnBack(Button button, FTouch touch)
	{
		base.Frame.IsLocked = true;
		this.game.Screen = this.previousScreen;
	}

	// Token: 0x0600155B RID: 5467 RVA: 0x0007FB92 File Offset: 0x0007DD92
	private void OnAlphaTweenInComplete(AbstractGoTween tween)
	{
		base.Frame.IsLocked = false;
	}

	// Token: 0x0600155C RID: 5468 RVA: 0x0007FBA0 File Offset: 0x0007DDA0
	private void OnAlphaTweenOutComplete(AbstractGoTween tween)
	{
		this.IsVisible = false;
	}

	// Token: 0x17000604 RID: 1540
	// (get) Token: 0x0600155D RID: 5469 RVA: 0x0007FBAC File Offset: 0x0007DDAC
	protected override Vector2 BackPosition
	{
		get
		{
			return new Vector2(-Futile.screen.halfWidth + Platform.Instance.GetSafeAreaOffset(CardinalDirection.WEST).x, Futile.screen.halfHeight) / Main.Instance.AspectScale + new Vector2(this.backPanel.Dimensions.width + (global::UI.Screen.MARGIN + 3f), -this.backPanel.Dimensions.height * 0.5f - (global::UI.Screen.MARGIN - 2f));
		}
	}

	// Token: 0x04000C94 RID: 3220
	private AbstractGoTween alphaTween;

	// Token: 0x04000C95 RID: 3221
	public const float TWEEN_DURATION = 2f;

	// Token: 0x04000C96 RID: 3222
	private const float CITY_TWEEN_DURATION = 1f;

	// Token: 0x04000C97 RID: 3223
	private static Vector2 FAQ_MAP_POSITION = new Vector2(1000f, 1200f);

	// Token: 0x04000C98 RID: 3224
	private GameLayer layer;

	// Token: 0x04000C99 RID: 3225
	private FAQInfoPanel infoPanel;

	// Token: 0x04000C9A RID: 3226
	private GameScreen previousScreen;
}
