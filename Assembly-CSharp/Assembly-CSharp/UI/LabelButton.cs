using System;
using UnityEngine;

namespace UI
{
	// Token: 0x020003BE RID: 958
	public class LabelButton : AnimButton, ILocalized
	{
		// Token: 0x0600275C RID: 10076 RVA: 0x000F1360 File Offset: 0x000EF560
		public LabelButton(Theme theme, StringKey text, global::Font font, CircadianColor textColor, CircadianColor buttonColor, Icon icon, float anchorX, float anchorY, ButtonContext context = null, int layer = 1, Icon inlineIcon = null)
			: base(context)
		{
			base.AudioProfile = UIAudioProfile.Button;
			this.font = font;
			this.theme = theme;
			this.labelColor = textColor;
			this.backgroundColor = buttonColor;
			this.layer = layer;
			this.labelKey = text;
			this.anchorX = anchorX;
			this.anchorY = anchorY;
			LocalizedString localizedLabel = this.LocalizedLabel;
			this.label = new FLabel(font.GetFFont(localizedLabel.locale), localizedLabel.localString, new FTextParams(0f, 0f), localizedLabel.locale.TextDirection, Main.Instance.Scene.MenuDetailPartitionId, this.layer, null);
			this.label.color = textColor;
			this.label.anchorX = 0f;
			this.label.anchorY = 1f;
			this.label.SetPosition(new Vector2(LabelButton.LabelPaddingLeft, -LabelButton.LabelPaddingTop));
			this.Initialise(this.label, new Vector2(this.label.textRect.width, this.label.textRect.height), new Vector2(this.label.textRect.width + this.LeftPadding + LabelButton.LabelPaddingRight, this.label.textRect.height + LabelButton.LabelPaddingTop + LabelButton.LabelPaddingBottom), icon, inlineIcon);
			LocaleDatabase.Instance.AddLocalizedObject(this);
		}

		// Token: 0x0600275D RID: 10077 RVA: 0x000F152C File Offset: 0x000EF72C
		public LabelButton(Theme theme, Icon primaryIcon, CircadianColor buttonColor, Icon icon, float anchorX, float anchorY, ButtonContext context = null, int layer = 1)
			: base(context)
		{
			this.theme = theme;
			this.backgroundColor = buttonColor;
			this.layer = layer;
			this.anchorX = anchorX;
			this.anchorY = anchorY;
			this.primaryIcon = primaryIcon;
			this.primaryIcon.x = this.primaryIcon.Size * 0.5f + LabelButton.LabelPadding;
			this.primaryIcon.y = this.primaryIcon.Size * -0.5f - LabelButton.LabelPadding;
			this.Initialise(this.primaryIcon, new Vector2(this.primaryIcon.Size, this.primaryIcon.Size), new Vector2(this.primaryIcon.Size + LabelButton.LabelPadding * 2f, this.primaryIcon.Size + LabelButton.LabelPadding * 2f), icon, null);
		}

		// Token: 0x0600275E RID: 10078 RVA: 0x000F164E File Offset: 0x000EF84E
		public float GetScaledValue(float value)
		{
			return value * this.indicatorScale;
		}

		// Token: 0x170009AF RID: 2479
		// (get) Token: 0x0600275F RID: 10079 RVA: 0x000F1658 File Offset: 0x000EF858
		public Rect Dimensions
		{
			get
			{
				return this.dimensions;
			}
		}

		// Token: 0x170009B0 RID: 2480
		// (get) Token: 0x06002760 RID: 10080 RVA: 0x000F1660 File Offset: 0x000EF860
		// (set) Token: 0x06002761 RID: 10081 RVA: 0x000F1668 File Offset: 0x000EF868
		public float MinWidth
		{
			get
			{
				return this.minWidth;
			}
			set
			{
				if (this.minWidth != value)
				{
					this.minWidth = value;
					this.RecalculateSize();
				}
			}
		}

