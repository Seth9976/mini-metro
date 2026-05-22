using System;
using UnityEngine.UIElements.UIR;

namespace UnityEngine.UIElements
{
	// Token: 0x02000262 RID: 610
	internal struct ColorPage
	{
		// Token: 0x06000F67 RID: 3943 RVA: 0x0003CA40 File Offset: 0x0003AC40
		public static ColorPage Init(RenderChain renderChain, BMPAlloc alloc)
		{
			bool flag = alloc.IsValid();
			return new ColorPage
			{
				isValid = flag,
				pageAndID = (flag ? renderChain.shaderInfoAllocator.ColorAllocToVertexData(alloc) : default(Color32))
			};
		}

		// Token: 0x06000F68 RID: 3944 RVA: 0x0003CA8C File Offset: 0x0003AC8C
		public MeshBuilderNative.NativeColorPage ToNativeColorPage()
		{
			return new MeshBuilderNative.NativeColorPage
			{
				isValid = (this.isValid ? 1 : 0),
				pageAndID = this.pageAndID
			};
		}

		// Token: 0x040007F4 RID: 2036
		public bool isValid;

		// Token: 0x040007F5 RID: 2037
		public Color32 pageAndID;
	}
}
