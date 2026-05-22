using System;
using System.Collections.Generic;
using Metro;
using UnityEngine;

namespace UI
{
	// Token: 0x020003C7 RID: 967
	public class Panel : FContainer
	{
		// Token: 0x170009C0 RID: 2496
		// (get) Token: 0x060027AF RID: 10159 RVA: 0x000F4DC4 File Offset: 0x000F2FC4
		// (set) Token: 0x060027B0 RID: 10160 RVA: 0x000F4DCC File Offset: 0x000F2FCC
		public bool TransformElementsLocally { get; set; }

		// Token: 0x170009C1 RID: 2497
		// (get) Token: 0x060027B1 RID: 10161 RVA: 0x000F4DD5 File Offset: 0x000F2FD5
		private static global::Font GenericFont
		{
			get
			{
				if (!Main.IsMobile)
				{
					return Panel.DESKTOP_FONT;
				}
				if (!Main.Instance.IsTablet)
				{
					return Panel.MOBILE_FONT;
				}
				return Panel.MOBILE_TABLET_FONT;
			}
		}

		// Token: 0x060027B2 RID: 10162 RVA: 0x000F4DFC File Offset: 0x000F2FFC
		public Panel(Theme theme, float width = -1f, bool isWidthMaxElementWidth = false, ButtonContext sharedButtonContext = null)
		{
			this.theme = theme;
			this.geoPartitionId = Main.Instance.Scene.MenuGeoPartitionId;
			this.detailPartitionId = Main.Instance.Scene.MenuDetailPartitionId;
			this.dimensions.width = width;
			this.dimensions.height = 0f;
			this.isWidthMaxElementWidth = isWidthMaxElementWidth;
			if (sharedButtonContext != null)
			{
				this.buttonContext = sharedButtonContext;
				this.ownsButtonContext = false;
			}
			this.AddChild(this.body);
			base.ListenForEarlyUpdate(new Futile.FutileUpdateDelegate(this.HandleUpdate));
		}

		// Token: 0x060027B3 RID: 10163 RVA: 0x000F4ED5 File Offset: 0x000F30D5
		public void CreateButtonContext()
		{
			if (this.buttonContext != null && this.ownsButtonContext)
			{
				this.buttonContext.Release();
			}
			this.buttonContext = new ButtonContext();
			this.ownsButtonContext = true;
		}

		// Token: 0x060027B4 RID: 10164 RVA: 0x000F4F04 File Offset: 0x000F3104
		public virtual void Release()
		{
			if (this.ownsButtonContext && this.buttonContext != null)
			{
				this.buttonContext.Release();
			}
		}

		// Token: 0x170009C2 RID: 2498
		// (get) Token: 0x060027B5 RID: 10165 RVA: 0x000F4F21 File Offset: 0x000F3121
		public ButtonContext ButtonContext
		{
			get
			{
				return this.buttonContext;
			}
		}

		// Token: 0x060027B6 RID: 10166 RVA: 0x000F4F2C File Offset: 0x000F312C
		public void Clear()
		{
			this.body.RemoveAllChildren();
			if (this.ownsButtonContext && this.buttonContext != null)
			{
				this.buttonContext.Clear();
			}
			this.elements.Clear();
			this.labels.Clear();
			this.isBuilding = true;
			this.cursor = 0f;
			this.margin = 0f;
			this.rowHeight = -1f;
		}

		// Token: 0x060027B7 RID: 10167 RVA: 0x000F4FA0 File Offset: 0x000F31A0
		public void BeginRow()
		{
			this.EndRow(null);
			this.rowHeight = 0f;
			this.margin = 0f;
		}

		// Token: 0x060027B8 RID: 10168 RVA: 0x000F4FD4 File Offset: 0x000F31D4
		public void EndRow(Color32? backgroundColor = null)
		{
			if (this.rowHeight >= 0f)
			{
				if (this.rowHeight > 0f && backgroundColor != null)
				{
					FPath fpath = new FPath(4, true);
					fpath.SetPoint(0, new Vector2(0f, 0f));
					fpath.SetPoint(1, new Vector2(this.dimensions.width, 0f));
					fpath.SetPoint(2, new Vector2(this.dimensions.width, -this.rowHeight));
					fpath.SetPoint(3, new Vector2(0f, -this.rowHeight));
					FGeoSprite fgeoSprite = new FGeoSprite(fpath.Fill(FFillType.TriangleFanMidpoint, null, true), this.geoPartitionId, 0, null, -1, null);
					fgeoSprite.y = -this.cursor;
					fgeoSprite.color = backgroundColor.Value;
					this.body.AddChild(fgeoSprite);
					fgeoSprite.MoveToBack();
				}
				this.cursor += this.rowHeight;
				this.rowHeight = -1f;
				this.margin = 0f;
			}
		}

		// Token: 0x060027B9 RID: 10169 RVA: 0x000F50F1 File Offset: 0x000F32F1
		public void AddWhitespace(float height)
		{
			this.cursor += height;
		}

		// Token: 0x060027BA RID: 10170 RVA: 0x000F5104 File Offset: 0x000F3304
		public Label AddTitle(StringKey titleText, global::Font font = null, TextHeight height = TextHeight.LINE, float topMargin = 10f, float bottomMargin = 10f, int layer = 1)
		{
			return this.AddText(titleText, (font == null) ? FontDatabase.Helvetica110Bold : font, Constants.BLACK, height, topMargin, bottomMargin, false, TextJustification.DontBreak, layer);
		}

		// Token: 0x060027BB RID: 10171 RVA: 0x000F5134 File Offset: 0x000F3334
		public Label AddTitle(LocalizedString titleText, global::Font font, TextHeight height = TextHeight.LINE, float topMargin = 10f, float bottomMargin = 10f)
		{
			return this.AddText(titleText, font, Constants.BLACK, height, topMargin, bottomMargin, false, TextJustification.DontBreak);
		}

		// Token: 0x060027BC RID: 10172 RVA: 0x000F5158 File Offset: 0x000F3358
		public Label AddParagraph(StringKey text, global::Font font = null, TextJustification justify = TextJustification.DontBreak, float topMargin = 4f, float bottomMargin = 4f, int layer = 1)
		{
			return this.AddText(text, (font == null) ? FontDatabase.Helvetica18 : font, Constants.BLACK, TextHeight.LINE, topMargin, bottomMargin, false, justify, layer);
		}

