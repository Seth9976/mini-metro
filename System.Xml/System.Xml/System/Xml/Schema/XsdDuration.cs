using System;
using System.Text;

namespace System.Xml.Schema
{
	// Token: 0x020002CD RID: 717
	internal struct XsdDuration
	{
		// Token: 0x06002164 RID: 8548 RVA: 0x000B7A08 File Offset: 0x000B5C08
		public XsdDuration(bool isNegative, int years, int months, int days, int hours, int minutes, int seconds, int nanoseconds)
		{
			if (years < 0)
			{
				throw new ArgumentOutOfRangeException("years");
			}
			if (months < 0)
			{
				throw new ArgumentOutOfRangeException("months");
			}
			if (days < 0)
			{
				throw new ArgumentOutOfRangeException("days");
			}
			if (hours < 0)
			{
				throw new ArgumentOutOfRangeException("hours");
			}
			if (minutes < 0)
			{
				throw new ArgumentOutOfRangeException("minutes");
			}
			if (seconds < 0)
			{
				throw new ArgumentOutOfRangeException("seconds");
			}
			if (nanoseconds < 0 || nanoseconds > 999999999)
			{
				throw new ArgumentOutOfRangeException("nanoseconds");
			}
			this.years = years;
			this.months = months;
			this.days = days;
			this.hours = hours;
			this.minutes = minutes;
			this.seconds = seconds;
			this.nanoseconds = (uint)nanoseconds;
			if (isNegative)
			{
				this.nanoseconds |= 2147483648U;
			}
		}

		// Token: 0x06002165 RID: 8549 RVA: 0x000B7AD7 File Offset: 0x000B5CD7
		public XsdDuration(TimeSpan timeSpan)
		{
			this = new XsdDuration(timeSpan, XsdDuration.DurationType.Duration);
		}

		// Token: 0x06002166 RID: 8550 RVA: 0x000B7AE4 File Offset: 0x000B5CE4
		public XsdDuration(TimeSpan timeSpan, XsdDuration.DurationType durationType)
		{
			long ticks = timeSpan.Ticks;
			bool flag;
			ulong num;
			if (ticks < 0L)
			{
				flag = true;
				num = (ulong)(-(ulong)ticks);
			}
			else
			{
				flag = false;
				num = (ulong)ticks;
			}
			if (durationType == XsdDuration.DurationType.YearMonthDuration)
			{
				int num2 = (int)(num / 315360000000000UL);
				int num3 = (int)(num % 315360000000000UL / 25920000000000UL);
				if (num3 == 12)
				{
					num2++;
					num3 = 0;
				}
				this = new XsdDuration(flag, num2, num3, 0, 0, 0, 0, 0);
				return;
			}
			this.nanoseconds = (uint)(num % 10000000UL) * 100U;
			if (flag)
			{
				this.nanoseconds |= 2147483648U;
			}
			this.years = 0;
			this.months = 0;
			this.days = (int)(num / 864000000000UL);
			this.hours = (int)(num / 36000000000UL % 24UL);
			this.minutes = (int)(num / 600000000UL % 60UL);
			this.seconds = (int)(num / 10000000UL % 60UL);
		}

		// Token: 0x06002167 RID: 8551 RVA: 0x000B7BD7 File Offset: 0x000B5DD7
		public XsdDuration(string s)
		{
			this = new XsdDuration(s, XsdDuration.DurationType.Duration);
		}

		// Token: 0x06002168 RID: 8552 RVA: 0x000B7BE4 File Offset: 0x000B5DE4
		public XsdDuration(string s, XsdDuration.DurationType durationType)
		{
			XsdDuration xsdDuration;
			Exception ex = XsdDuration.TryParse(s, durationType, out xsdDuration);
			if (ex != null)
			{
				throw ex;
			}
			this.years = xsdDuration.Years;
			this.months = xsdDuration.Months;
			this.days = xsdDuration.Days;
			this.hours = xsdDuration.Hours;
			this.minutes = xsdDuration.Minutes;
			this.seconds = xsdDuration.Seconds;
			this.nanoseconds = (uint)xsdDuration.Nanoseconds;
			if (xsdDuration.IsNegative)
			{
				this.nanoseconds |= 2147483648U;
			}
		}

