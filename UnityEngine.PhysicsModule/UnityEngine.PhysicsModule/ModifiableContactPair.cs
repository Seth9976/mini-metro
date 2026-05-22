using System;

namespace UnityEngine
{
	// Token: 0x02000007 RID: 7
	public struct ModifiableContactPair
	{
		// Token: 0x04000014 RID: 20
		private IntPtr actor;

		// Token: 0x04000015 RID: 21
		private IntPtr otherActor;

		// Token: 0x04000016 RID: 22
		private IntPtr shape;

		// Token: 0x04000017 RID: 23
		private IntPtr otherShape;

		// Token: 0x04000018 RID: 24
		public Quaternion rotation;

		// Token: 0x04000019 RID: 25
		public Vector3 position;

		// Token: 0x0400001A RID: 26
		public Quaternion otherRotation;

		// Token: 0x0400001B RID: 27
		public Vector3 otherPosition;

		// Token: 0x0400001C RID: 28
		private int numContacts;

		// Token: 0x0400001D RID: 29
		private IntPtr contacts;
	}
}
