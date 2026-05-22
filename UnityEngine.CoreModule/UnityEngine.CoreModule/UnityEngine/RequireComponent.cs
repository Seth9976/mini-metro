using System;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x020000FF RID: 255
	[RequiredByNativeCode]
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
	public sealed class RequireComponent : Attribute
	{
		// Token: 0x060005AE RID: 1454 RVA: 0x0000E592 File Offset: 0x0000C792
		public RequireComponent(Type requiredComponent)
		{
			this.m_Type0 = requiredComponent;
		}

		// Token: 0x04000496 RID: 1174
		public Type m_Type0;

		// Token: 0x04000497 RID: 1175
		public Type m_Type1;

		// Token: 0x04000498 RID: 1176
		public Type m_Type2;
	}
}
