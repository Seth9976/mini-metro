using System;
using System.Globalization;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;

namespace System.Security.Cryptography
{
	// Token: 0x020001ED RID: 493
	internal class DerSequenceReader
	{
		// Token: 0x17000229 RID: 553
		// (set) Token: 0x06000BA9 RID: 2985 RVA: 0x00038207 File Offset: 0x00036407
		private int ContentLength
		{
			[CompilerGenerated]
			set
			{
				this.<ContentLength>k__BackingField = value;
			}
		}

		// Token: 0x06000BAA RID: 2986 RVA: 0x00038210 File Offset: 0x00036410
		internal DerSequenceReader(byte[] data)
			: this(data, 0, data.Length)
		{
		}

		// Token: 0x06000BAB RID: 2987 RVA: 0x0003821D File Offset: 0x0003641D
		internal DerSequenceReader(byte[] data, int offset, int length)
			: this(DerSequenceReader.DerTag.Sequence, data, offset, length)
		{
		}

		// Token: 0x06000BAC RID: 2988 RVA: 0x0003822C File Offset: 0x0003642C
		private DerSequenceReader(DerSequenceReader.DerTag tagToEat, byte[] data, int offset, int length)
		{
			if (offset < 0 || length < 2 || length > data.Length - offset)
			{
				throw new CryptographicException("ASN1 corrupted data.");
			}
			this._data = data;
			this._end = offset + length;
			this._position = offset;
			this.EatTag(tagToEat);
			int num = this.EatLength();
			this.ContentLength = num;
			this._end = this._position + num;
		}

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x06000BAD RID: 2989 RVA: 0x00038297 File Offset: 0x00036497
		internal bool HasData
		{
			get
			{
				return this._position < this._end;
			}
		}

		// Token: 0x06000BAE RID: 2990 RVA: 0x000382A7 File Offset: 0x000364A7
		internal byte PeekTag()
		{
			if (!this.HasData)
			{
				throw new CryptographicException("ASN1 corrupted data.");
			}
			byte b = this._data[this._position];
			if ((b & 31) == 31)
			{
				throw new CryptographicException("ASN1 corrupted data.");
			}
			return b;
		}

		// Token: 0x06000BAF RID: 2991 RVA: 0x000382DC File Offset: 0x000364DC
		internal void SkipValue()
		{
			this.EatTag((DerSequenceReader.DerTag)this.PeekTag());
			int num = this.EatLength();
			this._position += num;
		}

		// Token: 0x06000BB0 RID: 2992 RVA: 0x0003830C File Offset: 0x0003650C
		internal byte[] ReadNextEncodedValue()
		{
			this.PeekTag();
			int num2;
			int num = DerSequenceReader.ScanContentLength(this._data, this._position + 1, this._end, out num2);
			int num3 = 1 + num2 + num;
			byte[] array = new byte[num3];
			Buffer.BlockCopy(this._data, this._position, array, 0, num3);
			this._position += num3;
			return array;
		}

		// Token: 0x06000BB1 RID: 2993 RVA: 0x0003836C File Offset: 0x0003656C
		internal bool ReadBoolean()
		{
			this.EatTag(DerSequenceReader.DerTag.Boolean);
			int num = this.EatLength();
			if (num != 1)
			{
				throw new CryptographicException("ASN1 corrupted data.");
			}
			bool flag = this._data[this._position] > 0;
			this._position += num;
			return flag;
		}

		// Token: 0x06000BB2 RID: 2994 RVA: 0x000383B4 File Offset: 0x000365B4
		internal int ReadInteger()
		{
			byte[] array = this.ReadIntegerBytes();
			Array.Reverse<byte>(array);
			return (int)new BigInteger(array);
		}

		// Token: 0x06000BB3 RID: 2995 RVA: 0x000383D9 File Offset: 0x000365D9
		internal byte[] ReadIntegerBytes()
		{
			this.EatTag(DerSequenceReader.DerTag.Integer);
			return this.ReadContentAsBytes();
		}

		// Token: 0x06000BB4 RID: 2996 RVA: 0x000383E8 File Offset: 0x000365E8
		internal byte[] ReadBitString()
		{
			this.EatTag(DerSequenceReader.DerTag.BitString);
			int num = this.EatLength();
			if (num < 1)
			{
				throw new CryptographicException("ASN1 corrupted data.");
			}
			if (this._data[this._position] > 7)
			{
				throw new CryptographicException("ASN1 corrupted data.");
			}
			num--;
			this._position++;
			byte[] array = new byte[num];
			Buffer.BlockCopy(this._data, this._position, array, 0, num);
			this._position += num;
			return array;
		}

