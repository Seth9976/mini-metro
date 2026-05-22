using System;

namespace System.Xml.Serialization
{
	// Token: 0x020000FD RID: 253
	internal class TempAssemblyCacheKey
	{
		// Token: 0x06000D71 RID: 3441 RVA: 0x0003C6EF File Offset: 0x0003A8EF
		internal TempAssemblyCacheKey(string ns, object type)
		{
			this.type = type;
			this.ns = ns;
		}

		// Token: 0x06000D72 RID: 3442 RVA: 0x0003C708 File Offset: 0x0003A908
		public override bool Equals(object o)
		{
			TempAssemblyCacheKey tempAssemblyCacheKey = o as TempAssemblyCacheKey;
			return tempAssemblyCacheKey != null && tempAssemblyCacheKey.type == this.type && tempAssemblyCacheKey.ns == this.ns;
		}

		// Token: 0x06000D73 RID: 3443 RVA: 0x0003C742 File Offset: 0x0003A942
		public override int GetHashCode()
		{
			return ((this.ns != null) ? this.ns.GetHashCode() : 0) ^ ((this.type != null) ? this.type.GetHashCode() : 0);
		}

		// Token: 0x040005B7 RID: 1463
		private string ns;

		// Token: 0x040005B8 RID: 1464
		private object type;
	}
}
