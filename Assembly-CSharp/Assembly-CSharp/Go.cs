using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

// Token: 0x02000071 RID: 113
public class Go : MonoBehaviour
{
	// Token: 0x17000089 RID: 137
	// (get) Token: 0x0600035A RID: 858 RVA: 0x0000FD60 File Offset: 0x0000DF60
	public static Go instance
	{
		get
		{
			if (!Go._instance && !Go._applicationIsQuitting)
			{
				Go._instance = global::UnityEngine.Object.FindObjectOfType(typeof(Go)) as Go;
				if (!Go._instance)
				{
					GameObject gameObject = new GameObject("GoKit");
					Go._instance = gameObject.AddComponent<Go>();
					global::UnityEngine.Object.DontDestroyOnLoad(gameObject);
				}
			}
			return Go._instance;
		}
	}

	// Token: 0x0600035B RID: 859 RVA: 0x0000FDC4 File Offset: 0x0000DFC4
	private void handleUpdateOfType(GoUpdateType updateType, float deltaTime)
	{
		for (int i = Go._tweens.Count - 1; i >= 0; i--)
		{
			AbstractGoTween abstractGoTween = Go._tweens[i];
			if (abstractGoTween.state == GoTweenState.Destroyed)
			{
				Go.removeTween(abstractGoTween);
			}
			else if (abstractGoTween.updateType == updateType && abstractGoTween.state == GoTweenState.Running && abstractGoTween.update(deltaTime * abstractGoTween.timeScale) && (abstractGoTween.state == GoTweenState.Destroyed || abstractGoTween.autoRemoveOnComplete))
			{
				Go.removeTween(abstractGoTween);
				abstractGoTween.destroy();
			}
		}
	}

	// Token: 0x0600035C RID: 860 RVA: 0x0000FE45 File Offset: 0x0000E045
	private void Update()
	{
		if (Go._tweens.Count == 0)
		{
			return;
		}
		this.handleUpdateOfType(GoUpdateType.Update, Time.deltaTime);
	}

	// Token: 0x0600035D RID: 861 RVA: 0x0000FE60 File Offset: 0x0000E060
	private void LateUpdate()
	{
		if (Go._tweens.Count == 0)
		{
			return;
		}
		this.handleUpdateOfType(GoUpdateType.LateUpdate, Time.deltaTime);
	}

	// Token: 0x0600035E RID: 862 RVA: 0x0000FE7B File Offset: 0x0000E07B
	private void FixedUpdate()
	{
		if (Go._tweens.Count == 0)
		{
			return;
		}
		this.handleUpdateOfType(GoUpdateType.FixedUpdate, Time.deltaTime);
	}

	// Token: 0x0600035F RID: 863 RVA: 0x0000FE96 File Offset: 0x0000E096
	private void OnApplicationQuit()
	{
		Go._instance = null;
		global::UnityEngine.Object.Destroy(base.gameObject);
		Go._applicationIsQuitting = true;
	}

	// Token: 0x06000360 RID: 864 RVA: 0x0000FEAF File Offset: 0x0000E0AF
	private IEnumerator timeScaleIndependentUpdate()
	{
		this._timeScaleIndependentUpdateIsRunning = true;
		float time = Time.realtimeSinceStartup;
		while (Go._tweens.Count > 0)
		{
			float num = Time.realtimeSinceStartup - time;
			time = Time.realtimeSinceStartup;
			this.handleUpdateOfType(GoUpdateType.TimeScaleIndependentUpdate, num);
			yield return null;
		}
		this._timeScaleIndependentUpdateIsRunning = false;
		yield break;
	}

