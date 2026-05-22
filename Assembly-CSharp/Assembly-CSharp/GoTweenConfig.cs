using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000077 RID: 119
public class GoTweenConfig
{
	// Token: 0x17000090 RID: 144
	// (get) Token: 0x0600039C RID: 924 RVA: 0x00010B59 File Offset: 0x0000ED59
	public List<AbstractTweenProperty> tweenProperties
	{
		get
		{
			return this._tweenProperties;
		}
	}

	// Token: 0x0600039D RID: 925 RVA: 0x00010B64 File Offset: 0x0000ED64
	public GoTweenConfig position(Vector3 endValue, bool isRelative = false)
	{
		PositionTweenProperty positionTweenProperty = new PositionTweenProperty(endValue, isRelative, false);
		this._tweenProperties.Add(positionTweenProperty);
		return this;
	}

	// Token: 0x0600039E RID: 926 RVA: 0x00010B88 File Offset: 0x0000ED88
	public GoTweenConfig localPosition(Vector3 endValue, bool isRelative = false)
	{
		PositionTweenProperty positionTweenProperty = new PositionTweenProperty(endValue, isRelative, true);
		this._tweenProperties.Add(positionTweenProperty);
		return this;
	}

	// Token: 0x0600039F RID: 927 RVA: 0x00010BAC File Offset: 0x0000EDAC
	public GoTweenConfig positionPath(GoSpline path, bool isRelative = false, GoLookAtType lookAtType = GoLookAtType.None, Transform lookTarget = null)
	{
		PositionPathTweenProperty positionPathTweenProperty = new PositionPathTweenProperty(path, isRelative, false, lookAtType, lookTarget);
		this._tweenProperties.Add(positionPathTweenProperty);
		return this;
	}

	// Token: 0x060003A0 RID: 928 RVA: 0x00010BD2 File Offset: 0x0000EDD2
	public GoTweenConfig scale(float endValue, bool isRelative = false)
	{
		return this.scale(new Vector3(endValue, endValue, endValue), isRelative);
	}

	// Token: 0x060003A1 RID: 929 RVA: 0x00010BE4 File Offset: 0x0000EDE4
	public GoTweenConfig scale(Vector3 endValue, bool isRelative = false)
	{
		ScaleTweenProperty scaleTweenProperty = new ScaleTweenProperty(endValue, isRelative);
		this._tweenProperties.Add(scaleTweenProperty);
		return this;
	}

	// Token: 0x060003A2 RID: 930 RVA: 0x00010C08 File Offset: 0x0000EE08
	public GoTweenConfig scalePath(GoSpline path, bool isRelative = false)
	{
		ScalePathTweenProperty scalePathTweenProperty = new ScalePathTweenProperty(path, isRelative);
		this._tweenProperties.Add(scalePathTweenProperty);
		return this;
	}

	// Token: 0x060003A3 RID: 931 RVA: 0x00010C2C File Offset: 0x0000EE2C
	public GoTweenConfig eulerAngles(Vector3 endValue, bool isRelative = false)
	{
		EulerAnglesTweenProperty eulerAnglesTweenProperty = new EulerAnglesTweenProperty(endValue, isRelative, false);
		this._tweenProperties.Add(eulerAnglesTweenProperty);
		return this;
	}

	// Token: 0x060003A4 RID: 932 RVA: 0x00010C50 File Offset: 0x0000EE50
	public GoTweenConfig localEulerAngles(Vector3 endValue, bool isRelative = false)
	{
		EulerAnglesTweenProperty eulerAnglesTweenProperty = new EulerAnglesTweenProperty(endValue, isRelative, false);
		this._tweenProperties.Add(eulerAnglesTweenProperty);
		return this;
	}

	// Token: 0x060003A5 RID: 933 RVA: 0x00010C74 File Offset: 0x0000EE74
	public GoTweenConfig rotation(Vector3 endValue, bool isRelative = false)
	{
		RotationTweenProperty rotationTweenProperty = new RotationTweenProperty(endValue, isRelative, false);
		this._tweenProperties.Add(rotationTweenProperty);
		return this;
	}

	// Token: 0x060003A6 RID: 934 RVA: 0x00010C98 File Offset: 0x0000EE98
	public GoTweenConfig localRotation(Vector3 endValue, bool isRelative = false)
	{
		RotationTweenProperty rotationTweenProperty = new RotationTweenProperty(endValue, isRelative, true);
		this._tweenProperties.Add(rotationTweenProperty);
		return this;
	}

	// Token: 0x060003A7 RID: 935 RVA: 0x00010CBC File Offset: 0x0000EEBC
	public GoTweenConfig rotation(Quaternion endValue, bool isRelative = false)
	{
		RotationQuaternionTweenProperty rotationQuaternionTweenProperty = new RotationQuaternionTweenProperty(endValue, isRelative, false);
		this._tweenProperties.Add(rotationQuaternionTweenProperty);
		return this;
	}

