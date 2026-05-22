using System;
using System.Collections.Generic;
using UI;
using UnityEngine;

// Token: 0x0200025F RID: 607
public class CreditsScreen : MenuScreen
{
	// Token: 0x06001A9F RID: 6815 RVA: 0x000B4014 File Offset: 0x000B2214
	public CreditsScreen(Menu menu, Vector2 homePosition, float homeScale)
		: base(menu)
	{
		base.SetBackOption(MenuOption.Home, CardinalDirection.EAST, KeyCode.Escape);
		Locale fallbackLocale = LocaleDatabase.Instance.FallbackLocale;
		this.credits = new Panel(this.theme, -1f, false, null);
		this.credits.TransformElementsLocally = true;
		this.credits.AddCreditTitle(StringId.CREDIT_PROGRAMMING);
		this.credits.AddSingleCredit(new LocalizedString(fallbackLocale, "Peter Curry"));
		this.credits.AddSingleCredit(new LocalizedString(fallbackLocale, "Robert Curry"));
		this.credits.AddSingleCredit(new LocalizedString(fallbackLocale, "Michael Block"));
		this.credits.AddSingleCredit(new LocalizedString(fallbackLocale, "Tana Tanoi"));
		this.credits.AddSingleCredit(new LocalizedString(fallbackLocale, "Tom O'Brien"));
		this.credits.AddSingleCredit(new LocalizedString(fallbackLocale, "Katarzyna Janik-Jones"));
		this.credits.AddSingleCredit(new LocalizedString(fallbackLocale, "Matthew Rowland"));
		this.credits.AddSingleCredit(new LocalizedString(fallbackLocale, "Liam de Koster-Kjaer"));
		this.credits.AddCreditTitle(StringId.CREDIT_ART);
		this.credits.AddSingleCredit(new LocalizedString(fallbackLocale, "Jamie Churchman"));
		this.credits.AddSingleCredit(new LocalizedString(fallbackLocale, "Aidan Fox"));
		this.credits.AddSingleCredit(new LocalizedString(fallbackLocale, "Blake Wood"));
		this.credits.AddSingleCredit(new LocalizedString(fallbackLocale, "Dana Danielle"));
		this.credits.AddSingleCredit(new LocalizedString(fallbackLocale, "Peter Freer"));
		this.credits.AddSingleCredit(new LocalizedString(fallbackLocale, "Poppy de Raad"));
		this.credits.AddSingleCredit(new LocalizedString(fallbackLocale, "Shannon Hale"));
		this.credits.AddCreditTitle(StringId.CREDIT_DESIGN);
		this.credits.AddSingleCredit(new LocalizedString(fallbackLocale, "Jamie Churchman"));
		this.credits.AddSingleCredit(new LocalizedString(fallbackLocale, "Peter Curry"));
		this.credits.AddSingleCredit(new LocalizedString(fallbackLocale, "Robert Curry"));
		this.creditsOffset = new Vector2(0f, this.credits.Cursor * 0.5f);
		this.credits.AddSingleCredit(new LocalizedString(fallbackLocale, "Tana Tanoi"));
		this.credits.AddSingleCredit(new LocalizedString(fallbackLocale, "Tom Butler"));
		this.credits.AddSingleCredit(new LocalizedString(fallbackLocale, "Tom O'Brien"));
		this.credits.AddCreditTitle(StringId.AUDIO);
		this.credits.AddSingleCredit(new LocalizedString(fallbackLocale, "Disasterpeace"));
		this.credits.AddCreditTitle(StringId.CREDIT_MARKETING);
		this.credits.AddSingleCredit(new LocalizedString(fallbackLocale, "Ben Emerson"));
		this.credits.AddSingleCredit(new LocalizedString(fallbackLocale, "Casey Lucas-Quaid"));
		this.credits.AddSingleCredit(new LocalizedString(fallbackLocale, "Ruby Solomon"));
		this.credits.AddCreditTitle(StringId.CREDIT_PRODUCTION);
		this.credits.AddSingleCredit(new LocalizedString(fallbackLocale, "Cassandra Gray"));
		this.credits.AddSingleCredit(new LocalizedString(fallbackLocale, "Clélia Tran"));
		this.credits.AddSingleCredit(new LocalizedString(fallbackLocale, "Francesca Riley"));
		this.credits.AddSingleCredit(new LocalizedString(fallbackLocale, "Jair McBain"));
		this.credits.AddSingleCredit(new LocalizedString(fallbackLocale, "Navi Brouwer"));
		this.credits.AddSingleCredit(new LocalizedString(fallbackLocale, "Niamh Fitzgerald"));
		this.credits.AddCreditTitle(StringId.CREDIT_QUALITY_ASSURANCE);
		this.credits.AddSingleCredit(new LocalizedString(fallbackLocale, "Lucy Weekley"));
		this.credits.AddCreditTitle(StringId.CREDIT_COMMUNITY_MANAGEMENT);
		this.credits.AddSingleCredit(new LocalizedString(fallbackLocale, "Casey Lucas-Quaid"));
		this.credits.AddSingleCredit(new LocalizedString(fallbackLocale, "Ruby Solomon"));
		this.credits.AddCreditTitle(StringId.CREDIT_STUDIO_DIRECTOR);
		this.credits.AddSingleCredit(new LocalizedString(fallbackLocale, "Chantelle Cole"));
		this.credits.AddCreditTitle(StringId.CREDIT_OPERATIONS_COORDINATOR);
		this.credits.AddSingleCredit(new LocalizedString(fallbackLocale, "Xan Wetherall"));
		this.credits.AddCreditBreak();
		this.credits.AddCreditTitle(StringId.CREDIT_ADDITIONAL_PROGRAMMING);
		this.credits.AddDoubleCredit(new LocalizedString(fallbackLocale, "Danny Haddow"), new LocalizedString(fallbackLocale, "@NullVoid_Dev"));
		this.credits.AddDoubleCredit(new LocalizedString(fallbackLocale, "David Craig"), new LocalizedString(fallbackLocale, "@flashbackzoo"));
		this.credits.AddDoubleCredit(new LocalizedString(fallbackLocale, "Kelsey Scheurich"), new LocalizedString(fallbackLocale, "@IMAKELSEY"));
		this.credits.AddDoubleCredit(new LocalizedString(fallbackLocale, "Matthew Rowland"), new LocalizedString(fallbackLocale, "@matt_roly"));
		this.credits.AddDoubleCredit(new LocalizedString(fallbackLocale, "Racheal Herlihy"), new LocalizedString(fallbackLocale, "@RachHerlihy"));
		this.credits.AddDoubleCredit(new LocalizedString(fallbackLocale, "Robert Cannell"), new LocalizedString(fallbackLocale, "@robertcannell"));
		this.credits.AddCreditTitle(StringId.CREDIT_ADDITIONAL_AUDIO_DESIGN);
		this.credits.AddDoubleCredit(new LocalizedString(fallbackLocale, "Mateo Lugo"), new LocalizedString(fallbackLocale, "@magosounds"));
		this.credits.AddDoubleCredit(new LocalizedString(fallbackLocale, "Aaron Cherof"), new LocalizedString(fallbackLocale, "@cherof"));
		this.credits.AddDoubleCredit(new LocalizedString(fallbackLocale, "Max Duggan"), new LocalizedString(fallbackLocale, "@maxdugganmusic"));
		this.credits.AddDoubleCredit(new LocalizedString(fallbackLocale, "Vincent Steenstra Toussaint"), new LocalizedString(fallbackLocale, "@____vst"));
		this.credits.AddCreditTitle(StringId.CREDIT_ADDITIONAL_COMMUNITY_MANAGEMENT);
		this.credits.AddDoubleCredit(new LocalizedString(fallbackLocale, "Joris Pelgröm"), new LocalizedString(fallbackLocale, "jpelgrom"));
		this.credits.AddDoubleCredit(new LocalizedString(fallbackLocale, "Richard Archambault"), new LocalizedString(fallbackLocale, "@richardmtl"));
		this.credits.AddDoubleCredit(new LocalizedString(fallbackLocale, "Thompson Lee"), new LocalizedString(fallbackLocale, "tom_mai78101"));
		this.credits.AddCreditTitle(StringId.CREDIT_CONSULTING);
		this.credits.AddDoubleCredit(new LocalizedString(fallbackLocale, "Leigh Alexander"), new LocalizedString(fallbackLocale, "Agency"));
		this.credits.AddDoubleCredit(new LocalizedString(fallbackLocale, "Ste Curran"), new LocalizedString(fallbackLocale, "Agency"));
		this.credits.AddCreditTitle(StringId.CREDIT_LEGAL);
		this.credits.AddDoubleCredit(new LocalizedString(fallbackLocale, "Emily Ellis"), new LocalizedString(fallbackLocale, "Ellis Terry IP"));
		this.credits.AddDoubleCredit(new LocalizedString(fallbackLocale, "Tim Sherman"), new LocalizedString(fallbackLocale, "Chapman Tripp"));
		this.credits.AddCreditTitle(StringId.CREDIT_ACCOUNTING);
		this.credits.AddDoubleCredit(new LocalizedString(fallbackLocale, "Stephen Nicholas"), new LocalizedString(fallbackLocale, "Deloitte"));
		this.credits.AddCreditBreak();
		this.nzOnAir_Black_Sprite = new FSprite("Atlases/NZoA_BlackText", FShader.Textured, Main.Instance.Scene.MenuDetailPartitionId, 1);
		this.nzOnAir_Black_Sprite.scaleX = 0.4f;
		this.nzOnAir_Black_Sprite.scaleY = 0.3411306f;
		this.nzOnAir_Black_Sprite.y = -this.credits.Cursor - this.nzOnAir_Black_Sprite.height / 2f;
		this.credits.Cursor += this.nzOnAir_Black_Sprite.height;
		this.credits.Body.AddChild(this.nzOnAir_Black_Sprite);
		this.nzOnAir_White_Sprite = new FSprite("Atlases/NZoA_WhiteText", FShader.Textured, Main.Instance.Scene.MenuDetailPartitionId, 1);
		this.nzOnAir_White_Sprite.scaleX = 0.4f;
		this.nzOnAir_White_Sprite.scaleY = 0.3411306f;
		this.nzOnAir_White_Sprite.y = this.nzOnAir_Black_Sprite.y;
		this.credits.Body.AddChild(this.nzOnAir_White_Sprite);
		this.credits.AddCreditBreak();
		this.credits.AddCreditTitle(StringId.CREDIT_TRANSLATION);
		List<CreditsScreen.TranslationCredits> translationCredits = this.GetTranslationCredits();
		this.translationPanels = new List<Panel>();
		this.translationPanels.Add(new Panel(this.theme, -1f, false, null));
		for (int i = 0; i < this.translationPanels.Count; i++)
		{
			this.translationPanels[i].TransformElementsLocally = true;
		}
		for (int j = 0; j < translationCredits.Count; j++)
		{
			int num = 0;
			float num2 = float.MaxValue;
			for (int k = 0; k < this.translationPanels.Count; k++)
			{
				if (this.translationPanels[k].Cursor < num2)
				{
					num = k;
					num2 = this.translationPanels[k].Cursor;
				}
			}
			translationCredits[j].AddToPanel(this.translationPanels[num]);
		}
		float num3 = 0f;
		float num4 = 0f;
		for (int l = 0; l < this.translationPanels.Count; l++)
		{
			this.translationPanels[l].Build(0f, 0f);
			this.translationPanels[l].SetPosition(new Vector2(0f, (this.credits.Cursor + 10f) * -1f));
			num3 += this.translationPanels[l].Width;
			num4 = Math.Max(num4, this.translationPanels[l].Dimensions.height);
			this.credits.Body.AddChild(this.translationPanels[l]);
		}
		if (this.translationPanels.Count == 2)
		{
			float num5 = (Futile.screen.width - num3) / ((float)this.translationPanels.Count + 0.5f) * 0.7f;
			this.translationPanels[0].x = Futile.screen.width * -0.5f + num5 + this.translationPanels[0].Width * 0.5f;
			this.translationPanels[1].x = Futile.screen.width * 0.5f - num5 - this.translationPanels[1].Width * 0.5f;
		}
		this.credits.Cursor += num4;
		this.credits.AddCreditBreak();
		this.credits.AddCreditTitle(StringId.CREDIT_SPECIAL_THANKS);
		this.credits.AddSingleCredit(new LocalizedString(fallbackLocale, "IndieCade"));
		this.credits.AddSingleCredit(new LocalizedString(fallbackLocale, "Indie MEGABOOTH"));
		this.credits.AddCreditBreak();
		this.credits.AddCreditTitle(StringId.CREDIT_VERY_SPECIAL_THANKS);
		this.credits.AddSingleCredit(new LocalizedString(fallbackLocale, "Elizabeth Hayes"));
		this.credits.AddSingleCredit(new LocalizedString(fallbackLocale, "Hayley King"));
		this.credits.AddSingleCredit(new LocalizedString(fallbackLocale, "Mary Curry"));
		this.credits.AddCreditBreak();
		this.credits.AddCreditBreak();
		int num6 = Mathf.Max(2018, DateTime.Now.Year);
		this.credits.AddSingleCredit(new LocalizedString(fallbackLocale, string.Format("Unity © 2005-{0} Unity Technologies", num6)));
		this.credits.AddSingleCredit(new LocalizedString(fallbackLocale, string.Format("Futile © 2013-{0} Matt Rix and contributors", num6)));
		this.credits.AddSingleCredit(new LocalizedString(fallbackLocale, string.Format("G-Audio © 2014-{0} Gregorio Zanon", num6)));
		this.credits.AddSingleCredit(new LocalizedString(fallbackLocale, string.Format("Steamworks.NET © 2013-{0} Riley Labrecque", num6)));
		this.credits.AddCreditBreak();
		this.credits.AddSingleCredit(new LocalizedString(fallbackLocale, string.Format("Mini Metro © 2013-{0} Codepoint Limited", num6)));
		this.credits.AddSingleCredit(new LocalizedString(fallbackLocale, string.Format("Mini Metro audio © 2015-{0} Richard Vreeland", num6)));
		this.credits.AddSingleCredit(new LocalizedString(fallbackLocale, string.Format("Mini Metro is a registered trademark of Codepoint Limited", num6)));
		this.credits.AddCreditBreak();
		this.credits.AddSingleCredit(new LocalizedString(fallbackLocale, string.Format("{0} ({1})", global::Version.Timestamp, global::Version.Name)));
		this.credits.Build(0f, 0f);
		base.LocalFrame.AddPanel(this.credits);
		Panel panel = new Panel(this.theme, -1f, false, null);
		Vector2 localPosition = base.GetLocalPosition(this.credits.GetPosition() - this.creditsOffset, new Vector2(0f, 0f));
		Vector2 vector = localPosition - (new Vector2(0f, this.credits.Dimensions.height) - this.creditsOffset);
		this.scrollPanel = panel.AddScrollPanel(localPosition, vector);
		this.scrollPanel.SignalPosition += this.UpdatePosition;
		this.scrollPanel.SignalAutoScrollEnd += this.OnAutoScrollEnd;
		this.sigilButton = panel.AddSigilButton(new Button.TouchEventDelegate(this.OnSigil));
		this.sigilButton.x = -170f;
		this.sigilButton.y = -150f;
		this.sigilButton.rotation = -14f;
		base.LocalFrame.AddPanel(panel, new Vector2(0f, 0f));
		base.Scale = homeScale;
		base.Position = new Vector2(homePosition.x - Futile.screen.width * 2f * (homeScale / 0.67185f), homePosition.y);
	}

