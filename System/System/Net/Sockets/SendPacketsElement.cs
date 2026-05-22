using System;

namespace System.Net.Sockets
{
	/// <summary>Represents an element in a <see cref="T:System.Net.Sockets.SendPacketsElement" /> array.</summary>
	// Token: 0x020005D0 RID: 1488
	public class SendPacketsElement
	{
		// Token: 0x060027F5 RID: 10229 RVA: 0x000027B1 File Offset: 0x000009B1
		private SendPacketsElement()
		{
		}

		// Token: 0x040019E1 RID: 6625
		internal string m_FilePath;

		// Token: 0x040019E2 RID: 6626
		internal byte[] m_Buffer;

		// Token: 0x040019E3 RID: 6627
		internal int m_Offset;

		// Token: 0x040019E4 RID: 6628
		internal int m_Count;

		// Token: 0x040019E5 RID: 6629
		private bool m_endOfPacket;
	}
}
