using System;
using UI;
using UnityEngine;

// Token: 0x020001EC RID: 492
public class AchievementHelperSystem : TouchTip
{
	// Token: 0x17000639 RID: 1593
	// (get) Token: 0x060016AA RID: 5802 RVA: 0x000896F8 File Offset: 0x000878F8
	// (set) Token: 0x060016AB RID: 5803 RVA: 0x00089700 File Offset: 0x00087900
	public AchievementHelperSystem.BreachState CurrentBreachState
	{
		get
		{
			return this.currentBreachState;
		}
		set
		{
			if (this.currentBreachState != value && this.currentBreachState != AchievementHelperSystem.BreachState.Abandoned)
			{
				this.currentBreachState = value;
				if (this.game != null && this.game.HudScreen != null && this.game.HudScreen.ChallengeModeButton != null)
				{
					this.game.HudScreen.ChallengeModeButton.UpdateAchievementState(this.currentBreachState);
				}
			}
		}
	}

	// Token: 0x1700063A RID: 1594
	// (get) Token: 0x060016AC RID: 5804 RVA: 0x00089768 File Offset: 0x00087968
	private City City
	{
		get
		{
			return this.game.City;
		}
	}

	// Token: 0x060016AD RID: 5805 RVA: 0x00089775 File Offset: 0x00087975
	public AchievementHelperSystem(Game game)
		: base(game.TipSystem)
	{
		this.game = game;
		this.CurrentBreachState = AchievementHelperSystem.BreachState.NotInBreach;
	}

	// Token: 0x060016AE RID: 5806 RVA: 0x00089794 File Offset: 0x00087994
	public override bool Update(TimeInterval time)
	{
		bool flag = base.Update(time);
		if (this.game.LineBuilder.IsBuilding || this.game.AssetBuilder.IsBuilding)
		{
			this.HideMessage(0.45f, true);
		}
		if (this.message != null && this.resetDelay >= 0f)
		{
			this.resetDelay -= time.Delta;
			if (this.resetDelay < 0f)
			{
				if (this.message.container == null)
				{
					base.container.AddChild(this.message);
				}
				if (this.isOnHud && !this.game.HudScreen.AssetPanel.IsUp)
				{
					this.game.HudScreen.Show(true);
					this.game.HudScreen.AssetPanel.IsForcedUp = true;
				}
				CardinalDirection cardinalDirection = this.OptimalMessageDirection(this.MessagePosition);
				this.message.Show(this.MessagePosition, cardinalDirection, this.isOnHud);
			}
		}
		if (this.message != null)
		{
			this.message.Update(this.game);
		}
		if (this.message != null && this.message.IsVisible && this.hideTimer >= 0f)
		{
			this.hideTimer -= time.Delta;
			if (this.hideTimer < 0f)
			{
				this.HideAchievement(false);
			}
		}
		return flag;
	}

	// Token: 0x060016AF RID: 5807 RVA: 0x00089901 File Offset: 0x00087B01
	public void AbandonAchievement()
	{
		this.CurrentBreachState = AchievementHelperSystem.BreachState.Abandoned;
		this.HideMessage(0.45f, true);
	}

	// Token: 0x060016B0 RID: 5808 RVA: 0x00089916 File Offset: 0x00087B16
	public void CompletedAchievement()
	{
		this.CurrentBreachState = AchievementHelperSystem.BreachState.None;
	}

	// Token: 0x060016B1 RID: 5809 RVA: 0x0008991F File Offset: 0x00087B1F
	public void StartDifferentAchievement()
	{
		this.currentBreachState = AchievementHelperSystem.BreachState.PausedInBreach;
		this.CurrentBreachState = AchievementHelperSystem.BreachState.NotInBreach;
		this.game.HudScreen.ClockWidget.SetButtonsMuted(false);
		this.HideMessage(0.45f, true);
	}

	// Token: 0x060016B2 RID: 5810 RVA: 0x00089954 File Offset: 0x00087B54
	public void HideMessage(float duration = 0.45f, bool changeBreachState = true)
	{
		if (this.message != null)
		{
			this.message.Hide(duration, null);
			this.message.Disable();
			if (this.isOnHud)
			{
				this.game.HudScreen.AssetPanel.IsForcedUp = false;
				this.game.HudScreen.AssetPanel.IsHandleVisible = true;
			}
			if (changeBreachState)
			{
				this.CurrentBreachState = AchievementHelperSystem.BreachState.NotInBreach;
				this.game.HudScreen.ClockWidget.SetButtonsMuted(false);
			}
		}
	}

	// Token: 0x060016B3 RID: 5811 RVA: 0x000899D8 File Offset: 0x00087BD8
	public void HideAchievement(bool instantly = false)
	{
		if (this.message != null)
		{
			if (instantly)
			{
				this.message.Release();
			}
			else
			{
				this.message.HideAndRelease();
			}
		}
		this.message = null;
		this.game.HudScreen.ClockWidget.SetButtonsMuted(false);
		this.CurrentBreachState = AchievementHelperSystem.BreachState.NotInBreach;
	}

