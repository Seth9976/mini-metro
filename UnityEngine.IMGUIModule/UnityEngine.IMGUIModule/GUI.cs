using System;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;
using UnityEngineInternal;

namespace UnityEngine
{
	// Token: 0x02000007 RID: 7
	[NativeHeader("Modules/IMGUI/GUISkin.bindings.h")]
	[NativeHeader("Modules/IMGUI/GUI.bindings.h")]
	public class GUI
	{
		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600003C RID: 60 RVA: 0x00003878 File Offset: 0x00001A78
		// (set) Token: 0x0600003D RID: 61 RVA: 0x0000388D File Offset: 0x00001A8D
		public static Color color
		{
			get
			{
				Color color;
				GUI.get_color_Injected(out color);
				return color;
			}
			set
			{
				GUI.set_color_Injected(ref value);
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600003E RID: 62 RVA: 0x00003898 File Offset: 0x00001A98
		// (set) Token: 0x0600003F RID: 63 RVA: 0x000038AD File Offset: 0x00001AAD
		public static Color backgroundColor
		{
			get
			{
				Color color;
				GUI.get_backgroundColor_Injected(out color);
				return color;
			}
			set
			{
				GUI.set_backgroundColor_Injected(ref value);
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000040 RID: 64 RVA: 0x000038B8 File Offset: 0x00001AB8
		// (set) Token: 0x06000041 RID: 65 RVA: 0x000038CD File Offset: 0x00001ACD
		public static Color contentColor
		{
			get
			{
				Color color;
				GUI.get_contentColor_Injected(out color);
				return color;
			}
			set
			{
				GUI.set_contentColor_Injected(ref value);
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000042 RID: 66
		// (set) Token: 0x06000043 RID: 67
		public static extern bool changed
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000044 RID: 68
		// (set) Token: 0x06000045 RID: 69
		public static extern bool enabled
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x1700001E RID: 30
		// (set) Token: 0x06000047 RID: 71 RVA: 0x00003979 File Offset: 0x00001B79
		internal static DateTime nextScrollStepTime
		{
			[CompilerGenerated]
			set
			{
				GUI.<nextScrollStepTime>k__BackingField = value;
			}
		} = DateTime.Now;

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000049 RID: 73 RVA: 0x00003994 File Offset: 0x00001B94
		// (set) Token: 0x06000048 RID: 72 RVA: 0x00003981 File Offset: 0x00001B81
		public static GUISkin skin
		{
			get
			{
				GUIUtility.CheckOnGUI();
				return GUI.s_Skin;
			}
			set
			{
				GUIUtility.CheckOnGUI();
				GUI.DoSetSkin(value);
			}
		}

		// Token: 0x0600004A RID: 74 RVA: 0x000039B4 File Offset: 0x00001BB4
		internal static void DoSetSkin(GUISkin newSkin)
		{
			bool flag = !newSkin;
			if (flag)
			{
				newSkin = GUIUtility.GetDefaultSkin();
			}
			GUI.s_Skin = newSkin;
			newSkin.MakeCurrent();
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x0600004B RID: 75 RVA: 0x000039E4 File Offset: 0x00001BE4
		// (set) Token: 0x0600004C RID: 76 RVA: 0x000039FB File Offset: 0x00001BFB
		public static Matrix4x4 matrix
		{
			get
			{
				return GUIClip.GetMatrix();
			}
			set
			{
				GUIClip.SetMatrix(value);
			}
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00003A05 File Offset: 0x00001C05
		public static void Label(Rect position, string text)
		{
			GUI.Label(position, GUIContent.Temp(text), GUI.s_Skin.label);
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00003A1F File Offset: 0x00001C1F
		public static void Label(Rect position, GUIContent content, GUIStyle style)
		{
			GUIUtility.CheckOnGUI();
			GUI.DoLabel(position, content, style);
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00003A31 File Offset: 0x00001C31
		public static void Box(Rect position, string text)
		{
			GUI.Box(position, GUIContent.Temp(text), GUI.s_Skin.box);
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00003A4C File Offset: 0x00001C4C
		public static void Box(Rect position, GUIContent content, GUIStyle style)
		{
			GUIUtility.CheckOnGUI();
			int controlID = GUIUtility.GetControlID(GUI.s_BoxHash, FocusType.Passive);
			bool flag = Event.current.type == EventType.Repaint;
			if (flag)
			{
				style.Draw(position, content, controlID, false, position.Contains(Event.current.mousePosition));
			}
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00003A9C File Offset: 0x00001C9C
		private static void DoLabel(Rect position, GUIContent content, GUIStyle style)
		{
			Event current = Event.current;
			bool flag = current.type != EventType.Repaint;
			if (!flag)
			{
				bool flag2 = position.Contains(current.mousePosition);
				style.Draw(position, content, flag2, false, false, false);
				bool flag3 = !string.IsNullOrEmpty(content.tooltip) && flag2 && GUIClip.visibleRect.Contains(current.mousePosition);
				if (flag3)
				{
					bool flag4 = !GUIStyle.IsTooltipActive(content.tooltip);
					if (flag4)
					{
						GUI.s_ToolTipRect = new Rect(current.mousePosition, Vector2.zero);
					}
					GUIStyle.SetMouseTooltip(content.tooltip, GUI.s_ToolTipRect);
				}
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000052 RID: 82 RVA: 0x00003B49 File Offset: 0x00001D49
		internal static GenericStack scrollViewStates { get; } = new GenericStack();

		// Token: 0x06000053 RID: 83 RVA: 0x00003B50 File Offset: 0x00001D50
		[RequiredByNativeCode]
		internal static void CallWindowDelegate(GUI.WindowFunction func, int id, int instanceID, GUISkin _skin, int forceRect, float width, float height, GUIStyle style)
		{
			GUILayoutUtility.SelectIDList(id, true);
			GUISkin skin = GUI.skin;
			bool flag = Event.current.type == EventType.Layout;
			if (flag)
			{
				bool flag2 = forceRect != 0;
				if (flag2)
				{
					GUILayoutOption[] array = new GUILayoutOption[]
					{
						GUILayout.Width(width),
						GUILayout.Height(height)
					};
					GUILayoutUtility.BeginWindow(id, style, array);
				}
				else
				{
					GUILayoutUtility.BeginWindow(id, style, null);
				}
			}
			else
			{
				GUILayoutUtility.BeginWindow(id, GUIStyle.none, null);
			}
			GUI.skin = _skin;
			if (func != null)
			{
				func(id);
			}
			bool flag3 = Event.current.type == EventType.Layout;
			if (flag3)
			{
				GUILayoutUtility.Layout();
			}
			GUI.skin = skin;
		}

		// Token: 0x06000054 RID: 84
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void get_color_Injected(out Color ret);

		// Token: 0x06000055 RID: 85
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void set_color_Injected(ref Color value);

		// Token: 0x06000056 RID: 86
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void get_backgroundColor_Injected(out Color ret);

		// Token: 0x06000057 RID: 87
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void set_backgroundColor_Injected(ref Color value);

		// Token: 0x06000058 RID: 88
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void get_contentColor_Injected(out Color ret);

		// Token: 0x06000059 RID: 89
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void set_contentColor_Injected(ref Color value);

		// Token: 0x0400003B RID: 59
		private static int s_HotTextField = -1;

		// Token: 0x0400003C RID: 60
		private static readonly int s_BoxHash = "Box".GetHashCode();

		// Token: 0x0400003D RID: 61
		private static readonly int s_ButonHash = "Button".GetHashCode();

		// Token: 0x0400003E RID: 62
		private static readonly int s_RepeatButtonHash = "repeatButton".GetHashCode();

		// Token: 0x0400003F RID: 63
		private static readonly int s_ToggleHash = "Toggle".GetHashCode();

		// Token: 0x04000040 RID: 64
		private static readonly int s_ButtonGridHash = "ButtonGrid".GetHashCode();

		// Token: 0x04000041 RID: 65
		private static readonly int s_SliderHash = "Slider".GetHashCode();

		// Token: 0x04000042 RID: 66
		private static readonly int s_BeginGroupHash = "BeginGroup".GetHashCode();

		// Token: 0x04000043 RID: 67
		private static readonly int s_ScrollviewHash = "scrollView".GetHashCode();

		// Token: 0x04000045 RID: 69
		private static GUISkin s_Skin;

		// Token: 0x04000046 RID: 70
		internal static Rect s_ToolTipRect;

		// Token: 0x02000008 RID: 8
		// (Invoke) Token: 0x0600005B RID: 91
		public delegate void WindowFunction(int id);
	}
}
