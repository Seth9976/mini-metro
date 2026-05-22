using System;

namespace System.Xml
{
	// Token: 0x020000CC RID: 204
	internal class Ucs4Encoding1234 : Ucs4Encoding
	{
		// Token: 0x06000BCD RID: 3021 RVA: 0x00035DEE File Offset: 0x00033FEE
		public Ucs4Encoding1234()
		{
			this.ucs4Decoder = new Ucs4Decoder1234();
		}

		// Token: 0x17000313 RID: 787
		// (get) Token: 0x06000BCE RID: 3022 RVA: 0x00035E01 File Offset: 0x00034001
		public override string EncodingName
		{
			get
			{
				return "ucs-4 (Bigendian)";
			}
		}

		// Token: 0x06000BCF RID: 3023 RVA: 0x00035E08 File Offset: 0x00034008
		public override byte[] GetPreamble()
		{
			return new byte[] { 0, 0, 254, byte.MaxValue };
		}
	}
}
