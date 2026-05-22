using System;
using System.Reflection;
using UnityEngine;

// Token: 0x0200008A RID: 138
public static class GoTweenUtils
{
	// Token: 0x06000420 RID: 1056 RVA: 0x00012104 File Offset: 0x00010304
	public static Func<float, float, float, float, float> easeFunctionForType(GoEaseType easeType)
	{
		switch (easeType)
		{
		case GoEaseType.Linear:
			return new Func<float, float, float, float, float>(GoEaseLinear.EaseNone);
		case GoEaseType.SineIn:
			return new Func<float, float, float, float, float>(GoEaseSinusoidal.EaseIn);
		case GoEaseType.SineOut:
			return new Func<float, float, float, float, float>(GoEaseSinusoidal.EaseOut);
		case GoEaseType.SineInOut:
			return new Func<float, float, float, float, float>(GoEaseSinusoidal.EaseInOut);
		case GoEaseType.QuadIn:
			return new Func<float, float, float, float, float>(GoEaseQuadratic.EaseIn);
		case GoEaseType.QuadOut:
			return new Func<float, float, float, float, float>(GoEaseQuadratic.EaseOut);
		case GoEaseType.QuadInOut:
			return new Func<float, float, float, float, float>(GoEaseQuadratic.EaseInOut);
		case GoEaseType.CubicIn:
			return new Func<float, float, float, float, float>(GoEaseCubic.EaseIn);
		case GoEaseType.CubicOut:
			return new Func<float, float, float, float, float>(GoEaseCubic.EaseOut);
		case GoEaseType.CubicInOut:
			return new Func<float, float, float, float, float>(GoEaseCubic.EaseInOut);
		case GoEaseType.QuartIn:
			return new Func<float, float, float, float, float>(GoEaseQuartic.EaseIn);
		case GoEaseType.QuartOut:
			return new Func<float, float, float, float, float>(GoEaseQuartic.EaseOut);
		case GoEaseType.QuartInOut:
			return new Func<float, float, float, float, float>(GoEaseQuartic.EaseInOut);
		case GoEaseType.QuintIn:
			return new Func<float, float, float, float, float>(GoEaseQuintic.EaseIn);
		case GoEaseType.QuintOut:
			return new Func<float, float, float, float, float>(GoEaseQuintic.EaseOut);
		case GoEaseType.QuintInOut:
			return new Func<float, float, float, float, float>(GoEaseQuintic.EaseInOut);
		case GoEaseType.ExpoIn:
			return new Func<float, float, float, float, float>(GoEaseExponential.EaseIn);
		case GoEaseType.ExpoOut:
			return new Func<float, float, float, float, float>(GoEaseExponential.EaseOut);
		case GoEaseType.ExpoInOut:
			return new Func<float, float, float, float, float>(GoEaseExponential.EaseInOut);
		case GoEaseType.CircIn:
			return new Func<float, float, float, float, float>(GoEaseCircular.EaseIn);
		case GoEaseType.CircOut:
			return new Func<float, float, float, float, float>(GoEaseCircular.EaseOut);
		case GoEaseType.CircInOut:
			return new Func<float, float, float, float, float>(GoEaseCircular.EaseInOut);
		case GoEaseType.ElasticIn:
			return new Func<float, float, float, float, float>(GoEaseElastic.EaseIn);
		case GoEaseType.ElasticOut:
			return new Func<float, float, float, float, float>(GoEaseElastic.EaseOut);
		case GoEaseType.ElasticInOut:
			return new Func<float, float, float, float, float>(GoEaseElastic.EaseInOut);
		case GoEaseType.Punch:
			return new Func<float, float, float, float, float>(GoEaseElastic.Punch);
		case GoEaseType.BackIn:
			return new Func<float, float, float, float, float>(GoEaseBack.EaseIn);
		case GoEaseType.BackOut:
			return new Func<float, float, float, float, float>(GoEaseBack.EaseOut);
		case GoEaseType.BackInOut:
			return new Func<float, float, float, float, float>(GoEaseBack.EaseInOut);
		case GoEaseType.BounceIn:
			return new Func<float, float, float, float, float>(GoEaseBounce.EaseIn);
		case GoEaseType.BounceOut:
			return new Func<float, float, float, float, float>(GoEaseBounce.EaseOut);
		case GoEaseType.BounceInOut:
			return new Func<float, float, float, float, float>(GoEaseBounce.EaseInOut);
		default:
			return new Func<float, float, float, float, float>(GoEaseLinear.EaseNone);
		}
	}

	// Token: 0x06000421 RID: 1057 RVA: 0x00012348 File Offset: 0x00010548
	public static T setterForProperty<T>(object targetObject, string propertyName)
	{
		PropertyInfo property = targetObject.GetType().GetProperty(propertyName);
		if (property == null)
		{
			Debug.Log("could not find property with name: " + propertyName);
			return default(T);
		}
		return (T)((object)Delegate.CreateDelegate(typeof(T), targetObject, property.GetSetMethod()));
	}

	// Token: 0x06000422 RID: 1058 RVA: 0x000123A0 File Offset: 0x000105A0
	public static T getterForProperty<T>(object targetObject, string propertyName)
	{
		PropertyInfo property = targetObject.GetType().GetProperty(propertyName);
		if (property == null)
		{
			Debug.Log("could not find property with name: " + propertyName);
			return default(T);
		}
		return (T)((object)Delegate.CreateDelegate(typeof(T), targetObject, property.GetGetMethod()));
	}

	// Token: 0x06000423 RID: 1059 RVA: 0x000123F8 File Offset: 0x000105F8
	public static Color unclampedColorLerp(Color c1, Color diff, float value)
	{
		return new Color(c1.r + diff.r * value, c1.g + diff.g * value, c1.b + diff.b * value, c1.a + diff.a * value);
	}

	// Token: 0x06000424 RID: 1060 RVA: 0x00012448 File Offset: 0x00010648
	public static Color32 unclampedColor32Lerp(Color32 c1, int[] diff, float value)
	{
		return new Color32((byte)((float)c1.r + (float)diff[0] * value), (byte)((float)c1.g + (float)diff[1] * value), (byte)((float)c1.b + (float)diff[2] * value), (byte)((float)c1.a + (float)diff[3] * value));
	}

	// Token: 0x06000425 RID: 1061 RVA: 0x00012496 File Offset: 0x00010696
	public static Vector2 unclampedVector2Lerp(Vector2 v1, Vector2 diff, float value)
	{
		return new Vector2(v1.x + diff.x * value, v1.y + diff.y * value);
	}

	// Token: 0x06000426 RID: 1062 RVA: 0x000124BB File Offset: 0x000106BB
	public static Vector3 unclampedVector3Lerp(Vector3 v1, Vector3 diff, float value)
	{
		return new Vector3(v1.x + diff.x * value, v1.y + diff.y * value, v1.z + diff.z * value);
	}

	// Token: 0x06000427 RID: 1063 RVA: 0x000124F0 File Offset: 0x000106F0
	public static Vector4 unclampedVector4Lerp(Vector4 v1, Vector4 diff, float value)
	{
		return new Vector4(v1.x + diff.x * value, v1.y + diff.y * value, v1.z + diff.z * value, v1.w + diff.w * value);
	}
}