		// Token: 0x170009B1 RID: 2481
		// (get) Token: 0x06002762 RID: 10082 RVA: 0x000F1680 File Offset: 0x000EF880
		// (set) Token: 0x06002763 RID: 10083 RVA: 0x000F1688 File Offset: 0x000EF888
		public Vector2 ContentOffset
		{
			get
			{
				return this.contentOffset;
			}
			set
			{
				if (this.contentOffset != value)
				{
					Vector2 vector = -this.contentOffset;
					this.contentOffset = value;
					vector += this.contentOffset;
					this.contentOrigin += vector;
					this.content.SetPosition(this.content.GetPosition() + vector);
				}
			}
		}

		// Token: 0x170009B2 RID: 2482
		// (get) Token: 0x06002764 RID: 10084 RVA: 0x000F16F1 File Offset: 0x000EF8F1
		// (set) Token: 0x06002765 RID: 10085 RVA: 0x000F16FC File Offset: 0x000EF8FC
		public override int Alpha
		{
			get
			{
				return this.buttonAlpha;
			}
			set
			{
				if (this.buttonAlpha == value)
				{
					return;
				}
				this.buttonAlpha = value;
				if (this.background != null)
				{
					this.background.alpha = this.buttonAlpha;
				}
				this.UpdateLabelColor();
				if (this.content != null && this.content != this.label)
				{
					this.content.alpha = this.buttonAlpha;
				}
				if (this.icon != null)
				{
					this.icon.alpha = this.buttonAlpha;
				}
			}
		}

		// Token: 0x06002766 RID: 10086 RVA: 0x000F1779 File Offset: 0x000EF979
		protected override void HandleEnabledChanged(bool isEnabled)
		{
			this.UpdateColors();
		}

		// Token: 0x06002767 RID: 10087 RVA: 0x000F1781 File Offset: 0x000EF981
		public void HandleLocaleChanged(Locale newLocale)
		{
			this.RecalculateSize();
		}

		// Token: 0x06002768 RID: 10088 RVA: 0x000F178C File Offset: 0x000EF98C
		protected void RecalculateSize()
		{
			if (this.label != null)
			{
				LocalizedString localizedLabel = this.LocalizedLabel;
				float num = 0f;
				if (localizedLabel.locale.TextDirection == TextDirection.RIGHT_TO_LEFT && this.inlineIcon != null)
				{
					this.inlineIcon.x = this.inlineIcon.Size / 2f;
					num += this.inlineIcon.Size / 2f + LabelButton.LabelIconPadding * 2f;
				}
				this.label.font = this.font.GetFFont(localizedLabel.locale);
				this.label.SetText(localizedLabel);
				num += this.label.textRect.width + this.LeftPadding;
				if (localizedLabel.locale.TextDirection == TextDirection.LEFT_TO_RIGHT && this.inlineIcon != null)
				{
					num += LabelButton.LabelIconPadding;
					this.inlineIcon.x = num + this.inlineIcon.Size / 2f + LabelButton.LabelIconPadding / 2f;
					num += this.inlineIcon.Size;
				}
				num += LabelButton.LabelPaddingRight;
				if (this.IsNewIndicatorVisible)
				{
					num += this.GetScaledValue(LabelButton.NewIndicatorPadding);
				}
				this.SetButtonSize(new Vector2(num, this.label.textRect.height + LabelButton.LabelPaddingTop + LabelButton.LabelPaddingBottom));
				if (this.IsNewIndicatorVisible)
				{
					this.RepositionNewIndicator();
				}
			}
		}

		// Token: 0x06002769 RID: 10089 RVA: 0x000F1908 File Offset: 0x000EFB08
		public override void HandleThemeChanged(Theme theme)
		{
			this.theme = theme;
			if (this.label != null && this.labelColor != null)
			{
				this.SetLabelColor(base.IsEnabled ? this.labelColor.GetColor(this.theme) : LabelButton.DisabledLabelColor);
			}
			this.UpdateBackgroundColor(false);
			if (this.icon != null)
			{
				this.icon.HandleThemeChanged(this.theme);
			}
			if (this.primaryIcon != null)
			{
				this.primaryIcon.HandleThemeChanged(this.theme);
			}
		}

