using System;
using System.Globalization;
using System.Text;

namespace StringLeakTest
{
	// Token: 0x02000384 RID: 900
	public static class StringBuilderExtensions
	{
		// Token: 0x060024EC RID: 9452 RVA: 0x000E418B File Offset: 0x000E238B
		public static StringBuilder ConcatFormat<A>(this StringBuilder string_builder, string format_string, A arg1) where A : IConvertible
		{
			return string_builder.ConcatFormat(format_string, arg1, 0, 0, 0, 0);
		}

		// Token: 0x060024ED RID: 9453 RVA: 0x000E4199 File Offset: 0x000E2399
		public static StringBuilder ConcatFormat<A, B>(this StringBuilder string_builder, string format_string, A arg1, B arg2) where A : IConvertible where B : IConvertible
		{
			return string_builder.ConcatFormat(format_string, arg1, arg2, 0, 0, 0);
		}

		// Token: 0x060024EE RID: 9454 RVA: 0x000E41A7 File Offset: 0x000E23A7
		public static StringBuilder ConcatFormat<A, B, C>(this StringBuilder string_builder, string format_string, A arg1, B arg2, C arg3) where A : IConvertible where B : IConvertible where C : IConvertible
		{
			return string_builder.ConcatFormat(format_string, arg1, arg2, arg3, 0, 0);
		}

		// Token: 0x060024EF RID: 9455 RVA: 0x000E41B8 File Offset: 0x000E23B8
		public static StringBuilder ConcatFormat<A, B, C, D, E>(this StringBuilder string_builder, string format_string, A arg1, B arg2, C arg3, D arg4, E arg5) where A : IConvertible where B : IConvertible where C : IConvertible where D : IConvertible where E : IConvertible
		{
			int num = 0;
			for (int i = 0; i < format_string.Length; i++)
			{
				if (format_string[i] == '{')
				{
					if (num < i)
					{
						string_builder.Append(format_string, num, i - num);
					}
					uint num2 = 10U;
					uint num3 = 0U;
					uint num4 = 5U;
					i++;
					char c = format_string[i];
					if (c == '{')
					{
						string_builder.Append('{');
						i++;
					}
					else
					{
						i++;
						if (format_string[i] == ':')
						{
							i++;
							while (format_string[i] == '0')
							{
								i++;
								num3 += 1U;
							}
							if (format_string[i] == 'X')
							{
								i++;
								num2 = 16U;
								if (format_string[i] >= '0' && format_string[i] <= '9')
								{
									num3 = (uint)(format_string[i] - '0');
									i++;
								}
							}
							else if (format_string[i] == '.')
							{
								i++;
								num4 = 0U;
								while (format_string[i] == '0')
								{
									i++;
									num4 += 1U;
								}
							}
						}
						while (format_string[i] != '}')
						{
							i++;
						}
						switch (c)
						{
						case '0':
							string_builder.ConcatFormatValue(arg1, num3, num2, num4);
							break;
						case '1':
							string_builder.ConcatFormatValue(arg2, num3, num2, num4);
							break;
						case '2':
							string_builder.ConcatFormatValue(arg3, num3, num2, num4);
							break;
						case '3':
							string_builder.ConcatFormatValue(arg4, num3, num2, num4);
							break;
						case '4':
							string_builder.ConcatFormatValue(arg5, num3, num2, num4);
							break;
						}
					}
					num = i + 1;
				}
			}
			if (num < format_string.Length)
			{
				string_builder.Append(format_string, num, format_string.Length - num);
			}
			return string_builder;
		}

		// Token: 0x060024F0 RID: 9456 RVA: 0x000E4348 File Offset: 0x000E2548
		private static void ConcatFormatValue<T>(this StringBuilder string_builder, T arg, uint padding, uint base_value, uint decimal_places) where T : IConvertible
		{
			TypeCode typeCode = arg.GetTypeCode();
			switch (typeCode)
			{
			case TypeCode.Int32:
				string_builder.Concat(arg.ToInt32(NumberFormatInfo.CurrentInfo), padding, '0', base_value);
				return;
			case TypeCode.UInt32:
				string_builder.Concat(arg.ToUInt32(NumberFormatInfo.CurrentInfo), padding, '0', base_value);
				return;
			case TypeCode.Int64:
			case TypeCode.UInt64:
				break;
			case TypeCode.Single:
				string_builder.Concat(arg.ToSingle(NumberFormatInfo.CurrentInfo), decimal_places, padding, '0');
				return;
			default:
				if (typeCode != TypeCode.String)
				{
					return;
				}
				string_builder.Append(Convert.ToString(arg));
				break;
			}
		}

		// Token: 0x060024F1 RID: 9457 RVA: 0x000E43F4 File Offset: 0x000E25F4
		public static StringBuilder Concat(this StringBuilder string_builder, uint uint_val, uint pad_amount, char pad_char, uint base_val)
		{
			uint num = 0U;
			uint num2 = uint_val;
			do
			{
				num2 /= base_val;
				num += 1U;
			}
			while (num2 > 0U);
			string_builder.Append(pad_char, (int)Math.Max(pad_amount, num));
			int num3 = string_builder.Length;
			while (num > 0U)
			{
				num3--;
				string_builder[num3] = StringBuilderExtensions.ms_digits[(int)(uint_val % base_val)];
				uint_val /= base_val;
				num -= 1U;
			}
			return string_builder;
		}

