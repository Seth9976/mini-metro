using System;
using UI;
using UnityEngine;

// Token: 0x02000271 RID: 625
public class FAQScreen : MenuScreen
{
	// Token: 0x1700072D RID: 1837
	// (get) Token: 0x06001B25 RID: 6949 RVA: 0x000B900E File Offset: 0x000B720E
	public static Vector2 FAQ_MAP_POSITION
	{
		get
		{
			return new Vector2(900f, 1300f);
		}
	}

	// Token: 0x06001B26 RID: 6950 RVA: 0x000B9020 File Offset: 0x000B7220
	public FAQScreen(Menu menu)
		: base(menu)
	{
		base.SetBackOption(MenuOption.Options, CardinalDirection.SOUTHWEST, KeyCode.Escape);
		base.Scale = FAQScreen.FAQ_SCALE;
		base.Position = FAQScreen.FAQ_MAP_POSITION;
		this.layer = new GameLayer();
		this.infoPanel = new FAQInfoPanel(this.theme, this.layer, FAQScreen.FAQ_MAP_POSITION);
		base.LocalFrame.AddPanel(this.infoPanel, FAQInfoPanel.INFO_PANEL_POSITION);
	}

	// Token: 0x06001B27 RID: 6951 RVA: 0x000B9091 File Offset: 0x000B7291
	public override void HandleTransitionIn(global::UI.Screen previousScreen)
	{
		base.HandleTransitionIn(previousScreen);
		Profile.Instance.SetTipRequired(FAQTip.Type, false);
		this.infoPanel.ResetFAQ();
		FAQInfoPanel.SetFAQCityTouchEnabled(true, null);
	}

	// Token: 0x06001B28 RID: 6952 RVA: 0x000B90BC File Offset: 0x000B72BC
	public override void HandleTransitionOut(global::UI.Screen nextScreen)
	{
		base.HandleTransitionOut(nextScreen);
		this.infoPanel.HandleTransitionOut();
		FAQInfoPanel.SetFAQCityTouchEnabled(false, null);
	}

	// Token: 0x06001B29 RID: 6953 RVA: 0x000B90D7 File Offset: 0x000B72D7
	public override void Release()
	{
		base.Release();
		this.layer.Release(false);
	}

	// Token: 0x06001B2A RID: 6954 RVA: 0x000B90EB File Offset: 0x000B72EB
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

	// Token: 0x06001B2B RID: 6955 RVA: 0x000B911E File Offset: 0x000B731E
	public override void Update(TimeInterval time)
	{
		if (this.IsVisible)
		{
			this.infoPanel.Update(time);
		}
	}

	// Token: 0x06001B2C RID: 6956 RVA: 0x000B9134 File Offset: 0x000B7334
	public override void HandleThemeChanged(Theme theme)
	{
		base.HandleThemeChanged(theme);
		this.infoPanel.HandleThemeChanged(theme);
	}

	// Token: 0x040012A8 RID: 4776
	private GameLayer layer;

	// Token: 0x040012A9 RID: 4777
	private FAQInfoPanel infoPanel;

	// Token: 0x040012AA RID: 4778
	public static float FAQ_SCALE = 0.8333333f;
}
