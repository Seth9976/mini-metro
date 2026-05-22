using System;
using System.Text;

namespace System.Xml
{
	// Token: 0x020000CB RID: 203
	internal class Ucs4Encoding : Encoding
	{
		// Token: 0x1700030D RID: 781
		// (get) Token: 0x06000BBD RID: 3005 RVA: 0x00035D8A File Offset: 0x00033F8A
		public override string WebName
		{
			get
			{
				return this.EncodingName;
			}
		}

		// Token: 0x06000BBE RID: 3006 RVA: 0x00035D92 File Offset: 0x00033F92
		public override Decoder GetDecoder()
		{
			return this.ucs4Decoder;
		}

		// Token: 0x06000BBF RID: 3007 RVA: 0x00035D9A File Offset: 0x00033F9A
		public override int GetByteCount(char[] chars, int index, int count)
		{
			return checked(count * 4);
		}

		// Token: 0x06000BC0 RID: 3008 RVA: 0x0000A0F7 File Offset: 0x000082F7
		public override byte[] GetBytes(string s)
		{
			return null;
		}

		// Token: 0x06000BC1 RID: 3009 RVA: 0x00004CFD File Offset: 0x00002EFD
		public override int GetBytes(char[] chars, int charIndex, int charCount, byte[] bytes, int byteIndex)
		{
			return 0;
		}

		// Token: 0x06000BC2 RID: 3010 RVA: 0x00004CFD File Offset: 0x00002EFD
		public override int GetMaxByteCount(int charCount)
		{
			return 0;
		}

		// Token: 0x06000BC3 RID: 3011 RVA: 0x00035D9F File Offset: 0x00033F9F
		public override int GetCharCount(byte[] bytes, int index, int count)
		{
			return this.ucs4Decoder.GetCharCount(bytes, index, count);
		}

		// Token: 0x06000BC4 RID: 3012 RVA: 0x00035DAF File Offset: 0x00033FAF
		public override int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex)
		{
			return this.ucs4Decoder.GetChars(bytes, byteIndex, byteCount, chars, charIndex);
		}

		// Token: 0x06000BC5 RID: 3013 RVA: 0x00035DC3 File Offset: 0x00033FC3
		public override int GetMaxCharCount(int byteCount)
		{
			return (byteCount + 3) / 4;
		}

		// Token: 0x1700030E RID: 782
		// (get) Token: 0x06000BC6 RID: 3014 RVA: 0x00004CFD File Offset: 0x00002EFD
		public override int CodePage
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x06000BC7 RID: 3015 RVA: 0x0000A0F7 File Offset: 0x000082F7
		public override Encoder GetEncoder()
		{
			return null;
		}

		// Token: 0x1700030F RID: 783
		// (get) Token: 0x06000BC8 RID: 3016 RVA: 0x00035DCA File Offset: 0x00033FCA
		internal static Encoding UCS4_Littleendian
		{
			get
			{
				return new Ucs4Encoding4321();
			}
		}

		// Token: 0x17000310 RID: 784
		// (get) Token: 0x06000BC9 RID: 3017 RVA: 0x00035DD1 File Offset: 0x00033FD1
		internal static Encoding UCS4_Bigendian
		{
			get
			{
				return new Ucs4Encoding1234();
			}
		}

		// Token: 0x17000311 RID: 785
		// (get) Token: 0x06000BCA RID: 3018 RVA: 0x00035DD8 File Offset: 0x00033FD8
		internal static Encoding UCS4_2143
		{
			get
			{
				return new Ucs4Encoding2143();
			}
		}

		// Token: 0x17000312 RID: 786
		// (get) Token: 0x06000BCB RID: 3019 RVA: 0x00035DDF File Offset: 0x00033FDF
		internal static Encoding UCS4_3412
		{
			get
			{
				return new Ucs4Encoding3412();
			}
		}

		// Token: 0x040004F2 RID: 1266
		internal Ucs4Decoder ucs4Decoder;
	}
}
