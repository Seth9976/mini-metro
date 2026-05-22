using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000003 RID: 3
	[NativeHeader("Modules/Audio/Public/ScriptBindings/Audio.bindings.h")]
	[StaticAccessor("GetAudioManager()", StaticAccessorType.Dot)]
	public sealed class AudioSettings
	{
		// Token: 0x06000001 RID: 1
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern AudioSpeakerMode GetSpeakerMode();

		// Token: 0x06000002 RID: 2
		[NativeMethod(Name = "AudioSettings::GetSampleRate", IsFreeFunction = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern int GetSampleRate();

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000003 RID: 3 RVA: 0x00002050 File Offset: 0x00000250
		public static AudioSpeakerMode speakerMode
		{
			get
			{
				return AudioSettings.GetSpeakerMode();
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000004 RID: 4
		public static extern double dspTime
		{
			[NativeMethod(Name = "GetDSPTime", IsThreadSafe = true)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000005 RID: 5 RVA: 0x00002068 File Offset: 0x00000268
		public static int outputSampleRate
		{
			get
			{
				return AudioSettings.GetSampleRate();
			}
		}

		// Token: 0x06000006 RID: 6
		[NativeMethod(Name = "AudioSettings::GetDSPBufferSize", IsFreeFunction = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void GetDSPBufferSize(out int bufferLength, out int numBuffers);

		// Token: 0x06000007 RID: 7 RVA: 0x00002080 File Offset: 0x00000280
		[RequiredByNativeCode]
		internal static void InvokeOnAudioConfigurationChanged(bool deviceWasChanged)
		{
			bool flag = AudioSettings.OnAudioConfigurationChanged != null;
			if (flag)
			{
				AudioSettings.OnAudioConfigurationChanged(deviceWasChanged);
			}
		}

		// Token: 0x06000008 RID: 8 RVA: 0x000020A6 File Offset: 0x000002A6
		[RequiredByNativeCode]
		internal static void InvokeOnAudioSystemShuttingDown()
		{
			Action onAudioSystemShuttingDown = AudioSettings.OnAudioSystemShuttingDown;
			if (onAudioSystemShuttingDown != null)
			{
				onAudioSystemShuttingDown();
			}
		}

		// Token: 0x06000009 RID: 9 RVA: 0x000020B9 File Offset: 0x000002B9
		[RequiredByNativeCode]
		internal static void InvokeOnAudioSystemStartedUp()
		{
			Action onAudioSystemStartedUp = AudioSettings.OnAudioSystemStartedUp;
			if (onAudioSystemStartedUp != null)
			{
				onAudioSystemStartedUp();
			}
		}

		// Token: 0x0400000A RID: 10
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private static AudioSettings.AudioConfigurationChangeHandler OnAudioConfigurationChanged;

		// Token: 0x0400000B RID: 11
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private static Action OnAudioSystemShuttingDown;

		// Token: 0x0400000C RID: 12
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private static Action OnAudioSystemStartedUp;

		// Token: 0x02000004 RID: 4
		// (Invoke) Token: 0x0600000B RID: 11
		public delegate void AudioConfigurationChangeHandler(bool deviceWasChanged);
	}
}
