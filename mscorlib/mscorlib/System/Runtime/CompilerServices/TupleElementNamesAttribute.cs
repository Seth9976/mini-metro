using System;

namespace System.Runtime.CompilerServices
{
	// Token: 0x02000593 RID: 1427
	[CLSCompliant(false)]
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Event | AttributeTargets.Parameter | AttributeTargets.ReturnValue)]
	public sealed class TupleElementNamesAttribute : Attribute
	{
		// Token: 0x06002B75 RID: 11125 RVA: 0x000AA4F3 File Offset: 0x000A86F3
		public TupleElementNamesAttribute(string[] transformNames)
		{
			if (transformNames == null)
			{
				throw new ArgumentNullException("transformNames");
			}
			this._transformNames = transformNames;
		}

		// Token: 0x040016AC RID: 5804
		private readonly string[] _transformNames;
	}
}
