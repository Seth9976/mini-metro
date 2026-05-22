using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

namespace System.Globalization
{
	// Token: 0x020006C4 RID: 1732
	[StructLayout(0)]
	internal class CultureData
	{
		// Token: 0x060037ED RID: 14317 RVA: 0x000D45C3 File Offset: 0x000D27C3
		private CultureData(string name)
		{
			this.sRealName = name;
		}

		// Token: 0x170008CA RID: 2250
		// (get) Token: 0x060037EE RID: 14318 RVA: 0x000D45D4 File Offset: 0x000D27D4
		public static CultureData Invariant
		{
			get
			{
				if (CultureData.s_Invariant == null)
				{
					CultureData cultureData = new CultureData("");
					cultureData.sISO639Language = "iv";
					cultureData.sAM1159 = "AM";
					cultureData.sPM2359 = "PM";
					cultureData.sTimeSeparator = ":";
					cultureData.saLongTimes = new string[] { "HH:mm:ss" };
					cultureData.saShortTimes = new string[] { "HH:mm", "hh:mm tt", "H:mm", "h:mm tt" };
					cultureData.iFirstDayOfWeek = 0;
					cultureData.iFirstWeekOfYear = 0;
					cultureData.waCalendars = new int[] { 1 };
					cultureData.calendars = new CalendarData[23];
					cultureData.calendars[0] = CalendarData.Invariant;
					cultureData.iDefaultAnsiCodePage = 1252;
					cultureData.iDefaultOemCodePage = 437;
					cultureData.iDefaultMacCodePage = 10000;
					cultureData.iDefaultEbcdicCodePage = 37;
					cultureData.sListSeparator = ",";
					Interlocked.CompareExchange<CultureData>(ref CultureData.s_Invariant, cultureData, null);
				}
				return CultureData.s_Invariant;
			}
		}

		// Token: 0x060037EF RID: 14319 RVA: 0x000D46E8 File Offset: 0x000D28E8
		public static CultureData GetCultureData(string cultureName, bool useUserOverride)
		{
			CultureData cultureData;
			try
			{
				cultureData = new CultureInfo(cultureName, useUserOverride).m_cultureData;
			}
			catch
			{
				cultureData = null;
			}
			return cultureData;
		}

		// Token: 0x060037F0 RID: 14320 RVA: 0x000D471C File Offset: 0x000D291C
		public static CultureData GetCultureData(string cultureName, bool useUserOverride, int datetimeIndex, int calendarId, int numberIndex, string iso2lang, int ansiCodePage, int oemCodePage, int macCodePage, int ebcdicCodePage, bool rightToLeft, string listSeparator)
		{
			if (string.IsNullOrEmpty(cultureName))
			{
				return CultureData.Invariant;
			}
			CultureData cultureData = new CultureData(cultureName);
			cultureData.fill_culture_data(datetimeIndex);
			cultureData.bUseOverrides = useUserOverride;
			cultureData.calendarId = calendarId;
			cultureData.numberIndex = numberIndex;
			cultureData.sISO639Language = iso2lang;
			cultureData.iDefaultAnsiCodePage = ansiCodePage;
			cultureData.iDefaultOemCodePage = oemCodePage;
			cultureData.iDefaultMacCodePage = macCodePage;
			cultureData.iDefaultEbcdicCodePage = ebcdicCodePage;
			cultureData.isRightToLeft = rightToLeft;
			cultureData.sListSeparator = listSeparator;
			return cultureData;
		}

		// Token: 0x060037F1 RID: 14321
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void fill_culture_data(int datetimeIndex);

		// Token: 0x060037F2 RID: 14322 RVA: 0x000D4794 File Offset: 0x000D2994
		public CalendarData GetCalendar(int calendarId)
		{
			int num = calendarId - 1;
			if (this.calendars == null)
			{
				this.calendars = new CalendarData[23];
			}
			CalendarData calendarData = this.calendars[num];
			if (calendarData == null)
			{
				calendarData = new CalendarData(this.sRealName, calendarId, this.bUseOverrides);
				this.calendars[num] = calendarData;
			}
			return calendarData;
		}

