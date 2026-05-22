using System;

// Token: 0x02000281 RID: 641
public class Message
{
	// Token: 0x17000744 RID: 1860
	// (get) Token: 0x06001C42 RID: 7234 RVA: 0x000C492B File Offset: 0x000C2B2B
	// (set) Token: 0x06001C43 RID: 7235 RVA: 0x000C4933 File Offset: 0x000C2B33
	public int Id { get; private set; }

	// Token: 0x17000745 RID: 1861
	// (get) Token: 0x06001C44 RID: 7236 RVA: 0x000C493C File Offset: 0x000C2B3C
	// (set) Token: 0x06001C45 RID: 7237 RVA: 0x000C4944 File Offset: 0x000C2B44
	public LocalizedString Text { get; private set; }

	// Token: 0x17000746 RID: 1862
	// (get) Token: 0x06001C46 RID: 7238 RVA: 0x000C494D File Offset: 0x000C2B4D
	// (set) Token: 0x06001C47 RID: 7239 RVA: 0x000C4955 File Offset: 0x000C2B55
	public string Link { get; private set; }

	// Token: 0x17000747 RID: 1863
	// (get) Token: 0x06001C48 RID: 7240 RVA: 0x000C495E File Offset: 0x000C2B5E
	// (set) Token: 0x06001C49 RID: 7241 RVA: 0x000C4966 File Offset: 0x000C2B66
	public bool IsUrgent { get; private set; }

	// Token: 0x06001C4A RID: 7242 RVA: 0x000C496F File Offset: 0x000C2B6F
	public Message(int id, LocalizedString text, bool isUrgent, string link)
	{
		this.Id = id;
		this.Text = text;
		this.IsUrgent = isUrgent;
		this.Link = link;
	}

	// Token: 0x06001C4B RID: 7243 RVA: 0x000C4994 File Offset: 0x000C2B94
	public static Message FromJSON(JSON.Dictionary jsonDictionary)
	{
		int @int = jsonDictionary.GetInt("id", -1);
		if (@int == -1)
		{
			return null;
		}
		if (Profile.Instance.HasMessageBeenViewed(@int))
		{
			return null;
		}
		int currentTimestamp = Main.CurrentTimestamp;
		int int2 = jsonDictionary.GetInt("start", -1);
		if (int2 != -1 && int2 > currentTimestamp)
		{
			return null;
		}
		int int3 = jsonDictionary.GetInt("end", -1);
		if (int3 != -1 && int3 < currentTimestamp)
		{
			return null;
		}
		JSON.Array array = jsonDictionary.GetArray("platforms");
		if (array != null)
		{
			bool flag = false;
			for (int i = 0; i < array.Count; i++)
			{
				if (array.GetString(i) == Platform.Instance.Id)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				return null;
			}
		}
		Locale locale = null;
		JSON.Dictionary dictionary = jsonDictionary.GetDictionary("text");
		if (dictionary != null)
		{
			if (dictionary.ContainsKey(LocaleDatabase.Instance.CurrentLocaleId))
			{
				locale = LocaleDatabase.Instance.CurrentLocale;
			}
			else
			{
				string localeId = Platform.Instance.LocaleId;
				if (!string.IsNullOrEmpty(localeId) && dictionary.ContainsKey(localeId))
				{
					locale = LocaleDatabase.Instance.GetLocale(localeId);
				}
			}
		}
		if (locale == null)
		{
			return null;
		}
		string @string = dictionary.GetString(locale.Id);
		bool flag2 = jsonDictionary.ContainsKey("urgent") && jsonDictionary.GetBool("urgent");
		string text = null;
		if (jsonDictionary.ContainsKey("link"))
		{
			text = jsonDictionary.GetString("link");
		}
		return new Message(@int, new LocalizedString(locale, @string), flag2, text);
	}
}
