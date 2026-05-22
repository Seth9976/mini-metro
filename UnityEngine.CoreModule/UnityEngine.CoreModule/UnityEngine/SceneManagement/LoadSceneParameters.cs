using System;

namespace UnityEngine.SceneManagement
{
	// Token: 0x020001AA RID: 426
	[Serializable]
	public struct LoadSceneParameters
	{
		// Token: 0x06000886 RID: 2182 RVA: 0x00013ED5 File Offset: 0x000120D5
		public LoadSceneParameters(LoadSceneMode mode)
		{
			this.m_LoadSceneMode = mode;
			this.m_LocalPhysicsMode = LocalPhysicsMode.None;
		}

		// Token: 0x040005E6 RID: 1510
		[SerializeField]
		private LoadSceneMode m_LoadSceneMode;

		// Token: 0x040005E7 RID: 1511
		[SerializeField]
		private LocalPhysicsMode m_LocalPhysicsMode;
	}
}