		// Token: 0x0600276A RID: 10090 RVA: 0x000F1990 File Offset: 0x000EFB90
		public override string ToString()
		{
			if (this.label != null)
			{
				return string.Format("[UI.LabelButton: Label={0}]", this.label.GetText());
			}
			if (this.primaryIcon != null)
			{
				return string.Format("[UI.LabelButton: Icon={0}]", this.primaryIcon.IconType);
			}
			return string.Format("[UI.LabelButton]", Array.Empty<object>());
		}

		// Token: 0x170009B3 RID: 2483
		// (get) Token: 0x0600276B RID: 10091 RVA: 0x000F19ED File Offset: 0x000EFBED
		// (set) Token: 0x0600276C RID: 10092 RVA: 0x000F19F5 File Offset: 0x000EFBF5
		public CircadianColor BackgroundColor
		{
			get
			{
				return this.backgroundColor;
			}
			set
			{
				this.backgroundColor = value;
				if (base.IsEnabled)
				{
					this.UpdateBackgroundColor(true);
				}
			}
		}

		// Token: 0x170009B4 RID: 2484
		// (get) Token: 0x0600276D RID: 10093 RVA: 0x000F1A0D File Offset: 0x000EFC0D
		// (set) Token: 0x0600276E RID: 10094 RVA: 0x000F1A1A File Offset: 0x000EFC1A
		public Color32 _BackgroundColor
		{
			get
			{
				return this.background.color;
			}
			set
			{
				this.background.color = value;
				this.UpdateLabelColor();
			}
		}

		// Token: 0x0600276F RID: 10095 RVA: 0x000F1A2E File Offset: 0x000EFC2E
		protected virtual void UpdateBackgroundColor(bool tween = false)
		{
			this.SetBackgroundColor(base.IsEnabled ? this.backgroundColor : LabelButton.DisabledBackgroundColor, tween);
		}

		// Token: 0x06002770 RID: 10096 RVA: 0x000F1A4C File Offset: 0x000EFC4C
		protected virtual void SetBackgroundColor(CircadianColor color, bool tween)
		{
			if (this.background != null && this.backgroundColor != null)
			{
				if (this.backgroundColorTween != null)
				{
					this.backgroundColorTween.destroy();
				}
				if (tween)
				{
					this.backgroundColorTween = Go.to(this, 0.2f, new GoTweenConfig().color32Prop("_BackgroundColor", color.GetColor(this.theme), false).setEaseType(GoEaseType.SineInOut));
					return;
				}
				this._BackgroundColor = color.GetColor(this.theme);
			}
		}

		// Token: 0x06002771 RID: 10097 RVA: 0x000F1AC8 File Offset: 0x000EFCC8
		private void UpdateColors()
		{
			this.SetBackgroundColor(base.IsEnabled ? this.backgroundColor : LabelButton.DisabledBackgroundColor, false);
			if (this.label != null)
			{
				this.SetLabelColor(base.IsEnabled ? this.labelColor : LabelButton.DisabledLabelColor);
			}
			if (this.icon != null)
			{
				this.icon.Color = (base.IsEnabled ? this.iconColor : LabelButton.DisabledIconColor);
			}
			if (this.inlineIcon != null)
			{
				this.inlineIcon.Color = (base.IsEnabled ? this.inlineIconColor : LabelButton.DisabledInlineIconColor);
			}
		}

		// Token: 0x06002772 RID: 10098 RVA: 0x000F1B69 File Offset: 0x000EFD69
		private void SetLabelColor(Color32 color)
		{
			this.opaqueLabelColor = color;
			this.UpdateLabelColor();
		}

