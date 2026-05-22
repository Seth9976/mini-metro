using System;
using UnityEngine;

// Token: 0x02000013 RID: 19
public abstract class FFont
{
	// Token: 0x0600007B RID: 123 RVA: 0x00004B30 File Offset: 0x00002D30
	protected FFont(string name, FTextParams textParams)
	{
		this.LineHeightScale = 1f;
		this._name = name;
		this._textParams = textParams;
	}

	// Token: 0x0600007C RID: 124 RVA: 0x00004B51 File Offset: 0x00002D51
	protected FFont(string name, FAtlasElement element)
	{
		this.LineHeightScale = 1f;
		this._name = name;
		this._element = element;
		this._textParams = new FTextParams(0f, 0f);
	}

	// Token: 0x0600007D RID: 125 RVA: 0x00004B87 File Offset: 0x00002D87
	public virtual void RequestCharactersInFont(string characters)
	{
	}

	// Token: 0x0600007E RID: 126 RVA: 0x00004B87 File Offset: 0x00002D87
	public virtual void AddLabel(FLabel label)
	{
	}

	// Token: 0x0600007F RID: 127 RVA: 0x00004B87 File Offset: 0x00002D87
	public virtual void RemoveLabel(FLabel label)
	{
	}

	// Token: 0x06000080 RID: 128 RVA: 0x00004B87 File Offset: 0x00002D87
	public virtual void HandleLabelChanged(FLabel label)
	{
	}

	// Token: 0x06000081 RID: 129
	public abstract FCharInfo GetCharInfoForLetter(char letter);

	// Token: 0x06000082 RID: 130
	public abstract FLetterQuadLine[] GetQuadInfoForText(string text, FTextParams labelTextParams, TextDirection direction);

	// Token: 0x06000083 RID: 131 RVA: 0x00004B89 File Offset: 0x00002D89
	public FLetterQuadLine[] GetQuadInfoForText(LocalizedString text, FTextParams labelTextParams = null)
	{
		if (labelTextParams == null)
		{
			labelTextParams = new FTextParams(0f, 0f);
		}
		return this.GetQuadInfoForText(text.localString, labelTextParams, text.locale.TextDirection);
	}

	// Token: 0x06000084 RID: 132 RVA: 0x00004BB8 File Offset: 0x00002DB8
	public float GetTextWidth(string text, FTextParams labelTextParams, TextDirection direction)
	{
		FLetterQuadLine[] quadInfoForText = this.GetQuadInfoForText(text, labelTextParams, direction);
		if (quadInfoForText == null || quadInfoForText.Length == 0)
		{
			return 0f;
		}
		float num = 0f;
		for (int i = 0; i < quadInfoForText.Length; i++)
		{
			num = Mathf.Max(num, quadInfoForText[i].bounds.width);
		}
		return num;
	}

	// Token: 0x06000085 RID: 133 RVA: 0x00004C0C File Offset: 0x00002E0C
	protected string PrepareText(string text, TextDirection direction)
	{
		if (text.Length == 0)
		{
			return text;
		}
		if (direction == TextDirection.LEFT_TO_RIGHT)
		{
			return text;
		}
		string text2 = "";
		int num = 0;
		int num2 = -1;
		bool flag = FFont.isArabic((int)text[0]) || FFont.isNeutralCharacter((int)text[0]);
		for (int i = 1; i < text.Length; i++)
		{
			if (FFont.isNeutralCharacter((int)text[i]))
			{
				if (num2 == -1)
				{
					num2 = i;
				}
			}
			else
			{
				if (flag && !FFont.isArabic((int)text[i]))
				{
					text2 += text.Substring(num, i - num);
					num = i;
					flag = false;
				}
				else if (!flag && FFont.isArabic((int)text[i]))
				{
					int num3 = ((num2 == -1) ? i : num2);
					text2 += FFont.ReverseString(text.Substring(num, num3 - num));
					num = num3;
					flag = true;
				}
				num2 = -1;
			}
		}
		if (flag)
		{
			text2 += text.Substring(num);
		}
		else if (num2 == -1)
		{
			text2 += FFont.ReverseString(text.Substring(num));
		}
		else
		{
			text2 += FFont.ReverseString(text.Substring(num, num2 - num));
			text2 += FFont.ReverseString(text.Substring(num2));
		}
		return text2.Replace("\u200f", "");
	}

