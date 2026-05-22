using System;

namespace UnityEngine.Rendering
{
	// Token: 0x02000265 RID: 613
	public struct BatchPackedCullingViewID : IEquatable<BatchPackedCullingViewID>
	{
		// Token: 0x060008EF RID: 2287 RVA: 0x00014EB0 File Offset: 0x000130B0
		public override int GetHashCode()
		{
			return this.handle.GetHashCode();
		}

		// Token: 0x060008F0 RID: 2288 RVA: 0x00014ED0 File Offset: 0x000130D0
		public bool Equals(BatchPackedCullingViewID other)
		{
			return this.handle == other.handle;
		}

		// Token: 0x060008F1 RID: 2289 RVA: 0x00014EF0 File Offset: 0x000130F0
		public override bool Equals(object obj)
		{
			bool flag = !(obj is BatchPackedCullingViewID);
			return !flag && this.Equals((BatchPackedCullingViewID)obj);
		}

		// Token: 0x040006BA RID: 1722
		internal ulong handle;
	}
}