	// Token: 0x06001AA0 RID: 6816 RVA: 0x000B4E6C File Offset: 0x000B306C
	public override void HandleTransitionIn(global::UI.Screen previousScreen)
	{
		base.HandleTransitionIn(previousScreen);
		this.UpdatePosition(base.GetLocalPosition(-this.creditsOffset, new Vector2(0f, 0f)), 0f, false);
		CreditsScreen.entryCount++;
		this.sigilButton.isVisible = CreditsScreen.entryCount > 1;
		bool isNightModeOn = Profile.Instance.IsNightModeOn;
		this.nzOnAir_Black_Sprite.isVisible = !isNightModeOn;
		this.nzOnAir_White_Sprite.isVisible = isNightModeOn;
	}

	// Token: 0x06001AA1 RID: 6817 RVA: 0x000B4EF4 File Offset: 0x000B30F4
	public override void HandleTransitionedIn()
	{
		if (this.scrollPanel != null)
		{
			Vector2 localPosition = base.GetLocalPosition(-this.creditsOffset, new Vector2(0f, 0f));
			Vector2 vector = localPosition - (new Vector2(0f, this.credits.Dimensions.height) - this.creditsOffset);
			this.scrollPanel.SetTouchCoordinates(localPosition, vector);
			this.scrollPanel.SetLocalPosition(localPosition);
			this.scrollPanel.AutoScroll(1f, 60f, 0f);
		}
	}

