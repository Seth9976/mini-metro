using System;
using System.Collections.Generic;
using Metro;
using UnityEngine;

// Token: 0x0200024D RID: 589
public class LocaleDatabase
{
	// Token: 0x0600198F RID: 6543 RVA: 0x000ABCDC File Offset: 0x000A9EDC
	public Locale GetLocale(int index)
	{
		return this.locales[index];
	}

	// Token: 0x06001990 RID: 6544 RVA: 0x000ABCEC File Offset: 0x000A9EEC
	public Locale GetLocale(string id)
	{
		for (int i = 0; i < this.locales.Count; i++)
		{
			if (this.locales[i].Id == id)
			{
				return this.locales[i];
			}
		}
		return null;
	}

	// Token: 0x170006E7 RID: 1767
	// (get) Token: 0x06001991 RID: 6545 RVA: 0x000ABD36 File Offset: 0x000A9F36
	public int LocaleCount
	{
		get
		{
			return this.locales.Count;
		}
	}

	// Token: 0x06001992 RID: 6546 RVA: 0x000ABD44 File Offset: 0x000A9F44
	public bool IsLocaleSelectable(string id)
	{
		Locale locale = this.GetLocale(id);
		return locale != null && locale.IsSelectable;
	}

	// Token: 0x06001993 RID: 6547 RVA: 0x000ABD64 File Offset: 0x000A9F64
	public int GetIndex(Locale locale)
	{
		for (int i = 0; i < this.locales.Count; i++)
		{
			if (this.locales[i] == locale)
			{
				return i;
			}
		}
		return -1;
	}

	// Token: 0x170006E8 RID: 1768
	// (get) Token: 0x06001994 RID: 6548 RVA: 0x000ABD99 File Offset: 0x000A9F99
	// (set) Token: 0x06001995 RID: 6549 RVA: 0x000ABDA1 File Offset: 0x000A9FA1
	public Locale CurrentLocale
	{
		get
		{
			return this.currentLocale;
		}
		set
		{
			this.currentLocale = value;
		}
	}

	// Token: 0x170006E9 RID: 1769
	// (get) Token: 0x06001996 RID: 6550 RVA: 0x000ABDAA File Offset: 0x000A9FAA
	public Locale FallbackLocale
	{
		get
		{
			return this.fallbackLocale;
		}
	}

	// Token: 0x170006EA RID: 1770
	// (get) Token: 0x06001997 RID: 6551 RVA: 0x000ABDB2 File Offset: 0x000A9FB2
	// (set) Token: 0x06001998 RID: 6552 RVA: 0x000ABDCC File Offset: 0x000A9FCC
	public string CurrentLocaleId
	{
		get
		{
			if (this.currentLocale == null)
			{
				return null;
			}
			return this.currentLocale.Id;
		}
		set
		{
			global::Metro.Debug.Log("LocaleDatabase: Changing locale to {0}.", new object[] { value });
			Locale locale = this.GetLocale(value);
			if (locale != null)
			{
				this.currentLocale = locale;
				int i = 0;
				while (i < this.localizedObjects.Count)
				{
					if (!this.localizedObjects[i].IsAlive)
					{
						this.localizedObjects.RemoveAt(i);
					}
					else
					{
						ILocalized localized = this.localizedObjects[i].Target as ILocalized;
						if (localized != null)
						{
							localized.HandleLocaleChanged(locale);
						}
						i++;
					}
				}
			}
		}
	}

	// Token: 0x170006EB RID: 1771
	// (get) Token: 0x06001999 RID: 6553 RVA: 0x000ABE57 File Offset: 0x000AA057
	public string DefaultLocaleId
	{
		get
		{
			return this.defaultLocaleId;
		}
	}

