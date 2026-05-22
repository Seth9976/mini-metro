using System;
using System.Collections;
using System.Collections.Generic;
using System.Net.Mail;
using Metro;
using UI;
using UnityEngine;
using UnityEngine.Networking;

// Token: 0x0200027D RID: 637
public class StudioScreen : MenuScreen, ILocalized
{
	// Token: 0x06001BF2 RID: 7154 RVA: 0x000C1408 File Offset: 0x000BF608
	public StudioScreen(Menu menu)
		: base(menu)
	{
		this.isNativeNewsletterSignupSupported = Main.IsMobile && TouchScreenKeyboard.isSupported;
		Vector2 vector = new Vector2(-280f * this.AspectScale, 35f);
		float num = 384f;
		FInstancedGeoSprite dpc = GeoFactory.Instance.GetDPC(num, global::UI.Constants.DPC_RED, 0);
		dpc.SetPosition(vector);
		base.LocalFrame.AddChild(dpc);
		Panel panel = new Panel(this.theme, -1f, false, null);
		ButtonFlags buttonFlags = ButtonFlags.MEDIUM;
		LabelButton labelButton = null;
		if (Platform.Instance.SupportsSocialMediaLinks)
		{
			labelButton = panel.AddButton(new Icon(this.theme, Icon.Type.FACEBOOK, global::UI.Constants.PERSISTENT_WHITE, false, -1f, 0), buttonFlags, null, new Button.TouchEventDelegate(this.OnFacebook), 0.5f, 0, -1f);
			panel.Cursor = 0f;
			this.socialMediaButtons.Add(labelButton);
			labelButton = panel.AddButton(new Icon(this.theme, Icon.Type.TWITTER, global::UI.Constants.PERSISTENT_WHITE, false, -1f, 0), buttonFlags, null, new Button.TouchEventDelegate(this.OnTwitter), 0.5f, 0, -1f);
			panel.Cursor = 0f;
			this.socialMediaButtons.Add(labelButton);
		}
		if (labelButton != null)
		{
			float num2 = labelButton.Dimensions.width * ((this.socialMediaButtons.Count > 2) ? 1.1f : 1.4f);
			float num3 = num2 * (1f - (float)(this.socialMediaButtons.Count - 1) / 2f);
			for (int i = 0; i < this.socialMediaButtons.Count; i++)
			{
				this.socialMediaButtons[i].x = num3 + num2 * (float)i;
			}
			panel.Build(0f, 0f);
			base.LocalFrame.AddPanel(panel, vector + new Vector2(-labelButton.Dimensions.width * 1.1f, -num * 0.5f));
		}
		this.BuildRightPanel();
		if (this.isNativeNewsletterSignupSupported)
		{
			this.emailPopupPrompt = new TouchKeyboardPromptScreen(base.Menu, base.Scale, StringId.ENTER_EMAIL_PROMPT, new TouchKeyboardPromptScreen.OnKeyboardDone(this.PostEmailAddress));
		}
		base.SetBackOption(MenuOption.Home, CardinalDirection.SOUTHWEST, KeyCode.Escape);
		base.Scale = 0.7f;
		base.Position = new Vector2(600f, 640f);
		LocaleDatabase.Instance.AddLocalizedObject(this);
	}

	// Token: 0x06001BF3 RID: 7155 RVA: 0x000C168C File Offset: 0x000BF88C
	public override void HandleTransitionIn(global::UI.Screen previousScreen)
	{
		base.HandleTransitionIn(previousScreen);
		if (this.languageSelect != null && StudioScreen.languages != null)
		{
			int num = 0;
			Locale currentLocale = LocaleDatabase.Instance.CurrentLocale;
			for (int i = 0; i < StudioScreen.languages.Count; i++)
			{
				if (StudioScreen.languages[i].Locale == currentLocale)
				{
					num = i;
					break;
				}
			}
			this.languageSelect.SelectionIndex = num;
		}
	}