	// Token: 0x060003A8 RID: 936 RVA: 0x00010CE0 File Offset: 0x0000EEE0
	public GoTweenConfig localRotation(Quaternion endValue, bool isRelative = false)
	{
		RotationQuaternionTweenProperty rotationQuaternionTweenProperty = new RotationQuaternionTweenProperty(endValue, isRelative, true);
		this._tweenProperties.Add(rotationQuaternionTweenProperty);
		return this;
	}

	// Token: 0x060003A9 RID: 937 RVA: 0x00010D04 File Offset: 0x0000EF04
	public GoTweenConfig materialColor(Color endValue, string colorName = "_Color", bool isRelative = false)
	{
		MaterialColorTweenProperty materialColorTweenProperty = new MaterialColorTweenProperty(endValue, colorName, isRelative);
		this._tweenProperties.Add(materialColorTweenProperty);
		return this;
	}

	// Token: 0x060003AA RID: 938 RVA: 0x00010D28 File Offset: 0x0000EF28
	public GoTweenConfig shake(Vector3 shakeMagnitude, GoShakeType shakeType = GoShakeType.Position, int frameMod = 1, bool useLocalProperties = false)
	{
		ShakeTweenProperty shakeTweenProperty = new ShakeTweenProperty(shakeMagnitude, shakeType, frameMod, useLocalProperties);
		this._tweenProperties.Add(shakeTweenProperty);
		return this;
	}

	// Token: 0x060003AB RID: 939 RVA: 0x00010D50 File Offset: 0x0000EF50
	public GoTweenConfig vector2Prop(string propertyName, Vector2 endValue, bool isRelative = false)
	{
		Vector2TweenProperty vector2TweenProperty = new Vector2TweenProperty(propertyName, endValue, isRelative);
		this._tweenProperties.Add(vector2TweenProperty);
		return this;
	}

	// Token: 0x060003AC RID: 940 RVA: 0x00010D74 File Offset: 0x0000EF74
	public GoTweenConfig vector3Prop(string propertyName, Vector3 endValue, bool isRelative = false)
	{
		Vector3TweenProperty vector3TweenProperty = new Vector3TweenProperty(propertyName, endValue, isRelative);
		this._tweenProperties.Add(vector3TweenProperty);
		return this;
	}

	// Token: 0x060003AD RID: 941 RVA: 0x00010D98 File Offset: 0x0000EF98
	public GoTweenConfig vector4Prop(string propertyName, Vector4 endValue, bool isRelative = false)
	{
		Vector4TweenProperty vector4TweenProperty = new Vector4TweenProperty(propertyName, endValue, isRelative);
		this._tweenProperties.Add(vector4TweenProperty);
		return this;
	}

	// Token: 0x060003AE RID: 942 RVA: 0x00010DBC File Offset: 0x0000EFBC
	public GoTweenConfig vector3PathProp(string propertyName, GoSpline path, bool isRelative = false)
	{
		Vector3PathTweenProperty vector3PathTweenProperty = new Vector3PathTweenProperty(propertyName, path, isRelative);
		this._tweenProperties.Add(vector3PathTweenProperty);
		return this;
	}

	// Token: 0x060003AF RID: 943 RVA: 0x00010DE0 File Offset: 0x0000EFE0
	public GoTweenConfig vector3XProp(string propertyName, float endValue, bool isRelative = false)
	{
		Vector3XTweenProperty vector3XTweenProperty = new Vector3XTweenProperty(propertyName, endValue, isRelative);
		this._tweenProperties.Add(vector3XTweenProperty);
		return this;
	}

	// Token: 0x060003B0 RID: 944 RVA: 0x00010E04 File Offset: 0x0000F004
	public GoTweenConfig vector3YProp(string propertyName, float endValue, bool isRelative = false)
	{
		Vector3YTweenProperty vector3YTweenProperty = new Vector3YTweenProperty(propertyName, endValue, isRelative);
		this._tweenProperties.Add(vector3YTweenProperty);
		return this;
	}

	// Token: 0x060003B1 RID: 945 RVA: 0x00010E28 File Offset: 0x0000F028
	public GoTweenConfig vector3ZProp(string propertyName, float endValue, bool isRelative = false)
	{
		Vector3ZTweenProperty vector3ZTweenProperty = new Vector3ZTweenProperty(propertyName, endValue, isRelative);
		this._tweenProperties.Add(vector3ZTweenProperty);
		return this;
	}

	// Token: 0x060003B2 RID: 946 RVA: 0x00010E4C File Offset: 0x0000F04C
	public GoTweenConfig colorProp(string propertyName, Color endValue, bool isRelative = false)
	{
		ColorTweenProperty colorTweenProperty = new ColorTweenProperty(propertyName, endValue, isRelative);
		this._tweenProperties.Add(colorTweenProperty);
		return this;
	}

	// Token: 0x060003B3 RID: 947 RVA: 0x00010E70 File Offset: 0x0000F070
	public GoTweenConfig color32Prop(string propertyName, Color32 endValue, bool isRelative = false)
	{
		Color32TweenProperty color32TweenProperty = new Color32TweenProperty(propertyName, endValue, isRelative);
		this._tweenProperties.Add(color32TweenProperty);
		return this;
	}

