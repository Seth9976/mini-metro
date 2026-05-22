using System;

namespace System.Runtime.Serialization
{
	// Token: 0x020004C6 RID: 1222
	[Serializable]
	internal class FixupHolder
	{
		// Token: 0x06002751 RID: 10065 RVA: 0x0009C726 File Offset: 0x0009A926
		internal FixupHolder(long id, object fixupInfo, int fixupType)
		{
			this.m_id = id;
			this.m_fixupInfo = fixupInfo;
			this.m_fixupType = fixupType;
		}

		// Token: 0x04001375 RID: 4981
		internal long m_id;

		// Token: 0x04001376 RID: 4982
		internal object m_fixupInfo;

		// Token: 0x04001377 RID: 4983
		internal int m_fixupType;
	}
}
