using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x0200006B RID: 107
	[NativeHeader("Runtime/Application/ApplicationInfo.h")]
	[NativeHeader("Runtime/BaseClasses/IsPlaying.h")]
	[NativeHeader("Runtime/Input/GetInput.h")]
	[NativeHeader("Runtime/Misc/PlayerSettings.h")]
	[NativeHeader("Runtime/Utilities/URLUtility.h")]
	[NativeHeader("Runtime/PreloadManager/PreloadManager.h")]
	[NativeHeader("Runtime/Input/InputManager.h")]
	[NativeHeader("Runtime/Misc/SystemInfo.h")]
	[NativeHeader("Runtime/Network/NetworkUtility.h")]
	[NativeHeader("Runtime/Misc/Player.h")]
	[NativeHeader("Runtime/File/ApplicationSpecificPersistentDataPath.h")]
	[NativeHeader("Runtime/Input/TargetFrameRate.h")]
	[NativeHeader("Runtime/Logging/LogSystem.h")]
	[NativeHeader("Runtime/PreloadManager/LoadSceneOperation.h")]
	[NativeHeader("Runtime/Export/Application/Application.bindings.h")]
	[NativeHeader("Runtime/Utilities/Argv.h")]
	[NativeHeader("Runtime/Application/AdsIdHandler.h")]
	[NativeHeader("Runtime/Misc/BuildSettings.h")]
	public class Application
	{
		// Token: 0x060000E1 RID: 225
		[FreeFunction("GetInputManager().QuitApplication")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void Quit(int exitCode);

		// Token: 0x060000E2 RID: 226 RVA: 0x00003677 File Offset: 0x00001877
		public static void Quit()
		{
			Application.Quit(0);
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x060000E3 RID: 227
		public static extern bool isPlaying
		{
			[FreeFunction("IsWorldPlaying")]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x060000E4 RID: 228
		public static extern bool isFocused
		{
			[FreeFunction("IsPlayerFocused")]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x060000E5 RID: 229
		public static extern string buildGUID
		{
			[FreeFunction("Application_Bindings::GetBuildGUID")]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x060000E6 RID: 230
		public static extern bool isBatchMode
		{
			[FreeFunction("::IsBatchmode")]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x060000E7 RID: 231
		public static extern string dataPath
		{
			[FreeFunction("GetAppDataPath", IsThreadSafe = true)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x060000E8 RID: 232
		public static extern string streamingAssetsPath
		{
			[FreeFunction("GetStreamingAssetsPath", IsThreadSafe = true)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x060000E9 RID: 233
		public static extern string persistentDataPath
		{
			[FreeFunction("GetPersistentDataPathApplicationSpecific")]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x060000EA RID: 234
		public static extern string temporaryCachePath
		{
			[FreeFunction("GetTemporaryCachePathApplicationSpecific")]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x060000EB RID: 235
		public static extern string absoluteURL
		{
			[FreeFunction("GetPlayerSettings().GetAbsoluteURL")]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x060000EC RID: 236 RVA: 0x00003684 File Offset: 0x00001884
		[Obsolete("Application.ExternalEval is deprecated. See https://docs.unity3d.com/Manual/webgl-interactingwithbrowserscripting.html for alternatives.")]
		public static void ExternalEval(string script)
		{
			bool flag = script.Length > 0 && script[script.Length - 1] != ';';
			if (flag)
			{
				script += ";";
			}
			Application.Internal_ExternalCall(script);
		}

		// Token: 0x060000ED RID: 237
		[FreeFunction("Application_Bindings::ExternalCall")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void Internal_ExternalCall(string script);

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x060000EE RID: 238
		public static extern string unityVersion
		{
			[FreeFunction("Application_Bindings::GetUnityVersion", IsThreadSafe = true)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x060000EF RID: 239
		public static extern string version
		{
			[FreeFunction("GetApplicationInfo().GetVersion")]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x060000F0 RID: 240
		public static extern string installerName
		{
			[FreeFunction("GetApplicationInfo().GetInstallerName")]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060000F1 RID: 241
		public static extern ApplicationInstallMode installMode
		{
			[FreeFunction("GetApplicationInfo().GetInstallMode")]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060000F2 RID: 242
		public static extern string productName
		{
			[FreeFunction("GetPlayerSettings().GetProductName")]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060000F3 RID: 243
		public static extern string companyName
		{
			[FreeFunction("GetPlayerSettings().GetCompanyName")]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060000F4 RID: 244
		public static extern string cloudProjectId
		{
			[FreeFunction("GetPlayerSettings().GetCloudProjectId")]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x060000F5 RID: 245
		[FreeFunction("OpenURL")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void OpenURL(string url);

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060000F6 RID: 246
		// (set) Token: 0x060000F7 RID: 247
		public static extern int targetFrameRate
		{
			[FreeFunction("GetTargetFrameRate")]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[FreeFunction("SetTargetFrameRate")]
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x060000F8 RID: 248
		[FreeFunction("Application_Bindings::SetLogCallbackDefined")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void SetLogCallbackDefined(bool defined);

		// Token: 0x060000F9 RID: 249
		[FreeFunction("Application_Bindings::RequestUserAuthorization")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern AsyncOperation RequestUserAuthorization(UserAuthorization mode);

		// Token: 0x060000FA RID: 250
		[FreeFunction("Application_Bindings::HasUserAuthorization")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern bool HasUserAuthorization(UserAuthorization mode);

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060000FB RID: 251
		public static extern RuntimePlatform platform
		{
			[FreeFunction("systeminfo::GetRuntimePlatform", IsThreadSafe = true)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000FC RID: 252
		public static extern SystemLanguage systemLanguage
		{
			[FreeFunction("(SystemLanguage)systeminfo::GetSystemLanguage")]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x060000FD RID: 253 RVA: 0x000036CC File Offset: 0x000018CC
		[RequiredByNativeCode]
		internal static void CallLowMemory(ApplicationMemoryUsage usage)
		{
			Application.MemoryUsageChangedCallback memoryUsageChangedCallback = Application.memoryUsageChanged;
			bool flag = memoryUsageChangedCallback != null;
			if (flag)
			{
				ApplicationMemoryUsageChange applicationMemoryUsageChange = new ApplicationMemoryUsageChange(usage);
				memoryUsageChangedCallback(in applicationMemoryUsageChange);
			}
			if (usage > ApplicationMemoryUsage.High)
			{
				if (usage != ApplicationMemoryUsage.Critical)
				{
					throw new Exception(string.Format("Unknown application memory usage: {0}", usage));
				}
				Application.LowMemoryCallback lowMemoryCallback = Application.lowMemory;
				bool flag2 = lowMemoryCallback != null;
				if (flag2)
				{
					lowMemoryCallback();
				}
			}
		}

		// Token: 0x060000FE RID: 254 RVA: 0x00003744 File Offset: 0x00001944
		[RequiredByNativeCode]
		internal static bool HasLogCallback()
		{
			return Application.s_LogCallbackHandler != null || Application.s_LogCallbackHandlerThreaded != null;
		}

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x060000FF RID: 255 RVA: 0x00003768 File Offset: 0x00001968
		// (remove) Token: 0x06000100 RID: 256 RVA: 0x00003787 File Offset: 0x00001987
		public static event Application.LogCallback logMessageReceivedThreaded
		{
			add
			{
				Application.s_LogCallbackHandlerThreaded = (Application.LogCallback)Delegate.Combine(Application.s_LogCallbackHandlerThreaded, value);
				Application.SetLogCallbackDefined(true);
			}
			remove
			{
				Application.s_LogCallbackHandlerThreaded = (Application.LogCallback)Delegate.Remove(Application.s_LogCallbackHandlerThreaded, value);
			}
		}

		// Token: 0x06000101 RID: 257 RVA: 0x000037A0 File Offset: 0x000019A0
		[RequiredByNativeCode]
		private static void CallLogCallback(string logString, string stackTrace, LogType type, bool invokedOnMainThread)
		{
			if (invokedOnMainThread)
			{
				Application.LogCallback logCallback = Application.s_LogCallbackHandler;
				bool flag = logCallback != null;
				if (flag)
				{
					logCallback(logString, stackTrace, type);
				}
			}
			Application.LogCallback logCallback2 = Application.s_LogCallbackHandlerThreaded;
			bool flag2 = logCallback2 != null;
			if (flag2)
			{
				logCallback2(logString, stackTrace, type);
			}
		}

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x06000102 RID: 258 RVA: 0x000037E8 File Offset: 0x000019E8
		// (remove) Token: 0x06000103 RID: 259 RVA: 0x0000381C File Offset: 0x00001A1C
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public static event Action<string> deepLinkActivated;

		// Token: 0x06000104 RID: 260 RVA: 0x00003850 File Offset: 0x00001A50
		[RequiredByNativeCode]
		private static bool Internal_ApplicationWantsToQuit()
		{
			bool flag = Application.wantsToQuit != null;
			if (flag)
			{
				foreach (Func<bool> func in Application.wantsToQuit.GetInvocationList())
				{
					try
					{
						bool flag2 = !func();
						if (flag2)
						{
							return false;
						}
					}
					catch (Exception ex)
					{
						Debug.LogException(ex);
					}
				}
			}
			return true;
		}

		// Token: 0x06000105 RID: 261 RVA: 0x000038D0 File Offset: 0x00001AD0
		[RequiredByNativeCode]
		private static void Internal_ApplicationInit()
		{
			Application.s_currentCancellationTokenSource = new CancellationTokenSource();
		}

		// Token: 0x06000106 RID: 262 RVA: 0x000038E0 File Offset: 0x00001AE0
		[RequiredByNativeCode]
		private static void Internal_ApplicationQuit()
		{
			Application.s_currentCancellationTokenSource.Cancel();
			bool flag = Application.quitting != null;
			if (flag)
			{
				Application.quitting();
			}
		}

		// Token: 0x06000107 RID: 263 RVA: 0x00003910 File Offset: 0x00001B10
		[RequiredByNativeCode]
		private static void Internal_ApplicationUnload()
		{
			bool flag = Application.unloading != null;
			if (flag)
			{
				Application.unloading();
			}
		}

		// Token: 0x06000108 RID: 264 RVA: 0x00003935 File Offset: 0x00001B35
		[RequiredByNativeCode]
		internal static void InvokeOnBeforeRender()
		{
			BeforeRenderHelper.Invoke();
		}

		// Token: 0x06000109 RID: 265 RVA: 0x00003940 File Offset: 0x00001B40
		[RequiredByNativeCode]
		internal static void InvokeFocusChanged(bool focus)
		{
			bool flag = Application.focusChanged != null;
			if (flag)
			{
				Application.focusChanged(focus);
			}
		}

		// Token: 0x0600010A RID: 266 RVA: 0x00003968 File Offset: 0x00001B68
		[RequiredByNativeCode]
		internal static void InvokeDeepLinkActivated(string url)
		{
			bool flag = Application.deepLinkActivated != null;
			if (flag)
			{
				Application.deepLinkActivated(url);
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x0600010B RID: 267 RVA: 0x00003990 File Offset: 0x00001B90
		public static bool isEditor
		{
			get
			{
				return false;
			}
		}

		// Token: 0x040000DC RID: 220
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private static Application.LowMemoryCallback lowMemory;

		// Token: 0x040000DD RID: 221
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private static Application.MemoryUsageChangedCallback memoryUsageChanged;

		// Token: 0x040000DE RID: 222
		private static Application.LogCallback s_LogCallbackHandler;

		// Token: 0x040000DF RID: 223
		private static Application.LogCallback s_LogCallbackHandlerThreaded;

		// Token: 0x040000E0 RID: 224
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private static Action<bool> focusChanged;

		// Token: 0x040000E2 RID: 226
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private static Func<bool> wantsToQuit;

		// Token: 0x040000E3 RID: 227
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private static Action quitting;

		// Token: 0x040000E4 RID: 228
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private static Action unloading;

		// Token: 0x040000E5 RID: 229
		private static CancellationTokenSource s_currentCancellationTokenSource = new CancellationTokenSource();

		// Token: 0x0200006C RID: 108
		// (Invoke) Token: 0x0600010E RID: 270
		public delegate void LowMemoryCallback();

		// Token: 0x0200006D RID: 109
		// (Invoke) Token: 0x06000110 RID: 272
		public delegate void MemoryUsageChangedCallback(in ApplicationMemoryUsageChange usage);

		// Token: 0x0200006E RID: 110
		// (Invoke) Token: 0x06000112 RID: 274
		public delegate void LogCallback(string condition, string stackTrace, LogType type);
	}
}