		// Token: 0x170008CB RID: 2251
		// (get) Token: 0x060037F3 RID: 14323 RVA: 0x000D47E3 File Offset: 0x000D29E3
		internal string[] LongTimes
		{
			get
			{
				return this.saLongTimes;
			}
		}

		// Token: 0x170008CC RID: 2252
		// (get) Token: 0x060037F4 RID: 14324 RVA: 0x000D47ED File Offset: 0x000D29ED
		internal string[] ShortTimes
		{
			get
			{
				return this.saShortTimes;
			}
		}

		// Token: 0x170008CD RID: 2253
		// (get) Token: 0x060037F5 RID: 14325 RVA: 0x000D47F7 File Offset: 0x000D29F7
		internal string SISO639LANGNAME
		{
			get
			{
				return this.sISO639Language;
			}
		}

		// Token: 0x170008CE RID: 2254
		// (get) Token: 0x060037F6 RID: 14326 RVA: 0x000D47FF File Offset: 0x000D29FF
		internal int IFIRSTDAYOFWEEK
		{
			get
			{
				return this.iFirstDayOfWeek;
			}
		}

		// Token: 0x170008CF RID: 2255
		// (get) Token: 0x060037F7 RID: 14327 RVA: 0x000D4807 File Offset: 0x000D2A07
		internal int IFIRSTWEEKOFYEAR
		{
			get
			{
				return this.iFirstWeekOfYear;
			}
		}

		// Token: 0x170008D0 RID: 2256
		// (get) Token: 0x060037F8 RID: 14328 RVA: 0x000D480F File Offset: 0x000D2A0F
		internal string SAM1159
		{
			get
			{
				return this.sAM1159;
			}
		}

		// Token: 0x170008D1 RID: 2257
		// (get) Token: 0x060037F9 RID: 14329 RVA: 0x000D4817 File Offset: 0x000D2A17
		internal string SPM2359
		{
			get
			{
				return this.sPM2359;
			}
		}

		// Token: 0x170008D2 RID: 2258
		// (get) Token: 0x060037FA RID: 14330 RVA: 0x000D481F File Offset: 0x000D2A1F
		internal string TimeSeparator
		{
			get
			{
				return this.sTimeSeparator;
			}
		}

		// Token: 0x170008D3 RID: 2259
		// (get) Token: 0x060037FB RID: 14331 RVA: 0x000D4828 File Offset: 0x000D2A28
		internal int[] CalendarIds
		{
			get
			{
				if (this.waCalendars == null)
				{
					string text = this.sISO639Language;
					if (!(text == "ja"))
					{
						if (!(text == "zh"))
						{
							if (!(text == "he"))
							{
								this.waCalendars = new int[] { this.calendarId };
							}
							else
							{
								this.waCalendars = new int[] { this.calendarId, 8 };
							}
						}
						else
						{
							this.waCalendars = new int[] { this.calendarId, 4 };
						}
					}
					else
					{
						this.waCalendars = new int[] { this.calendarId, 3 };
					}
				}
				return this.waCalendars;
			}
		}

		// Token: 0x060037FC RID: 14332 RVA: 0x000D48E8 File Offset: 0x000D2AE8
		internal CalendarId[] GetCalendarIds()
		{
			CalendarId[] array = new CalendarId[this.CalendarIds.Length];
			for (int i = 0; i < this.CalendarIds.Length; i++)
			{
				array[i] = (CalendarId)this.CalendarIds[i];
			}
			return array;
		}

		// Token: 0x170008D4 RID: 2260
		// (get) Token: 0x060037FD RID: 14333 RVA: 0x000D4923 File Offset: 0x000D2B23
		internal bool IsInvariantCulture
		{
			get
			{
				return string.IsNullOrEmpty(this.sRealName);
			}
		}

		// Token: 0x170008D5 RID: 2261
		// (get) Token: 0x060037FE RID: 14334 RVA: 0x000D4930 File Offset: 0x000D2B30
		internal string CultureName
		{
			get
			{
				return this.sRealName;
			}
		}

