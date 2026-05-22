using System;
using System.Collections;

namespace System.Runtime.InteropServices
{
	/// <summary>Enables customization of managed objects that extend from unmanaged objects during creation.</summary>
	// Token: 0x02000546 RID: 1350
	[ComVisible(true)]
	public sealed class ExtensibleClassFactory
	{
		// Token: 0x060029DF RID: 10719 RVA: 0x000A8220 File Offset: 0x000A6420
		internal static ObjectCreationDelegate GetObjectCreationCallback(Type t)
		{
			return ExtensibleClassFactory.hashtable[t] as ObjectCreationDelegate;
		}

		// Token: 0x04001673 RID: 5747
		private static readonly Hashtable hashtable = new Hashtable();
	}
}
