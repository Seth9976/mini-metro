using System;
using System.Reflection;

namespace System.Xml.Serialization
{
	// Token: 0x02000122 RID: 290
	internal class ConstantModel
	{
		// Token: 0x06000E99 RID: 3737 RVA: 0x0003FDA7 File Offset: 0x0003DFA7
		internal ConstantModel(FieldInfo fieldInfo, long value)
		{
			this.fieldInfo = fieldInfo;
			this.value = value;
		}

		// Token: 0x170003DB RID: 987
		// (get) Token: 0x06000E9A RID: 3738 RVA: 0x0003FDBD File Offset: 0x0003DFBD
		internal string Name
		{
			get
			{
				return this.fieldInfo.Name;
			}
		}

		// Token: 0x170003DC RID: 988
		// (get) Token: 0x06000E9B RID: 3739 RVA: 0x0003FDCA File Offset: 0x0003DFCA
		internal long Value
		{
			get
			{
				return this.value;
			}
		}

		// Token: 0x170003DD RID: 989
		// (get) Token: 0x06000E9C RID: 3740 RVA: 0x0003FDD2 File Offset: 0x0003DFD2
		internal FieldInfo FieldInfo
		{
			get
			{
				return this.fieldInfo;
			}
		}

		// Token: 0x04000633 RID: 1587
		private FieldInfo fieldInfo;

		// Token: 0x04000634 RID: 1588
		private long value;
	}
}