	// Token: 0x1700001A RID: 26
	// (get) Token: 0x06000086 RID: 134 RVA: 0x00004D50 File Offset: 0x00002F50
	public string name
	{
		get
		{
			return this._name;
		}
	}

	// Token: 0x1700001B RID: 27
	// (get) Token: 0x06000087 RID: 135 RVA: 0x00004D58 File Offset: 0x00002F58
	// (set) Token: 0x06000088 RID: 136 RVA: 0x00004D60 File Offset: 0x00002F60
	public FAtlasElement element
	{
		get
		{
			return this._element;
		}
		protected set
		{
			this._element = value;
		}
	}

	// Token: 0x1700001C RID: 28
	// (get) Token: 0x06000089 RID: 137 RVA: 0x00004D69 File Offset: 0x00002F69
	public FTextParams textParams
	{
		get
		{
			return this._textParams;
		}
	}

	// Token: 0x1700001D RID: 29
	// (get) Token: 0x0600008A RID: 138
	public abstract float lineHeight { get; }

	// Token: 0x1700001E RID: 30
	// (get) Token: 0x0600008B RID: 139 RVA: 0x00004D71 File Offset: 0x00002F71
	// (set) Token: 0x0600008C RID: 140 RVA: 0x00004D79 File Offset: 0x00002F79
	public float LineHeightScale { get; set; }

	// Token: 0x0600008D RID: 141 RVA: 0x00004D82 File Offset: 0x00002F82
	protected static string ReverseString(string s)
	{
		char[] array = s.ToCharArray();
		Array.Reverse<char>(array);
		return new string(array);
	}

	// Token: 0x0600008E RID: 142 RVA: 0x00004D95 File Offset: 0x00002F95
	protected static bool isNeutralCharacter(int code)
	{
		return (code >= 0 && code <= 47) || (code >= 58 && code <= 64);
	}

	// Token: 0x0600008F RID: 143 RVA: 0x00004DB0 File Offset: 0x00002FB0
	protected static bool isArabic(int code)
	{
		return code >= 1536 && ((code >= 1536 && code <= 1791) || (code >= 1872 && code <= 1919) || (code >= 2208 && code <= 2303) || (code >= 64336 && code <= 65023) || (code >= 65136 && code <= 65279));
	}

	// Token: 0x06000090 RID: 144 RVA: 0x00004E24 File Offset: 0x00003024
	protected static bool isCJK(int code)
	{
		return code >= 11904 && ((code >= 11904 && code <= 55215) || (code >= 63744 && code <= 64255) || (code >= 65072 && code <= 65103) || (code >= 131072 && code <= 195103));
	}

	// Token: 0x06000091 RID: 145 RVA: 0x00004E84 File Offset: 0x00003084
	protected static bool isThai(int code)
	{
		return code >= 3584 && code <= 3711;
	}

	// Token: 0x06000092 RID: 146 RVA: 0x00004E9B File Offset: 0x0000309B
	protected static bool isHindi(int code)
	{
		return (code >= 2304 && code <= 2431) || (code >= 43232 && code <= 43263) || (code >= 7376 && code <= 7423);
	}

	// Token: 0x06000093 RID: 147 RVA: 0x00004ED4 File Offset: 0x000030D4
	protected static bool isToneMark(int code)
	{
		return FFont.isThai(code) && (code == 3633 || (code >= 3636 && code <= 3642) || (code >= 3655 && code <= 3662));
	}

	// Token: 0x0400007A RID: 122
	public const int ASCII_NEWLINE = 10;

	// Token: 0x0400007B RID: 123
	public const int ASCII_SPACE = 32;

	// Token: 0x0400007C RID: 124
	public const int ASCII_HYPHEN_MINUS = 45;

	// Token: 0x0400007D RID: 125
	public const int ASCII_LINEHEIGHT_REFERENCE = 77;

	// Token: 0x0400007E RID: 126
	private string _name;

	// Token: 0x0400007F RID: 127
	private FAtlasElement _element;

	// Token: 0x04000080 RID: 128
	private FTextParams _textParams;
}
