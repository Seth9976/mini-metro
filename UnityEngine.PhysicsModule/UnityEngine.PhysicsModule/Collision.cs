using System;

namespace UnityEngine
{
	// Token: 0x02000003 RID: 3
	public class Collision
	{
		// Token: 0x17000001 RID: 1
		// (set) Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		internal bool Flipped
		{
			set
			{
				this.m_Flipped = value;
			}
		}

		// Token: 0x06000002 RID: 2 RVA: 0x0000205A File Offset: 0x0000025A
		public Collision()
		{
			this.m_Header = default(ContactPairHeader);
			this.m_Pair = default(ContactPair);
			this.m_Flipped = false;
			this.m_LegacyContacts = null;
		}

		// Token: 0x06000003 RID: 3 RVA: 0x00002094 File Offset: 0x00000294
		internal Collision(in ContactPairHeader header, in ContactPair pair, bool flipped)
		{
			this.m_LegacyContacts = new ContactPoint[pair.m_NbPoints];
			pair.ExtractContactsArray(this.m_LegacyContacts, flipped);
			this.m_Header = header;
			this.m_Pair = pair;
			this.m_Flipped = flipped;
		}

		// Token: 0x06000004 RID: 4 RVA: 0x000020EE File Offset: 0x000002EE
		internal void Reuse(in ContactPairHeader header, in ContactPair pair)
		{
			this.m_Header = header;
			this.m_Pair = pair;
			this.m_LegacyContacts = null;
			this.m_Flipped = false;
		}

		// Token: 0x04000008 RID: 8
		private ContactPairHeader m_Header;

		// Token: 0x04000009 RID: 9
		private ContactPair m_Pair;

		// Token: 0x0400000A RID: 10
		private bool m_Flipped;

		// Token: 0x0400000B RID: 11
		private ContactPoint[] m_LegacyContacts = null;
	}
}
