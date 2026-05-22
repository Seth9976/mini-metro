using System;
using System.Runtime.InteropServices;
using System.Text;

namespace System.Globalization
{
	// Token: 0x02000007 RID: 7
	internal class FormatProvider
	{
		// Token: 0x0600002F RID: 47 RVA: 0x000038B4 File Offset: 0x00001AB4
		internal unsafe static void FormatBigInteger(ref ValueStringBuilder sb, int precision, int scale, bool sign, ReadOnlySpan<char> format, NumberFormatInfo numberFormatInfo, char[] digits, int startIndex)
		{
			fixed (char[] array = digits)
			{
				char* ptr;
				if (digits == null || array.Length == 0)
				{
					ptr = null;
				}
				else
				{
					ptr = &array[0];
				}
				FormatProvider.Number.NumberBuffer numberBuffer = default(FormatProvider.Number.NumberBuffer);
				numberBuffer.overrideDigits = ptr + startIndex;
				numberBuffer.precision = precision;
				numberBuffer.scale = scale;
				numberBuffer.sign = sign;
				int num;
				char c = FormatProvider.Number.ParseFormatSpecifier(format, out num);
				if (c != '\0')
				{
					FormatProvider.Number.NumberToString(ref sb, ref numberBuffer, c, num, numberFormatInfo, false);
				}
				else
				{
					FormatProvider.Number.NumberToStringFormat(ref sb, ref numberBuffer, format, numberFormatInfo);
				}
			}
		}

		// Token: 0x02000008 RID: 8
		private class Number
		{
			// Token: 0x06000030 RID: 48 RVA: 0x00003934 File Offset: 0x00001B34
			internal unsafe static void Int32ToDecChars(char* buffer, ref int index, uint value, int digits)
			{
				while (--digits >= 0 || value != 0U)
				{
					int num = index - 1;
					index = num;
					buffer[num] = (char)(value % 10U + 48U);
					value /= 10U;
				}
			}

			// Token: 0x06000031 RID: 49 RVA: 0x0000396C File Offset: 0x00001B6C
			internal unsafe static char ParseFormatSpecifier(ReadOnlySpan<char> format, out int digits)
			{
				char c = '\0';
				if (format.Length > 0)
				{
					c = (char)(*format[0]);
					if (c - 'A' <= '\u0019' || c - 'a' <= '\u0019')
					{
						if (format.Length == 1)
						{
							digits = -1;
							return c;
						}
						if (format.Length == 2)
						{
							int num = (int)(*format[1] - 48);
							if (num < 10)
							{
								digits = num;
								return c;
							}
						}
						else if (format.Length == 3)
						{
							int num2 = (int)(*format[1] - 48);
							int num3 = (int)(*format[2] - 48);
							if (num2 < 10 && num3 < 10)
							{
								digits = num2 * 10 + num3;
								return c;
							}
						}
						int num4 = 0;
						int num5 = 1;
						while (num5 < format.Length && *format[num5] - 48 < 10 && num4 < 10)
						{
							num4 = num4 * 10 + (int)(*format[num5++]) - 48;
						}
						if (num5 == format.Length || *format[num5] == 0)
						{
							digits = num4;
							return c;
						}
					}
				}
				digits = -1;
				if (format.Length != 0 && c != '\0')
				{
					return '\0';
				}
				return 'G';
			}

