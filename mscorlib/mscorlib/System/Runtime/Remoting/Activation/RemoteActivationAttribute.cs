using System;
using System.Collections;
using System.Runtime.Remoting.Contexts;

namespace System.Runtime.Remoting.Activation
{
	// Token: 0x02000471 RID: 1137
	internal class RemoteActivationAttribute : Attribute, IContextAttribute
	{
		// Token: 0x06002538 RID: 9528 RVA: 0x00096008 File Offset: 0x00094208
		public RemoteActivationAttribute(IList contextProperties)
		{
			this._contextProperties = contextProperties;
		}

		// Token: 0x06002539 RID: 9529 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		public bool IsContextOK(Context ctx, IConstructionCallMessage ctor)
		{
			return false;
		}

		// Token: 0x0600253A RID: 9530 RVA: 0x00096018 File Offset: 0x00094218
		public void GetPropertiesForNewContext(IConstructionCallMessage ctor)
		{
			if (this._contextProperties != null)
			{
				foreach (object obj in this._contextProperties)
				{
					ctor.ContextProperties.Add(obj);
				}
			}
		}

		// Token: 0x04001292 RID: 4754
		private IList _contextProperties;
	}
}
