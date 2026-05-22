using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;

namespace System.Text.RegularExpressions
{
	// Token: 0x0200018F RID: 399
	internal sealed class RegexParser
	{
		// Token: 0x06000913 RID: 2323 RVA: 0x0002C5CC File Offset: 0x0002A7CC
		public static RegexTree Parse(string re, RegexOptions op)
		{
			RegexParser regexParser = new RegexParser(((op & RegexOptions.CultureInvariant) != RegexOptions.None) ? CultureInfo.InvariantCulture : CultureInfo.CurrentCulture);
			regexParser._options = op;
			regexParser.SetPattern(re);
			regexParser.CountCaptures();
			regexParser.Reset(op);
			RegexNode regexNode = regexParser.ScanRegex();
			string[] array;
			if (regexParser._capnamelist == null)
			{
				array = null;
			}
			else
			{
				array = regexParser._capnamelist.ToArray();
			}
			return new RegexTree(regexNode, regexParser._caps, regexParser._capnumlist, regexParser._captop, regexParser._capnames, array, op);
		}

		// Token: 0x06000914 RID: 2324 RVA: 0x0002C64C File Offset: 0x0002A84C
		public static RegexReplacement ParseReplacement(string rep, Hashtable caps, int capsize, Hashtable capnames, RegexOptions op)
		{
			RegexParser regexParser = new RegexParser(((op & RegexOptions.CultureInvariant) != RegexOptions.None) ? CultureInfo.InvariantCulture : CultureInfo.CurrentCulture);
			regexParser._options = op;
			regexParser.NoteCaptures(caps, capsize, capnames);
			regexParser.SetPattern(rep);
			RegexNode regexNode = regexParser.ScanReplacement();
			return new RegexReplacement(rep, regexNode, caps);
		}

		// Token: 0x06000915 RID: 2325 RVA: 0x0002C69C File Offset: 0x0002A89C
		public static string Escape(string input)
		{
			for (int i = 0; i < input.Length; i++)
			{
				if (RegexParser.IsMetachar(input[i]))
				{
					StringBuilder stringBuilder = StringBuilderCache.Acquire(16);
					char c = input[i];
					stringBuilder.Append(input, 0, i);
					do
					{
						stringBuilder.Append('\\');
						switch (c)
						{
						case '\t':
							c = 't';
							break;
						case '\n':
							c = 'n';
							break;
						case '\f':
							c = 'f';
							break;
						case '\r':
							c = 'r';
							break;
						}
						stringBuilder.Append(c);
						i++;
						int num = i;
						while (i < input.Length)
						{
							c = input[i];
							if (RegexParser.IsMetachar(c))
							{
								break;
							}
							i++;
						}
						stringBuilder.Append(input, num, i - num);
					}
					while (i < input.Length);
					return StringBuilderCache.GetStringAndRelease(stringBuilder);
				}
			}
			return input;
		}

		// Token: 0x06000916 RID: 2326 RVA: 0x0002C76F File Offset: 0x0002A96F
		private RegexParser(CultureInfo culture)
		{
			this._culture = culture;
			this._optionsStack = new List<RegexOptions>();
			this._caps = new Hashtable();
		}

		// Token: 0x06000917 RID: 2327 RVA: 0x0002C794 File Offset: 0x0002A994
		private void SetPattern(string Re)
		{
			if (Re == null)
			{
				Re = string.Empty;
			}
			this._pattern = Re;
			this._currentPos = 0;
		}

		// Token: 0x06000918 RID: 2328 RVA: 0x0002C7B0 File Offset: 0x0002A9B0
		private void Reset(RegexOptions topopts)
		{
			this._currentPos = 0;
			this._autocap = 1;
			this._ignoreNextParen = false;
			if (this._optionsStack.Count > 0)
			{
				this._optionsStack.RemoveRange(0, this._optionsStack.Count - 1);
			}
			this._options = topopts;
			this._stack = null;
		}

		// Token: 0x06000919 RID: 2329 RVA: 0x0002C808 File Offset: 0x0002AA08
		private RegexNode ScanRegex()
		{
			bool flag = false;
			this.StartGroup(new RegexNode(28, this._options, 0, -1));
			while (this.CharsRight() > 0)
			{
				bool flag2 = flag;
				flag = false;
				this.ScanBlank();
				int num = this.Textpos();
				char c;
				if (this.UseOptionX())
				{
					while (this.CharsRight() > 0)
					{
						if (RegexParser.IsStopperX(c = this.RightChar()))
						{
							if (c != '{')
							{
								break;
							}
							if (this.IsTrueQuantifier())
							{
								break;
							}
						}
						this.MoveRight();
					}
				}
				else
				{
					while (this.CharsRight() > 0 && (!RegexParser.IsSpecial(c = this.RightChar()) || (c == '{' && !this.IsTrueQuantifier())))
					{
						this.MoveRight();
					}
				}
				int num2 = this.Textpos();
				this.ScanBlank();
				if (this.CharsRight() == 0)
				{
					c = '!';
				}
				else if (RegexParser.IsSpecial(c = this.RightChar()))
				{
					flag = RegexParser.IsQuantifier(c);
					this.MoveRight();
				}
				else
				{
					c = ' ';
				}
				if (num < num2)
				{
					int num3 = num2 - num - (flag ? 1 : 0);
					flag2 = false;
					if (num3 > 0)
					{
						this.AddConcatenate(num, num3, false);
					}
					if (flag)
					{
						this.AddUnitOne(this.CharAt(num2 - 1));
					}
				}
				if (c <= '?')
				{
					switch (c)
					{
					case ' ':
						continue;
					case '!':
						goto IL_0414;
					case '"':
					case '#':
					case '%':
					case '&':
					case '\'':
					case ',':
					case '-':
						goto IL_02A3;
					case '$':
						this.AddUnitType(this.UseOptionM() ? 15 : 20);
						break;
					case '(':
					{
						this.PushOptions();
						RegexNode regexNode;
						if ((regexNode = this.ScanGroupOpen()) == null)
						{
							this.PopKeepOptions();
							continue;
						}
						this.PushGroup();
						this.StartGroup(regexNode);
						continue;
					}
					case ')':
						if (this.EmptyStack())
						{
							throw this.MakeException("Too many )'s.");
						}
						this.AddGroup();
						this.PopGroup();
						this.PopOptions();
						if (this.Unit() == null)
						{
							continue;
						}
						break;
					case '*':
					case '+':
						goto IL_0271;
					case '.':
						if (this.UseOptionS())
						{
							this.AddUnitSet("\0\u0001\0\0");
						}
						else
						{
							this.AddUnitNotone('\n');
						}
						break;
					default:
						if (c != '?')
						{
							goto IL_02A3;
						}
						goto IL_0271;
					}
				}
				else
				{
					switch (c)
					{
					case '[':
						this.AddUnitSet(this.ScanCharClass(this.UseOptionI(), false).ToStringClass());
						break;
					case '\\':
						this.AddUnitNode(this.ScanBackslash(false));
						break;
					case ']':
						goto IL_02A3;
					case '^':
						this.AddUnitType(this.UseOptionM() ? 14 : 18);
						break;
					default:
						if (c == '{')
						{
							goto IL_0271;
						}
						if (c != '|')
						{
							goto IL_02A3;
						}
						this.AddAlternate();
						continue;
					}
				}
				IL_02AF:
				this.ScanBlank();
				if (this.CharsRight() == 0 || !(flag = this.IsTrueQuantifier()))
				{
					this.AddConcatenate();
					continue;
				}
				c = this.RightCharMoveRight();
				while (this.Unit() != null)
				{
					int num4;
					int num5;
					if (c <= '+')
					{
						if (c != '*')
						{
							if (c != '+')
							{
								goto IL_03AD;
							}
							num4 = 1;
							num5 = int.MaxValue;
						}
						else
						{
							num4 = 0;
							num5 = int.MaxValue;
						}
					}
					else if (c != '?')
					{
						if (c != '{')
						{
							goto IL_03AD;
						}
						num = this.Textpos();
						num4 = (num5 = this.ScanDecimal());
						if (num < this.Textpos() && this.CharsRight() > 0 && this.RightChar() == ',')
						{
							this.MoveRight();
							if (this.CharsRight() == 0 || this.RightChar() == '}')
							{
								num5 = int.MaxValue;
							}
							else
							{
								num5 = this.ScanDecimal();
							}
						}
						if (num == this.Textpos() || this.CharsRight() == 0 || this.RightCharMoveRight() != '}')
						{
							this.AddConcatenate();
							this.Textto(num - 1);
							break;
						}
					}
					else
					{
						num4 = 0;
						num5 = 1;
					}
					this.ScanBlank();
					bool flag3;
					if (this.CharsRight() == 0 || this.RightChar() != '?')
					{
						flag3 = false;
					}
					else
					{
						this.MoveRight();
						flag3 = true;
					}
					if (num4 > num5)
					{
						throw this.MakeException("Illegal {x,y} with x > y.");
					}
					this.AddConcatenate(flag3, num4, num5);
					continue;
					IL_03AD:
					throw this.MakeException("Internal error in ScanRegex.");
				}
				continue;
				IL_0271:
				if (this.Unit() == null)
				{
					throw this.MakeException(flag2 ? SR.Format("Nested quantifier {0}.", c.ToString()) : "Quantifier {x,y} following nothing.");
				}
				this.MoveLeft();
				goto IL_02AF;
				IL_02A3:
				throw this.MakeException("Internal error in ScanRegex.");
			}
			IL_0414:
			if (!this.EmptyStack())
			{
				throw this.MakeException("Not enough )'s.");
			}
			this.AddGroup();
			return this.Unit();
		}

