using System;
using System.Buffers.Binary;
using System.Runtime.CompilerServices;

namespace System.Globalization
{
	/// <summary>Retrieves information about a Unicode character. This class cannot be inherited.</summary>
	// Token: 0x02000683 RID: 1667
	public static class CharUnicodeInfo
	{
		// Token: 0x060034BD RID: 13501 RVA: 0x000C7110 File Offset: 0x000C5310
		internal static int InternalConvertToUtf32(string s, int index)
		{
			if (index < s.Length - 1)
			{
				int num = (int)(s[index] - '\ud800');
				if (num <= 1023)
				{
					int num2 = (int)(s[index + 1] - '\udc00');
					if (num2 <= 1023)
					{
						return num * 1024 + num2 + 65536;
					}
				}
			}
			return (int)s[index];
		}

		// Token: 0x060034BE RID: 13502 RVA: 0x000C7170 File Offset: 0x000C5370
		internal unsafe static double InternalGetNumericValue(int ch)
		{
			int num = ch >> 8;
			if (num >= CharUnicodeInfo.NumericLevel1Index.Length)
			{
				return -1.0;
			}
			num = (int)(*CharUnicodeInfo.NumericLevel1Index[num]);
			num = (int)(*CharUnicodeInfo.NumericLevel2Index[(num << 4) + ((ch >> 4) & 15)]);
			num = (int)(*CharUnicodeInfo.NumericLevel3Index[(num << 4) + (ch & 15)]);
			ref byte ptr = ref Unsafe.AsRef<byte>(CharUnicodeInfo.NumericValues[num * 8]);
			if (BitConverter.IsLittleEndian)
			{
				return Unsafe.ReadUnaligned<double>(ref ptr);
			}
			return BitConverter.Int64BitsToDouble(BinaryPrimitives.ReverseEndianness(Unsafe.ReadUnaligned<long>(ref ptr)));
		}

		/// <summary>Gets the numeric value associated with the specified character.</summary>
		/// <returns>The numeric value associated with the specified character.-or- -1, if the specified character is not a numeric character.</returns>
		/// <param name="ch">The Unicode character for which to get the numeric value. </param>
		// Token: 0x060034BF RID: 13503 RVA: 0x000C720F File Offset: 0x000C540F
		public static double GetNumericValue(char ch)
		{
			return CharUnicodeInfo.InternalGetNumericValue((int)ch);
		}

		/// <summary>Gets the Unicode category of the specified character.</summary>
		/// <returns>A <see cref="T:System.Globalization.UnicodeCategory" /> value indicating the category of the specified character.</returns>
		/// <param name="ch">The Unicode character for which to get the Unicode category. </param>
		// Token: 0x060034C0 RID: 13504 RVA: 0x000C7217 File Offset: 0x000C5417
		public static UnicodeCategory GetUnicodeCategory(char ch)
		{
			return CharUnicodeInfo.GetUnicodeCategory((int)ch);
		}

		/// <summary>Gets the Unicode category of the character at the specified index of the specified string.</summary>
		/// <returns>A <see cref="T:System.Globalization.UnicodeCategory" /> value indicating the category of the character at the specified index of the specified string.</returns>
		/// <param name="s">The <see cref="T:System.String" /> containing the Unicode character for which to get the Unicode category. </param>
		/// <param name="index">The index of the Unicode character for which to get the Unicode category. </param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="s" /> is null. </exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is outside the range of valid indexes in <paramref name="s" />. </exception>
		// Token: 0x060034C1 RID: 13505 RVA: 0x000C721F File Offset: 0x000C541F
		public static UnicodeCategory GetUnicodeCategory(string s, int index)
		{
			if (s == null)
			{
				throw new ArgumentNullException("s");
			}
			if (index >= s.Length)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			return CharUnicodeInfo.InternalGetUnicodeCategory(s, index);
		}

		// Token: 0x060034C2 RID: 13506 RVA: 0x000C724A File Offset: 0x000C544A
		public static UnicodeCategory GetUnicodeCategory(int codePoint)
		{
			return (UnicodeCategory)CharUnicodeInfo.InternalGetCategoryValue(codePoint, 0);
		}

		// Token: 0x060034C3 RID: 13507 RVA: 0x000C7254 File Offset: 0x000C5454
		internal unsafe static byte InternalGetCategoryValue(int ch, int offset)
		{
			int num = (int)(*CharUnicodeInfo.CategoryLevel1Index[ch >> 9]);
			num = (int)Unsafe.ReadUnaligned<ushort>(Unsafe.AsRef<byte>(CharUnicodeInfo.CategoryLevel2Index[(num << 6) + ((ch >> 3) & 62)]));
			if (!BitConverter.IsLittleEndian)
			{
				num = (int)BinaryPrimitives.ReverseEndianness((ushort)num);
			}
			num = (int)(*CharUnicodeInfo.CategoryLevel3Index[(num << 4) + (ch & 15)]);
			return *CharUnicodeInfo.CategoriesValue[num * 2 + offset];
		}

