using System;
using UnityEngine;

// Token: 0x0200022E RID: 558
public class GoogleAnalytics : MonoBehaviour
{
	// Token: 0x0600189C RID: 6300 RVA: 0x000A7BEB File Offset: 0x000A5DEB
	private void Awake()
	{
		if (GoogleAnalytics.instance)
		{
			global::UnityEngine.Object.DestroyImmediate(base.gameObject);
			return;
		}
		global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		GoogleAnalytics.instance = this;
	}

	// Token: 0x0600189D RID: 6301 RVA: 0x00004B87 File Offset: 0x00002D87
	private void Start()
	{
	}

	// Token: 0x170006AB RID: 1707
	// (set) Token: 0x0600189E RID: 6302 RVA: 0x00004B87 File Offset: 0x00002D87
	public string Screen
	{
		set
		{
		}
	}

	// Token: 0x0600189F RID: 6303 RVA: 0x00003D18 File Offset: 0x00001F18
	public bool Event(string category, string action, string label = "", int value = -1)
	{
		return false;
	}

	// Token: 0x060018A0 RID: 6304 RVA: 0x00003D18 File Offset: 0x00001F18
	private bool Dispatch(string parameters)
	{
		return false;
	}

	// Token: 0x04000EB2 RID: 3762
	public string propertyId;

	// Token: 0x04000EB3 RID: 3763
	public static GoogleAnalytics instance;

	// Token: 0x04000EB4 RID: 3764
	public string bundleId;

	// Token: 0x04000EB5 RID: 3765
	public string appName;

	// Token: 0x04000EB6 RID: 3766
	private string screenRes;

	// Token: 0x04000EB7 RID: 3767
	private string clientId;
}
