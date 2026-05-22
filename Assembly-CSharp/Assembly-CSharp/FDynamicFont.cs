using System;
using System.Collections.Generic;
using Metro;
using UnityEngine;

// Token: 0x02000005 RID: 5
public class FDynamicFont : FFont
{
	// Token: 0x06000023 RID: 35 RVA: 0x00002EB0 File Offset: 0x000010B0
	public FDynamicFont(string name, string fontName, int size, FontStyle style, FTextParams textParams)
		: base(name, textParams)
	{
		this.size = size;
		this.style = style;
		this.dynamicFont = Resources.Load<global::UnityEngine.Font>(fontName);
		global::UnityEngine.Font.textureRebuilt += this.OnTextureRebuilt;
		Futile.atlasManager.LoadAtlasFromTexture(fontName, this.dynamicFont.material.mainTexture);
		base.element = Futile.atlasManager.GetElementWithName(fontName);
		Futile.instance.SignalUpdate += this.Update;
	}

	// Token: 0x17000008 RID: 8
	// (get) Token: 0x06000024 RID: 36 RVA: 0x00002F3F File Offset: 0x0000113F
	private int FontSizeOnTexture
	{
		get
		{
			return (int)((float)this.size * FDynamicFont.textureScale);
		}
	}

	// Token: 0x06000025 RID: 37 RVA: 0x00002F4F File Offset: 0x0000114F
	public override void RequestCharactersInFont(string characters)
	{
		this.dynamicFont.RequestCharactersInTexture(characters, this.FontSizeOnTexture, this.style);
	}

	// Token: 0x06000026 RID: 38 RVA: 0x00002F69 File Offset: 0x00001169
	public override void AddLabel(FLabel label)
	{
		this.labels.Add(label);
		this.regenerateCharacters = true;
	}

	// Token: 0x06000027 RID: 39 RVA: 0x00002F7E File Offset: 0x0000117E
	public override void RemoveLabel(FLabel label)
	{
		this.labels.Remove(label);
	}

	// Token: 0x06000028 RID: 40 RVA: 0x00002F8D File Offset: 0x0000118D
	public override void HandleLabelChanged(FLabel label)
	{
		this.regenerateCharacters = true;
	}

	// Token: 0x06000029 RID: 41 RVA: 0x00002F98 File Offset: 0x00001198
	public void Update()
	{
		if (this.regenerateCharacters)
		{
			this.regenerateCharacters = false;
			string text = "";
			for (int i = 0; i < this.labels.Count; i++)
			{
				string text2 = this.labels[i].GetText();
				text += text2;
			}
			this.RequestCharactersInFont(text);
			for (int j = 0; j < this.labels.Count; j++)
			{
				this.labels[j].CreateTextQuads();
			}
		}
	}

	// Token: 0x0600002A RID: 42 RVA: 0x00003018 File Offset: 0x00001218
	public override FCharInfo GetCharInfoForLetter(char letter)
	{
		CharacterInfo characterInfo = default(CharacterInfo);
		if (!this.dynamicFont.GetCharacterInfo(letter, out characterInfo, this.FontSizeOnTexture, this.style))
		{
			return null;
		}
		FCharInfo fcharInfo = new FCharInfo();
		fcharInfo.charID = characterInfo.index;
		fcharInfo.width = (float)characterInfo.glyphWidth;
		fcharInfo.height = (float)characterInfo.glyphHeight;
		fcharInfo.uvTopLeft = characterInfo.uvTopLeft;
		fcharInfo.uvTopRight = characterInfo.uvTopRight;
		fcharInfo.uvBottomRight = characterInfo.uvBottomRight;
		fcharInfo.uvBottomLeft = characterInfo.uvBottomLeft;
		fcharInfo.uvRect = Rect.MinMaxRect(characterInfo.uvTopLeft.x, characterInfo.uvTopLeft.y, characterInfo.uvBottomRight.x, characterInfo.uvBottomRight.y);
		fcharInfo.xadvance = (float)characterInfo.advance;
		fcharInfo.letter = letter.ToString();
		fcharInfo.usesDefaultLetterSpacing = FFont.isCJK(fcharInfo.charID) || FFont.isArabic(fcharInfo.charID) || FFont.isThai(fcharInfo.charID);
		return fcharInfo;
	}

