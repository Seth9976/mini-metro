using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000073 RID: 115
public class GoDummyPath : MonoBehaviour
{
	// Token: 0x06000375 RID: 885 RVA: 0x000103E3 File Offset: 0x0000E5E3
	public void OnDrawGizmos()
	{
		if (!this.forceStraightLinePath)
		{
			GoSpline goSpline = new GoSpline(this.nodes, false);
			Gizmos.color = this.pathColor;
			goSpline.drawGizmos((float)this.pathResolution);
		}
	}

	// Token: 0x04000205 RID: 517
	public string pathName = string.Empty;

	// Token: 0x04000206 RID: 518
	public Color pathColor = Color.magenta;

	// Token: 0x04000207 RID: 519
	public List<Vector3> nodes = new List<Vector3>
	{
		Vector3.zero,
		Vector3.zero
	};

	// Token: 0x04000208 RID: 520
	public bool useStandardHandles;

	// Token: 0x04000209 RID: 521
	public bool forceStraightLinePath;

	// Token: 0x0400020A RID: 522
	public int pathResolution = 50;
}
