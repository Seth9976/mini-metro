using System;
using System.Threading;

namespace System.Runtime.Remoting.Activation
{
	// Token: 0x0200046C RID: 1132
	[Serializable]
	internal class ConstructionLevelActivator : IActivator
	{
		// Token: 0x170004A6 RID: 1190
		// (get) Token: 0x0600252A RID: 9514 RVA: 0x0000823E File Offset: 0x0000643E
		public IActivator NextActivator
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600252B RID: 9515 RVA: 0x00095F58 File Offset: 0x00094158
		public IConstructionReturnMessage Activate(IConstructionCallMessage msg)
		{
			return (IConstructionReturnMessage)Thread.CurrentContext.GetServerContextSinkChain().SyncProcessMessage(msg);
		}
	}
}
