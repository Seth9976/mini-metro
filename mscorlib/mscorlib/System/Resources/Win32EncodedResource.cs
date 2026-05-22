using System;
using System.IO;

namespace System.Resources
{
	// Token: 0x020005D6 RID: 1494
	internal class Win32EncodedResource : Win32Resource
	{
		// Token: 0x06002CC0 RID: 11456 RVA: 0x000AFF68 File Offset: 0x000AE168
		internal Win32EncodedResource(NameOrId type, NameOrId name, int language, byte[] data)
			: base(type, name, language)
		{
			this.data = data;
		}

		// Token: 0x06002CC1 RID: 11457 RVA: 0x000AFF7B File Offset: 0x000AE17B
		public override void WriteTo(Stream s)
		{
			s.Write(this.data, 0, this.data.Length);
		}

		// Token: 0x04001777 RID: 6007
		private byte[] data;
	}
}
