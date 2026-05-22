using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEngine;

// Token: 0x0200024C RID: 588
public class Locale
{
	// Token: 0x170006DD RID: 1757
	// (get) Token: 0x06001968 RID: 6504 RVA: 0x000AA881 File Offset: 0x000A8A81
	// (set) Token: 0x06001969 RID: 6505 RVA: 0x000AA889 File Offset: 0x000A8A89
	public string Id { get; private set; }

	// Token: 0x170006DE RID: 1758
	// (get) Token: 0x0600196A RID: 6506 RVA: 0x000AA892 File Offset: 0x000A8A92
	// (set) Token: 0x0600196B RID: 6507 RVA: 0x000AA89A File Offset: 0x000A8A9A
	public string Name { get; private set; }

	// Token: 0x170006DF RID: 1759
	// (get) Token: 0x0600196C RID: 6508 RVA: 0x000AA8A3 File Offset: 0x000A8AA3
	// (set) Token: 0x0600196D RID: 6509 RVA: 0x000AA8AB File Offset: 0x000A8AAB
	public bool IsComplete { get; private set; }

	// Token: 0x170006E0 RID: 1760
	// (get) Token: 0x0600196E RID: 6510 RVA: 0x000AA8B4 File Offset: 0x000A8AB4
	// (set) Token: 0x0600196F RID: 6511 RVA: 0x000AA8BC File Offset: 0x000A8ABC
	public TextDirection TextDirection { get; private set; }

	// Token: 0x170006E1 RID: 1761
	// (get) Token: 0x06001970 RID: 6512 RVA: 0x000AA8C5 File Offset: 0x000A8AC5
	// (set) Token: 0x06001971 RID: 6513 RVA: 0x000AA8CD File Offset: 0x000A8ACD
	public DigitGrouping DigitGrouping { get; private set; }

	// Token: 0x170006E2 RID: 1762
	// (get) Token: 0x06001972 RID: 6514 RVA: 0x000AA8D6 File Offset: 0x000A8AD6
	// (set) Token: 0x06001973 RID: 6515 RVA: 0x000AA8DE File Offset: 0x000A8ADE
	public StartOfWeek StartOfWeek { get; private set; }

	// Token: 0x170006E3 RID: 1763
	// (get) Token: 0x06001974 RID: 6516 RVA: 0x000AA8E7 File Offset: 0x000A8AE7
	// (set) Token: 0x06001975 RID: 6517 RVA: 0x000AA8EF File Offset: 0x000A8AEF
	public bool CapitaliseNouns { get; private set; }

	// Token: 0x170006E4 RID: 1764
	// (get) Token: 0x06001976 RID: 6518 RVA: 0x000AA8F8 File Offset: 0x000A8AF8
	// (set) Token: 0x06001977 RID: 6519 RVA: 0x000AA900 File Offset: 0x000A8B00
	public string Charset { get; private set; }

	// Token: 0x170006E5 RID: 1765
	// (get) Token: 0x06001978 RID: 6520 RVA: 0x000AA909 File Offset: 0x000A8B09
	public bool IsSelectable
	{
		get
		{
			return this.Name != null;
		}
	}

	// Token: 0x170006E6 RID: 1766
	// (get) Token: 0x06001979 RID: 6521 RVA: 0x000AA914 File Offset: 0x000A8B14
	public LineBreakRule LineBreakRule
	{
		get
		{
			if (this.cannotStartLines != null || this.cannotEndLines != null || this.cannotSplit != null)
			{
				return LineBreakRule.EastAsian;
			}
			return LineBreakRule.Western;
		}
	}