		// Token: 0x060027BD RID: 10173 RVA: 0x000F5188 File Offset: 0x000F3388
		public Label AddParagraph(LocalizedString text, global::Font font = null, TextJustification justify = TextJustification.DontBreak, float topMargin = 4f, float bottomMargin = 4f)
		{
			return this.AddText(text, (font == null) ? FontDatabase.Helvetica18 : font, Constants.BLACK, TextHeight.LINE, topMargin, bottomMargin, false, justify);
		}

		// Token: 0x060027BE RID: 10174 RVA: 0x000F51B4 File Offset: 0x000F33B4
		public Label AddText(StringKey text, global::Font font, CircadianColor color, TextHeight height = TextHeight.LINE, float topMargin = 0f, float bottomMargin = 0f, bool alignToPixel = false, TextJustification justify = TextJustification.DontBreak, int layer = 1)
		{
			Label label = new Label(this.theme, text, font, color, justify, this.Dimensions.width, this.detailPartitionId, layer, this.TransformElementsLocally ? this.body : null);
			this.labels.Add(label);
			return this.AddText(label, height, topMargin, bottomMargin, alignToPixel);
		}

		// Token: 0x060027BF RID: 10175 RVA: 0x000F5214 File Offset: 0x000F3414
		public Label AddText(LocalizedString text, global::Font font, CircadianColor color, TextHeight height = TextHeight.LINE, float topMargin = 0f, float bottomMargin = 0f, bool alignToPixel = false, TextJustification justify = TextJustification.DontBreak)
		{
			Label label = new Label(this.theme, text, font, color, justify, this.Dimensions.width, this.detailPartitionId, 1, this.TransformElementsLocally ? this.body : null);
			this.labels.Add(label);
			return this.AddText(label, height, topMargin, bottomMargin, false);
		}

		// Token: 0x060027C0 RID: 10176 RVA: 0x000F5274 File Offset: 0x000F3474
		public SpriteButton AddSpriteButton(string atlasName, float scale)
		{
			global::Metro.Debug.Assert(this.isBuilding);
			if (this.buttonContext == null)
			{
				this.buttonContext = new ButtonContext();
			}
			SpriteButton spriteButton = new SpriteButton(atlasName, scale, this.buttonContext);
			this.body.AddChild(spriteButton);
			this.elements.Add(spriteButton);
			spriteButton.IsLocked = this.IsLocked;
			return spriteButton;
		}

		// Token: 0x060027C1 RID: 10177 RVA: 0x000F52D4 File Offset: 0x000F34D4
		public LabelButton AddButton(StringKey text, ButtonFlags flags, Icon icon, Button.TouchEventDelegate signalDelegate, float anchorX = 0f, KeyCode shortcutKey = KeyCode.None, int layer = 1, bool useCursor = true)
		{
			global::Metro.Debug.Assert(this.isBuilding);
			if (this.buttonContext == null)
			{
				this.buttonContext = new ButtonContext();
			}
			return this.AddButton(new LabelButton(this.theme, text, this.GetButtonFont(flags), this.GetButtonTextColor(flags), this.GetButtonColor(flags), icon, anchorX, 0.5f, this.buttonContext, layer, null)
			{
				ShortcutKey = shortcutKey
			}, signalDelegate, useCursor, -1f);
		}

		// Token: 0x060027C2 RID: 10178 RVA: 0x000F534C File Offset: 0x000F354C
		public LabelButton AddButton(StringKey text, ButtonFlags flags, Icon icon, Icon inlineIcon, CircadianColor backgroundColor, Button.TouchEventDelegate signalDelegate, float anchorX = 0f, KeyCode shortcutKey = KeyCode.None, int layer = 1)
		{
			global::Metro.Debug.Assert(this.isBuilding);
			if (this.buttonContext == null)
			{
				this.buttonContext = new ButtonContext();
			}
			return this.AddButton(new LabelButton(this.theme, text, this.GetButtonFont(flags), this.GetButtonTextColor(flags), backgroundColor, icon, anchorX, 0.5f, this.buttonContext, layer, inlineIcon)
			{
				ShortcutKey = shortcutKey
			}, signalDelegate, true, -1f);
		}

		// Token: 0x060027C3 RID: 10179 RVA: 0x000F53C0 File Offset: 0x000F35C0
		public LabelButton AddButton(Icon primaryIcon, ButtonFlags flags, Icon icon, Button.TouchEventDelegate signalDelegate, float anchorX = 0f, int layer = 1, float marginOverride = -1f)
		{
			global::Metro.Debug.Assert(this.isBuilding);
			if (this.buttonContext == null)
			{
				this.buttonContext = new ButtonContext();
			}
			global::Font buttonFont = this.GetButtonFont(flags);
			primaryIcon.Size = buttonFont.GetFFont(LocaleDatabase.Instance.FallbackLocale).lineHeight / Main.AspectRatioDelta;
			LabelButton labelButton = new LabelButton(this.theme, primaryIcon, this.GetButtonColor(flags), icon, anchorX, 0.5f, this.buttonContext, layer);
			return this.AddButton(labelButton, signalDelegate, true, marginOverride);
		}

		// Token: 0x060027C4 RID: 10180 RVA: 0x000F5444 File Offset: 0x000F3644
		public ReplayButton AddReplayButton(ButtonFlags flags, Button.TouchEventDelegate signalDelegate, float anchorX = 0f)
		{
			global::Metro.Debug.Assert(this.isBuilding);
			if (this.buttonContext == null)
			{
				this.buttonContext = new ButtonContext();
			}
			global::Font buttonFont = this.GetButtonFont(flags);
			Icon icon = new Icon(this.theme, Icon.Type.MOVIE, Constants.PERSISTENT_WHITE, false, -1f, 1);
			icon.Size = buttonFont.GetFFont(LocaleDatabase.Instance.FallbackLocale).lineHeight / Main.AspectRatioDelta;
			ReplayButton replayButton = new ReplayButton(this.theme, icon, this.GetButtonColor(flags), anchorX, 0.5f, this.buttonContext);
			this.AddButton(replayButton, signalDelegate, true, -1f);
			return replayButton;
		}

		// Token: 0x060027C5 RID: 10181 RVA: 0x000F54E4 File Offset: 0x000F36E4
		public RadioButton AddRadioButton(StringKey text, CircadianColor selectedColor, ButtonFlags flags, Button.TouchEventDelegate signalDelegate, float anchorX = 0f, KeyCode shortcutKey = KeyCode.None)
		{
			global::Metro.Debug.Assert(this.isBuilding);
			if (this.buttonContext == null)
			{
				this.buttonContext = new ButtonContext();
			}
			RadioButton radioButton = new RadioButton(this.theme, text, this.GetButtonFont(flags), this.GetButtonTextColor(flags), this.GetButtonColor(flags), selectedColor, anchorX, 0.5f, this.buttonContext);
			radioButton.ShortcutKey = shortcutKey;
			this.AddButton(radioButton, signalDelegate, true, -1f);
			return radioButton;
		}