	// Token: 0x0600199A RID: 6554 RVA: 0x000ABE60 File Offset: 0x000AA060
	public Locale MatchLocale(string locale)
	{
		locale = locale.Replace("-", "_");
		string[] array = locale.Split('_', StringSplitOptions.None);
		if (array.Length == 0)
		{
			return null;
		}
		string text = array[0];
		string text2 = text;
		if (text == "nb")
		{
			text = "no";
			text2 = "no";
		}
		if (array.Length > 1)
		{
			text2 = text + "_" + array[1];
		}
		if (!(text2 == "zh_Hant"))
		{
			if (text2 == "zh_Hans")
			{
				text2 = "zh_CN";
			}
		}
		else if (array.Length > 2 && array[2] == "HK")
		{
			text2 = "zh_HK";
		}
		else
		{
			text2 = "zh_TW";
		}
		for (int i = 0; i < this.locales.Count; i++)
		{
			if (this.locales[i].IsSelectable && this.locales[i].Id == text2)
			{
				return this.locales[i];
			}
		}
		if (text == "en")
		{
			text2 = "en_GB";
		}
		else if (text == "es")
		{
			if (array.Length > 1)
			{
				text2 = "es_MX";
			}
			else
			{
				text2 = "es_ES";
			}
		}
		else if (text == "ga")
		{
			text2 = "ga_IE";
		}
		else if (text == "nn")
		{
			text2 = "nn_NO";
		}
		else if (text == "pt")
		{
			text2 = "pt_BR";
		}
		else if (text == "sv")
		{
			text2 = "sv_SE";
		}
		else if (text == "zh")
		{
			if (array.Length > 2 && array[1] == "Hant")
			{
				if (array[2] == "HK")
				{
					text2 = "zh_TW";
				}
				else
				{
					text2 = "zh_HK";
				}
			}
			else
			{
				text2 = "zh_CN";
			}
		}
		else
		{
			text2 = text;
		}
		global::Metro.Debug.Log("checking again with lcid: {0}", new object[] { text2 });
		for (int j = 0; j < this.locales.Count; j++)
		{
			if (this.locales[j].IsSelectable && this.locales[j].Id == text2)
			{
				return this.locales[j];
			}
		}
		return null;
	}

	// Token: 0x0600199B RID: 6555 RVA: 0x000AC0A7 File Offset: 0x000AA2A7
	public void AddLocalizedObject(ILocalized localizedObject)
	{
		this.localizedObjects.Add(new WeakReference(localizedObject));
	}

	// Token: 0x0600199C RID: 6556 RVA: 0x000AC0BC File Offset: 0x000AA2BC
	public void RemoveLocalizedObject(ILocalized localizedObject)
	{
		for (int i = 0; i < this.localizedObjects.Count; i++)
		{
			if (this.localizedObjects[i].Target == localizedObject)
			{
				this.localizedObjects.RemoveAt(i);
				return;
			}
		}
	}

