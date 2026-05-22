using System;

namespace System.Xml.Serialization
{
	// Token: 0x02000124 RID: 292
	internal class NameKey
	{
		// Token: 0x06000EA0 RID: 3744 RVA: 0x0003FE70 File Offset: 0x0003E070
		internal NameKey(string name, string ns)
		{
			this.name = name;
			this.ns = ns;
		}

		// Token: 0x06000EA1 RID: 3745 RVA: 0x0003FE88 File Offset: 0x0003E088
		public override bool Equals(object other)
		{
			if (!(other is NameKey))
			{
				return false;
			}
			NameKey nameKey = (NameKey)other;
			return this.name == nameKey.name && this.ns == nameKey.ns;
		}

		// Token: 0x06000EA2 RID: 3746 RVA: 0x0003FECC File Offset: 0x0003E0CC
		public override int GetHashCode()
		{
			return ((this.ns == null) ? "<null>".GetHashCode() : this.ns.GetHashCode()) ^ ((this.name == null) ? 0 : this.name.GetHashCode());
		}

		// Token: 0x04000636 RID: 1590
		private string ns;

		// Token: 0x04000637 RID: 1591
		private string name;
	}
}
