using System;
using System.Runtime.CompilerServices;

namespace System
{
	// Token: 0x02000128 RID: 296
	internal static class ParseNumbers
	{
		// Token: 0x060009EE RID: 2542 RVA: 0x0002E150 File Offset: 0x0002C350
		public static long StringToLong(ReadOnlySpan<char> s, int radix, int flags)
		{
			int num = 0;
			return ParseNumbers.StringToLong(s, radix, flags, ref num);
		}

		// Token: 0x060009EF RID: 2543 RVA: 0x0002E16C File Offset: 0x0002C36C
		public unsafe static long StringToLong(ReadOnlySpan<char> s, int radix, int flags, ref int currPos)
		{
			int num = currPos;
			int num2 = ((-1 == radix) ? 10 : radix);
			if (num2 != 2 && num2 != 10 && num2 != 8 && num2 != 16)
			{
				throw new ArgumentException("Invalid Base.", "radix");
			}
			int length = s.Length;
			if (num < 0 || num >= length)
			{
				throw new ArgumentOutOfRangeException("Index was out of range. Must be non-negative and less than the size of the collection.");
			}
			if ((flags & 4096) == 0 && (flags & 8192) == 0)
			{
				ParseNumbers.EatWhiteSpace(s, ref num);
				if (num == length)
				{
					throw new FormatException("Input string was either empty or contained only whitespace.");
				}
			}
			int num3 = 1;
			if (*s[num] == 45)
			{
				if (num2 != 10)
				{
					throw new ArgumentException("String cannot contain a minus sign if the base is not 10.");
				}
				if ((flags & 512) != 0)
				{
					throw new OverflowException("The string was being parsed as an unsigned number and could not have a negative sign.");
				}
				num3 = -1;
				num++;
			}
			else if (*s[num] == 43)
			{
				num++;
			}
			if ((radix == -1 || radix == 16) && num + 1 < length && *s[num] == 48 && (*s[num + 1] == 120 || *s[num + 1] == 88))
			{
				num2 = 16;
				num += 2;
			}
			int num4 = num;
			long num5 = ParseNumbers.GrabLongs(num2, s, ref num, (flags & 512) != 0);
			if (num == num4)
			{
				throw new FormatException("Could not find any recognizable digits.");
			}
			if ((flags & 4096) != 0 && num < length)
			{
				throw new FormatException("Additional non-parsable characters are at the end of the string.");
			}
			currPos = num;
			if (num5 == -9223372036854775808L && num3 == 1 && num2 == 10 && (flags & 512) == 0)
			{
				throw new OverflowException("Value was either too large or too small for an Int64.");
			}
			if (num2 == 10)
			{
				num5 *= (long)num3;
			}
			return num5;
		}

		// Token: 0x060009F0 RID: 2544 RVA: 0x0002E2F4 File Offset: 0x0002C4F4
		public static int StringToInt(ReadOnlySpan<char> s, int radix, int flags)
		{
			int num = 0;
			return ParseNumbers.StringToInt(s, radix, flags, ref num);
		}

		// Token: 0x060009F1 RID: 2545 RVA: 0x0002E310 File Offset: 0x0002C510
		public unsafe static int StringToInt(ReadOnlySpan<char> s, int radix, int flags, ref int currPos)
		{
			int num = currPos;
			int num2 = ((-1 == radix) ? 10 : radix);
			if (num2 != 2 && num2 != 10 && num2 != 8 && num2 != 16)
			{
				throw new ArgumentException("Invalid Base.", "radix");
			}
			int length = s.Length;
			if (num < 0 || num >= length)
			{
				throw new ArgumentOutOfRangeException("Index was out of range. Must be non-negative and less than the size of the collection.");
			}
			if ((flags & 4096) == 0 && (flags & 8192) == 0)
			{
				ParseNumbers.EatWhiteSpace(s, ref num);
				if (num == length)
				{
					throw new FormatException("Input string was either empty or contained only whitespace.");
				}
			}
			int num3 = 1;
			if (*s[num] == 45)
			{
				if (num2 != 10)
				{
					throw new ArgumentException("String cannot contain a minus sign if the base is not 10.");
				}
				if ((flags & 512) != 0)
				{
					throw new OverflowException("The string was being parsed as an unsigned number and could not have a negative sign.");
				}
				num3 = -1;
				num++;
			}
			else if (*s[num] == 43)
			{
				num++;
			}
			if ((radix == -1 || radix == 16) && num + 1 < length && *s[num] == 48 && (*s[num + 1] == 120 || *s[num + 1] == 88))
			{
				num2 = 16;
				num += 2;
			}
			int num4 = num;
			int num5 = ParseNumbers.GrabInts(num2, s, ref num, (flags & 512) != 0);
			if (num == num4)
			{
				throw new FormatException("Could not find any recognizable digits.");
			}
			if ((flags & 4096) != 0 && num < length)
			{
				throw new FormatException("Additional non-parsable characters are at the end of the string.");
			}
			currPos = num;
			if ((flags & 1024) != 0)
			{
				if (num5 > 255)
				{
					throw new OverflowException("Value was either too large or too small for a signed byte.");
				}
			}
			else if ((flags & 2048) != 0)
			{
				if (num5 > 65535)
				{
					throw new OverflowException("Value was either too large or too small for an Int16.");
				}
			}
			else if (num5 == -2147483648 && num3 == 1 && num2 == 10 && (flags & 512) == 0)
			{
				throw new OverflowException("Value was either too large or too small for an Int32.");
			}
			if (num2 == 10)
			{
				num5 *= num3;
			}
			return num5;
		}

