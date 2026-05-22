using System;

namespace Mono.Security.Interface
{
	// Token: 0x02000058 RID: 88
	public sealed class TlsException : Exception
	{
		// Token: 0x0600024F RID: 591 RVA: 0x0000DC04 File Offset: 0x0000BE04
		public TlsException(Alert alert)
			: this(alert, alert.Description.ToString())
		{
		}

		// Token: 0x06000250 RID: 592 RVA: 0x0000DC2C File Offset: 0x0000BE2C
		public TlsException(Alert alert, string message)
			: base(message)
		{
			this.alert = alert;
		}

		// Token: 0x06000251 RID: 593 RVA: 0x0000DC3C File Offset: 0x0000BE3C
		public TlsException(AlertDescription description)
			: this(new Alert(description))
		{
		}

		// Token: 0x06000252 RID: 594 RVA: 0x0000DC4A File Offset: 0x0000BE4A
		public TlsException(AlertDescription description, string message)
			: this(new Alert(description), message)
		{
		}

		// Token: 0x04000253 RID: 595
		private Alert alert;
	}
}
