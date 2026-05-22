using System;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;

namespace UnityEngine.SceneManagement
{
	// Token: 0x020001A4 RID: 420
	[NativeHeader("Runtime/Export/SceneManager/Scene.bindings.h")]
	[Serializable]
	public struct Scene
	{
		// Token: 0x06000866 RID: 2150
		[StaticAccessor("SceneBindings", StaticAccessorType.DoubleColon)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern string GetNameInternal(int sceneHandle);

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x06000867 RID: 2151 RVA: 0x00013BCC File Offset: 0x00011DCC
		public int handle
		{
			get
			{
				return this.m_Handle;
			}
		}

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x06000868 RID: 2152 RVA: 0x00013BE4 File Offset: 0x00011DE4
		public string name
		{
			get
			{
				return Scene.GetNameInternal(this.handle);
			}
		}

		// Token: 0x06000869 RID: 2153 RVA: 0x00013C04 File Offset: 0x00011E04
		public override int GetHashCode()
		{
			return this.m_Handle;
		}

		// Token: 0x0600086A RID: 2154 RVA: 0x00013C1C File Offset: 0x00011E1C
		public override bool Equals(object other)
		{
			bool flag = !(other is Scene);
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				Scene scene = (Scene)other;
				flag2 = this.handle == scene.handle;
			}
			return flag2;
		}

		// Token: 0x040005D8 RID: 1496
		[HideInInspector]
		[SerializeField]
		private int m_Handle;
	}
}
