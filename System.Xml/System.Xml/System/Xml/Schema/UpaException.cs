using System;

namespace System.Xml.Schema
{
	// Token: 0x020001BF RID: 447
	internal class UpaException : Exception
	{
		// Token: 0x06001727 RID: 5927 RVA: 0x00084338 File Offset: 0x00082538
		public UpaException(object particle1, object particle2)
		{
			this.particle1 = particle1;
			this.particle2 = particle2;
		}

		// Token: 0x17000596 RID: 1430
		// (get) Token: 0x06001728 RID: 5928 RVA: 0x0008434E File Offset: 0x0008254E
		public object Particle1
		{
			get
			{
				return this.particle1;
			}
		}

		// Token: 0x17000597 RID: 1431
		// (get) Token: 0x06001729 RID: 5929 RVA: 0x00084356 File Offset: 0x00082556
		public object Particle2
		{
			get
			{
				return this.particle2;
			}
		}

		// Token: 0x040008FA RID: 2298
		private object particle1;

		// Token: 0x040008FB RID: 2299
		private object particle2;
	}
}