	// Token: 0x06001BF4 RID: 7156 RVA: 0x000C16F4 File Offset: 0x000BF8F4
	public override void HandleLocaleChanged(Locale newLocale)
	{
		this.BuildRightPanel();
	}

	// Token: 0x06001BF5 RID: 7157 RVA: 0x000C16FC File Offset: 0x000BF8FC
	private void BuildRightPanel()
	{
		float num = 480f;
		if (this.rightPanel != null)
		{
			this.rightPanel.Clear();
			base.LocalFrame.RemovePanel(this.rightPanel, false);
		}
		else
		{
			this.rightPanel = new Panel(this.theme, num, false, null);
		}
		global::Font font = FontDatabase.Helvetica22;
		if ((Main.Instance.DeviceTraits & DeviceTraits.Phone) == DeviceTraits.Phone)
		{
			font = FontDatabase.Helvetica28;
		}
		Label label = this.rightPanel.AddParagraph(StringId.STUDIO_BLURB, font, TextJustification.Center, 4f, 4f, 0);
		this.rightPanel.AddWhitespace(25f);
		label.anchorX = 0.5f;
		label.x = num * 0.5f;
		Label label2 = this.rightPanel.AddParagraph(StringId.NEWSLETTER_BLURB, font, TextJustification.Center, 4f, 4f, 0);
		this.rightPanel.AddWhitespace(35f);
		label2.anchorX = 0.5f;
		label2.x = num * 0.5f;
		if (this.isNativeNewsletterSignupSupported)
		{
			if (StudioScreen.languages == null)
			{
				StudioScreen.languages = new List<StudioScreen.NewsletterLanguage>();
				StudioScreen.languages.Add(new StudioScreen.NewsletterLanguage("en_US", "English"));
				StudioScreen.languages.Add(new StudioScreen.NewsletterLanguage("de", null));
				StudioScreen.languages.Add(new StudioScreen.NewsletterLanguage("fr", null));
				StudioScreen.languages.Add(new StudioScreen.NewsletterLanguage("zh_CN", null));
			}
			this.languageSelect = this.rightPanel.AddSelect(StringId.NONE, new Select.SignalDelegate(this.OnLanguage), true, true, 0, 180f, false);
			for (int i = 0; i < StudioScreen.languages.Count; i++)
			{
				StudioScreen.NewsletterLanguage newsletterLanguage = StudioScreen.languages[i];
				this.languageSelect.AddOption(new LocalizedString(newsletterLanguage.Locale, newsletterLanguage.Name), newsletterLanguage, i == 0);
			}
			this.languageSelect.x = num * 0.5f;
		}
		float cursor = this.rightPanel.Cursor;
		FNode fnode = this.rightPanel.AddButton(StringId.NEWSLETTER_SIGN_UP, ButtonFlags.SMALL, null, new Button.TouchEventDelegate(this.OnNewsletter), 0.5f, KeyCode.None, 0, true);
		this.rightPanel.Cursor = cursor;
		fnode.x = num * 0.5f;
		this.rightPanel.Build(0.5f, 0.5f);
		base.LocalFrame.AddPanel(this.rightPanel, new Vector2(180f * this.AspectScale, 0f));
	}

	// Token: 0x1700073A RID: 1850
	// (get) Token: 0x06001BF6 RID: 7158 RVA: 0x000C1976 File Offset: 0x000BFB76
	private float AspectScale
	{
		get
		{
			return 1f / Mathf.Lerp(Mathf.Clamp(Main.Instance.AspectScale, 0.7f, 1.3f), 1f, 0.5f);
		}
	}

	// Token: 0x06001BF7 RID: 7159 RVA: 0x000C19A6 File Offset: 0x000BFBA6
	private void PostEmailAddress(string address)
	{
		if (this.IsValidEmail(address))
		{
			Main.Instance.StartCoroutine(this.UploadAddress(address));
			return;
		}
		this.ShowInvalidEmailError();
	}

	// Token: 0x06001BF8 RID: 7160 RVA: 0x000C19CC File Offset: 0x000BFBCC
	private bool IsValidEmail(string email)
	{
		bool flag;
		try
		{
			flag = new MailAddress(email).Address == email;
		}
		catch
		{
			flag = false;
		}
		return flag;
	}