	// Token: 0x06000361 RID: 865 RVA: 0x0000FEC0 File Offset: 0x0000E0C0
	private static bool handleDuplicatePropertiesInTween(GoTween tween)
	{
		List<GoTween> list = Go.tweensWithTarget(tween.target, false);
		List<AbstractTweenProperty> list2 = tween.allTweenProperties();
		foreach (GoTween goTween in list)
		{
			foreach (AbstractTweenProperty abstractTweenProperty in list2)
			{
				if (goTween.containsTweenProperty(abstractTweenProperty))
				{
					if (Go.duplicatePropertyRule == GoDuplicatePropertyRuleType.DontAddCurrentProperty)
					{
						return true;
					}
					if (Go.duplicatePropertyRule == GoDuplicatePropertyRuleType.RemoveRunningProperty)
					{
						goTween.removeTweenProperty(abstractTweenProperty);
					}
					return false;
				}
			}
		}
		return false;
	}

	// Token: 0x06000362 RID: 866 RVA: 0x0000FF84 File Offset: 0x0000E184
	[Conditional("UNITY_EDITOR")]
	private static void log(object format, params object[] paramList)
	{
		if (format is string)
		{
			Debug.Log(string.Format(format as string, paramList));
			return;
		}
		Debug.Log(format);
	}

	// Token: 0x06000363 RID: 867 RVA: 0x0000FFA6 File Offset: 0x0000E1A6
	[Conditional("UNITY_EDITOR")]
	public static void warn(object format, params object[] paramList)
	{
		if (Go.logLevel == GoLogLevel.None || Go.logLevel == GoLogLevel.Info)
		{
			return;
		}
		if (format is string)
		{
			Debug.LogWarning(string.Format(format as string, paramList));
			return;
		}
		Debug.LogWarning(format);
	}

	// Token: 0x06000364 RID: 868 RVA: 0x0000FFD8 File Offset: 0x0000E1D8
	[Conditional("UNITY_EDITOR")]
	public static void error(object format, params object[] paramList)
	{
		if (Go.logLevel == GoLogLevel.None || Go.logLevel == GoLogLevel.Info || Go.logLevel == GoLogLevel.Warn)
		{
			return;
		}
		if (format is string)
		{
			Debug.LogError(string.Format(format as string, paramList));
			return;
		}
		Debug.LogError(format);
	}

	// Token: 0x06000365 RID: 869 RVA: 0x00010012 File Offset: 0x0000E212
	public static GoTween to(object target, float duration, GoTweenConfig config)
	{
		GoTween goTween = new GoTween(target, duration, config, null);
		Go.addTween(goTween);
		return goTween;
	}

	// Token: 0x06000366 RID: 870 RVA: 0x00010023 File Offset: 0x0000E223
	public static GoTween from(object target, float duration, GoTweenConfig config)
	{
		config.setIsFrom();
		GoTween goTween = new GoTween(target, duration, config, null);
		Go.addTween(goTween);
		return goTween;
	}

	// Token: 0x06000367 RID: 871 RVA: 0x0001003C File Offset: 0x0000E23C
	public static void addTween(AbstractGoTween tween)
	{
		if (!tween.isValid())
		{
			return;
		}
		if (Go._tweens.Contains(tween))
		{
			return;
		}
		if (Go.duplicatePropertyRule != GoDuplicatePropertyRuleType.None && tween is GoTween)
		{
			if (Go.handleDuplicatePropertiesInTween(tween as GoTween))
			{
				return;
			}
			if (!tween.isValid())
			{
				return;
			}
		}
		Go._tweens.Add(tween);
		if (!Go.instance.enabled)
		{
			Go._instance.enabled = true;
		}
		if (tween is GoTween && ((GoTween)tween).isFrom && tween.state != GoTweenState.Paused)
		{
			tween.update(0f);
		}
		if (!Go._instance._timeScaleIndependentUpdateIsRunning && tween.updateType == GoUpdateType.TimeScaleIndependentUpdate)
		{
			Go._instance.StartCoroutine(Go._instance.timeScaleIndependentUpdate());
		}
	}

