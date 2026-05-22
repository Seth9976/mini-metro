using System;
using System.Collections.Generic;

// Token: 0x02000243 RID: 579
public class ArabicHelper
{
	// Token: 0x06001956 RID: 6486 RVA: 0x000A99F3 File Offset: 0x000A7BF3
	private ArabicHelper()
	{
		this.BuildCharacterMaps();
	}

	// Token: 0x170006DC RID: 1756
	// (get) Token: 0x06001957 RID: 6487 RVA: 0x000A9A22 File Offset: 0x000A7C22
	public static ArabicHelper Instance
	{
		get
		{
			if (ArabicHelper.instance == null)
			{
				ArabicHelper.instance = new ArabicHelper();
			}
			return ArabicHelper.instance;
		}
	}

	// Token: 0x06001958 RID: 6488 RVA: 0x000A9A3C File Offset: 0x000A7C3C
	public string ConvertArabic(string normal)
	{
		int length = normal.Length;
		string text = "";
		for (int i = 0; i < length; i++)
		{
			char c = normal[i];
			if (this.CharacterMapContains(c))
			{
				char c2 = ArabicHelper.NullChar;
				char c3 = ArabicHelper.NullChar;
				int num = i - 1;
				int num2 = i + 1;
				while (num >= 0 && this.IsTransparent(normal[num]))
				{
					num--;
				}
				if (num >= 0)
				{
					c2 = normal[num];
					if (this.CharacterMapContains(c2))
					{
						ArabicHelper.CharRep charRep = this.GetCharRep(c2);
						if (charRep.initial == ArabicHelper.NullChar || charRep.medial == ArabicHelper.NullChar)
						{
							c2 = ArabicHelper.NullChar;
						}
					}
					else
					{
						c2 = ArabicHelper.NullChar;
					}
				}
				while (num2 < length && this.IsTransparent(normal[num2]))
				{
					num2++;
				}
				if (num2 < length)
				{
					c3 = normal[num2];
					if (this.CharacterMapContains(c3))
					{
						ArabicHelper.CharRep charRep2 = this.GetCharRep(c3);
						if (charRep2.medial == ArabicHelper.NullChar && charRep2.final == ArabicHelper.NullChar && c3 != 'ـ')
						{
							c3 = ArabicHelper.NullChar;
						}
					}
					else
					{
						c3 = ArabicHelper.NullChar;
					}
				}
				if (c == 'ل' && c3 != ArabicHelper.NullChar && (c3 == 'آ' || c3 == 'أ' || c3 == 'إ' || c3 == 'ا'))
				{
					ArabicHelper.CharRep combCharRep = this.GetCombCharRep(c, c3);
					if (c2 != ArabicHelper.NullChar)
					{
						text += combCharRep.final.ToString();
					}
					else
					{
						text += combCharRep.isolated.ToString();
					}
					i += 2;
					continue;
				}
				ArabicHelper.CharRep charRep3 = this.GetCharRep(c);
				if (c2 != ArabicHelper.NullChar && c3 != ArabicHelper.NullChar && charRep3.medial != ArabicHelper.NullChar)
				{
					text += charRep3.medial.ToString();
					i++;
					continue;
				}
				if (c2 != ArabicHelper.NullChar && charRep3.final != ArabicHelper.NullChar)
				{
					text += charRep3.final.ToString();
					i++;
					continue;
				}
				if (c3 != ArabicHelper.NullChar && charRep3.initial != ArabicHelper.NullChar)
				{
					text += charRep3.initial.ToString();
					i++;
					continue;
				}
				text += charRep3.isolated.ToString();
			}
			else
			{
				text += c.ToString();
			}
		}
		return text;
	}