		// Token: 0x170008D6 RID: 2262
		// (get) Token: 0x060037FF RID: 14335 RVA: 0x000D4938 File Offset: 0x000D2B38
		internal string SCOMPAREINFO
		{
			get
			{
				return "";
			}
		}

		// Token: 0x170008D7 RID: 2263
		// (get) Token: 0x06003800 RID: 14336 RVA: 0x000D4930 File Offset: 0x000D2B30
		internal string STEXTINFO
		{
			get
			{
				return this.sRealName;
			}
		}

		// Token: 0x170008D8 RID: 2264
		// (get) Token: 0x06003801 RID: 14337 RVA: 0x000D493F File Offset: 0x000D2B3F
		internal bool UseUserOverride
		{
			get
			{
				return this.bUseOverrides;
			}
		}

		// Token: 0x06003802 RID: 14338 RVA: 0x000D4947 File Offset: 0x000D2B47
		internal string[] EraNames(int calendarId)
		{
			return this.GetCalendar(calendarId).saEraNames;
		}

		// Token: 0x06003803 RID: 14339 RVA: 0x000D4955 File Offset: 0x000D2B55
		internal string[] AbbrevEraNames(int calendarId)
		{
			return this.GetCalendar(calendarId).saAbbrevEraNames;
		}

		// Token: 0x06003804 RID: 14340 RVA: 0x000D4963 File Offset: 0x000D2B63
		internal string[] AbbreviatedEnglishEraNames(int calendarId)
		{
			return this.GetCalendar(calendarId).saAbbrevEnglishEraNames;
		}

		// Token: 0x06003805 RID: 14341 RVA: 0x000D4971 File Offset: 0x000D2B71
		internal string[] ShortDates(int calendarId)
		{
			return this.GetCalendar(calendarId).saShortDates;
		}

		// Token: 0x06003806 RID: 14342 RVA: 0x000D497F File Offset: 0x000D2B7F
		internal string[] LongDates(int calendarId)
		{
			return this.GetCalendar(calendarId).saLongDates;
		}

		// Token: 0x06003807 RID: 14343 RVA: 0x000D498D File Offset: 0x000D2B8D
		internal string[] YearMonths(int calendarId)
		{
			return this.GetCalendar(calendarId).saYearMonths;
		}

		// Token: 0x06003808 RID: 14344 RVA: 0x000D499B File Offset: 0x000D2B9B
		internal string[] DayNames(int calendarId)
		{
			return this.GetCalendar(calendarId).saDayNames;
		}

		// Token: 0x06003809 RID: 14345 RVA: 0x000D49A9 File Offset: 0x000D2BA9
		internal string[] AbbreviatedDayNames(int calendarId)
		{
			return this.GetCalendar(calendarId).saAbbrevDayNames;
		}

		// Token: 0x0600380A RID: 14346 RVA: 0x000D49B7 File Offset: 0x000D2BB7
		internal string[] MonthNames(int calendarId)
		{
			return this.GetCalendar(calendarId).saMonthNames;
		}

		// Token: 0x0600380B RID: 14347 RVA: 0x000D49C5 File Offset: 0x000D2BC5
		internal string[] GenitiveMonthNames(int calendarId)
		{
			return this.GetCalendar(calendarId).saMonthGenitiveNames;
		}

		// Token: 0x0600380C RID: 14348 RVA: 0x000D49D3 File Offset: 0x000D2BD3
		internal string[] AbbreviatedMonthNames(int calendarId)
		{
			return this.GetCalendar(calendarId).saAbbrevMonthNames;
		}

		// Token: 0x0600380D RID: 14349 RVA: 0x000D49E1 File Offset: 0x000D2BE1
		internal string[] AbbreviatedGenitiveMonthNames(int calendarId)
		{
			return this.GetCalendar(calendarId).saAbbrevMonthGenitiveNames;
		}

