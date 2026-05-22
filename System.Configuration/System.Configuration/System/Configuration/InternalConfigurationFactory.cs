using System;
using System.Configuration.Internal;

namespace System.Configuration
{
	// Token: 0x02000032 RID: 50
	internal class InternalConfigurationFactory : IInternalConfigConfigurationFactory
	{
		// Token: 0x0600016D RID: 365 RVA: 0x000065C0 File Offset: 0x000047C0
		public Configuration Create(Type typeConfigHost, params object[] hostInitConfigurationParams)
		{
			InternalConfigurationSystem internalConfigurationSystem = new InternalConfigurationSystem();
			internalConfigurationSystem.Init(typeConfigHost, hostInitConfigurationParams);
			return new Configuration(internalConfigurationSystem, null);
		}
	}
}