		// Token: 0x060024F2 RID: 9458 RVA: 0x000E444E File Offset: 0x000E264E
		public static StringBuilder Concat(this StringBuilder string_builder, uint uint_val)
		{
			string_builder.Concat(uint_val, 0U, StringBuilderExtensions.ms_default_pad_char, 10U);
			return string_builder;
		}

		// Token: 0x060024F3 RID: 9459 RVA: 0x000E4461 File Offset: 0x000E2661
		public static StringBuilder Concat(this StringBuilder string_builder, uint uint_val, uint pad_amount)
		{
			string_builder.Concat(uint_val, pad_amount, StringBuilderExtensions.ms_default_pad_char, 10U);
			return string_builder;
		}

		// Token: 0x060024F4 RID: 9460 RVA: 0x000E4474 File Offset: 0x000E2674
		public static StringBuilder Concat(this StringBuilder string_builder, uint uint_val, uint pad_amount, char pad_char)
		{
			string_builder.Concat(uint_val, pad_amount, pad_char, 10U);
			return string_builder;
		}

		// Token: 0x060024F5 RID: 9461 RVA: 0x000E4484 File Offset: 0x000E2684
		public static StringBuilder Concat(this StringBuilder string_builder, int int_val, uint pad_amount, char pad_char, uint base_val)
		{
			if (int_val < 0)
			{
				string_builder.Append('-');
				uint num = (uint)(-1 - int_val + 1);
				string_builder.Concat(num, pad_amount, pad_char, base_val);
			}
			else
			{
				string_builder.Concat((uint)int_val, pad_amount, pad_char, base_val);
			}
			return string_builder;
		}

		// Token: 0x060024F6 RID: 9462 RVA: 0x000E44BF File Offset: 0x000E26BF
		public static StringBuilder Concat(this StringBuilder string_builder, int int_val)
		{
			string_builder.Concat(int_val, 0U, StringBuilderExtensions.ms_default_pad_char, 10U);
			return string_builder;
		}

		// Token: 0x060024F7 RID: 9463 RVA: 0x000E44D2 File Offset: 0x000E26D2
		public static StringBuilder Concat(this StringBuilder string_builder, int int_val, uint pad_amount)
		{
			string_builder.Concat(int_val, pad_amount, StringBuilderExtensions.ms_default_pad_char, 10U);
			return string_builder;
		}

		// Token: 0x060024F8 RID: 9464 RVA: 0x000E44E5 File Offset: 0x000E26E5
		public static StringBuilder Concat(this StringBuilder string_builder, int int_val, uint pad_amount, char pad_char)
		{
			string_builder.Concat(int_val, pad_amount, pad_char, 10U);
			return string_builder;
		}

		// Token: 0x060024F9 RID: 9465 RVA: 0x000E44F4 File Offset: 0x000E26F4
		public static StringBuilder Concat(this StringBuilder string_builder, float float_val, uint decimal_places, uint pad_amount, char pad_char)
		{
			if (decimal_places == 0U)
			{
				int num;
				if (float_val >= 0f)
				{
					num = (int)(float_val + 0.5f);
				}
				else
				{
					num = (int)(float_val - 0.5f);
				}
				string_builder.Concat(num, pad_amount, pad_char, 10U);
			}
			else
			{
				int num2 = (int)float_val;
				string_builder.Concat(num2, pad_amount, pad_char, 10U);
				string_builder.Append('.');
				float num3 = Math.Abs(float_val - (float)num2);
				do
				{
					num3 *= 10f;
					decimal_places -= 1U;
				}
				while (decimal_places > 0U);
				num3 += 0.5f;
				string_builder.Concat((uint)num3, 0U, '0', 10U);
			}
			return string_builder;
		}

		// Token: 0x060024FA RID: 9466 RVA: 0x000E457A File Offset: 0x000E277A
		public static StringBuilder Concat(this StringBuilder string_builder, float float_val)
		{
			string_builder.Concat(float_val, StringBuilderExtensions.ms_default_decimal_places, 0U, StringBuilderExtensions.ms_default_pad_char);
			return string_builder;
		}

		// Token: 0x060024FB RID: 9467 RVA: 0x000E4590 File Offset: 0x000E2790
		public static StringBuilder Concat(this StringBuilder string_builder, float float_val, uint decimal_places)
		{
			string_builder.Concat(float_val, decimal_places, 0U, StringBuilderExtensions.ms_default_pad_char);
			return string_builder;
		}

		// Token: 0x060024FC RID: 9468 RVA: 0x000E45A2 File Offset: 0x000E27A2
		public static StringBuilder Concat(this StringBuilder string_builder, float float_val, uint decimal_places, uint pad_amount)
		{
			string_builder.Concat(float_val, decimal_places, pad_amount, StringBuilderExtensions.ms_default_pad_char);
			return string_builder;
		}

		// Token: 0x040018CB RID: 6347
		private static readonly char[] ms_digits = new char[]
		{
			'0', '1', '2', '3', '4', '5', '6', '7', '8', '9',
			'A', 'B', 'C', 'D', 'E', 'F'
		};

		// Token: 0x040018CC RID: 6348
		private static readonly uint ms_default_decimal_places = 5U;

		// Token: 0x040018CD RID: 6349
		private static readonly char ms_default_pad_char = '0';
	}
}
