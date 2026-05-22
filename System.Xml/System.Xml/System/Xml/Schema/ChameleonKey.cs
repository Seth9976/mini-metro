using System;

namespace System.Xml.Schema
{
	// Token: 0x020001B5 RID: 437
	internal class ChameleonKey
	{
		// Token: 0x060016FA RID: 5882 RVA: 0x000838B3 File Offset: 0x00081AB3
		public ChameleonKey(string ns, XmlSchema originalSchema)
		{
			this.targetNS = ns;
			this.chameleonLocation = originalSchema.BaseUri;
			if (this.chameleonLocation.OriginalString.Length == 0)
			{
				this.originalSchema = originalSchema;
			}
		}

		// Token: 0x060016FB RID: 5883 RVA: 0x000838E8 File Offset: 0x00081AE8
		public override int GetHashCode()
		{
			if (this.hashCode == 0)
			{
				this.hashCode = this.targetNS.GetHashCode() + this.chameleonLocation.GetHashCode() + ((this.originalSchema == null) ? 0 : this.originalSchema.GetHashCode());
			}
			return this.hashCode;
		}

		// Token: 0x060016FC RID: 5884 RVA: 0x00083938 File Offset: 0x00081B38
		public override bool Equals(object obj)
		{
			if (this == obj)
			{
				return true;
			}
			ChameleonKey chameleonKey = obj as ChameleonKey;
			return chameleonKey != null && (this.targetNS.Equals(chameleonKey.targetNS) && this.chameleonLocation.Equals(chameleonKey.chameleonLocation)) && this.originalSchema == chameleonKey.originalSchema;
		}

		// Token: 0x040008D0 RID: 2256
		internal string targetNS;

		// Token: 0x040008D1 RID: 2257
		internal Uri chameleonLocation;

		// Token: 0x040008D2 RID: 2258
		internal XmlSchema originalSchema;

		// Token: 0x040008D3 RID: 2259
		private int hashCode;
	}
}