		// Token: 0x17000841 RID: 2113
		// (get) Token: 0x06002169 RID: 8553 RVA: 0x000B7C76 File Offset: 0x000B5E76
		public bool IsNegative
		{
			get
			{
				return (this.nanoseconds & 2147483648U) > 0U;
			}
		}

		// Token: 0x17000842 RID: 2114
		// (get) Token: 0x0600216A RID: 8554 RVA: 0x000B7C87 File Offset: 0x000B5E87
		public int Years
		{
			get
			{
				return this.years;
			}
		}

		// Token: 0x17000843 RID: 2115
		// (get) Token: 0x0600216B RID: 8555 RVA: 0x000B7C8F File Offset: 0x000B5E8F
		public int Months
		{
			get
			{
				return this.months;
			}
		}

		// Token: 0x17000844 RID: 2116
		// (get) Token: 0x0600216C RID: 8556 RVA: 0x000B7C97 File Offset: 0x000B5E97
		public int Days
		{
			get
			{
				return this.days;
			}
		}

		// Token: 0x17000845 RID: 2117
		// (get) Token: 0x0600216D RID: 8557 RVA: 0x000B7C9F File Offset: 0x000B5E9F
		public int Hours
		{
			get
			{
				return this.hours;
			}
		}

		// Token: 0x17000846 RID: 2118
		// (get) Token: 0x0600216E RID: 8558 RVA: 0x000B7CA7 File Offset: 0x000B5EA7
		public int Minutes
		{
			get
			{
				return this.minutes;
			}
		}

		// Token: 0x17000847 RID: 2119
		// (get) Token: 0x0600216F RID: 8559 RVA: 0x000B7CAF File Offset: 0x000B5EAF
		public int Seconds
		{
			get
			{
				return this.seconds;
			}
		}

		// Token: 0x17000848 RID: 2120
		// (get) Token: 0x06002170 RID: 8560 RVA: 0x000B7CB7 File Offset: 0x000B5EB7
		public int Nanoseconds
		{
			get
			{
				return (int)(this.nanoseconds & 2147483647U);
			}
		}

		// Token: 0x06002171 RID: 8561 RVA: 0x000B7CC5 File Offset: 0x000B5EC5
		public TimeSpan ToTimeSpan()
		{
			return this.ToTimeSpan(XsdDuration.DurationType.Duration);
		}

		// Token: 0x06002172 RID: 8562 RVA: 0x000B7CD0 File Offset: 0x000B5ED0
		public TimeSpan ToTimeSpan(XsdDuration.DurationType durationType)
		{
			TimeSpan timeSpan;
			Exception ex = this.TryToTimeSpan(durationType, out timeSpan);
			if (ex != null)
			{
				throw ex;
			}
			return timeSpan;
		}

		// Token: 0x06002173 RID: 8563 RVA: 0x000B7CED File Offset: 0x000B5EED
		internal Exception TryToTimeSpan(out TimeSpan result)
		{
			return this.TryToTimeSpan(XsdDuration.DurationType.Duration, out result);
		}