			// Token: 0x06000032 RID: 50 RVA: 0x00003A7C File Offset: 0x00001C7C
			internal unsafe static void NumberToString(ref ValueStringBuilder sb, ref FormatProvider.Number.NumberBuffer number, char format, int nMaxDigits, NumberFormatInfo info, bool isDecimal)
			{
				if (format <= 'P')
				{
					switch (format)
					{
					case 'C':
						break;
					case 'D':
						goto IL_01FB;
					case 'E':
						goto IL_0119;
					case 'F':
						goto IL_00A1;
					case 'G':
						goto IL_0154;
					default:
						if (format == 'N')
						{
							goto IL_00EC;
						}
						if (format != 'P')
						{
							goto IL_01FB;
						}
						goto IL_01C3;
					}
				}
				else
				{
					switch (format)
					{
					case 'c':
						break;
					case 'd':
						goto IL_01FB;
					case 'e':
						goto IL_0119;
					case 'f':
						goto IL_00A1;
					case 'g':
						goto IL_0154;
					default:
						if (format == 'n')
						{
							goto IL_00EC;
						}
						if (format != 'p')
						{
							goto IL_01FB;
						}
						goto IL_01C3;
					}
				}
				int num = ((nMaxDigits >= 0) ? nMaxDigits : info.CurrencyDecimalDigits);
				if (nMaxDigits < 0)
				{
					nMaxDigits = info.CurrencyDecimalDigits;
				}
				FormatProvider.Number.RoundNumber(ref number, number.scale + nMaxDigits);
				FormatProvider.Number.FormatCurrency(ref sb, ref number, num, nMaxDigits, info);
				return;
				IL_00A1:
				if (nMaxDigits < 0)
				{
					num = (nMaxDigits = info.NumberDecimalDigits);
				}
				else
				{
					num = nMaxDigits;
				}
				FormatProvider.Number.RoundNumber(ref number, number.scale + nMaxDigits);
				if (number.sign)
				{
					sb.Append(info.NegativeSign);
				}
				FormatProvider.Number.FormatFixed(ref sb, ref number, num, nMaxDigits, info, null, info.NumberDecimalSeparator, null);
				return;
				IL_00EC:
				if (nMaxDigits < 0)
				{
					num = (nMaxDigits = info.NumberDecimalDigits);
				}
				else
				{
					num = nMaxDigits;
				}
				FormatProvider.Number.RoundNumber(ref number, number.scale + nMaxDigits);
				FormatProvider.Number.FormatNumber(ref sb, ref number, num, nMaxDigits, info);
				return;
				IL_0119:
				if (nMaxDigits < 0)
				{
					num = (nMaxDigits = 6);
				}
				else
				{
					num = nMaxDigits;
				}
				nMaxDigits++;
				FormatProvider.Number.RoundNumber(ref number, nMaxDigits);
				if (number.sign)
				{
					sb.Append(info.NegativeSign);
				}
				FormatProvider.Number.FormatScientific(ref sb, ref number, num, nMaxDigits, info, format);
				return;
				IL_0154:
				bool flag = true;
				if (nMaxDigits < 1)
				{
					if (isDecimal && nMaxDigits == -1)
					{
						num = (nMaxDigits = 29);
						flag = false;
					}
					else
					{
						num = (nMaxDigits = number.precision);
					}
				}
				else
				{
					num = nMaxDigits;
				}
				if (flag)
				{
					FormatProvider.Number.RoundNumber(ref number, nMaxDigits);
				}
				else if (isDecimal && *number.digits == '\0')
				{
					number.sign = false;
				}
				if (number.sign)
				{
					sb.Append(info.NegativeSign);
				}
				FormatProvider.Number.FormatGeneral(ref sb, ref number, num, nMaxDigits, info, format - '\u0002', !flag);
				return;
				IL_01C3:
				if (nMaxDigits < 0)
				{
					num = (nMaxDigits = info.PercentDecimalDigits);
				}
				else
				{
					num = nMaxDigits;
				}
				number.scale += 2;
				FormatProvider.Number.RoundNumber(ref number, number.scale + nMaxDigits);
				FormatProvider.Number.FormatPercent(ref sb, ref number, num, nMaxDigits, info);
				return;
				IL_01FB:
				throw new FormatException("Format specifier was invalid.");
			}

			// Token: 0x06000033 RID: 51 RVA: 0x00003C90 File Offset: 0x00001E90
			private static void FormatCurrency(ref ValueStringBuilder sb, ref FormatProvider.Number.NumberBuffer number, int nMinDigits, int nMaxDigits, NumberFormatInfo info)
			{
				foreach (char c in number.sign ? FormatProvider.Number.s_negCurrencyFormats[info.CurrencyNegativePattern] : FormatProvider.Number.s_posCurrencyFormats[info.CurrencyPositivePattern])
				{
					if (c != '#')
					{
						if (c != '$')
						{
							if (c != '-')
							{
								sb.Append(c);
							}
							else
							{
								sb.Append(info.NegativeSign);
							}
						}
						else
						{
							sb.Append(info.CurrencySymbol);
						}
					}
					else
					{
						FormatProvider.Number.FormatFixed(ref sb, ref number, nMinDigits, nMaxDigits, info, info.CurrencyGroupSizes, info.CurrencyDecimalSeparator, info.CurrencyGroupSeparator);
					}
				}
			}