		// Token: 0x06002773 RID: 10099 RVA: 0x000F1B78 File Offset: 0x000EFD78
		private void UpdateLabelColor()
		{
			if (this.label == null)
			{
				return;
			}
			if (this.buttonAlpha == 255)
			{
				this.label.color = this.opaqueLabelColor;
				return;
			}
			this.label.color = new Color32((byte)(((int)this.opaqueLabelColor.r * this.buttonAlpha + (int)this.background.color.r * (255 - this.buttonAlpha)) / 255), (byte)(((int)this.opaqueLabelColor.g * this.buttonAlpha + (int)this.background.color.g * (255 - this.buttonAlpha)) / 255), (byte)(((int)this.opaqueLabelColor.b * this.buttonAlpha + (int)this.background.color.b * (255 - this.buttonAlpha)) / 255), byte.MaxValue);
		}

		// Token: 0x170009B5 RID: 2485
		// (get) Token: 0x06002774 RID: 10100 RVA: 0x000F1C67 File Offset: 0x000EFE67
		// (set) Token: 0x06002775 RID: 10101 RVA: 0x000F1C7E File Offset: 0x000EFE7E
		public bool IsIconVisible
		{
			get
			{
				return this.icon != null && this.icon.isVisible;
			}
			set
			{
				if (this.icon != null)
				{
					this.icon.isVisible = value;
				}
			}
		}

		// Token: 0x170009B6 RID: 2486
		// (get) Token: 0x06002776 RID: 10102 RVA: 0x000F1C94 File Offset: 0x000EFE94
		// (set) Token: 0x06002777 RID: 10103 RVA: 0x000F1CAB File Offset: 0x000EFEAB
		public bool IsPrimaryIconVisible
		{
			get
			{
				return this.primaryIcon != null && this.primaryIcon.isVisible;
			}
			set
			{
				if (this.primaryIcon != null)
				{
					this.primaryIcon.isVisible = value;
				}
			}
		}

		// Token: 0x170009B7 RID: 2487
		// (get) Token: 0x06002778 RID: 10104 RVA: 0x000F1CC1 File Offset: 0x000EFEC1
		// (set) Token: 0x06002779 RID: 10105 RVA: 0x000F1CD8 File Offset: 0x000EFED8
		public bool IsNewIndicatorVisible
		{
			get
			{
				return this.newIndicator != null && this.newIndicator.isVisible;
			}
			set
			{
				if (value)
				{
					if (this.newIndicator == null)
					{
						this.newIndicator = new FInstancedGeoSprite(GeoFactory.Instance.UnitCircle, Main.Instance.Scene.MenuDetailPartitionId, this.layer, FInstancedGeoShader.Standard);
						this.newIndicator.color = this.labelColor;
						this.newIndicator.alpha = 128;
						this.newIndicator.scale = this.GetScaledValue(LabelButton.NewIndicatorSize);
						this.AddChild(this.newIndicator);
					}
					this.newIndicator.isVisible = true;
					this.RecalculateSize();
					return;
				}
				if (this.newIndicator != null)
				{
					this.newIndicator.isVisible = false;
				}
				this.RecalculateSize();
			}
		}

		// Token: 0x170009B8 RID: 2488
		// (get) Token: 0x0600277A RID: 10106 RVA: 0x000F1D98 File Offset: 0x000EFF98
		// (set) Token: 0x0600277B RID: 10107 RVA: 0x000F1DA0 File Offset: 0x000EFFA0
		public float AnchorX
		{
			get
			{
				return this.anchorX;
			}
			set
			{
				if (this.anchorX != value)
				{
					this.anchorX = value;
					this.RecalculateSize();
				}
			}
		}

		// Token: 0x170009B9 RID: 2489
		// (get) Token: 0x0600277C RID: 10108 RVA: 0x000F1DB8 File Offset: 0x000EFFB8
		// (set) Token: 0x0600277D RID: 10109 RVA: 0x000F1DC0 File Offset: 0x000EFFC0
		public StringKey StringKey
		{
			get
			{
				return this.labelKey;
			}
			set
			{
				if (this.labelKey != value)
				{
					this.labelKey = value;
					this.RecalculateSize();
				}
			}
		}

