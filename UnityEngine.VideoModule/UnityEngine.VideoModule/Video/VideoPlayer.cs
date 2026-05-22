using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.Video
{
	// Token: 0x0200000C RID: 12
	[NativeHeader("Modules/Video/Public/VideoPlayer.h")]
	[RequiredByNativeCode]
	[RequireComponent(typeof(Transform))]
	public sealed class VideoPlayer : Behaviour
	{
		// Token: 0x17000001 RID: 1
		// (set) Token: 0x06000004 RID: 4
		public extern VideoSource source
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000005 RID: 5
		// (set) Token: 0x06000006 RID: 6
		[NativeName("VideoUrl")]
		public extern string url
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x17000003 RID: 3
		// (set) Token: 0x06000007 RID: 7
		[NativeName("VideoClip")]
		public extern VideoClip clip
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x17000004 RID: 4
		// (set) Token: 0x06000008 RID: 8
		public extern VideoRenderMode renderMode
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000009 RID: 9
		// (set) Token: 0x0600000A RID: 10
		[NativeHeader("Runtime/Camera/Camera.h")]
		public extern Camera targetCamera
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x17000006 RID: 6
		// (set) Token: 0x0600000B RID: 11
		public extern VideoAspectRatio aspectRatio
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x0600000C RID: 12
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern void Prepare();

		// Token: 0x17000007 RID: 7
		// (set) Token: 0x0600000D RID: 13
		public extern bool playOnAwake
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x0600000E RID: 14
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern void Play();

		// Token: 0x17000008 RID: 8
		// (set) Token: 0x0600000F RID: 15
		[NativeName("Loop")]
		public extern bool isLooping
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06000010 RID: 16 RVA: 0x00002098 File Offset: 0x00000298
		// (remove) Token: 0x06000011 RID: 17 RVA: 0x000020D0 File Offset: 0x000002D0
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public event VideoPlayer.EventHandler loopPointReached;

		// Token: 0x06000012 RID: 18 RVA: 0x00002108 File Offset: 0x00000308
		[RequiredByNativeCode]
		private static void InvokePrepareCompletedCallback_Internal(VideoPlayer source)
		{
			bool flag = source.prepareCompleted != null;
			if (flag)
			{
				source.prepareCompleted(source);
			}
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002130 File Offset: 0x00000330
		[RequiredByNativeCode]
		private static void InvokeFrameReadyCallback_Internal(VideoPlayer source, long frameIdx)
		{
			bool flag = source.frameReady != null;
			if (flag)
			{
				source.frameReady(source, frameIdx);
			}
		}

		// Token: 0x06000014 RID: 20 RVA: 0x0000215C File Offset: 0x0000035C
		[RequiredByNativeCode]
		private static void InvokeLoopPointReachedCallback_Internal(VideoPlayer source)
		{
			bool flag = source.loopPointReached != null;
			if (flag)
			{
				source.loopPointReached(source);
			}
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002184 File Offset: 0x00000384
		[RequiredByNativeCode]
		private static void InvokeStartedCallback_Internal(VideoPlayer source)
		{
			bool flag = source.started != null;
			if (flag)
			{
				source.started(source);
			}
		}

		// Token: 0x06000016 RID: 22 RVA: 0x000021AC File Offset: 0x000003AC
		[RequiredByNativeCode]
		private static void InvokeFrameDroppedCallback_Internal(VideoPlayer source)
		{
			bool flag = source.frameDropped != null;
			if (flag)
			{
				source.frameDropped(source);
			}
		}

		// Token: 0x06000017 RID: 23 RVA: 0x000021D4 File Offset: 0x000003D4
		[RequiredByNativeCode]
		private static void InvokeErrorReceivedCallback_Internal(VideoPlayer source, string errorStr)
		{
			bool flag = source.errorReceived != null;
			if (flag)
			{
				source.errorReceived(source, errorStr);
			}
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00002200 File Offset: 0x00000400
		[RequiredByNativeCode]
		private static void InvokeSeekCompletedCallback_Internal(VideoPlayer source)
		{
			bool flag = source.seekCompleted != null;
			if (flag)
			{
				source.seekCompleted(source);
			}
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00002228 File Offset: 0x00000428
		[RequiredByNativeCode]
		private static void InvokeClockResyncOccurredCallback_Internal(VideoPlayer source, double seconds)
		{
			bool flag = source.clockResyncOccurred != null;
			if (flag)
			{
				source.clockResyncOccurred(source, seconds);
			}
		}

		// Token: 0x04000026 RID: 38
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private VideoPlayer.EventHandler prepareCompleted;

		// Token: 0x04000028 RID: 40
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private VideoPlayer.EventHandler started;

		// Token: 0x04000029 RID: 41
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private VideoPlayer.EventHandler frameDropped;

		// Token: 0x0400002A RID: 42
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private VideoPlayer.ErrorEventHandler errorReceived;

		// Token: 0x0400002B RID: 43
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private VideoPlayer.EventHandler seekCompleted;

		// Token: 0x0400002C RID: 44
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private VideoPlayer.TimeEventHandler clockResyncOccurred;

		// Token: 0x0400002D RID: 45
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private VideoPlayer.FrameReadyEventHandler frameReady;

		// Token: 0x0200000D RID: 13
		// (Invoke) Token: 0x0600001C RID: 28
		public delegate void EventHandler(VideoPlayer source);

		// Token: 0x0200000E RID: 14
		// (Invoke) Token: 0x0600001E RID: 30
		public delegate void ErrorEventHandler(VideoPlayer source, string message);

		// Token: 0x0200000F RID: 15
		// (Invoke) Token: 0x06000020 RID: 32
		public delegate void FrameReadyEventHandler(VideoPlayer source, long frameIdx);

		// Token: 0x02000010 RID: 16
		// (Invoke) Token: 0x06000022 RID: 34
		public delegate void TimeEventHandler(VideoPlayer source, double seconds);
	}
}