			// Token: 0x06000034 RID: 52 RVA: 0x00003D34 File Offset: 0x00001F34
			private unsafe static int wcslen(char* s)
			{
				int num = 0;
				while (*(s++) != '\0')
				{
					num++;
				}
				return num;
			}

			// Token: 0x06000035 RID: 53 RVA: 0x00003D54 File Offset: 0x00001F54
			private unsafe static void FormatFixed(ref ValueStringBuilder sb, ref FormatProvider.Number.NumberBuffer number, int nMinDigits, int nMaxDigits, NumberFormatInfo info, int[] groupDigits, string sDecimal, string sGroup)
			{
				int i = number.scale;
				char* ptr = number.digits;
				int num = FormatProvider.Number.wcslen(ptr);
				if (i > 0)
				{
					if (groupDigits != null)
					{
						int num2 = 0;
						int num3 = groupDigits[num2];
						int num4 = groupDigits.Length;
						int num5 = i;
						int length = sGroup.Length;
						int num6 = 0;
						if (num4 != 0)
						{
							while (i > num3)
							{
								num6 = groupDigits[num2];
								if (num6 == 0)
								{
									break;
								}
								num5 += length;
								if (num2 < num4 - 1)
								{
									num2++;
								}
								num3 += groupDigits[num2];
								if (num3 < 0 || num5 < 0)
								{
									throw new ArgumentOutOfRangeException();
								}
							}
							if (num3 == 0)
							{
								num6 = 0;
							}
							else
							{
								num6 = groupDigits[0];
							}
						}
						char* ptr2;
						int num7;
						int num8;
						checked
						{
							ptr2 = stackalloc char[unchecked((UIntPtr)num5) * 2];
							num2 = 0;
							num7 = 0;
							num8 = ((i < num) ? i : num);
						}
						char* ptr3 = ptr2 + num5 - 1;
						for (int j = i - 1; j >= 0; j--)
						{
							*(ptr3--) = ((j < num8) ? ptr[j] : '0');
							if (num6 > 0)
							{
								num7++;
								if (num7 == num6 && j != 0)
								{
									for (int k = length - 1; k >= 0; k--)
									{
										*(ptr3--) = sGroup[k];
									}
									if (num2 < num4 - 1)
									{
										num2++;
										num6 = groupDigits[num2];
									}
									num7 = 0;
								}
							}
						}
						sb.Append(ptr2, num5);
						ptr += num8;
					}
					else
					{
						int num9 = Math.Min(num, i);
						sb.Append(ptr, num9);
						ptr += num9;
						if (i > num)
						{
							sb.Append('0', i - num);
						}
					}
				}
				else
				{
					sb.Append('0');
				}
				if (nMaxDigits > 0)
				{
					sb.Append(sDecimal);
					if (i < 0 && nMaxDigits > 0)
					{
						int num10 = Math.Min(-i, nMaxDigits);
						sb.Append('0', num10);
						i += num10;
						nMaxDigits -= num10;
					}
					while (nMaxDigits > 0)
					{
						sb.Append((*ptr != '\0') ? (*(ptr++)) : '0');
						nMaxDigits--;
					}
				}
			}

			// Token: 0x06000036 RID: 54 RVA: 0x00003F28 File Offset: 0x00002128
			private static void FormatNumber(ref ValueStringBuilder sb, ref FormatProvider.Number.NumberBuffer number, int nMinDigits, int nMaxDigits, NumberFormatInfo info)
			{
				foreach (char c in number.sign ? FormatProvider.Number.s_negNumberFormats[info.NumberNegativePattern] : FormatProvider.Number.s_posNumberFormat)
				{
					if (c != '#')
					{
						if (c != '-')
						{
							sb.Append(c);
						}
						else
						{
							sb.Append(info.NegativeSign);
						}
					}
					else
					{
						FormatProvider.Number.FormatFixed(ref sb, ref number, nMinDigits, nMaxDigits, info, info.NumberGroupSizes, info.NumberDecimalSeparator, info.NumberGroupSeparator);
					}
				}
			}

