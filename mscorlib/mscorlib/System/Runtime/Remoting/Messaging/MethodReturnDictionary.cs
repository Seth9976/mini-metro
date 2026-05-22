using System;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x0200049E RID: 1182
	internal class MethodReturnDictionary : MessageDictionary
	{
		// Token: 0x0600264B RID: 9803 RVA: 0x00099376 File Offset: 0x00097576
		public MethodReturnDictionary(IMethodReturnMessage message)
			: base(message)
		{
			if (message.Exception == null)
			{
				base.MethodKeys = MethodReturnDictionary.InternalReturnKeys;
				return;
			}
			base.MethodKeys = MethodReturnDictionary.InternalExceptionKeys;
		}

		// Token: 0x04001310 RID: 4880
		public static string[] InternalReturnKeys = new string[] { "__Uri", "__MethodName", "__TypeName", "__MethodSignature", "__OutArgs", "__Return", "__CallContext" };

		// Token: 0x04001311 RID: 4881
		public static string[] InternalExceptionKeys = new string[] { "__CallContext" };
	}
}
