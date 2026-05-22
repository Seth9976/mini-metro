using System;
using System.Configuration.Internal;

namespace System.Configuration
{
	// Token: 0x02000033 RID: 51
	internal class InternalConfigurationSystem : IConfigSystem
	{
		// Token: 0x0600016F RID: 367 RVA: 0x000065D5 File Offset: 0x000047D5
		public void Init(Type typeConfigHost, params object[] hostInitParams)
		{
			this.hostInitParams = hostInitParams;
			this.host = (IInternalConfigHost)Activator.CreateInstance(typeConfigHost);
			this.root = new InternalConfigurationRoot();
			this.root.Init(this.host, false);
		}

		// Token: 0x06000170 RID: 368 RVA: 0x0000660C File Offset: 0x0000480C
		public void InitForConfiguration(ref string locationConfigPath, out string parentConfigPath, out string parentLocationConfigPath)
		{
			this.host.InitForConfiguration(ref locationConfigPath, out parentConfigPath, out parentLocationConfigPath, this.root, this.hostInitParams);
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x06000171 RID: 369 RVA: 0x00006628 File Offset: 0x00004828
		public IInternalConfigHost Host
		{
			get
			{
				return this.host;
			}
		}

		// Token: 0x040000AD RID: 173
		private IInternalConfigHost host;

		// Token: 0x040000AE RID: 174
		private IInternalConfigRoot root;

		// Token: 0x040000AF RID: 175
		private object[] hostInitParams;
	}
}
