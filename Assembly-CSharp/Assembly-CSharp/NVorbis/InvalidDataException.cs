using System;

namespace NVorbis
{
	// Token: 0x020004A3 RID: 1187
	public class InvalidDataException : Exception
	{
		// Token: 0x06002F1C RID: 12060 RVA: 0x00008B39 File Offset: 0x00006D39
		public InvalidDataException(string message)
			: base(message)
		{
		}

		// Token: 0x06002F1D RID: 12061 RVA: 0x00008B42 File Offset: 0x00006D42
		public InvalidDataException()
		{
		}
	}
}
