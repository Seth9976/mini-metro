using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.Globalization
{
	/// <summary>Represents time in divisions, such as weeks, months, and years.</summary>
	// Token: 0x020006AB RID: 1707
	[ComVisible(true)]
	[Serializable]
	public abstract class Calendar : ICloneable
	{
		/// <summary>Gets the earliest date and time supported by this <see cref="T:System.Globalization.Calendar" /> object.</summary>
		/// <returns>The earliest date and time supported by this calendar. The default is <see cref="F:System.DateTime.MinValue" />.</returns>
		// Token: 0x17000841 RID: 2113
		// (get) Token: 0x0600360D RID: 13837 RVA: 0x000CE9DA File Offset: 0x000CCBDA
		[ComVisible(false)]
		public virtual DateTime MinSupportedDateTime
		{
			get
			{
				return DateTime.MinValue;
			}
		}

		/// <summary>Gets the latest date and time supported by this <see cref="T:System.Globalization.Calendar" /> object.</summary>
		/// <returns>The latest date and time supported by this calendar. The default is <see cref="F:System.DateTime.MaxValue" />.</returns>
		// Token: 0x17000842 RID: 2114
		// (get) Token: 0x0600360E RID: 13838 RVA: 0x000CE9E1 File Offset: 0x000CCBE1
		[ComVisible(false)]
		public virtual DateTime MaxSupportedDateTime
		{
			get
			{
				return DateTime.MaxValue;
			}
		}

		// Token: 0x17000843 RID: 2115
		// (get) Token: 0x06003610 RID: 13840 RVA: 0x000CE9FE File Offset: 0x000CCBFE
		internal virtual int ID
		{
			get
			{
				return -1;
			}
		}

		// Token: 0x17000844 RID: 2116
		// (get) Token: 0x06003611 RID: 13841 RVA: 0x000CEA01 File Offset: 0x000CCC01
		internal virtual int BaseCalendarID
		{
			get
			{
				return this.ID;
			}
		}

		/// <summary>Gets a value indicating whether this <see cref="T:System.Globalization.Calendar" /> object is read-only.</summary>
		/// <returns>true if this <see cref="T:System.Globalization.Calendar" /> object is read-only; otherwise, false.</returns>
		// Token: 0x17000845 RID: 2117
		// (get) Token: 0x06003612 RID: 13842 RVA: 0x000CEA09 File Offset: 0x000CCC09
		[ComVisible(false)]
		public bool IsReadOnly
		{
			get
			{
				return this.m_isReadOnly;
			}
		}

		/// <summary>Creates a new object that is a copy of the current <see cref="T:System.Globalization.Calendar" /> object.</summary>
		/// <returns>A new instance of <see cref="T:System.Object" /> that is the memberwise clone of the current <see cref="T:System.Globalization.Calendar" /> object.</returns>
		// Token: 0x06003613 RID: 13843 RVA: 0x000CEA11 File Offset: 0x000CCC11
		[ComVisible(false)]
		public virtual object Clone()
		{
			object obj = base.MemberwiseClone();
			((Calendar)obj).SetReadOnlyState(false);
			return obj;
		}

		/// <summary>Returns a read-only version of the specified <see cref="T:System.Globalization.Calendar" /> object.</summary>
		/// <returns>The <see cref="T:System.Globalization.Calendar" /> object specified by the <paramref name="calendar" /> parameter, if <paramref name="calendar" /> is read-only.-or-A read-only memberwise clone of the <see cref="T:System.Globalization.Calendar" /> object specified by <paramref name="calendar" />, if <paramref name="calendar" /> is not read-only.</returns>
		/// <param name="calendar">A <see cref="T:System.Globalization.Calendar" /> object.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="calendar" /> is null.</exception>
		// Token: 0x06003614 RID: 13844 RVA: 0x000CEA25 File Offset: 0x000CCC25
		[ComVisible(false)]
		public static Calendar ReadOnly(Calendar calendar)
		{
			if (calendar == null)
			{
				throw new ArgumentNullException("calendar");
			}
			if (calendar.IsReadOnly)
			{
				return calendar;
			}
			Calendar calendar2 = (Calendar)calendar.MemberwiseClone();
			calendar2.SetReadOnlyState(true);
			return calendar2;
		}

		// Token: 0x06003615 RID: 13845 RVA: 0x000CEA51 File Offset: 0x000CCC51
		internal void VerifyWritable()
		{
			if (this.m_isReadOnly)
			{
				throw new InvalidOperationException(Environment.GetResourceString("Instance is read-only."));
			}
		}

		// Token: 0x06003616 RID: 13846 RVA: 0x000CEA6B File Offset: 0x000CCC6B
		internal void SetReadOnlyState(bool readOnly)
		{
			this.m_isReadOnly = readOnly;
		}

		// Token: 0x17000846 RID: 2118
		// (get) Token: 0x06003617 RID: 13847 RVA: 0x000CEA74 File Offset: 0x000CCC74
		internal virtual int CurrentEraValue
		{
			get
			{
				if (this.m_currentEraValue == -1)
				{
					this.m_currentEraValue = CalendarData.GetCalendarData(this.BaseCalendarID).iCurrentEra;
				}
				return this.m_currentEraValue;
			}
		}

		/// <summary>When overridden in a derived class, returns the day of the month in the specified <see cref="T:System.DateTime" />.</summary>
		/// <returns>A positive integer that represents the day of the month in the <paramref name="time" /> parameter.</returns>
		/// <param name="time">The <see cref="T:System.DateTime" /> to read. </param>
		// Token: 0x06003618 RID: 13848
		public abstract int GetDayOfMonth(DateTime time);

		/// <summary>When overridden in a derived class, returns the day of the week in the specified <see cref="T:System.DateTime" />.</summary>
		/// <returns>A <see cref="T:System.DayOfWeek" /> value that represents the day of the week in the <paramref name="time" /> parameter.</returns>
		/// <param name="time">The <see cref="T:System.DateTime" /> to read. </param>
		// Token: 0x06003619 RID: 13849
		public abstract DayOfWeek GetDayOfWeek(DateTime time);

		/// <summary>When overridden in a derived class, returns the number of days in the specified month, year, and era.</summary>
		/// <returns>The number of days in the specified month in the specified year in the specified era.</returns>
		/// <param name="year">An integer that represents the year. </param>
		/// <param name="month">A positive integer that represents the month. </param>
		/// <param name="era">An integer that represents the era. </param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="year" /> is outside the range supported by the calendar.-or- <paramref name="month" /> is outside the range supported by the calendar.-or- <paramref name="era" /> is outside the range supported by the calendar. </exception>
		// Token: 0x0600361A RID: 13850
		public abstract int GetDaysInMonth(int year, int month, int era);

		/// <summary>When overridden in a derived class, returns the number of days in the specified year and era.</summary>
		/// <returns>The number of days in the specified year in the specified era.</returns>
		/// <param name="year">An integer that represents the year. </param>
		/// <param name="era">An integer that represents the era. </param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="year" /> is outside the range supported by the calendar.-or- <paramref name="era" /> is outside the range supported by the calendar. </exception>
		// Token: 0x0600361B RID: 13851
		public abstract int GetDaysInYear(int year, int era);

		/// <summary>When overridden in a derived class, returns the era in the specified <see cref="T:System.DateTime" />.</summary>
		/// <returns>An integer that represents the era in <paramref name="time" />.</returns>
		/// <param name="time">The <see cref="T:System.DateTime" /> to read. </param>
		// Token: 0x0600361C RID: 13852
		public abstract int GetEra(DateTime time);

		/// <summary>When overridden in a derived class, gets the list of eras in the current calendar.</summary>
		/// <returns>An array of integers that represents the eras in the current calendar.</returns>
		// Token: 0x17000847 RID: 2119
		// (get) Token: 0x0600361D RID: 13853
		public abstract int[] Eras { get; }

		/// <summary>When overridden in a derived class, returns the month in the specified <see cref="T:System.DateTime" />.</summary>
		/// <returns>A positive integer that represents the month in <paramref name="time" />.</returns>
		/// <param name="time">The <see cref="T:System.DateTime" /> to read. </param>
		// Token: 0x0600361E RID: 13854
		public abstract int GetMonth(DateTime time);

		/// <summary>When overridden in a derived class, returns the number of months in the specified year in the specified era.</summary>
		/// <returns>The number of months in the specified year in the specified era.</returns>
		/// <param name="year">An integer that represents the year. </param>
		/// <param name="era">An integer that represents the era. </param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="year" /> is outside the range supported by the calendar.-or- <paramref name="era" /> is outside the range supported by the calendar. </exception>
		// Token: 0x0600361F RID: 13855
		public abstract int GetMonthsInYear(int year, int era);

		/// <summary>When overridden in a derived class, returns the year in the specified <see cref="T:System.DateTime" />.</summary>
		/// <returns>An integer that represents the year in <paramref name="time" />.</returns>
		/// <param name="time">The <see cref="T:System.DateTime" /> to read. </param>
		// Token: 0x06003620 RID: 13856
		public abstract int GetYear(DateTime time);

		/// <summary>Determines whether the specified year in the current era is a leap year.</summary>
		/// <returns>true if the specified year is a leap year; otherwise, false.</returns>
		/// <param name="year">An integer that represents the year. </param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="year" /> is outside the range supported by the calendar. </exception>
		// Token: 0x06003621 RID: 13857 RVA: 0x000CEA9B File Offset: 0x000CCC9B
		public virtual bool IsLeapYear(int year)
		{
			return this.IsLeapYear(year, 0);
		}

		/// <summary>When overridden in a derived class, determines whether the specified year in the specified era is a leap year.</summary>
		/// <returns>true if the specified year is a leap year; otherwise, false.</returns>
		/// <param name="year">An integer that represents the year. </param>
		/// <param name="era">An integer that represents the era. </param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="year" /> is outside the range supported by the calendar.-or- <paramref name="era" /> is outside the range supported by the calendar. </exception>
		// Token: 0x06003622 RID: 13858
		public abstract bool IsLeapYear(int year, int era);

		/// <summary>Returns a <see cref="T:System.DateTime" /> that is set to the specified date and time in the current era.</summary>
		/// <returns>The <see cref="T:System.DateTime" /> that is set to the specified date and time in the current era.</returns>
		/// <param name="year">An integer that represents the year. </param>
		/// <param name="month">A positive integer that represents the month. </param>
		/// <param name="day">A positive integer that represents the day. </param>
		/// <param name="hour">An integer from 0 to 23 that represents the hour. </param>
		/// <param name="minute">An integer from 0 to 59 that represents the minute. </param>
		/// <param name="second">An integer from 0 to 59 that represents the second. </param>
		/// <param name="millisecond">An integer from 0 to 999 that represents the millisecond. </param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="year" /> is outside the range supported by the calendar.-or- <paramref name="month" /> is outside the range supported by the calendar.-or- <paramref name="day" /> is outside the range supported by the calendar.-or- <paramref name="hour" /> is less than zero or greater than 23.-or- <paramref name="minute" /> is less than zero or greater than 59.-or- <paramref name="second" /> is less than zero or greater than 59.-or- <paramref name="millisecond" /> is less than zero or greater than 999. </exception>
		// Token: 0x06003623 RID: 13859 RVA: 0x000CEAA8 File Offset: 0x000CCCA8
		public virtual DateTime ToDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond)
		{
			return this.ToDateTime(year, month, day, hour, minute, second, millisecond, 0);
		}

		/// <summary>When overridden in a derived class, returns a <see cref="T:System.DateTime" /> that is set to the specified date and time in the specified era.</summary>
		/// <returns>The <see cref="T:System.DateTime" /> that is set to the specified date and time in the current era.</returns>
		/// <param name="year">An integer that represents the year. </param>
		/// <param name="month">A positive integer that represents the month. </param>
		/// <param name="day">A positive integer that represents the day. </param>
		/// <param name="hour">An integer from 0 to 23 that represents the hour. </param>
		/// <param name="minute">An integer from 0 to 59 that represents the minute. </param>
		/// <param name="second">An integer from 0 to 59 that represents the second. </param>
		/// <param name="millisecond">An integer from 0 to 999 that represents the millisecond. </param>
		/// <param name="era">An integer that represents the era. </param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="year" /> is outside the range supported by the calendar.-or- <paramref name="month" /> is outside the range supported by the calendar.-or- <paramref name="day" /> is outside the range supported by the calendar.-or- <paramref name="hour" /> is less than zero or greater than 23.-or- <paramref name="minute" /> is less than zero or greater than 59.-or- <paramref name="second" /> is less than zero or greater than 59.-or- <paramref name="millisecond" /> is less than zero or greater than 999.-or- <paramref name="era" /> is outside the range supported by the calendar. </exception>
		// Token: 0x06003624 RID: 13860
		public abstract DateTime ToDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, int era);

		// Token: 0x06003625 RID: 13861 RVA: 0x000CEAC8 File Offset: 0x000CCCC8
		internal virtual bool TryToDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, int era, out DateTime result)
		{
			result = DateTime.MinValue;
			bool flag;
			try
			{
				result = this.ToDateTime(year, month, day, hour, minute, second, millisecond, era);
				flag = true;
			}
			catch (ArgumentException)
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x06003626 RID: 13862 RVA: 0x000CEB18 File Offset: 0x000CCD18
		internal virtual bool IsValidYear(int year, int era)
		{
			return year >= this.GetYear(this.MinSupportedDateTime) && year <= this.GetYear(this.MaxSupportedDateTime);
		}

		// Token: 0x06003627 RID: 13863 RVA: 0x000CEB3D File Offset: 0x000CCD3D
		internal virtual bool IsValidMonth(int year, int month, int era)
		{
			return this.IsValidYear(year, era) && month >= 1 && month <= this.GetMonthsInYear(year, era);
		}

		// Token: 0x06003628 RID: 13864 RVA: 0x000CEB5D File Offset: 0x000CCD5D
		internal virtual bool IsValidDay(int year, int month, int day, int era)
		{
			return this.IsValidMonth(year, month, era) && day >= 1 && day <= this.GetDaysInMonth(year, month, era);
		}

		/// <summary>Gets or sets the last year of a 100-year range that can be represented by a 2-digit year.</summary>
		/// <returns>The last year of a 100-year range that can be represented by a 2-digit year.</returns>
		/// <exception cref="T:System.InvalidOperationException">The current <see cref="T:System.Globalization.Calendar" /> object is read-only.</exception>
		// Token: 0x17000848 RID: 2120
		// (get) Token: 0x06003629 RID: 13865 RVA: 0x000CEB81 File Offset: 0x000CCD81
		// (set) Token: 0x0600362A RID: 13866 RVA: 0x000CEB89 File Offset: 0x000CCD89
		public virtual int TwoDigitYearMax
		{
			get
			{
				return this.twoDigitYearMax;
			}
			set
			{
				this.VerifyWritable();
				this.twoDigitYearMax = value;
			}
		}

		/// <summary>Converts the specified year to a four-digit year by using the <see cref="P:System.Globalization.Calendar.TwoDigitYearMax" /> property to determine the appropriate century.</summary>
		/// <returns>An integer that contains the four-digit representation of <paramref name="year" />.</returns>
		/// <param name="year">A two-digit or four-digit integer that represents the year to convert. </param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="year" /> is outside the range supported by the calendar. </exception>
		// Token: 0x0600362B RID: 13867 RVA: 0x000CEB98 File Offset: 0x000CCD98
		public virtual int ToFourDigitYear(int year)
		{
			if (year < 0)
			{
				throw new ArgumentOutOfRangeException("year", Environment.GetResourceString("Non-negative number required."));
			}
			if (year < 100)
			{
				return (this.TwoDigitYearMax / 100 - ((year > this.TwoDigitYearMax % 100) ? 1 : 0)) * 100 + year;
			}
			return year;
		}

		// Token: 0x0600362C RID: 13868 RVA: 0x000CEBE4 File Offset: 0x000CCDE4
		internal static long TimeToTicks(int hour, int minute, int second, int millisecond)
		{
			if (hour < 0 || hour >= 24 || minute < 0 || minute >= 60 || second < 0 || second >= 60)
			{
				throw new ArgumentOutOfRangeException(null, Environment.GetResourceString("Hour, Minute, and Second parameters describe an un-representable DateTime."));
			}
			if (millisecond < 0 || millisecond >= 1000)
			{
				throw new ArgumentOutOfRangeException("millisecond", string.Format(CultureInfo.InvariantCulture, Environment.GetResourceString("Valid values are between {0} and {1}, inclusive."), 0, 999));
			}
			return TimeSpan.TimeToTicks(hour, minute, second) + (long)millisecond * 10000L;
		}

		// Token: 0x0600362D RID: 13869 RVA: 0x000CEC6C File Offset: 0x000CCE6C
		internal static int GetSystemTwoDigitYearSetting(int CalID, int defaultYearValue)
		{
			int num = CalendarData.nativeGetTwoDigitYearMax(CalID);
			if (num < 0)
			{
				num = defaultYearValue;
			}
			return num;
		}

		// Token: 0x04001DBB RID: 7611
		internal const long TicksPerMillisecond = 10000L;

		// Token: 0x04001DBC RID: 7612
		internal const long TicksPerSecond = 10000000L;

		// Token: 0x04001DBD RID: 7613
		internal const long TicksPerMinute = 600000000L;

		// Token: 0x04001DBE RID: 7614
		internal const long TicksPerHour = 36000000000L;

		// Token: 0x04001DBF RID: 7615
		internal const long TicksPerDay = 864000000000L;

		// Token: 0x04001DC0 RID: 7616
		internal const int MillisPerSecond = 1000;

		// Token: 0x04001DC1 RID: 7617
		internal const int MillisPerMinute = 60000;

		// Token: 0x04001DC2 RID: 7618
		internal const int MillisPerHour = 3600000;

		// Token: 0x04001DC3 RID: 7619
		internal const int MillisPerDay = 86400000;

		// Token: 0x04001DC4 RID: 7620
		internal const int DaysPerYear = 365;

		// Token: 0x04001DC5 RID: 7621
		internal const int DaysPer4Years = 1461;

		// Token: 0x04001DC6 RID: 7622
		internal const int DaysPer100Years = 36524;

		// Token: 0x04001DC7 RID: 7623
		internal const int DaysPer400Years = 146097;

		// Token: 0x04001DC8 RID: 7624
		internal const int DaysTo10000 = 3652059;

		// Token: 0x04001DC9 RID: 7625
		internal const long MaxMillis = 315537897600000L;

		// Token: 0x04001DCA RID: 7626
		internal const int CAL_GREGORIAN = 1;

		// Token: 0x04001DCB RID: 7627
		internal const int CAL_GREGORIAN_US = 2;

		// Token: 0x04001DCC RID: 7628
		internal const int CAL_JAPAN = 3;

		// Token: 0x04001DCD RID: 7629
		internal const int CAL_TAIWAN = 4;

		// Token: 0x04001DCE RID: 7630
		internal const int CAL_KOREA = 5;

		// Token: 0x04001DCF RID: 7631
		internal const int CAL_HIJRI = 6;

		// Token: 0x04001DD0 RID: 7632
		internal const int CAL_THAI = 7;

		// Token: 0x04001DD1 RID: 7633
		internal const int CAL_HEBREW = 8;

		// Token: 0x04001DD2 RID: 7634
		internal const int CAL_GREGORIAN_ME_FRENCH = 9;

		// Token: 0x04001DD3 RID: 7635
		internal const int CAL_GREGORIAN_ARABIC = 10;

		// Token: 0x04001DD4 RID: 7636
		internal const int CAL_GREGORIAN_XLIT_ENGLISH = 11;

		// Token: 0x04001DD5 RID: 7637
		internal const int CAL_GREGORIAN_XLIT_FRENCH = 12;

		// Token: 0x04001DD6 RID: 7638
		internal const int CAL_JULIAN = 13;

		// Token: 0x04001DD7 RID: 7639
		internal const int CAL_JAPANESELUNISOLAR = 14;

		// Token: 0x04001DD8 RID: 7640
		internal const int CAL_CHINESELUNISOLAR = 15;

		// Token: 0x04001DD9 RID: 7641
		internal const int CAL_SAKA = 16;

		// Token: 0x04001DDA RID: 7642
		internal const int CAL_LUNAR_ETO_CHN = 17;

		// Token: 0x04001DDB RID: 7643
		internal const int CAL_LUNAR_ETO_KOR = 18;

		// Token: 0x04001DDC RID: 7644
		internal const int CAL_LUNAR_ETO_ROKUYOU = 19;

		// Token: 0x04001DDD RID: 7645
		internal const int CAL_KOREANLUNISOLAR = 20;

		// Token: 0x04001DDE RID: 7646
		internal const int CAL_TAIWANLUNISOLAR = 21;

		// Token: 0x04001DDF RID: 7647
		internal const int CAL_PERSIAN = 22;

		// Token: 0x04001DE0 RID: 7648
		internal const int CAL_UMALQURA = 23;

		// Token: 0x04001DE1 RID: 7649
		internal int m_currentEraValue = -1;

		// Token: 0x04001DE2 RID: 7650
		[OptionalField(VersionAdded = 2)]
		private bool m_isReadOnly;

		/// <summary>Represents the current era of the current calendar. </summary>
		// Token: 0x04001DE3 RID: 7651
		public const int CurrentEra = 0;

		// Token: 0x04001DE4 RID: 7652
		internal int twoDigitYearMax = -1;
	}
}
