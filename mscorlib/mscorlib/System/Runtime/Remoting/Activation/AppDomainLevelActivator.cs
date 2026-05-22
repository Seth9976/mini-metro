using System;
using System.Runtime.Remoting.Messaging;

namespace System.Runtime.Remoting.Activation
{
	// Token: 0x0200046B RID: 1131
	internal class AppDomainLevelActivator : IActivator
	{
		// Token: 0x06002527 RID: 9511 RVA: 0x00095EA4 File Offset: 0x000940A4
		public AppDomainLevelActivator(string activationUrl, IActivator next)
		{
			this._activationUrl = activationUrl;
			this._next = next;
		}

		// Token: 0x170004A5 RID: 1189
		// (get) Token: 0x06002528 RID: 9512 RVA: 0x00095EBA File Offset: 0x000940BA
		public IActivator NextActivator
		{
			get
			{
				return this._next;
			}
		}

		// Token: 0x06002529 RID: 9513 RVA: 0x00095EC4 File Offset: 0x000940C4
		public IConstructionReturnMessage Activate(IConstructionCallMessage ctorCall)
		{
			IActivator activator = (IActivator)RemotingServices.Connect(typeof(IActivator), this._activationUrl);
			ctorCall.Activator = ctorCall.Activator.NextActivator;
			IConstructionReturnMessage constructionReturnMessage;
			try
			{
				constructionReturnMessage = activator.Activate(ctorCall);
			}
			catch (Exception ex)
			{
				return new ConstructionResponse(ex, ctorCall);
			}
			ObjRef objRef = (ObjRef)constructionReturnMessage.ReturnValue;
			if (RemotingServices.GetIdentityForUri(objRef.URI) != null)
			{
				throw new RemotingException("Inconsistent state during activation; there may be two proxies for the same object");
			}
			object obj;
			Identity orCreateClientIdentity = RemotingServices.GetOrCreateClientIdentity(objRef, null, out obj);
			RemotingServices.SetMessageTargetIdentity(ctorCall, orCreateClientIdentity);
			return constructionReturnMessage;
		}

		// Token: 0x0400128F RID: 4751
		private string _activationUrl;

		// Token: 0x04001290 RID: 4752
		private IActivator _next;
	}
}