	// Token: 0x0600197A RID: 6522 RVA: 0x000AA934 File Offset: 0x000A8B34
	public LocalizedString GetString(StringKey key)
	{
		if (key == StringId.MINIVERSARY_CROSS_PROMOTION_APPLE_AURORABOREALIS_UDPATE)
		{
			LocalizedString @string = this.GetString(StringId.MINIMETRO_BUTTON_LINE_1);
			LocalizedString string2 = this.GetString(StringId.MINIMETRO_BUTTON_LINE_2);
			return new LocalizedString(@string.locale, @string.localString + "\n\n" + string2.localString);
		}
		StringId id = key.id;
		int num = 0;
		if (key.isPlural)
		{
			num = this.GetPluralForm(key.count);
		}
		if (!this.stringTable.ContainsKey(id))
		{
			Locale fallbackLocale = LocaleDatabase.Instance.FallbackLocale;
			if (fallbackLocale != null && fallbackLocale != this)
			{
				return fallbackLocale.GetString(key);
			}
			return new LocalizedString(fallbackLocale, id.ToString());
		}
		else
		{
			List<string> list = this.stringTable[id];
			string text = list[Mathf.Min(num, list.Count - 1)];
			if (text == null || text.Length == 0)
			{
				for (int i = 0; i < list.Count; i++)
				{
					if (list[i] != null && list[i].Length > 0)
					{
						text = list[i];
						break;
					}
				}
			}
			if (key.parameters == null)
			{
				return new LocalizedString(this, text);
			}
			foreach (KeyValuePair<StringParameterId, string> keyValuePair in key.parameters)
			{
				string text2 = "{" + keyValuePair.Key.ToString() + "}";
				for (int j = text.IndexOf(text2); j >= 0; j = text.IndexOf(text2, j + keyValuePair.Value.Length))
				{
					bool flag = false;
					if (keyValuePair.Value.Length > 0 && keyValuePair.Value[keyValuePair.Value.Length - 1] == '.')
					{
						int num2 = j + text2.Length;
						if (num2 < text.Length && text[num2] == '.')
						{
							flag = true;
						}
					}
					text = text.Substring(0, j) + keyValuePair.Value + text.Substring(j + text2.Length + (flag ? 1 : 0));
				}
			}
			return new LocalizedString(this, text);
		}
	}

	// Token: 0x0600197B RID: 6523 RVA: 0x000AAB9C File Offset: 0x000A8D9C
	public string GetNoun(StringKey key)
	{
		LocalizedString @string = this.GetString(key);
		if (@string.localString == null)
		{
			return null;
		}
		if (this.CapitaliseNouns)
		{
			return @string.localString;
		}
		return @string.localString.ToLower();
	}