		// Token: 0x0600380E RID: 14350 RVA: 0x000D49EF File Offset: 0x000D2BEF
		internal string[] LeapYearMonthNames(int calendarId)
		{
			return this.GetCalendar(calendarId).saLeapYearMonthNames;
		}

		// Token: 0x0600380F RID: 14351 RVA: 0x000D49FD File Offset: 0x000D2BFD
		internal string MonthDay(int calendarId)
		{
			return this.GetCalendar(calendarId).sMonthDay;
		}

		// Token: 0x06003810 RID: 14352 RVA: 0x000D4A0B File Offset: 0x000D2C0B
		internal string DateSeparator(int calendarId)
		{
			if (calendarId == 3 && !AppContextSwitches.EnforceLegacyJapaneseDateParsing)
			{
				return "/";
			}
			return CultureData.GetDateSeparator(this.ShortDates(calendarId)[0]);
		}

		// Token: 0x06003811 RID: 14353 RVA: 0x000D4A2C File Offset: 0x000D2C2C
		private static string GetDateSeparator(string format)
		{
			return CultureData.GetSeparator(format, "dyM");
		}

		// Token: 0x06003812 RID: 14354 RVA: 0x000D4A3C File Offset: 0x000D2C3C
		private static string GetSeparator(string format, string timeParts)
		{
			int num = CultureData.IndexOfTimePart(format, 0, timeParts);
			if (num != -1)
			{
				char c = format[num];
				do
				{
					num++;
				}
				while (num < format.Length && format[num] == c);
				int num2 = num;
				if (num2 < format.Length)
				{
					int num3 = CultureData.IndexOfTimePart(format, num2, timeParts);
					if (num3 != -1)
					{
						return CultureData.UnescapeNlsString(format, num2, num3 - 1);
					}
				}
			}
			return string.Empty;
		}

		// Token: 0x06003813 RID: 14355 RVA: 0x000D4AA0 File Offset: 0x000D2CA0
		private static int IndexOfTimePart(string format, int startIndex, string timeParts)
		{
			bool flag = false;
			for (int i = startIndex; i < format.Length; i++)
			{
				if (!flag && timeParts.IndexOf(format[i]) != -1)
				{
					return i;
				}
				char c = format[i];
				if (c != '\'')
				{
					if (c == '\\' && i + 1 < format.Length)
					{
						i++;
						char c2 = format[i];
						if (c2 != '\'' && c2 != '\\')
						{
							i--;
						}
					}
				}
				else
				{
					flag = !flag;
				}
			}
			return -1;
		}