	// Token: 0x0600002B RID: 43 RVA: 0x00003134 File Offset: 0x00001334
	public override FLetterQuadLine[] GetQuadInfoForText(string text, FTextParams labelTextParams, TextDirection direction)
	{
		text = ArabicHelper.Instance.ConvertArabic(text);
		this.RequestCharactersInFont(text);
		text = base.PrepareText(text, direction);
		int num = 0;
		int num2 = 0;
		char[] array = text.ToCharArray();
		FLetterQuadLine[] array2 = new FLetterQuadLine[10];
		int num3 = array.Length;
		for (int i = 0; i < num3; i++)
		{
			if (array[i] == '\n')
			{
				array2[num] = default(FLetterQuadLine);
				array2[num].letterCount = num2;
				array2[num].quads = new FLetterQuad[num2];
				num++;
				num2 = 0;
			}
			else
			{
				num2++;
			}
		}
		array2[num] = default(FLetterQuadLine);
		array2[num].letterCount = num2;
		array2[num].quads = new FLetterQuad[num2];
		FLetterQuadLine[] array3 = array2;
		array2 = new FLetterQuadLine[num + 1];
		for (int j = 0; j < num + 1; j++)
		{
			array2[j] = array3[j];
		}
		num = 0;
		num2 = 0;
		float num4 = 0f;
		float num5 = 0f;
		float num6 = float.MaxValue;
		float num7 = float.MinValue;
		float num8 = float.MaxValue;
		float num9 = float.MinValue;
		float num10 = (float)this.size + labelTextParams.scaledLineHeightOffset + labelTextParams.scaledLineHeightOffset;
		bool flag = true;
		for (int k = 0; k < num3; k++)
		{
			char c = array[k];
			if (c == '\n')
			{
				if (num2 == 0)
				{
					array2[num].bounds = new Rect(0f, 0f, num5, num5 - num10);
				}
				else
				{
					array2[num].bounds = new Rect(num6, num8, num7 - num6, num9 - num8);
				}
				num6 = float.MaxValue;
				num7 = float.MinValue;
				num8 = float.MaxValue;
				num9 = float.MinValue;
				num4 = 0f;
				num5 -= num10;
				num++;
				num2 = 0;
			}
			else
			{
				FLetterQuad fletterQuad = default(FLetterQuad);
				CharacterInfo characterInfo;
				if (!this.dynamicFont.GetCharacterInfo(c, out characterInfo, this.FontSizeOnTexture, this.style))
				{
					this.dynamicFont.GetCharacterInfo(' ', out characterInfo, this.FontSizeOnTexture, this.style);
					global::Metro.Debug.Log("failed to find character '{0}'", new object[] { c });
				}
				float num11 = 0f;
				bool flag2 = FFont.isArabic((int)c) || FFont.isCJK((int)c) || FFont.isThai((int)c);
				if (num2 > 0 && !flag2 && !flag)
				{
					num11 += labelTextParams.scaledLetterSpacing + base.textParams.scaledLetterSpacing;
				}
				flag = flag2;
				int num12 = ((direction == TextDirection.LEFT_TO_RIGHT) ? 1 : (-1));
				num4 += num11 * (float)num12;
				fletterQuad.charInfo = new FCharInfo();
				float num13 = 0f;
				float num14 = 0f;
				fletterQuad.charInfo.uvTopLeft = characterInfo.uvTopLeft;
				fletterQuad.charInfo.uvTopRight = characterInfo.uvTopRight;
				fletterQuad.charInfo.uvBottomRight = characterInfo.uvBottomRight;
				fletterQuad.charInfo.uvBottomLeft = characterInfo.uvBottomLeft;
				if (characterInfo.uvTopLeft.x == characterInfo.uvTopRight.x)
				{
					float num15 = 1f / (float)this.dynamicFont.material.mainTexture.width;
					float num16 = 1f / (float)this.dynamicFont.material.mainTexture.height;
					FCharInfo charInfo = fletterQuad.charInfo;
					charInfo.uvTopLeft.x = charInfo.uvTopLeft.x + (num16 + num16 * 0.5f);
					FCharInfo charInfo2 = fletterQuad.charInfo;
					charInfo2.uvTopRight.x = charInfo2.uvTopRight.x + (-num16 + num16 * 0.5f);
					FCharInfo charInfo3 = fletterQuad.charInfo;
					charInfo3.uvBottomRight.x = charInfo3.uvBottomRight.x + (-num16 + -num16 * 0.5f);
					FCharInfo charInfo4 = fletterQuad.charInfo;
					charInfo4.uvBottomLeft.x = charInfo4.uvBottomLeft.x + (num16 + -num16 * 0.5f);
					FCharInfo charInfo5 = fletterQuad.charInfo;
					charInfo5.uvTopLeft.y = charInfo5.uvTopLeft.y + (-num15 + num15 * 0.5f);
					FCharInfo charInfo6 = fletterQuad.charInfo;
					charInfo6.uvTopRight.y = charInfo6.uvTopRight.y + (-num15 - num15 * 0.5f);
					FCharInfo charInfo7 = fletterQuad.charInfo;
					charInfo7.uvBottomRight.y = charInfo7.uvBottomRight.y + (num15 - num15 * 0.5f);
					FCharInfo charInfo8 = fletterQuad.charInfo;
					charInfo8.uvBottomLeft.y = charInfo8.uvBottomLeft.y + (num15 + num15 * 0.5f);
				}
				else
				{
					num13 = 0.5f;
					float num17 = 0.5f / (float)this.dynamicFont.material.mainTexture.width;
					num14 = 0f;
					float num18 = 1.5f / (float)this.dynamicFont.material.mainTexture.height;
					FCharInfo charInfo9 = fletterQuad.charInfo;
					charInfo9.uvTopLeft.x = charInfo9.uvTopLeft.x + num17;
					FCharInfo charInfo10 = fletterQuad.charInfo;
					charInfo10.uvTopRight.x = charInfo10.uvTopRight.x - num17;
					FCharInfo charInfo11 = fletterQuad.charInfo;
					charInfo11.uvBottomRight.x = charInfo11.uvBottomRight.x - num17;
					FCharInfo charInfo12 = fletterQuad.charInfo;
					charInfo12.uvBottomLeft.x = charInfo12.uvBottomLeft.x + num17;
					FCharInfo charInfo13 = fletterQuad.charInfo;
					charInfo13.uvTopLeft.y = charInfo13.uvTopLeft.y - num18;
					FCharInfo charInfo14 = fletterQuad.charInfo;
					charInfo14.uvTopRight.y = charInfo14.uvTopRight.y - num18;
					FCharInfo charInfo15 = fletterQuad.charInfo;
					charInfo15.uvBottomRight.y = charInfo15.uvBottomRight.y + num18;
					FCharInfo charInfo16 = fletterQuad.charInfo;
					charInfo16.uvBottomLeft.y = charInfo16.uvBottomLeft.y + num18;
				}
				if (direction == TextDirection.RIGHT_TO_LEFT)
				{
					num4 -= (float)characterInfo.advance / FDynamicFont.textureScale - num13;
				}
				float num19 = (float)characterInfo.minY / FDynamicFont.textureScale - (float)this.dynamicFont.lineHeight * 0.85f;
				Rect rect = new Rect(num4 + (float)characterInfo.minX / FDynamicFont.textureScale, num19, (float)(characterInfo.maxX - characterInfo.minX) / FDynamicFont.textureScale, (float)(characterInfo.maxY - characterInfo.minY) / FDynamicFont.textureScale);
				rect.width -= num13 * 2f;
				rect.height -= num14 * 2f;
				fletterQuad.rect = rect;
				array2[num].quads[num2] = fletterQuad;
				num6 = Mathf.Min(num6, rect.xMin);
				num7 = Mathf.Max(num7, rect.xMax);
				num8 = Mathf.Min(num8, num5 - num10);
				num9 = Mathf.Max(num9, num5);
				if (direction == TextDirection.LEFT_TO_RIGHT)
				{
					num4 += (float)characterInfo.advance / FDynamicFont.textureScale - num13;
				}
				num2++;
			}
		}
		if (num2 == 0)
		{
			array2[num].bounds = new Rect(0f, 0f, num5, num5 - num10);
		}
		else
		{
			array2[num].bounds = new Rect(num6, num8, num7 - num6, num9 - num8);
		}
		if (direction == TextDirection.RIGHT_TO_LEFT)
		{
			for (int l = 0; l < array2.Length; l++)
			{
				FLetterQuadLine[] array4 = array2;
				int num20 = l;
				array4[num20].bounds.x = array4[num20].bounds.x + array2[l].bounds.width;
				for (int m = 0; m < array2[l].letterCount; m++)
				{
					FLetterQuad[] quads = array2[l].quads;
					int num21 = m;
					quads[num21].rect.x = quads[num21].rect.x + array2[l].bounds.width;
					array2[l].quads[m].CalculateVectors();
				}
			}
		}
		return array2;
	}

