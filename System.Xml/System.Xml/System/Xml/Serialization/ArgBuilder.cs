using System;

namespace System.Xml.Serialization
{
	// Token: 0x020000EF RID: 239
	internal class ArgBuilder
	{
		// Token: 0x06000D1A RID: 3354 RVA: 0x0003A9C1 File Offset: 0x00038BC1
		internal ArgBuilder(string name, int index, Type argType)
		{
			this.Name = name;
			this.Index = index;
			this.ArgType = argType;
		}

		// Token: 0x04000587 RID: 1415
		internal string Name;

		// Token: 0x04000588 RID: 1416
		internal int Index;

		// Token: 0x04000589 RID: 1417
		internal Type ArgType;
	}
}
