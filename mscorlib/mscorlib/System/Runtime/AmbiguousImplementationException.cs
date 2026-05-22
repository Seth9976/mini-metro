using System;
using System.Runtime.Serialization;

namespace System.Runtime
{
	// Token: 0x02000414 RID: 1044
	[Serializable]
	public sealed class AmbiguousImplementationException : Exception
	{
		// Token: 0x06002339 RID: 9017 RVA: 0x0008EDD5 File Offset: 0x0008CFD5
		public AmbiguousImplementationException()
			: base("Ambiguous implementation found.")
		{
			base.HResult = -2146234262;
		}

		// Token: 0x0600233A RID: 9018 RVA: 0x0008EDED File Offset: 0x0008CFED
		public AmbiguousImplementationException(string message)
			: base(message)
		{
			base.HResult = -2146234262;
		}

		// Token: 0x0600233B RID: 9019 RVA: 0x00019046 File Offset: 0x00017246
		private AmbiguousImplementationException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