	// Token: 0x060016B4 RID: 5812 RVA: 0x00089A2C File Offset: 0x00087C2C
	public void SetAchievement(Vector2 position, StringId messageText, bool isHollow = false, AssetToolbarButton toolbarButton = null, IMessageAnchor anchor = null, float delay = 1f, float duration = -1f)
	{
		this.game.HudScreen.ClockWidget.SetButtonsMuted(true);
		if (this.message != null)
		{
			if (this.message.IsVisible && this.message.StringId == messageText && (this.MessagePosition == position || (toolbarButton != null && this.MessagePosition == toolbarButton.NewAssetPosition)))
			{
				this.message.Pulse();
				return;
			}
			this.message.HideAndRelease();
			this.message = null;
		}
		CardinalDirection cardinalDirection = this.OptimalMessageDirection(position);
		this.MessagePosition = position;
		this.isOnHud = toolbarButton != null;
		if (this.isOnHud)
		{
			this.toolbarButton = toolbarButton;
			if (!this.game.HudScreen.AssetPanel.IsUp)
			{
				this.game.HudScreen.AssetPanel.IsForcedUp = true;
			}
			this.game.HudScreen.AssetPanel.IsHandleVisible = false;
		}
		Icon icon = new Icon(this.City.Theme, Icon.Type.ACHIEVEMENT, global::UI.Constants.WHITE, false, -1f, 1);
		this.message = new AnchoredMessage(new StringKey(messageText, null), cardinalDirection, 36f, this.City.Theme, 0, isHollow, false, icon, true);
		this.message.Anchor = anchor;
		base.container.AddChild(this.message);
		this.resetDelay = delay;
		this.hideTimer = duration;
		if (!this.game.HudScreen.ClockWidget.isVisible)
		{
			this.game.HudScreen.ClockWidget.Show(true, false);
		}
		this.CurrentBreachState = AchievementHelperSystem.BreachState.PausedInBreach;
	}

	// Token: 0x060016B5 RID: 5813 RVA: 0x00089BCD File Offset: 0x00087DCD
	public override void HandleThemeChanged(Theme theme)
	{
		if (this.message != null)
		{
			this.message.HandleThemeChanged(theme);
		}
	}

	// Token: 0x060016B6 RID: 5814 RVA: 0x00089BE4 File Offset: 0x00087DE4
	private CardinalDirection OptimalMessageDirection(Vector2 position)
	{
		position = this.game.City.CityLayer.LocalToGlobal(position);
		CardinalDirection cardinalDirection = Direction.FromVector(-position);
		if (cardinalDirection == CardinalDirection.NORTH || cardinalDirection == CardinalDirection.SOUTH)
		{
			cardinalDirection = Direction.Rotate(cardinalDirection, 1);
		}
		return cardinalDirection;
	}

	// Token: 0x1700063B RID: 1595
	// (get) Token: 0x060016B8 RID: 5816 RVA: 0x00089C2E File Offset: 0x00087E2E
	// (set) Token: 0x060016B7 RID: 5815 RVA: 0x00089C25 File Offset: 0x00087E25
	private Vector2 MessagePosition
	{
		get
		{
			if (this.isOnHud && this.toolbarButton != null)
			{
				return this.toolbarButton.NewAssetPosition;
			}
			return this.messagePosition;
		}
		set
		{
			this.messagePosition = value;
		}
	}

	// Token: 0x04000D7E RID: 3454
	private AchievementHelperSystem.BreachState currentBreachState;

	// Token: 0x04000D7F RID: 3455
	private Game game;

	// Token: 0x04000D80 RID: 3456
	private AnchoredMessage message;

	// Token: 0x04000D81 RID: 3457
	private Vector2 messagePosition;

	// Token: 0x04000D82 RID: 3458
	private bool isOnHud;

	// Token: 0x04000D83 RID: 3459
	private AssetToolbarButton toolbarButton;

	// Token: 0x04000D84 RID: 3460
	private float resetDelay;

	// Token: 0x04000D85 RID: 3461
	private float hideTimer;

	// Token: 0x04000D86 RID: 3462
	private const float DEFAULT_RESET_DELAY = 3f;

	// Token: 0x04000D87 RID: 3463
	private const float DEFAULT_SHOW_DELAY = 1f;

	// Token: 0x020001ED RID: 493
	public enum BreachState
	{
		// Token: 0x04000D89 RID: 3465
		NotInBreach,
		// Token: 0x04000D8A RID: 3466
		PausedInBreach,
		// Token: 0x04000D8B RID: 3467
		Abandoned,
		// Token: 0x04000D8C RID: 3468
		None
	}
}
