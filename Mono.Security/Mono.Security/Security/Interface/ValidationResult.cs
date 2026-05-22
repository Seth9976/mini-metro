using System;

namespace Mono.Security.Interface
{
	// Token: 0x0200004D RID: 77
	public class ValidationResult
	{
		// Token: 0x06000215 RID: 533 RVA: 0x0000D8DF File Offset: 0x0000BADF
		public ValidationResult(bool trusted, bool user_denied, int error_code, MonoSslPolicyErrors? policy_errors)
		{
			this.trusted = trusted;
			this.user_denied = user_denied;
			this.error_code = error_code;
			this.policy_errors = policy_errors;
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x06000216 RID: 534 RVA: 0x0000D904 File Offset: 0x0000BB04
		public bool Trusted
		{
			get
			{
				return this.trusted;
			}
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x06000217 RID: 535 RVA: 0x0000D90C File Offset: 0x0000BB0C
		public bool UserDenied
		{
			get
			{
				return this.user_denied;
			}
		}

		// Token: 0x04000127 RID: 295
		private bool trusted;

		// Token: 0x04000128 RID: 296
		private bool user_denied;

		// Token: 0x04000129 RID: 297
		private int error_code;

		// Token: 0x0400012A RID: 298
		private MonoSslPolicyErrors? policy_errors;
	}
}
