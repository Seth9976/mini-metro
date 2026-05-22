using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x0200051D RID: 1309
	public readonly struct OSPlatform : IEquatable<OSPlatform>
	{
		// Token: 0x1700059B RID: 1435
		// (get) Token: 0x0600296A RID: 10602 RVA: 0x000A7501 File Offset: 0x000A5701
		public static OSPlatform Linux { get; } = new OSPlatform("LINUX");

		// Token: 0x1700059C RID: 1436
		// (get) Token: 0x0600296B RID: 10603 RVA: 0x000A7508 File Offset: 0x000A5708
		public static OSPlatform OSX { get; } = new OSPlatform("OSX");

		// Token: 0x1700059D RID: 1437
		// (get) Token: 0x0600296C RID: 10604 RVA: 0x000A750F File Offset: 0x000A570F
		public static OSPlatform Windows { get; } = new OSPlatform("WINDOWS");

		// Token: 0x0600296D RID: 10605 RVA: 0x000A7516 File Offset: 0x000A5716
		private OSPlatform(string osPlatform)
		{
			if (osPlatform == null)
			{
				throw new ArgumentNullException("osPlatform");
			}
			if (osPlatform.Length == 0)
			{
				throw new ArgumentException("Value cannot be empty.", "osPlatform");
			}
			this._osPlatform = osPlatform;
		}

		// Token: 0x0600296E RID: 10606 RVA: 0x000A7545 File Offset: 0x000A5745
		public static OSPlatform Create(string osPlatform)
		{
			return new OSPlatform(osPlatform);
		}

		// Token: 0x0600296F RID: 10607 RVA: 0x000A754D File Offset: 0x000A574D
		public bool Equals(OSPlatform other)
		{
			return this.Equals(other._osPlatform);
		}

		// Token: 0x06002970 RID: 10608 RVA: 0x000A755B File Offset: 0x000A575B
		internal bool Equals(string other)
		{
			return string.Equals(this._osPlatform, other, StringComparison.Ordinal);
		}

		// Token: 0x06002971 RID: 10609 RVA: 0x000A756A File Offset: 0x000A576A
		public override bool Equals(object obj)
		{
			return obj is OSPlatform && this.Equals((OSPlatform)obj);
		}

		// Token: 0x06002972 RID: 10610 RVA: 0x000A7582 File Offset: 0x000A5782
		public override int GetHashCode()
		{
			if (this._osPlatform != null)
			{
				return this._osPlatform.GetHashCode();
			}
			return 0;
		}

		// Token: 0x06002973 RID: 10611 RVA: 0x000A7599 File Offset: 0x000A5799
		public override string ToString()
		{
			return this._osPlatform ?? string.Empty;
		}

		// Token: 0x06002974 RID: 10612 RVA: 0x000A75AA File Offset: 0x000A57AA
		public static bool operator ==(OSPlatform left, OSPlatform right)
		{
			return left.Equals(right);
		}

		// Token: 0x040015D9 RID: 5593
		private readonly string _osPlatform;
	}
}
