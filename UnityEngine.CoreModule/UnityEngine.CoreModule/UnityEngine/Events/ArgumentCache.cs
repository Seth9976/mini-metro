using System;
using UnityEngine.Serialization;

namespace UnityEngine.Events
{
	// Token: 0x02000189 RID: 393
	[Serializable]
	internal class ArgumentCache : ISerializationCallbackReceiver
	{
		// Token: 0x1700017D RID: 381
		// (get) Token: 0x060007F7 RID: 2039 RVA: 0x000127E8 File Offset: 0x000109E8
		public Object unityObjectArgument
		{
			get
			{
				return this.m_ObjectArgument;
			}
		}

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x060007F8 RID: 2040 RVA: 0x00012800 File Offset: 0x00010A00
		public string unityObjectArgumentAssemblyTypeName
		{
			get
			{
				return this.m_ObjectArgumentAssemblyTypeName;
			}
		}

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x060007F9 RID: 2041 RVA: 0x00012818 File Offset: 0x00010A18
		public int intArgument
		{
			get
			{
				return this.m_IntArgument;
			}
		}

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x060007FA RID: 2042 RVA: 0x00012830 File Offset: 0x00010A30
		public float floatArgument
		{
			get
			{
				return this.m_FloatArgument;
			}
		}

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x060007FB RID: 2043 RVA: 0x00012848 File Offset: 0x00010A48
		public string stringArgument
		{
			get
			{
				return this.m_StringArgument;
			}
		}

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x060007FC RID: 2044 RVA: 0x00012860 File Offset: 0x00010A60
		public bool boolArgument
		{
			get
			{
				return this.m_BoolArgument;
			}
		}

		// Token: 0x060007FD RID: 2045 RVA: 0x00012878 File Offset: 0x00010A78
		public void OnBeforeSerialize()
		{
			this.m_ObjectArgumentAssemblyTypeName = UnityEventTools.TidyAssemblyTypeName(this.m_ObjectArgumentAssemblyTypeName);
		}

		// Token: 0x060007FE RID: 2046 RVA: 0x00012878 File Offset: 0x00010A78
		public void OnAfterDeserialize()
		{
			this.m_ObjectArgumentAssemblyTypeName = UnityEventTools.TidyAssemblyTypeName(this.m_ObjectArgumentAssemblyTypeName);
		}

		// Token: 0x040005AC RID: 1452
		[FormerlySerializedAs("objectArgument")]
		[SerializeField]
		private Object m_ObjectArgument;

		// Token: 0x040005AD RID: 1453
		[FormerlySerializedAs("objectArgumentAssemblyTypeName")]
		[SerializeField]
		private string m_ObjectArgumentAssemblyTypeName;

		// Token: 0x040005AE RID: 1454
		[FormerlySerializedAs("intArgument")]
		[SerializeField]
		private int m_IntArgument;

		// Token: 0x040005AF RID: 1455
		[SerializeField]
		[FormerlySerializedAs("floatArgument")]
		private float m_FloatArgument;

		// Token: 0x040005B0 RID: 1456
		[SerializeField]
		[FormerlySerializedAs("stringArgument")]
		private string m_StringArgument;

		// Token: 0x040005B1 RID: 1457
		[SerializeField]
		private bool m_BoolArgument;
	}
}
