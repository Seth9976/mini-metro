using System;
using PlayFab.SharedModels;

namespace PlayFab.DataModels
{
	// Token: 0x0200024D RID: 589
	[Serializable]
	public class ObjectResult : PlayFabBaseModel
	{
		// Token: 0x04000BC4 RID: 3012
		public object DataObject;

		// Token: 0x04000BC5 RID: 3013
		public string EscapedDataObject;

		// Token: 0x04000BC6 RID: 3014
		public string ObjectName;
	}
}