		// Token: 0x06000BB5 RID: 2997 RVA: 0x00038469 File Offset: 0x00036669
		internal byte[] ReadOctetString()
		{
			this.EatTag(DerSequenceReader.DerTag.OctetString);
			return this.ReadContentAsBytes();
		}

		// Token: 0x06000BB6 RID: 2998 RVA: 0x00038478 File Offset: 0x00036678
		internal string ReadOidAsString()
		{
			this.EatTag(DerSequenceReader.DerTag.ObjectIdentifier);
			int num = this.EatLength();
			if (num < 1)
			{
				throw new CryptographicException("ASN1 corrupted data.");
			}
			StringBuilder stringBuilder = new StringBuilder(num * 4);
			byte b = this._data[this._position];
			byte b2 = b / 40;
			byte b3 = b % 40;
			stringBuilder.Append(b2);
			stringBuilder.Append('.');
			stringBuilder.Append(b3);
			bool flag = true;
			BigInteger bigInteger = new BigInteger(0);
			for (int i = 1; i < num; i++)
			{
				byte b4 = this._data[this._position + i];
				byte b5 = b4 & 127;
				if (flag)
				{
					stringBuilder.Append('.');
					flag = false;
				}
				bigInteger <<= 7;
				bigInteger += b5;
				if (b4 == b5)
				{
					stringBuilder.Append(bigInteger);
					bigInteger = 0;
					flag = true;
				}
			}
			this._position += num;
			return stringBuilder.ToString();
		}

		// Token: 0x06000BB7 RID: 2999 RVA: 0x0003856C File Offset: 0x0003676C
		internal string ReadUtf8String()
		{
			this.EatTag(DerSequenceReader.DerTag.UTF8String);
			int num = this.EatLength();
			string @string = Encoding.UTF8.GetString(this._data, this._position, num);
			this._position += num;
			return DerSequenceReader.TrimTrailingNulls(@string);
		}

		// Token: 0x06000BB8 RID: 3000 RVA: 0x000385B4 File Offset: 0x000367B4
		private DerSequenceReader ReadCollectionWithTag(DerSequenceReader.DerTag expected)
		{
			DerSequenceReader.CheckTag(expected, this._data, this._position);
			int num2;
			int num = DerSequenceReader.ScanContentLength(this._data, this._position + 1, this._end, out num2);
			int num3 = 1 + num2 + num;
			DerSequenceReader derSequenceReader = new DerSequenceReader(expected, this._data, this._position, num3);
			this._position += num3;
			return derSequenceReader;
		}

		// Token: 0x06000BB9 RID: 3001 RVA: 0x00038616 File Offset: 0x00036816
		internal DerSequenceReader ReadSequence()
		{
			return this.ReadCollectionWithTag(DerSequenceReader.DerTag.Sequence);
		}

		// Token: 0x06000BBA RID: 3002 RVA: 0x00038620 File Offset: 0x00036820
		internal DerSequenceReader ReadSet()
		{
			return this.ReadCollectionWithTag(DerSequenceReader.DerTag.Set);
		}

		// Token: 0x06000BBB RID: 3003 RVA: 0x0003862C File Offset: 0x0003682C
		internal string ReadPrintableString()
		{
			this.EatTag(DerSequenceReader.DerTag.PrintableString);
			int num = this.EatLength();
			string @string = Encoding.ASCII.GetString(this._data, this._position, num);
			this._position += num;
			return DerSequenceReader.TrimTrailingNulls(@string);
		}

		// Token: 0x06000BBC RID: 3004 RVA: 0x00038674 File Offset: 0x00036874
		internal string ReadIA5String()
		{
			this.EatTag(DerSequenceReader.DerTag.IA5String);
			int num = this.EatLength();
			string @string = Encoding.ASCII.GetString(this._data, this._position, num);
			this._position += num;
			return DerSequenceReader.TrimTrailingNulls(@string);
		}