	// Token: 0x06001959 RID: 6489 RVA: 0x000A9CB8 File Offset: 0x000A7EB8
	private void BuildCharacterMaps()
	{
		this.charMap.Add(new ArabicHelper.CharRep('ء', 'ﺀ', ArabicHelper.NullChar, ArabicHelper.NullChar, ArabicHelper.NullChar));
		this.charMap.Add(new ArabicHelper.CharRep('آ', 'ﺁ', ArabicHelper.NullChar, ArabicHelper.NullChar, 'ﺂ'));
		this.charMap.Add(new ArabicHelper.CharRep('أ', 'ﺃ', ArabicHelper.NullChar, ArabicHelper.NullChar, 'ﺄ'));
		this.charMap.Add(new ArabicHelper.CharRep('ؤ', 'ﺅ', ArabicHelper.NullChar, ArabicHelper.NullChar, 'ﺆ'));
		this.charMap.Add(new ArabicHelper.CharRep('إ', 'ﺇ', ArabicHelper.NullChar, ArabicHelper.NullChar, 'ﺈ'));
		this.charMap.Add(new ArabicHelper.CharRep('ئ', 'ﺉ', 'ﺋ', 'ﺌ', 'ﺊ'));
		this.charMap.Add(new ArabicHelper.CharRep('ا', 'ﺍ', ArabicHelper.NullChar, ArabicHelper.NullChar, 'ﺎ'));
		this.charMap.Add(new ArabicHelper.CharRep('ب', 'ﺏ', 'ﺑ', 'ﺒ', 'ﺐ'));
		this.charMap.Add(new ArabicHelper.CharRep('ة', 'ﺓ', ArabicHelper.NullChar, ArabicHelper.NullChar, 'ﺔ'));
		this.charMap.Add(new ArabicHelper.CharRep('ت', 'ﺕ', 'ﺗ', 'ﺘ', 'ﺖ'));
		this.charMap.Add(new ArabicHelper.CharRep('ث', 'ﺙ', 'ﺛ', 'ﺜ', 'ﺚ'));
		this.charMap.Add(new ArabicHelper.CharRep('ج', 'ﺝ', 'ﺟ', 'ﺠ', 'ﺞ'));
		this.charMap.Add(new ArabicHelper.CharRep('ح', 'ﺡ', 'ﺣ', 'ﺤ', 'ﺢ'));
		this.charMap.Add(new ArabicHelper.CharRep('خ', 'ﺥ', 'ﺧ', 'ﺨ', 'ﺦ'));
		this.charMap.Add(new ArabicHelper.CharRep('د', 'ﺩ', ArabicHelper.NullChar, ArabicHelper.NullChar, 'ﺪ'));
		this.charMap.Add(new ArabicHelper.CharRep('ذ', 'ﺫ', ArabicHelper.NullChar, ArabicHelper.NullChar, 'ﺬ'));
		this.charMap.Add(new ArabicHelper.CharRep('ر', 'ﺭ', ArabicHelper.NullChar, ArabicHelper.NullChar, 'ﺮ'));
		this.charMap.Add(new ArabicHelper.CharRep('ز', 'ﺯ', ArabicHelper.NullChar, ArabicHelper.NullChar, 'ﺰ'));
		this.charMap.Add(new ArabicHelper.CharRep('س', 'ﺱ', 'ﺳ', 'ﺴ', 'ﺲ'));
		this.charMap.Add(new ArabicHelper.CharRep('ش', 'ﺵ', 'ﺷ', 'ﺸ', 'ﺶ'));
		this.charMap.Add(new ArabicHelper.CharRep('ص', 'ﺹ', 'ﺻ', 'ﺼ', 'ﺺ'));
		this.charMap.Add(new ArabicHelper.CharRep('ض', 'ﺽ', 'ﺿ', 'ﻀ', 'ﺾ'));
		this.charMap.Add(new ArabicHelper.CharRep('ط', 'ﻁ', 'ﻃ', 'ﻄ', 'ﻂ'));
		this.charMap.Add(new ArabicHelper.CharRep('ظ', 'ﻅ', 'ﻇ', 'ﻈ', 'ﻆ'));
		this.charMap.Add(new ArabicHelper.CharRep('ع', 'ﻉ', 'ﻋ', 'ﻌ', 'ﻊ'));
		this.charMap.Add(new ArabicHelper.CharRep('غ', 'ﻍ', 'ﻏ', 'ﻐ', 'ﻎ'));
		this.charMap.Add(new ArabicHelper.CharRep('ـ', 'ـ', ArabicHelper.NullChar, ArabicHelper.NullChar, ArabicHelper.NullChar));
		this.charMap.Add(new ArabicHelper.CharRep('ف', 'ﻑ', 'ﻓ', 'ﻔ', 'ﻒ'));
		this.charMap.Add(new ArabicHelper.CharRep('ق', 'ﻕ', 'ﻗ', 'ﻘ', 'ﻖ'));
		this.charMap.Add(new ArabicHelper.CharRep('ك', 'ﻙ', 'ﻛ', 'ﻜ', 'ﻚ'));
		this.charMap.Add(new ArabicHelper.CharRep('ل', 'ﻝ', 'ﻟ', 'ﻠ', 'ﻞ'));
		this.charMap.Add(new ArabicHelper.CharRep('م', 'ﻡ', 'ﻣ', 'ﻤ', 'ﻢ'));
		this.charMap.Add(new ArabicHelper.CharRep('ن', 'ﻥ', 'ﻧ', 'ﻨ', 'ﻦ'));
		this.charMap.Add(new ArabicHelper.CharRep('ه', 'ﻩ', 'ﻫ', 'ﻬ', 'ﻪ'));
		this.charMap.Add(new ArabicHelper.CharRep('و', 'ﻭ', ArabicHelper.NullChar, ArabicHelper.NullChar, 'ﻮ'));
		this.charMap.Add(new ArabicHelper.CharRep('ى', 'ﻯ', ArabicHelper.NullChar, ArabicHelper.NullChar, 'ﻰ'));
		this.charMap.Add(new ArabicHelper.CharRep('ي', 'ﻱ', 'ﻳ', 'ﻴ', 'ﻲ'));
		this.nilCharRep = new ArabicHelper.CharRep(ArabicHelper.NullChar, ArabicHelper.NullChar, ArabicHelper.NullChar, ArabicHelper.NullChar, ArabicHelper.NullChar);
		this.combCharsMap.Add(new ArabicHelper.CharRep('ل', 'آ', 'ﻵ', ArabicHelper.NullChar, ArabicHelper.NullChar, 'ﻶ'));
		this.combCharsMap.Add(new ArabicHelper.CharRep('ل', 'أ', 'ﻷ', ArabicHelper.NullChar, ArabicHelper.NullChar, 'ﻸ'));
		this.combCharsMap.Add(new ArabicHelper.CharRep('ل', 'إ', 'ﻹ', ArabicHelper.NullChar, ArabicHelper.NullChar, 'ﻺ'));
		this.combCharsMap.Add(new ArabicHelper.CharRep('ل', 'ا', 'ﻻ', ArabicHelper.NullChar, ArabicHelper.NullChar, 'ﻼ'));
		this.nilCombCharRep = new ArabicHelper.CharRep(ArabicHelper.NullChar, ArabicHelper.NullChar, ArabicHelper.NullChar, ArabicHelper.NullChar, ArabicHelper.NullChar, ArabicHelper.NullChar);
		this.transparentChars.Add('\u0610');
		this.transparentChars.Add('\u0612');
		this.transparentChars.Add('\u0613');
		this.transparentChars.Add('\u0614');
		this.transparentChars.Add('\u0615');
		this.transparentChars.Add('\u064b');
		this.transparentChars.Add('\u064c');
		this.transparentChars.Add('\u064d');
		this.transparentChars.Add('\u064e');
		this.transparentChars.Add('\u064f');
		this.transparentChars.Add('\u0650');
		this.transparentChars.Add('\u0651');
		this.transparentChars.Add('\u0652');
		this.transparentChars.Add('\u0653');
		this.transparentChars.Add('\u0654');
		this.transparentChars.Add('\u0655');
		this.transparentChars.Add('\u0656');
		this.transparentChars.Add('\u0657');
		this.transparentChars.Add('\u0658');
		this.transparentChars.Add('\u0670');
		this.transparentChars.Add('\u06d6');
		this.transparentChars.Add('\u06d7');
		this.transparentChars.Add('\u06d8');
		this.transparentChars.Add('\u06d9');
		this.transparentChars.Add('\u06da');
		this.transparentChars.Add('\u06db');
		this.transparentChars.Add('\u06dc');
		this.transparentChars.Add('\u06df');
		this.transparentChars.Add('\u06e0');
		this.transparentChars.Add('\u06e1');
		this.transparentChars.Add('\u06e2');
		this.transparentChars.Add('\u06e3');
		this.transparentChars.Add('\u06e4');
		this.transparentChars.Add('\u06e7');
		this.transparentChars.Add('\u06e8');
		this.transparentChars.Add('\u06ea');
		this.transparentChars.Add('\u06eb');
		this.transparentChars.Add('\u06ec');
		this.transparentChars.Add('\u06ed');
	}