		// Token: 0x060027C6 RID: 10182 RVA: 0x000F5558 File Offset: 0x000F3758
		public IconButton AddIconButton(Icon icon, Button.TouchEventDelegate signalDelegate, float touchThreshold = 0f, KeyCode shortcutKey = KeyCode.None)
		{
			global::Metro.Debug.Assert(this.isBuilding);
			if (this.buttonContext == null)
			{
				this.buttonContext = new ButtonContext();
			}
			IconButton iconButton = new IconButton(icon, touchThreshold, this.buttonContext);
			iconButton.ShortcutKey = shortcutKey;
			this.SetAutoWidth(iconButton.Dimensions.width + iconButton.Dimensions.x);
			iconButton.y = -this.cursor + iconButton.Dimensions.y;
			this.cursor += iconButton.Dimensions.height;
			if (signalDelegate != null)
			{
				iconButton.SignalRelease += signalDelegate;
			}
			this.body.AddChild(iconButton);
			this.elements.Add(iconButton);
			return iconButton;
		}

		// Token: 0x060027C7 RID: 10183 RVA: 0x000F5618 File Offset: 0x000F3818
		public CityButton AddCityButton(CityDefinition city, Button.TouchEventDelegate signalDelegate)
		{
			global::Metro.Debug.Assert(this.isBuilding);
			if (this.buttonContext == null)
			{
				this.buttonContext = new ButtonContext();
			}
			CityButton cityButton = new CityButton(this.theme, city, this.buttonContext);
			if (city.AlternateCity != null)
			{
				cityButton.AddAlternateCity(this.theme, city.AlternateCity);
			}
			if (signalDelegate != null)
			{
				cityButton.SignalRelease += signalDelegate;
			}
			this.body.AddChild(cityButton);
			this.elements.Add(cityButton);
			return cityButton;
		}

		// Token: 0x060027C8 RID: 10184 RVA: 0x000F5694 File Offset: 0x000F3894
		public CityButton AddResumeGameButton(GameArchive gameArchive, Button.TouchEventDelegate signalDelegate)
		{
			global::Metro.Debug.Assert(this.isBuilding);
			if (this.buttonContext == null)
			{
				this.buttonContext = new ButtonContext();
			}
			CityButton cityButton = new CityButton(this.theme, gameArchive, this.buttonContext);
			if (signalDelegate != null)
			{
				cityButton.SignalRelease += signalDelegate;
			}
			this.body.AddChild(cityButton);
			this.elements.Add(cityButton);
			return cityButton;
		}

		// Token: 0x060027C9 RID: 10185 RVA: 0x000F56F8 File Offset: 0x000F38F8
		public UgcHelpButton AddUgcHelpButton(Button.TouchEventDelegate signalDelegate)
		{
			global::Metro.Debug.Assert(this.isBuilding);
			if (this.buttonContext == null)
			{
				this.buttonContext = new ButtonContext();
			}
			UgcHelpButton ugcHelpButton = new UgcHelpButton(this.theme, this.buttonContext);
			if (signalDelegate != null)
			{
				ugcHelpButton.SignalRelease += signalDelegate;
			}
			this.body.AddChild(ugcHelpButton);
			this.elements.Add(ugcHelpButton);
			return ugcHelpButton;
		}

		// Token: 0x060027CA RID: 10186 RVA: 0x000F5758 File Offset: 0x000F3958
		public ProfileButton AddProfileButton(AaProfileData aaProfile, Button.TouchEventDelegate signalDelegate)
		{
			global::Metro.Debug.Assert(this.isBuilding);
			if (this.buttonContext == null)
			{
				this.buttonContext = new ButtonContext();
			}
			ProfileButton profileButton = new ProfileButton(this.theme, aaProfile, this.buttonContext);
			if (signalDelegate != null)
			{
				profileButton.SignalRelease += signalDelegate;
			}
			this.body.AddChild(profileButton);
			this.elements.Add(profileButton);
			return profileButton;
		}

		// Token: 0x060027CB RID: 10187 RVA: 0x000F57BC File Offset: 0x000F39BC
		public CreateProfileButton AddCreateProfileButton(Button.TouchEventDelegate signalDelegate)
		{
			global::Metro.Debug.Assert(this.isBuilding);
			if (this.buttonContext == null)
			{
				this.buttonContext = new ButtonContext();
			}
			CreateProfileButton createProfileButton = new CreateProfileButton(this.theme, this.buttonContext);
			if (signalDelegate != null)
			{
				createProfileButton.SignalRelease += signalDelegate;
			}
			this.body.AddChild(createProfileButton);
			this.elements.Add(createProfileButton);
			return createProfileButton;
		}

		// Token: 0x060027CC RID: 10188 RVA: 0x000F581C File Offset: 0x000F3A1C
		public SigilButton AddSigilButton(Button.TouchEventDelegate signalDelegate)
		{
			global::Metro.Debug.Assert(this.isBuilding);
			if (this.buttonContext == null)
			{
				this.buttonContext = new ButtonContext();
			}
			SigilButton sigilButton = new SigilButton(this.theme, this.buttonContext);
			if (signalDelegate != null)
			{
				sigilButton.SignalRelease += signalDelegate;
			}
			this.body.AddChild(sigilButton);
			this.elements.Add(sigilButton);
			return sigilButton;
		}

		// Token: 0x060027CD RID: 10189 RVA: 0x000F587C File Offset: 0x000F3A7C
		public TickButton AddTickButton(float size, int layer, Button.TouchEventDelegate signalDelegate)
		{
			global::Metro.Debug.Assert(this.isBuilding);
			if (this.buttonContext == null)
			{
				this.buttonContext = new ButtonContext();
			}
			TickButton tickButton = new TickButton(this.theme, size, layer, this.buttonContext);
			if (signalDelegate != null)
			{
				tickButton.SignalRelease += signalDelegate;
			}
			this.body.AddChild(tickButton);
			this.elements.Add(tickButton);
			return tickButton;
		}

