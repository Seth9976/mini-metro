using System;
using System.Runtime.Remoting.Contexts;
using System.Runtime.Remoting.Messaging;

namespace System.Runtime.Remoting.Activation
{
	// Token: 0x0200046D RID: 1133
	[Serializable]
	internal class ContextLevelActivator : IActivator
	{
		// Token: 0x0600252D RID: 9517 RVA: 0x00095F6F File Offset: 0x0009416F
		public ContextLevelActivator(IActivator next)
		{
			this.m_NextActivator = next;
		}

		// Token: 0x170004A7 RID: 1191
		// (get) Token: 0x0600252E RID: 9518 RVA: 0x00095F7E File Offset: 0x0009417E
		public IActivator NextActivator
		{
			get
			{
				return this.m_NextActivator;
			}
		}

		// Token: 0x0600252F RID: 9519 RVA: 0x00095F88 File Offset: 0x00094188
		public IConstructionReturnMessage Activate(IConstructionCallMessage ctorCall)
		{
			ServerIdentity serverIdentity = RemotingServices.CreateContextBoundObjectIdentity(ctorCall.ActivationType);
			RemotingServices.SetMessageTargetIdentity(ctorCall, serverIdentity);
			ConstructionCall constructionCall = ctorCall as ConstructionCall;
			if (constructionCall == null || !constructionCall.IsContextOk)
			{
				serverIdentity.Context = Context.CreateNewContext(ctorCall);
				Context context = Context.SwitchToContext(serverIdentity.Context);
				try
				{
					return this.m_NextActivator.Activate(ctorCall);
				}
				finally
				{
					Context.SwitchToContext(context);
				}
			}
			return this.m_NextActivator.Activate(ctorCall);
		}

		// Token: 0x04001291 RID: 4753
		private IActivator m_NextActivator;
	}
}
