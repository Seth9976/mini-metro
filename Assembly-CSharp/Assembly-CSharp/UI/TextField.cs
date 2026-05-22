using System;
using UnityEngine;

namespace UI
{
	// Token: 0x020003E3 RID: 995
	public class TextField : Element
	{
		// Token: 0x06002903 RID: 10499 RVA: 0x000FB36C File Offset: 0x000F956C
		public TextField(Theme theme, Menu menu, global::Font font, float labelWidth, float padding, StringId defaultValue = StringId.NONE, StringId promptText = StringId.NONE, int layer = 1)
			: this(theme, menu, font, labelWidth, padding, true, defaultValue, promptText, layer)
		{
			this.openInputButton.SignalRelease += this.OnOpenInput;
		}

		// Token: 0x06002904 RID: 10500 RVA: 0x000FB3A4 File Offset: 0x000F95A4
		public TextField(Theme theme, Menu menu, global::Font font, float labelWidth, float padding, Button.TouchEventDelegate onOpenDelegate, StringId defaultValue = StringId.NONE, int layer = 1)
			: this(theme, menu, font, labelWidth, padding, false, defaultValue, StringId.NONE, layer)
		{
			this.openInputButton.SignalRelease += onOpenDelegate;
		}

		// Token: 0x06002905 RID: 10501 RVA: 0x000FB3D4 File Offset: 0x000F95D4
		private TextField(Theme theme, Menu menu, global::Font font, float labelWidth, float padding, bool createPopupPrompt, StringId defaultValue = StringId.NONE, StringId promptText = StringId.NONE, int layer = 1)
		{
			this.theme = theme;
			this.textHeight = font.GetFFont(LocaleDatabase.Instance.CurrentLocale).lineHeight;
			float num = this.textHeight;
			float num2 = labelWidth + 2f * padding;
			float num3 = this.textHeight + 2f * padding;
			this.dimensions = new Rect(num2 * -0.5f, num3 * -0.5f, num2, num3);
			this.layer = layer;
			this.openInputButton = new HitboxButton(this.dimensions, 0f, this.buttonContext);
			this.AddChild(this.openInputButton);
			this.valueLabel = new Label(this.theme, defaultValue, font, Constants.BLACK, TextJustification.Left, -1f, Main.Instance.Scene.MenuDetailPartitionId, this.layer, null);
			this.valueLabel.SetPosition(0f, 0f);
			this.valueLabel.anchorX = 0.5f;
			this.AddChild(this.valueLabel);
			this.DrawBox();
			if (createPopupPrompt)
			{
				this.textPopupPrompt = new TouchKeyboardPromptScreen(menu, base.scale, promptText, new TouchKeyboardPromptScreen.OnKeyboardDone(this.OnPromptDone));
			}
		}

		// Token: 0x06002906 RID: 10502 RVA: 0x000FB520 File Offset: 0x000F9720
		private void DrawBox()
		{
			FSolidBrush fsolidBrush = new FSolidBrush(1f, -1f, -1f);
			FPath fpath = new FPath(4, true);
			fpath.SetPoint(0, new Vector2(this.dimensions.xMin, this.dimensions.yMin));
			fpath.SetPoint(1, new Vector2(this.dimensions.xMin, this.dimensions.yMax));
			fpath.SetPoint(2, new Vector2(this.dimensions.xMax, this.dimensions.yMax));
			fpath.SetPoint(3, new Vector2(this.dimensions.xMax, this.dimensions.yMin));
			FGeo fgeo = fpath.Stroke(fsolidBrush, FStrokePosition.CENTER, false, 0f, null, FStrokeAlphaFringeGeneration.All);
			this.boxSprite = new FGeoSprite(fgeo, Main.Instance.Scene.MenuDetailPartitionId, this.layer, null, -1, null);
			this.boxSprite.color = Constants.BLACK;
			this.AddChild(this.boxSprite);
		}

		// Token: 0x06002907 RID: 10503 RVA: 0x000FB62E File Offset: 0x000F982E
		private void OnOpenInput(Button button, FTouch position)
		{
			NotificationSystem.Instance.DismissNotifications();
			this.textPopupPrompt.Show();
		}

		// Token: 0x06002908 RID: 10504 RVA: 0x000FB645 File Offset: 0x000F9845
		private void OnPromptDone(string value)
		{
			if (value == null)
			{
				value = "";
			}
			this.value = value;
			this.valueLabel.SetText(value, LocaleDatabase.Instance.CurrentLocale.TextDirection);
		}

		// Token: 0x06002909 RID: 10505 RVA: 0x000FB673 File Offset: 0x000F9873
		public void SetValue(string value)
		{
			this.OnPromptDone(value);
		}

		// Token: 0x170009EC RID: 2540
		// (get) Token: 0x0600290A RID: 10506 RVA: 0x000FB67C File Offset: 0x000F987C
		// (set) Token: 0x0600290B RID: 10507 RVA: 0x000FB684 File Offset: 0x000F9884
		public bool IsEnabled
		{
			get
			{
				return this.isEnabled;
			}
			set
			{
				if (this.isEnabled == value)
				{
					return;
				}
				this.isEnabled = value;
				this.openInputButton.IsEnabled = value;
				this.boxSprite.color = (this.isEnabled ? Constants.BLACK : this.theme.UiGreyColor);
				this.valueLabel.color = (this.isEnabled ? Constants.BLACK : this.theme.UiGreyColor);
			}
		}

		// Token: 0x04001C28 RID: 7208
		private Theme theme;

		// Token: 0x04001C29 RID: 7209
		private ButtonContext buttonContext = new ButtonContext();

		// Token: 0x04001C2A RID: 7210
		private Button openInputButton;

		// Token: 0x04001C2B RID: 7211
		private Label valueLabel;

		// Token: 0x04001C2C RID: 7212
		private FGeoSprite boxSprite;

		// Token: 0x04001C2D RID: 7213
		private string value;

		// Token: 0x04001C2E RID: 7214
		private Rect dimensions;

		// Token: 0x04001C2F RID: 7215
		private int layer;

		// Token: 0x04001C30 RID: 7216
		private float textHeight;

		// Token: 0x04001C31 RID: 7217
		private bool isEnabled = true;

		// Token: 0x04001C32 RID: 7218
		private TouchKeyboardPromptScreen textPopupPrompt;
	}
}