		// Token: 0x060027CE RID: 10190 RVA: 0x000F58E0 File Offset: 0x000F3AE0
		public CrossButton AddCrossButton(float size, int layer, Button.TouchEventDelegate signalDelegate)
		{
			global::Metro.Debug.Assert(this.isBuilding);
			if (this.buttonContext == null)
			{
				this.buttonContext = new ButtonContext();
			}
			CrossButton crossButton = new CrossButton(this.theme, size, layer, this.buttonContext);
			if (signalDelegate != null)
			{
				crossButton.SignalRelease += signalDelegate;
			}
			this.body.AddChild(crossButton);
			this.elements.Add(crossButton);
			return crossButton;
		}

		// Token: 0x060027CF RID: 10191 RVA: 0x000F5944 File Offset: 0x000F3B44
		public ScrollPanel AddScrollPanel(Vector2 left, Vector2 right)
		{
			global::Metro.Debug.Assert(this.isBuilding);
			ScrollPanel scrollPanel = new ScrollPanel(left, right);
			this.body.AddChild(scrollPanel);
			this.elements.Add(scrollPanel);
			return scrollPanel;
		}

		// Token: 0x060027D0 RID: 10192 RVA: 0x000F5980 File Offset: 0x000F3B80
		public OutlineIconCheckbox AddCheckbox(StringId labelId, CheckboxStyle style, bool initialState, Checkbox.SignalDelegate changeDelegate, float anchorX = -1f, bool isEnabled = true, int layer = 1)
		{
			global::Metro.Debug.Assert(this.isBuilding);
			this.SetTopMargin(12f);
			global::Font font = ((style == CheckboxStyle.OPTION) ? Panel.GenericFont : FontDatabase.Helvetica45Bold);
			Label label = new Label(this.theme, labelId, font, isEnabled ? Constants.BLACK : Constants.DIM_GREY, TextJustification.DontBreak, -1f, this.detailPartitionId, layer, null);
			this.labels.Add(label);
			if (anchorX < 0f)
			{
				anchorX = ((style == CheckboxStyle.OPTION) ? 1f : 0f);
			}
			label.SetAnchor(anchorX, 1f);
			label.x = 0f;
			if (style == CheckboxStyle.OPTION)
			{
				label.y = -this.cursor;
			}
			else
			{
				label.y = label.textRect.height * 0.5f;
			}
			if (this.buttonContext == null)
			{
				this.buttonContext = new ButtonContext();
			}
			OutlineIconCheckbox outlineIconCheckbox = this.CreateCheckbox(font, style, initialState, layer);
			outlineIconCheckbox.IsEnabled = isEnabled;
			if (style == CheckboxStyle.OPTION)
			{
				outlineIconCheckbox.x = outlineIconCheckbox.Dimensions.width * 0.5f + Panel.LABEL_SPACING;
				outlineIconCheckbox.y = -this.cursor + label.textRect.height * -0.5f;
			}
			else
			{
				outlineIconCheckbox.x = outlineIconCheckbox.Dimensions.width * 0.5f - outlineIconCheckbox.Dimensions.width * anchorX;
				outlineIconCheckbox.y = -this.cursor + label.textRect.height * -0.45f;
				label.x = outlineIconCheckbox.x + Panel.SPACE_SPACING - Panel.SPACE_SPACING * 2f * anchorX;
			}
			if (changeDelegate != null)
			{
				outlineIconCheckbox.SignalChange += changeDelegate;
			}
			if (style == CheckboxStyle.OPTION)
			{
				this.body.AddChild(label);
			}
			else
			{
				outlineIconCheckbox.AddLabel(label);
			}
			this.body.AddChild(outlineIconCheckbox);
			this.elements.Add(outlineIconCheckbox);
			if (style == CheckboxStyle.OPTION)
			{
				this.cursor += label.textRect.height * 2f;
			}
			else
			{
				this.cursor += label.textRect.height;
			}
			this.SetBottomMargin(12f);
			this.SetAutoWidth(outlineIconCheckbox.Dimensions.width);
			return outlineIconCheckbox;
		}

		// Token: 0x060027D1 RID: 10193 RVA: 0x000F5BCC File Offset: 0x000F3DCC
		private OutlineIconCheckbox CreateCheckbox(global::Font font, CheckboxStyle style, bool initialState, int layer)
		{
			float num = font.GetFFont(LocaleDatabase.Instance.FallbackLocale).lineHeight;
			if (style == CheckboxStyle.OPTION)
			{
				num *= 1.2f;
			}
			else
			{
				num *= 0.65f;
			}
			Icon icon = new Icon(this.theme, Icon.Type.TICK, Constants.BLACK, false, num, 1);
			Icon icon2 = new Icon(this.theme, Icon.Type.CROSS, Constants.BLACK, false, num, 1);
			return new OutlineIconCheckbox(this.theme, icon, icon2, num, initialState, this.buttonContext, layer);
		}

