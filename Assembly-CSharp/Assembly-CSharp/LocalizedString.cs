using System;
using UnityEngine;

// Token: 0x0200024B RID: 587
public struct LocalizedString
{
	// Token: 0x06001961 RID: 6497 RVA: 0x000AA7A6 File Offset: 0x000A89A6
	public LocalizedString(Locale locale, string localString)
	{
		this.locale = locale;
		this.localString = localString;
	}

	// Token: 0x06001962 RID: 6498 RVA: 0x000AA7B8 File Offset: 0x000A89B8
	public float GetWidth(global::Font font)
	{
		FFont ffont = font.GetFFont(this.locale);
		if (ffont == null)
		{
			return 0f;
		}
		FLetterQuadLine[] quadInfoForText = ffont.GetQuadInfoForText(this, null);
		float num = 0f;
		for (int i = 0; i < quadInfoForText.Length; i++)
		{
			num = Mathf.Max(num, quadInfoForText[i].bounds.width);
		}
		return num;
	}

	// Token: 0x06001963 RID: 6499 RVA: 0x000AA816 File Offset: 0x000A8A16
	public override bool Equals(object obj)
	{
		return obj is LocalizedString && this.Equals((LocalizedString)obj);
	}

	// Token: 0x06001964 RID: 6500 RVA: 0x000AA82E File Offset: 0x000A8A2E
	public bool Equals(LocalizedString obj)
	{
		return this.locale == obj.locale && this.localString == obj.localString;
	}

	// Token: 0x06001965 RID: 6501 RVA: 0x000AA851 File Offset: 0x000A8A51
	public override int GetHashCode()
	{
		return this.locale.GetHashCode() ^ this.localString.GetHashCode();
	}

	// Token: 0x06001966 RID: 6502 RVA: 0x000AA86A File Offset: 0x000A8A6A
	public static bool operator ==(LocalizedString x, LocalizedString y)
	{
		return x.Equals(y);
	}

	// Token: 0x06001967 RID: 6503 RVA: 0x000AA874 File Offset: 0x000A8A74
	public static bool operator !=(LocalizedString x, LocalizedString y)
	{
		return !x.Equals(y);
	}

	// Token: 0x04000F41 RID: 3905
	public Locale locale;

	// Token: 0x04000F42 RID: 3906
	public string localString;
}
