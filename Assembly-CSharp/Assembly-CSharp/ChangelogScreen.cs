using System;
using UI;
using UnityEngine;

// Token: 0x0200025D RID: 605
public class ChangelogScreen : MenuScreen
{
	// Token: 0x06001A65 RID: 6757 RVA: 0x000B11D0 File Offset: 0x000AF3D0
	public ChangelogScreen(Menu menu, Vector2 homePosition)
		: base(menu)
	{
		float num = 250f;
		Panel panel = new Panel(this.theme, 700f, false, null);
		panel.AddParagraph(new LocalizedString(LocaleDatabase.Instance.FallbackLocale, "Thanks for buying Mini Metro! We hope you enjoy the game."), FontDatabase.Helvetica18, TextJustification.Left, 4f, 4f).alignToPixel = true;
		panel.Build(0.5f, 0f);
		base.LocalFrame.AddPanel(panel, new Vector2(0f, num));
		num -= panel.Dimensions.height;
		num -= 15f;
		panel = new Panel(this.theme, 700f, false, null);
		panel.AddParagraph(new LocalizedString(LocaleDatabase.Instance.FallbackLocale, "Recent changes:"), FontDatabase.Helvetica22, TextJustification.DontBreak, 4f, 4f).alignToPixel = true;
		string[] array = new string[] { "Added Singapore.", "More explicit tutorial text.", "The direction of trains is shown when the game is paused." };
		string text = "";
		foreach (string text2 in array)
		{
			if (text.Length > 0)
			{
				text += "\n";
			}
			text = text + " • " + text2;
		}
		panel.AddParagraph(new LocalizedString(LocaleDatabase.Instance.FallbackLocale, text), FontDatabase.Helvetica18, TextJustification.Left, 4f, 4f).alignToPixel = true;
		panel.Build(0f, 0f);
		base.LocalFrame.AddPanel(panel, new Vector2(-350f, num));
		float height = panel.Dimensions.height;
		num -= Mathf.Max(height, panel.Dimensions.height);
		Panel panel2 = new Panel(this.theme, -1f, false, null);
		panel2.AddButton(StringId.PLAY, ButtonFlags.DEFAULT, new Icon(this.theme, CardinalDirection.EAST, global::UI.Constants.BLACK, -1f, 1), new Button.TouchEventDelegate(this.OnPlay), 0f, KeyCode.Return, 1, true).AlternateShortcutKey = KeyCode.Escape;
		panel2.Build(0.5f, 0f);
		base.LocalFrame.AddPanel(panel2, new Vector2(0f, num - 30f));
		Panel panel3 = new Panel(this.theme, -1f, false, null);
		panel3.AddButton(StringId.DPC_SUPPORT, ButtonFlags.SECONDARY | ButtonFlags.TINY, new Icon(this.theme, CardinalDirection.EAST, global::UI.Constants.BLACK, -1f, 1), new Button.TouchEventDelegate(this.OnSupport), 1f, KeyCode.None, 1, true);
		panel3.AddButton(StringId.DPC_COMMUNITY, ButtonFlags.SECONDARY | ButtonFlags.TINY, new Icon(this.theme, CardinalDirection.EAST, global::UI.Constants.BLACK, -1f, 1), new Button.TouchEventDelegate(this.OnDPCCommunity), 1f, KeyCode.None, 1, true);
		panel3.AddButton(StringId.STEAM_COMMUNITY, ButtonFlags.SECONDARY | ButtonFlags.TINY, new Icon(this.theme, CardinalDirection.EAST, global::UI.Constants.BLACK, -1f, 1), new Button.TouchEventDelegate(this.OnSteamCommunity), 1f, KeyCode.None, 1, true);
		panel3.Build(0.5f, 0.5f);
		base.LocalFrame.AddPanel(panel3, new Vector2((Futile.screen.halfWidth - panel3.Dimensions.width * 0.5f - global::UI.Screen.MARGIN) / Main.Instance.AspectScale, (Futile.screen.halfHeight - panel3.Dimensions.height * 0.5f - global::UI.Screen.MARGIN) / Main.Instance.AspectScale));
		Panel panel4 = new Panel(this.theme, -1f, false, null);
		panel4.AddParagraph(new LocalizedString(LocaleDatabase.Instance.FallbackLocale, string.Format("version: {0} ({1})", global::Version.Timestamp, global::Version.Name)), null, TextJustification.DontBreak, 4f, 4f).alignToPixel = true;
		this.platformStatusLabel = panel4.AddParagraph(new LocalizedString(LocaleDatabase.Instance.FallbackLocale, string.Format("platform: {0}", Platform.Instance.GetType())), null, TextJustification.DontBreak, 4f, 4f);
		this.platformStatusLabel.alignToPixel = true;
		panel4.Build(0.5f, 0.5f);
		base.LocalFrame.AddPanel(panel4, new Vector2(-(Futile.screen.halfWidth - panel4.Dimensions.width * 0.5f - global::UI.Screen.MARGIN) / Main.Instance.AspectScale, (Futile.screen.halfHeight - panel4.Dimensions.height * 0.5f - global::UI.Screen.MARGIN) / Main.Instance.AspectScale));
		this.PlatformStatus = Platform.Instance.StatusMessage;
		Platform.Instance.SignalStatusChange += this.OnPlatformStatusChange;
		base.Scale = 0.7f;
		base.Position = new Vector2(440f, 480f);
	}