		// Token: 0x060027D2 RID: 10194 RVA: 0x000F5C48 File Offset: 0x000F3E48
		public PlatformConnectionWidget AddPlatformConnectionWidget(StringKey labelId, PlatformConnectionStyle style, PlatformConnectionCapabilities capabilities = PlatformConnectionCapabilities.CONNECT | PlatformConnectionCapabilities.DISCONNECT)
		{
			global::Metro.Debug.Assert(this.isBuilding);
			global::Metro.Debug.Assert(capabilities.HasFlag(PlatformConnectionCapabilities.CONNECT), "AddPlatformConnectionWidget doesn't support non-connecting widgets yet.", Array.Empty<object>());
			if (style != PlatformConnectionStyle.DAILYCHALLENGE)
			{
				this.SetTopMargin(12f);
			}
			int num = 1;
			if (style == PlatformConnectionStyle.OPTION)
			{
				num = 0;
			}
			global::Font font = LeaderboardPanel.MessageFont;
			if (style == PlatformConnectionStyle.OPTION)
			{
				font = Panel.GenericFont;
			}
			Label label = new Label(this.theme, labelId, font, Constants.BLACK, (style == PlatformConnectionStyle.OPTION) ? TextJustification.DontBreak : TextJustification.Center, (style == PlatformConnectionStyle.OPTION) ? (-1f) : LeaderboardPanel.LeaderboardWidth, this.detailPartitionId, num, null);
			this.labels.Add(label);
			if (style == PlatformConnectionStyle.OPTION)
			{
				label.SetAnchor(1f, 1f);
				label.x = 0f;
				label.y = -this.cursor;
			}
			else
			{
				label.SetAnchor(0.5f, 1f);
				label.x = this.Width * 0.5f;
				label.y = -this.cursor;
			}
			if (this.buttonContext == null)
			{
				this.buttonContext = new ButtonContext();
			}
			Icon icon = null;
			Icon icon2 = null;
			OutlineIconCheckbox outlineIconCheckbox = null;
			float num2 = ((style == PlatformConnectionStyle.OPTION) ? 0f : 0.5f);
			ButtonFlags buttonFlags = ButtonFlags.SECONDARY | (Main.IsMobile ? ButtonFlags.SMALL : ButtonFlags.TINY);
			LabelButton labelButton = new LabelButton(this.theme, StringId.FACEBOOK_CONNECT, this.GetButtonFont(buttonFlags), this.GetButtonTextColor(buttonFlags), this.GetButtonColor(buttonFlags), null, num2, 0.5f, this.buttonContext, num, icon);
			LabelButton labelButton2 = null;
			if (capabilities.HasFlag(PlatformConnectionCapabilities.DISCONNECT))
			{
				labelButton2 = new LabelButton(this.theme, StringId.FACEBOOK_DISCONNECT, this.GetButtonFont(buttonFlags), this.GetButtonTextColor(buttonFlags), this.GetButtonColor(buttonFlags), null, num2, 0.5f, this.buttonContext, num, icon2);
			}
			else
			{
				outlineIconCheckbox = this.CreateCheckbox(Panel.GenericFont, CheckboxStyle.OPTION, true, 1);
				outlineIconCheckbox.x = outlineIconCheckbox.Dimensions.width * 0.5f;
			}
			PlatformConnectionWidget platformConnectionWidget = new PlatformConnectionWidget(labelButton, labelButton2, outlineIconCheckbox);
			if (style == PlatformConnectionStyle.OPTION)
			{
				platformConnectionWidget.x = Panel.LABEL_SPACING;
				platformConnectionWidget.y = -this.cursor - labelButton.Dimensions.height * 0.4f;
			}
			else
			{
				platformConnectionWidget.x = this.Width * 0.5f;
				platformConnectionWidget.y = -this.cursor - label.textRect.height - labelButton.Dimensions.height - 14f;
			}
			this.body.AddChild(label);
			this.body.AddChild(platformConnectionWidget);
			this.elements.Add(platformConnectionWidget);
			this.cursor += label.textRect.height * 2f;
			this.SetBottomMargin(12f);
			return platformConnectionWidget;
		}

		// Token: 0x060027D3 RID: 10195 RVA: 0x000F5F24 File Offset: 0x000F4124
		public IconCheckbox AddIconCheckbox(Icon icon, bool initialState, Checkbox.SignalDelegate changeDelegate, bool isEnabled = true)
		{
			global::Metro.Debug.Assert(this.isBuilding);
			this.SetTopMargin(12f);
			if (this.buttonContext == null)
			{
				this.buttonContext = new ButtonContext();
			}
			IconCheckbox iconCheckbox = new IconCheckbox(this.theme, icon, initialState, this.buttonContext);
			iconCheckbox.IsEnabled = isEnabled;
			iconCheckbox.x = iconCheckbox.Dimensions.width * 0.5f + Panel.LABEL_SPACING;
			iconCheckbox.y = -this.cursor;
			if (changeDelegate != null)
			{
				iconCheckbox.SignalChange += changeDelegate;
			}
			this.body.AddChild(iconCheckbox);
			this.elements.Add(iconCheckbox);
			this.cursor += iconCheckbox.Dimensions.height;
			this.SetBottomMargin(12f);
			this.SetAutoWidth(iconCheckbox.Dimensions.width);
			return iconCheckbox;
		}

		// Token: 0x060027D4 RID: 10196 RVA: 0x000F6000 File Offset: 0x000F4200
		public SliderCheckbox AddSliderCheckbox(bool initialState, float width, float radius, Checkbox.SignalDelegate changeDelegate, bool isEnabled = true)
		{
			global::Metro.Debug.Assert(this.isBuilding);
			this.SetTopMargin(12f);
			if (this.buttonContext == null)
			{
				this.buttonContext = new ButtonContext();
			}
			SliderCheckbox sliderCheckbox = new SliderCheckbox(this.theme, initialState, width, radius, Constants.BLACK, Constants.GREEN, this.buttonContext);
			sliderCheckbox.IsEnabled = isEnabled;
			sliderCheckbox.x = sliderCheckbox.Dimensions.width * 0.5f + Panel.LABEL_SPACING;
			sliderCheckbox.y = -this.cursor;
			if (changeDelegate != null)
			{
				sliderCheckbox.SignalChange += changeDelegate;
			}
			this.body.AddChild(sliderCheckbox);
			this.elements.Add(sliderCheckbox);
			this.cursor += sliderCheckbox.Dimensions.height;
			this.SetBottomMargin(12f);
			this.SetAutoWidth(sliderCheckbox.Dimensions.width);
			return sliderCheckbox;
		}

		// Token: 0x060027D5 RID: 10197 RVA: 0x000F60EC File Offset: 0x000F42EC
		public StatisticsCheckbox AddStatisticsCheckbox(StringId labelId, bool initialState, Checkbox.SignalDelegate changeDelegate)
		{
			global::Metro.Debug.Assert(this.isBuilding);
			this.SetTopMargin(4f);
			global::Font helvetica = FontDatabase.Helvetica18;
			Label label = new Label(this.theme, labelId, helvetica, Constants.BLACK, TextJustification.DontBreak, -1f, this.detailPartitionId, 1, null);
			this.labels.Add(label);
			if (this.buttonContext == null)
			{
				this.buttonContext = new ButtonContext();
			}
			float num = helvetica.GetFFont(LocaleDatabase.Instance.FallbackLocale).lineHeight * 1.2f;
			StatisticsCheckbox statisticsCheckbox = new StatisticsCheckbox(this.theme, num, initialState, this.buttonContext);
			statisticsCheckbox.x = statisticsCheckbox.Dimensions.width * 0.5f + Panel.LABEL_SPACING;
			statisticsCheckbox.y = -this.cursor + label.textRect.height * -0.5f;
			if (changeDelegate != null)
			{
				statisticsCheckbox.SignalChange += changeDelegate;
			}
			statisticsCheckbox.AddLabel(label);
			this.body.AddChild(statisticsCheckbox);
			this.elements.Add(statisticsCheckbox);
			this.cursor += label.textRect.height * 2f;
			this.SetBottomMargin(4f);
			this.SetAutoWidth(statisticsCheckbox.Dimensions.width);
			return statisticsCheckbox;
		}

