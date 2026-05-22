using System;
using System.Collections.Generic;
using Metro;
using UI;
using UnityEngine;

// Token: 0x02000027 RID: 39
public class FStaticFont : FFont
{
	// Token: 0x06000111 RID: 273 RVA: 0x00006FB3 File Offset: 0x000051B3
	public FStaticFont(string name, int size, FAtlasElement element, string configPath, FTextParams textParams)
		: base(name, textParams)
	{
		base.element = element;
		this.LoadAndParseConfigFile(configPath, size);
	}

	// Token: 0x06000112 RID: 274 RVA: 0x00006FDC File Offset: 0x000051DC
	private void LoadAndParseConfigFile(string configPath, int size)
	{
		TextAsset textAsset = (TextAsset)Resources.Load(configPath, typeof(TextAsset));
		if (textAsset == null)
		{
			throw new FutileException("Couldn't find font config file " + configPath);
		}
		string[] array = new string[] { "\n" };
		string[] array2 = textAsset.text.Split(array, StringSplitOptions.RemoveEmptyEntries);
		if (array2.Length <= 1)
		{
			array[0] = "\r\n";
			array2 = textAsset.text.Split(array, StringSplitOptions.RemoveEmptyEntries);
		}
		if (array2.Length <= 1)
		{
			array[0] = "\r";
			array2 = textAsset.text.Split(array, StringSplitOptions.RemoveEmptyEntries);
		}
		if (array2.Length <= 1)
		{
			throw new FutileException("Your font file is messed up");
		}
		int num = 0;
		this._charInfosByID = new Dictionary<uint, FCharInfo>(127);
		FCharInfo fcharInfo = new FCharInfo();
		this._charInfosByID[0U] = fcharInfo;
		float resourceScaleInverse = Futile.resourceScaleInverse;
		Vector2 textureSize = base.element.atlas.textureSize;
		int num2 = array2.Length;
		List<FKerningInfo> list = new List<FKerningInfo>();
		for (int i = 0; i < num2; i++)
		{
			string[] array3 = array2[i].Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
			if (array3[0] == "common")
			{
				this._configWidth = int.Parse(array3[3].Split('=', StringSplitOptions.None)[1]);
				this._configRatio = ((this._configWidth == 0) ? 1f : (base.element.sourcePixelSize.x / (float)this._configWidth));
				this._lineHeight = (float)int.Parse(array3[1].Split('=', StringSplitOptions.None)[1]) * this._configRatio * resourceScaleInverse;
			}
			else if (array3[0] == "chars")
			{
				int num3 = int.Parse(array3[1].Split('=', StringSplitOptions.None)[1]);
				this._charInfos = new FCharInfo[num3 + 1];
			}
			else if (array3[0] == "char")
			{
				FCharInfo fcharInfo2 = new FCharInfo();
				int num4 = array3.Length;
				for (int j = 1; j < num4; j++)
				{
					string[] array4 = array3[j].Split('=', StringSplitOptions.None);
					string text = array4[0];
					if (text == "letter")
					{
						if (array4[1].Length >= 3)
						{
							fcharInfo2.letter = array4[1].Substring(1, 1);
						}
					}
					else if (!(text == "\r"))
					{
						int num5 = int.Parse(array4[1]);
						float num6 = (float)num5;
						if (text == "id")
						{
							fcharInfo2.charID = num5;
						}
						else if (text == "x")
						{
							fcharInfo2.x = num6 * this._configRatio - base.element.sourceRect.x * Futile.resourceScale;
						}
						else if (text == "y")
						{
							fcharInfo2.y = num6 * this._configRatio - base.element.sourceRect.y * Futile.resourceScale;
						}
						else if (text == "width")
						{
							fcharInfo2.width = num6 * this._configRatio;
						}
						else if (text == "height")
						{
							fcharInfo2.height = num6 * this._configRatio;
						}
						else if (text == "xoffset")
						{
							fcharInfo2.offsetX = num6 * this._configRatio;
						}
						else if (text == "yoffset")
						{
							fcharInfo2.offsetY = num6 * this._configRatio;
						}
						else if (text == "xadvance")
						{
							fcharInfo2.xadvance = num6 * this._configRatio;
						}
						else if (text == "page")
						{
							fcharInfo2.page = num5;
						}
					}
				}
				fcharInfo2.usesDefaultLetterSpacing = FFont.isCJK(fcharInfo2.charID) || FFont.isArabic(fcharInfo2.charID) || FFont.isThai(fcharInfo2.charID) || FFont.isHindi(fcharInfo2.charID);
				Rect rect = new Rect(base.element.uvRect.x + fcharInfo2.x / textureSize.x, (textureSize.y - fcharInfo2.y - fcharInfo2.height) / textureSize.y - (1f - base.element.uvRect.yMax), fcharInfo2.width / textureSize.x, fcharInfo2.height / textureSize.y);
				fcharInfo2.uvRect = rect;
				fcharInfo2.uvTopLeft.Set(rect.xMin, rect.yMax);
				fcharInfo2.uvTopRight.Set(rect.xMax, rect.yMax);
				fcharInfo2.uvBottomRight.Set(rect.xMax, rect.yMin);
				fcharInfo2.uvBottomLeft.Set(rect.xMin, rect.yMin);
				fcharInfo2.width *= resourceScaleInverse;
				fcharInfo2.height *= resourceScaleInverse;
				fcharInfo2.offsetX *= resourceScaleInverse;
				fcharInfo2.offsetY *= resourceScaleInverse;
				fcharInfo2.xadvance *= resourceScaleInverse;
				this._charInfosByID[(uint)fcharInfo2.charID] = fcharInfo2;
				this._charInfos[num] = fcharInfo2;
				num++;
			}
			else if (!(array3[0] == "kernings"))
			{
				if (array3[0] == "kerning")
				{
					FKerningInfo fkerningInfo = new FKerningInfo();
					fkerningInfo.first = -1;
					int num4 = array3.Length;
					for (int k = 1; k < num4; k++)
					{
						string[] array5 = array3[k].Split('=', StringSplitOptions.None);
						if (array5.Length >= 2)
						{
							string text2 = array5[0];
							int num7 = int.Parse(array5[1]);
							if (text2 == "first")
							{
								fkerningInfo.first = num7;
							}
							else if (text2 == "second")
							{
								fkerningInfo.second = num7;
							}
							else if (text2 == "amount")
							{
								fkerningInfo.amount = (float)num7 * this._configRatio * resourceScaleInverse;
							}
						}
					}
					if (fkerningInfo.first != -1)
					{
						list.Add(fkerningInfo);
					}
				}
				else if (!(array3[0] == "clusters") && array3[0] == "cluster")
				{
					Cluster cluster = null;
					int num8 = 0;
					for (int l = 1; l < 4; l++)
					{
						string[] array6 = array3[l].Split('=', StringSplitOptions.None);
						if (array6.Length >= 2)
						{
							string text3 = array6[0];
							int num9 = int.Parse(array6[1]);
							if (text3 == "base")
							{
								if (this._charInfosByID.ContainsKey((uint)num9))
								{
									FCharInfo fcharInfo3 = this._charInfosByID[(uint)num9];
									cluster = new Cluster();
									if (fcharInfo3.clusters == null)
									{
										fcharInfo3.clusters = new List<Cluster>();
									}
									fcharInfo3.clusters.Add(cluster);
								}
							}
							else if (text3 == "xadvance")
							{
								if (cluster != null)
								{
									cluster.xAdvance = (float)num9 * this._configRatio * resourceScaleInverse;
								}
							}
							else if (text3 == "markcount")
							{
								num8 = num9;
							}
						}
					}
					if (cluster != null && num8 > 0)
					{
						for (int m = 0; m < num8; m++)
						{
							int num10 = 4 + 3 * m;
							cluster.marks.Add(Convert.ToUInt32(array3[num10]));
							cluster.markPositions.Add(new Vector2(Convert.ToSingle(array3[num10 + 1]), Convert.ToSingle(array3[num10 + 2])) * this._configRatio * resourceScaleInverse);
						}
					}
				}
			}
		}
		FontKerning.AdjustKernings(list, (float)size * this._configRatio * resourceScaleInverse, this._charInfosByID);
		this._kerningInfos = list.ToArray();
		if (this._charInfosByID.ContainsKey(32U))
		{
			this._charInfosByID[32U].offsetX = 0f;
			this._charInfosByID[32U].offsetY = 0f;
		}
	}

