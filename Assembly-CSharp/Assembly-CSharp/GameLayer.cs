using System;
using System.Collections;
using UnityEngine;

// Token: 0x020001A4 RID: 420
public class GameLayer : FContainer
{
	// Token: 0x0600133F RID: 4927 RVA: 0x00071C62 File Offset: 0x0006FE62
	public void Release(bool tween = true)
	{
		if (tween)
		{
			Main.Instance.StartCoroutine(this.ReleaseCoroutine());
			return;
		}
		base.RemoveFromContainer();
	}

	// Token: 0x06001340 RID: 4928 RVA: 0x00071C7F File Offset: 0x0006FE7F
	private IEnumerator ReleaseCoroutine()
	{
		yield return new WaitForSeconds(0.45f);
		base.RemoveFromContainer();
		yield break;
	}
}