	// Token: 0x06001BF9 RID: 7161 RVA: 0x000C1A04 File Offset: 0x000BFC04
	private IEnumerator UploadAddress(string address)
	{
		List<IMultipartFormSection> list = new List<IMultipartFormSection>();
		list.Add(new MultipartFormDataSection("email", address));
		if (this.languageSelect != null && StudioScreen.languages != null)
		{
			int selectionIndex = this.languageSelect.SelectionIndex;
			if (selectionIndex >= 0 && selectionIndex < StudioScreen.languages.Count)
			{
				list.Add(new MultipartFormDataSection("language", StudioScreen.languages[selectionIndex].Id));
			}
		}
		UnityWebRequest www = UnityWebRequest.Post("https://api.dinopoloclub.com/1/newsletter/minimetro/signup/", list);
		yield return www.SendWebRequest();
		if (www.result != UnityWebRequest.Result.Success)
		{
			global::Metro.Debug.Log("SocialMediaScreen: Subscribe error: {0}, code: {1}, message text: {2}.", new object[]
			{
				www.error,
				www.responseCode,
				www.downloadHandler.text
			});
			this.HandleSubscribeError((int)www.responseCode);
		}
		else
		{
			this.ShowSuccessMessage();
		}
		yield break;
	}

	// Token: 0x06001BFA RID: 7162 RVA: 0x000C1A1A File Offset: 0x000BFC1A
	protected override void OnBack(Button button, FTouch touch)
	{
		NotificationSystem.Instance.DismissNotifications();
		base.OnBack(button, touch);
	}

	// Token: 0x1700073B RID: 1851
	// (get) Token: 0x06001BFB RID: 7163 RVA: 0x00003D18 File Offset: 0x00001F18
	private bool canOpenFacebookLinks
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06001BFC RID: 7164 RVA: 0x000C1A2E File Offset: 0x000BFC2E
	private void OnFacebook(Button button, FTouch position)
	{
		if (this.emailPopupPrompt != null)
		{
			this.emailPopupPrompt.Hide();
		}
		if (this.canOpenFacebookLinks)
		{
			this.OpenURL("fb://page/223472447844518");
			return;
		}
		this.OpenURL("https://facebook.com/dinopoloclub/");
	}

	// Token: 0x06001BFD RID: 7165 RVA: 0x000C1A62 File Offset: 0x000BFC62
	private void OnTwitter(Button button, FTouch position)
	{
		if (this.emailPopupPrompt != null)
		{
			this.emailPopupPrompt.Hide();
		}
		this.OpenURL("https://twitter.com/MiniMetroGame");
	}

	// Token: 0x06001BFE RID: 7166 RVA: 0x000C1A82 File Offset: 0x000BFC82
	private void OnNewsletter(Button button, FTouch position)
	{
		if (this.isNativeNewsletterSignupSupported && this.emailPopupPrompt != null)
		{
			NotificationSystem.Instance.DismissNotifications();
			this.emailPopupPrompt.Show();
			return;
		}
		this.OpenURL("https://dinopoloclub.com/#email-signup");
	}

	// Token: 0x06001BFF RID: 7167 RVA: 0x000C1AB5 File Offset: 0x000BFCB5
	public void HandleSubscribeError(int errorCode)
	{
		if (errorCode == 300)
		{
			this.ShowInvalidEmailError();
			return;
		}
		if (errorCode == 0)
		{
			this.ShowUnconnectedError();
			return;
		}
		this.ShowUnknownError();
	}

	// Token: 0x06001C00 RID: 7168 RVA: 0x000C1AD6 File Offset: 0x000BFCD6
	private void ShowSuccessMessage()
	{
		NotificationSystem.Instance.AddNotification(LocaleDatabase.Instance.CurrentLocale.GetString(StringId.SUBSCRIBE_SUCCESSFUL), NotificationSystem.Position.TOP_CENTRE, null);
	}

