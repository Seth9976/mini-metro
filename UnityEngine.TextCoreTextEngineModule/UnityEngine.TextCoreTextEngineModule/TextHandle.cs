using System;
using System.Text;

namespace UnityEngine.TextCore.Text
{
	// Token: 0x02000032 RID: 50
	internal class TextHandle
	{
		// Token: 0x0600015F RID: 351 RVA: 0x0001EF5A File Offset: 0x0001D15A
		public TextHandle()
		{
			this.textGenerationSettings = new TextGenerationSettings();
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000160 RID: 352 RVA: 0x0001EF70 File Offset: 0x0001D170
		internal TextInfo textInfo
		{
			get
			{
				bool flag = this.m_TextInfo == null;
				if (flag)
				{
					this.m_TextInfo = new TextInfo();
				}
				return this.m_TextInfo;
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000161 RID: 353 RVA: 0x0001EFA4 File Offset: 0x0001D1A4
		internal static TextInfo layoutTextInfo
		{
			get
			{
				bool flag = TextHandle.m_LayoutTextInfo == null;
				if (flag)
				{
					TextHandle.m_LayoutTextInfo = new TextInfo();
				}
				return TextHandle.m_LayoutTextInfo;
			}
		}

		// Token: 0x06000162 RID: 354 RVA: 0x0001EFD4 File Offset: 0x0001D1D4
		public bool IsDirty()
		{
			int hashCode = this.textGenerationSettings.GetHashCode();
			bool flag = this.m_PreviousGenerationSettingsHash == hashCode && !this.isDirty;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				this.m_PreviousGenerationSettingsHash = hashCode;
				this.isDirty = false;
				flag2 = true;
			}
			return flag2;
		}

		// Token: 0x06000163 RID: 355 RVA: 0x0001F020 File Offset: 0x0001D220
		public Vector2 GetCursorPositionFromStringIndexUsingCharacterHeight(int index, bool inverseYAxis = true)
		{
			bool flag = this.textGenerationSettings == null;
			Vector2 vector;
			if (flag)
			{
				vector = Vector2.zero;
			}
			else
			{
				Rect screenRect = this.textGenerationSettings.screenRect;
				Vector2 vector2 = screenRect.position;
				bool flag2 = this.textInfo.characterCount == 0;
				if (flag2)
				{
					vector = vector2;
				}
				else
				{
					int num = ((index >= this.textInfo.characterCount) ? (this.textInfo.characterCount - 1) : index);
					TextElementInfo textElementInfo = this.textInfo.textElementInfo[num];
					float descender = textElementInfo.descender;
					float num2 = ((index >= this.textInfo.characterCount) ? textElementInfo.xAdvance : textElementInfo.origin);
					vector2 += (inverseYAxis ? new Vector2(num2, screenRect.height - descender) : new Vector2(num2, descender));
					vector = vector2;
				}
			}
			return vector;
		}

		// Token: 0x06000164 RID: 356 RVA: 0x0001F100 File Offset: 0x0001D300
		public Vector2 GetCursorPositionFromStringIndexUsingLineHeight(int index, bool useXAdvance = false, bool inverseYAxis = true)
		{
			bool flag = this.textGenerationSettings == null;
			Vector2 vector;
			if (flag)
			{
				vector = Vector2.zero;
			}
			else
			{
				Rect screenRect = this.textGenerationSettings.screenRect;
				Vector2 vector2 = screenRect.position;
				bool flag2 = this.textInfo.characterCount == 0;
				if (flag2)
				{
					vector = vector2;
				}
				else
				{
					bool flag3 = index >= this.textInfo.characterCount;
					if (flag3)
					{
						index = this.textInfo.characterCount - 1;
					}
					TextElementInfo textElementInfo = this.textInfo.textElementInfo[index];
					LineInfo lineInfo = this.textInfo.lineInfo[textElementInfo.lineNumber];
					bool flag4 = index >= this.textInfo.characterCount - 1 || useXAdvance;
					if (flag4)
					{
						vector2 += (inverseYAxis ? new Vector2(textElementInfo.xAdvance, screenRect.height - lineInfo.descender) : new Vector2(textElementInfo.xAdvance, lineInfo.descender));
						vector = vector2;
					}
					else
					{
						vector2 += (inverseYAxis ? new Vector2(textElementInfo.origin, screenRect.height - lineInfo.descender) : new Vector2(textElementInfo.origin, lineInfo.descender));
						vector = vector2;
					}
				}
			}
			return vector;
		}

		// Token: 0x06000165 RID: 357 RVA: 0x0001F240 File Offset: 0x0001D440
		public int GetCursorIndexFromPosition(Vector2 position, bool inverseYAxis = true)
		{
			bool flag = this.textGenerationSettings == null;
			int num;
			if (flag)
			{
				num = 0;
			}
			else
			{
				if (inverseYAxis)
				{
					position.y = this.textGenerationSettings.screenRect.height - position.y;
				}
				int num2 = 0;
				bool flag2 = this.textInfo.lineCount > 1;
				if (flag2)
				{
					num2 = this.FindNearestLine(position);
				}
				int num3 = this.FindNearestCharacterOnLine(position, num2, false);
				TextElementInfo textElementInfo = this.textInfo.textElementInfo[num3];
				Vector3 bottomLeft = textElementInfo.bottomLeft;
				Vector3 topRight = textElementInfo.topRight;
				float num4 = (position.x - bottomLeft.x) / (topRight.x - bottomLeft.x);
				num = ((num4 < 0.5f || textElementInfo.character == '\n') ? num3 : (num3 + 1));
			}
			return num;
		}

		// Token: 0x06000166 RID: 358 RVA: 0x0001F314 File Offset: 0x0001D514
		public int LineDownCharacterPosition(int originalPos)
		{
			bool flag = originalPos >= this.textInfo.characterCount;
			int num;
			if (flag)
			{
				num = this.textInfo.characterCount - 1;
			}
			else
			{
				TextElementInfo textElementInfo = this.textInfo.textElementInfo[originalPos];
				int lineNumber = textElementInfo.lineNumber;
				bool flag2 = lineNumber + 1 >= this.textInfo.lineCount;
				if (flag2)
				{
					num = this.textInfo.characterCount - 1;
				}
				else
				{
					int lastCharacterIndex = this.textInfo.lineInfo[lineNumber + 1].lastCharacterIndex;
					int num2 = -1;
					float num3 = float.PositiveInfinity;
					float num4 = 0f;
					int i = this.textInfo.lineInfo[lineNumber + 1].firstCharacterIndex;
					while (i < lastCharacterIndex)
					{
						TextElementInfo textElementInfo2 = this.textInfo.textElementInfo[i];
						float num5 = textElementInfo.origin - textElementInfo2.origin;
						float num6 = num5 / (textElementInfo2.xAdvance - textElementInfo2.origin);
						bool flag3 = num6 >= 0f && num6 <= 1f;
						if (flag3)
						{
							bool flag4 = num6 < 0.5f;
							if (flag4)
							{
								return i;
							}
							return i + 1;
						}
						else
						{
							num5 = Mathf.Abs(num5);
							bool flag5 = num5 < num3;
							if (flag5)
							{
								num2 = i;
								num3 = num5;
								num4 = num6;
							}
							i++;
						}
					}
					bool flag6 = num2 == -1;
					if (flag6)
					{
						num = lastCharacterIndex;
					}
					else
					{
						bool flag7 = num4 < 0.5f;
						if (flag7)
						{
							num = num2;
						}
						else
						{
							num = num2 + 1;
						}
					}
				}
			}
			return num;
		}

		// Token: 0x06000167 RID: 359 RVA: 0x0001F4B4 File Offset: 0x0001D6B4
		public int LineUpCharacterPosition(int originalPos)
		{
			bool flag = originalPos >= this.textInfo.characterCount;
			if (flag)
			{
				originalPos--;
			}
			TextElementInfo textElementInfo = this.textInfo.textElementInfo[originalPos];
			int lineNumber = textElementInfo.lineNumber;
			bool flag2 = lineNumber - 1 < 0;
			int num;
			if (flag2)
			{
				num = 0;
			}
			else
			{
				int num2 = this.textInfo.lineInfo[lineNumber].firstCharacterIndex - 1;
				int num3 = -1;
				float num4 = float.PositiveInfinity;
				float num5 = 0f;
				int i = this.textInfo.lineInfo[lineNumber - 1].firstCharacterIndex;
				while (i < num2)
				{
					TextElementInfo textElementInfo2 = this.textInfo.textElementInfo[i];
					float num6 = textElementInfo.origin - textElementInfo2.origin;
					float num7 = num6 / (textElementInfo2.xAdvance - textElementInfo2.origin);
					bool flag3 = num7 >= 0f && num7 <= 1f;
					if (flag3)
					{
						bool flag4 = num7 < 0.5f;
						if (flag4)
						{
							return i;
						}
						return i + 1;
					}
					else
					{
						num6 = Mathf.Abs(num6);
						bool flag5 = num6 < num4;
						if (flag5)
						{
							num3 = i;
							num4 = num6;
							num5 = num7;
						}
						i++;
					}
				}
				bool flag6 = num3 == -1;
				if (flag6)
				{
					num = num2;
				}
				else
				{
					bool flag7 = num5 < 0.5f;
					if (flag7)
					{
						num = num3;
					}
					else
					{
						num = num3 + 1;
					}
				}
			}
			return num;
		}

		// Token: 0x06000168 RID: 360 RVA: 0x0001F62C File Offset: 0x0001D82C
		public int FindNearestLine(Vector2 position)
		{
			float num = float.PositiveInfinity;
			int num2 = -1;
			for (int i = 0; i < this.textInfo.lineCount; i++)
			{
				LineInfo lineInfo = this.textInfo.lineInfo[i];
				float ascender = lineInfo.ascender;
				float descender = lineInfo.descender;
				bool flag = ascender > position.y && descender < position.y;
				if (flag)
				{
					return i;
				}
				float num3 = Mathf.Abs(ascender - position.y);
				float num4 = Mathf.Abs(descender - position.y);
				float num5 = Mathf.Min(num3, num4);
				bool flag2 = num5 < num;
				if (flag2)
				{
					num = num5;
					num2 = i;
				}
			}
			return num2;
		}

		// Token: 0x06000169 RID: 361 RVA: 0x0001F6F0 File Offset: 0x0001D8F0
		public int FindNearestCharacterOnLine(Vector2 position, int line, bool visibleOnly)
		{
			int firstCharacterIndex = this.textInfo.lineInfo[line].firstCharacterIndex;
			int lastCharacterIndex = this.textInfo.lineInfo[line].lastCharacterIndex;
			float num = float.PositiveInfinity;
			int num2 = lastCharacterIndex;
			for (int i = firstCharacterIndex; i <= lastCharacterIndex; i++)
			{
				TextElementInfo textElementInfo = this.textInfo.textElementInfo[i];
				bool flag = visibleOnly && !textElementInfo.isVisible;
				if (!flag)
				{
					bool flag2 = textElementInfo.character == '\r' || textElementInfo.character == '\n';
					if (!flag2)
					{
						Vector3 bottomLeft = textElementInfo.bottomLeft;
						Vector3 vector = new Vector3(textElementInfo.bottomLeft.x, textElementInfo.topRight.y, 0f);
						Vector3 topRight = textElementInfo.topRight;
						Vector3 vector2 = new Vector3(textElementInfo.topRight.x, textElementInfo.bottomLeft.y, 0f);
						bool flag3 = TextHandle.PointIntersectRectangle(position, bottomLeft, vector, topRight, vector2);
						if (flag3)
						{
							num2 = i;
							break;
						}
						float num3 = TextHandle.DistanceToLine(bottomLeft, vector, position);
						float num4 = TextHandle.DistanceToLine(vector, topRight, position);
						float num5 = TextHandle.DistanceToLine(topRight, vector2, position);
						float num6 = TextHandle.DistanceToLine(vector2, bottomLeft, position);
						float num7 = ((num3 < num4) ? num3 : num4);
						num7 = ((num7 < num5) ? num7 : num5);
						num7 = ((num7 < num6) ? num7 : num6);
						bool flag4 = num > num7;
						if (flag4)
						{
							num = num7;
							num2 = i;
						}
					}
				}
			}
			return num2;
		}

		// Token: 0x0600016A RID: 362 RVA: 0x0001F8AC File Offset: 0x0001DAAC
		public int FindIntersectingLink(Vector3 position, bool inverseYAxis = true)
		{
			if (inverseYAxis)
			{
				position.y = this.textGenerationSettings.screenRect.height - position.y;
			}
			for (int i = 0; i < this.textInfo.linkCount; i++)
			{
				LinkInfo linkInfo = this.textInfo.linkInfo[i];
				bool flag = false;
				Vector3 zero = Vector3.zero;
				Vector3 zero2 = Vector3.zero;
				Vector3 zero3 = Vector3.zero;
				Vector3 zero4 = Vector3.zero;
				for (int j = 0; j < linkInfo.linkTextLength; j++)
				{
					int num = linkInfo.linkTextfirstCharacterIndex + j;
					TextElementInfo textElementInfo = this.textInfo.textElementInfo[num];
					int lineNumber = textElementInfo.lineNumber;
					bool flag2 = !flag;
					if (flag2)
					{
						flag = true;
						zero = new Vector3(textElementInfo.bottomLeft.x, textElementInfo.descender, 0f);
						zero2 = new Vector3(textElementInfo.bottomLeft.x, textElementInfo.ascender, 0f);
						bool flag3 = linkInfo.linkTextLength == 1;
						if (flag3)
						{
							flag = false;
							zero3 = new Vector3(textElementInfo.topRight.x, textElementInfo.descender, 0f);
							zero4 = new Vector3(textElementInfo.topRight.x, textElementInfo.ascender, 0f);
							bool flag4 = TextHandle.PointIntersectRectangle(position, zero, zero2, zero4, zero3);
							if (flag4)
							{
								return i;
							}
						}
					}
					bool flag5 = flag && j == linkInfo.linkTextLength - 1;
					if (flag5)
					{
						flag = false;
						zero3 = new Vector3(textElementInfo.topRight.x, textElementInfo.descender, 0f);
						zero4 = new Vector3(textElementInfo.topRight.x, textElementInfo.ascender, 0f);
						bool flag6 = TextHandle.PointIntersectRectangle(position, zero, zero2, zero4, zero3);
						if (flag6)
						{
							return i;
						}
					}
					else
					{
						bool flag7 = flag && lineNumber != this.textInfo.textElementInfo[num + 1].lineNumber;
						if (flag7)
						{
							flag = false;
							zero3 = new Vector3(textElementInfo.topRight.x, textElementInfo.descender, 0f);
							zero4 = new Vector3(textElementInfo.topRight.x, textElementInfo.ascender, 0f);
							bool flag8 = TextHandle.PointIntersectRectangle(position, zero, zero2, zero4, zero3);
							if (flag8)
							{
								return i;
							}
						}
					}
				}
			}
			return -1;
		}

		// Token: 0x0600016B RID: 363 RVA: 0x0001FB44 File Offset: 0x0001DD44
		private static bool PointIntersectRectangle(Vector3 m, Vector3 a, Vector3 b, Vector3 c, Vector3 d)
		{
			Vector3 vector = b - a;
			Vector3 vector2 = m - a;
			Vector3 vector3 = c - b;
			Vector3 vector4 = m - b;
			float num = Vector3.Dot(vector, vector2);
			float num2 = Vector3.Dot(vector3, vector4);
			return 0f <= num && num <= Vector3.Dot(vector, vector) && 0f <= num2 && num2 <= Vector3.Dot(vector3, vector3);
		}

		// Token: 0x0600016C RID: 364 RVA: 0x0001FBB8 File Offset: 0x0001DDB8
		private static float DistanceToLine(Vector3 a, Vector3 b, Vector3 point)
		{
			Vector3 vector = b - a;
			Vector3 vector2 = a - point;
			float num = Vector3.Dot(vector, vector2);
			bool flag = num > 0f;
			float num2;
			if (flag)
			{
				num2 = Vector3.Dot(vector2, vector2);
			}
			else
			{
				Vector3 vector3 = point - b;
				bool flag2 = Vector3.Dot(vector, vector3) > 0f;
				if (flag2)
				{
					num2 = Vector3.Dot(vector3, vector3);
				}
				else
				{
					Vector3 vector4 = vector2 - vector * (num / Vector3.Dot(vector, vector));
					num2 = Vector3.Dot(vector4, vector4);
				}
			}
			return num2;
		}

		// Token: 0x0600016D RID: 365 RVA: 0x0001FC44 File Offset: 0x0001DE44
		public int GetLineNumber(int index)
		{
			bool flag = index <= 0;
			if (flag)
			{
				index = 0;
			}
			else
			{
				bool flag2 = index >= this.textInfo.characterCount;
				if (flag2)
				{
					index = Mathf.Max(0, this.textInfo.characterCount - 1);
				}
			}
			return this.textInfo.textElementInfo[index].lineNumber;
		}

		// Token: 0x0600016E RID: 366 RVA: 0x0001FCA8 File Offset: 0x0001DEA8
		public float GetLineHeight(int lineNumber)
		{
			bool flag = lineNumber <= 0;
			if (flag)
			{
				lineNumber = 0;
			}
			else
			{
				bool flag2 = lineNumber >= this.textInfo.lineCount;
				if (flag2)
				{
					lineNumber = Mathf.Max(0, this.textInfo.lineCount - 1);
				}
			}
			return this.textInfo.lineInfo[lineNumber].lineHeight;
		}

		// Token: 0x0600016F RID: 367 RVA: 0x0001FD0C File Offset: 0x0001DF0C
		public float GetLineHeightFromCharacterIndex(int index)
		{
			bool flag = index <= 0;
			if (flag)
			{
				index = 0;
			}
			else
			{
				bool flag2 = index >= this.textInfo.characterCount;
				if (flag2)
				{
					index = Mathf.Max(0, this.textInfo.characterCount - 1);
				}
			}
			return this.GetLineHeight(this.textInfo.textElementInfo[index].lineNumber);
		}

		// Token: 0x06000170 RID: 368 RVA: 0x0001FD74 File Offset: 0x0001DF74
		public float GetCharacterHeightFromIndex(int index)
		{
			bool flag = index <= 0;
			if (flag)
			{
				index = 0;
			}
			else
			{
				bool flag2 = index >= this.textInfo.characterCount;
				if (flag2)
				{
					index = Mathf.Max(0, this.textInfo.characterCount - 1);
				}
			}
			TextElementInfo textElementInfo = this.textInfo.textElementInfo[index];
			return textElementInfo.ascender - textElementInfo.descender;
		}

		// Token: 0x06000171 RID: 369 RVA: 0x0001FDE0 File Offset: 0x0001DFE0
		public bool IsElided()
		{
			bool flag = this.textInfo == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = this.textInfo.characterCount == 0;
				flag2 = flag3 || TextGenerator.isTextTruncated;
			}
			return flag2;
		}

		// Token: 0x06000172 RID: 370 RVA: 0x0001FE20 File Offset: 0x0001E020
		public string Substring(int startIndex, int length)
		{
			bool flag = startIndex < 0 || startIndex + length > this.textInfo.characterCount;
			if (flag)
			{
				throw new ArgumentOutOfRangeException();
			}
			StringBuilder stringBuilder = new StringBuilder(length);
			for (int i = startIndex; i < startIndex + length; i++)
			{
				stringBuilder.Append(this.textInfo.textElementInfo[i].character);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000173 RID: 371 RVA: 0x0001FE94 File Offset: 0x0001E094
		public int IndexOf(char value, int startIndex)
		{
			bool flag = startIndex < 0 || startIndex >= this.textInfo.characterCount;
			if (flag)
			{
				throw new ArgumentOutOfRangeException();
			}
			for (int i = startIndex; i < this.textInfo.characterCount; i++)
			{
				bool flag2 = this.textInfo.textElementInfo[i].character == value;
				if (flag2)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06000174 RID: 372 RVA: 0x0001FF08 File Offset: 0x0001E108
		public int LastIndexOf(char value, int startIndex)
		{
			bool flag = startIndex < 0 || startIndex >= this.textInfo.characterCount;
			if (flag)
			{
				throw new ArgumentOutOfRangeException();
			}
			for (int i = startIndex; i >= 0; i--)
			{
				bool flag2 = this.textInfo.textElementInfo[i].character == value;
				if (flag2)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06000175 RID: 373 RVA: 0x0001FF78 File Offset: 0x0001E178
		protected float ComputeTextWidth(TextGenerationSettings tgs)
		{
			this.UpdatePreferredValues(tgs);
			return this.m_PreferredSize.x;
		}

		// Token: 0x06000176 RID: 374 RVA: 0x0001FFA0 File Offset: 0x0001E1A0
		protected float ComputeTextHeight(TextGenerationSettings tgs)
		{
			this.UpdatePreferredValues(tgs);
			return this.m_PreferredSize.y;
		}

		// Token: 0x06000177 RID: 375 RVA: 0x0001FFC5 File Offset: 0x0001E1C5
		protected void UpdatePreferredValues(TextGenerationSettings tgs)
		{
			this.m_PreferredSize = TextGenerator.GetPreferredValues(tgs, TextHandle.layoutTextInfo);
		}

		// Token: 0x06000178 RID: 376 RVA: 0x0001FFDC File Offset: 0x0001E1DC
		protected TextInfo Update(TextGenerationSettings tgs)
		{
			bool flag = !this.IsDirty();
			TextInfo textInfo;
			if (flag)
			{
				textInfo = this.textInfo;
			}
			else
			{
				this.textInfo.isDirty = true;
				TextGenerator.GenerateText(tgs, this.textInfo);
				this.textGenerationSettings = tgs;
				textInfo = this.textInfo;
			}
			return textInfo;
		}

		// Token: 0x04000257 RID: 599
		private Vector2 m_PreferredSize;

		// Token: 0x04000258 RID: 600
		private TextInfo m_TextInfo;

		// Token: 0x04000259 RID: 601
		private static TextInfo m_LayoutTextInfo;

		// Token: 0x0400025A RID: 602
		private int m_PreviousGenerationSettingsHash;

		// Token: 0x0400025B RID: 603
		protected TextGenerationSettings textGenerationSettings;

		// Token: 0x0400025C RID: 604
		protected static TextGenerationSettings s_LayoutSettings = new TextGenerationSettings();

		// Token: 0x0400025D RID: 605
		private bool isDirty;
	}
}
