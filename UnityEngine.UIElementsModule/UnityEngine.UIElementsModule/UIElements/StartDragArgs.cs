using System;
using System.Collections;
using System.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x02000151 RID: 337
	internal struct StartDragArgs
	{
		// Token: 0x0600093F RID: 2367 RVA: 0x00029F8D File Offset: 0x0002818D
		public StartDragArgs(string title, DragVisualMode visualMode)
		{
			this.title = title;
			this.visualMode = visualMode;
			this.genericData = null;
			this.unityObjectReferences = null;
		}

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x06000940 RID: 2368 RVA: 0x00029FAE File Offset: 0x000281AE
		public readonly string title { get; }

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x06000941 RID: 2369 RVA: 0x00029FB6 File Offset: 0x000281B6
		public readonly DragVisualMode visualMode { get; }

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x06000942 RID: 2370 RVA: 0x00029FBE File Offset: 0x000281BE
		// (set) Token: 0x06000943 RID: 2371 RVA: 0x00029FC6 File Offset: 0x000281C6
		internal Hashtable genericData { readonly get; private set; }

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x06000944 RID: 2372 RVA: 0x00029FCF File Offset: 0x000281CF
		// (set) Token: 0x06000945 RID: 2373 RVA: 0x00029FD7 File Offset: 0x000281D7
		internal IEnumerable<Object> unityObjectReferences { readonly get; private set; }

		// Token: 0x06000946 RID: 2374 RVA: 0x00029FE0 File Offset: 0x000281E0
		public void SetGenericData(string key, object data)
		{
			if (this.genericData == null)
			{
				this.genericData = new Hashtable();
			}
			this.genericData[key] = data;
		}
	}
}
