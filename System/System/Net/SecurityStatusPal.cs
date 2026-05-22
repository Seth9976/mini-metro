using System;

namespace System.Net
{
	// Token: 0x020003F0 RID: 1008
	internal readonly struct SecurityStatusPal
	{
		// Token: 0x060019F8 RID: 6648 RVA: 0x00068D06 File Offset: 0x00066F06
		public SecurityStatusPal(SecurityStatusPalErrorCode errorCode, Exception exception = null)
		{
			this.ErrorCode = errorCode;
			this.Exception = exception;
		}

		// Token: 0x060019F9 RID: 6649 RVA: 0x00068D18 File Offset: 0x00066F18
		public override string ToString()
		{
			if (this.Exception != null)
			{
				return string.Format("{0}={1}, {2}={3}", new object[] { "ErrorCode", this.ErrorCode, "Exception", this.Exception });
			}
			return string.Format("{0}={1}", "ErrorCode", this.ErrorCode);
		}

		// Token: 0x04000ED9 RID: 3801
		public readonly SecurityStatusPalErrorCode ErrorCode;

		// Token: 0x04000EDA RID: 3802
		public readonly Exception Exception;
	}
}