		// Token: 0x0600091A RID: 2330 RVA: 0x0002CC4C File Offset: 0x0002AE4C
		private RegexNode ScanReplacement()
		{
			this._concatenation = new RegexNode(25, this._options);
			for (;;)
			{
				int num = this.CharsRight();
				if (num == 0)
				{
					break;
				}
				int num2 = this.Textpos();
				while (num > 0 && this.RightChar() != '$')
				{
					this.MoveRight();
					num--;
				}
				this.AddConcatenate(num2, this.Textpos() - num2, true);
				if (num > 0)
				{
					if (this.RightCharMoveRight() == '$')
					{
						this.AddUnitNode(this.ScanDollar());
					}
					this.AddConcatenate();
				}
			}
			return this._concatenation;
		}

		// Token: 0x0600091B RID: 2331 RVA: 0x0002CCD0 File Offset: 0x0002AED0
		private RegexCharClass ScanCharClass(bool caseInsensitive, bool scanOnly)
		{
			char c = '\0';
			bool flag = false;
			bool flag2 = true;
			bool flag3 = false;
			RegexCharClass regexCharClass = (scanOnly ? null : new RegexCharClass());
			if (this.CharsRight() > 0 && this.RightChar() == '^')
			{
				this.MoveRight();
				if (!scanOnly)
				{
					regexCharClass.Negate = true;
				}
			}
			while (this.CharsRight() > 0)
			{
				bool flag4 = false;
				char c2 = this.RightCharMoveRight();
				if (c2 == ']')
				{
					if (!flag2)
					{
						flag3 = true;
						break;
					}
					goto IL_0261;
				}
				else
				{
					if (c2 == '\\' && this.CharsRight() > 0)
					{
						char c3;
						c2 = (c3 = this.RightCharMoveRight());
						if (c3 <= 'S')
						{
							if (c3 <= 'D')
							{
								if (c3 != '-')
								{
									if (c3 != 'D')
									{
										goto IL_01FA;
									}
								}
								else
								{
									if (!scanOnly)
									{
										regexCharClass.AddRange(c2, c2);
										goto IL_0371;
									}
									goto IL_0371;
								}
							}
							else
							{
								if (c3 == 'P')
								{
									goto IL_019B;
								}
								if (c3 != 'S')
								{
									goto IL_01FA;
								}
								goto IL_012B;
							}
						}
						else
						{
							if (c3 <= 'd')
							{
								if (c3 != 'W')
								{
									if (c3 != 'd')
									{
										goto IL_01FA;
									}
									goto IL_00ED;
								}
							}
							else
							{
								if (c3 == 'p')
								{
									goto IL_019B;
								}
								if (c3 == 's')
								{
									goto IL_012B;
								}
								if (c3 != 'w')
								{
									goto IL_01FA;
								}
							}
							if (scanOnly)
							{
								goto IL_0371;
							}
							if (flag)
							{
								throw this.MakeException(SR.Format("Cannot include class \\{0} in character range.", c2.ToString()));
							}
							regexCharClass.AddWord(this.UseOptionE(), c2 == 'W');
							goto IL_0371;
						}
						IL_00ED:
						if (scanOnly)
						{
							goto IL_0371;
						}
						if (flag)
						{
							throw this.MakeException(SR.Format("Cannot include class \\{0} in character range.", c2.ToString()));
						}
						regexCharClass.AddDigit(this.UseOptionE(), c2 == 'D', this._pattern);
						goto IL_0371;
						IL_012B:
						if (scanOnly)
						{
							goto IL_0371;
						}
						if (flag)
						{
							throw this.MakeException(SR.Format("Cannot include class \\{0} in character range.", c2.ToString()));
						}
						regexCharClass.AddSpace(this.UseOptionE(), c2 == 'S');
						goto IL_0371;
						IL_019B:
						if (scanOnly)
						{
							this.ParseProperty();
							goto IL_0371;
						}
						if (flag)
						{
							throw this.MakeException(SR.Format("Cannot include class \\{0} in character range.", c2.ToString()));
						}
						regexCharClass.AddCategoryFromName(this.ParseProperty(), c2 != 'p', caseInsensitive, this._pattern);
						goto IL_0371;
						IL_01FA:
						this.MoveLeft();
						c2 = this.ScanCharEscape();
						flag4 = true;
						goto IL_0261;
					}
					if (c2 != '[' || this.CharsRight() <= 0 || this.RightChar() != ':' || flag)
					{
						goto IL_0261;
					}
					int num = this.Textpos();
					this.MoveRight();
					this.ScanCapname();
					if (this.CharsRight() < 2 || this.RightCharMoveRight() != ':' || this.RightCharMoveRight() != ']')
					{
						this.Textto(num);
						goto IL_0261;
					}
					goto IL_0261;
				}
				IL_0371:
				flag2 = false;
				continue;
				IL_0261:
				if (flag)
				{
					flag = false;
					if (scanOnly)
					{
						goto IL_0371;
					}
					if (c2 == '[' && !flag4 && !flag2)
					{
						regexCharClass.AddChar(c);
						regexCharClass.AddSubtraction(this.ScanCharClass(caseInsensitive, scanOnly));
						if (this.CharsRight() > 0 && this.RightChar() != ']')
						{
							throw this.MakeException("A subtraction must be the last element in a character class.");
						}
						goto IL_0371;
					}
					else
					{
						if (c > c2)
						{
							throw this.MakeException("[x-y] range in reverse order.");
						}
						regexCharClass.AddRange(c, c2);
						goto IL_0371;
					}
				}
				else
				{
					if (this.CharsRight() >= 2 && this.RightChar() == '-' && this.RightChar(1) != ']')
					{
						c = c2;
						flag = true;
						this.MoveRight();
						goto IL_0371;
					}
					if (this.CharsRight() >= 1 && c2 == '-' && !flag4 && this.RightChar() == '[' && !flag2)
					{
						if (scanOnly)
						{
							this.MoveRight(1);
							this.ScanCharClass(caseInsensitive, scanOnly);
							goto IL_0371;
						}
						this.MoveRight(1);
						regexCharClass.AddSubtraction(this.ScanCharClass(caseInsensitive, scanOnly));
						if (this.CharsRight() > 0 && this.RightChar() != ']')
						{
							throw this.MakeException("A subtraction must be the last element in a character class.");
						}
						goto IL_0371;
					}
					else
					{
						if (!scanOnly)
						{
							regexCharClass.AddRange(c2, c2);
							goto IL_0371;
						}
						goto IL_0371;
					}
				}
			}
			if (!flag3)
			{
				throw this.MakeException("Unterminated [] set.");
			}
			if (!scanOnly && caseInsensitive)
			{
				regexCharClass.AddLowercase(this._culture);
			}
			return regexCharClass;
		}

