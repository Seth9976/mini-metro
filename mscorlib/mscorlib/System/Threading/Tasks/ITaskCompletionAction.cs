using System;

namespace System.Threading.Tasks
{
	// Token: 0x020002AA RID: 682
	internal interface ITaskCompletionAction
	{
		// Token: 0x06001880 RID: 6272
		void Invoke(Task completingTask);

		// Token: 0x1700029C RID: 668
		// (get) Token: 0x06001881 RID: 6273
		bool InvokeMayRunArbitraryCode { get; }
	}
}