		// Token: 0x170009BA RID: 2490
		// (get) Token: 0x0600277E RID: 10110 RVA: 0x000F1DDD File Offset: 0x000EFFDD
		// (set) Token: 0x0600277F RID: 10111 RVA: 0x000F1DE5 File Offset: 0x000EFFE5
		public global::Font Font
		{
			get
			{
				return this.font;
			}
			set
			{
				if (this.font == value)
				{
					return;
				}
				this.font = value;
				this.RecalculateSize();
			}
		}

		// Token: 0x06002780 RID: 10112 RVA: 0x000F1E00 File Offset: 0x000F0000
		private void RepositionNewIndicator()
		{
			if (this.LocalizedLabel.locale.TextDirection == TextDirection.LEFT_TO_RIGHT)
			{
				this.newIndicator.SetPosition(new Vector2(this.dimensions.x + this.dimensions.width + this.GetScaledValue(LabelButton.NewIndicatorOffset.x), this.GetScaledValue(LabelButton.NewIndicatorOffset.y) + this.dimensions.height * 0.5f));
				return;
			}
			this.newIndicator.SetPosition(new Vector2(this.dimensions.x + ((this.icon == null) ? 0f : this.icon.Size) - this.GetScaledValue(LabelButton.NewIndicatorOffset.x), this.GetScaledValue(LabelButton.NewIndicatorOffset.y) + this.dimensions.height * 0.5f));
		}

		// Token: 0x06002781 RID: 10113 RVA: 0x000F1EF8 File Offset: 0x000F00F8
		private void Initialise(FNode content, Vector2 contentSize, Vector2 buttonSize, Icon icon, Icon inlineIcon = null)
		{
			this.inlineIcon = inlineIcon;
			this.content = content;
			this.contentOrigin = content.GetPosition();
			this.AddChild(content);
			if (this.font != null)
			{
				this.indicatorScale = (float)this.font.GetSize() / LabelButton.NewIndicatorFontSize;
			}
			this.icon = icon;
			if (this.icon != null)
			{
				this.icon.Size = contentSize.y * 0.9f;
				this.iconColor = this.icon.Color;
				this.AddChild(this.icon);
			}
			if (this.inlineIcon != null)
			{
				this.inlineIcon.Size = contentSize.y;
				this.inlineIconColor = this.inlineIcon.Color;
				this.AddChild(this.inlineIcon);
			}
			this.SetButtonSize(buttonSize);
			if (this.inlineIcon != null)
			{
				this.RecalculateSize();
			}
		}

		// Token: 0x170009BB RID: 2491
		// (get) Token: 0x06002782 RID: 10114 RVA: 0x000F1FDB File Offset: 0x000F01DB
		private LocalizedString LocalizedLabel
		{
			get
			{
				return LocaleDatabase.Instance.CurrentLocale.GetString(this.labelKey);
			}
		}

		// Token: 0x170009BC RID: 2492
		// (get) Token: 0x06002783 RID: 10115 RVA: 0x000F1FF4 File Offset: 0x000F01F4
		private float LeftPadding
		{
			get
			{
				float num = LabelButton.LabelPaddingLeft;
				if (this.label != null)
				{
					string text = this.label.GetText();
					if (text.Length > 0)
					{
						char c = char.ToLower(text[0]);
						if (c == 'q' || c == 'o' || c == 'c')
						{
							num -= 1f;
						}
					}
				}
				return num;
			}
		}

