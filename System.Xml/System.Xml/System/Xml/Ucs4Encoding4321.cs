using System;

namespace System.Xml
{
	// Token: 0x020000CD RID: 205
	internal class Ucs4Encoding4321 : Ucs4Encoding
	{
		// Token: 0x06000BD0 RID: 3024 RVA: 0x00035E20 File Offset: 0x00034020
		public Ucs4Encoding4321()
		{
			this.ucs4Decoder = new Ucs4Decoder4321();
		}

		// Token: 0x17000314 RID: 788
		// (get) Token: 0x06000BD1 RID: 3025 RVA: 0x00035E33 File Offset: 0x00034033
		public override string EncodingName
		{
			get
			{
				return "ucs-4";
			}
		}

		// Token: 0x06000BD2 RID: 3026 RVA: 0x00035E3A File Offset: 0x0003403A
		public override byte[] GetPreamble()
		{
			byte[] array = new byte[4];
			array[0] = byte.MaxValue;
			array[1] = 254;
			return array;
		}
	}
}