			// Token: 0x06000037 RID: 55 RVA: 0x00003FB0 File Offset: 0x000021B0
			private unsafe static void FormatScientific(ref ValueStringBuilder sb, ref FormatProvider.Number.NumberBuffer number, int nMinDigits, int nMaxDigits, NumberFormatInfo info, char expChar)
			{
				char* digits = number.digits;
				sb.Append((*digits != '\0') ? (*(digits++)) : '0');
				if (nMaxDigits != 1)
				{
					sb.Append(info.NumberDecimalSeparator);
				}
				while (--nMaxDigits > 0)
				{
					sb.Append((*digits != '\0') ? (*(digits++)) : '0');
				}
				int num = ((*number.digits == '\0') ? 0 : (number.scale - 1));
				FormatProvider.Number.FormatExponent(ref sb, info, num, expChar, 3, true);
			}

			// Token: 0x06000038 RID: 56 RVA: 0x0000402C File Offset: 0x0000222C
			private unsafe static void FormatExponent(ref ValueStringBuilder sb, NumberFormatInfo info, int value, char expChar, int minDigits, bool positiveSign)
			{
				sb.Append(expChar);
				if (value < 0)
				{
					sb.Append(info.NegativeSign);
					value = -value;
				}
				else if (positiveSign)
				{
					sb.Append(info.PositiveSign);
				}
				char* ptr = stackalloc char[(UIntPtr)22];
				int num = 10;
				FormatProvider.Number.Int32ToDecChars(ptr, ref num, (uint)value, minDigits);
				int num2 = 10 - num;
				while (--num2 >= 0)
				{
					sb.Append(ptr[(IntPtr)(num++) * 2]);
				}
			}

			// Token: 0x06000039 RID: 57 RVA: 0x0000409C File Offset: 0x0000229C
			private unsafe static void FormatGeneral(ref ValueStringBuilder sb, ref FormatProvider.Number.NumberBuffer number, int nMinDigits, int nMaxDigits, NumberFormatInfo info, char expChar, bool bSuppressScientific)
			{
				int i = number.scale;
				bool flag = false;
				if (!bSuppressScientific && (i > nMaxDigits || i < -3))
				{
					i = 1;
					flag = true;
				}
				char* digits = number.digits;
				if (i > 0)
				{
					do
					{
						sb.Append((*digits != '\0') ? (*(digits++)) : '0');
					}
					while (--i > 0);
				}
				else
				{
					sb.Append('0');
				}
				if (*digits != '\0' || i < 0)
				{
					sb.Append(info.NumberDecimalSeparator);
					while (i < 0)
					{
						sb.Append('0');
						i++;
					}
					while (*digits != '\0')
					{
						sb.Append(*(digits++));
					}
				}
				if (flag)
				{
					FormatProvider.Number.FormatExponent(ref sb, info, number.scale - 1, expChar, 2, true);
				}
			}

			// Token: 0x0600003A RID: 58 RVA: 0x00004144 File Offset: 0x00002344
			private static void FormatPercent(ref ValueStringBuilder sb, ref FormatProvider.Number.NumberBuffer number, int nMinDigits, int nMaxDigits, NumberFormatInfo info)
			{
				foreach (char c in number.sign ? FormatProvider.Number.s_negPercentFormats[info.PercentNegativePattern] : FormatProvider.Number.s_posPercentFormats[info.PercentPositivePattern])
				{
					if (c != '#')
					{
						if (c != '%')
						{
							if (c != '-')
							{
								sb.Append(c);
							}
							else
							{
								sb.Append(info.NegativeSign);
							}
						}
						else
						{
							sb.Append(info.PercentSymbol);
						}
					}
					else
					{
						FormatProvider.Number.FormatFixed(ref sb, ref number, nMinDigits, nMaxDigits, info, info.PercentGroupSizes, info.PercentDecimalSeparator, info.PercentGroupSeparator);
					}
				}
			}