	// Token: 0x06001A66 RID: 6758 RVA: 0x000B16DA File Offset: 0x000AF8DA
	public override void Release()
	{
		base.Release();
		Platform.Instance.SignalStatusChange -= this.OnPlatformStatusChange;
	}

	// Token: 0x17000722 RID: 1826
	// (get) Token: 0x06001A67 RID: 6759 RVA: 0x000B16F8 File Offset: 0x000AF8F8
	// (set) Token: 0x06001A68 RID: 6760 RVA: 0x000B1700 File Offset: 0x000AF900
	public string PlatformStatus
	{
		get
		{
			return this.platformStatus;
		}
		set
		{
			if (this.platformStatus == value)
			{
				return;
			}
			this.platformStatus = value;
			this.platformStatusLabel.SetText(string.Format("platform: {0}", value), TextDirection.LEFT_TO_RIGHT);
		}
	}

	// Token: 0x06001A69 RID: 6761 RVA: 0x000B172F File Offset: 0x000AF92F
	public void OnPlatformStatusChange(Platform platform, string status)
	{
		this.PlatformStatus = status;
	}

	// Token: 0x06001A6A RID: 6762 RVA: 0x000B1738 File Offset: 0x000AF938
	public override void HandleTransitionIn(global::UI.Screen previousScreen)
	{
		base.HandleTransitionIn(previousScreen);
		float num = (Profile.Instance.IsSkippingTransitions ? 0f : 1f);
		Main.Instance.PostFx.ConfigureBlur(1f, PostFx.MaskState.DISABLE, 1f, (previousScreen == null) ? 0f : num, 0f);
	}

	// Token: 0x06001A6B RID: 6763 RVA: 0x000B1790 File Offset: 0x000AF990
	public override void HandleTransitionOut(global::UI.Screen nextScreen)
	{
		base.HandleTransitionOut(nextScreen);
		float num = (Profile.Instance.IsSkippingTransitions ? 0f : 1f);
		Main.Instance.PostFx.ConfigureBlur(0f, PostFx.MaskState.RETAIN, 1f, num, 0f);
	}

	// Token: 0x06001A6C RID: 6764 RVA: 0x000B17DD File Offset: 0x000AF9DD
	private void OnPlay(Button button, FTouch position)
	{
		base.Menu.Option = MenuOption.Home;
	}

	// Token: 0x06001A6D RID: 6765 RVA: 0x000B17EB File Offset: 0x000AF9EB
	private void OnTrello(Button button, FTouch position)
	{
		this.OpenURL("https://trello.com/b/RaRC9Py6/mini-metro");
	}

	// Token: 0x06001A6E RID: 6766 RVA: 0x000B17F8 File Offset: 0x000AF9F8
	private void OnSupport(Button button, FTouch position)
	{
		this.OpenURL("https://dinopoloclub.com/minimetro/support.php");
	}

	// Token: 0x06001A6F RID: 6767 RVA: 0x000B1805 File Offset: 0x000AFA05
	private void OnDPCCommunity(Button button, FTouch position)
	{
		this.OpenURL("http://community.dinopoloclub.com/");
	}

	// Token: 0x06001A70 RID: 6768 RVA: 0x000B1812 File Offset: 0x000AFA12
	private void OnSteamCommunity(Button button, FTouch position)
	{
		this.OpenURL("http://steamcommunity.com/app/287980/discussions/");
	}

	// Token: 0x06001A71 RID: 6769 RVA: 0x000B181F File Offset: 0x000AFA1F
	private void OpenURL(string url)
	{
		Application.OpenURL(url);
	}

	// Token: 0x04001207 RID: 4615
	private Label platformStatusLabel;

	// Token: 0x04001208 RID: 4616
	private string platformStatus;
}