		// Token: 0x0600091C RID: 2332 RVA: 0x0002D084 File Offset: 0x0002B284
		private RegexNode ScanGroupOpen()
		{
			char c = '>';
			if (this.CharsRight() != 0 && this.RightChar() == '?' && (this.RightChar() != '?' || this.CharsRight() <= 1 || this.RightChar(1) != ')'))
			{
				this.MoveRight();
				if (this.CharsRight() != 0)
				{
					char c2 = this.RightCharMoveRight();
					int num;
					char c3;
					if (c2 <= '\'')
					{
						if (c2 == '!')
						{
							this._options &= ~RegexOptions.RightToLeft;
							num = 31;
							goto IL_04FA;
						}
						if (c2 != '\'')
						{
							goto IL_04C1;
						}
						c = '\'';
					}
					else if (c2 != '(')
					{
						switch (c2)
						{
						case ':':
							num = 29;
							goto IL_04FA;
						case ';':
							goto IL_04C1;
						case '<':
							break;
						case '=':
							this._options &= ~RegexOptions.RightToLeft;
							num = 30;
							goto IL_04FA;
						case '>':
							num = 32;
							goto IL_04FA;
						default:
							goto IL_04C1;
						}
					}
					else
					{
						int num2 = this.Textpos();
						if (this.CharsRight() > 0)
						{
							c3 = this.RightChar();
							if (c3 >= '0' && c3 <= '9')
							{
								int num3 = this.ScanDecimal();
								if (this.CharsRight() <= 0 || this.RightCharMoveRight() != ')')
								{
									throw this.MakeException(SR.Format("(?({0}) ) malformed.", num3.ToString(CultureInfo.CurrentCulture)));
								}
								if (this.IsCaptureSlot(num3))
								{
									return new RegexNode(33, this._options, num3);
								}
								throw this.MakeException(SR.Format("(?({0}) ) reference to undefined group.", num3.ToString(CultureInfo.CurrentCulture)));
							}
							else if (RegexCharClass.IsWordChar(c3))
							{
								string text = this.ScanCapname();
								if (this.IsCaptureName(text) && this.CharsRight() > 0 && this.RightCharMoveRight() == ')')
								{
									return new RegexNode(33, this._options, this.CaptureSlotFromName(text));
								}
							}
						}
						num = 34;
						this.Textto(num2 - 1);
						this._ignoreNextParen = true;
						int num4 = this.CharsRight();
						if (num4 < 3 || this.RightChar(1) != '?')
						{
							goto IL_04FA;
						}
						char c4 = this.RightChar(2);
						if (c4 == '#')
						{
							throw this.MakeException("Alternation conditions cannot be comments.");
						}
						if (c4 == '\'')
						{
							throw this.MakeException("Alternation conditions do not capture and cannot be named.");
						}
						if (num4 >= 4 && c4 == '<' && this.RightChar(3) != '!' && this.RightChar(3) != '=')
						{
							throw this.MakeException("Alternation conditions do not capture and cannot be named.");
						}
						goto IL_04FA;
					}
					if (this.CharsRight() == 0)
					{
						goto IL_0507;
					}
					char c5;
					c3 = (c5 = this.RightCharMoveRight());
					if (c5 != '!')
					{
						if (c5 == '=')
						{
							if (c != '\'')
							{
								this._options |= RegexOptions.RightToLeft;
								num = 30;
								goto IL_04FA;
							}
							goto IL_0507;
						}
						else
						{
							this.MoveLeft();
							int num5 = -1;
							int num6 = -1;
							bool flag = false;
							if (c3 >= '0' && c3 <= '9')
							{
								num5 = this.ScanDecimal();
								if (!this.IsCaptureSlot(num5))
								{
									num5 = -1;
								}
								if (this.CharsRight() > 0 && this.RightChar() != c && this.RightChar() != '-')
								{
									throw this.MakeException("Invalid group name: Group names must begin with a word character.");
								}
								if (num5 == 0)
								{
									throw this.MakeException("Capture number cannot be zero.");
								}
							}
							else if (RegexCharClass.IsWordChar(c3))
							{
								string text2 = this.ScanCapname();
								if (this.IsCaptureName(text2))
								{
									num5 = this.CaptureSlotFromName(text2);
								}
								if (this.CharsRight() > 0 && this.RightChar() != c && this.RightChar() != '-')
								{
									throw this.MakeException("Invalid group name: Group names must begin with a word character.");
								}
							}
							else
							{
								if (c3 != '-')
								{
									throw this.MakeException("Invalid group name: Group names must begin with a word character.");
								}
								flag = true;
							}
							if ((num5 != -1 || flag) && this.CharsRight() > 1 && this.RightChar() == '-')
							{
								this.MoveRight();
								c3 = this.RightChar();
								if (c3 >= '0' && c3 <= '9')
								{
									num6 = this.ScanDecimal();
									if (!this.IsCaptureSlot(num6))
									{
										throw this.MakeException(SR.Format("Reference to undefined group number {0}.", num6));
									}
									if (this.CharsRight() > 0 && this.RightChar() != c)
									{
										throw this.MakeException("Invalid group name: Group names must begin with a word character.");
									}
								}
								else
								{
									if (!RegexCharClass.IsWordChar(c3))
									{
										throw this.MakeException("Invalid group name: Group names must begin with a word character.");
									}
									string text3 = this.ScanCapname();
									if (!this.IsCaptureName(text3))
									{
										throw this.MakeException(SR.Format("Reference to undefined group name {0}.", text3));
									}
									num6 = this.CaptureSlotFromName(text3);
									if (this.CharsRight() > 0 && this.RightChar() != c)
									{
										throw this.MakeException("Invalid group name: Group names must begin with a word character.");
									}
								}
							}
							if ((num5 != -1 || num6 != -1) && this.CharsRight() > 0 && this.RightCharMoveRight() == c)
							{
								return new RegexNode(28, this._options, num5, num6);
							}
							goto IL_0507;
						}
					}
					else
					{
						if (c != '\'')
						{
							this._options |= RegexOptions.RightToLeft;
							num = 31;
							goto IL_04FA;
						}
						goto IL_0507;
					}
					IL_04C1:
					this.MoveLeft();
					num = 29;
					if (this._group.NType != 34)
					{
						this.ScanOptions();
					}
					if (this.CharsRight() == 0)
					{
						goto IL_0507;
					}
					if ((c3 = this.RightCharMoveRight()) == ')')
					{
						return null;
					}
					if (c3 != ':')
					{
						goto IL_0507;
					}
					IL_04FA:
					return new RegexNode(num, this._options);
				}
				IL_0507:
				throw this.MakeException("Unrecognized grouping construct.");
			}
			if (this.UseOptionN() || this._ignoreNextParen)
			{
				this._ignoreNextParen = false;
				return new RegexNode(29, this._options);
			}
			int num7 = 28;
			RegexOptions options = this._options;
			int autocap = this._autocap;
			this._autocap = autocap + 1;
			return new RegexNode(num7, options, autocap, -1);
		}

