using System;

namespace PlayFab
{
	// Token: 0x02000021 RID: 33
	public class PlayFabException : Exception
	{
		// Token: 0x06000343 RID: 835 RVA: 0x00012C14 File Offset: 0x00010E14
		public PlayFabException(PlayFabExceptionCode code, string message)
			: base(message)
		{
			this.Code = code;
		}

		// Token: 0x040002F4 RID: 756
		public readonly PlayFabExceptionCode Code;
	}
}
