using System;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x0200049A RID: 1178
	internal class MCMDictionary : MessageDictionary
	{
		// Token: 0x0600260F RID: 9743 RVA: 0x0009848C File Offset: 0x0009668C
		public MCMDictionary(IMethodMessage message)
			: base(message)
		{
			base.MethodKeys = MCMDictionary.InternalKeys;
		}

		// Token: 0x040012F9 RID: 4857
		public static string[] InternalKeys = new string[] { "__Uri", "__MethodName", "__TypeName", "__MethodSignature", "__Args", "__CallContext" };
	}
}
