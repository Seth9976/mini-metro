using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000079 RID: 121
	[UsedByNativeCode]
	[NativeHeader("Runtime/Misc/GameObjectUtility.h")]
	[NativeHeader("Runtime/Graphics/RenderTexture.h")]
	[NativeHeader("Runtime/GfxDevice/GfxDeviceTypes.h")]
	[NativeHeader("Runtime/Camera/RenderManager.h")]
	[NativeHeader("Runtime/Camera/Camera.h")]
	[NativeHeader("Runtime/Graphics/CommandBuffer/RenderingCommandBuffer.h")]
	[NativeHeader("Runtime/Shaders/Shader.h")]
	[RequireComponent(typeof(Transform))]
	public sealed class Camera : Behaviour
	{
		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000118 RID: 280
		// (set) Token: 0x06000119 RID: 281
		[NativeProperty("Near")]
		public extern float nearClipPlane
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x0600011A RID: 282
		// (set) Token: 0x0600011B RID: 283
		[NativeProperty("Far")]
		public extern float farClipPlane
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x17000033 RID: 51
		// (set) Token: 0x0600011C RID: 284
		public extern float orthographicSize
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x17000034 RID: 52
		// (set) Token: 0x0600011D RID: 285
		public extern bool orthographic
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x0600011E RID: 286
		// (set) Token: 0x0600011F RID: 287
		public extern float depth
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000120 RID: 288
		public extern float aspect
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000121 RID: 289
		// (set) Token: 0x06000122 RID: 290
		public extern int cullingMask
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000123 RID: 291
		public extern int eventMask
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x17000039 RID: 57
		// (set) Token: 0x06000124 RID: 292
		public extern bool useOcclusionCulling
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000125 RID: 293 RVA: 0x00003A1C File Offset: 0x00001C1C
		// (set) Token: 0x06000126 RID: 294 RVA: 0x00003A32 File Offset: 0x00001C32
		public Color backgroundColor
		{
			get
			{
				Color color;
				this.get_backgroundColor_Injected(out color);
				return color;
			}
			set
			{
				this.set_backgroundColor_Injected(ref value);
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000127 RID: 295
		// (set) Token: 0x06000128 RID: 296
		public extern CameraClearFlags clearFlags
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x1700003C RID: 60
		// (set) Token: 0x06000129 RID: 297 RVA: 0x00003A3C File Offset: 0x00001C3C
		[NativeProperty("NormalizedViewportRect")]
		public Rect rect
		{
			set
			{
				this.set_rect_Injected(ref value);
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x0600012A RID: 298 RVA: 0x00003A48 File Offset: 0x00001C48
		[NativeProperty("ScreenViewportRect")]
		public Rect pixelRect
		{
			get
			{
				Rect rect;
				this.get_pixelRect_Injected(out rect);
				return rect;
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x0600012B RID: 299
		public extern int pixelWidth
		{
			[FreeFunction("CameraScripting::GetPixelWidth", HasExplicitThis = true)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x0600012C RID: 300
		public extern int pixelHeight
		{
			[FreeFunction("CameraScripting::GetPixelHeight", HasExplicitThis = true)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x0600012D RID: 301
		// (set) Token: 0x0600012E RID: 302
		public extern RenderTexture targetTexture
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x0600012F RID: 303
		public extern int targetDisplay
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x06000130 RID: 304 RVA: 0x00003A60 File Offset: 0x00001C60
		public Vector3 WorldToScreenPoint(Vector3 position, Camera.MonoOrStereoscopicEye eye)
		{
			Vector3 vector;
			this.WorldToScreenPoint_Injected(ref position, eye, out vector);
			return vector;
		}

		// Token: 0x06000131 RID: 305 RVA: 0x00003A7C File Offset: 0x00001C7C
		public Vector3 WorldToScreenPoint(Vector3 position)
		{
			return this.WorldToScreenPoint(position, Camera.MonoOrStereoscopicEye.Mono);
		}

		// Token: 0x06000132 RID: 306 RVA: 0x00003A98 File Offset: 0x00001C98
		public Vector3 ScreenToViewportPoint(Vector3 position)
		{
			Vector3 vector;
			this.ScreenToViewportPoint_Injected(ref position, out vector);
			return vector;
		}

		// Token: 0x06000133 RID: 307 RVA: 0x00003AB0 File Offset: 0x00001CB0
		private Ray ScreenPointToRay(Vector2 pos, Camera.MonoOrStereoscopicEye eye)
		{
			Ray ray;
			this.ScreenPointToRay_Injected(ref pos, eye, out ray);
			return ray;
		}

		// Token: 0x06000134 RID: 308 RVA: 0x00003ACC File Offset: 0x00001CCC
		public Ray ScreenPointToRay(Vector3 pos, Camera.MonoOrStereoscopicEye eye)
		{
			return this.ScreenPointToRay(pos, eye);
		}

		// Token: 0x06000135 RID: 309 RVA: 0x00003AEC File Offset: 0x00001CEC
		public Ray ScreenPointToRay(Vector3 pos)
		{
			return this.ScreenPointToRay(pos, Camera.MonoOrStereoscopicEye.Mono);
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000136 RID: 310
		public static extern Camera main
		{
			[FreeFunction("FindMainCamera")]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000137 RID: 311
		public static extern Camera current
		{
			[FreeFunction("GetCurrentCameraPPtr")]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x06000138 RID: 312
		[FreeFunction("CameraScripting::GetAllCamerasCount")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern int GetAllCamerasCount();

		// Token: 0x06000139 RID: 313
		[FreeFunction("CameraScripting::GetAllCameras")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern int GetAllCamerasImpl([NotNull("ArgumentNullException")] [Out] Camera[] cam);

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x0600013A RID: 314 RVA: 0x00003B08 File Offset: 0x00001D08
		public static int allCamerasCount
		{
			get
			{
				return Camera.GetAllCamerasCount();
			}
		}

		// Token: 0x0600013B RID: 315 RVA: 0x00003B20 File Offset: 0x00001D20
		public static int GetAllCameras(Camera[] cameras)
		{
			bool flag = cameras == null;
			if (flag)
			{
				throw new NullReferenceException();
			}
			bool flag2 = cameras.Length < Camera.allCamerasCount;
			if (flag2)
			{
				throw new ArgumentException("Passed in array to fill with cameras is to small to hold the number of cameras. Use Camera.allCamerasCount to get the needed size.");
			}
			return Camera.GetAllCamerasImpl(cameras);
		}

		// Token: 0x0600013C RID: 316
		[FreeFunction("CameraScripting::Render", HasExplicitThis = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern void Render();

		// Token: 0x0600013D RID: 317
		[FreeFunction("CameraScripting::SetupCurrent")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void SetupCurrent(Camera cur);

		// Token: 0x0600013E RID: 318 RVA: 0x00003B60 File Offset: 0x00001D60
		[RequiredByNativeCode]
		private static void FireOnPreCull(Camera cam)
		{
			bool flag = Camera.onPreCull != null;
			if (flag)
			{
				Camera.onPreCull(cam);
			}
		}

		// Token: 0x0600013F RID: 319 RVA: 0x00003B88 File Offset: 0x00001D88
		[RequiredByNativeCode]
		private static void FireOnPreRender(Camera cam)
		{
			bool flag = Camera.onPreRender != null;
			if (flag)
			{
				Camera.onPreRender(cam);
			}
		}

		// Token: 0x06000140 RID: 320 RVA: 0x00003BB0 File Offset: 0x00001DB0
		[RequiredByNativeCode]
		private static void FireOnPostRender(Camera cam)
		{
			bool flag = Camera.onPostRender != null;
			if (flag)
			{
				Camera.onPostRender(cam);
			}
		}

		// Token: 0x06000141 RID: 321
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void get_backgroundColor_Injected(out Color ret);

		// Token: 0x06000142 RID: 322
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void set_backgroundColor_Injected(ref Color value);

		// Token: 0x06000143 RID: 323
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void set_rect_Injected(ref Rect value);

		// Token: 0x06000144 RID: 324
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void get_pixelRect_Injected(out Rect ret);

		// Token: 0x06000145 RID: 325
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void WorldToScreenPoint_Injected(ref Vector3 position, Camera.MonoOrStereoscopicEye eye, out Vector3 ret);

		// Token: 0x06000146 RID: 326
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void ScreenToViewportPoint_Injected(ref Vector3 position, out Vector3 ret);

		// Token: 0x06000147 RID: 327
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void ScreenPointToRay_Injected(ref Vector2 pos, Camera.MonoOrStereoscopicEye eye, out Ray ret);

		// Token: 0x04000166 RID: 358
		public const float kMinAperture = 0.7f;

		// Token: 0x04000167 RID: 359
		public const float kMaxAperture = 32f;

		// Token: 0x04000168 RID: 360
		public const int kMinBladeCount = 3;

		// Token: 0x04000169 RID: 361
		public const int kMaxBladeCount = 11;

		// Token: 0x0400016A RID: 362
		public static Camera.CameraCallback onPreCull;

		// Token: 0x0400016B RID: 363
		public static Camera.CameraCallback onPreRender;

		// Token: 0x0400016C RID: 364
		public static Camera.CameraCallback onPostRender;

		// Token: 0x0200007A RID: 122
		public enum MonoOrStereoscopicEye
		{
			// Token: 0x0400016E RID: 366
			Left,
			// Token: 0x0400016F RID: 367
			Right,
			// Token: 0x04000170 RID: 368
			Mono
		}

		// Token: 0x0200007B RID: 123
		// (Invoke) Token: 0x06000149 RID: 329
		public delegate void CameraCallback(Camera cam);
	}
}