		// Token: 0x06002784 RID: 10116 RVA: 0x000F2050 File Offset: 0x000F0250
		private void SetButtonSize(Vector2 buttonSize)
		{
			float extraWidth = this.GetExtraWidth(buttonSize);
			buttonSize.x += extraWidth;
			float num = extraWidth;
			num += LabelButton.LabelPaddingRight - LabelButton.LabelPaddingLeft;
			if (this.MinWidth > buttonSize.x)
			{
				num += this.MinWidth - buttonSize.x;
				buttonSize.x = this.MinWidth;
			}
			this.dimensions = new Rect(-buttonSize.x * this.anchorX, -buttonSize.y * this.anchorY, buttonSize.x, buttonSize.y);
			this.content.x = this.contentOrigin.x + (this.dimensions.x + extraWidth);
			this.content.y = this.contentOrigin.y + buttonSize.y * (1f - this.anchorY);
			if (this.inlineIcon != null)
			{
				this.inlineIcon.x += this.dimensions.x;
				if (this.LocalizedLabel.locale.TextDirection == TextDirection.RIGHT_TO_LEFT)
				{
					this.inlineIcon.x += LabelButton.LabelIconPadding;
				}
			}
			if (this.LocalizedLabel.locale.TextDirection == TextDirection.RIGHT_TO_LEFT)
			{
				this.content.x += num;
				if (this.inlineIcon != null)
				{
					this.content.x += this.inlineIcon.Size / 2f + LabelButton.LabelIconPadding * 2f;
				}
				if (this.IsNewIndicatorVisible)
				{
					this.content.x += this.GetScaledValue(LabelButton.NewIndicatorPadding);
				}
			}
			else
			{
				this.content.x += this.LeftPadding - LabelButton.LabelPaddingLeft;
			}
			if (this.background != null)
			{
				this.background.x = this.dimensions.x + this.dimensions.width * 0.5f;
				this.background.y = this.dimensions.y + this.dimensions.height * 0.5f;
				this.background.scaleX = this.dimensions.width * 0.5f;
				this.background.scaleY = this.dimensions.height * 0.5f;
				if (this.icon != null)
				{
					this.icon.x = this.dimensions.height * -0.5f + this.dimensions.x;
					this.dimensions.x = this.dimensions.x - this.icon.Size;
					this.dimensions.width = this.dimensions.width + this.icon.Size;
				}
				base.Hitbox = this.Dimensions.CloneWithExpansion(4f);
				return;
			}
			if (this.background != null)
			{
				this.background.RemoveFromContainer();
			}
			this.background = new FInstancedGeoSprite(GeoFactory.Instance.UnitSquare, Main.Instance.Scene.MenuGeoPartitionId, this.layer, FInstancedGeoShader.Standard);
			this.background.x = this.dimensions.x + this.dimensions.width * 0.5f;
			this.background.y = this.dimensions.y + this.dimensions.height * 0.5f;
			this.background.scaleX = this.dimensions.width * 0.5f;
			this.background.scaleY = this.dimensions.height * 0.5f;
			this.AddChild(this.background);
			this.background.MoveToBack();
			this.UpdateColors();
			if (this.icon != null)
			{
				this.icon.x = this.dimensions.height * -0.5f + this.dimensions.x;
				this.dimensions.x = this.dimensions.x - this.icon.Size;
				this.dimensions.width = this.dimensions.width + this.icon.Size;
			}
			base.Hitbox = this.Dimensions.CloneWithExpansion(4f);
		}

		// Token: 0x06002785 RID: 10117 RVA: 0x000F24A9 File Offset: 0x000F06A9
		protected virtual float GetExtraWidth(Vector2 size)
		{
			return 0f;
		}

		// Token: 0x04001AE8 RID: 6888
		private StringKey labelKey;

		// Token: 0x04001AE9 RID: 6889
		private float anchorX;

		// Token: 0x04001AEA RID: 6890
		private float anchorY;

		// Token: 0x04001AEB RID: 6891
		private FNode content;

		// Token: 0x04001AEC RID: 6892
		private Vector2 contentOrigin;

		// Token: 0x04001AED RID: 6893
		private Vector2 contentOffset = new Vector2(0f, 0f);

		// Token: 0x04001AEE RID: 6894
		private global::Font font;

		// Token: 0x04001AEF RID: 6895
		public FLabel label;

