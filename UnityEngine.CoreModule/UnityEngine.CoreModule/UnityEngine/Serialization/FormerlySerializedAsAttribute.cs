using System;
using UnityEngine.Scripting;

namespace UnityEngine.Serialization
{
	// Token: 0x020001A0 RID: 416
	[AttributeUsage(AttributeTargets.Field, AllowMultiple = true, Inherited = false)]
	[RequiredByNativeCode]
	public class FormerlySerializedAsAttribute : Attribute
	{
		// Token: 0x06000861 RID: 2145 RVA: 0x00013B29 File Offset: 0x00011D29
		public FormerlySerializedAsAttribute(string oldName)
		{
			this.m_oldName = oldName;
		}

		// Token: 0x040005CF RID: 1487
		private string m_oldName;
	}
}