	// Token: 0x06000113 RID: 275 RVA: 0x000077FC File Offset: 0x000059FC
	private void AdjustKerning(List<FKerningInfo> kernings, char first, char second, float adjustment)
	{
		foreach (FKerningInfo fkerningInfo in kernings)
		{
			if (fkerningInfo.first == (int)first && fkerningInfo.second == (int)second)
			{
				fkerningInfo.amount += adjustment;
				return;
			}
		}
		kernings.Add(new FKerningInfo
		{
			first = (int)first,
			second = (int)second,
			amount = adjustment
		});
	}

	// Token: 0x06000114 RID: 276 RVA: 0x00007888 File Offset: 0x00005A88
	public override FCharInfo GetCharInfoForLetter(char letter)
	{
		if (this._charInfosByID.ContainsKey((uint)letter))
		{
			return this._charInfosByID[(uint)letter];
		}
		return null;
	}

	// Token: 0x06000115 RID: 277 RVA: 0x000078A8 File Offset: 0x00005AA8
	public override FLetterQuadLine[] GetQuadInfoForText(string text, FTextParams labelTextParams, TextDirection direction)
	{
		text = base.PrepareText(text, direction);
		int num = 0;
		int num2 = 0;
		char[] array = text.ToCharArray();
		FLetterQuadLine[] array2 = new FLetterQuadLine[20];
		int num3 = array.Length;
		int i;
		for (i = 0; i < num3; i++)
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
		for (i = 0; i < num + 1; i++)
		{
			array2[i] = array3[i];
		}
		num = 0;
		num2 = 0;
		float num4 = 0f;
		float num5 = 0f;
		FCharInfo fcharInfo = null;
		char c = '\0';
		float num6 = float.MaxValue;
		float num7 = float.MinValue;
		float num8 = float.MaxValue;
		float num9 = float.MinValue;
		float num10 = this._lineHeight + labelTextParams.scaledLineHeightOffset + base.textParams.scaledLineHeightOffset;
		i = 0;
		while (i < num3)
		{
			char c2 = array[i];
			if (c2 == '\u00a0')
			{
				c2 = ' ';
			}
			if (c2 == '\n')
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
				num5 -= num10 * base.LineHeightScale;
				array2[num].letterCount = num2;
				num2 = 0;
				num++;
				c = '\0';
				fcharInfo = null;
				i++;
			}
			else
			{
				FKerningInfo fkerningInfo = this._nullKerning;
				if (c != '\0')
				{
					for (int j = 0; j < this._kerningInfos.Length; j++)
					{
						FKerningInfo fkerningInfo2 = this._kerningInfos[j];
						if (fkerningInfo2.first == (int)c && fkerningInfo2.second == (int)c2)
						{
							fkerningInfo = fkerningInfo2;
						}
					}
				}
				if (this._charInfosByID.ContainsKey((uint)c2))
				{
					FCharInfo fcharInfo2 = this._charInfosByID[(uint)c2];
					float num11 = fkerningInfo.amount;
					bool flag = true;
					if (num2 == 0 || (fcharInfo2.usesDefaultLetterSpacing && fcharInfo != null && fcharInfo.usesDefaultLetterSpacing) || (fcharInfo.charID == 84 && fcharInfo2.charID == 299))
					{
						flag = false;
					}
					if (flag)
					{
						num11 += labelTextParams.scaledLetterSpacing + base.textParams.scaledLetterSpacing;
					}
					int num12 = ((direction == TextDirection.LEFT_TO_RIGHT) ? 1 : (-1));
					if (num2 == 0)
					{
						num4 = -fcharInfo2.offsetX;
					}
					else
					{
						num4 += num11 * (float)num12;
					}
					if (direction == TextDirection.RIGHT_TO_LEFT)
					{
						num4 -= ((num2 == 0) ? fcharInfo2.width : fcharInfo2.xadvance);
					}
					Cluster cluster = null;
					int num13 = 0;
					if (fcharInfo2.clusters != null)
					{
						int num14 = 1;
						while (i + num14 < num3 && FFont.isToneMark((int)array[i + num14]))
						{
							num14++;
						}
						if (num14 > 1)
						{
							for (int k = 0; k < fcharInfo2.clusters.Count; k++)
							{
								if (fcharInfo2.clusters[k].MatchesCluster(array, i, num14))
								{
									cluster = fcharInfo2.clusters[k];
									break;
								}
							}
							if (cluster == null)
							{
								global::Metro.Debug.LogWarning("Unable to find cluster for glyphs {0} in string {1} in font {2}.", new object[]
								{
									new string(array, i, num14),
									text,
									base.name
								});
							}
						}
					}
					FCharInfo fcharInfo3 = fcharInfo2;
					Vector2 vector = new Vector2(fcharInfo2.offsetX, fcharInfo2.offsetY);
					while (fcharInfo3 != null)
					{
						if (fcharInfo3.width > 0f && fcharInfo3.height > 0f)
						{
							FLetterQuad fletterQuad = default(FLetterQuad);
							fletterQuad.charInfo = fcharInfo3;
							Rect rect = new Rect(num4 + vector.x, num5 - vector.y - fcharInfo3.height, fcharInfo3.width, fcharInfo3.height);
							fletterQuad.rect = rect;
							array2[num].quads[num2] = fletterQuad;
							num6 = Math.Min(num6, rect.xMin);
							num7 = Math.Max(num7, rect.xMax);
							num8 = Math.Min(num8, num5 - num10);
							num9 = Math.Max(num9, num5);
							num2++;
						}
						i++;
						if (cluster == null)
						{
							fcharInfo3 = null;
						}
						else if (num13 < cluster.marks.Count)
						{
							fcharInfo3 = this._charInfosByID[cluster.marks[num13]];
							vector = cluster.markPositions[num13];
							vector.x += fcharInfo3.offsetX;
							vector.y += fcharInfo3.offsetY;
							num13++;
						}
						else
						{
							fcharInfo3 = null;
						}
					}
					if (direction == TextDirection.LEFT_TO_RIGHT)
					{
						if (cluster == null)
						{
							num4 += fcharInfo2.xadvance;
						}
						else
						{
							num4 += cluster.xAdvance;
						}
					}
					c = c2;
					fcharInfo = fcharInfo2;
				}
				else
				{
					global::Metro.Debug.LogWarning("Font {3} cannot find '{0}' ({1}) for string '{2}'", new object[]
					{
						c2,
						(int)c2,
						text,
						base.name
					});
					i++;
				}
			}
		}
		array2[num].letterCount = num2;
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
				int num15 = l;
				array4[num15].bounds.x = array4[num15].bounds.x + array2[l].bounds.width;
				for (int m = 0; m < array2[l].letterCount; m++)
				{
					FLetterQuad[] quads = array2[l].quads;
					int num16 = m;
					quads[num16].rect.x = quads[num16].rect.x + array2[l].bounds.width;
					array2[l].quads[m].CalculateVectors();
				}
			}
		}
		return array2;
	}

	// Token: 0x1700002A RID: 42
	// (get) Token: 0x06000116 RID: 278 RVA: 0x00007F19 File Offset: 0x00006119
	public float height
	{
		get
		{
			return this._charInfosByID[77U].height;
		}
	}

	// Token: 0x1700002B RID: 43
	// (get) Token: 0x06000117 RID: 279 RVA: 0x00007F2D File Offset: 0x0000612D
	public override float lineHeight
	{
		get
		{
			return this._lineHeight;
		}
	}

	// Token: 0x040000CC RID: 204
	private FCharInfo[] _charInfos;

	// Token: 0x040000CD RID: 205
	private Dictionary<uint, FCharInfo> _charInfosByID;

	// Token: 0x040000CE RID: 206
	private FKerningInfo[] _kerningInfos;

	// Token: 0x040000CF RID: 207
	private float _lineHeight;

	// Token: 0x040000D0 RID: 208
	private int _configWidth;

	// Token: 0x040000D1 RID: 209
	private float _configRatio;

	// Token: 0x040000D2 RID: 210
	private FKerningInfo _nullKerning = new FKerningInfo();
}
