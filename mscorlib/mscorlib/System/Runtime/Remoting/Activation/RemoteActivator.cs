using System;
using System.Runtime.Remoting.Messaging;

namespace System.Runtime.Remoting.Activation
{
	// Token: 0x02000472 RID: 1138
	internal class RemoteActivator : MarshalByRefObject, IActivator
	{
		// Token: 0x0600253B RID: 9531 RVA: 0x0009607C File Offset: 0x0009427C
		public IConstructionReturnMessage Activate(IConstructionCallMessage msg)
		{
			if (!RemotingConfiguration.IsActivationAllowed(msg.ActivationType))
			{
				throw new RemotingException("The type " + msg.ActivationTypeName + " is not allowed to be client activated");
			}
			object[] array = null;
			if (msg.ActivationType.IsContextful)
			{
				array = new object[]
				{
					new RemoteActivationAttribute(msg.ContextProperties)
				};
			}
			return new ConstructionResponse(RemotingServices.Marshal((MarshalByRefObject)Activator.CreateInstance(msg.ActivationType, msg.Args, array)), null, msg);
		}

		// Token: 0x170004AE RID: 1198
		// (get) Token: 0x0600253C RID: 9532 RVA: 0x00032BF0 File Offset: 0x00030DF0
		public IActivator NextActivator
		{
			get
			{
				throw new NotSupportedException();
			}
		}
	}
}
