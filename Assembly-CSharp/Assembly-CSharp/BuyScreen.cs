using System;
using UI;
using UnityEngine;

// Token: 0x020001BA RID: 442
public class BuyScreen : PostGameScreen
{
	// Token: 0x06001474 RID: 5236 RVA: 0x00079941 File Offset: 0x00077B41
	public BuyScreen(Game game)
		: base(game)
	{
	}

	// Token: 0x06001475 RID: 5237 RVA: 0x0007994C File Offset: 0x00077B4C
	public override void HandleTransitionIn(global::UI.Screen previousScreen)
	{
		base.HandleTransitionIn(previousScreen);
		if (GoogleAnalytics.instance)
		{
			GoogleAnalytics.instance.Event("More", "Enter", "", -1);
		}
		if (this.panel == null)
		{
			this.panel = new Panel(this.theme, 700f, false, null);
			Label label = this.panel.AddParagraph(new LocalizedString(LocaleDatabase.Instance.FallbackLocale, "Get more of Mini Metro on your PC, phone, or tablet!"), FontDatabase.Helvetica28, TextJustification.Left, 10f, 30f);
			label.x = 0f;
			label.alignToPixel = true;
			string[] array = new string[] { "Build subways for London and 16 more real-world cities, including New York, San Francisco, and Washington D.C.", "Play forever in the new endless mode, or with permanent lines in extreme mode.", "Compete with the world in the daily challenge.", "Listen to your city hum with procedural audio by Disasterpeace." };
			for (int i = 0; i < array.Length; i++)
			{
				string text = "• " + array[i];
				Label label2 = this.panel.AddParagraph(new LocalizedString(LocaleDatabase.Instance.FallbackLocale, text), FontDatabase.Helvetica24, TextJustification.Left, 10f, 10f);
				label2.x = 25f;
				label2.alignToPixel = true;
			}
			Label label3 = this.panel.AddParagraph(new LocalizedString(LocaleDatabase.Instance.FallbackLocale, "Search for Mini Metro on Steam, the App Store, or Google Play."), FontDatabase.Helvetica28, TextJustification.Left, 30f, 40f);
			label3.x = 0f;
			label3.alignToPixel = true;
			this.panel.AddWhitespace(30f);
			this.panel.AddButton(StringId.RESUME, ButtonFlags.XXLARGE, new Icon(this.subject.City.Theme, CardinalDirection.EAST, global::UI.Constants.BLACK, -1f, 1), new Button.TouchEventDelegate(this.OnBack), 0.5f, KeyCode.Return, 1, true).x = this.panel.Dimensions.width * 0.5f;
			base.Frame.AddPanel(this.panel, Vector2.zero);
		}
	}

	// Token: 0x06001476 RID: 5238 RVA: 0x00079B3E File Offset: 0x00077D3E
	protected override float GetAlphaTweenDurationTo(global::UI.Screen nextScreen)
	{
		return PostGameScreen.TWEEN_DURATION * 0.5f;
	}

	// Token: 0x04000C11 RID: 3089
	private Panel panel;
}