		// Token: 0x060009F2 RID: 2546 RVA: 0x0002E4D0 File Offset: 0x0002C6D0
		public unsafe static string IntToString(int n, int radix, int width, char paddingChar, int flags)
		{
			Span<char> span = new Span<char>(stackalloc byte[(UIntPtr)132], 66);
			if (radix < 2 || radix > 36)
			{
				throw new ArgumentException("Invalid Base.", "radix");
			}
			bool flag = false;
			uint num;
			if (n < 0)
			{
				flag = true;
				num = (uint)((10 == radix) ? (-(uint)n) : n);
			}
			else
			{
				num = (uint)n;
			}
			if ((flags & 64) != 0)
			{
				num &= 255U;
			}
			else if ((flags & 128) != 0)
			{
				num &= 65535U;
			}
			int num2;
			if (num == 0U)
			{
				*span[0] = '0';
				num2 = 1;
			}
			else
			{
				num2 = 0;
				for (int i = 0; i < span.Length; i++)
				{
					uint num3 = num / (uint)radix;
					uint num4 = num - num3 * (uint)radix;
					num = num3;
					*span[i] = ((num4 < 10U) ? ((char)(num4 + 48U)) : ((char)(num4 + 97U - 10U)));
					if (num == 0U)
					{
						num2 = i + 1;
						break;
					}
				}
			}
			if (radix != 10 && (flags & 32) != 0)
			{
				if (16 == radix)
				{
					*span[num2++] = 'x';
					*span[num2++] = '0';
				}
				else if (8 == radix)
				{
					*span[num2++] = '0';
				}
			}
			if (10 == radix)
			{
				if (flag)
				{
					*span[num2++] = '-';
				}
				else if ((flags & 16) != 0)
				{
					*span[num2++] = '+';
				}
				else if ((flags & 8) != 0)
				{
					*span[num2++] = ' ';
				}
			}
			string text = string.FastAllocateString(Math.Max(width, num2));
			fixed (string text2 = text)
			{
				char* ptr = text2;
				if (ptr != null)
				{
					ptr += RuntimeHelpers.OffsetToStringData / 2;
				}
				char* ptr2 = ptr;
				int num5 = text.Length - num2;
				if ((flags & 1) != 0)
				{
					for (int j = 0; j < num5; j++)
					{
						*(ptr2++) = paddingChar;
					}
					for (int k = 0; k < num2; k++)
					{
						*(ptr2++) = *span[num2 - k - 1];
					}
				}
				else
				{
					for (int l = 0; l < num2; l++)
					{
						*(ptr2++) = *span[num2 - l - 1];
					}
					for (int m = 0; m < num5; m++)
					{
						*(ptr2++) = paddingChar;
					}
				}
			}
			return text;
		}

		// Token: 0x060009F3 RID: 2547 RVA: 0x0002E6F0 File Offset: 0x0002C8F0
		private unsafe static void EatWhiteSpace(ReadOnlySpan<char> s, ref int i)
		{
			int num = i;
			while (num < s.Length && char.IsWhiteSpace((char)(*s[num])))
			{
				num++;
			}
			i = num;
		}