		// Token: 0x060027D6 RID: 10198 RVA: 0x000F623C File Offset: 0x000F443C
		public TimerSprite AddTimer(Vector2 position, float radius)
		{
			global::Metro.Debug.Assert(this.isBuilding);
			TimerSprite timerSprite = new TimerSprite(position, radius);
			this.body.AddChild(timerSprite);
			return timerSprite;
		}

		// Token: 0x060027D7 RID: 10199 RVA: 0x000F626C File Offset: 0x000F446C
		public Select AddSelect(StringId labelId, Select.SignalDelegate changeDelegate, bool canLoop, bool isEnabled = true, int layer = 1, float width = 230f, bool useDots = false)
		{
			global::Metro.Debug.Assert(this.isBuilding);
			this.SetTopMargin(8f);
			Label label = null;
			global::Font genericFont = Panel.GenericFont;
			if (labelId != StringId.NONE)
			{
				label = new Label(this.theme, labelId, genericFont, isEnabled ? Constants.BLACK : Constants.DIM_GREY, TextJustification.DontBreak, -1f, this.detailPartitionId, layer, null);
				this.labels.Add(label);
				label.SetAnchor(1f, 1f);
				label.x = 0f;
				label.y = -this.cursor;
				this.body.AddChild(label);
			}
			Select select = new Select(this.theme, canLoop, width, layer, useDots);
			float num = ((label != null) ? label.textRect.height : select.Dimensions.height);
			select.IsEnabled = isEnabled;
			if (label != null)
			{
				select.x = select.Dimensions.width * 0.5f + Panel.LABEL_SPACING;
			}
			select.y = -this.cursor + num * -0.5f;
			if (changeDelegate != null)
			{
				select.SignalChange += changeDelegate;
			}
			this.body.AddChild(select);
			this.elements.Add(select);
			this.cursor += num * 2f;
			this.SetBottomMargin(8f);
			return select;
		}

		// Token: 0x060027D8 RID: 10200 RVA: 0x000F63C8 File Offset: 0x000F45C8
		public FGeoSprite AddLine(float overflow = 0f, float topMargin = 0f, float bottomMargin = 0f)
		{
			global::Metro.Debug.Assert(this.isBuilding);
			this.SetTopMargin(topMargin);
			FPath fpath = new FPath(2, false);
			fpath.SetPoint(0, new Vector2(-overflow, 0f));
			fpath.SetPoint(1, new Vector2(this.dimensions.width + overflow, 0f));
			FGeoSprite fgeoSprite = new FGeoSprite(fpath.Stroke(new FDashedBorderBrush(1f, 1f, 5f, 3f, -1f, -1f), FStrokePosition.CENTER, true, 0f, null, FStrokeAlphaFringeGeneration.All), this.detailPartitionId, 1, null, -1, null);
			fgeoSprite.color = Constants.BLACK.GetColor(this.theme);
			fgeoSprite.y = -this.cursor;
			this.body.AddChild(fgeoSprite);
			this.SetBottomMargin(bottomMargin);
			return fgeoSprite;
		}

		// Token: 0x060027D9 RID: 10201 RVA: 0x000F64A0 File Offset: 0x000F46A0
		public void Build(float anchorX = 0.5f, float anchorY = 0.5f)
		{
			if (!this.isBuilding)
			{
				return;
			}
			this.dimensions.x = this.dimensions.width * -anchorX;
			this.dimensions.y = (this.cursor - this.margin) * -anchorY;
			this.dimensions.height = this.cursor - this.margin;
			this.body.x = this.dimensions.x;
			this.body.y = -this.dimensions.y;
			this.isBuilding = false;
		}

		// Token: 0x060027DA RID: 10202 RVA: 0x000F6536 File Offset: 0x000F4736
		public void Reset(bool tween)
		{
			if (this.buttonContext != null)
			{
				this.buttonContext.Reset(tween);
			}
		}

		// Token: 0x060027DB RID: 10203 RVA: 0x000F654C File Offset: 0x000F474C
		public virtual void HandleThemeChanged(Theme theme)
		{
			for (int i = 0; i < this.elements.Count; i++)
			{
				this.elements[i].HandleThemeChanged(theme);
			}
			for (int j = 0; j < this.labels.Count; j++)
			{
				this.labels[j].HandleThemeChanged(theme);
			}
		}

		// Token: 0x060027DC RID: 10204 RVA: 0x000F65A9 File Offset: 0x000F47A9
		public void CancelButtonTouches()
		{
			if (this.buttonContext != null)
			{
				this.buttonContext.CancelTouches();
			}
		}

		// Token: 0x170009C3 RID: 2499
		// (get) Token: 0x060027DD RID: 10205 RVA: 0x000F65BE File Offset: 0x000F47BE
		public Theme Theme
		{
			get
			{
				return this.theme;
			}
		}

		// Token: 0x170009C4 RID: 2500
		// (get) Token: 0x060027DE RID: 10206 RVA: 0x000F65C6 File Offset: 0x000F47C6
		public Rect Dimensions
		{
			get
			{
				return this.dimensions;
			}
		}

		// Token: 0x170009C5 RID: 2501
		// (get) Token: 0x060027DF RID: 10207 RVA: 0x000F65CE File Offset: 0x000F47CE
		// (set) Token: 0x060027E0 RID: 10208 RVA: 0x000F65DB File Offset: 0x000F47DB
		public float Width
		{
			get
			{
				return this.dimensions.width;
			}
			set
			{
				this.dimensions.width = value;
			}
		}

		// Token: 0x170009C6 RID: 2502
		// (get) Token: 0x060027E1 RID: 10209 RVA: 0x000F65E9 File Offset: 0x000F47E9
		// (set) Token: 0x060027E2 RID: 10210 RVA: 0x000F65F1 File Offset: 0x000F47F1
		public float Cursor
		{
			get
			{
				return this.cursor;
			}
			set
			{
				this.cursor = value;
			}
		}

		// Token: 0x170009C7 RID: 2503
		// (get) Token: 0x060027E3 RID: 10211 RVA: 0x000F65FA File Offset: 0x000F47FA
		public FContainer Body
		{
			get
			{
				return this.body;
			}
		}

		// Token: 0x170009C8 RID: 2504
		// (get) Token: 0x060027E4 RID: 10212 RVA: 0x000F6602 File Offset: 0x000F4802
		// (set) Token: 0x060027E5 RID: 10213 RVA: 0x000F660C File Offset: 0x000F480C
		public bool IsLocked
		{
			get
			{
				return this.isLocked;
			}
			set
			{
				if (this.isLocked == value)
				{
					return;
				}
				this.isLocked = value;
				this.IsUpdating = !value;
				for (int i = 0; i < this.elements.Count; i++)
				{
					this.elements[i].IsLocked = this.isLocked;
				}
			}
		}

