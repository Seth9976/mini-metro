using System;

namespace Mono.Btls
{
	// Token: 0x020000AA RID: 170
	internal interface IMonoBtlsBioMono
	{
		// Token: 0x06000290 RID: 656
		int Read(byte[] buffer, int offset, int size, out bool wantMore);

		// Token: 0x06000291 RID: 657
		bool Write(byte[] buffer, int offset, int size);

		// Token: 0x06000292 RID: 658
		void Flush();

		// Token: 0x06000293 RID: 659
		void Close();
	}
}
