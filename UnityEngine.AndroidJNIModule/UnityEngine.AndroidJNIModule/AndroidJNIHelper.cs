using System;
using System.Runtime.InteropServices;
using UnityEngine.Android;
using UnityEngine.Bindings;
using UnityEngine.Internal;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x0200000C RID: 12
	[NativeConditional("PLATFORM_ANDROID")]
	[StaticAccessor("AndroidJNIBindingsHelpers", StaticAccessorType.DoubleColon)]
	[NativeHeader("Modules/AndroidJNI/Public/AndroidJNIBindingsHelpers.h")]
	[UsedByNativeCode]
	public static class AndroidJNIHelper
	{
		// Token: 0x06000050 RID: 80 RVA: 0x000052C8 File Offset: 0x000034C8
		public static IntPtr GetConstructorID(IntPtr javaClass, [DefaultValue("")] string signature)
		{
			return _AndroidJNIHelper.GetConstructorID(javaClass, signature);
		}

		// Token: 0x06000051 RID: 81 RVA: 0x000052E4 File Offset: 0x000034E4
		public static IntPtr GetMethodID(IntPtr javaClass, string methodName, [DefaultValue("")] string signature, [DefaultValue("false")] bool isStatic)
		{
			return _AndroidJNIHelper.GetMethodID(javaClass, methodName, signature, isStatic);
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00005300 File Offset: 0x00003500
		public static IntPtr CreateJavaRunnable(AndroidJavaRunnable jrunnable)
		{
			return _AndroidJNIHelper.CreateJavaRunnable(jrunnable);
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00005318 File Offset: 0x00003518
		public static IntPtr CreateJavaProxy(AndroidJavaProxy proxy)
		{
			GCHandle gchandle = GCHandle.Alloc(proxy);
			IntPtr intPtr;
			try
			{
				intPtr = _AndroidJNIHelper.CreateJavaProxy(AndroidApp.UnityPlayerRaw, GCHandle.ToIntPtr(gchandle), proxy);
			}
			catch
			{
				gchandle.Free();
				throw;
			}
			return intPtr;
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00005360 File Offset: 0x00003560
		public static void CreateJNIArgArray(object[] args, Span<jvalue> jniArgs)
		{
			bool flag = args.Length != jniArgs.Length;
			if (flag)
			{
				throw new ArgumentException(string.Format("Both arrays must be of the same length, but are {0} and {1}", args.Length, jniArgs.Length));
			}
			_AndroidJNIHelper.CreateJNIArgArray(args, jniArgs);
		}

		// Token: 0x06000055 RID: 85 RVA: 0x000053AD File Offset: 0x000035AD
		public static void DeleteJNIArgArray(object[] args, Span<jvalue> jniArgs)
		{
			_AndroidJNIHelper.DeleteJNIArgArray(args, jniArgs);
		}

		// Token: 0x06000056 RID: 86 RVA: 0x000053B8 File Offset: 0x000035B8
		public static IntPtr GetConstructorID(IntPtr jclass, object[] args)
		{
			return _AndroidJNIHelper.GetConstructorID(jclass, args);
		}

		// Token: 0x06000057 RID: 87 RVA: 0x000053D4 File Offset: 0x000035D4
		public static IntPtr GetMethodID(IntPtr jclass, string methodName, object[] args, bool isStatic)
		{
			return _AndroidJNIHelper.GetMethodID(jclass, methodName, args, isStatic);
		}

		// Token: 0x06000058 RID: 88 RVA: 0x000053F0 File Offset: 0x000035F0
		public static ArrayType ConvertFromJNIArray<ArrayType>(IntPtr array)
		{
			return _AndroidJNIHelper.ConvertFromJNIArray<ArrayType>(array);
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00005408 File Offset: 0x00003608
		public static IntPtr GetMethodID<ReturnType>(IntPtr jclass, string methodName, object[] args, bool isStatic)
		{
			return _AndroidJNIHelper.GetMethodID<ReturnType>(jclass, methodName, args, isStatic);
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00005424 File Offset: 0x00003624
		private unsafe static IntPtr Box(jvalue val, string boxedClass, string signature)
		{
			IntPtr intPtr = AndroidJNISafe.FindClass(boxedClass);
			IntPtr intPtr2;
			try
			{
				IntPtr staticMethodID = AndroidJNISafe.GetStaticMethodID(intPtr, "valueOf", signature);
				Span<jvalue> span = new Span<jvalue>((void*)(&val), 1);
				intPtr2 = AndroidJNISafe.CallStaticObjectMethod(intPtr, staticMethodID, span);
			}
			finally
			{
				AndroidJNISafe.DeleteLocalRef(intPtr);
			}
			return intPtr2;
		}

		// Token: 0x0600005B RID: 91 RVA: 0x0000547C File Offset: 0x0000367C
		public static IntPtr Box(int value)
		{
			return AndroidJNIHelper.Box(new jvalue
			{
				i = value
			}, "java/lang/Integer", "(I)Ljava/lang/Integer;");
		}

		// Token: 0x0600005C RID: 92 RVA: 0x000054B0 File Offset: 0x000036B0
		public static IntPtr Box(bool value)
		{
			return AndroidJNIHelper.Box(new jvalue
			{
				z = value
			}, "java/lang/Boolean", "(Z)Ljava/lang/Boolean;");
		}
	}
}
