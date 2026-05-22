using System;

namespace System.Runtime.CompilerServices
{
	// Token: 0x020005B2 RID: 1458
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Interface, AllowMultiple = true, Inherited = false)]
	internal sealed class TypeDependencyAttribute : Attribute
	{
		// Token: 0x06002BDA RID: 11226 RVA: 0x000AB55E File Offset: 0x000A975E
		public TypeDependencyAttribute(string typeName)
		{
			if (typeName == null)
			{
				throw new ArgumentNullException("typeName");
			}
			this.typeName = typeName;
		}

		// Token: 0x040016E9 RID: 5865
		private string typeName;
	}
}
