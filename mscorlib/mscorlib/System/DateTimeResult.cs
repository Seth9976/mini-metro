using System;
using System.Globalization;

namespace System
{
	// Token: 0x020000ED RID: 237
	internal ref struct DateTimeResult
	{
		// Token: 0x060007FF RID: 2047 RVA: 0x000251BC File Offset: 0x000233BC
		internal void Init(ReadOnlySpan<char> originalDateTimeString)
		{
			this.originalDateTimeString = originalDateTimeString;
			this.Year = -1;
			this.Month = -1;
			this.Day = -1;
			this.fraction = -1.0;
			this.era = -1;
		}

		// Token: 0x06000800 RID: 2048 RVA: 0x000251F0 File Offset: 0x000233F0
		internal void SetDate(int year, int month, int day)
		{
			this.Year = year;
			this.Month = month;
			this.Day = day;
		}

		// Token: 0x06000801 RID: 2049 RVA: 0x00025207 File Offset: 0x00023407
		internal void SetBadFormatSpecifierFailure()
		{
			this.SetBadFormatSpecifierFailure(ReadOnlySpan<char>.Empty);
		}

		// Token: 0x06000802 RID: 2050 RVA: 0x00025214 File Offset: 0x00023414
		internal void SetBadFormatSpecifierFailure(ReadOnlySpan<char> failedFormatSpecifier)
		{
			this.failure = ParseFailureKind.FormatWithFormatSpecifier;
			this.failureMessageID = "Format specifier was invalid.";
			this.failedFormatSpecifier = failedFormatSpecifier;
		}

		// Token: 0x06000803 RID: 2051 RVA: 0x0002522F File Offset: 0x0002342F
		internal void SetBadDateTimeFailure()
		{
			this.failure = ParseFailureKind.FormatWithOriginalDateTime;
			this.failureMessageID = "String was not recognized as a valid DateTime.";
			this.failureMessageFormatArgument = null;
		}

		// Token: 0x06000804 RID: 2052 RVA: 0x0002524A File Offset: 0x0002344A
		internal void SetFailure(ParseFailureKind failure, string failureMessageID)
		{
			this.failure = failure;
			this.failureMessageID = failureMessageID;
			this.failureMessageFormatArgument = null;
		}

		// Token: 0x06000805 RID: 2053 RVA: 0x00025261 File Offset: 0x00023461
		internal void SetFailure(ParseFailureKind failure, string failureMessageID, object failureMessageFormatArgument)
		{
			this.failure = failure;
			this.failureMessageID = failureMessageID;
			this.failureMessageFormatArgument = failureMessageFormatArgument;
		}

		// Token: 0x06000806 RID: 2054 RVA: 0x00025278 File Offset: 0x00023478
		internal void SetFailure(ParseFailureKind failure, string failureMessageID, object failureMessageFormatArgument, string failureArgumentName)
		{
			this.failure = failure;
			this.failureMessageID = failureMessageID;
			this.failureMessageFormatArgument = failureMessageFormatArgument;
			this.failureArgumentName = failureArgumentName;
		}

		// Token: 0x040003B5 RID: 949
		internal int Year;

		// Token: 0x040003B6 RID: 950
		internal int Month;

		// Token: 0x040003B7 RID: 951
		internal int Day;

		// Token: 0x040003B8 RID: 952
		internal int Hour;

		// Token: 0x040003B9 RID: 953
		internal int Minute;

		// Token: 0x040003BA RID: 954
		internal int Second;

		// Token: 0x040003BB RID: 955
		internal double fraction;

		// Token: 0x040003BC RID: 956
		internal int era;

		// Token: 0x040003BD RID: 957
		internal ParseFlags flags;

		// Token: 0x040003BE RID: 958
		internal TimeSpan timeZoneOffset;

		// Token: 0x040003BF RID: 959
		internal Calendar calendar;

		// Token: 0x040003C0 RID: 960
		internal DateTime parsedDate;

		// Token: 0x040003C1 RID: 961
		internal ParseFailureKind failure;

		// Token: 0x040003C2 RID: 962
		internal string failureMessageID;

		// Token: 0x040003C3 RID: 963
		internal object failureMessageFormatArgument;

		// Token: 0x040003C4 RID: 964
		internal string failureArgumentName;

		// Token: 0x040003C5 RID: 965
		internal ReadOnlySpan<char> originalDateTimeString;

		// Token: 0x040003C6 RID: 966
		internal ReadOnlySpan<char> failedFormatSpecifier;
	}
}
