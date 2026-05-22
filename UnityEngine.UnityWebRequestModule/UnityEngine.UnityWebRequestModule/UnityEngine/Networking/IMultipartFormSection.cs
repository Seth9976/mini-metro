using System;

namespace UnityEngine.Networking
{
	// Token: 0x02000009 RID: 9
	public interface IMultipartFormSection
	{
		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000039 RID: 57
		string sectionName { get; }

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600003A RID: 58
		byte[] sectionData { get; }

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600003B RID: 59
		string fileName { get; }

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600003C RID: 60
		string contentType { get; }
	}
}
