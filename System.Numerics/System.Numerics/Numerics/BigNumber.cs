using System;
using System.Buffers;
using System.Globalization;
using System.Text;

namespace System.Numerics
{
	// Token: 0x02000005 RID: 5
	internal static class BigNumber
	{
		// Token: 0x06000026 RID: 38 RVA: 0x00003198 File Offset: 0x00001398
		internal unsafe static char ParseFormatSpecifier(ReadOnlySpan<char> format, out int digits)
		{
			digits = -1;
			if (format.Length == 0)
			{
				return 'R';
			}
			int num = 0;
			char c = (char)(*format[num]);
			if ((c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z'))
			{
				num++;
				int num2 = -1;
				if (num < format.Length && *format[num] >= 48 && *format[num] <= 57)
				{
					num2 = (int)(*format[num++] - 48);
					while (num < format.Length && *format[num] >= 48 && *format[num] <= 57)
					{
						num2 = num2 * 10 + (int)(*format[num++] - 48);
						if (num2 >= 10)
						{
							break;
						}
					}
				}
				if (num >= format.Length || *format[num] == 0)
				{
					digits = num2;
					return c;
				}
			}
			return '\0';
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00003274 File Offset: 0x00001474
		private unsafe static string FormatBigIntegerToHex(bool targetSpan, BigInteger value, char format, int digits, NumberFormatInfo info, Span<char> destination, out int charsWritten, out bool spanSuccess)
		{
			byte[] array = null;
			Span<byte> span = new Span<byte>(stackalloc byte[(UIntPtr)64], 64);
			int num;
			if (!value.TryWriteOrCountBytes(span, out num, false, false))
			{
				span = (array = ArrayPool<byte>.Shared.Rent(num));
				value.TryWriteBytes(span, out num, false, false);
			}
			span = span.Slice(0, num);
			Span<char> span2 = new Span<char>(stackalloc byte[(UIntPtr)256], 128);
			ValueStringBuilder valueStringBuilder = new ValueStringBuilder(span2);
			int i = span.Length - 1;
			if (i > -1)
			{
				bool flag = false;
				byte b = *span[i];
				if (b > 247)
				{
					b -= 240;
					flag = true;
				}
				if (b < 8 || flag)
				{
					valueStringBuilder.Append((b < 10) ? ((char)(b + 48)) : ((format == 'X') ? ((char)((b & 15) - 10 + 65)) : ((char)((b & 15) - 10 + 97))));
					i--;
				}
			}
			if (i > -1)
			{
				Span<char> span3 = valueStringBuilder.AppendSpan((i + 1) * 2);
				int num2 = 0;
				string text = ((format == 'x') ? "0123456789abcdef" : "0123456789ABCDEF");
				while (i > -1)
				{
					byte b2 = *span[i--];
					*span3[num2++] = text[b2 >> 4];
					*span3[num2++] = text[(int)(b2 & 15)];
				}
			}
			if (digits > valueStringBuilder.Length)
			{
				valueStringBuilder.Insert(0, (value._sign >= 0) ? '0' : ((format == 'x') ? 'f' : 'F'), digits - valueStringBuilder.Length);
			}
			if (array != null)
			{
				ArrayPool<byte>.Shared.Return(array, false);
			}
			if (targetSpan)
			{
				spanSuccess = valueStringBuilder.TryCopyTo(destination, out charsWritten);
				return null;
			}
			charsWritten = 0;
			spanSuccess = false;
			return valueStringBuilder.ToString();
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00003440 File Offset: 0x00001640
		internal static string FormatBigInteger(BigInteger value, string format, NumberFormatInfo info)
		{
			int num;
			bool flag;
			return BigNumber.FormatBigInteger(false, value, format, format, info, default(Span<char>), out num, out flag);
		}

		// Token: 0x06000029 RID: 41 RVA: 0x0000346C File Offset: 0x0000166C
		private unsafe static string FormatBigInteger(bool targetSpan, BigInteger value, string formatString, ReadOnlySpan<char> formatSpan, NumberFormatInfo info, Span<char> destination, out int charsWritten, out bool spanSuccess)
		{
			int num = 0;
			char c = BigNumber.ParseFormatSpecifier(formatSpan, out num);
			if (c == 'x' || c == 'X')
			{
				return BigNumber.FormatBigIntegerToHex(targetSpan, value, c, num, info, destination, out charsWritten, out spanSuccess);
			}
			if (value._bits == null)
			{
				if (c == 'g' || c == 'G' || c == 'r' || c == 'R')
				{
					formatSpan = (formatString = ((num > 0) ? string.Format("D{0}", num) : "D"));
				}
				if (targetSpan)
				{
					spanSuccess = value._sign.TryFormat(destination, out charsWritten, formatSpan, info);
					return null;
				}
				charsWritten = 0;
				spanSuccess = false;
				return value._sign.ToString(formatString, info);
			}
			else
			{
				int num2 = value._bits.Length;
				int num3;
				try
				{
					num3 = checked(num2 * 10 / 9 + 2);
				}
				catch (OverflowException ex)
				{
					throw new FormatException("The value is too large to be represented by this format specifier.", ex);
				}
				uint[] array = new uint[num3];
				int num4 = 0;
				int num5 = num2;
				while (--num5 >= 0)
				{
					uint num6 = value._bits[num5];
					for (int i = 0; i < num4; i++)
					{
						ulong num7 = NumericsHelpers.MakeUlong(array[i], num6);
						array[i] = (uint)(num7 % 1000000000UL);
						num6 = (uint)(num7 / 1000000000UL);
					}
					if (num6 != 0U)
					{
						array[num4++] = num6 % 1000000000U;
						num6 /= 1000000000U;
						if (num6 != 0U)
						{
							array[num4++] = num6;
						}
					}
				}
				int num8;
				bool flag;
				char[] array2;
				int num10;
				checked
				{
					try
					{
						num8 = num4 * 9;
					}
					catch (OverflowException ex2)
					{
						throw new FormatException("The value is too large to be represented by this format specifier.", ex2);
					}
					flag = c == 'g' || c == 'G' || c == 'd' || c == 'D' || c == 'r' || c == 'R';
					if (flag)
					{
						if (num > 0 && num > num8)
						{
							num8 = num;
						}
						if (value._sign < 0)
						{
							try
							{
								num8 += info.NegativeSign.Length;
							}
							catch (OverflowException ex3)
							{
								throw new FormatException("The value is too large to be represented by this format specifier.", ex3);
							}
						}
					}
					int num9;
					try
					{
						num9 = num8 + 1;
					}
					catch (OverflowException ex4)
					{
						throw new FormatException("The value is too large to be represented by this format specifier.", ex4);
					}
					array2 = new char[num9];
					num10 = num8;
				}
				for (int j = 0; j < num4 - 1; j++)
				{
					uint num11 = array[j];
					int num12 = 9;
					while (--num12 >= 0)
					{
						array2[--num10] = (char)(48U + num11 % 10U);
						num11 /= 10U;
					}
				}
				for (uint num13 = array[num4 - 1]; num13 != 0U; num13 /= 10U)
				{
					array2[--num10] = (char)(48U + num13 % 10U);
				}
				if (!flag)
				{
					bool flag2 = value._sign < 0;
					int num14 = 29;
					int num15 = num8 - num10;
					Span<char> span = new Span<char>(stackalloc byte[(UIntPtr)256], 128);
					ValueStringBuilder valueStringBuilder = new ValueStringBuilder(span);
					FormatProvider.FormatBigInteger(ref valueStringBuilder, num14, num15, flag2, formatSpan, info, array2, num10);
					if (targetSpan)
					{
						spanSuccess = valueStringBuilder.TryCopyTo(destination, out charsWritten);
						return null;
					}
					charsWritten = 0;
					spanSuccess = false;
					return valueStringBuilder.ToString();
				}
				else
				{
					int num16 = num8 - num10;
					while (num > 0 && num > num16)
					{
						array2[--num10] = '0';
						num--;
					}
					if (value._sign < 0)
					{
						string negativeSign = info.NegativeSign;
						for (int k = info.NegativeSign.Length - 1; k > -1; k--)
						{
							array2[--num10] = info.NegativeSign[k];
						}
					}
					int num17 = num8 - num10;
					if (!targetSpan)
					{
						charsWritten = 0;
						spanSuccess = false;
						return new string(array2, num10, num8 - num10);
					}
					if (new ReadOnlySpan<char>(array2, num10, num8 - num10).TryCopyTo(destination))
					{
						charsWritten = num17;
						spanSuccess = true;
						return null;
					}
					charsWritten = 0;
					spanSuccess = false;
					return null;
				}
			}
		}
	}
}