		// Token: 0x06003814 RID: 14356 RVA: 0x000D4B14 File Offset: 0x000D2D14
		private static string UnescapeNlsString(string str, int start, int end)
		{
			StringBuilder stringBuilder = null;
			int num = start;
			while (num < str.Length && num <= end)
			{
				char c = str[num];
				if (c != '\'')
				{
					if (c != '\\')
					{
						if (stringBuilder != null)
						{
							stringBuilder.Append(str[num]);
						}
					}
					else
					{
						if (stringBuilder == null)
						{
							stringBuilder = new StringBuilder(str, start, num - start, str.Length);
						}
						num++;
						if (num < str.Length)
						{
							stringBuilder.Append(str[num]);
						}
					}
				}
				else if (stringBuilder == null)
				{
					stringBuilder = new StringBuilder(str, start, num - start, str.Length);
				}
				num++;
			}
			if (stringBuilder == null)
			{
				return str.Substring(start, end - start + 1);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06003815 RID: 14357 RVA: 0x000025B1 File Offset: 0x000007B1
		internal static string[] ReescapeWin32Strings(string[] array)
		{
			return array;
		}

		// Token: 0x06003816 RID: 14358 RVA: 0x000025B1 File Offset: 0x000007B1
		internal static string ReescapeWin32String(string str)
		{
			return str;
		}

		// Token: 0x06003817 RID: 14359 RVA: 0x000D4BBC File Offset: 0x000D2DBC
		private unsafe static int strlen(byte* s)
		{
			int num = 0;
			while (s[num] != 0)
			{
				num++;
			}
			return num;
		}

		// Token: 0x06003818 RID: 14360 RVA: 0x000D4BD8 File Offset: 0x000D2DD8
		private unsafe static string idx2string(byte* data, int idx)
		{
			return Encoding.UTF8.GetString(data + idx, CultureData.strlen(data + idx));
		}

		// Token: 0x06003819 RID: 14361 RVA: 0x000D4BEF File Offset: 0x000D2DEF
		private int[] create_group_sizes_array(int gs0, int gs1)
		{
			if (gs0 == -1)
			{
				return new int[0];
			}
			if (gs1 != -1)
			{
				return new int[] { gs0, gs1 };
			}
			return new int[] { gs0 };
		}

		// Token: 0x0600381A RID: 14362 RVA: 0x000D4C1C File Offset: 0x000D2E1C
		internal unsafe void GetNFIValues(NumberFormatInfo nfi)
		{
			if (!this.IsInvariantCulture)
			{
				CultureData.NumberFormatEntryManaged numberFormatEntryManaged = default(CultureData.NumberFormatEntryManaged);
				byte* ptr = CultureData.fill_number_data(this.numberIndex, ref numberFormatEntryManaged);
				nfi.currencyGroupSizes = this.create_group_sizes_array(numberFormatEntryManaged.currency_group_sizes0, numberFormatEntryManaged.currency_group_sizes1);
				nfi.numberGroupSizes = this.create_group_sizes_array(numberFormatEntryManaged.number_group_sizes0, numberFormatEntryManaged.number_group_sizes1);
				nfi.NaNSymbol = CultureData.idx2string(ptr, numberFormatEntryManaged.nan_symbol);
				nfi.currencyDecimalDigits = numberFormatEntryManaged.currency_decimal_digits;
				nfi.currencyDecimalSeparator = CultureData.idx2string(ptr, numberFormatEntryManaged.currency_decimal_separator);
				nfi.currencyGroupSeparator = CultureData.idx2string(ptr, numberFormatEntryManaged.currency_group_separator);
				nfi.currencyNegativePattern = numberFormatEntryManaged.currency_negative_pattern;
				nfi.currencyPositivePattern = numberFormatEntryManaged.currency_positive_pattern;
				nfi.currencySymbol = CultureData.idx2string(ptr, numberFormatEntryManaged.currency_symbol);
				nfi.negativeInfinitySymbol = CultureData.idx2string(ptr, numberFormatEntryManaged.negative_infinity_symbol);
				nfi.negativeSign = CultureData.idx2string(ptr, numberFormatEntryManaged.negative_sign);
				nfi.numberDecimalDigits = numberFormatEntryManaged.number_decimal_digits;
				nfi.numberDecimalSeparator = CultureData.idx2string(ptr, numberFormatEntryManaged.number_decimal_separator);
				nfi.numberGroupSeparator = CultureData.idx2string(ptr, numberFormatEntryManaged.number_group_separator);
				nfi.numberNegativePattern = numberFormatEntryManaged.number_negative_pattern;
				nfi.perMilleSymbol = CultureData.idx2string(ptr, numberFormatEntryManaged.per_mille_symbol);
				nfi.percentNegativePattern = numberFormatEntryManaged.percent_negative_pattern;
				nfi.percentPositivePattern = numberFormatEntryManaged.percent_positive_pattern;
				nfi.percentSymbol = CultureData.idx2string(ptr, numberFormatEntryManaged.percent_symbol);
				nfi.positiveInfinitySymbol = CultureData.idx2string(ptr, numberFormatEntryManaged.positive_infinity_symbol);
				nfi.positiveSign = CultureData.idx2string(ptr, numberFormatEntryManaged.positive_sign);
			}
			nfi.percentDecimalDigits = nfi.numberDecimalDigits;
			nfi.percentDecimalSeparator = nfi.numberDecimalSeparator;
			nfi.percentGroupSizes = nfi.numberGroupSizes;
			nfi.percentGroupSeparator = nfi.numberGroupSeparator;
		}

		// Token: 0x0600381B RID: 14363
		[MethodImpl(MethodImplOptions.InternalCall)]
		private unsafe static extern byte* fill_number_data(int index, ref CultureData.NumberFormatEntryManaged nfe);

		// Token: 0x04001E7E RID: 7806
		private string sAM1159;

		// Token: 0x04001E7F RID: 7807
		private string sPM2359;

		// Token: 0x04001E80 RID: 7808
		private string sTimeSeparator;

		// Token: 0x04001E81 RID: 7809
		private volatile string[] saLongTimes;

		// Token: 0x04001E82 RID: 7810
		private volatile string[] saShortTimes;

		// Token: 0x04001E83 RID: 7811
		private int iFirstDayOfWeek;

		// Token: 0x04001E84 RID: 7812
		private int iFirstWeekOfYear;

		// Token: 0x04001E85 RID: 7813
		private volatile int[] waCalendars;

		// Token: 0x04001E86 RID: 7814
		private CalendarData[] calendars;

		// Token: 0x04001E87 RID: 7815
		private string sISO639Language;

		// Token: 0x04001E88 RID: 7816
		private readonly string sRealName;

		// Token: 0x04001E89 RID: 7817
		private bool bUseOverrides;

		// Token: 0x04001E8A RID: 7818
		private int calendarId;

		// Token: 0x04001E8B RID: 7819
		private int numberIndex;

		// Token: 0x04001E8C RID: 7820
		private int iDefaultAnsiCodePage;

		// Token: 0x04001E8D RID: 7821
		private int iDefaultOemCodePage;

		// Token: 0x04001E8E RID: 7822
		private int iDefaultMacCodePage;

		// Token: 0x04001E8F RID: 7823
		private int iDefaultEbcdicCodePage;

		// Token: 0x04001E90 RID: 7824
		private bool isRightToLeft;

		// Token: 0x04001E91 RID: 7825
		private string sListSeparator;

		// Token: 0x04001E92 RID: 7826
		private static CultureData s_Invariant;

		// Token: 0x020006C5 RID: 1733
		internal struct NumberFormatEntryManaged
		{
			// Token: 0x04001E93 RID: 7827
			internal int currency_decimal_digits;

			// Token: 0x04001E94 RID: 7828
			internal int currency_decimal_separator;

			// Token: 0x04001E95 RID: 7829
			internal int currency_group_separator;

			// Token: 0x04001E96 RID: 7830
			internal int currency_group_sizes0;

			// Token: 0x04001E97 RID: 7831
			internal int currency_group_sizes1;

			// Token: 0x04001E98 RID: 7832
			internal int currency_negative_pattern;

			// Token: 0x04001E99 RID: 7833
			internal int currency_positive_pattern;

			// Token: 0x04001E9A RID: 7834
			internal int currency_symbol;

			// Token: 0x04001E9B RID: 7835
			internal int nan_symbol;

			// Token: 0x04001E9C RID: 7836
			internal int negative_infinity_symbol;

			// Token: 0x04001E9D RID: 7837
			internal int negative_sign;

			// Token: 0x04001E9E RID: 7838
			internal int number_decimal_digits;

			// Token: 0x04001E9F RID: 7839
			internal int number_decimal_separator;

			// Token: 0x04001EA0 RID: 7840
			internal int number_group_separator;

			// Token: 0x04001EA1 RID: 7841
			internal int number_group_sizes0;

			// Token: 0x04001EA2 RID: 7842
			internal int number_group_sizes1;

			// Token: 0x04001EA3 RID: 7843
			internal int number_negative_pattern;

			// Token: 0x04001EA4 RID: 7844
			internal int per_mille_symbol;

			// Token: 0x04001EA5 RID: 7845
			internal int percent_negative_pattern;

			// Token: 0x04001EA6 RID: 7846
			internal int percent_positive_pattern;

			// Token: 0x04001EA7 RID: 7847
			internal int percent_symbol;

			// Token: 0x04001EA8 RID: 7848
			internal int positive_infinity_symbol;

			// Token: 0x04001EA9 RID: 7849
			internal int positive_sign;
		}
	}
}
