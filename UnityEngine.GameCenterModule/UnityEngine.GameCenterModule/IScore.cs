using System;

namespace UnityEngine.SocialPlatforms
{
	// Token: 0x02000002 RID: 2
	public interface IScore
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000001 RID: 1
		long value { get; }

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000002 RID: 2
		DateTime date { get; }

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000003 RID: 3
		string userID { get; }

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000004 RID: 4
		int rank { get; }
	}
}