	// Token: 0x0600195A RID: 6490 RVA: 0x000AA628 File Offset: 0x000A8828
	private bool CharacterMapContains(char c)
	{
		for (int i = 0; i < this.charMap.Count; i++)
		{
			if (this.charMap[i].code == c)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600195B RID: 6491 RVA: 0x000AA664 File Offset: 0x000A8864
	private ArabicHelper.CharRep GetCharRep(char c)
	{
		for (int i = 0; i < this.charMap.Count; i++)
		{
			if (this.charMap[i].code == c)
			{
				return this.charMap[i];
			}
		}
		return this.nilCharRep;
	}

	// Token: 0x0600195C RID: 6492 RVA: 0x000AA6B0 File Offset: 0x000A88B0
	private ArabicHelper.CharRep GetCombCharRep(char c1, char c2)
	{
		for (int i = 0; i < this.combCharsMap.Count; i++)
		{
			if (this.combCharsMap[i].code == c1 && this.combCharsMap[i].code2 == c2)
			{
				return this.combCharsMap[i];
			}
		}
		return this.nilCombCharRep;
	}

	// Token: 0x0600195D RID: 6493 RVA: 0x000AA710 File Offset: 0x000A8910
	private bool IsTransparent(char c)
	{
		for (int i = 0; i < this.transparentChars.Count; i++)
		{
			if (this.transparentChars[i] == c)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x04000F17 RID: 3863
	private static char NullChar;

	// Token: 0x04000F18 RID: 3864
	private static ArabicHelper instance;

	// Token: 0x04000F19 RID: 3865
	private List<ArabicHelper.CharRep> charMap = new List<ArabicHelper.CharRep>();

	// Token: 0x04000F1A RID: 3866
	private ArabicHelper.CharRep nilCharRep;

	// Token: 0x04000F1B RID: 3867
	private List<ArabicHelper.CharRep> combCharsMap = new List<ArabicHelper.CharRep>();

	// Token: 0x04000F1C RID: 3868
	private ArabicHelper.CharRep nilCombCharRep;

	// Token: 0x04000F1D RID: 3869
	private List<char> transparentChars = new List<char>();

	// Token: 0x02000244 RID: 580
	private struct CharRep
	{
		// Token: 0x0600195E RID: 6494 RVA: 0x000AA745 File Offset: 0x000A8945
		public CharRep(char code, char isolated, char initial, char medial, char final)
		{
			this.code = code;
			this.code2 = ArabicHelper.NullChar;
			this.isolated = isolated;
			this.initial = initial;
			this.medial = medial;
			this.final = final;
		}

		// Token: 0x0600195F RID: 6495 RVA: 0x000AA777 File Offset: 0x000A8977
		public CharRep(char code, char code2, char isolated, char initial, char medial, char final)
		{
			this.code = code;
			this.code2 = code2;
			this.isolated = isolated;
			this.initial = initial;
			this.medial = medial;
			this.final = final;
		}

		// Token: 0x04000F1E RID: 3870
		public char code;

		// Token: 0x04000F1F RID: 3871
		public char code2;

		// Token: 0x04000F20 RID: 3872
		public char isolated;

		// Token: 0x04000F21 RID: 3873
		public char initial;

		// Token: 0x04000F22 RID: 3874
		public char medial;

		// Token: 0x04000F23 RID: 3875
		public char final;
	}
}