		// Token: 0x04001AF0 RID: 6896
		private Icon primaryIcon;

		// Token: 0x04001AF1 RID: 6897
		private FInstancedGeoSprite newIndicator;

		// Token: 0x04001AF2 RID: 6898
		private FInstancedGeoSprite background;

		// Token: 0x04001AF3 RID: 6899
		private Icon icon;

		// Token: 0x04001AF4 RID: 6900
		private Icon inlineIcon;

		// Token: 0x04001AF5 RID: 6901
		private CircadianColor iconColor;

		// Token: 0x04001AF6 RID: 6902
		private CircadianColor inlineIconColor;

		// Token: 0x04001AF7 RID: 6903
		private int layer;

		// Token: 0x04001AF8 RID: 6904
		private Theme theme;

		// Token: 0x04001AF9 RID: 6905
		private CircadianColor backgroundColor;

		// Token: 0x04001AFA RID: 6906
		private CircadianColor labelColor;

		// Token: 0x04001AFB RID: 6907
		private Color32 opaqueLabelColor;

		// Token: 0x04001AFC RID: 6908
		private AbstractGoTween backgroundColorTween;

		// Token: 0x04001AFD RID: 6909
		private Rect dimensions;

		// Token: 0x04001AFE RID: 6910
		private float minWidth;

		// Token: 0x04001AFF RID: 6911
		private static DeviceVariable<float> LabelPadding = new DeviceVariable<float>(new float[] { 2f, 4f });

		// Token: 0x04001B00 RID: 6912
		private static DeviceVariable<float> LabelPaddingTop = new DeviceVariable<float>(new float[] { 1f, 2f });

		// Token: 0x04001B01 RID: 6913
		private static DeviceVariable<float> LabelPaddingBottom = new DeviceVariable<float>(new float[] { 3f, 6f });

		// Token: 0x04001B02 RID: 6914
		private static DeviceVariable<float> LabelPaddingLeft = new DeviceVariable<float>(new float[] { 4f, 8f });

		// Token: 0x04001B03 RID: 6915
		private static DeviceVariable<float> LabelPaddingRight = new DeviceVariable<float>(new float[] { 12f, 24f });

		// Token: 0x04001B04 RID: 6916
		private static float LabelIconPadding = 8f;

		// Token: 0x04001B05 RID: 6917
		private static DeviceVariable<float> NewIndicatorSize = new DeviceVariable<float>(new float[] { 7f, 14f });

		// Token: 0x04001B06 RID: 6918
		private static DeviceVariable<float> NewIndicatorPadding = new DeviceVariable<float>(new float[] { 20f, 30f });

		// Token: 0x04001B07 RID: 6919
		private static DeviceVariable<Vector2> NewIndicatorOffset = new DeviceVariable<Vector2>(new Vector2[]
		{
			new Vector2(-14f, -14f),
			new Vector2(-24f, -24f)
		});

		// Token: 0x04001B08 RID: 6920
		private static DeviceVariable<float> NewIndicatorFontSize = new DeviceVariable<float>(new float[] { 55f, 90f });

		// Token: 0x04001B09 RID: 6921
		private float indicatorScale = 1f;

		// Token: 0x04001B0A RID: 6922
		private const float TweenDuration = 0.2f;

		// Token: 0x04001B0B RID: 6923
		private const float IconScale = 0.9f;

		// Token: 0x04001B0C RID: 6924
		private static CircadianColor DisabledLabelColor = Constants.DIM_GREY;

		// Token: 0x04001B0D RID: 6925
		private static CircadianColor DisabledBackgroundColor = Constants.GREY;

		// Token: 0x04001B0E RID: 6926
		private static CircadianColor DisabledIconColor = Constants.GREY;

		// Token: 0x04001B0F RID: 6927
		private static CircadianColor DisabledInlineIconColor = Constants.DIM_GREY;

		// Token: 0x04001B10 RID: 6928
		private int buttonAlpha = 255;
	}
}
