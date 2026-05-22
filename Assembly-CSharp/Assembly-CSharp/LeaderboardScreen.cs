using System;
using UI;
using UnityEngine;

// Token: 0x02000273 RID: 627
public class LeaderboardScreen : MenuScreen, ILocalized
{
	// Token: 0x06001B4D RID: 6989 RVA: 0x000BA0C6 File Offset: 0x000B82C6
	public LeaderboardScreen(Menu menu)
		: base(menu)
	{
	}

	// Token: 0x17000730 RID: 1840
	// (get) Token: 0x06001B4E RID: 6990 RVA: 0x000BA0CF File Offset: 0x000B82CF
	// (set) Token: 0x06001B4F RID: 6991 RVA: 0x000BA0D7 File Offset: 0x000B82D7
	public CityDefinition City
	{
		get
		{
			return this.city;
		}
		set
		{
			this.city = value;
		}
	}

	// Token: 0x06001B50 RID: 6992 RVA: 0x000B0DC0 File Offset: 0x000AEFC0
	public override bool IsOtherScreenVisible(MenuOption otherScreen)
	{
		return otherScreen == MenuOption.City || otherScreen == MenuOption.UgcCity;
	}

	// Token: 0x06001B51 RID: 6993 RVA: 0x000BA0E0 File Offset: 0x000B82E0
	public override void Update(TimeInterval time)
	{
		if (this.leaderboardPanel != null)
		{
			this.leaderboardPanel.Update(time);
		}
	}

	// Token: 0x06001B52 RID: 6994 RVA: 0x000BA0F8 File Offset: 0x000B82F8
	public override void HandleTransitionIn(global::UI.Screen previousScreen)
	{
		base.HandleTransitionIn(previousScreen);
		if (base.Menu.Option == MenuOption.UgcCity)
		{
			base.SetBackOption(MenuOption.UgcCity, CardinalDirection.SOUTH, KeyCode.Escape);
		}
		else
		{
			base.SetBackOption(MenuOption.City, CardinalDirection.SOUTH, KeyCode.Escape);
		}
		float num = (Main.Instance.AspectRatio - 1.3333334f) / 0.44444442f;
		float num2 = 50f + 87f * num;
		float num3 = 460f + 40f * num;
		base.Position = previousScreen.Position + new Vector2(num2, num3).GetRotatedVector(-previousScreen.Rotation);
		base.Rotation = previousScreen.Rotation - 45f;
		base.Scale = previousScreen.Scale;
		this.leaderboard = this.city.GetLeaderboard(Profile.Instance.GameMode);
		this.leaderboard.DownloadScores(false);
		this.leaderboard.Histogram.RequestData();
		this.BuildLeaderboardPanel();
		if (Profile.Instance.IsSkippingTransitions)
		{
			this.leaderboardPanel.alpha = 255;
		}
		else
		{
			this.leaderboardPanel.alpha = 0;
			Go.to(this.leaderboardPanel, 0.4f, new GoTweenConfig().intProp("alpha", 255, false).setDelay(0.4f));
		}
		LocaleDatabase.Instance.AddLocalizedObject(this);
		CityScreen cityScreen = base.Menu.GetScreen(MenuOption.City) as CityScreen;
		if (cityScreen == null)
		{
			return;
		}
		cityScreen.HideUGCButton();
	}

	// Token: 0x06001B53 RID: 6995 RVA: 0x000BA265 File Offset: 0x000B8465
	public override void HandleTransitionedIn()
	{
		LeaderboardPanel leaderboardPanel = this.leaderboardPanel;
		if (leaderboardPanel == null)
		{
			return;
		}
		leaderboardPanel.RefreshLeaderboard();
	}

	// Token: 0x06001B54 RID: 6996 RVA: 0x000BA277 File Offset: 0x000B8477
	public override void HandleLocaleChanged(Locale newLocale)
	{
		base.HandleLocaleChanged(newLocale);
		this.BuildLeaderboardPanel();
	}

	// Token: 0x06001B55 RID: 6997 RVA: 0x000BA288 File Offset: 0x000B8488
	public override void HandleTransitionOut(global::UI.Screen nextScreen)
	{
		base.HandleTransitionOut(nextScreen);
		if (Profile.Instance.IsSkippingTransitions)
		{
			this.leaderboardPanel.alpha = 0;
		}
		else
		{
			Go.to(this.leaderboardPanel, 0.8f, new GoTweenConfig().intProp("alpha", 0, false));
		}
		LocaleDatabase.Instance.RemoveLocalizedObject(this);
	}

	// Token: 0x06001B56 RID: 6998 RVA: 0x000BA2E4 File Offset: 0x000B84E4
	public void BuildLeaderboardPanel()
	{
		if (this.leaderboardPanel != null)
		{
			base.Frame.RemovePanel(this.leaderboardPanel, false);
		}
		this.leaderboardPanel = new LeaderboardPanel(this.theme, this.leaderboard);
		this.leaderboardPanel.Build(0.5f, 0f);
		base.Frame.AddPanel(this.leaderboardPanel, new Vector2(0f, LeaderboardScreen.PanelPosition));
	}

	// Token: 0x040012BF RID: 4799
	private CityDefinition city;

	// Token: 0x040012C0 RID: 4800
	private LeaderboardPanel leaderboardPanel;

	// Token: 0x040012C1 RID: 4801
	private Leaderboard leaderboard;

	// Token: 0x040012C2 RID: 4802
	private const float FadeInDuration = 0.4f;

	// Token: 0x040012C3 RID: 4803
	private const float FadeInDelay = 0.4f;

	// Token: 0x040012C4 RID: 4804
	private const float FadeOutDuration = 0.8f;

	// Token: 0x040012C5 RID: 4805
	private static DeviceVariable<float> PanelPosition = new DeviceVariable<float>(new float[] { 270f, 285f });
}