	// Token: 0x06001AA2 RID: 6818 RVA: 0x000B4F8F File Offset: 0x000B318F
	public override void HandleTransitionOut(global::UI.Screen nextScreen)
	{
		base.HandleTransitionOut(nextScreen);
		this.scrollPanel.CancelAutoScroll();
	}

	// Token: 0x06001AA3 RID: 6819 RVA: 0x000B4FA3 File Offset: 0x000B31A3
	public void OnAutoScrollEnd()
	{
		this.OnBack(null, null);
	}

	// Token: 0x06001AA4 RID: 6820 RVA: 0x000B4FAD File Offset: 0x000B31AD
	private void UpdatePosition(Vector2 position, float percentage, bool overThreshold)
	{
		position.y *= -1f;
		this.credits.SetPosition(position);
	}

	// Token: 0x06001AA5 RID: 6821 RVA: 0x000B4FCB File Offset: 0x000B31CB
	public override void FixedUpdate(TimeInterval time)
	{
		if (this.scrollPanel != null)
		{
			this.scrollPanel.Update(time);
		}
	}

	// Token: 0x06001AA6 RID: 6822 RVA: 0x000B4FE4 File Offset: 0x000B31E4
	public override void HandleThemeChanged(Theme theme)
	{
		base.HandleThemeChanged(theme);
		for (int i = 0; i < this.translationPanels.Count; i++)
		{
			this.translationPanels[i].HandleThemeChanged(theme);
		}
	}