		// Token: 0x060034C4 RID: 13508 RVA: 0x000C72CF File Offset: 0x000C54CF
		internal static UnicodeCategory InternalGetUnicodeCategory(string value, int index)
		{
			return CharUnicodeInfo.GetUnicodeCategory(CharUnicodeInfo.InternalConvertToUtf32(value, index));
		}

		// Token: 0x060034C5 RID: 13509 RVA: 0x000C72E0 File Offset: 0x000C54E0
		internal static bool IsWhiteSpace(string s, int index)
		{
			UnicodeCategory unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(s, index);
			return unicodeCategory - UnicodeCategory.SpaceSeparator <= 2;
		}

		// Token: 0x060034C6 RID: 13510 RVA: 0x000C7300 File Offset: 0x000C5500
		internal static bool IsWhiteSpace(char c)
		{
			UnicodeCategory unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(c);
			return unicodeCategory - UnicodeCategory.SpaceSeparator <= 2;
		}

		// Token: 0x170007ED RID: 2029
		// (get) Token: 0x060034C7 RID: 13511 RVA: 0x000C731E File Offset: 0x000C551E
		private unsafe static ReadOnlySpan<byte> CategoryLevel1Index
		{
			get
			{
				return new ReadOnlySpan<byte>((void*)(&<PrivateImplementationDetails>.B55F94CD2F415D0279D7A1AF2265C4D9A90CE47F8C900D5D09AD088796210838), 2176);
			}
		}

		// Token: 0x170007EE RID: 2030
		// (get) Token: 0x060034C8 RID: 13512 RVA: 0x000C732F File Offset: 0x000C552F
		private unsafe static ReadOnlySpan<byte> CategoryLevel2Index
		{
			get
			{
				return new ReadOnlySpan<byte>((void*)(&<PrivateImplementationDetails>.9086502742CE7F0595B57A4E5B32901FF4CF97959B92F7E91A435E4765AC1115), 5952);
			}
		}

		// Token: 0x170007EF RID: 2031
		// (get) Token: 0x060034C9 RID: 13513 RVA: 0x000C7340 File Offset: 0x000C5540
		private unsafe static ReadOnlySpan<byte> CategoryLevel3Index
		{
			get
			{
				return new ReadOnlySpan<byte>((void*)(&<PrivateImplementationDetails>.56073E3CC3FC817690CC306D0DB7EA63EBCB0801359567CA44CA3D3B9BF63854), 10800);
			}
		}

		// Token: 0x170007F0 RID: 2032
		// (get) Token: 0x060034CA RID: 13514 RVA: 0x000C7351 File Offset: 0x000C5551
		private unsafe static ReadOnlySpan<byte> CategoriesValue
		{
			get
			{
				return new ReadOnlySpan<byte>((void*)(&<PrivateImplementationDetails>.D6691EE5A533DE7E0859066942261B24D0C836D7EE016D2251377BFEE40FEA15), 172);
			}
		}

		// Token: 0x170007F1 RID: 2033
		// (get) Token: 0x060034CB RID: 13515 RVA: 0x000C7362 File Offset: 0x000C5562
		private unsafe static ReadOnlySpan<byte> NumericLevel1Index
		{
			get
			{
				return new ReadOnlySpan<byte>((void*)(&<PrivateImplementationDetails>.765BD07ED3CB498A599FFB48B31E077C45B4C2C37CD1547CEA27E60655CF21B6), 761);
			}
		}

		// Token: 0x170007F2 RID: 2034
		// (get) Token: 0x060034CC RID: 13516 RVA: 0x000C7373 File Offset: 0x000C5573
		private unsafe static ReadOnlySpan<byte> NumericLevel2Index
		{
			get
			{
				return new ReadOnlySpan<byte>((void*)(&<PrivateImplementationDetails>.F7D2AD02ED768134B31339AB059D864789E0A60090CC368B3881EB0631BBAF93), 1024);
			}
		}

		// Token: 0x170007F3 RID: 2035
		// (get) Token: 0x060034CD RID: 13517 RVA: 0x000C7384 File Offset: 0x000C5584
		private unsafe static ReadOnlySpan<byte> NumericLevel3Index
		{
			get
			{
				return new ReadOnlySpan<byte>((void*)(&<PrivateImplementationDetails>.AB0B9733AAEC4A2806711E41E36D3D0923BAF116156F33445DC2AA58DA5DF877), 1824);
			}
		}

		// Token: 0x170007F4 RID: 2036
		// (get) Token: 0x060034CE RID: 13518 RVA: 0x000C7395 File Offset: 0x000C5595
		private unsafe static ReadOnlySpan<byte> NumericValues
		{
			get
			{
				return new ReadOnlySpan<byte>((void*)(&<PrivateImplementationDetails>.692DE452EE427272A5F6154F04360D24165B56693B08F60D93127DEDC12D1DDE), 1320);
			}
		}
	}
}