		// Token: 0x060009F4 RID: 2548 RVA: 0x0002E724 File Offset: 0x0002C924
		private unsafe static long GrabLongs(int radix, ReadOnlySpan<char> s, ref int i, bool isUnsigned)
		{
			ulong num = 0UL;
			if (radix == 10 && !isUnsigned)
			{
				ulong num2 = 922337203685477580UL;
				int num3;
				while (i < s.Length && ParseNumbers.IsDigit((char)(*s[i]), radix, out num3))
				{
					if (num > num2 || num < 0UL)
					{
						ParseNumbers.ThrowOverflowInt64Exception();
					}
					num = num * (ulong)((long)radix) + (ulong)((long)num3);
					i++;
				}
				if (num < 0UL && num != 9223372036854775808UL)
				{
					ParseNumbers.ThrowOverflowInt64Exception();
				}
			}
			else
			{
				ulong num2 = ((radix == 10) ? 1844674407370955161UL : ((radix == 16) ? 1152921504606846975UL : ((radix == 8) ? 2305843009213693951UL : 9223372036854775807UL)));
				int num4;
				while (i < s.Length && ParseNumbers.IsDigit((char)(*s[i]), radix, out num4))
				{
					if (num > num2)
					{
						ParseNumbers.ThrowOverflowUInt64Exception();
					}
					ulong num5 = num * (ulong)((long)radix) + (ulong)((long)num4);
					if (num5 < num)
					{
						ParseNumbers.ThrowOverflowUInt64Exception();
					}
					num = num5;
					i++;
				}
			}
			return (long)num;
		}

		// Token: 0x060009F5 RID: 2549 RVA: 0x0002E81C File Offset: 0x0002CA1C
		private unsafe static int GrabInts(int radix, ReadOnlySpan<char> s, ref int i, bool isUnsigned)
		{
			uint num = 0U;
			if (radix == 10 && !isUnsigned)
			{
				uint num2 = 214748364U;
				int num3;
				while (i < s.Length && ParseNumbers.IsDigit((char)(*s[i]), radix, out num3))
				{
					if (num > num2 || num < 0U)
					{
						ParseNumbers.ThrowOverflowInt32Exception();
					}
					num = num * (uint)radix + (uint)num3;
					i++;
				}
				if (num < 0U && num != 2147483648U)
				{
					ParseNumbers.ThrowOverflowInt32Exception();
				}
			}
			else
			{
				uint num2 = ((radix == 10) ? 429496729U : ((radix == 16) ? 268435455U : ((radix == 8) ? 536870911U : 2147483647U)));
				int num4;
				while (i < s.Length && ParseNumbers.IsDigit((char)(*s[i]), radix, out num4))
				{
					if (num > num2)
					{
						throw new OverflowException("Value was either too large or too small for a UInt32.");
					}
					uint num5 = num * (uint)radix + (uint)num4;
					if (num5 < num)
					{
						ParseNumbers.ThrowOverflowUInt32Exception();
					}
					num = num5;
					i++;
				}
			}
			return (int)num;
		}

		// Token: 0x060009F6 RID: 2550 RVA: 0x0001B0D5 File Offset: 0x000192D5
		private static void ThrowOverflowInt32Exception()
		{
			throw new OverflowException("Value was either too large or too small for an Int32.");
		}

		// Token: 0x060009F7 RID: 2551 RVA: 0x0001B0ED File Offset: 0x000192ED
		private static void ThrowOverflowInt64Exception()
		{
			throw new OverflowException("Value was either too large or too small for an Int64.");
		}

		// Token: 0x060009F8 RID: 2552 RVA: 0x0001B0E1 File Offset: 0x000192E1
		private static void ThrowOverflowUInt32Exception()
		{
			throw new OverflowException("Value was either too large or too small for a UInt32.");
		}

		// Token: 0x060009F9 RID: 2553 RVA: 0x0001B0F9 File Offset: 0x000192F9
		private static void ThrowOverflowUInt64Exception()
		{
			throw new OverflowException("Value was either too large or too small for a UInt64.");
		}

		// Token: 0x060009FA RID: 2554 RVA: 0x0002E8F8 File Offset: 0x0002CAF8
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static bool IsDigit(char c, int radix, out int result)
		{
			int num;
			if (c - '0' <= '\t')
			{
				num = (result = (int)(c - '0'));
			}
			else if (c - 'A' <= '\u0019')
			{
				num = (result = (int)(c - 'A' + '\n'));
			}
			else
			{
				if (c - 'a' > '\u0019')
				{
					result = -1;
					return false;
				}
				num = (result = (int)(c - 'a' + '\n'));
			}
			return num < radix;
		}
	}
}