		// Token: 0x0600091D RID: 2333 RVA: 0x0002D5A4 File Offset: 0x0002B7A4
		private void ScanBlank()
		{
			if (this.UseOptionX())
			{
				for (;;)
				{
					if (this.CharsRight() <= 0 || !RegexParser.IsSpace(this.RightChar()))
					{
						if (this.CharsRight() == 0)
						{
							return;
						}
						if (this.RightChar() == '#')
						{
							while (this.CharsRight() > 0)
							{
								if (this.RightChar() == '\n')
								{
									break;
								}
								this.MoveRight();
							}
						}
						else
						{
							if (this.CharsRight() < 3 || this.RightChar(2) != '#' || this.RightChar(1) != '?' || this.RightChar() != '(')
							{
								return;
							}
							while (this.CharsRight() > 0 && this.RightChar() != ')')
							{
								this.MoveRight();
							}
							if (this.CharsRight() == 0)
							{
								break;
							}
							this.MoveRight();
						}
					}
					else
					{
						this.MoveRight();
					}
				}
				throw this.MakeException("Unterminated (?#...) comment.");
			}
			while (this.CharsRight() >= 3 && this.RightChar(2) == '#' && this.RightChar(1) == '?' && this.RightChar() == '(')
			{
				while (this.CharsRight() > 0 && this.RightChar() != ')')
				{
					this.MoveRight();
				}
				if (this.CharsRight() == 0)
				{
					throw this.MakeException("Unterminated (?#...) comment.");
				}
				this.MoveRight();
			}
		}

		// Token: 0x0600091E RID: 2334 RVA: 0x0002D6DC File Offset: 0x0002B8DC
		private RegexNode ScanBackslash(bool scanOnly)
		{
			if (this.CharsRight() == 0)
			{
				throw this.MakeException("Illegal \\ at end of pattern.");
			}
			char c2;
			char c = (c2 = this.RightChar());
			if (c2 <= 'Z')
			{
				if (c2 <= 'P')
				{
					switch (c2)
					{
					case 'A':
					case 'B':
					case 'G':
						break;
					case 'C':
					case 'E':
					case 'F':
						goto IL_0274;
					case 'D':
						this.MoveRight();
						if (scanOnly)
						{
							return null;
						}
						if (this.UseOptionE())
						{
							return new RegexNode(11, this._options, "\u0001\u0002\00:");
						}
						return new RegexNode(11, this._options, RegexCharClass.NotDigitClass);
					default:
						if (c2 != 'P')
						{
							goto IL_0274;
						}
						goto IL_021B;
					}
				}
				else if (c2 != 'S')
				{
					if (c2 != 'W')
					{
						if (c2 != 'Z')
						{
							goto IL_0274;
						}
					}
					else
					{
						this.MoveRight();
						if (scanOnly)
						{
							return null;
						}
						if (this.UseOptionE())
						{
							return new RegexNode(11, this._options, "\u0001\n\00:A[_`a{İı");
						}
						return new RegexNode(11, this._options, RegexCharClass.NotWordClass);
					}
				}
				else
				{
					this.MoveRight();
					if (scanOnly)
					{
						return null;
					}
					if (this.UseOptionE())
					{
						return new RegexNode(11, this._options, "\u0001\u0004\0\t\u000e !");
					}
					return new RegexNode(11, this._options, RegexCharClass.NotSpaceClass);
				}
			}
			else if (c2 <= 'p')
			{
				if (c2 != 'b')
				{
					if (c2 != 'd')
					{
						if (c2 != 'p')
						{
							goto IL_0274;
						}
						goto IL_021B;
					}
					else
					{
						this.MoveRight();
						if (scanOnly)
						{
							return null;
						}
						if (this.UseOptionE())
						{
							return new RegexNode(11, this._options, "\0\u0002\00:");
						}
						return new RegexNode(11, this._options, RegexCharClass.DigitClass);
					}
				}
			}
			else if (c2 != 's')
			{
				if (c2 != 'w')
				{
					if (c2 != 'z')
					{
						goto IL_0274;
					}
				}
				else
				{
					this.MoveRight();
					if (scanOnly)
					{
						return null;
					}
					if (this.UseOptionE())
					{
						return new RegexNode(11, this._options, "\0\n\00:A[_`a{İı");
					}
					return new RegexNode(11, this._options, RegexCharClass.WordClass);
				}
			}
			else
			{
				this.MoveRight();
				if (scanOnly)
				{
					return null;
				}
				if (this.UseOptionE())
				{
					return new RegexNode(11, this._options, "\0\u0004\0\t\u000e !");
				}
				return new RegexNode(11, this._options, RegexCharClass.SpaceClass);
			}
			this.MoveRight();
			if (scanOnly)
			{
				return null;
			}
			return new RegexNode(this.TypeFromCode(c), this._options);
			IL_021B:
			this.MoveRight();
			if (scanOnly)
			{
				return null;
			}
			RegexCharClass regexCharClass = new RegexCharClass();
			regexCharClass.AddCategoryFromName(this.ParseProperty(), c != 'p', this.UseOptionI(), this._pattern);
			if (this.UseOptionI())
			{
				regexCharClass.AddLowercase(this._culture);
			}
			return new RegexNode(11, this._options, regexCharClass.ToStringClass());
			IL_0274:
			return this.ScanBasicBackslash(scanOnly);
		}

		// Token: 0x0600091F RID: 2335 RVA: 0x0002D964 File Offset: 0x0002BB64
		private RegexNode ScanBasicBackslash(bool scanOnly)
		{
			if (this.CharsRight() == 0)
			{
				throw this.MakeException("Illegal \\ at end of pattern.");
			}
			bool flag = false;
			char c = '\0';
			int num = this.Textpos();
			char c2 = this.RightChar();
			if (c2 == 'k')
			{
				if (this.CharsRight() >= 2)
				{
					this.MoveRight();
					c2 = this.RightCharMoveRight();
					if (c2 == '<' || c2 == '\'')
					{
						flag = true;
						c = ((c2 == '\'') ? '\'' : '>');
					}
				}
				if (!flag || this.CharsRight() <= 0)
				{
					throw this.MakeException("Malformed \\k<...> named back reference.");
				}
				c2 = this.RightChar();
			}
			else if ((c2 == '<' || c2 == '\'') && this.CharsRight() > 1)
			{
				flag = true;
				c = ((c2 == '\'') ? '\'' : '>');
				this.MoveRight();
				c2 = this.RightChar();
			}
			if (flag && c2 >= '0' && c2 <= '9')
			{
				int num2 = this.ScanDecimal();
				if (this.CharsRight() > 0 && this.RightCharMoveRight() == c)
				{
					if (scanOnly)
					{
						return null;
					}
					if (this.IsCaptureSlot(num2))
					{
						return new RegexNode(13, this._options, num2);
					}
					throw this.MakeException(SR.Format("Reference to undefined group number {0}.", num2.ToString(CultureInfo.CurrentCulture)));
				}
			}
			else if (!flag && c2 >= '1' && c2 <= '9')
			{
				if (this.UseOptionE())
				{
					int num3 = -1;
					int i = (int)(c2 - '0');
					int num4 = this.Textpos() - 1;
					while (i <= this._captop)
					{
						if (this.IsCaptureSlot(i) && (this._caps == null || (int)this._caps[i] < num4))
						{
							num3 = i;
						}
						this.MoveRight();
						if (this.CharsRight() == 0 || (c2 = this.RightChar()) < '0' || c2 > '9')
						{
							break;
						}
						i = i * 10 + (int)(c2 - '0');
					}
					if (num3 >= 0)
					{
						if (!scanOnly)
						{
							return new RegexNode(13, this._options, num3);
						}
						return null;
					}
				}
				else
				{
					int num5 = this.ScanDecimal();
					if (scanOnly)
					{
						return null;
					}
					if (this.IsCaptureSlot(num5))
					{
						return new RegexNode(13, this._options, num5);
					}
					if (num5 <= 9)
					{
						throw this.MakeException(SR.Format("Reference to undefined group number {0}.", num5.ToString(CultureInfo.CurrentCulture)));
					}
				}
			}
			else if (flag && RegexCharClass.IsWordChar(c2))
			{
				string text = this.ScanCapname();
				if (this.CharsRight() > 0 && this.RightCharMoveRight() == c)
				{
					if (scanOnly)
					{
						return null;
					}
					if (this.IsCaptureName(text))
					{
						return new RegexNode(13, this._options, this.CaptureSlotFromName(text));
					}
					throw this.MakeException(SR.Format("Reference to undefined group name {0}.", text));
				}
			}
			this.Textto(num);
			c2 = this.ScanCharEscape();
			if (this.UseOptionI())
			{
				c2 = this._culture.TextInfo.ToLower(c2);
			}
			if (!scanOnly)
			{
				return new RegexNode(9, this._options, c2);
			}
			return null;
		}

