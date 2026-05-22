using System;
using System.Text;

namespace System.Net
{
	// Token: 0x02000408 RID: 1032
	internal class ResponseDescription
	{
		// Token: 0x1700058C RID: 1420
		// (get) Token: 0x06001AC5 RID: 6853 RVA: 0x0006B8CA File Offset: 0x00069ACA
		internal bool PositiveIntermediate
		{
			get
			{
				return this.Status >= 100 && this.Status <= 199;
			}
		}

		// Token: 0x1700058D RID: 1421
		// (get) Token: 0x06001AC6 RID: 6854 RVA: 0x0006B8E8 File Offset: 0x00069AE8
		internal bool PositiveCompletion
		{
			get
			{
				return this.Status >= 200 && this.Status <= 299;
			}
		}

		// Token: 0x1700058E RID: 1422
		// (get) Token: 0x06001AC7 RID: 6855 RVA: 0x0006B909 File Offset: 0x00069B09
		internal bool TransientFailure
		{
			get
			{
				return this.Status >= 400 && this.Status <= 499;
			}
		}

		// Token: 0x1700058F RID: 1423
		// (get) Token: 0x06001AC8 RID: 6856 RVA: 0x0006B92A File Offset: 0x00069B2A
		internal bool PermanentFailure
		{
			get
			{
				return this.Status >= 500 && this.Status <= 599;
			}
		}

		// Token: 0x17000590 RID: 1424
		// (get) Token: 0x06001AC9 RID: 6857 RVA: 0x0006B94B File Offset: 0x00069B4B
		internal bool InvalidStatusCode
		{
			get
			{
				return this.Status < 100 || this.Status > 599;
			}
		}

		// Token: 0x04000FAE RID: 4014
		internal const int NoStatus = -1;

		// Token: 0x04000FAF RID: 4015
		internal bool Multiline;

		// Token: 0x04000FB0 RID: 4016
		internal int Status = -1;

		// Token: 0x04000FB1 RID: 4017
		internal string StatusDescription;

		// Token: 0x04000FB2 RID: 4018
		internal StringBuilder StatusBuffer = new StringBuilder();

		// Token: 0x04000FB3 RID: 4019
		internal string StatusCodeString;
	}
}