			// Token: 0x0600003B RID: 59 RVA: 0x000041E8 File Offset: 0x000023E8
			private unsafe static void RoundNumber(ref FormatProvider.Number.NumberBuffer number, int pos)
			{
				char* digits = number.digits;
				int num = 0;
				while (num < pos && digits[num] != '\0')
				{
					num++;
				}
				if (num == pos && digits[num] >= '5')
				{
					while (num > 0 && digits[num - 1] == '9')
					{
						num--;
					}
					if (num > 0)
					{
						char* ptr = digits + (num - 1);
						*ptr += '\u0001';
					}
					else
					{
						number.scale++;
						*digits = '1';
						num = 1;
					}
				}
				else
				{
					while (num > 0 && digits[num - 1] == '0')
					{
						num--;
					}
				}
				if (num == 0)
				{
					number.scale = 0;
					number.sign = false;
				}
				digits[num] = '\0';
			}

			// Token: 0x0600003C RID: 60 RVA: 0x0000428C File Offset: 0x0000248C
			private unsafe static int FindSection(ReadOnlySpan<char> format, int section)
			{
				if (section == 0)
				{
					return 0;
				}
				fixed (char* reference = MemoryMarshal.GetReference<char>(format))
				{
					char* ptr = reference;
					int i = 0;
					while (i < format.Length)
					{
						char c2;
						char c = (c2 = ptr[(IntPtr)(i++) * 2]);
						if (c2 <= '"')
						{
							if (c2 == '\0')
							{
								return 0;
							}
							if (c2 != '"')
							{
								continue;
							}
						}
						else if (c2 != '\'')
						{
							if (c2 != ';')
							{
								if (c2 != '\\')
								{
									continue;
								}
								if (i < format.Length && ptr[i] != '\0')
								{
									i++;
									continue;
								}
								continue;
							}
							else
							{
								if (--section != 0)
								{
									continue;
								}
								if (i < format.Length && ptr[i] != '\0' && ptr[i] != ';')
								{
									return i;
								}
								return 0;
							}
						}
						while (i < format.Length && ptr[i] != '\0')
						{
							if (ptr[(IntPtr)(i++) * 2] == c)
							{
								break;
							}
						}
					}
					return 0;
				}
			}