	// Token: 0x06000368 RID: 872 RVA: 0x000100FC File Offset: 0x0000E2FC
	public static bool removeTween(AbstractGoTween tween)
	{
		if (Go._tweens.Contains(tween))
		{
			Go._tweens.Remove(tween);
			if (Go._instance != null && Go._tweens.Count == 0)
			{
				Go._instance.enabled = false;
			}
			return true;
		}
		return false;
	}

	// Token: 0x06000369 RID: 873 RVA: 0x0001014C File Offset: 0x0000E34C
	public static List<AbstractGoTween> tweensWithId(int id)
	{
		List<AbstractGoTween> list = null;
		foreach (AbstractGoTween abstractGoTween in Go._tweens)
		{
			if (abstractGoTween.id == id)
			{
				if (list == null)
				{
					list = new List<AbstractGoTween>();
				}
				list.Add(abstractGoTween);
			}
		}
		return list;
	}

	// Token: 0x0600036A RID: 874 RVA: 0x000101B4 File Offset: 0x0000E3B4
	public static List<GoTween> tweensWithTarget(object target, bool traverseCollections = false)
	{
		List<GoTween> list = new List<GoTween>();
		foreach (AbstractGoTween abstractGoTween in Go._tweens)
		{
			GoTween goTween = abstractGoTween as GoTween;
			if (goTween != null && goTween.target == target)
			{
				list.Add(goTween);
			}
			if (traverseCollections && goTween == null)
			{
				AbstractGoTweenCollection abstractGoTweenCollection = abstractGoTween as AbstractGoTweenCollection;
				if (abstractGoTweenCollection != null)
				{
					List<GoTween> list2 = abstractGoTweenCollection.tweensWithTarget(target);
					if (list2.Count > 0)
					{
						list.AddRange(list2);
					}
				}
			}
		}
		return list;
	}

	// Token: 0x0600036B RID: 875 RVA: 0x00010250 File Offset: 0x0000E450
	public static bool anyTweensWithTarget(object target, bool traverseCollections = false)
	{
		for (int i = 0; i < Go._tweens.Count; i++)
		{
			AbstractGoTween abstractGoTween = Go._tweens[i];
			GoTween goTween = abstractGoTween as GoTween;
			if (goTween != null && goTween.target == target)
			{
				return true;
			}
			if (traverseCollections && goTween == null)
			{
				AbstractGoTweenCollection abstractGoTweenCollection = abstractGoTween as AbstractGoTweenCollection;
				if (abstractGoTweenCollection != null && abstractGoTweenCollection.anyTweensWithTarget(target))
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x0600036C RID: 876 RVA: 0x000102B0 File Offset: 0x0000E4B0
	public static void killAllTweensWithTarget(object target)
	{
		foreach (GoTween goTween in Go.tweensWithTarget(target, true))
		{
			goTween.destroy();
		}
	}

	// Token: 0x040001F7 RID: 503
	public static GoEaseType defaultEaseType = GoEaseType.Linear;

	// Token: 0x040001F8 RID: 504
	public static GoLoopType defaultLoopType = GoLoopType.RestartFromBeginning;

	// Token: 0x040001F9 RID: 505
	public static GoUpdateType defaultUpdateType = GoUpdateType.Update;

	// Token: 0x040001FA RID: 506
	public static GoDuplicatePropertyRuleType duplicatePropertyRule = GoDuplicatePropertyRuleType.None;

	// Token: 0x040001FB RID: 507
	public static GoLogLevel logLevel = GoLogLevel.Warn;

	// Token: 0x040001FC RID: 508
	public static bool validateTargetObjectsEachTick = true;

	// Token: 0x040001FD RID: 509
	private static bool _applicationIsQuitting = false;

	// Token: 0x040001FE RID: 510
	private static List<AbstractGoTween> _tweens = new List<AbstractGoTween>();

	// Token: 0x040001FF RID: 511
	private bool _timeScaleIndependentUpdateIsRunning;

	// Token: 0x04000200 RID: 512
	private static Go _instance = null;
}