		// Token: 0x06002174 RID: 8564 RVA: 0x000B7CF8 File Offset: 0x000B5EF8
		internal Exception TryToTimeSpan(XsdDuration.DurationType durationType, out TimeSpan result)
		{
			Exception ex = null;
			ulong num = 0UL;
			checked
			{
				try
				{
					if (durationType != XsdDuration.DurationType.DayTimeDuration)
					{
						num += ((ulong)this.years + (ulong)this.months / 12UL) * 365UL;
						num += (ulong)this.months % 12UL * 30UL;
					}
					if (durationType != XsdDuration.DurationType.YearMonthDuration)
					{
						num += (ulong)this.days;
						num *= 24UL;
						num += (ulong)this.hours;
						num *= 60UL;
						num += (ulong)this.minutes;
						num *= 60UL;
						num += (ulong)this.seconds;
						num *= 10000000UL;
						num += (ulong)this.Nanoseconds / 100UL;
					}
					else
					{
						num *= 864000000000UL;
					}
					if (this.IsNegative)
					{
						if (num == 9223372036854775808UL)
						{
							result = new TimeSpan(long.MinValue);
						}
						else
						{
							result = new TimeSpan(0L - (long)num);
						}
					}
					else
					{
						result = new TimeSpan((long)num);
					}
					return null;
				}
				catch (OverflowException)
				{
					result = TimeSpan.MinValue;
					ex = new OverflowException(Res.GetString("Value '{0}' was either too large or too small for {1}.", new object[] { durationType, "TimeSpan" }));
				}
				return ex;
			}
		}

		// Token: 0x06002175 RID: 8565 RVA: 0x000B7E38 File Offset: 0x000B6038
		public override string ToString()
		{
			return this.ToString(XsdDuration.DurationType.Duration);
		}

