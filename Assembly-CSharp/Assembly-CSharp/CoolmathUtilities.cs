using System;
using UI;
using UnityEngine;

// Token: 0x0200028D RID: 653
public static class CoolmathUtilities
{
	// Token: 0x06001CA1 RID: 7329 RVA: 0x000C5874 File Offset: 0x000C3A74
	public static void AddLargeUpsellPanel(Frame frame, Theme theme)
	{
		Panel panel = new Panel(theme, 500f, false, null);
		LabelButton labelButton = panel.AddButton(StringId.COOLMATH_UPSELL, ButtonFlags.MEDIUM | ButtonFlags.YELLOW, new Icon(theme, CardinalDirection.NORTHEAST, global::UI.Constants.BLACK, -1f, 1), new Button.TouchEventDelegate(CoolmathUtilities.VisitSteamPage), 0.5f, KeyCode.None, 1, true);
		labelButton.x = panel.Dimensions.width * 0.5f;
		frame.AddPanel(panel, new Vector2(0f, -Futile.screen.halfHeight + labelButton.label.textRect.height));
	}

	// Token: 0x06001CA2 RID: 7330 RVA: 0x000C5918 File Offset: 0x000C3B18
	public static Panel AddSmallUpsellPanel(Frame frame, Theme theme)
	{
		Panel panel = new Panel(theme, 500f, false, null);
		LabelButton labelButton = panel.AddButton(StringId.COOLMATH_UPSELL_SHORT, ButtonFlags.YELLOW | ButtonFlags.XSMALL, new Icon(theme, CardinalDirection.NORTHEAST, global::UI.Constants.BLACK, -1f, 1), new Button.TouchEventDelegate(CoolmathUtilities.VisitSteamPage), 0.5f, KeyCode.None, 1, true);
		labelButton.x = panel.Dimensions.width * 0.5f;
		frame.AddPanel(panel, new Vector2(0f, Futile.screen.halfHeight - labelButton.label.textRect.height));
		return panel;
	}

	// Token: 0x06001CA3 RID: 7331 RVA: 0x000C59B9 File Offset: 0x000C3BB9
	private static void VisitSteamPage(Button button, FTouch touch)
	{
		Application.OpenURL("https://store.steampowered.com/app/287980/Mini_Metro/");
	}
}