		// Token: 0x06000920 RID: 2336 RVA: 0x0002DC20 File Offset: 0x0002BE20
		private RegexNode ScanDollar()
		{
			if (this.CharsRight() == 0)
			{
				return new RegexNode(9, this._options, '$');
			}
			char c = this.RightChar();
			int num = this.Textpos();
			int num2 = num;
			bool flag;
			if (c == '{' && this.CharsRight() > 1)
			{
				flag = true;
				this.MoveRight();
				c = this.RightChar();
			}
			else
			{
				flag = false;
			}
			if (c >= '0' && c <= '9')
			{
				if (!flag && this.UseOptionE())
				{
					int num3 = -1;
					int num4 = (int)(c - '0');
					this.MoveRight();
					if (this.IsCaptureSlot(num4))
					{
						num3 = num4;
						num2 = this.Textpos();
					}
					while (this.CharsRight() > 0 && (c = this.RightChar()) >= '0' && c <= '9')
					{
						int num5 = (int)(c - '0');
						if (num4 > 214748364 || (num4 == 214748364 && num5 > 7))
						{
							throw this.MakeException("Capture group numbers must be less than or equal to Int32.MaxValue.");
						}
						num4 = num4 * 10 + num5;
						this.MoveRight();
						if (this.IsCaptureSlot(num4))
						{
							num3 = num4;
							num2 = this.Textpos();
						}
					}
					this.Textto(num2);
					if (num3 >= 0)
					{
						return new RegexNode(13, this._options, num3);
					}
				}
				else
				{
					int num6 = this.ScanDecimal();
					if ((!flag || (this.CharsRight() > 0 && this.RightCharMoveRight() == '}')) && this.IsCaptureSlot(num6))
					{
						return new RegexNode(13, this._options, num6);
					}
				}
			}
			else if (flag && RegexCharClass.IsWordChar(c))
			{
				string text = this.ScanCapname();
				if (this.CharsRight() > 0 && this.RightCharMoveRight() == '}' && this.IsCaptureName(text))
				{
					return new RegexNode(13, this._options, this.CaptureSlotFromName(text));
				}
			}
			else if (!flag)
			{
				int num7 = 1;
				if (c <= '+')
				{
					switch (c)
					{
					case '$':
						this.MoveRight();
						return new RegexNode(9, this._options, '$');
					case '%':
						break;
					case '&':
						num7 = 0;
						break;
					case '\'':
						num7 = -2;
						break;
					default:
						if (c == '+')
						{
							num7 = -3;
						}
						break;
					}
				}
				else if (c != '_')
				{
					if (c == '`')
					{
						num7 = -1;
					}
				}
				else
				{
					num7 = -4;
				}
				if (num7 != 1)
				{
					this.MoveRight();
					return new RegexNode(13, this._options, num7);
				}
			}
			this.Textto(num);
			return new RegexNode(9, this._options, '$');
		}

		// Token: 0x06000921 RID: 2337 RVA: 0x0002DE6C File Offset: 0x0002C06C
		private string ScanCapname()
		{
			int num = this.Textpos();
			while (this.CharsRight() > 0)
			{
				if (!RegexCharClass.IsWordChar(this.RightCharMoveRight()))
				{
					this.MoveLeft();
					break;
				}
			}
			return this._pattern.Substring(num, this.Textpos() - num);
		}

		// Token: 0x06000922 RID: 2338 RVA: 0x0002DEB4 File Offset: 0x0002C0B4
		private char ScanOctal()
		{
			int num = 3;
			if (num > this.CharsRight())
			{
				num = this.CharsRight();
			}
			int num2 = 0;
			int num3;
			while (num > 0 && (num3 = (int)(this.RightChar() - '0')) <= 7)
			{
				this.MoveRight();
				num2 *= 8;
				num2 += num3;
				if (this.UseOptionE() && num2 >= 32)
				{
					break;
				}
				num--;
			}
			num2 &= 255;
			return (char)num2;
		}

		// Token: 0x06000923 RID: 2339 RVA: 0x0002DF14 File Offset: 0x0002C114
		private int ScanDecimal()
		{
			int num = 0;
			int num2;
			while (this.CharsRight() > 0 && (num2 = (int)((ushort)(this.RightChar() - '0'))) <= 9)
			{
				this.MoveRight();
				if (num > 214748364 || (num == 214748364 && num2 > 7))
				{
					throw this.MakeException("Capture group numbers must be less than or equal to Int32.MaxValue.");
				}
				num *= 10;
				num += num2;
			}
			return num;
		}

		// Token: 0x06000924 RID: 2340 RVA: 0x0002DF70 File Offset: 0x0002C170
		private char ScanHex(int c)
		{
			int num = 0;
			if (this.CharsRight() >= c)
			{
				int num2;
				while (c > 0 && (num2 = RegexParser.HexDigit(this.RightCharMoveRight())) >= 0)
				{
					num *= 16;
					num += num2;
					c--;
				}
			}
			if (c > 0)
			{
				throw this.MakeException("Insufficient hexadecimal digits.");
			}
			return (char)num;
		}

		// Token: 0x06000925 RID: 2341 RVA: 0x0002DFC0 File Offset: 0x0002C1C0
		private static int HexDigit(char ch)
		{
			int num;
			if ((num = (int)(ch - '0')) <= 9)
			{
				return num;
			}
			if ((num = (int)(ch - 'a')) <= 5)
			{
				return num + 10;
			}
			if ((num = (int)(ch - 'A')) <= 5)
			{
				return num + 10;
			}
			return -1;
		}

		// Token: 0x06000926 RID: 2342 RVA: 0x0002DFF8 File Offset: 0x0002C1F8
		private char ScanControl()
		{
			if (this.CharsRight() <= 0)
			{
				throw this.MakeException("Missing control character.");
			}
			char c = this.RightCharMoveRight();
			if (c >= 'a' && c <= 'z')
			{
				c -= ' ';
			}
			if ((c -= '@') < ' ')
			{
				return c;
			}
			throw this.MakeException("Unrecognized control character.");
		}

		// Token: 0x06000927 RID: 2343 RVA: 0x0002E049 File Offset: 0x0002C249
		private bool IsOnlyTopOption(RegexOptions option)
		{
			return option == RegexOptions.RightToLeft || option == RegexOptions.CultureInvariant || option == RegexOptions.ECMAScript;
		}

		// Token: 0x06000928 RID: 2344 RVA: 0x0002E064 File Offset: 0x0002C264
		private void ScanOptions()
		{
			bool flag = false;
			while (this.CharsRight() > 0)
			{
				char c = this.RightChar();
				if (c == '-')
				{
					flag = true;
				}
				else if (c == '+')
				{
					flag = false;
				}
				else
				{
					RegexOptions regexOptions = RegexParser.OptionFromCode(c);
					if (regexOptions == RegexOptions.None || this.IsOnlyTopOption(regexOptions))
					{
						return;
					}
					if (flag)
					{
						this._options &= ~regexOptions;
					}
					else
					{
						this._options |= regexOptions;
					}
				}
				this.MoveRight();
			}
		}