		// Token: 0x06002176 RID: 8566 RVA: 0x000B7E44 File Offset: 0x000B6044
		internal string ToString(XsdDuration.DurationType durationType)
		{
			StringBuilder stringBuilder = new StringBuilder(20);
			if (this.IsNegative)
			{
				stringBuilder.Append('-');
			}
			stringBuilder.Append('P');
			if (durationType != XsdDuration.DurationType.DayTimeDuration)
			{
				if (this.years != 0)
				{
					stringBuilder.Append(XmlConvert.ToString(this.years));
					stringBuilder.Append('Y');
				}
				if (this.months != 0)
				{
					stringBuilder.Append(XmlConvert.ToString(this.months));
					stringBuilder.Append('M');
				}
			}
			if (durationType != XsdDuration.DurationType.YearMonthDuration)
			{
				if (this.days != 0)
				{
					stringBuilder.Append(XmlConvert.ToString(this.days));
					stringBuilder.Append('D');
				}
				if (this.hours != 0 || this.minutes != 0 || this.seconds != 0 || this.Nanoseconds != 0)
				{
					stringBuilder.Append('T');
					if (this.hours != 0)
					{
						stringBuilder.Append(XmlConvert.ToString(this.hours));
						stringBuilder.Append('H');
					}
					if (this.minutes != 0)
					{
						stringBuilder.Append(XmlConvert.ToString(this.minutes));
						stringBuilder.Append('M');
					}
					int num = this.Nanoseconds;
					if (this.seconds != 0 || num != 0)
					{
						stringBuilder.Append(XmlConvert.ToString(this.seconds));
						if (num != 0)
						{
							stringBuilder.Append('.');
							int length = stringBuilder.Length;
							stringBuilder.Length += 9;
							int num2 = stringBuilder.Length - 1;
							for (int i = num2; i >= length; i--)
							{
								int num3 = num % 10;
								stringBuilder[i] = (char)(num3 + 48);
								if (num2 == i && num3 == 0)
								{
									num2--;
								}
								num /= 10;
							}
							stringBuilder.Length = num2 + 1;
						}
						stringBuilder.Append('S');
					}
				}
				if (stringBuilder[stringBuilder.Length - 1] == 'P')
				{
					stringBuilder.Append("T0S");
				}
			}
			else if (stringBuilder[stringBuilder.Length - 1] == 'P')
			{
				stringBuilder.Append("0M");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06002177 RID: 8567 RVA: 0x000B8036 File Offset: 0x000B6236
		internal static Exception TryParse(string s, out XsdDuration result)
		{
			return XsdDuration.TryParse(s, XsdDuration.DurationType.Duration, out result);
		}

		// Token: 0x06002178 RID: 8568 RVA: 0x000B8040 File Offset: 0x000B6240
		internal static Exception TryParse(string s, XsdDuration.DurationType durationType, out XsdDuration result)
		{
			XsdDuration.Parts parts = XsdDuration.Parts.HasNone;
			result = default(XsdDuration);
			s = s.Trim();
			int length = s.Length;
			int num = 0;
			int i = 0;
			if (num < length)
			{
				if (s[num] == '-')
				{
					num++;
					result.nanoseconds = 2147483648U;
				}
				else
				{
					result.nanoseconds = 0U;
				}
				if (num < length && s[num++] == 'P')
				{
					int num2;
					if (XsdDuration.TryParseDigits(s, ref num, false, out num2, out i) == null)
					{
						if (num >= length)
						{
							goto IL_02B5;
						}
						if (s[num] == 'Y')
						{
							if (i == 0)
							{
								goto IL_02B5;
							}
							parts |= XsdDuration.Parts.HasYears;
							result.years = num2;
							if (++num == length)
							{
								goto IL_0298;
							}
							if (XsdDuration.TryParseDigits(s, ref num, false, out num2, out i) != null)
							{
								goto IL_02D8;
							}
							if (num >= length)
							{
								goto IL_02B5;
							}
						}
						if (s[num] == 'M')
						{
							if (i == 0)
							{
								goto IL_02B5;
							}
							parts |= XsdDuration.Parts.HasMonths;
							result.months = num2;
							if (++num == length)
							{
								goto IL_0298;
							}
							if (XsdDuration.TryParseDigits(s, ref num, false, out num2, out i) != null)
							{
								goto IL_02D8;
							}
							if (num >= length)
							{
								goto IL_02B5;
							}
						}
						if (s[num] == 'D')
						{
							if (i == 0)
							{
								goto IL_02B5;
							}
							parts |= XsdDuration.Parts.HasDays;
							result.days = num2;
							if (++num == length)
							{
								goto IL_0298;
							}
							if (XsdDuration.TryParseDigits(s, ref num, false, out num2, out i) != null)
							{
								goto IL_02D8;
							}
							if (num >= length)
							{
								goto IL_02B5;
							}
						}
						if (s[num] == 'T')
						{
							if (i != 0)
							{
								goto IL_02B5;
							}
							num++;
							if (XsdDuration.TryParseDigits(s, ref num, false, out num2, out i) != null)
							{
								goto IL_02D8;
							}
							if (num >= length)
							{
								goto IL_02B5;
							}
							if (s[num] == 'H')
							{
								if (i == 0)
								{
									goto IL_02B5;
								}
								parts |= XsdDuration.Parts.HasHours;
								result.hours = num2;
								if (++num == length)
								{
									goto IL_0298;
								}
								if (XsdDuration.TryParseDigits(s, ref num, false, out num2, out i) != null)
								{
									goto IL_02D8;
								}
								if (num >= length)
								{
									goto IL_02B5;
								}
							}
							if (s[num] == 'M')
							{
								if (i == 0)
								{
									goto IL_02B5;
								}
								parts |= XsdDuration.Parts.HasMinutes;
								result.minutes = num2;
								if (++num == length)
								{
									goto IL_0298;
								}
								if (XsdDuration.TryParseDigits(s, ref num, false, out num2, out i) != null)
								{
									goto IL_02D8;
								}
								if (num >= length)
								{
									goto IL_02B5;
								}
							}
							if (s[num] == '.')
							{
								num++;
								parts |= XsdDuration.Parts.HasSeconds;
								result.seconds = num2;
								if (XsdDuration.TryParseDigits(s, ref num, true, out num2, out i) != null)
								{
									goto IL_02D8;
								}
								if (i == 0)
								{
									num2 = 0;
								}
								while (i > 9)
								{
									num2 /= 10;
									i--;
								}
								while (i < 9)
								{
									num2 *= 10;
									i++;
								}
								result.nanoseconds |= (uint)num2;
								if (num >= length || s[num] != 'S')
								{
									goto IL_02B5;
								}
								if (++num == length)
								{
									goto IL_0298;
								}
							}
							else if (s[num] == 'S')
							{
								if (i == 0)
								{
									goto IL_02B5;
								}
								parts |= XsdDuration.Parts.HasSeconds;
								result.seconds = num2;
								if (++num == length)
								{
									goto IL_0298;
								}
							}
						}
						if (i != 0 || num != length)
						{
							goto IL_02B5;
						}
						IL_0298:
						if (parts != XsdDuration.Parts.HasNone)
						{
							if (durationType == XsdDuration.DurationType.DayTimeDuration)
							{
								if ((parts & (XsdDuration.Parts)3) != XsdDuration.Parts.HasNone)
								{
									goto IL_02B5;
								}
							}
							else if (durationType == XsdDuration.DurationType.YearMonthDuration && (parts & (XsdDuration.Parts)(-4)) != XsdDuration.Parts.HasNone)
							{
								goto IL_02B5;
							}
							return null;
						}
						goto IL_02B5;
					}
					IL_02D8:
					return new OverflowException(Res.GetString("Value '{0}' was either too large or too small for {1}.", new object[] { s, durationType }));
				}
			}
			IL_02B5:
			return new FormatException(Res.GetString("The string '{0}' is not a valid {1} value.", new object[] { s, durationType }));
		}

		// Token: 0x06002179 RID: 8569 RVA: 0x000B8348 File Offset: 0x000B6548
		private static string TryParseDigits(string s, ref int offset, bool eatDigits, out int result, out int numDigits)
		{
			int num = offset;
			int length = s.Length;
			result = 0;
			numDigits = 0;
			while (offset < length && s[offset] >= '0' && s[offset] <= '9')
			{
				int num2 = (int)(s[offset] - '0');
				if (result > (2147483647 - num2) / 10)
				{
					if (!eatDigits)
					{
						return "Value '{0}' was either too large or too small for {1}.";
					}
					numDigits = offset - num;
					while (offset < length && s[offset] >= '0' && s[offset] <= '9')
					{
						offset++;
					}
					return null;
				}
				else
				{
					result = result * 10 + num2;
					offset++;
				}
			}
			numDigits = offset - num;
			return null;
		}

		// Token: 0x04000F23 RID: 3875
		private int years;

		// Token: 0x04000F24 RID: 3876
		private int months;

		// Token: 0x04000F25 RID: 3877
		private int days;

		// Token: 0x04000F26 RID: 3878
		private int hours;

		// Token: 0x04000F27 RID: 3879
		private int minutes;

		// Token: 0x04000F28 RID: 3880
		private int seconds;

		// Token: 0x04000F29 RID: 3881
		private uint nanoseconds;

		// Token: 0x020002CE RID: 718
		private enum Parts
		{
			// Token: 0x04000F2B RID: 3883
			HasNone,
			// Token: 0x04000F2C RID: 3884
			HasYears,
			// Token: 0x04000F2D RID: 3885
			HasMonths,
			// Token: 0x04000F2E RID: 3886
			HasDays = 4,
			// Token: 0x04000F2F RID: 3887
			HasHours = 8,
			// Token: 0x04000F30 RID: 3888
			HasMinutes = 16,
			// Token: 0x04000F31 RID: 3889
			HasSeconds = 32
		}

		// Token: 0x020002CF RID: 719
		public enum DurationType
		{
			// Token: 0x04000F33 RID: 3891
			Duration,
			// Token: 0x04000F34 RID: 3892
			YearMonthDuration,
			// Token: 0x04000F35 RID: 3893
			DayTimeDuration
		}
	}
}