		// Token: 0x06000BBD RID: 3005 RVA: 0x000386BC File Offset: 0x000368BC
		internal string ReadT61String()
		{
			this.EatTag(DerSequenceReader.DerTag.T61String);
			int num = this.EatLength();
			Encoding encoding = LazyInitializer.EnsureInitialized<Encoding>(ref DerSequenceReader.s_utf8EncodingWithExceptionFallback, () => new UTF8Encoding(false, true));
			Encoding encoding2 = LazyInitializer.EnsureInitialized<Encoding>(ref DerSequenceReader.s_latin1Encoding, () => Encoding.GetEncoding("iso-8859-1"));
			string text;
			try
			{
				text = encoding.GetString(this._data, this._position, num);
			}
			catch (DecoderFallbackException)
			{
				text = encoding2.GetString(this._data, this._position, num);
			}
			this._position += num;
			return DerSequenceReader.TrimTrailingNulls(text);
		}

		// Token: 0x06000BBE RID: 3006 RVA: 0x00038780 File Offset: 0x00036980
		internal DateTime ReadX509Date()
		{
			DerSequenceReader.DerTag derTag = (DerSequenceReader.DerTag)this.PeekTag();
			if (derTag == DerSequenceReader.DerTag.UTCTime)
			{
				return this.ReadUtcTime();
			}
			if (derTag != DerSequenceReader.DerTag.GeneralizedTime)
			{
				throw new CryptographicException("ASN1 corrupted data.");
			}
			return this.ReadGeneralizedTime();
		}

		// Token: 0x06000BBF RID: 3007 RVA: 0x000387B8 File Offset: 0x000369B8
		internal DateTime ReadUtcTime()
		{
			return this.ReadTime(DerSequenceReader.DerTag.UTCTime, "yyMMddHHmmss'Z'");
		}

		// Token: 0x06000BC0 RID: 3008 RVA: 0x000387C7 File Offset: 0x000369C7
		internal DateTime ReadGeneralizedTime()
		{
			return this.ReadTime(DerSequenceReader.DerTag.GeneralizedTime, "yyyyMMddHHmmss'Z'");
		}

		// Token: 0x06000BC1 RID: 3009 RVA: 0x000387D8 File Offset: 0x000369D8
		internal string ReadBMPString()
		{
			this.EatTag(DerSequenceReader.DerTag.BMPString);
			int num = this.EatLength();
			string @string = Encoding.BigEndianUnicode.GetString(this._data, this._position, num);
			this._position += num;
			return DerSequenceReader.TrimTrailingNulls(@string);
		}

		// Token: 0x06000BC2 RID: 3010 RVA: 0x00038820 File Offset: 0x00036A20
		private static string TrimTrailingNulls(string value)
		{
			if (value != null && value.Length > 0)
			{
				int num = value.Length;
				while (num > 0 && value[num - 1] == '\0')
				{
					num--;
				}
				if (num != value.Length)
				{
					return value.Substring(0, num);
				}
			}
			return value;
		}

		// Token: 0x06000BC3 RID: 3011 RVA: 0x00038868 File Offset: 0x00036A68
		private DateTime ReadTime(DerSequenceReader.DerTag timeTag, string formatString)
		{
			this.EatTag(timeTag);
			int num = this.EatLength();
			string @string = Encoding.ASCII.GetString(this._data, this._position, num);
			this._position += num;
			DateTimeFormatInfo dateTimeFormatInfo = LazyInitializer.EnsureInitialized<DateTimeFormatInfo>(ref DerSequenceReader.s_validityDateTimeFormatInfo, delegate
			{
				DateTimeFormatInfo dateTimeFormatInfo2 = (DateTimeFormatInfo)CultureInfo.InvariantCulture.DateTimeFormat.Clone();
				dateTimeFormatInfo2.Calendar.TwoDigitYearMax = 2049;
				return dateTimeFormatInfo2;
			});
			DateTime dateTime;
			if (!DateTime.TryParseExact(@string, formatString, dateTimeFormatInfo, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out dateTime))
			{
				throw new CryptographicException("ASN1 corrupted data.");
			}
			return dateTime;
		}

		// Token: 0x06000BC4 RID: 3012 RVA: 0x000388EC File Offset: 0x00036AEC
		private byte[] ReadContentAsBytes()
		{
			int num = this.EatLength();
			byte[] array = new byte[num];
			Buffer.BlockCopy(this._data, this._position, array, 0, num);
			this._position += num;
			return array;
		}

