using System;
using System.Runtime.CompilerServices;

namespace UnityEngine.Bindings
{
	// Token: 0x02000019 RID: 25
	[VisibleToOtherModules]
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Method | AttributeTargets.Property)]
	internal class StaticAccessorAttribute : Attribute
	{
		// Token: 0x17000012 RID: 18
		// (set) Token: 0x06000033 RID: 51 RVA: 0x000023D6 File Offset: 0x000005D6
		public string Name
		{
			[CompilerGenerated]
			set
			{
				this.<Name>k__BackingField = value;
			}
		}

		// Token: 0x17000013 RID: 19
		// (set) Token: 0x06000034 RID: 52 RVA: 0x000023DF File Offset: 0x000005DF
		public StaticAccessorType Type
		{
			[CompilerGenerated]
			set
			{
				this.<Type>k__BackingField = value;
			}
		}

		// Token: 0x06000035 RID: 53 RVA: 0x000023E8 File Offset: 0x000005E8
		[VisibleToOtherModules]
		internal StaticAccessorAttribute(string name)
		{
			this.Name = name;
		}

		// Token: 0x06000036 RID: 54 RVA: 0x000023FA File Offset: 0x000005FA
		public StaticAccessorAttribute(string name, StaticAccessorType type)
		{
			this.Name = name;
			this.Type = type;
		}
	}
}
