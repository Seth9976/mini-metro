using System;
using System.Collections.Generic;
using UI;
using UnityEngine;

// Token: 0x020001D7 RID: 471
public class PostGameScreen : global::UI.Screen
{
	// Token: 0x060015F1 RID: 5617 RVA: 0x00085345 File Offset: 0x00083545
	protected PostGameScreen(Game game)
		: base(game.City.Theme)
	{
		this.subject = game;
		base.AddToCity(game.City);
		this.ConfigureBackButton(CardinalDirection.WEST, KeyCode.Escape, 1, -1f, KeyCode.None);
	}

	// Token: 0x060015F2 RID: 5618 RVA: 0x0008537C File Offset: 0x0008357C
	protected void AddBackgroundSprite()
	{
		this.backgroundSprite = new FInstancedGeoSprite(GeoFactory.Instance.UnitSquare, Main.Instance.Scene.MenuBackgroundPartitionId, 0, FInstancedGeoShader.Standard);
		this.backgroundSprite.scale = 10000f;
		this.backgroundSprite.color = global::UI.Constants.BLACK.DayColor;
		this.backgroundSprite.alpha = 0;
		base.Frame.AddChild(this.backgroundSprite);
	}

	// Token: 0x060015F3 RID: 5619 RVA: 0x000853F4 File Offset: 0x000835F4
	public override void HandleTransitionIn(global::UI.Screen previousScreen)
	{
		this.isTransitioningIn = true;
		base.HandleTransitionIn(previousScreen);
		if (previousScreen is PauseScreen)
		{
			this.previousScreen = GameScreen.Pause;
		}
		else
		{
			this.previousScreen = GameScreen.GameOver;
		}
		float num = PostGameScreen.TWEEN_DURATION;
		float num2 = PostGameScreen.TWEEN_DELAY;
		if (this.subject.Mode == GameMode.ZEN && this.previousScreen != GameScreen.Pause)
		{
			base.Frame.isVisible = true;
			this.PositionScreen();
		}
		if (this.subject.Mode == GameMode.ZEN || this.previousScreen == GameScreen.Pause)
		{
			num = 0.5f;
			num2 = 0.5f;
		}
		float num3 = num + num2;
		if (Profile.Instance.IsSkippingTransitions)
		{
			this.TweenAlpha = 255;
			this.OnAlphaTweenInComplete(null);
			num3 = 0f;
		}
		else
		{
			this.TweenAlpha = 0;
			this.alphaTween = Go.to(this, num, new GoTweenConfig().intProp("TweenAlpha", 255, false).setEaseType(GoEaseType.Linear).setDelay(num2));
			this.alphaTween.setOnCompleteHandler(new Action<AbstractGoTween>(this.OnAlphaTweenInComplete));
			if (num + num2 > 0f)
			{
				AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateUIEvent(UIEventType.Transition, null, null, num + num2, GameScreen.None, false));
			}
		}
		Main.Instance.PostFx.ConfigureBlur(1f, PostFx.MaskState.DISABLE, 3f, num3, 0f);
	}

	// Token: 0x060015F4 RID: 5620 RVA: 0x00085538 File Offset: 0x00083738
	public override void HandleTransitionOut(global::UI.Screen nextScreen)
	{
		this.isTransitioningIn = false;
		base.HandleTransitionOut(nextScreen);
		float alphaTweenDurationTo = this.GetAlphaTweenDurationTo(nextScreen);
		if (Profile.Instance.IsSkippingTransitions)
		{
			this.TweenAlpha = 0;
			this.OnAlphaTweenOutComplete(null);
			return;
		}
		this.TweenAlpha = 255;
		this.alphaTween = Go.to(this, alphaTweenDurationTo, new GoTweenConfig().intProp("TweenAlpha", 0, false).setEaseType(GoEaseType.Linear));
		this.alphaTween.setOnCompleteHandler(new Action<AbstractGoTween>(this.OnAlphaTweenOutComplete));
		if (alphaTweenDurationTo > 0f)
		{
			AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateUIEvent(UIEventType.Transition, null, null, alphaTweenDurationTo, GameScreen.None, false));
		}
	}

	// Token: 0x060015F5 RID: 5621 RVA: 0x000855DE File Offset: 0x000837DE
	public override void HandleGameOver()
	{
		this.PositionScreen();
	}

	// Token: 0x060015F6 RID: 5622 RVA: 0x000855DE File Offset: 0x000837DE
	public override void HandlePause()
	{
		this.PositionScreen();
	}

	// Token: 0x060015F7 RID: 5623 RVA: 0x000855E6 File Offset: 0x000837E6
	protected virtual float GetAlphaTweenDurationTo(global::UI.Screen nextScreen)
	{
		return PostGameScreen.TWEEN_DURATION;
	}

	// Token: 0x060015F8 RID: 5624 RVA: 0x000855F0 File Offset: 0x000837F0
	protected void BuildLeftSidebar(List<IconCircleButton> buttons)
	{
		Color32 color = this.subject.City.Definition.Theme.UiGreyColor;
		color.a = 128;
		this.leftSidebarPanel = new Panel(this.theme, -1f, false, null);
		this.leftSidebarPanel.CreateButtonContext();
		this.leftSidebarPanel.scale = Main.AspectRatioDelta;
		float x = Platform.Instance.GetSafeAreaOffset(CardinalDirection.WEST).x;
		float num = PostGameScreen.SidebarPanelWidth / Main.AspectRatioDelta + x * 2f;
		this.leftSidebarPanelBackground = new FInstancedGeoSprite(GeoFactory.Instance.UnitSquare, Main.Instance.Scene.MenuBackgroundPartitionId, 1, FInstancedGeoShader.Standard);
		this.leftSidebarPanelBackground.scaleX = num * 0.5f;
		this.leftSidebarPanelBackground.scaleY = Futile.screen.height * 0.5f / (Main.Instance.AspectScale * Main.AspectRatioDelta);
		this.leftSidebarPanelBackground.color = color;
		this.leftSidebarPanelBackground.x = num * 0.5f;
		this.leftSidebarPanel.AddChild(this.leftSidebarPanelBackground);
		float num2 = PostGameScreen.SidebarPanelButtonSpacing / Main.AspectRatioDelta;
		float num3 = num2 * (float)(buttons.Count - 1);
		foreach (IconCircleButton iconCircleButton in buttons)
		{
			num3 += iconCircleButton.ActiveRadius * 2f;
		}
		float num4 = num * 0.5f + x;
		float num5 = num3 * 0.5f;
		foreach (IconCircleButton iconCircleButton2 in buttons)
		{
			iconCircleButton2.SetButtonContext(this.leftSidebarPanel.ButtonContext);
			this.leftSidebarPanel.AddElement(iconCircleButton2, new Vector2(num4, num5 - iconCircleButton2.ActiveRadius));
			num5 -= iconCircleButton2.ActiveRadius * 2f + num2;
		}
		this.leftSidebarPanel.Build(0f, 0.5f);
		base.Frame.AddPanel(this.leftSidebarPanel, new Vector2(-(Futile.screen.halfWidth / Main.Instance.AspectScale), 0f));
	}

	// Token: 0x060015F9 RID: 5625 RVA: 0x00085858 File Offset: 0x00083A58
	protected void SetRightButton(IconCircleButton rightButton)
	{
		float x = Platform.Instance.GetSafeAreaOffset(CardinalDirection.EAST).x;
		float num = PostGameScreen.SidebarPanelWidth * 1.5f / Main.AspectRatioDelta - x * 2f;
		Color32 color = this.subject.City.Definition.Theme.UiGreyColor;
		color.a = 128;
		rightButton.AddOutline(1.45f, 0.2f, color);
		this.rightButtonPanel = new Panel(this.theme, -1f, false, null);
		this.rightButtonPanel.AddElement(rightButton, new Vector2(num * -0.5f + x, 0f));
		this.rightButtonPanel.Build(1f, 0.5f);
		this.rightButtonPanel.scale = Main.AspectRatioDelta;
		base.Frame.AddPanel(this.rightButtonPanel, new Vector2(Futile.screen.halfWidth, 0f) / Main.Instance.AspectScale);
	}

	// Token: 0x17000619 RID: 1561
	// (get) Token: 0x060015FA RID: 5626 RVA: 0x00085962 File Offset: 0x00083B62
	public virtual float CityScaleDelta
	{
		get
		{
			return 1f;
		}
	}

	// Token: 0x060015FB RID: 5627 RVA: 0x0008596C File Offset: 0x00083B6C
	private void PositionScreen()
	{
		Vector2 vector;
		float num;
		this.subject.GetDefaultOffsetPosition(out vector, out num);
		num *= this.CityScaleDelta;
		base.Position = vector;
		base.Scale = 1f / num;
	}

	// Token: 0x060015FC RID: 5628 RVA: 0x000859A5 File Offset: 0x00083BA5
	public override void HandleGameCityChanged()
	{
		base.AddToCity(this.subject.City);
	}

	// Token: 0x060015FD RID: 5629 RVA: 0x000859B8 File Offset: 0x00083BB8
	protected override void OnBack(Button button, FTouch touch)
	{
		base.Frame.IsLocked = true;
		this.subject.Screen = this.previousScreen;
	}

	// Token: 0x060015FE RID: 5630 RVA: 0x0007FB92 File Offset: 0x0007DD92
	private void OnAlphaTweenInComplete(AbstractGoTween tween)
	{
		base.Frame.IsLocked = false;
	}

	// Token: 0x060015FF RID: 5631 RVA: 0x0007FBA0 File Offset: 0x0007DDA0
	protected virtual void OnAlphaTweenOutComplete(AbstractGoTween tween)
	{
		this.IsVisible = false;
	}

	// Token: 0x1700061A RID: 1562
	// (get) Token: 0x06001600 RID: 5632 RVA: 0x000859D7 File Offset: 0x00083BD7
	// (set) Token: 0x06001601 RID: 5633 RVA: 0x000859F8 File Offset: 0x00083BF8
	public int TweenAlpha
	{
		get
		{
			if (this.leftSidebarPanelBackground != null)
			{
				return this.leftSidebarPanelBackground.alpha;
			}
			return base.Frame.alpha;
		}
		set
		{
			int num = (int)(this.isTransitioningIn ? GoEaseQuintic.EaseOut((float)value, 0f, 255f, 255f) : GoEaseQuintic.EaseIn((float)value, 0f, 255f, 255f));
			this.SetTweenAlpha(value, num);
		}
	}

	// Token: 0x06001602 RID: 5634 RVA: 0x00085A45 File Offset: 0x00083C45
	protected virtual void SetTweenAlpha(int tweenAlpha, int easedAlpha)
	{
		if (this.leftSidebarPanelBackground != null)
		{
			this.leftSidebarPanelBackground.alpha = easedAlpha;
			return;
		}
		base.Frame.alpha = tweenAlpha;
	}

	// Token: 0x04000D0D RID: 3341
	private AbstractGoTween alphaTween;

	// Token: 0x04000D0E RID: 3342
	protected static float TWEEN_DURATION = 1f;

	// Token: 0x04000D0F RID: 3343
	private static float TWEEN_DELAY = 1f;

	// Token: 0x04000D10 RID: 3344
	private GameScreen previousScreen;

	// Token: 0x04000D11 RID: 3345
	private bool isTransitioningIn;

	// Token: 0x04000D12 RID: 3346
	protected Game subject;

	// Token: 0x04000D13 RID: 3347
	protected Panel leftSidebarPanel;

	// Token: 0x04000D14 RID: 3348
	protected FInstancedGeoSprite leftSidebarPanelBackground;

	// Token: 0x04000D15 RID: 3349
	protected Panel rightButtonPanel;

	// Token: 0x04000D16 RID: 3350
	protected FInstancedGeoSprite backgroundSprite;

	// Token: 0x04000D17 RID: 3351
	private static float SidebarPanelButtonSpacing = 27f;

	// Token: 0x04000D18 RID: 3352
	protected static DeviceVariable<float> SidebarPanelButtonSize = new DeviceVariable<float>(new float[] { 1.4f, 2f });

	// Token: 0x04000D19 RID: 3353
	protected static DeviceVariable<float> SidebarPanelWidth = new DeviceVariable<float>(new float[] { 96f, 136f });
}
