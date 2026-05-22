using System;

namespace System.Xml.Serialization
{
	// Token: 0x0200010B RID: 267
	internal abstract class Mapping
	{
		// Token: 0x06000DD2 RID: 3538 RVA: 0x00002117 File Offset: 0x00000317
		internal Mapping()
		{
		}

		// Token: 0x06000DD3 RID: 3539 RVA: 0x0003DFC3 File Offset: 0x0003C1C3
		protected Mapping(Mapping mapping)
		{
			this.isSoap = mapping.isSoap;
		}

		// Token: 0x1700037F RID: 895
		// (get) Token: 0x06000DD4 RID: 3540 RVA: 0x0003DFD7 File Offset: 0x0003C1D7
		// (set) Token: 0x06000DD5 RID: 3541 RVA: 0x0003DFDF File Offset: 0x0003C1DF
		internal bool IsSoap
		{
			get
			{
				return this.isSoap;
			}
			set
			{
				this.isSoap = value;
			}
		}

		// Token: 0x040005DD RID: 1501
		private bool isSoap;
	}
}