	// Token: 0x0600197C RID: 6524 RVA: 0x000AABD8 File Offset: 0x000A8DD8
	public string DativeFormat(string noun)
	{
		if (this.Id.Equals("hr") || this.Id.Equals("sr@latin") || this.Id.Equals("sr") || this.Id.Equals("hu"))
		{
			return this.ChangeEndingToDative(noun);
		}
		if (this.Id.Equals("pl"))
		{
			string[] array = noun.Split(' ', StringSplitOptions.None);
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = this.ChangeEndingToDative(array[i]);
			}
			return string.Join(" ", array);
		}
		return noun;
	}

	// Token: 0x0600197D RID: 6525 RVA: 0x000AAC78 File Offset: 0x000A8E78
	public string LocativeFormat(string noun)
	{
		if (this.Id.Equals("hr") || this.Id.Equals("sr@latin") || this.Id.Equals("sr") || this.Id.Equals("cs"))
		{
			return this.ChangeEndingToLocative(noun);
		}
		if (this.Id.Equals("pl"))
		{
			string[] array = noun.Split(' ', StringSplitOptions.None);
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = this.ChangeEndingToLocative(array[i]);
			}
			return string.Join(" ", array);
		}
		return noun;
	}

	// Token: 0x0600197E RID: 6526 RVA: 0x000AAD18 File Offset: 0x000A8F18
	public string IllativeFormat(string noun)
	{
		if (this.Id.Equals("fi"))
		{
			return this.ChangeEndingToIllative(noun);
		}
		return noun;
	}

	// Token: 0x0600197F RID: 6527 RVA: 0x000AAD38 File Offset: 0x000A8F38
	private string ChangeEndingToDative(string noun)
	{
		string text = noun;
		if (this.Id.Equals("hr") || this.Id.Equals("sr@latin"))
		{
			if (noun.Length < 1)
			{
				return noun;
			}
			char c = noun[noun.Length - 1];
			char c2 = ((c == 'o') ? 'u' : ((c == 'a') ? 'i' : ' '));
			if (c2 != ' ')
			{
				text = noun.Remove(noun.Length - 1, 1) + c2.ToString();
			}
			else
			{
				text += "u";
			}
		}
		else if (this.Id.Equals("sr"))
		{
			if (noun.Length < 1)
			{
				return noun;
			}
			char c3 = noun[noun.Length - 1];
			char c4 = ((c3 == 'o') ? 'y' : ((c3 == 'a' || c3 == 'а') ? 'и' : ' '));
			if (c4 != ' ')
			{
				text = noun.Remove(noun.Length - 1, 1) + c4.ToString();
			}
			else
			{
				text += "y";
			}
		}
		else if (this.Id.Equals("hu"))
		{
			if (noun.Length < 1)
			{
				return noun;
			}
			char c5 = noun[noun.Length - 1];
			char c6 = ' ';
			if (c5 == 'a')
			{
				c6 = 'á';
			}
			else if (c5 == 'e')
			{
				c6 = 'é';
			}
			else if (c5 == 'i')
			{
				c6 = 'í';
			}
			else if (c5 == 'o')
			{
				c6 = 'ó';
			}
			else if (c5 == 'ö')
			{
				c6 = 'ő';
			}
			else if (c5 == 'u')
			{
				c6 = 'ú';
			}
			else if (c5 == 'ü')
			{
				c6 = 'ű';
			}
			if (c6 != ' ')
			{
				text = text.Remove(text.Length - 1, 1) + c6.ToString();
			}
			char c7 = ' ';
			string text2 = "aáeéiíoöóőuüúű";
			string text3 = text.ToLower();
			for (int i = 0; i < text.Length; i++)
			{
				if (text2.IndexOf(text3[i]) != -1)
				{
					c7 = text3[i];
					break;
				}
			}
			if ("eéuüúű".IndexOf(c7) != -1)
			{
				text += "ben";
			}
			else
			{
				text += "ban";
			}
		}
		else if (this.Id.Equals("pl"))
		{
			if (noun.Length < 1)
			{
				return noun;
			}
			char c8 = noun[noun.Length - 1];
			if (c8 == 'n' || c8 == 'm')
			{
				text += "ie";
			}
			else if (c8 == 'r')
			{
				text += "ze";
			}
			else if (c8 == 'l' || c8 == 'k' || c8 == 'ż' || c8 == 'g')
			{
				text += "u";
			}
			else if (c8 == 'y')
			{
				text += "m";
			}
			else
			{
				if (noun.Length < 2)
				{
					return noun;
				}
				string text4 = noun.Substring(noun.Length - 2);
				if (text4 == "ka")
				{
					text = noun.Substring(0, noun.Length - 2) + "ce";
				}
				else if (text4 == "na")
				{
					text = noun.Substring(0, noun.Length - 2) + "nej";
				}
			}
		}
		return text;
	}

	// Token: 0x06001980 RID: 6528 RVA: 0x000AB0A4 File Offset: 0x000A92A4
	private string ChangeEndingToLocative(string noun)
	{
		string text = noun;
		if (this.Id.Equals("hr") || this.Id.Equals("sr@latin"))
		{
			if (noun.Length < 2)
			{
				return noun;
			}
			if (noun.Substring(noun.Length - 2) == "in")
			{
				text = noun.Substring(0, noun.Length - 2) + "nom";
			}
		}
		else if (this.Id.Equals("sr"))
		{
			if (noun.Length < 2)
			{
				return noun;
			}
			if (noun.Substring(noun.Length - 2) == "ин")
			{
				text = noun.Substring(0, noun.Length - 2) + "ном";
			}
		}
		else
		{
			if (this.Id.Equals("pl"))
			{
				return this.ChangeEndingToDative(noun);
			}
			if (this.Id.Equals("cs"))
			{
				return noun + "m";
			}
		}
		return text;
	}

	// Token: 0x06001981 RID: 6529 RVA: 0x000AB1AC File Offset: 0x000A93AC
	private string ChangeEndingToIllative(string noun)
	{
		if (!this.Id.Equals("fi"))
		{
			return noun;
		}
		if (noun == null || noun.Length < 2)
		{
			return noun;
		}
		string text = noun;
		string text2 = noun.Substring(noun.Length - 1);
		if (text2 == "a" || text2 == "ä" || text2 == "e" || text2 == "i" || text2 == "o" || text2 == "ö" || text2 == "u" || text2 == "y")
		{
			text = text + text2 + "n";
		}
		else
		{
			text2 = noun.Substring(noun.Length - 2);
			if (text2 == "er")
			{
				text += "iin";
			}
		}
		return text;
	}

	// Token: 0x06001982 RID: 6530 RVA: 0x000AB290 File Offset: 0x000A9490
	public string FormatNumber(int number)
	{
		string text;
		switch (this.DigitGrouping)
		{
		case DigitGrouping.SPACE_THOUSANDS:
			text = string.Format("{0:#,###0}", number).Replace(',', ' ');
			break;
		case DigitGrouping.PERIOD_THOUSANDS:
			text = string.Format("{0:#,###0}", number).Replace(',', '.');
			break;
		case DigitGrouping.COMMA_TEN_THOUSANDS:
		{
			string text2 = number.ToString();
			StringBuilder stringBuilder = new StringBuilder();
			while (text2.Length > 4)
			{
				stringBuilder.Insert(0, text2.Substring(text2.Length - 4));
				stringBuilder.Insert(0, ',');
				text2 = text2.Substring(0, text2.Length - 4);
			}
			stringBuilder.Insert(0, text2);
			text = stringBuilder.ToString();
			break;
		}
		case DigitGrouping.COMMA_THOUSANDS_HUNDREDS:
		{
			string text3 = number.ToString();
			StringBuilder stringBuilder2 = new StringBuilder();
			if (text3.Length > 3)
			{
				stringBuilder2.Insert(0, text3.Substring(text3.Length - 3));
				stringBuilder2.Insert(0, ',');
				text3 = text3.Substring(0, text3.Length - 3);
			}
			while (text3.Length > 2)
			{
				stringBuilder2.Insert(0, text3.Substring(text3.Length - 2));
				stringBuilder2.Insert(0, ',');
				text3 = text3.Substring(0, text3.Length - 2);
			}
			stringBuilder2.Insert(0, text3);
			text = stringBuilder2.ToString();
			break;
		}
		default:
			text = string.Format("{0:#,###0}", number);
			break;
		}
		return text;
	}

	// Token: 0x06001983 RID: 6531 RVA: 0x000AB420 File Offset: 0x000A9620
	public StringKey FormatMinutes(int numMinutes)
	{
		if (numMinutes < 120)
		{
			string text = this.FormatNumber(numMinutes);
			return new StringKey(StringId.MINUTES, numMinutes, new Dictionary<StringParameterId, string> { 
			{
				StringParameterId.NUM,
				text
			} });
		}
		int num = numMinutes / 60;
		string text2 = this.FormatNumber(num);
		return new StringKey(StringId.HOURS, num, new Dictionary<StringParameterId, string> { 
		{
			StringParameterId.NUM,
			text2
		} });
	}

	// Token: 0x06001984 RID: 6532 RVA: 0x000AB47A File Offset: 0x000A967A
	public string FormatDate(DateTime date)
	{
		return this.FormatDateTime(date, "d");
	}

	// Token: 0x06001985 RID: 6533 RVA: 0x000AB488 File Offset: 0x000A9688
	public string FormatTime(DateTime date)
	{
		return this.FormatDateTime(date, "t");
	}

	// Token: 0x06001986 RID: 6534 RVA: 0x000AB496 File Offset: 0x000A9696
	public string FormatDateTime(DateTime dateTime)
	{
		return this.FormatDateTime(dateTime, "g");
	}

	// Token: 0x06001987 RID: 6535 RVA: 0x000AB4A4 File Offset: 0x000A96A4
	public StringId GetDayLabel(int index)
	{
		int num = ((this.StartOfWeek == StartOfWeek.MONDAY) ? 0 : 6);
		return StringId.MONDAY + (index + num) % 7;
	}

	// Token: 0x06001988 RID: 6536 RVA: 0x000AB4CA File Offset: 0x000A96CA
	public bool HasString(StringKey key)
	{
		return this.stringTable.ContainsKey(key.id);
	}

	// Token: 0x06001989 RID: 6537 RVA: 0x000AB4E0 File Offset: 0x000A96E0
	public string GetNextToken(string text, ref int nextCharIndex)
	{
		string text2 = "";
		if (this.LineBreakRule == LineBreakRule.EastAsian)
		{
			if (nextCharIndex < text.Length)
			{
				text2 += text[nextCharIndex].ToString();
				nextCharIndex++;
			}
			while (nextCharIndex < text.Length)
			{
				char c = text2[text2.Length - 1];
				char c2 = text[nextCharIndex];
				if ((this.cannotEndLines == null || this.cannotEndLines.IndexOf(c) == -1) & (this.cannotStartLines == null || this.cannotStartLines.IndexOf(c2) == -1) & (this.cannotSplit == null || (this.cannotSplit.IndexOf(c) == -1 && this.cannotSplit.IndexOf(c2) == -1)) & (!char.IsNumber(c) || !char.IsNumber(c2)) & (!Locale.IsLatin(c) || !Locale.IsLatin(c2)))
				{
					return text2;
				}
				text2 += c2.ToString();
				nextCharIndex++;
			}
		}
		else
		{
			while (nextCharIndex < text.Length && text[nextCharIndex] != ' ' && text[nextCharIndex] != '\n')
			{
				text2 += text[nextCharIndex].ToString();
				nextCharIndex++;
				if (text[nextCharIndex - 1] == '-')
				{
					break;
				}
			}
		}
		return text2;
	}

	// Token: 0x0600198A RID: 6538 RVA: 0x000AB648 File Offset: 0x000A9848
	private static bool IsLatin(char character)
	{
		return (character >= 'A' && character <= 'Z') || (character >= 'a' && character <= 'z');
	}

	// Token: 0x0600198B RID: 6539 RVA: 0x000AB670 File Offset: 0x000A9870
	public static Locale FromJSON(JSON.Dictionary jsonDictionary)
	{
		string @string = jsonDictionary.GetString("id");
		if (@string == null)
		{
			return null;
		}
		Locale locale = new Locale(@string);
		if (jsonDictionary.ContainsKey("isComplete"))
		{
			locale.IsComplete = jsonDictionary.GetBool("isComplete");
		}
		else
		{
			locale.IsComplete = true;
		}
		string string2 = jsonDictionary.GetString("textDirection");
		locale.TextDirection = ((string2 != null && string2 == "rtl") ? TextDirection.RIGHT_TO_LEFT : TextDirection.LEFT_TO_RIGHT);
		string string3 = jsonDictionary.GetString("digitGrouping");
		locale.DigitGrouping = ((string3 == null) ? DigitGrouping.COMMA_THOUSANDS : ((DigitGrouping)Enum.Parse(typeof(DigitGrouping), string3)));
		string string4 = jsonDictionary.GetString("pluralForm");
		locale.pluralForm = ((string4 == null) ? PluralForm.Latin : ((PluralForm)Enum.Parse(typeof(PluralForm), string4)));
		string string5 = jsonDictionary.GetString("startOfWeek");
		locale.StartOfWeek = ((string5 == null || Platform.Instance.MustStartWeekOnMonday) ? StartOfWeek.MONDAY : ((StartOfWeek)Enum.Parse(typeof(StartOfWeek), string5)));
		locale.CapitaliseNouns = jsonDictionary.ContainsKey("capitaliseNouns") && jsonDictionary.GetBool("capitaliseNouns");
		if (jsonDictionary.ContainsKey("charset"))
		{
			locale.Charset = jsonDictionary.GetString("charset");
		}
		else
		{
			locale.Charset = global::Font.DefaultCharset;
		}
		string string6 = jsonDictionary.GetString("name");
		if (string6 != null)
		{
			locale.Name = string6;
		}
		JSON.Dictionary dictionary = jsonDictionary.GetDictionary("lineBreakRules");
		if (dictionary != null)
		{
			locale.cannotStartLines = dictionary.GetString("cannotStartLines");
			locale.cannotEndLines = dictionary.GetString("cannotEndLines");
			locale.cannotSplit = dictionary.GetString("cannotSplit");
		}
		JSON.Dictionary dictionary2 = jsonDictionary.GetDictionary("stringTable");
		if (dictionary2 == null)
		{
			return null;
		}
		foreach (StringId stringId in (StringId[])Enum.GetValues(typeof(StringId)))
		{
			object obj = dictionary2[stringId.ToString()];
			if (obj != null)
			{
				List<string> list = new List<string>();
				if (obj is string)
				{
					list.Add(obj as string);
				}
				else if (obj is JSON.Array)
				{
					JSON.Array array2 = obj as JSON.Array;
					if (array2 != null)
					{
						for (int j = 0; j < array2.Count; j++)
						{
							string string7 = array2.GetString(j);
							if (string7 != null)
							{
								list.Add(string7);
							}
						}
					}
				}
				if (list.Count != 0)
				{
					locale.stringTable[stringId] = list;
				}
			}
		}
		return locale;
	}

	// Token: 0x0600198C RID: 6540 RVA: 0x000AB907 File Offset: 0x000A9B07
	private Locale(string id)
	{
		this.Id = id;
		this.stringTable = new Dictionary<StringId, List<string>>();
	}

	// Token: 0x0600198D RID: 6541 RVA: 0x000AB924 File Offset: 0x000A9B24
	private string FormatDateTime(DateTime timestamp, string formatCode)
	{
		string text = this.Id.ToString().Replace('_', '-');
		bool flag = false;
		if (text == "ar")
		{
			flag = true;
			text = "ar-EG";
		}
		CultureInfo cultureInfo = null;
		if (text.StartsWith("en-"))
		{
			CultureInfo currentCulture = CultureInfo.CurrentCulture;
			if (currentCulture.TwoLetterISOLanguageName == "en")
			{
				cultureInfo = currentCulture;
			}
		}
		if (cultureInfo == null)
		{
			cultureInfo = new CultureInfo(text);
		}
		string text2 = timestamp.ToString(formatCode, cultureInfo);
		if (flag)
		{
			if (text2.Contains("م"))
			{
				text2 = text2.Replace("م", "").Trim();
				text2 = "ﻡ " + text2;
			}
			if (text2.Contains("ص"))
			{
				text2 = text2.Replace("ص", "").Trim();
				text2 = "ﺹ " + text2;
			}
		}
		Debug.LogFormat("locale {0} has datetime string \"{1}\"", new object[] { this.Id, text2 });
		return text2;
	}

	// Token: 0x0600198E RID: 6542 RVA: 0x000ABA1C File Offset: 0x000A9C1C
	private int GetPluralForm(int n)
	{
		switch (this.pluralForm)
		{
		case PluralForm.Asian:
			return 0;
		case PluralForm.French:
			return (n > 1) ? 1 : 0;
		case PluralForm.Czech:
			return (n == 1) ? 0 : ((n >= 2 && n <= 4) ? 1 : 3);
		case PluralForm.Polish:
			return (n == 1) ? 0 : ((n % 10 >= 2 && n % 10 <= 4 && (n % 100 < 12 || n % 100 > 14)) ? 1 : (((n != 1 && n % 10 >= 0 && n % 10 <= 1) || (n % 10 >= 5 && n % 10 <= 9) || (n % 100 >= 12 && n % 100 <= 14)) ? 2 : 3));
		case PluralForm.Serbian:
			return (n % 10 == 1 && n % 100 != 11) ? 0 : ((n % 10 >= 2 && n % 10 <= 4 && (n % 100 < 10 || n % 100 >= 20)) ? 1 : 2);
		case PluralForm.Romanian:
			return (n == 1) ? 0 : ((n % 100 > 19 || (n % 100 == 0 && n != 0)) ? 2 : 1);
		case PluralForm.Ukrainian:
			return (n % 10 == 1 && n % 100 != 11) ? 0 : ((n % 10 >= 2 && n % 10 <= 4 && (n % 100 < 12 || n % 100 > 14)) ? 1 : ((n % 10 == 0 || (n % 10 >= 5 && n % 10 <= 9) || (n % 100 >= 11 && n % 100 <= 14)) ? 2 : 3));
		case PluralForm.Welsh:
			return (n == 0) ? 0 : ((n == 1) ? 1 : ((n == 2) ? 2 : ((n == 3) ? 3 : ((n == 6) ? 4 : 5))));
		case PluralForm.Russian:
			return (n % 10 == 1 && n % 100 != 11) ? 0 : ((n % 10 >= 2 && n % 10 <= 4 && (n % 100 < 12 || n % 100 > 14)) ? 1 : ((n % 10 == 0 || (n % 10 >= 5 && n % 10 <= 9) || (n % 100 >= 11 && n % 100 <= 14)) ? 2 : 3));
		case PluralForm.Slovenian:
			return (n % 100 == 1) ? 1 : ((n % 100 == 2) ? 2 : ((n % 100 == 3 || n % 100 == 4) ? 3 : 0));
		case PluralForm.Gaelic:
			return (n == 1) ? 0 : ((n == 2) ? 1 : ((n < 7) ? 2 : ((n < 11) ? 3 : 4)));
		case PluralForm.Arabic:
			return (n == 0) ? 0 : ((n == 1) ? 1 : ((n == 2) ? 2 : ((n % 100 >= 3 && n % 100 <= 10) ? 3 : ((n % 100 >= 11 && n % 100 <= 99) ? 4 : 5))));
		}
		return (n != 1) ? 1 : 0;
	}

	// Token: 0x04000F43 RID: 3907
	private Dictionary<StringId, List<string>> stringTable;

	// Token: 0x04000F44 RID: 3908
	private PluralForm pluralForm;

	// Token: 0x04000F45 RID: 3909
	private string cannotStartLines;

	// Token: 0x04000F46 RID: 3910
	private string cannotEndLines;

	// Token: 0x04000F47 RID: 3911
	private string cannotSplit;
}