	// Token: 0x060003B4 RID: 948 RVA: 0x00010E94 File Offset: 0x0000F094
	public GoTweenConfig intProp(string propertyName, int endValue, bool isRelative = false)
	{
		IntTweenProperty intTweenProperty = new IntTweenProperty(propertyName, endValue, isRelative);
		this._tweenProperties.Add(intTweenProperty);
		return this;
	}

	// Token: 0x060003B5 RID: 949 RVA: 0x00010EB8 File Offset: 0x0000F0B8
	public GoTweenConfig floatProp(string propertyName, float endValue, bool isRelative = false)
	{
		FloatTweenProperty floatTweenProperty = new FloatTweenProperty(propertyName, endValue, isRelative);
		this._tweenProperties.Add(floatTweenProperty);
		return this;
	}

	// Token: 0x060003B6 RID: 950 RVA: 0x00010EDB File Offset: 0x0000F0DB
	public GoTweenConfig addTweenProperty(AbstractTweenProperty tweenProp)
	{
		this._tweenProperties.Add(tweenProp);
		return this;
	}

	// Token: 0x060003B7 RID: 951 RVA: 0x00010EEA File Offset: 0x0000F0EA
	public GoTweenConfig clearProperties()
	{
		this._tweenProperties.Clear();
		return this;
	}

	// Token: 0x060003B8 RID: 952 RVA: 0x00010EF8 File Offset: 0x0000F0F8
	public GoTweenConfig setDelay(float seconds)
	{
		this.delay = seconds;
		return this;
	}

	// Token: 0x060003B9 RID: 953 RVA: 0x00010F02 File Offset: 0x0000F102
	public GoTweenConfig setIterations(int iterations)
	{
		this.iterations = iterations;
		return this;
	}

	// Token: 0x060003BA RID: 954 RVA: 0x00010F0C File Offset: 0x0000F10C
	public GoTweenConfig setIterations(int iterations, GoLoopType loopType)
	{
		this.iterations = iterations;
		this.loopType = loopType;
		return this;
	}

	// Token: 0x060003BB RID: 955 RVA: 0x00010F1D File Offset: 0x0000F11D
	public GoTweenConfig setTimeScale(int timeScale)
	{
		this.timeScale = timeScale;
		return this;
	}

	// Token: 0x060003BC RID: 956 RVA: 0x00010F27 File Offset: 0x0000F127
	public GoTweenConfig setEaseType(GoEaseType easeType)
	{
		this.easeType = easeType;
		return this;
	}

	// Token: 0x060003BD RID: 957 RVA: 0x00010F31 File Offset: 0x0000F131
	public GoTweenConfig startPaused()
	{
		this.isPaused = true;
		return this;
	}

	// Token: 0x060003BE RID: 958 RVA: 0x00010F3B File Offset: 0x0000F13B
	public GoTweenConfig setUpdateType(GoUpdateType setUpdateType)
	{
		this.propertyUpdateType = setUpdateType;
		return this;
	}

	// Token: 0x060003BF RID: 959 RVA: 0x00010F45 File Offset: 0x0000F145
	public GoTweenConfig setIsFrom()
	{
		this.isFrom = true;
		return this;
	}

	// Token: 0x060003C0 RID: 960 RVA: 0x00010F4F File Offset: 0x0000F14F
	public GoTweenConfig onComplete(Action<AbstractGoTween> onComplete)
	{
		this.onCompleteHandler = onComplete;
		return this;
	}

	// Token: 0x060003C1 RID: 961 RVA: 0x00010F59 File Offset: 0x0000F159
	public GoTweenConfig onStart(Action<AbstractGoTween> onStart)
	{
		this.onStartHandler = onStart;
		return this;
	}

	// Token: 0x060003C2 RID: 962 RVA: 0x00010F63 File Offset: 0x0000F163
	public GoTweenConfig setId(int id)
	{
		this.id = id;
		return this;
	}

	// Token: 0x04000219 RID: 537
	private List<AbstractTweenProperty> _tweenProperties = new List<AbstractTweenProperty>();

	// Token: 0x0400021A RID: 538
	public int id;

	// Token: 0x0400021B RID: 539
	public float delay;

	// Token: 0x0400021C RID: 540
	public int iterations = 1;

	// Token: 0x0400021D RID: 541
	public int timeScale = 1;

	// Token: 0x0400021E RID: 542
	public GoLoopType loopType = Go.defaultLoopType;

	// Token: 0x0400021F RID: 543
	public GoEaseType easeType = Go.defaultEaseType;

	// Token: 0x04000220 RID: 544
	public bool isPaused;

	// Token: 0x04000221 RID: 545
	public GoUpdateType propertyUpdateType = Go.defaultUpdateType;

	// Token: 0x04000222 RID: 546
	public bool isFrom;

	// Token: 0x04000223 RID: 547
	public Action<AbstractGoTween> onCompleteHandler;

	// Token: 0x04000224 RID: 548
	public Action<AbstractGoTween> onStartHandler;
}
