using System;
using System.Collections.Generic;
using System.Timers;
using UnityEngine;

// Token: 0x0200004E RID: 78
public class RXProfiler : MonoBehaviour
{
	// Token: 0x060002A7 RID: 679 RVA: 0x00004B87 File Offset: 0x00002D87
	public void Update()
	{
	}

	// Token: 0x060002A8 RID: 680 RVA: 0x0000DE78 File Offset: 0x0000C078
	private static void CheckInstanceCounts()
	{
		foreach (KeyValuePair<Type, List<WeakReference>> keyValuePair in RXProfiler.instancesByType)
		{
			int num = 0;
			List<WeakReference> value = keyValuePair.Value;
			for (int i = value.Count - 1; i >= 0; i--)
			{
				if (value[i].Target == null)
				{
					num++;
					value.RemoveAt(i);
				}
			}
		}
	}

	// Token: 0x060002A9 RID: 681 RVA: 0x00004B87 File Offset: 0x00002D87
	public static void TrackLifeCycle(object thing)
	{
	}

	// Token: 0x0400018A RID: 394
	public static Dictionary<Type, List<WeakReference>> instancesByType = new Dictionary<Type, List<WeakReference>>();

	// Token: 0x0400018B RID: 395
	private static Timer _timer;
}
