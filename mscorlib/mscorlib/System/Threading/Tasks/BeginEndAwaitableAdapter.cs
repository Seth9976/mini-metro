using System;

namespace System.Threading.Tasks
{
	// Token: 0x0200028F RID: 655
	internal sealed class BeginEndAwaitableAdapter : RendezvousAwaitable<IAsyncResult>
	{
		// Token: 0x060017A0 RID: 6048 RVA: 0x0005A818 File Offset: 0x00058A18
		public BeginEndAwaitableAdapter()
		{
			base.RunContinuationsAsynchronously = false;
		}

		// Token: 0x04000BB6 RID: 2998
		public static readonly AsyncCallback Callback = delegate(IAsyncResult asyncResult)
		{
			((BeginEndAwaitableAdapter)asyncResult.AsyncState).SetResult(asyncResult);
		};
	}
}