			// Token: 0x0600003D RID: 61 RVA: 0x00004358 File Offset: 0x00002558
			internal unsafe static void NumberToStringFormat(ref ValueStringBuilder sb, ref FormatProvider.Number.NumberBuffer number, ReadOnlySpan<char> format, NumberFormatInfo info)
			{
				int num = 0;
				char* digits = number.digits;
				int num2 = FormatProvider.Number.FindSection(format, (*digits == '\0') ? 2 : (number.sign ? 1 : 0));
				int num3;
				int num4;
				int num5;
				int num6;
				bool flag;
				bool flag2;
				int i;
				for (;;)
				{
					num3 = 0;
					num4 = -1;
					num5 = int.MaxValue;
					num6 = 0;
					flag = false;
					int num7 = -1;
					flag2 = false;
					int num8 = 0;
					i = num2;
					fixed (char* ptr = MemoryMarshal.GetReference<char>(format))
					{
						char* ptr2 = ptr;
						char c;
						while (i < format.Length && (c = ptr2[(IntPtr)(i++) * 2]) != '\0' && c != ';')
						{
							if (c <= 'E')
							{
								switch (c)
								{
								case '"':
								case '\'':
									while (i < format.Length && ptr2[i] != '\0')
									{
										if (ptr2[(IntPtr)(i++) * 2] == c)
										{
											break;
										}
									}
									continue;
								case '#':
									num3++;
									continue;
								case '$':
								case '&':
									continue;
								case '%':
									num8 += 2;
									continue;
								default:
									switch (c)
									{
									case ',':
										if (num3 > 0 && num4 < 0)
										{
											if (num7 >= 0)
											{
												if (num7 == num3)
												{
													num++;
													continue;
												}
												flag2 = true;
											}
											num7 = num3;
											num = 1;
											continue;
										}
										continue;
									case '-':
									case '/':
										continue;
									case '.':
										if (num4 < 0)
										{
											num4 = num3;
											continue;
										}
										continue;
									case '0':
										if (num5 == 2147483647)
										{
											num5 = num3;
										}
										num3++;
										num6 = num3;
										continue;
									default:
										if (c != 'E')
										{
											continue;
										}
										break;
									}
									break;
								}
							}
							else if (c != '\\')
							{
								if (c != 'e')
								{
									if (c != '‰')
									{
										continue;
									}
									num8 += 3;
									continue;
								}
							}
							else
							{
								if (i < format.Length && ptr2[i] != '\0')
								{
									i++;
									continue;
								}
								continue;
							}
							if ((i < format.Length && ptr2[i] == '0') || (i + 1 < format.Length && (ptr2[i] == '+' || ptr2[i] == '-') && ptr2[i + 1] == '0'))
							{
								while (++i < format.Length && ptr2[i] == '0')
								{
								}
								flag = true;
							}
						}
					}
					if (num4 < 0)
					{
						num4 = num3;
					}
					if (num7 >= 0)
					{
						if (num7 == num4)
						{
							num8 -= num * 3;
						}
						else
						{
							flag2 = true;
						}
					}
					if (*digits == '\0')
					{
						break;
					}
					number.scale += num8;
					int num9 = (flag ? num3 : (number.scale + num3 - num4));
					FormatProvider.Number.RoundNumber(ref number, num9);
					if (*digits != '\0')
					{
						goto IL_029E;
					}
					i = FormatProvider.Number.FindSection(format, 2);
					if (i == num2)
					{
						goto IL_029E;
					}
					num2 = i;
				}
				number.sign = false;
				number.scale = 0;
				IL_029E:
				num5 = ((num5 < num4) ? (num4 - num5) : 0);
				num6 = ((num6 > num4) ? (num4 - num6) : 0);
				int num10;
				int j;
				if (flag)
				{
					num10 = num4;
					j = 0;
				}
				else
				{
					num10 = ((number.scale > num4) ? number.scale : num4);
					j = number.scale - num4;
				}
				i = num2;
				Span<int> span = new Span<int>(stackalloc byte[(UIntPtr)16], 4);
				int num11 = -1;
				if (flag2 && info.NumberGroupSeparator.Length > 0)
				{
					int[] numberGroupSizes = info.NumberGroupSizes;
					int num12 = 0;
					int num13 = 0;
					int num14 = numberGroupSizes.Length;
					if (num14 != 0)
					{
						num13 = numberGroupSizes[num12];
					}
					int num15 = num13;
					int num16 = num10 + ((j < 0) ? j : 0);
					int num17 = ((num5 > num16) ? num5 : num16);
					while (num17 > num13 && num15 != 0)
					{
						num11++;
						if (num11 >= span.Length)
						{
							int[] array = new int[span.Length * 2];
							span.CopyTo(array);
							span = array;
						}
						*span[num11] = num13;
						if (num12 < num14 - 1)
						{
							num12++;
							num15 = numberGroupSizes[num12];
						}
						num13 += num15;
					}
				}
				if (number.sign && num2 == 0)
				{
					sb.Append(info.NegativeSign);
				}
				bool flag3 = false;
				fixed (char* ptr = MemoryMarshal.GetReference<char>(format))
				{
					char* ptr3 = ptr;
					char* ptr4 = digits;
					char c;
					while (i < format.Length && (c = ptr3[(IntPtr)(i++) * 2]) != '\0' && c != ';')
					{
						if (j > 0)
						{
							if (c == '#' || c == '.' || c == '0')
							{
								while (j > 0)
								{
									sb.Append((*ptr4 != '\0') ? (*(ptr4++)) : '0');
									if (flag2 && num10 > 1 && num11 >= 0 && num10 == *span[num11] + 1)
									{
										sb.Append(info.NumberGroupSeparator);
										num11--;
									}
									num10--;
									j--;
								}
							}
						}
						if (c <= 'E')
						{
							switch (c)
							{
							case '"':
							case '\'':
								while (i < format.Length && ptr3[i] != '\0' && ptr3[i] != c)
								{
									sb.Append(ptr3[(IntPtr)(i++) * 2]);
								}
								if (i < format.Length && ptr3[i] != '\0')
								{
									i++;
									continue;
								}
								continue;
							case '#':
								break;
							case '$':
							case '&':
								goto IL_0786;
							case '%':
								sb.Append(info.PercentSymbol);
								continue;
							default:
								switch (c)
								{
								case ',':
									continue;
								case '-':
								case '/':
									goto IL_0786;
								case '.':
									if (num10 == 0 && !flag3 && (num6 < 0 || (num4 < num3 && *ptr4 != '\0')))
									{
										sb.Append(info.NumberDecimalSeparator);
										flag3 = true;
										continue;
									}
									continue;
								case '0':
									break;
								default:
									if (c != 'E')
									{
										goto IL_0786;
									}
									goto IL_0631;
								}
								break;
							}
							if (j < 0)
							{
								j++;
								c = ((num10 <= num5) ? '0' : '\0');
							}
							else
							{
								c = ((*ptr4 != '\0') ? (*(ptr4++)) : ((num10 > num6) ? '0' : '\0'));
							}
							if (c != '\0')
							{
								sb.Append(c);
								if (flag2 && num10 > 1 && num11 >= 0 && num10 == *span[num11] + 1)
								{
									sb.Append(info.NumberGroupSeparator);
									num11--;
								}
							}
							num10--;
							continue;
						}
						if (c != '\\')
						{
							if (c != 'e')
							{
								if (c != '‰')
								{
									goto IL_0786;
								}
								sb.Append(info.PerMilleSymbol);
								continue;
							}
						}
						else
						{
							if (i < format.Length && ptr3[i] != '\0')
							{
								sb.Append(ptr3[(IntPtr)(i++) * 2]);
								continue;
							}
							continue;
						}
						IL_0631:
						bool flag4 = false;
						int num18 = 0;
						if (flag)
						{
							if (i < format.Length && ptr3[i] == '0')
							{
								num18++;
							}
							else if (i + 1 < format.Length && ptr3[i] == '+' && ptr3[i + 1] == '0')
							{
								flag4 = true;
							}
							else if (i + 1 >= format.Length || ptr3[i] != '-' || ptr3[i + 1] != '0')
							{
								sb.Append(c);
								continue;
							}
							while (++i < format.Length && ptr3[i] == '0')
							{
								num18++;
							}
							if (num18 > 10)
							{
								num18 = 10;
							}
							int num19 = ((*digits == '\0') ? 0 : (number.scale - num4));
							FormatProvider.Number.FormatExponent(ref sb, info, num19, c, num18, flag4);
							flag = false;
							continue;
						}
						sb.Append(c);
						if (i < format.Length)
						{
							if (ptr3[i] == '+' || ptr3[i] == '-')
							{
								sb.Append(ptr3[(IntPtr)(i++) * 2]);
							}
							while (i < format.Length)
							{
								if (ptr3[i] != '0')
								{
									break;
								}
								sb.Append(ptr3[(IntPtr)(i++) * 2]);
							}
							continue;
						}
						continue;
						IL_0786:
						sb.Append(c);
					}
				}
			}