	// Token: 0x17000009 RID: 9
	// (get) Token: 0x0600002C RID: 44 RVA: 0x000038B3 File Offset: 0x00001AB3
	private float Baseline
	{
		get
		{
			return (float)this.dynamicFont.ascent * ((float)this.dynamicFont.fontSize / (float)this.size);
		}
	}

	// Token: 0x1700000A RID: 10
	// (get) Token: 0x0600002D RID: 45 RVA: 0x000038D6 File Offset: 0x00001AD6
	public override float lineHeight
	{
		get
		{
			return (float)this.dynamicFont.lineHeight;
		}
	}

	// Token: 0x0600002E RID: 46 RVA: 0x000038E4 File Offset: 0x00001AE4
	private void OnTextureRebuilt(global::UnityEngine.Font font)
	{
		if (font == this.dynamicFont)
		{
			this.regenerateCharacters = true;
		}
	}

	// Token: 0x0400001C RID: 28
	private global::UnityEngine.Font dynamicFont;

	// Token: 0x0400001D RID: 29
	private int size;

	// Token: 0x0400001E RID: 30
	private FontStyle style;

	// Token: 0x0400001F RID: 31
	private List<FLabel> labels = new List<FLabel>();

	// Token: 0x04000020 RID: 32
	private bool regenerateCharacters;

	// Token: 0x04000021 RID: 33
	private static float textureScale = 2f;
}
