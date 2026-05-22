using System;
using System.Runtime.InteropServices;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000004 RID: 4
	[UsedByNativeCode("SubsystemDescriptorBase")]
	[StructLayout(0)]
	public abstract class IntegratedSubsystemDescriptor : ISubsystemDescriptor
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000004 RID: 4 RVA: 0x00002062 File Offset: 0x00000262
		public string id
		{
			get
			{
				return SubsystemDescriptorBindings.GetId(this.m_Ptr);
			}
		}

		// Token: 0x04000003 RID: 3
		internal IntPtr m_Ptr;
	}
}