			// Token: 0x04000010 RID: 16
			private static string[] s_posCurrencyFormats = new string[] { "$#", "#$", "$ #", "# $" };

			// Token: 0x04000011 RID: 17
			private static string[] s_negCurrencyFormats = new string[]
			{
				"($#)", "-$#", "$-#", "$#-", "(#$)", "-#$", "#-$", "#$-", "-# $", "-$ #",
				"# $-", "$ #-", "$ -#", "#- $", "($ #)", "(# $)"
			};

			// Token: 0x04000012 RID: 18
			private static string[] s_posPercentFormats = new string[] { "# %", "#%", "%#", "% #" };

			// Token: 0x04000013 RID: 19
			private static string[] s_negPercentFormats = new string[]
			{
				"-# %", "-#%", "-%#", "%-#", "%#-", "#-%", "#%-", "-% #", "# %-", "% #-",
				"% -#", "#- %"
			};

			// Token: 0x04000014 RID: 20
			private static string[] s_negNumberFormats = new string[] { "(#)", "-#", "- #", "#-", "# -" };

			// Token: 0x04000015 RID: 21
			private static string s_posNumberFormat = "#";

			// Token: 0x02000009 RID: 9
			internal struct NumberBuffer
			{
				// Token: 0x17000002 RID: 2
				// (get) Token: 0x0600003F RID: 63 RVA: 0x00004CC2 File Offset: 0x00002EC2
				public unsafe char* digits
				{
					get
					{
						return this.overrideDigits;
					}
				}

				// Token: 0x04000016 RID: 22
				public int precision;

				// Token: 0x04000017 RID: 23
				public int scale;

				// Token: 0x04000018 RID: 24
				public bool sign;

				// Token: 0x04000019 RID: 25
				public unsafe char* overrideDigits;
			}
		}
	}
}
