using System;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000106 RID: 262
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
	[UsedByNativeCode]
	public class HelpURLAttribute : Attribute
	{
		// Token: 0x060005B8 RID: 1464 RVA: 0x0000E5EE File Offset: 0x0000C7EE
		public HelpURLAttribute(string url)
		{
			this.m_Url = url;
			this.m_DispatchingFieldName = "";
			this.m_Dispatcher = false;
		}

		// Token: 0x0400049E RID: 1182
		internal readonly string m_Url;

		// Token: 0x0400049F RID: 1183
		internal readonly bool m_Dispatcher;

		// Token: 0x040004A0 RID: 1184
		internal readonly string m_DispatchingFieldName;
	}
}