		// Token: 0x06000BC5 RID: 3013 RVA: 0x0003892A File Offset: 0x00036B2A
		private void EatTag(DerSequenceReader.DerTag expected)
		{
			if (!this.HasData)
			{
				throw new CryptographicException("ASN1 corrupted data.");
			}
			DerSequenceReader.CheckTag(expected, this._data, this._position);
			this._position++;
		}

		// Token: 0x06000BC6 RID: 3014 RVA: 0x00038960 File Offset: 0x00036B60
		private static void CheckTag(DerSequenceReader.DerTag expected, byte[] data, int position)
		{
			if (position >= data.Length)
			{
				throw new CryptographicException("ASN1 corrupted data.");
			}
			byte b = data[position];
			byte b2 = b & 31;
			if (b2 == 31)
			{
				throw new CryptographicException("ASN1 corrupted data.");
			}
			if ((b & 128) != 0)
			{
				return;
			}
			if ((byte)(expected & (DerSequenceReader.DerTag)31) != b2)
			{
				throw new CryptographicException("ASN1 corrupted data.");
			}
		}

		// Token: 0x06000BC7 RID: 3015 RVA: 0x000389B4 File Offset: 0x00036BB4
		private int EatLength()
		{
			int num2;
			int num = DerSequenceReader.ScanContentLength(this._data, this._position, this._end, out num2);
			this._position += num2;
			return num;
		}

		// Token: 0x06000BC8 RID: 3016 RVA: 0x000389E8 File Offset: 0x00036BE8
		private static int ScanContentLength(byte[] data, int offset, int end, out int bytesConsumed)
		{
			if (offset >= end)
			{
				throw new CryptographicException("ASN1 corrupted data.");
			}
			byte b = data[offset];
			if (b < 128)
			{
				bytesConsumed = 1;
				if ((int)b > end - offset - bytesConsumed)
				{
					throw new CryptographicException("ASN1 corrupted data.");
				}
				return (int)b;
			}
			else
			{
				int num = (int)(b & 127);
				if (num > 4)
				{
					throw new CryptographicException("ASN1 corrupted data.");
				}
				bytesConsumed = 1 + num;
				if (bytesConsumed > end - offset)
				{
					throw new CryptographicException("ASN1 corrupted data.");
				}
				if (bytesConsumed == 1)
				{
					throw new CryptographicException("ASN1 corrupted data.");
				}
				int num2 = offset + bytesConsumed;
				int num3 = 0;
				for (int i = offset + 1; i < num2; i++)
				{
					num3 <<= 8;
					num3 |= (int)data[i];
				}
				if (num3 < 0)
				{
					throw new CryptographicException("ASN1 corrupted data.");
				}
				if (num3 > end - offset - bytesConsumed)
				{
					throw new CryptographicException("ASN1 corrupted data.");
				}
				return num3;
			}
		}

		// Token: 0x0400087D RID: 2173
		internal static DateTimeFormatInfo s_validityDateTimeFormatInfo;

		// Token: 0x0400087E RID: 2174
		private static Encoding s_utf8EncodingWithExceptionFallback;

		// Token: 0x0400087F RID: 2175
		private static Encoding s_latin1Encoding;

		// Token: 0x04000880 RID: 2176
		private readonly byte[] _data;

		// Token: 0x04000881 RID: 2177
		private readonly int _end;

		// Token: 0x04000882 RID: 2178
		private int _position;

		// Token: 0x020001EE RID: 494
		internal enum DerTag : byte
		{
			// Token: 0x04000885 RID: 2181
			Boolean = 1,
			// Token: 0x04000886 RID: 2182
			Integer,
			// Token: 0x04000887 RID: 2183
			BitString,
			// Token: 0x04000888 RID: 2184
			OctetString,
			// Token: 0x04000889 RID: 2185
			Null,
			// Token: 0x0400088A RID: 2186
			ObjectIdentifier,
			// Token: 0x0400088B RID: 2187
			UTF8String = 12,
			// Token: 0x0400088C RID: 2188
			Sequence = 16,
			// Token: 0x0400088D RID: 2189
			Set,
			// Token: 0x0400088E RID: 2190
			PrintableString = 19,
			// Token: 0x0400088F RID: 2191
			T61String,
			// Token: 0x04000890 RID: 2192
			IA5String = 22,
			// Token: 0x04000891 RID: 2193
			UTCTime,
			// Token: 0x04000892 RID: 2194
			GeneralizedTime,
			// Token: 0x04000893 RID: 2195
			BMPString = 30
		}
	}
}
