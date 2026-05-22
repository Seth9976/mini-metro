using System;

namespace UnityEngine
{
	// Token: 0x02000122 RID: 290
	[Serializable]
	public struct LazyLoadReference<T> where T : Object
	{
		// Token: 0x040004CF RID: 1231
		[SerializeField]
		private int m_InstanceID;
	}
}