		// Token: 0x06000929 RID: 2345 RVA: 0x0002E0D4 File Offset: 0x0002C2D4
		private char ScanCharEscape()
		{
			char c = this.RightCharMoveRight();
			if (c >= '0' && c <= '7')
			{
				this.MoveLeft();
				return this.ScanOctal();
			}
			switch (c)
			{
			case 'a':
				return '\a';
			case 'b':
				return '\b';
			case 'c':
				return this.ScanControl();
			case 'd':
				break;
			case 'e':
				return '\u001b';
			case 'f':
				return '\f';
			default:
				switch (c)
				{
				case 'n':
					return '\n';
				case 'r':
					return '\r';
				case 't':
					return '\t';
				case 'u':
					return this.ScanHex(4);
				case 'v':
					return '\v';
				case 'x':
					return this.ScanHex(2);
				}
				break;
			}
			if (!this.UseOptionE() && RegexCharClass.IsWordChar(c))
			{
				throw this.MakeException(SR.Format("Unrecognized escape sequence \\{0}.", c.ToString()));
			}
			return c;
		}

		// Token: 0x0600092A RID: 2346 RVA: 0x0002E1B0 File Offset: 0x0002C3B0
		private string ParseProperty()
		{
			if (this.CharsRight() < 3)
			{
				throw this.MakeException("Incomplete \\p{X} character escape.");
			}
			char c = this.RightCharMoveRight();
			if (c != '{')
			{
				throw this.MakeException("Malformed \\p{X} character escape.");
			}
			int num = this.Textpos();
			while (this.CharsRight() > 0)
			{
				c = this.RightCharMoveRight();
				if (!RegexCharClass.IsWordChar(c) && c != '-')
				{
					this.MoveLeft();
					break;
				}
			}
			string text = this._pattern.Substring(num, this.Textpos() - num);
			if (this.CharsRight() == 0 || this.RightCharMoveRight() != '}')
			{
				throw this.MakeException("Incomplete \\p{X} character escape.");
			}
			return text;
		}

		// Token: 0x0600092B RID: 2347 RVA: 0x0002E24C File Offset: 0x0002C44C
		private int TypeFromCode(char ch)
		{
			if (ch <= 'G')
			{
				if (ch == 'A')
				{
					return 18;
				}
				if (ch != 'B')
				{
					if (ch == 'G')
					{
						return 19;
					}
				}
				else
				{
					if (!this.UseOptionE())
					{
						return 17;
					}
					return 42;
				}
			}
			else
			{
				if (ch == 'Z')
				{
					return 20;
				}
				if (ch != 'b')
				{
					if (ch == 'z')
					{
						return 21;
					}
				}
				else
				{
					if (!this.UseOptionE())
					{
						return 16;
					}
					return 41;
				}
			}
			return 22;
		}

		// Token: 0x0600092C RID: 2348 RVA: 0x0002E2AC File Offset: 0x0002C4AC
		private static RegexOptions OptionFromCode(char ch)
		{
			if (ch >= 'A' && ch <= 'Z')
			{
				ch += ' ';
			}
			if (ch <= 'i')
			{
				if (ch == 'e')
				{
					return RegexOptions.ECMAScript;
				}
				if (ch == 'i')
				{
					return RegexOptions.IgnoreCase;
				}
			}
			else
			{
				switch (ch)
				{
				case 'm':
					return RegexOptions.Multiline;
				case 'n':
					return RegexOptions.ExplicitCapture;
				case 'o':
				case 'p':
				case 'q':
					break;
				case 'r':
					return RegexOptions.RightToLeft;
				case 's':
					return RegexOptions.Singleline;
				default:
					if (ch == 'x')
					{
						return RegexOptions.IgnorePatternWhitespace;
					}
					break;
				}
			}
			return RegexOptions.None;
		}

		// Token: 0x0600092D RID: 2349 RVA: 0x0002E320 File Offset: 0x0002C520
		private void CountCaptures()
		{
			this.NoteCaptureSlot(0, 0);
			this._autocap = 1;
			while (this.CharsRight() > 0)
			{
				int num = this.Textpos();
				char c = this.RightCharMoveRight();
				if (c <= '(')
				{
					if (c != '#')
					{
						if (c == '(')
						{
							if (this.CharsRight() >= 2 && this.RightChar(1) == '#' && this.RightChar() == '?')
							{
								this.MoveLeft();
								this.ScanBlank();
							}
							else
							{
								this.PushOptions();
								if (this.CharsRight() > 0 && this.RightChar() == '?')
								{
									this.MoveRight();
									if (this.CharsRight() > 1 && (this.RightChar() == '<' || this.RightChar() == '\''))
									{
										this.MoveRight();
										c = this.RightChar();
										if (c != '0' && RegexCharClass.IsWordChar(c))
										{
											if (c >= '1' && c <= '9')
											{
												this.NoteCaptureSlot(this.ScanDecimal(), num);
											}
											else
											{
												this.NoteCaptureName(this.ScanCapname(), num);
											}
										}
									}
									else
									{
										this.ScanOptions();
										if (this.CharsRight() > 0)
										{
											if (this.RightChar() == ')')
											{
												this.MoveRight();
												this.PopKeepOptions();
											}
											else if (this.RightChar() == '(')
											{
												this._ignoreNextParen = true;
												continue;
											}
										}
									}
								}
								else if (!this.UseOptionN() && !this._ignoreNextParen)
								{
									int autocap = this._autocap;
									this._autocap = autocap + 1;
									this.NoteCaptureSlot(autocap, num);
								}
							}
							this._ignoreNextParen = false;
						}
					}
					else if (this.UseOptionX())
					{
						this.MoveLeft();
						this.ScanBlank();
					}
				}
				else if (c != ')')
				{
					if (c != '[')
					{
						if (c == '\\' && this.CharsRight() > 0)
						{
							this.ScanBackslash(true);
						}
					}
					else
					{
						this.ScanCharClass(false, true);
					}
				}
				else if (!this.EmptyOptionsStack())
				{
					this.PopOptions();
				}
			}
			this.AssignNameSlots();
		}

		// Token: 0x0600092E RID: 2350 RVA: 0x0002E504 File Offset: 0x0002C704
		private void NoteCaptureSlot(int i, int pos)
		{
			if (!this._caps.ContainsKey(i))
			{
				this._caps.Add(i, pos);
				this._capcount++;
				if (this._captop <= i)
				{
					if (i == 2147483647)
					{
						this._captop = i;
						return;
					}
					this._captop = i + 1;
				}
			}
		}

		// Token: 0x0600092F RID: 2351 RVA: 0x0002E56C File Offset: 0x0002C76C
		private void NoteCaptureName(string name, int pos)
		{
			if (this._capnames == null)
			{
				this._capnames = new Hashtable();
				this._capnamelist = new List<string>();
			}
			if (!this._capnames.ContainsKey(name))
			{
				this._capnames.Add(name, pos);
				this._capnamelist.Add(name);
			}
		}

		// Token: 0x06000930 RID: 2352 RVA: 0x0002E5C3 File Offset: 0x0002C7C3
		private void NoteCaptures(Hashtable caps, int capsize, Hashtable capnames)
		{
			this._caps = caps;
			this._capsize = capsize;
			this._capnames = capnames;
		}

		// Token: 0x06000931 RID: 2353 RVA: 0x0002E5DC File Offset: 0x0002C7DC
		private void AssignNameSlots()
		{
			if (this._capnames != null)
			{
				for (int i = 0; i < this._capnamelist.Count; i++)
				{
					while (this.IsCaptureSlot(this._autocap))
					{
						this._autocap++;
					}
					string text = this._capnamelist[i];
					int num = (int)this._capnames[text];
					this._capnames[text] = this._autocap;
					this.NoteCaptureSlot(this._autocap, num);
					this._autocap++;
				}
			}
			if (this._capcount < this._captop)
			{
				this._capnumlist = new int[this._capcount];
				int num2 = 0;
				IDictionaryEnumerator enumerator = this._caps.GetEnumerator();
				while (enumerator.MoveNext())
				{
					this._capnumlist[num2++] = (int)enumerator.Key;
				}
				Array.Sort<int>(this._capnumlist, Comparer<int>.Default);
			}
			if (this._capnames != null || this._capnumlist != null)
			{
				int num3 = 0;
				List<string> list;
				int num4;
				if (this._capnames == null)
				{
					list = null;
					this._capnames = new Hashtable();
					this._capnamelist = new List<string>();
					num4 = -1;
				}
				else
				{
					list = this._capnamelist;
					this._capnamelist = new List<string>();
					num4 = (int)this._capnames[list[0]];
				}
				for (int j = 0; j < this._capcount; j++)
				{
					int num5 = ((this._capnumlist == null) ? j : this._capnumlist[j]);
					if (num4 == num5)
					{
						this._capnamelist.Add(list[num3++]);
						num4 = ((num3 == list.Count) ? (-1) : ((int)this._capnames[list[num3]]));
					}
					else
					{
						string text2 = Convert.ToString(num5, this._culture);
						this._capnamelist.Add(text2);
						this._capnames[text2] = num5;
					}
				}
			}
		}

