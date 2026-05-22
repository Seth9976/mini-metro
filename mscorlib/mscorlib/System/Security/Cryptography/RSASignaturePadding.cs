using System;
using Unity;

namespace System.Security.Cryptography
{
	// Token: 0x02000370 RID: 880
	public sealed class RSASignaturePadding : IEquatable<RSASignaturePadding>
	{
		// Token: 0x06001E54 RID: 7764 RVA: 0x000788A9 File Offset: 0x00076AA9
		private RSASignaturePadding(RSASignaturePaddingMode mode)
		{
			this._mode = mode;
		}

		// Token: 0x17000361 RID: 865
		// (get) Token: 0x06001E55 RID: 7765 RVA: 0x000788B8 File Offset: 0x00076AB8
		public static RSASignaturePadding Pkcs1
		{
			get
			{
				return RSASignaturePadding.s_pkcs1;
			}
		}

		// Token: 0x17000362 RID: 866
		// (get) Token: 0x06001E56 RID: 7766 RVA: 0x000788BF File Offset: 0x00076ABF
		public static RSASignaturePadding Pss
		{
			get
			{
				return RSASignaturePadding.s_pss;
			}
		}

		// Token: 0x17000363 RID: 867
		// (get) Token: 0x06001E57 RID: 7767 RVA: 0x000788C6 File Offset: 0x00076AC6
		public RSASignaturePaddingMode Mode
		{
			get
			{
				return this._mode;
			}
		}

		// Token: 0x06001E58 RID: 7768 RVA: 0x000788CE File Offset: 0x00076ACE
		public override int GetHashCode()
		{
			return this._mode.GetHashCode();
		}

		// Token: 0x06001E59 RID: 7769 RVA: 0x000788E1 File Offset: 0x00076AE1
		public override bool Equals(object obj)
		{
			return this.Equals(obj as RSASignaturePadding);
		}

		// Token: 0x06001E5A RID: 7770 RVA: 0x000788EF File Offset: 0x00076AEF
		public bool Equals(RSASignaturePadding other)
		{
			return other != null && this._mode == other._mode;
		}

		// Token: 0x06001E5B RID: 7771 RVA: 0x0007890A File Offset: 0x00076B0A
		public static bool operator ==(RSASignaturePadding left, RSASignaturePadding right)
		{
			if (left == null)
			{
				return right == null;
			}
			return left.Equals(right);
		}

		// Token: 0x06001E5C RID: 7772 RVA: 0x0007891B File Offset: 0x00076B1B
		public static bool operator !=(RSASignaturePadding left, RSASignaturePadding right)
		{
			return !(left == right);
		}

		// Token: 0x06001E5D RID: 7773 RVA: 0x00078927 File Offset: 0x00076B27
		public override string ToString()
		{
			return this._mode.ToString();
		}

		// Token: 0x06001E5F RID: 7775 RVA: 0x00017FA9 File Offset: 0x000161A9
		internal RSASignaturePadding()
		{
			ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x04000F05 RID: 3845
		private static readonly RSASignaturePadding s_pkcs1 = new RSASignaturePadding(RSASignaturePaddingMode.Pkcs1);

		// Token: 0x04000F06 RID: 3846
		private static readonly RSASignaturePadding s_pss = new RSASignaturePadding(RSASignaturePaddingMode.Pss);

		// Token: 0x04000F07 RID: 3847
		private readonly RSASignaturePaddingMode _mode;
	}
}
