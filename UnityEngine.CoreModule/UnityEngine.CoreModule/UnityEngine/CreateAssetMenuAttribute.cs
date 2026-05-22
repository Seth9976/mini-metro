using System;
using System.Runtime.CompilerServices;

namespace UnityEngine
{
	// Token: 0x02000101 RID: 257
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
	public sealed class CreateAssetMenuAttribute : Attribute
	{
		// Token: 0x1700010F RID: 271
		// (set) Token: 0x060005B1 RID: 1457 RVA: 0x0000E5D3 File Offset: 0x0000C7D3
		public string menuName
		{
			[CompilerGenerated]
			set
			{
				this.<menuName>k__BackingField = value;
			}
		}

		// Token: 0x17000110 RID: 272
		// (set) Token: 0x060005B2 RID: 1458 RVA: 0x0000E5DC File Offset: 0x0000C7DC
		public string fileName
		{
			[CompilerGenerated]
			set
			{
				this.<fileName>k__BackingField = value;
			}
		}

		// Token: 0x17000111 RID: 273
		// (set) Token: 0x060005B3 RID: 1459 RVA: 0x0000E5E5 File Offset: 0x0000C7E5
		public int order
		{
			[CompilerGenerated]
			set
			{
				this.<order>k__BackingField = value;
			}
		}
	}
}