		// Token: 0x170009C9 RID: 2505
		// (get) Token: 0x060027E6 RID: 10214 RVA: 0x000F6661 File Offset: 0x000F4861
		// (set) Token: 0x060027E7 RID: 10215 RVA: 0x000F6669 File Offset: 0x000F4869
		public bool IsUpdating
		{
			get
			{
				return this.isUpdating;
			}
			set
			{
				this.isUpdating = value;
			}
		}

		// Token: 0x060027E8 RID: 10216 RVA: 0x000F6674 File Offset: 0x000F4874
		public Label AddText(Label textNode, TextHeight height = TextHeight.LINE, float topMargin = 0f, float bottomMargin = 0f, bool alignToPixel = false)
		{
			global::Metro.Debug.Assert(this.isBuilding);
			float num = this.cursor;
			if (height != TextHeight.NONE)
			{
				this.SetTopMargin(topMargin);
			}
			this.SetAutoWidth(textNode.textRect.width);
			if (alignToPixel)
			{
				textNode.alignToPixel = true;
			}
			textNode.SetAnchor(0f, 1f);
			textNode.x = 0f;
			textNode.y = -this.cursor;
			if (height == TextHeight.LINE)
			{
				this.cursor += textNode.textRect.height;
			}
			else if (height == TextHeight.CHARACTER)
			{
				FLetterQuadLine[] quadInfoForText = textNode.font.GetQuadInfoForText(textNode.GetText(), new FTextParams(0f, 0f), textNode.GetDirection());
				if (quadInfoForText.Length > 1)
				{
					this.cursor += textNode.textRect.height;
				}
				else
				{
					float num2 = 0f;
					for (int i = 0; i < quadInfoForText[0].letterCount; i++)
					{
						num2 = Mathf.Max(num2, quadInfoForText[0].quads[i].rect.height);
					}
					this.cursor += num2;
				}
			}
			if (height != TextHeight.NONE)
			{
				this.SetBottomMargin(bottomMargin);
			}
			this.body.AddChild(textNode);
			if (this.rowHeight > -1f)
			{
				this.rowHeight = Mathf.Max(this.rowHeight, this.cursor - num);
				this.cursor = num;
				this.margin = 0f;
			}
			return textNode;
		}

		// Token: 0x060027E9 RID: 10217 RVA: 0x000F67FD File Offset: 0x000F49FD
		public FLabel AddCreditTitle(StringId title)
		{
			Label label = this.AddTitle(title, FontDatabase.Helvetica30Bold, TextHeight.LINE, 20f, 3f, 1);
			label.anchorX = 0.5f;
			return label;
		}

		// Token: 0x060027EA RID: 10218 RVA: 0x000F6827 File Offset: 0x000F4A27
		public void AddCreditSection(LocalizedString sectionTitle)
		{
			this.AddTitle(sectionTitle, FontDatabase.Helvetica30Bold, TextHeight.LINE, 20f, 3f).anchorX = 0.5f;
		}

		// Token: 0x060027EB RID: 10219 RVA: 0x000F684C File Offset: 0x000F4A4C
		public FLabel AddSingleCredit(LocalizedString name)
		{
			FLabel flabel = this.AddTitle(name, FontDatabase.Helvetica28, TextHeight.LINE, 0f, 3f);
			flabel.x -= flabel.textRect.width * 0.5f;
			return flabel;
		}

		// Token: 0x060027EC RID: 10220 RVA: 0x000F6894 File Offset: 0x000F4A94
		public List<FLabel> AddDoubleCredit(LocalizedString name)
		{
			FLabel flabel = this.AddTitle(name, FontDatabase.Helvetica28, TextHeight.LINE, 0f, 3f);
			flabel.x -= flabel.textRect.width + 10f;
			return new List<FLabel> { flabel };
		}

		// Token: 0x060027ED RID: 10221 RVA: 0x000F68E8 File Offset: 0x000F4AE8
		public List<FLabel> AddDoubleCredit(LocalizedString name, LocalizedString secondary)
		{
			FLabel flabel = this.AddTitle(secondary, FontDatabase.Helvetica22, TextHeight.NONE, 0f, 3f);
			flabel.x += 10f;
			flabel.y -= 3f;
			List<FLabel> list = this.AddDoubleCredit(name);
			list.Add(flabel);
			return list;
		}

		// Token: 0x060027EE RID: 10222 RVA: 0x000F693F File Offset: 0x000F4B3F
		public void AddCreditBreak()
		{
			this.cursor += 75f;
		}

		// Token: 0x060027EF RID: 10223 RVA: 0x000F6953 File Offset: 0x000F4B53
		public void AddElement(Element element, Vector2 position)
		{
			this.body.AddChild(element);
			this.elements.Add(element);
			element.IsLocked = this.IsLocked;
			element.SetPosition(position);
		}

		// Token: 0x060027F0 RID: 10224 RVA: 0x000F6980 File Offset: 0x000F4B80
		public void RemoveElement(Element element)
		{
			this.body.RemoveChild(element);
			this.elements.Remove(element);
		}

		// Token: 0x060027F1 RID: 10225 RVA: 0x000F699B File Offset: 0x000F4B9B
		public void AddLabel(Label label, Vector2 position)
		{
			this.body.AddChild(label);
			this.labels.Add(label);
			label.SetPosition(position);
		}

		// Token: 0x060027F2 RID: 10226 RVA: 0x000F69BC File Offset: 0x000F4BBC
		public void AddLabel(Label label)
		{
			Vector2 vector = new Vector2(0f, -this.cursor);
			this.AddLabel(label, vector);
			this.cursor += label.textRect.height;
		}

		// Token: 0x060027F3 RID: 10227 RVA: 0x000F6A00 File Offset: 0x000F4C00
		private CircadianColor GetButtonColor(ButtonFlags flags)
		{
			CircadianColor circadianColor = Constants.BLUE;
			if ((flags & ButtonFlags.DISABLED) == ButtonFlags.DISABLED)
			{
				circadianColor = this.Theme.UiGreyColor;
			}
			else if ((flags & ButtonFlags.RADIO) == ButtonFlags.RADIO)
			{
				circadianColor = Constants.DIM_GREY;
			}
			else if ((flags & ButtonFlags.YELLOW) == ButtonFlags.YELLOW)
			{
				circadianColor = Constants.ACHIEVEMENT_YELLOW;
			}
			return circadianColor;
		}