	// Token: 0x06001C01 RID: 7169 RVA: 0x000C1AFD File Offset: 0x000BFCFD
	private void ShowInvalidEmailError()
	{
		NotificationSystem.Instance.AddNotification(LocaleDatabase.Instance.CurrentLocale.GetString(StringId.INVALID_EMAIL_ERROR), NotificationSystem.Position.TOP_CENTRE, null);
	}

	// Token: 0x06001C02 RID: 7170 RVA: 0x000C1B24 File Offset: 0x000BFD24
	private void ShowUnconnectedError()
	{
		NotificationSystem.Instance.AddNotification(LocaleDatabase.Instance.CurrentLocale.GetString(StringId.UNCONNECTED_ERROR), NotificationSystem.Position.TOP_CENTRE, null);
	}

	// Token: 0x06001C03 RID: 7171 RVA: 0x000C1B4B File Offset: 0x000BFD4B
	private void ShowUnknownError()
	{
		NotificationSystem.Instance.AddNotification(LocaleDatabase.Instance.CurrentLocale.GetString(StringId.UNKNOWN_ERROR_OCCURED), NotificationSystem.Position.TOP_CENTRE, null);
	}

	// Token: 0x06001C04 RID: 7172 RVA: 0x00004B87 File Offset: 0x00002D87
	private void OnLanguage(Select select)
	{
	}

	// Token: 0x06001C05 RID: 7173 RVA: 0x000C1B72 File Offset: 0x000BFD72
	private void OnDPCCommunity(Button button, FTouch position)
	{
		this.OpenURL("http://community.dinopoloclub.com/");
	}

	// Token: 0x06001C06 RID: 7174 RVA: 0x000B181F File Offset: 0x000AFA1F
	private void OpenURL(string url)
	{
		Application.OpenURL(url);
	}

	// Token: 0x04001381 RID: 4993
	private const string EMAIL_POST_URL = "https://api.dinopoloclub.com/1/newsletter/minimetro/signup/";

	// Token: 0x04001382 RID: 4994
	private Panel rightPanel;

	// Token: 0x04001383 RID: 4995
	private Select languageSelect;

	// Token: 0x04001384 RID: 4996
	private static List<StudioScreen.NewsletterLanguage> languages;

	// Token: 0x04001385 RID: 4997
	private bool isNativeNewsletterSignupSupported;

	// Token: 0x04001386 RID: 4998
	private TouchKeyboardPromptScreen emailPopupPrompt;

	// Token: 0x04001387 RID: 4999
	private List<LabelButton> socialMediaButtons = new List<LabelButton>();

	// Token: 0x0200027E RID: 638
	private class NewsletterLanguage
	{
		// Token: 0x06001C07 RID: 7175 RVA: 0x000C1B7F File Offset: 0x000BFD7F
		public NewsletterLanguage(string localeId, string nameOverride = null)
		{
			this.locale = LocaleDatabase.Instance.GetLocale(localeId);
			this.nameOverride = nameOverride;
		}

		// Token: 0x1700073C RID: 1852
		// (get) Token: 0x06001C08 RID: 7176 RVA: 0x000C1B9F File Offset: 0x000BFD9F
		public string Id
		{
			get
			{
				return this.locale.Id;
			}
		}

		// Token: 0x1700073D RID: 1853
		// (get) Token: 0x06001C09 RID: 7177 RVA: 0x000C1BAC File Offset: 0x000BFDAC
		public string Name
		{
			get
			{
				if (this.nameOverride != null)
				{
					return this.nameOverride;
				}
				return this.locale.Name;
			}
		}

		// Token: 0x1700073E RID: 1854
		// (get) Token: 0x06001C0A RID: 7178 RVA: 0x000C1BC8 File Offset: 0x000BFDC8
		public Locale Locale
		{
			get
			{
				return this.locale;
			}
		}

		// Token: 0x04001388 RID: 5000
		private Locale locale;

		// Token: 0x04001389 RID: 5001
		private string nameOverride;
	}
}
