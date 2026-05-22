using System;

namespace UnityEngine
{
	// Token: 0x02000015 RID: 21
	internal enum CollisionPairFlags : ushort
	{
		// Token: 0x0400003C RID: 60
		RemovedShape = 1,
		// Token: 0x0400003D RID: 61
		RemovedOtherShape,
		// Token: 0x0400003E RID: 62
		ActorPairHasFirstTouch = 4,
		// Token: 0x0400003F RID: 63
		ActorPairLostTouch = 8,
		// Token: 0x04000040 RID: 64
		InternalHasImpulses = 16,
		// Token: 0x04000041 RID: 65
		InternalContactsAreFlipped = 32
	}
}
