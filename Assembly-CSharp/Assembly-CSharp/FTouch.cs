using System;
using UnityEngine;

// Token: 0x02000029 RID: 41
public class FTouch
{
	// Token: 0x1700002C RID: 44
	// (get) Token: 0x06000118 RID: 280 RVA: 0x00007F35 File Offset: 0x00006135
	public bool IsForceful
	{
		get
		{
			return Input.touchPressureSupported && this.maximumPossibleForce > 1f && this.force / this.maximumPossibleForce > 0.8f;
		}
	}

	// Token: 0x06000119 RID: 281 RVA: 0x00007F64 File Offset: 0x00006164
	public override string ToString()
	{
		return string.Format("[FTouch fingerId={0} position={1} phase={2} source={3}]", new object[] { this.fingerId, this.position, this.phase, this.source });
	}

	// Token: 0x040000D7 RID: 215
	public int fingerId;

	// Token: 0x040000D8 RID: 216
	public Vector2 position;

	// Token: 0x040000D9 RID: 217
	public Vector2 deltaPosition;

	// Token: 0x040000DA RID: 218
	public float deltaTime;

	// Token: 0x040000DB RID: 219
	public int tapCount;

	// Token: 0x040000DC RID: 220
	public TouchPhase phase;

	// Token: 0x040000DD RID: 221
	public FTouchSlot slot;

	// Token: 0x040000DE RID: 222
	public float force = 1f;

	// Token: 0x040000DF RID: 223
	public float maximumPossibleForce = 1f;

	// Token: 0x040000E0 RID: 224
	public FTouchSource source;
}
