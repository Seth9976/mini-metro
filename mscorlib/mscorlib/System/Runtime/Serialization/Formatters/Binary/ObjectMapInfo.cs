using System;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000500 RID: 1280
	internal sealed class ObjectMapInfo
	{
		// Token: 0x06002874 RID: 10356 RVA: 0x000A0C81 File Offset: 0x0009EE81
		internal ObjectMapInfo(int objectId, int numMembers, string[] memberNames, Type[] memberTypes)
		{
			this.objectId = objectId;
			this.numMembers = numMembers;
			this.memberNames = memberNames;
			this.memberTypes = memberTypes;
		}

		// Token: 0x06002875 RID: 10357 RVA: 0x000A0CA8 File Offset: 0x0009EEA8
		internal bool isCompatible(int numMembers, string[] memberNames, Type[] memberTypes)
		{
			bool flag = true;
			if (this.numMembers == numMembers)
			{
				for (int i = 0; i < numMembers; i++)
				{
					if (!this.memberNames[i].Equals(memberNames[i]))
					{
						flag = false;
						break;
					}
					if (memberTypes != null && this.memberTypes[i] != memberTypes[i])
					{
						flag = false;
						break;
					}
				}
			}
			else
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x040014D7 RID: 5335
		internal int objectId;

		// Token: 0x040014D8 RID: 5336
		private int numMembers;

		// Token: 0x040014D9 RID: 5337
		private string[] memberNames;

		// Token: 0x040014DA RID: 5338
		private Type[] memberTypes;
	}
}