	// Token: 0x06001AA7 RID: 6823 RVA: 0x000B5020 File Offset: 0x000B3220
	private void OnSigil(Button button, FTouch touch)
	{
		AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateEvent(AudioSystem.Instance.DspTime, AudioEventType.StartGame, base.Menu.City.City.Clock, 0.5f, 1f, null, -1f));
		base.Menu.StartGame(new Game(Main.IsModeSupported(GameMode.ZEN) ? GameMode.ZEN : GameMode.CLASSIC, null, new City(CityDatabase.Instance["canberra"], null, 0, false, true), null, false));
	}

	// Token: 0x06001AA8 RID: 6824 RVA: 0x000B50AC File Offset: 0x000B32AC
	private List<CreditsScreen.TranslationCredits> GetTranslationCredits()
	{
		LocaleDatabase instance = LocaleDatabase.Instance;
		List<CreditsScreen.TranslationCredits> list = new List<CreditsScreen.TranslationCredits>();
		if (instance.IsLocaleSelectable("ar"))
		{
			CreditsScreen.TranslationCredits translationCredits = new CreditsScreen.TranslationCredits("ar");
			translationCredits.AddCredit(new CreditsScreen.SingleCredit("Abdullah Hamed"));
			translationCredits.AddCredit(new CreditsScreen.SingleCredit("Farah Khalaf"));
			translationCredits.AddCredit(new CreditsScreen.DoubleCredit("Mohammad Baghdadi", "Hamoudi"));
			translationCredits.AddCredit(new CreditsScreen.SingleCredit("Wasim Salman"));
			list.Add(translationCredits);
		}
		if (instance.IsLocaleSelectable("be"))
		{
			CreditsScreen.TranslationCredits translationCredits2 = new CreditsScreen.TranslationCredits("be");
			translationCredits2.AddCredit(new CreditsScreen.SingleCredit("Maxim Haniyeu"));
			translationCredits2.AddCredit(new CreditsScreen.SingleCredit("Siargey Kachanovich"));
			list.Add(translationCredits2);
		}
		if (instance.IsLocaleSelectable("bg"))
		{
			CreditsScreen.TranslationCredits translationCredits3 = new CreditsScreen.TranslationCredits("bg");
			translationCredits3.AddCredit(new CreditsScreen.SingleCredit(new LocalizedString(LocaleDatabase.Instance.GetLocale("bg"), "Любомир Василев")));
			translationCredits3.AddCredit(new CreditsScreen.SingleCredit("Nileve"));
			list.Add(translationCredits3);
		}
		if (instance.IsLocaleSelectable("ca"))
		{
			CreditsScreen.TranslationCredits translationCredits4 = new CreditsScreen.TranslationCredits("ca");
			translationCredits4.AddCredit(new CreditsScreen.SingleCredit("Marc Riera Irigoyen"));
			translationCredits4.AddCredit(new CreditsScreen.SingleCredit("Ricard Codina"));
			translationCredits4.AddCredit(new CreditsScreen.SingleCredit("Santi Lapeña"));
			list.Add(translationCredits4);
		}
		if (instance.IsLocaleSelectable("cs"))
		{
			CreditsScreen.TranslationCredits translationCredits5 = new CreditsScreen.TranslationCredits("cs");
			translationCredits5.AddCredit(new CreditsScreen.DoubleCredit("Vít Macháček", "Aslanex"));
			translationCredits5.AddCredit(new CreditsScreen.SingleCredit("Daniel Peukert"));
			translationCredits5.AddCredit(new CreditsScreen.DoubleCredit("Jan Radosta", "Bramatton"));
			translationCredits5.AddCredit(new CreditsScreen.DoubleCredit("Matyáš Vavřín", "hranolka1407 [CZΣ]"));
			list.Add(translationCredits5);
		}
		if (instance.IsLocaleSelectable("cy"))
		{
			CreditsScreen.TranslationCredits translationCredits6 = new CreditsScreen.TranslationCredits("cy");
			translationCredits6.AddCredit(new CreditsScreen.SingleCredit("Cian Tudur"));
			translationCredits6.AddCredit(new CreditsScreen.SingleCredit("Llion Jones"));
			list.Add(translationCredits6);
		}
		if (instance.IsLocaleSelectable("da"))
		{
			CreditsScreen.TranslationCredits translationCredits7 = new CreditsScreen.TranslationCredits("da");
			translationCredits7.AddCredit(new CreditsScreen.SingleCredit("Ditte Duclert"));
			translationCredits7.AddCredit(new CreditsScreen.SingleCredit("Faheem Hussain"));
			translationCredits7.AddCredit(new CreditsScreen.DoubleCredit("Rasmus Dybro Larsen", "rDybro"));
			list.Add(translationCredits7);
		}
		if (instance.IsLocaleSelectable("de"))
		{
			CreditsScreen.TranslationCredits translationCredits8 = new CreditsScreen.TranslationCredits("de");
			translationCredits8.AddCredit(new CreditsScreen.SingleCredit("gandaro"));
			translationCredits8.AddCredit(new CreditsScreen.SingleCredit("Julius Becker"));
			translationCredits8.AddCredit(new CreditsScreen.SingleCredit("Mirja Maletzki"));
			translationCredits8.AddCredit(new CreditsScreen.SingleCredit("Ulli Kunz"));
			list.Add(translationCredits8);
		}
		if (instance.IsLocaleSelectable("el"))
		{
			CreditsScreen.TranslationCredits translationCredits9 = new CreditsScreen.TranslationCredits("el");
			translationCredits9.AddCredit(new CreditsScreen.SingleCredit("Firespin"));
			translationCredits9.AddCredit(new CreditsScreen.SingleCredit("Manos Konstantiniadis"));
			list.Add(translationCredits9);
		}
		if (instance.IsLocaleSelectable("es_ES"))
		{
			CreditsScreen.TranslationCredits translationCredits10 = new CreditsScreen.TranslationCredits("es_ES");
			translationCredits10.AddCredit(new CreditsScreen.SingleCredit("André Tamashiro"));
			translationCredits10.AddCredit(new CreditsScreen.SingleCredit("Elizabeth Jackson"));
			translationCredits10.AddCredit(new CreditsScreen.SingleCredit("Erwin Slim"));
			translationCredits10.AddCredit(new CreditsScreen.DoubleCredit("Juan José Garcés", "PsymonStark"));
			translationCredits10.AddCredit(new CreditsScreen.DoubleCredit("Ramón Méndez", "@Ramon_Mendez"));
			list.Add(translationCredits10);
		}
		if (instance.IsLocaleSelectable("fi"))
		{
			CreditsScreen.TranslationCredits translationCredits11 = new CreditsScreen.TranslationCredits("fi");
			translationCredits11.AddCredit(new CreditsScreen.SingleCredit("Jiri Grönroos"));
			list.Add(translationCredits11);
		}
		if (instance.IsLocaleSelectable("fr"))
		{
			CreditsScreen.TranslationCredits translationCredits12 = new CreditsScreen.TranslationCredits("fr");
			translationCredits12.AddCredit(new CreditsScreen.SingleCredit("Elizabeth Jackson"));
			translationCredits12.AddCredit(new CreditsScreen.SingleCredit("Erwin Slim"));
			translationCredits12.AddCredit(new CreditsScreen.DoubleCredit("Richard Archambault", "@richardmtl"));
			translationCredits12.AddCredit(new CreditsScreen.DoubleCredit("Sébastien Aperghis-Tramoni", "maddingue"));
			list.Add(translationCredits12);
		}
		if (instance.IsLocaleSelectable("hr"))
		{
			CreditsScreen.TranslationCredits translationCredits13 = new CreditsScreen.TranslationCredits("hr");
			translationCredits13.AddCredit(new CreditsScreen.SingleCredit("MrLazarV"));
			list.Add(translationCredits13);
		}
		if (instance.IsLocaleSelectable("hu"))
		{
			CreditsScreen.TranslationCredits translationCredits14 = new CreditsScreen.TranslationCredits("hu");
			translationCredits14.AddCredit(new CreditsScreen.DoubleCredit("Ádám Vitális", "Andrew Dawnbringer"));
			translationCredits14.AddCredit(new CreditsScreen.SingleCredit("NotShouting"));
			translationCredits14.AddCredit(new CreditsScreen.SingleCredit("Szabó Zsolt"));
			list.Add(translationCredits14);
		}
		if (instance.IsLocaleSelectable("id"))
		{
			CreditsScreen.TranslationCredits translationCredits15 = new CreditsScreen.TranslationCredits("id");
			translationCredits15.AddCredit(new CreditsScreen.DoubleCredit("Amir Hamzah", "Marshall"));
			list.Add(translationCredits15);
		}
		if (instance.IsLocaleSelectable("it"))
		{
			CreditsScreen.TranslationCredits translationCredits16 = new CreditsScreen.TranslationCredits("it");
			translationCredits16.AddCredit(new CreditsScreen.SingleCredit("Giacomo De Pietro"));
			translationCredits16.AddCredit(new CreditsScreen.DoubleCredit("Laura Innocenti", "laurainnocenti.com"));
			list.Add(translationCredits16);
		}
		if (instance.IsLocaleSelectable("ja"))
		{
			CreditsScreen.TranslationCredits translationCredits17 = new CreditsScreen.TranslationCredits("ja");
			translationCredits17.AddCredit(new CreditsScreen.SingleCredit("André Tamashiro"));
			translationCredits17.AddCredit(new CreditsScreen.SingleCredit("Gyeongmo Kim"));
			translationCredits17.AddCredit(new CreditsScreen.SingleCredit("Hidamari.Densha"));
			translationCredits17.AddCredit(new CreditsScreen.SingleCredit("Iori Honda"));
			list.Add(translationCredits17);
		}
		if (instance.IsLocaleSelectable("ko"))
		{
			CreditsScreen.TranslationCredits translationCredits18 = new CreditsScreen.TranslationCredits("ko");
			translationCredits18.AddCredit(new CreditsScreen.SingleCredit("André Tamashiro"));
			translationCredits18.AddCredit(new CreditsScreen.DoubleCredit("BaDa Lim", "MiRiKan"));
			translationCredits18.AddCredit(new CreditsScreen.SingleCredit("Gyeongmo Kim"));
			translationCredits18.AddCredit(new CreditsScreen.SingleCredit("Ko HyeonBeen"));
			translationCredits18.AddCredit(new CreditsScreen.SingleCredit("Mio Honda"));
			translationCredits18.AddCredit(new CreditsScreen.SingleCredit(new LocalizedString(LocaleDatabase.Instance.GetLocale("ko"), "권기동")));
			translationCredits18.AddCredit(new CreditsScreen.SingleCredit("YJSoft"));
			list.Add(translationCredits18);
		}
		if (instance.IsLocaleSelectable("mi"))
		{
			CreditsScreen.TranslationCredits translationCredits19 = new CreditsScreen.TranslationCredits("mi");
			translationCredits19.AddCredit(new CreditsScreen.SingleCredit("Raniera Harrison"));
			translationCredits19.AddCredit(new CreditsScreen.SingleCredit("Te Waata Cribb"));
			list.Add(translationCredits19);
		}
		if (instance.IsLocaleSelectable("ms"))
		{
			CreditsScreen.TranslationCredits translationCredits20 = new CreditsScreen.TranslationCredits("ms");
			translationCredits20.AddCredit(new CreditsScreen.DoubleCredit("Amir Hamzah", "Marshall"));
			list.Add(translationCredits20);
		}
		if (instance.IsLocaleSelectable("nl"))
		{
			CreditsScreen.TranslationCredits translationCredits21 = new CreditsScreen.TranslationCredits("nl");
			translationCredits21.AddCredit(new CreditsScreen.SingleCredit("Erwin Slim"));
			translationCredits21.AddCredit(new CreditsScreen.SingleCredit("Joris Pelgröm"));
			translationCredits21.AddCredit(new CreditsScreen.SingleCredit("Len Kromkamp"));
			translationCredits21.AddCredit(new CreditsScreen.SingleCredit("Matthijs Töpfer"));
			translationCredits21.AddCredit(new CreditsScreen.SingleCredit("Tom Greep"));
			list.Add(translationCredits21);
		}
		if (instance.IsLocaleSelectable("no"))
		{
			CreditsScreen.TranslationCredits translationCredits22 = new CreditsScreen.TranslationCredits("no");
			translationCredits22.AddCredit(new CreditsScreen.SingleCredit("Arnstein1986"));
			translationCredits22.AddCredit(new CreditsScreen.SingleCredit("Happy Salmon Translations"));
			translationCredits22.AddCredit(new CreditsScreen.SingleCredit("Ollfkaih"));
			list.Add(translationCredits22);
		}
		if (instance.IsLocaleSelectable("pl"))
		{
			CreditsScreen.TranslationCredits translationCredits23 = new CreditsScreen.TranslationCredits("pl");
			translationCredits23.AddCredit(new CreditsScreen.SingleCredit("Adrian Małagocki"));
			translationCredits23.AddCredit(new CreditsScreen.SingleCredit("Aleksandra Brewer"));
			translationCredits23.AddCredit(new CreditsScreen.SingleCredit("Mateusz Górzyński"));
			translationCredits23.AddCredit(new CreditsScreen.SingleCredit("Robert Reimus"));
			list.Add(translationCredits23);
		}
		if (instance.IsLocaleSelectable("pt_BR"))
		{
			CreditsScreen.TranslationCredits translationCredits24 = new CreditsScreen.TranslationCredits("pt_BR");
			translationCredits24.AddCredit(new CreditsScreen.SingleCredit("André Tamashiro"));
			translationCredits24.AddCredit(new CreditsScreen.SingleCredit("Lucas Varela"));
			translationCredits24.AddCredit(new CreditsScreen.SingleCredit("Marcelo Nick"));
			list.Add(translationCredits24);
		}
		if (instance.IsLocaleSelectable("pt_PT"))
		{
			CreditsScreen.TranslationCredits translationCredits25 = new CreditsScreen.TranslationCredits("pt_PT");
			translationCredits25.AddCredit(new CreditsScreen.SingleCredit("André Tamashiro"));
			list.Add(translationCredits25);
		}
		if (instance.IsLocaleSelectable("ru"))
		{
			CreditsScreen.TranslationCredits translationCredits26 = new CreditsScreen.TranslationCredits("ru");
			translationCredits26.AddCredit(new CreditsScreen.DoubleCredit("Alexander Khalkin", "ekze"));
			translationCredits26.AddCredit(new CreditsScreen.SingleCredit("Alexander Lunkin"));
			translationCredits26.AddCredit(new CreditsScreen.DoubleCredit("Max Mekenya", "CJMAXiK"));
			translationCredits26.AddCredit(new CreditsScreen.SingleCredit("Maxim Haniyeu"));
			translationCredits26.AddCredit(new CreditsScreen.SingleCredit("Vitaliy Dzivoronyuk"));
			translationCredits26.AddCredit(new CreditsScreen.DoubleCredit("Vova Vdovicenco", "Sparks"));
			list.Add(translationCredits26);
		}
		if (instance.IsLocaleSelectable("sk"))
		{
			CreditsScreen.TranslationCredits translationCredits27 = new CreditsScreen.TranslationCredits("sk");
			translationCredits27.AddCredit(new CreditsScreen.DoubleCredit("Jan Radosta", "Bramatton"));
			translationCredits27.AddCredit(new CreditsScreen.SingleCredit("Tomáš Petrík"));
			list.Add(translationCredits27);
		}
		if (instance.IsLocaleSelectable("sl"))
		{
			CreditsScreen.TranslationCredits translationCredits28 = new CreditsScreen.TranslationCredits("sl");
			translationCredits28.AddCredit(new CreditsScreen.SingleCredit("BirdCute"));
			list.Add(translationCredits28);
		}
		if (instance.IsLocaleSelectable("sr"))
		{
			CreditsScreen.TranslationCredits translationCredits29 = new CreditsScreen.TranslationCredits("sr");
			translationCredits29.AddCredit(new CreditsScreen.SingleCredit("MrLazarV"));
			list.Add(translationCredits29);
		}
		if (instance.IsLocaleSelectable("sv_SE"))
		{
			CreditsScreen.TranslationCredits translationCredits30 = new CreditsScreen.TranslationCredits("sv_SE");
			translationCredits30.AddCredit(new CreditsScreen.SingleCredit("Dennis Fluttershy"));
			translationCredits30.AddCredit(new CreditsScreen.DoubleCredit("Jeff Yellow", "jeffyellow404"));
			list.Add(translationCredits30);
		}
		if (instance.IsLocaleSelectable("sv_FI"))
		{
			CreditsScreen.TranslationCredits translationCredits31 = new CreditsScreen.TranslationCredits("sv_FI");
			translationCredits31.AddCredit(new CreditsScreen.SingleCredit("Dennis Fluttershy"));
			list.Add(translationCredits31);
		}
		if (instance.IsLocaleSelectable("tr"))
		{
			CreditsScreen.TranslationCredits translationCredits32 = new CreditsScreen.TranslationCredits("tr");
			translationCredits32.AddCredit(new CreditsScreen.SingleCredit("Özer ŞAHİN"));
			list.Add(translationCredits32);
		}
		if (instance.IsLocaleSelectable("uk"))
		{
			CreditsScreen.TranslationCredits translationCredits33 = new CreditsScreen.TranslationCredits("uk");
			translationCredits33.AddCredit(new CreditsScreen.SingleCredit("Ruslan Belziuk"));
			translationCredits33.AddCredit(new CreditsScreen.SingleCredit("Tim Babych"));
			list.Add(translationCredits33);
		}
		if (instance.IsLocaleSelectable("zh_CN"))
		{
			CreditsScreen.TranslationCredits translationCredits34 = new CreditsScreen.TranslationCredits("zh_CN");
			translationCredits34.AddCredit(new CreditsScreen.SingleCredit("Colt Ma"));
			translationCredits34.AddCredit(new CreditsScreen.SingleCredit("YFdyh000"));
			list.Add(translationCredits34);
		}
		if (instance.IsLocaleSelectable("zh_TW"))
		{
			CreditsScreen.TranslationCredits translationCredits35 = new CreditsScreen.TranslationCredits("zh_TW");
			translationCredits35.AddCredit(new CreditsScreen.SingleCredit("Hope Chen"));
			translationCredits35.AddCredit(new CreditsScreen.DoubleCredit("Ivan Niu", "@ivansomia"));
			translationCredits35.AddCredit(new CreditsScreen.SingleCredit("Kunigumi Yen"));
			list.Add(translationCredits35);
		}
		if (instance.IsLocaleSelectable("zh_HK"))
		{
			CreditsScreen.TranslationCredits translationCredits36 = new CreditsScreen.TranslationCredits("zh_HK");
			translationCredits36.AddCredit(new CreditsScreen.DoubleCredit("Ivan Ip", "lifehome"));
			translationCredits36.AddCredit(new CreditsScreen.DoubleCredit("Matthew Chan", "Nazca"));
			list.Add(translationCredits36);
		}
		int i = 0;
		while (i < list.Count)
		{
			CreditsScreen.TranslationCredits translationCredits37 = list[i];
			if (LocaleDatabase.Instance.IsLocaleSelectable(translationCredits37.localeId))
			{
				i++;
			}
			else
			{
				list.RemoveAt(i);
			}
		}
		return list;
	}

	// Token: 0x0400123D RID: 4669
	private SigilButton sigilButton;

	// Token: 0x0400123E RID: 4670
	private static int entryCount;

	// Token: 0x0400123F RID: 4671
	private Panel credits;

	// Token: 0x04001240 RID: 4672
	private Vector2 creditsOffset;

	// Token: 0x04001241 RID: 4673
	private ScrollPanel scrollPanel;

	// Token: 0x04001242 RID: 4674
	private FSprite nzOnAir_White_Sprite;

	// Token: 0x04001243 RID: 4675
	private FSprite nzOnAir_Black_Sprite;

	// Token: 0x04001244 RID: 4676
	private List<Panel> translationPanels;

	// Token: 0x02000260 RID: 608
	public interface ICredit
	{
		// Token: 0x17000725 RID: 1829
		// (get) Token: 0x06001AA9 RID: 6825
		bool HasNickname { get; }

		// Token: 0x06001AAA RID: 6826
		float AddToPanel(Panel panel, bool forceDoubleCredit);

		// Token: 0x06001AAB RID: 6827
		void TranslateLabels(float translation);
	}

	// Token: 0x02000261 RID: 609
	public class SingleCredit : CreditsScreen.ICredit
	{
		// Token: 0x06001AAC RID: 6828 RVA: 0x000B5C90 File Offset: 0x000B3E90
		public SingleCredit(LocalizedString name)
		{
			this.name = name;
		}

		// Token: 0x06001AAD RID: 6829 RVA: 0x000B5C9F File Offset: 0x000B3E9F
		public SingleCredit(string name)
		{
			this.name = new LocalizedString(LocaleDatabase.Instance.FallbackLocale, name);
		}

		// Token: 0x17000726 RID: 1830
		// (get) Token: 0x06001AAE RID: 6830 RVA: 0x00003D18 File Offset: 0x00001F18
		public bool HasNickname
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06001AAF RID: 6831 RVA: 0x000B5CC0 File Offset: 0x000B3EC0
		public float AddToPanel(Panel panel, bool forceDoubleCredit)
		{
			this.label = (forceDoubleCredit ? panel.AddDoubleCredit(this.name)[0] : panel.AddSingleCredit(this.name));
			if (forceDoubleCredit)
			{
				return this.label.textRect.width * -0.5f;
			}
			return 0f;
		}

		// Token: 0x06001AB0 RID: 6832 RVA: 0x000B5D18 File Offset: 0x000B3F18
		public void TranslateLabels(float translation)
		{
			this.label.x += translation;
		}

		// Token: 0x04001245 RID: 4677
		private LocalizedString name;

		// Token: 0x04001246 RID: 4678
		private FLabel label;
	}

	// Token: 0x02000262 RID: 610
	public class DoubleCredit : CreditsScreen.ICredit
	{
		// Token: 0x06001AB1 RID: 6833 RVA: 0x000B5D2D File Offset: 0x000B3F2D
		public DoubleCredit(LocalizedString name, LocalizedString nickname)
		{
			this.name = name;
			this.nickname = nickname;
		}

		// Token: 0x06001AB2 RID: 6834 RVA: 0x000B5D43 File Offset: 0x000B3F43
		public DoubleCredit(string name, string nickname)
		{
			this.name = new LocalizedString(LocaleDatabase.Instance.FallbackLocale, name);
			this.nickname = new LocalizedString(LocaleDatabase.Instance.FallbackLocale, nickname);
		}

		// Token: 0x17000727 RID: 1831
		// (get) Token: 0x06001AB3 RID: 6835 RVA: 0x0000F230 File Offset: 0x0000D430
		public bool HasNickname
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06001AB4 RID: 6836 RVA: 0x000B5D78 File Offset: 0x000B3F78
		public float AddToPanel(Panel panel, bool forceDoubleCredit)
		{
			this.labels = panel.AddDoubleCredit(this.name, this.nickname);
			return this.labels[0].textRect.width * -0.5f + this.labels[1].textRect.width * 0.5f;
		}

		// Token: 0x06001AB5 RID: 6837 RVA: 0x000B5DDC File Offset: 0x000B3FDC
		public void TranslateLabels(float translation)
		{
			for (int i = 0; i < this.labels.Count; i++)
			{
				this.labels[i].x += translation;
			}
		}

		// Token: 0x04001247 RID: 4679
		private LocalizedString name;

		// Token: 0x04001248 RID: 4680
		private LocalizedString nickname;

		// Token: 0x04001249 RID: 4681
		private List<FLabel> labels;
	}

	// Token: 0x02000263 RID: 611
	private class TranslationCredits
	{
		// Token: 0x06001AB6 RID: 6838 RVA: 0x000B5E18 File Offset: 0x000B4018
		public TranslationCredits(string localeId)
		{
			this.localeId = localeId;
		}

		// Token: 0x06001AB7 RID: 6839 RVA: 0x000B5E32 File Offset: 0x000B4032
		public void AddCredit(CreditsScreen.ICredit credit)
		{
			this.credits.Add(credit);
		}

		// Token: 0x06001AB8 RID: 6840 RVA: 0x000B5E40 File Offset: 0x000B4040
		public void AddToPanel(Panel panel)
		{
			Locale locale = LocaleDatabase.Instance.GetLocale(this.localeId);
			panel.AddCreditSection(new LocalizedString(locale, locale.Name));
			bool flag = false;
			for (int i = 0; i < this.credits.Count; i++)
			{
				if (this.credits[i].HasNickname)
				{
					flag = true;
					break;
				}
			}
			float num = float.MaxValue;
			float num2 = float.MinValue;
			for (int j = 0; j < this.credits.Count; j++)
			{
				float num3 = this.credits[j].AddToPanel(panel, flag);
				num = Math.Min(num, num3);
				num2 = Math.Max(num2, num3);
			}
			float num4 = (num2 + num) * -0.5f;
			for (int k = 0; k < this.credits.Count; k++)
			{
				this.credits[k].TranslateLabels(num4);
			}
		}

		// Token: 0x0400124A RID: 4682
		public string localeId;

		// Token: 0x0400124B RID: 4683
		private List<CreditsScreen.ICredit> credits = new List<CreditsScreen.ICredit>();
	}
}
