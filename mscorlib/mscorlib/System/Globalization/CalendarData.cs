using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System.Globalization
{
	// Token: 0x020006AC RID: 1708
	[StructLayout(0)]
	internal class CalendarData
	{
		// Token: 0x0600362E RID: 13870 RVA: 0x000CEC87 File Offset: 0x000CCE87
		private CalendarData()
		{
		}

		// Token: 0x0600362F RID: 13871 RVA: 0x000CEC9C File Offset: 0x000CCE9C
		static CalendarData()
		{
			CalendarData calendarData = new CalendarData();
			calendarData.sNativeName = "Gregorian Calendar";
			calendarData.iTwoDigitYearMax = 2029;
			calendarData.iCurrentEra = 1;
			calendarData.saShortDates = new string[] { "MM/dd/yyyy", "yyyy-MM-dd" };
			calendarData.saLongDates = new string[] { "dddd, dd MMMM yyyy" };
			calendarData.saYearMonths = new string[] { "yyyy MMMM" };
			calendarData.sMonthDay = "MMMM dd";
			calendarData.saEraNames = new string[] { "A.D." };
			calendarData.saAbbrevEraNames = new string[] { "AD" };
			calendarData.saAbbrevEnglishEraNames = new string[] { "AD" };
			calendarData.saDayNames = new string[] { "Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday" };
			calendarData.saAbbrevDayNames = new string[] { "Sun", "Mon", "Tue", "Wed", "Thu", "Fri", "Sat" };
			calendarData.saSuperShortDayNames = new string[] { "Su", "Mo", "Tu", "We", "Th", "Fr", "Sa" };
			calendarData.saMonthNames = new string[]
			{
				"January",
				"February",
				"March",
				"April",
				"May",
				"June",
				"July",
				"August",
				"September",
				"October",
				"November",
				"December",
				string.Empty
			};
			calendarData.saAbbrevMonthNames = new string[]
			{
				"Jan",
				"Feb",
				"Mar",
				"Apr",
				"May",
				"Jun",
				"Jul",
				"Aug",
				"Sep",
				"Oct",
				"Nov",
				"Dec",
				string.Empty
			};
			calendarData.saMonthGenitiveNames = calendarData.saMonthNames;
			calendarData.saAbbrevMonthGenitiveNames = calendarData.saAbbrevMonthNames;
			calendarData.saLeapYearMonthNames = calendarData.saMonthNames;
			calendarData.bUseUserOverrides = false;
			CalendarData.Invariant = calendarData;
		}

		// Token: 0x06003630 RID: 13872 RVA: 0x000CF038 File Offset: 0x000CD238
		internal CalendarData(string localeName, int calendarId, bool bUseUserOverrides)
		{
			this.bUseUserOverrides = bUseUserOverrides;
			if (!CalendarData.nativeGetCalendarData(this, localeName, calendarId))
			{
				if (this.sNativeName == null)
				{
					this.sNativeName = string.Empty;
				}
				if (this.saShortDates == null)
				{
					this.saShortDates = CalendarData.Invariant.saShortDates;
				}
				if (this.saYearMonths == null)
				{
					this.saYearMonths = CalendarData.Invariant.saYearMonths;
				}
				if (this.saLongDates == null)
				{
					this.saLongDates = CalendarData.Invariant.saLongDates;
				}
				if (this.sMonthDay == null)
				{
					this.sMonthDay = CalendarData.Invariant.sMonthDay;
				}
				if (this.saEraNames == null)
				{
					this.saEraNames = CalendarData.Invariant.saEraNames;
				}
				if (this.saAbbrevEraNames == null)
				{
					this.saAbbrevEraNames = CalendarData.Invariant.saAbbrevEraNames;
				}
				if (this.saAbbrevEnglishEraNames == null)
				{
					this.saAbbrevEnglishEraNames = CalendarData.Invariant.saAbbrevEnglishEraNames;
				}
				if (this.saDayNames == null)
				{
					this.saDayNames = CalendarData.Invariant.saDayNames;
				}
				if (this.saAbbrevDayNames == null)
				{
					this.saAbbrevDayNames = CalendarData.Invariant.saAbbrevDayNames;
				}
				if (this.saSuperShortDayNames == null)
				{
					this.saSuperShortDayNames = CalendarData.Invariant.saSuperShortDayNames;
				}
				if (this.saMonthNames == null)
				{
					this.saMonthNames = CalendarData.Invariant.saMonthNames;
				}
				if (this.saAbbrevMonthNames == null)
				{
					this.saAbbrevMonthNames = CalendarData.Invariant.saAbbrevMonthNames;
				}
			}
			this.saShortDates = CultureData.ReescapeWin32Strings(this.saShortDates);
			this.saLongDates = CultureData.ReescapeWin32Strings(this.saLongDates);
			this.saYearMonths = CultureData.ReescapeWin32Strings(this.saYearMonths);
			this.sMonthDay = CultureData.ReescapeWin32String(this.sMonthDay);
			if ((ushort)calendarId == 4)
			{
				if (CultureInfo.IsTaiwanSku)
				{
					this.sNativeName = "中華民國曆";
				}
				else
				{
					this.sNativeName = string.Empty;
				}
			}
			if (this.saMonthGenitiveNames == null || string.IsNullOrEmpty(this.saMonthGenitiveNames[0]))
			{
				this.saMonthGenitiveNames = this.saMonthNames;
			}
			if (this.saAbbrevMonthGenitiveNames == null || string.IsNullOrEmpty(this.saAbbrevMonthGenitiveNames[0]))
			{
				this.saAbbrevMonthGenitiveNames = this.saAbbrevMonthNames;
			}
			if (this.saLeapYearMonthNames == null || string.IsNullOrEmpty(this.saLeapYearMonthNames[0]))
			{
				this.saLeapYearMonthNames = this.saMonthNames;
			}
			this.InitializeEraNames(localeName, calendarId);
			this.InitializeAbbreviatedEraNames(localeName, calendarId);
			if (!GlobalizationMode.Invariant && calendarId == 3)
			{
				this.saAbbrevEnglishEraNames = CalendarData.GetJapaneseEnglishEraNames();
			}
			else
			{
				this.saAbbrevEnglishEraNames = new string[] { "" };
			}
			this.iCurrentEra = this.saEraNames.Length;
		}

		// Token: 0x06003631 RID: 13873 RVA: 0x000CF2B8 File Offset: 0x000CD4B8
		private void InitializeEraNames(string localeName, int calendarId)
		{
			switch ((ushort)calendarId)
			{
			case 1:
				if (this.saEraNames == null || this.saEraNames.Length == 0 || string.IsNullOrEmpty(this.saEraNames[0]))
				{
					this.saEraNames = new string[] { "A.D." };
					return;
				}
				return;
			case 2:
			case 13:
				this.saEraNames = new string[] { "A.D." };
				return;
			case 3:
			case 14:
				this.saEraNames = CalendarData.GetJapaneseEraNames();
				return;
			case 4:
				if (CultureInfo.IsTaiwanSku)
				{
					this.saEraNames = new string[] { "中華民國" };
					return;
				}
				this.saEraNames = new string[] { string.Empty };
				return;
			case 5:
				this.saEraNames = new string[] { "단기" };
				return;
			case 6:
			case 23:
				if (localeName == "dv-MV")
				{
					this.saEraNames = new string[] { "ހ\u07a8ޖ\u07b0ރ\u07a9" };
					return;
				}
				this.saEraNames = new string[] { "بعد الهجرة" };
				return;
			case 7:
				this.saEraNames = new string[] { "พ.ศ." };
				return;
			case 8:
				this.saEraNames = new string[] { "C.E." };
				return;
			case 9:
				this.saEraNames = new string[] { "ap. J.-C." };
				return;
			case 10:
			case 11:
			case 12:
				this.saEraNames = new string[] { "م" };
				return;
			case 22:
				if (this.saEraNames == null || this.saEraNames.Length == 0 || string.IsNullOrEmpty(this.saEraNames[0]))
				{
					this.saEraNames = new string[] { "ه.ش" };
					return;
				}
				return;
			}
			this.saEraNames = CalendarData.Invariant.saEraNames;
		}

		// Token: 0x06003632 RID: 13874 RVA: 0x000CF4A0 File Offset: 0x000CD6A0
		private static string[] GetJapaneseEraNames()
		{
			if (GlobalizationMode.Invariant)
			{
				throw new PlatformNotSupportedException();
			}
			return JapaneseCalendar.EraNames();
		}

		// Token: 0x06003633 RID: 13875 RVA: 0x000CF4B4 File Offset: 0x000CD6B4
		private static string[] GetJapaneseEnglishEraNames()
		{
			if (GlobalizationMode.Invariant)
			{
				throw new PlatformNotSupportedException();
			}
			return JapaneseCalendar.EnglishEraNames();
		}

		// Token: 0x06003634 RID: 13876 RVA: 0x000CF4C8 File Offset: 0x000CD6C8
		private void InitializeAbbreviatedEraNames(string localeName, int calendarId)
		{
			CalendarId calendarId2 = (CalendarId)calendarId;
			if (calendarId2 <= CalendarId.JULIAN)
			{
				switch (calendarId2)
				{
				case CalendarId.GREGORIAN:
					if (this.saAbbrevEraNames == null || this.saAbbrevEraNames.Length == 0 || string.IsNullOrEmpty(this.saAbbrevEraNames[0]))
					{
						this.saAbbrevEraNames = new string[] { "AD" };
						return;
					}
					return;
				case CalendarId.GREGORIAN_US:
					break;
				case CalendarId.JAPAN:
					goto IL_0096;
				case CalendarId.TAIWAN:
					this.saAbbrevEraNames = new string[1];
					if (this.saEraNames[0].Length == 4)
					{
						this.saAbbrevEraNames[0] = this.saEraNames[0].Substring(2, 2);
						return;
					}
					this.saAbbrevEraNames[0] = this.saEraNames[0];
					return;
				case CalendarId.KOREA:
					goto IL_0159;
				case CalendarId.HIJRI:
					goto IL_00B0;
				default:
					if (calendarId2 != CalendarId.JULIAN)
					{
						goto IL_0159;
					}
					break;
				}
				this.saAbbrevEraNames = new string[] { "AD" };
				return;
			}
			if (calendarId2 != CalendarId.JAPANESELUNISOLAR)
			{
				if (calendarId2 != CalendarId.PERSIAN)
				{
					if (calendarId2 != CalendarId.UMALQURA)
					{
						goto IL_0159;
					}
					goto IL_00B0;
				}
				else
				{
					if (this.saAbbrevEraNames == null || this.saAbbrevEraNames.Length == 0 || string.IsNullOrEmpty(this.saAbbrevEraNames[0]))
					{
						this.saAbbrevEraNames = this.saEraNames;
						return;
					}
					return;
				}
			}
			IL_0096:
			if (GlobalizationMode.Invariant)
			{
				throw new PlatformNotSupportedException();
			}
			this.saAbbrevEraNames = this.saEraNames;
			return;
			IL_00B0:
			if (localeName == "dv-MV")
			{
				this.saAbbrevEraNames = new string[] { "ހ." };
				return;
			}
			this.saAbbrevEraNames = new string[] { "هـ" };
			return;
			IL_0159:
			this.saAbbrevEraNames = this.saEraNames;
		}

		// Token: 0x06003635 RID: 13877 RVA: 0x000CF63A File Offset: 0x000CD83A
		internal static CalendarData GetCalendarData(int calendarId)
		{
			return CultureInfo.GetCultureInfo(CalendarData.CalendarIdToCultureName(calendarId)).m_cultureData.GetCalendar(calendarId);
		}

		// Token: 0x06003636 RID: 13878 RVA: 0x000CF654 File Offset: 0x000CD854
		private static string CalendarIdToCultureName(int calendarId)
		{
			switch (calendarId)
			{
			case 2:
				return "fa-IR";
			case 3:
				return "ja-JP";
			case 4:
				return "zh-TW";
			case 5:
				return "ko-KR";
			case 6:
			case 10:
			case 23:
				return "ar-SA";
			case 7:
				return "th-TH";
			case 8:
				return "he-IL";
			case 9:
				return "ar-DZ";
			case 11:
			case 12:
				return "ar-IQ";
			}
			return "en-US";
		}

		// Token: 0x06003637 RID: 13879 RVA: 0x000CE9FE File Offset: 0x000CCBFE
		public static int nativeGetTwoDigitYearMax(int calID)
		{
			return -1;
		}

		// Token: 0x06003638 RID: 13880 RVA: 0x000CF6FE File Offset: 0x000CD8FE
		private static bool nativeGetCalendarData(CalendarData data, string localeName, int calendarId)
		{
			if (data.fill_calendar_data(localeName.ToLowerInvariant(), calendarId))
			{
				if ((ushort)calendarId == 8)
				{
					data.saMonthNames = CalendarData.HEBREW_MONTH_NAMES;
					data.saLeapYearMonthNames = CalendarData.HEBREW_LEAP_MONTH_NAMES;
				}
				return true;
			}
			return false;
		}

		// Token: 0x06003639 RID: 13881
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern bool fill_calendar_data(string localeName, int datetimeIndex);

		// Token: 0x04001DE5 RID: 7653
		internal const int MAX_CALENDARS = 23;

		// Token: 0x04001DE6 RID: 7654
		internal string sNativeName;

		// Token: 0x04001DE7 RID: 7655
		internal string[] saShortDates;

		// Token: 0x04001DE8 RID: 7656
		internal string[] saYearMonths;

		// Token: 0x04001DE9 RID: 7657
		internal string[] saLongDates;

		// Token: 0x04001DEA RID: 7658
		internal string sMonthDay;

		// Token: 0x04001DEB RID: 7659
		internal string[] saEraNames;

		// Token: 0x04001DEC RID: 7660
		internal string[] saAbbrevEraNames;

		// Token: 0x04001DED RID: 7661
		internal string[] saAbbrevEnglishEraNames;

		// Token: 0x04001DEE RID: 7662
		internal string[] saDayNames;

		// Token: 0x04001DEF RID: 7663
		internal string[] saAbbrevDayNames;

		// Token: 0x04001DF0 RID: 7664
		internal string[] saSuperShortDayNames;

		// Token: 0x04001DF1 RID: 7665
		internal string[] saMonthNames;

		// Token: 0x04001DF2 RID: 7666
		internal string[] saAbbrevMonthNames;

		// Token: 0x04001DF3 RID: 7667
		internal string[] saMonthGenitiveNames;

		// Token: 0x04001DF4 RID: 7668
		internal string[] saAbbrevMonthGenitiveNames;

		// Token: 0x04001DF5 RID: 7669
		internal string[] saLeapYearMonthNames;

		// Token: 0x04001DF6 RID: 7670
		internal int iTwoDigitYearMax = 2029;

		// Token: 0x04001DF7 RID: 7671
		internal int iCurrentEra;

		// Token: 0x04001DF8 RID: 7672
		internal bool bUseUserOverrides;

		// Token: 0x04001DF9 RID: 7673
		internal static CalendarData Invariant;

		// Token: 0x04001DFA RID: 7674
		private static string[] HEBREW_MONTH_NAMES = new string[]
		{
			"תשרי", "חשון", "כסלו", "טבת", "שבט", "אדר", "אדר ב", "ניסן", "אייר", "סיון",
			"תמוז", "אב", "אלול"
		};

		// Token: 0x04001DFB RID: 7675
		private static string[] HEBREW_LEAP_MONTH_NAMES = new string[]
		{
			"תשרי", "חשון", "כסלו", "טבת", "שבט", "אדר א", "אדר ב", "ניסן", "אייר", "סיון",
			"תמוז", "אב", "אלול"
		};
	}
}
