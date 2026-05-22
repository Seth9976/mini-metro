using System;

namespace UnityEngine.UIElements.UIR
{
	// Token: 0x020003F0 RID: 1008
	internal struct BMPAlloc
	{
		// Token: 0x06001A65 RID: 6757 RVA: 0x00072594 File Offset: 0x00070794
		public bool Equals(BMPAlloc other)
		{
			return this.page == other.page && this.pageLine == other.pageLine && this.bitIndex == other.bitIndex;
		}

		// Token: 0x06001A66 RID: 6758 RVA: 0x000725D4 File Offset: 0x000707D4
		public bool IsValid()
		{
			return this.page >= 0;
		}

		// Token: 0x06001A67 RID: 6759 RVA: 0x000725F4 File Offset: 0x000707F4
		public override string ToString()
		{
			return string.Format("{0},{1},{2}", this.page, this.pageLine, this.bitIndex);
		}

		// Token: 0x04000E9B RID: 3739
		public static readonly BMPAlloc Invalid = new BMPAlloc
		{
			page = -1
		};

		// Token: 0x04000E9C RID: 3740
		public int page;

		// Token: 0x04000E9D RID: 3741
		public ushort pageLine;

		// Token: 0x04000E9E RID: 3742
		public byte bitIndex;

		// Token: 0x04000E9F RID: 3743
		public OwnedState ownedState;
	}
}
