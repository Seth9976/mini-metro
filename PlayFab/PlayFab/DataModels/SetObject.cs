using System;
using PlayFab.SharedModels;

namespace PlayFab.DataModels
{
	// Token: 0x0200024F RID: 591
	[Serializable]
	public class SetObject : PlayFabBaseModel
	{
		// Token: 0x04000BCC RID: 3020
		public object DataObject;

		// Token: 0x04000BCD RID: 3021
		public bool? DeleteObject;

		// Token: 0x04000BCE RID: 3022
		public string EscapedDataObject;

		// Token: 0x04000BCF RID: 3023
		public string ObjectName;
	}
}