	// Token: 0x0600199D RID: 6557 RVA: 0x000AC100 File Offset: 0x000AA300
	public bool Load()
	{
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		List<string> list = new List<string>();
		list.Add("Locales/en_US");
		if (!Main.IsDemo)
		{
			list.Add("Locales/am");
			list.Add("Locales/ar");
			list.Add("Locales/bg");
			list.Add("Locales/ca");
			list.Add("Locales/cs");
			list.Add("Locales/cy");
			list.Add("Locales/da");
			list.Add("Locales/de");
			list.Add("Locales/el");
			list.Add("Locales/en_GB");
			list.Add("Locales/eo");
			list.Add("Locales/es_ES");
			list.Add("Locales/es_MX");
			list.Add("Locales/fi");
			list.Add("Locales/fr");
			list.Add("Locales/ga_IE");
			list.Add("Locales/hi");
			list.Add("Locales/hr");
			list.Add("Locales/hu");
			list.Add("Locales/id");
			list.Add("Locales/it");
			list.Add("Locales/ja");
			list.Add("Locales/ko");
			list.Add("Locales/mi");
			list.Add("Locales/ms");
			list.Add("Locales/nl");
			list.Add("Locales/nn_NO");
			list.Add("Locales/no");
			list.Add("Locales/pl");
			list.Add("Locales/pt_BR");
			list.Add("Locales/pt_PT");
			list.Add("Locales/ru");
			list.Add("Locales/sk");
			list.Add("Locales/sr");
			list.Add("Locales/sr_CS");
			list.Add("Locales/sv_SE");
			list.Add("Locales/sv_FI");
			list.Add("Locales/tr");
			list.Add("Locales/tg");
			list.Add("Locales/th");
			list.Add("Locales/uk");
			list.Add("Locales/yo");
			list.Add("Locales/zh_CN");
			list.Add("Locales/zh_HK");
			list.Add("Locales/zh_TW");
		}
		foreach (string text in list)
		{
			JSON.Dictionary dictionary = (JSON.Dictionary)JSON.Load(text);
			if (dictionary == null)
			{
				global::Metro.Debug.Log("LocaleDatabase: Failed to load JSON for locale '{0}'.", new object[] { text });
			}
			else
			{
				Locale locale = Locale.FromJSON(dictionary);
				if (locale == null)
				{
					global::Metro.Debug.Log("LocaleDatabase: Failed to parse JSON for locale '{0}'.", new object[] { text });
				}
				else if (!locale.IsComplete && !LocaleDatabase.CanUseIncompleteLocales)
				{
					global::Metro.Debug.Log("LocaleDatabase: Skipping incomplete locale '{0}'.", new object[] { locale.Id });
				}
				else
				{
					int num = 0;
					while (num < this.locales.Count && string.Compare(this.locales[num].Id, locale.Id) < 0)
					{
						num++;
					}
					this.locales.Insert(num, locale);
					string charset = locale.Charset;
					if (charset != null && !this.charsets.Contains(charset))
					{
						this.charsets.Add(charset);
					}
				}
			}
		}
		this.fallbackLocale = this.GetLocale("en_US");
		global::Metro.Debug.Assert(this.fallbackLocale != null);
		this.defaultLocaleId = Platform.Instance.LocaleId;
		if (this.GetLocale(this.defaultLocaleId) == null)
		{
			this.defaultLocaleId = this.fallbackLocale.Id;
		}
		this.CurrentLocaleId = this.defaultLocaleId;
		float realtimeSinceStartup2 = Time.realtimeSinceStartup;
		global::Metro.Debug.Log("LocaleDatabase: Loaded locales in {0}s.", new object[] { realtimeSinceStartup2 - realtimeSinceStartup });
		return true;
	}

	// Token: 0x170006EC RID: 1772
	// (get) Token: 0x0600199E RID: 6558 RVA: 0x000AC4D8 File Offset: 0x000AA6D8
	public List<string> Charsets
	{
		get
		{
			return this.charsets;
		}
	}

	// Token: 0x170006ED RID: 1773
	// (get) Token: 0x0600199F RID: 6559 RVA: 0x000AC4E0 File Offset: 0x000AA6E0
	private static bool CanUseIncompleteLocales
	{
		get
		{
			return !Main.IsMobile;
		}
	}

	// Token: 0x170006EE RID: 1774
	// (get) Token: 0x060019A0 RID: 6560 RVA: 0x000AC4EA File Offset: 0x000AA6EA
	public static LocaleDatabase Instance
	{
		get
		{
			if (LocaleDatabase.instance == null)
			{
				LocaleDatabase.instance = new LocaleDatabase();
			}
			return LocaleDatabase.instance;
		}
	}

	// Token: 0x04000F50 RID: 3920
	private List<Locale> locales = new List<Locale>();

	// Token: 0x04000F51 RID: 3921
	private string defaultLocaleId;

	// Token: 0x04000F52 RID: 3922
	private Locale currentLocale;

	// Token: 0x04000F53 RID: 3923
	private Locale fallbackLocale;

	// Token: 0x04000F54 RID: 3924
	private List<string> charsets = new List<string>();

	// Token: 0x04000F55 RID: 3925
	private List<WeakReference> localizedObjects = new List<WeakReference>();

	// Token: 0x04000F56 RID: 3926
	private static LocaleDatabase instance;
}