		// Token: 0x06000932 RID: 2354 RVA: 0x0002E7ED File Offset: 0x0002C9ED
		private int CaptureSlotFromName(string capname)
		{
			return (int)this._capnames[capname];
		}

		// Token: 0x06000933 RID: 2355 RVA: 0x0002E800 File Offset: 0x0002CA00
		private bool IsCaptureSlot(int i)
		{
			if (this._caps != null)
			{
				return this._caps.ContainsKey(i);
			}
			return i >= 0 && i < this._capsize;
		}

		// Token: 0x06000934 RID: 2356 RVA: 0x0002E82B File Offset: 0x0002CA2B
		private bool IsCaptureName(string capname)
		{
			return this._capnames != null && this._capnames.ContainsKey(capname);
		}

		// Token: 0x06000935 RID: 2357 RVA: 0x0002E843 File Offset: 0x0002CA43
		private bool UseOptionN()
		{
			return (this._options & RegexOptions.ExplicitCapture) > RegexOptions.None;
		}

		// Token: 0x06000936 RID: 2358 RVA: 0x0002E850 File Offset: 0x0002CA50
		private bool UseOptionI()
		{
			return (this._options & RegexOptions.IgnoreCase) > RegexOptions.None;
		}

		// Token: 0x06000937 RID: 2359 RVA: 0x0002E85D File Offset: 0x0002CA5D
		private bool UseOptionM()
		{
			return (this._options & RegexOptions.Multiline) > RegexOptions.None;
		}

		// Token: 0x06000938 RID: 2360 RVA: 0x0002E86A File Offset: 0x0002CA6A
		private bool UseOptionS()
		{
			return (this._options & RegexOptions.Singleline) > RegexOptions.None;
		}

		// Token: 0x06000939 RID: 2361 RVA: 0x0002E878 File Offset: 0x0002CA78
		private bool UseOptionX()
		{
			return (this._options & RegexOptions.IgnorePatternWhitespace) > RegexOptions.None;
		}

		// Token: 0x0600093A RID: 2362 RVA: 0x0002E886 File Offset: 0x0002CA86
		private bool UseOptionE()
		{
			return (this._options & RegexOptions.ECMAScript) > RegexOptions.None;
		}

		// Token: 0x0600093B RID: 2363 RVA: 0x0002E897 File Offset: 0x0002CA97
		private static bool IsSpecial(char ch)
		{
			return ch <= '|' && RegexParser.s_category[(int)ch] >= 4;
		}

		// Token: 0x0600093C RID: 2364 RVA: 0x0002E8AD File Offset: 0x0002CAAD
		private static bool IsStopperX(char ch)
		{
			return ch <= '|' && RegexParser.s_category[(int)ch] >= 2;
		}

		// Token: 0x0600093D RID: 2365 RVA: 0x0002E8C3 File Offset: 0x0002CAC3
		private static bool IsQuantifier(char ch)
		{
			return ch <= '{' && RegexParser.s_category[(int)ch] >= 5;
		}

		// Token: 0x0600093E RID: 2366 RVA: 0x0002E8DC File Offset: 0x0002CADC
		private bool IsTrueQuantifier()
		{
			int num = this.CharsRight();
			if (num == 0)
			{
				return false;
			}
			int num2 = this.Textpos();
			char c = this.CharAt(num2);
			if (c != '{')
			{
				return c <= '{' && RegexParser.s_category[(int)c] >= 5;
			}
			int num3 = num2;
			while (--num > 0 && (c = this.CharAt(++num3)) >= '0' && c <= '9')
			{
			}
			if (num == 0 || num3 - num2 == 1)
			{
				return false;
			}
			if (c == '}')
			{
				return true;
			}
			if (c != ',')
			{
				return false;
			}
			while (--num > 0 && (c = this.CharAt(++num3)) >= '0' && c <= '9')
			{
			}
			return num > 0 && c == '}';
		}

		// Token: 0x0600093F RID: 2367 RVA: 0x0002E980 File Offset: 0x0002CB80
		private static bool IsSpace(char ch)
		{
			return ch <= ' ' && RegexParser.s_category[(int)ch] == 2;
		}

		// Token: 0x06000940 RID: 2368 RVA: 0x0002E993 File Offset: 0x0002CB93
		private static bool IsMetachar(char ch)
		{
			return ch <= '|' && RegexParser.s_category[(int)ch] >= 1;
		}

		// Token: 0x06000941 RID: 2369 RVA: 0x0002E9AC File Offset: 0x0002CBAC
		private void AddConcatenate(int pos, int cch, bool isReplacement)
		{
			if (cch == 0)
			{
				return;
			}
			RegexNode regexNode;
			if (cch > 1)
			{
				string text = this._pattern.Substring(pos, cch);
				if (this.UseOptionI() && !isReplacement)
				{
					StringBuilder stringBuilder = StringBuilderCache.Acquire(text.Length);
					for (int i = 0; i < text.Length; i++)
					{
						stringBuilder.Append(this._culture.TextInfo.ToLower(text[i]));
					}
					text = StringBuilderCache.GetStringAndRelease(stringBuilder);
				}
				regexNode = new RegexNode(12, this._options, text);
			}
			else
			{
				char c = this._pattern[pos];
				if (this.UseOptionI() && !isReplacement)
				{
					c = this._culture.TextInfo.ToLower(c);
				}
				regexNode = new RegexNode(9, this._options, c);
			}
			this._concatenation.AddChild(regexNode);
		}

		// Token: 0x06000942 RID: 2370 RVA: 0x0002EA78 File Offset: 0x0002CC78
		private void PushGroup()
		{
			this._group.Next = this._stack;
			this._alternation.Next = this._group;
			this._concatenation.Next = this._alternation;
			this._stack = this._concatenation;
		}

		// Token: 0x06000943 RID: 2371 RVA: 0x0002EAC4 File Offset: 0x0002CCC4
		private void PopGroup()
		{
			this._concatenation = this._stack;
			this._alternation = this._concatenation.Next;
			this._group = this._alternation.Next;
			this._stack = this._group.Next;
			if (this._group.Type() == 34 && this._group.ChildCount() == 0)
			{
				if (this._unit == null)
				{
					throw this.MakeException("Illegal conditional (?(...)) expression.");
				}
				this._group.AddChild(this._unit);
				this._unit = null;
			}
		}

		// Token: 0x06000944 RID: 2372 RVA: 0x0002EB58 File Offset: 0x0002CD58
		private bool EmptyStack()
		{
			return this._stack == null;
		}

		// Token: 0x06000945 RID: 2373 RVA: 0x0002EB63 File Offset: 0x0002CD63
		private void StartGroup(RegexNode openGroup)
		{
			this._group = openGroup;
			this._alternation = new RegexNode(24, this._options);
			this._concatenation = new RegexNode(25, this._options);
		}

		// Token: 0x06000946 RID: 2374 RVA: 0x0002EB94 File Offset: 0x0002CD94
		private void AddAlternate()
		{
			if (this._group.Type() == 34 || this._group.Type() == 33)
			{
				this._group.AddChild(this._concatenation.ReverseLeft());
			}
			else
			{
				this._alternation.AddChild(this._concatenation.ReverseLeft());
			}
			this._concatenation = new RegexNode(25, this._options);
		}

