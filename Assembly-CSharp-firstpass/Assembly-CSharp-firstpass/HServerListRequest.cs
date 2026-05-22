using System;

namespace Steamworks
{
	// Token: 0x020001C5 RID: 453
	[Serializable]
	public struct HServerListRequest : IEquatable<HServerListRequest>
	{
		// Token: 0x06000A9C RID: 2716 RVA: 0x0000F662 File Offset: 0x0000D862
		public HServerListRequest(IntPtr value)
		{
			this.m_HServerListRequest = value;
		}

		// Token: 0x06000A9D RID: 2717 RVA: 0x0000F66B File Offset: 0x0000D86B
		public override string ToString()
		{
			return this.m_HServerListRequest.ToString();
		}

		// Token: 0x06000A9E RID: 2718 RVA: 0x0000F678 File Offset: 0x0000D878
		public override bool Equals(object other)
		{
			return other is HServerListRequest && this == (HServerListRequest)other;
		}

		// Token: 0x06000A9F RID: 2719 RVA: 0x0000F695 File Offset: 0x0000D895
		public override int GetHashCode()
		{
			return this.m_HServerListRequest.GetHashCode();
		}

		// Token: 0x06000AA0 RID: 2720 RVA: 0x0000F6A2 File Offset: 0x0000D8A2
		public static bool operator ==(HServerListRequest x, HServerListRequest y)
		{
			return x.m_HServerListRequest == y.m_HServerListRequest;
		}

		// Token: 0x06000AA1 RID: 2721 RVA: 0x0000F6B5 File Offset: 0x0000D8B5
		public static bool operator !=(HServerListRequest x, HServerListRequest y)
		{
			return !(x == y);
		}

		// Token: 0x06000AA2 RID: 2722 RVA: 0x0000F6C1 File Offset: 0x0000D8C1
		public static explicit operator HServerListRequest(IntPtr value)
		{
			return new HServerListRequest(value);
		}

		// Token: 0x06000AA3 RID: 2723 RVA: 0x0000F6C9 File Offset: 0x0000D8C9
		public static explicit operator IntPtr(HServerListRequest that)
		{
			return that.m_HServerListRequest;
		}

		// Token: 0x06000AA4 RID: 2724 RVA: 0x0000F6A2 File Offset: 0x0000D8A2
		public bool Equals(HServerListRequest other)
		{
			return this.m_HServerListRequest == other.m_HServerListRequest;
		}

		// Token: 0x04000B5B RID: 2907
		public static readonly HServerListRequest Invalid = new HServerListRequest(IntPtr.Zero);

		// Token: 0x04000B5C RID: 2908
		public IntPtr m_HServerListRequest;
	}
}