		// Token: 0x060027F4 RID: 10228 RVA: 0x000F6A4C File Offset: 0x000F4C4C
		private CircadianColor GetButtonTextColor(ButtonFlags flags)
		{
			CircadianColor circadianColor = Constants.PERSISTENT_WHITE;
			if ((flags & ButtonFlags.DISABLED) == ButtonFlags.DISABLED)
			{
				circadianColor = Constants.DIM_GREY;
			}
			return circadianColor;
		}

		// Token: 0x060027F5 RID: 10229 RVA: 0x000F6A6C File Offset: 0x000F4C6C
		public global::Font GetButtonFont(ButtonFlags flags)
		{
			global::Font font = (Main.IsMobile ? FontDatabase.Helvetica60Bold : FontDatabase.Helvetica45Bold);
			if ((flags & ButtonFlags.MEDIUMLARGE) == ButtonFlags.MEDIUMLARGE)
			{
				if (Main.IsMobile)
				{
					font = FontDatabase.Helvetica72Bold;
				}
			}
			else if ((flags & ButtonFlags.LARGE) == ButtonFlags.LARGE)
			{
				if (Main.IsMobile)
				{
					font = FontDatabase.Helvetica85Bold;
				}
			}
			else if ((flags & ButtonFlags.XLARGE) == ButtonFlags.XLARGE)
			{
				if (Main.IsMobile)
				{
					font = FontDatabase.Helvetica90Bold;
				}
				else
				{
					font = FontDatabase.Helvetica55Bold;
				}
			}
			else if ((flags & ButtonFlags.XXLARGE) == ButtonFlags.XXLARGE)
			{
				if (Main.IsMobile)
				{
					font = FontDatabase.Helvetica100Bold;
				}
				else
				{
					font = FontDatabase.Helvetica55Bold;
				}
			}
			else if ((flags & ButtonFlags.SMALL) == ButtonFlags.SMALL)
			{
				font = FontDatabase.Helvetica45Bold;
			}
			else if ((flags & ButtonFlags.XSMALL) == ButtonFlags.XSMALL)
			{
				font = FontDatabase.Helvetica38Bold;
			}
			else if ((flags & ButtonFlags.TINY) == ButtonFlags.TINY)
			{
				font = FontDatabase.Helvetica30Bold;
			}
			return font;
		}

		// Token: 0x060027F6 RID: 10230 RVA: 0x000F6B48 File Offset: 0x000F4D48
		private LabelButton AddButton(LabelButton button, Button.TouchEventDelegate signalDelegate, bool useCursor = true, float marginOverride = -1f)
		{
			global::Metro.Debug.Assert(this.isBuilding);
			this.SetAutoWidth(button.Dimensions.width + button.Dimensions.x);
			if (useCursor)
			{
				float num = ((marginOverride < 0f) ? (Main.IsMobile ? 8f : 4f) : marginOverride);
				this.SetTopMargin(num);
			}
			button.x = 0f;
			button.y = (useCursor ? (-this.cursor) : 0f) + button.Dimensions.y;
			if (useCursor)
			{
				this.cursor += button.Dimensions.height;
				this.SetBottomMargin(this.margin);
			}
			if (signalDelegate != null)
			{
				button.SignalRelease += signalDelegate;
			}
			this.body.AddChild(button);
			this.elements.Add(button);
			button.IsLocked = this.IsLocked;
			return button;
		}

		// Token: 0x060027F7 RID: 10231 RVA: 0x000F6C38 File Offset: 0x000F4E38
		private void SetAutoWidth(float width)
		{
			if (this.dimensions.width <= 0f || (this.isWidthMaxElementWidth && width > this.dimensions.width))
			{
				this.dimensions.width = width;
			}
		}

		// Token: 0x060027F8 RID: 10232 RVA: 0x000F6C6E File Offset: 0x000F4E6E
		private void SetTopMargin(float margin)
		{
			if (this.cursor == 0f)
			{
				return;
			}
			if (margin > this.margin)
			{
				this.cursor += margin - this.margin;
			}
		}

		// Token: 0x060027F9 RID: 10233 RVA: 0x000F6C9C File Offset: 0x000F4E9C
		protected void SetBottomMargin(float margin)
		{
			this.cursor += margin;
			this.margin = margin;
		}

		// Token: 0x060027FA RID: 10234 RVA: 0x000F6CB3 File Offset: 0x000F4EB3
		private void HandleUpdate()
		{
			if (!this.IsUpdating)
			{
				return;
			}
			if (this.ownsButtonContext && this.buttonContext != null)
			{
				this.buttonContext.Update();
			}
		}

		// Token: 0x04001B81 RID: 7041
		protected int geoPartitionId;

		// Token: 0x04001B82 RID: 7042
		protected int detailPartitionId;

		// Token: 0x04001B83 RID: 7043
		protected Rect dimensions;

		// Token: 0x04001B84 RID: 7044
		private bool isWidthMaxElementWidth;

		// Token: 0x04001B85 RID: 7045
		protected FContainer body = new FContainer();

		// Token: 0x04001B86 RID: 7046
		protected Theme theme;

		// Token: 0x04001B87 RID: 7047
		protected ButtonContext buttonContext;

		// Token: 0x04001B88 RID: 7048
		protected bool ownsButtonContext = true;

		// Token: 0x04001B89 RID: 7049
		protected List<Element> elements = new List<Element>();

		// Token: 0x04001B8A RID: 7050
		protected List<Label> labels = new List<Label>();

		// Token: 0x04001B8B RID: 7051
		protected bool isBuilding = true;

		// Token: 0x04001B8C RID: 7052
		protected float cursor;

		// Token: 0x04001B8D RID: 7053
		protected float margin;

		// Token: 0x04001B8E RID: 7054
		protected float rowHeight = -1f;

		// Token: 0x04001B8F RID: 7055
		private bool isLocked;

		// Token: 0x04001B90 RID: 7056
		private bool isUpdating = true;

		// Token: 0x04001B92 RID: 7058
		private static float SPACE_SPACING = 10f;

		// Token: 0x04001B93 RID: 7059
		private static float LABEL_SPACING = 40f;

		// Token: 0x04001B94 RID: 7060
		private static readonly global::Font DESKTOP_FONT = FontDatabase.Helvetica28;

		// Token: 0x04001B95 RID: 7061
		private static readonly global::Font MOBILE_FONT = FontDatabase.Helvetica38;

		// Token: 0x04001B96 RID: 7062
		private static readonly global::Font MOBILE_TABLET_FONT = FontDatabase.Helvetica28;
	}
}