		// Token: 0x06000947 RID: 2375 RVA: 0x0002EC00 File Offset: 0x0002CE00
		private void AddConcatenate()
		{
			this._concatenation.AddChild(this._unit);
			this._unit = null;
		}

		// Token: 0x06000948 RID: 2376 RVA: 0x0002EC1A File Offset: 0x0002CE1A
		private void AddConcatenate(bool lazy, int min, int max)
		{
			this._concatenation.AddChild(this._unit.MakeQuantifier(lazy, min, max));
			this._unit = null;
		}

		// Token: 0x06000949 RID: 2377 RVA: 0x0002EC3C File Offset: 0x0002CE3C
		private RegexNode Unit()
		{
			return this._unit;
		}

		// Token: 0x0600094A RID: 2378 RVA: 0x0002EC44 File Offset: 0x0002CE44
		private void AddUnitOne(char ch)
		{
			if (this.UseOptionI())
			{
				ch = this._culture.TextInfo.ToLower(ch);
			}
			this._unit = new RegexNode(9, this._options, ch);
		}

		// Token: 0x0600094B RID: 2379 RVA: 0x0002EC75 File Offset: 0x0002CE75
		private void AddUnitNotone(char ch)
		{
			if (this.UseOptionI())
			{
				ch = this._culture.TextInfo.ToLower(ch);
			}
			this._unit = new RegexNode(10, this._options, ch);
		}

		// Token: 0x0600094C RID: 2380 RVA: 0x0002ECA6 File Offset: 0x0002CEA6
		private void AddUnitSet(string cc)
		{
			this._unit = new RegexNode(11, this._options, cc);
		}

		// Token: 0x0600094D RID: 2381 RVA: 0x0002ECBC File Offset: 0x0002CEBC
		private void AddUnitNode(RegexNode node)
		{
			this._unit = node;
		}

		// Token: 0x0600094E RID: 2382 RVA: 0x0002ECC5 File Offset: 0x0002CEC5
		private void AddUnitType(int type)
		{
			this._unit = new RegexNode(type, this._options);
		}

		// Token: 0x0600094F RID: 2383 RVA: 0x0002ECDC File Offset: 0x0002CEDC
		private void AddGroup()
		{
			if (this._group.Type() == 34 || this._group.Type() == 33)
			{
				this._group.AddChild(this._concatenation.ReverseLeft());
				if ((this._group.Type() == 33 && this._group.ChildCount() > 2) || this._group.ChildCount() > 3)
				{
					throw this.MakeException("Too many | in (?()|).");
				}
			}
			else
			{
				this._alternation.AddChild(this._concatenation.ReverseLeft());
				this._group.AddChild(this._alternation);
			}
			this._unit = this._group;
		}

		// Token: 0x06000950 RID: 2384 RVA: 0x0002ED87 File Offset: 0x0002CF87
		private void PushOptions()
		{
			this._optionsStack.Add(this._options);
		}

		// Token: 0x06000951 RID: 2385 RVA: 0x0002ED9A File Offset: 0x0002CF9A
		private void PopOptions()
		{
			this._options = this._optionsStack[this._optionsStack.Count - 1];
			this._optionsStack.RemoveAt(this._optionsStack.Count - 1);
		}

		// Token: 0x06000952 RID: 2386 RVA: 0x0002EDD2 File Offset: 0x0002CFD2
		private bool EmptyOptionsStack()
		{
			return this._optionsStack.Count == 0;
		}

		// Token: 0x06000953 RID: 2387 RVA: 0x0002EDE2 File Offset: 0x0002CFE2
		private void PopKeepOptions()
		{
			this._optionsStack.RemoveAt(this._optionsStack.Count - 1);
		}

		// Token: 0x06000954 RID: 2388 RVA: 0x0002EDFC File Offset: 0x0002CFFC
		private ArgumentException MakeException(string message)
		{
			return new ArgumentException(SR.Format("parsing \"{0}\" - {1}", this._pattern, message));
		}

		// Token: 0x06000955 RID: 2389 RVA: 0x0002EE14 File Offset: 0x0002D014
		private int Textpos()
		{
			return this._currentPos;
		}

		// Token: 0x06000956 RID: 2390 RVA: 0x0002EE1C File Offset: 0x0002D01C
		private void Textto(int pos)
		{
			this._currentPos = pos;
		}

		// Token: 0x06000957 RID: 2391 RVA: 0x0002EE28 File Offset: 0x0002D028
		private char RightCharMoveRight()
		{
			string pattern = this._pattern;
			int currentPos = this._currentPos;
			this._currentPos = currentPos + 1;
			return pattern[currentPos];
		}

		// Token: 0x06000958 RID: 2392 RVA: 0x0002EE51 File Offset: 0x0002D051
		private void MoveRight()
		{
			this.MoveRight(1);
		}

		// Token: 0x06000959 RID: 2393 RVA: 0x0002EE5A File Offset: 0x0002D05A
		private void MoveRight(int i)
		{
			this._currentPos += i;
		}

		// Token: 0x0600095A RID: 2394 RVA: 0x0002EE6A File Offset: 0x0002D06A
		private void MoveLeft()
		{
			this._currentPos--;
		}

		// Token: 0x0600095B RID: 2395 RVA: 0x0002EE7A File Offset: 0x0002D07A
		private char CharAt(int i)
		{
			return this._pattern[i];
		}

		// Token: 0x0600095C RID: 2396 RVA: 0x0002EE88 File Offset: 0x0002D088
		internal char RightChar()
		{
			return this._pattern[this._currentPos];
		}

		// Token: 0x0600095D RID: 2397 RVA: 0x0002EE9B File Offset: 0x0002D09B
		private char RightChar(int i)
		{
			return this._pattern[this._currentPos + i];
		}

		// Token: 0x0600095E RID: 2398 RVA: 0x0002EEB0 File Offset: 0x0002D0B0
		private int CharsRight()
		{
			return this._pattern.Length - this._currentPos;
		}

		// Token: 0x040006DF RID: 1759
		private RegexNode _stack;

		// Token: 0x040006E0 RID: 1760
		private RegexNode _group;

		// Token: 0x040006E1 RID: 1761
		private RegexNode _alternation;

		// Token: 0x040006E2 RID: 1762
		private RegexNode _concatenation;

		// Token: 0x040006E3 RID: 1763
		private RegexNode _unit;

		// Token: 0x040006E4 RID: 1764
		private string _pattern;

		// Token: 0x040006E5 RID: 1765
		private int _currentPos;

		// Token: 0x040006E6 RID: 1766
		private CultureInfo _culture;

		// Token: 0x040006E7 RID: 1767
		private int _autocap;

		// Token: 0x040006E8 RID: 1768
		private int _capcount;

		// Token: 0x040006E9 RID: 1769
		private int _captop;

		// Token: 0x040006EA RID: 1770
		private int _capsize;

		// Token: 0x040006EB RID: 1771
		private Hashtable _caps;

		// Token: 0x040006EC RID: 1772
		private Hashtable _capnames;

		// Token: 0x040006ED RID: 1773
		private int[] _capnumlist;

		// Token: 0x040006EE RID: 1774
		private List<string> _capnamelist;

		// Token: 0x040006EF RID: 1775
		private RegexOptions _options;

		// Token: 0x040006F0 RID: 1776
		private List<RegexOptions> _optionsStack;

		// Token: 0x040006F1 RID: 1777
		private bool _ignoreNextParen;

		// Token: 0x040006F2 RID: 1778
		private static readonly byte[] s_category = new byte[]
		{
			0, 0, 0, 0, 0, 0, 0, 0, 0, 2,
			2, 0, 2, 2, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 2, 0, 0, 3, 4, 0, 0, 0,
			4, 4, 5, 5, 0, 0, 4, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 5, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 4, 4, 0, 4, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 5, 4, 0, 0, 0
		};
	}
}
