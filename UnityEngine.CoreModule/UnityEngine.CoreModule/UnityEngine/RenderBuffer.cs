using System;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x0200009B RID: 155
	[NativeHeader("Runtime/Graphics/GraphicsScriptBindings.h")]
	public struct RenderBuffer
	{
		// Token: 0x040001C1 RID: 449
		internal int m_RenderTextureInstanceID;

		// Token: 0x040001C2 RID: 450
		internal IntPtr m_BufferPtr;
	}
}
