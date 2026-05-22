using System;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Internal;

namespace UnityEngine
{
	// Token: 0x0200014D RID: 333
	[NativeHeader("Runtime/Input/KeyboardOnScreen.h")]
	[NativeHeader("Runtime/Export/TouchScreenKeyboard/TouchScreenKeyboard.bindings.h")]
	[NativeConditional("ENABLE_ONSCREEN_KEYBOARD")]
	public class TouchScreenKeyboard
	{
		// Token: 0x060006EF RID: 1775
		[FreeFunction("TouchScreenKeyboard_Destroy", IsThreadSafe = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void Internal_Destroy(IntPtr ptr);

		// Token: 0x060006F0 RID: 1776 RVA: 0x00010D94 File Offset: 0x0000EF94
		private void Destroy()
		{
			bool flag = this.m_Ptr != IntPtr.Zero;
			if (flag)
			{
				TouchScreenKeyboard.Internal_Destroy(this.m_Ptr);
				this.m_Ptr = IntPtr.Zero;
			}
			GC.SuppressFinalize(this);
		}

		// Token: 0x060006F1 RID: 1777 RVA: 0x00010DD8 File Offset: 0x0000EFD8
		~TouchScreenKeyboard()
		{
			this.Destroy();
		}

		// Token: 0x060006F2 RID: 1778 RVA: 0x00010E08 File Offset: 0x0000F008
		public TouchScreenKeyboard(string text, TouchScreenKeyboardType keyboardType, bool autocorrection, bool multiline, bool secure, bool alert, string textPlaceholder, int characterLimit)
		{
			TouchScreenKeyboard_InternalConstructorHelperArguments touchScreenKeyboard_InternalConstructorHelperArguments = default(TouchScreenKeyboard_InternalConstructorHelperArguments);
			touchScreenKeyboard_InternalConstructorHelperArguments.keyboardType = Convert.ToUInt32(keyboardType);
			touchScreenKeyboard_InternalConstructorHelperArguments.autocorrection = Convert.ToUInt32(autocorrection);
			touchScreenKeyboard_InternalConstructorHelperArguments.multiline = Convert.ToUInt32(multiline);
			touchScreenKeyboard_InternalConstructorHelperArguments.secure = Convert.ToUInt32(secure);
			touchScreenKeyboard_InternalConstructorHelperArguments.alert = Convert.ToUInt32(alert);
			touchScreenKeyboard_InternalConstructorHelperArguments.characterLimit = characterLimit;
			this.m_Ptr = TouchScreenKeyboard.TouchScreenKeyboard_InternalConstructorHelper(ref touchScreenKeyboard_InternalConstructorHelperArguments, text, textPlaceholder);
		}

		// Token: 0x060006F3 RID: 1779
		[FreeFunction("TouchScreenKeyboard_InternalConstructorHelper")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern IntPtr TouchScreenKeyboard_InternalConstructorHelper(ref TouchScreenKeyboard_InternalConstructorHelperArguments arguments, string text, string textPlaceholder);

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x060006F4 RID: 1780 RVA: 0x00010E88 File Offset: 0x0000F088
		public static bool isSupported
		{
			get
			{
				RuntimePlatform platform = Application.platform;
				RuntimePlatform runtimePlatform = platform;
				RuntimePlatform runtimePlatform2 = runtimePlatform;
				if (runtimePlatform2 <= RuntimePlatform.MetroPlayerARM)
				{
					if (runtimePlatform2 != RuntimePlatform.IPhonePlayer && runtimePlatform2 != RuntimePlatform.Android && runtimePlatform2 - RuntimePlatform.WebGLPlayer > 3)
					{
						goto IL_0063;
					}
				}
				else if (runtimePlatform2 != RuntimePlatform.PS4)
				{
					switch (runtimePlatform2)
					{
					case RuntimePlatform.tvOS:
					case RuntimePlatform.Switch:
					case RuntimePlatform.Stadia:
					case RuntimePlatform.GameCoreXboxSeries:
					case RuntimePlatform.GameCoreXboxOne:
					case RuntimePlatform.PS5:
						break;
					case RuntimePlatform.Lumin:
					case RuntimePlatform.CloudRendering:
						goto IL_0063;
					default:
						if (runtimePlatform2 != RuntimePlatform.VisionOS)
						{
							goto IL_0063;
						}
						break;
					}
				}
				return true;
				IL_0063:
				return false;
			}
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x060006F5 RID: 1781 RVA: 0x00010EFD File Offset: 0x0000F0FD
		internal static bool disableInPlaceEditing { get; }

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x060006F6 RID: 1782 RVA: 0x00010F04 File Offset: 0x0000F104
		public static bool isInPlaceEditingAllowed
		{
			get
			{
				bool disableInPlaceEditing = TouchScreenKeyboard.disableInPlaceEditing;
				return disableInPlaceEditing && false;
			}
		}

		// Token: 0x060006F7 RID: 1783 RVA: 0x00010F24 File Offset: 0x0000F124
		public static TouchScreenKeyboard Open(string text, [DefaultValue("TouchScreenKeyboardType.Default")] TouchScreenKeyboardType keyboardType, [DefaultValue("true")] bool autocorrection, [DefaultValue("false")] bool multiline, [DefaultValue("false")] bool secure, [DefaultValue("false")] bool alert, [DefaultValue("\"\"")] string textPlaceholder, [DefaultValue("0")] int characterLimit)
		{
			return new TouchScreenKeyboard(text, keyboardType, autocorrection, multiline, secure, alert, textPlaceholder, characterLimit);
		}

		// Token: 0x060006F8 RID: 1784 RVA: 0x00010F48 File Offset: 0x0000F148
		[ExcludeFromDocs]
		public static TouchScreenKeyboard Open(string text, TouchScreenKeyboardType keyboardType, bool autocorrection, bool multiline, bool secure)
		{
			int num = 0;
			string text2 = "";
			bool flag = false;
			return TouchScreenKeyboard.Open(text, keyboardType, autocorrection, multiline, secure, flag, text2, num);
		}

		// Token: 0x060006F9 RID: 1785 RVA: 0x00010F74 File Offset: 0x0000F174
		[ExcludeFromDocs]
		public static TouchScreenKeyboard Open(string text, TouchScreenKeyboardType keyboardType)
		{
			int num = 0;
			string text2 = "";
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			bool flag4 = true;
			return TouchScreenKeyboard.Open(text, keyboardType, flag4, flag3, flag2, flag, text2, num);
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x060006FA RID: 1786
		// (set) Token: 0x060006FB RID: 1787
		public extern string text
		{
			[NativeName("GetText")]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[NativeName("SetText")]
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x17000150 RID: 336
		// (set) Token: 0x060006FC RID: 1788
		public static extern bool hideInput
		{
			[NativeName("SetInputHidden")]
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x060006FD RID: 1789
		// (set) Token: 0x060006FE RID: 1790
		public extern bool active
		{
			[NativeName("IsActive")]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[NativeName("SetActive")]
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x060006FF RID: 1791
		public extern TouchScreenKeyboard.Status status
		{
			[NativeName("GetKeyboardStatus")]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x17000153 RID: 339
		// (set) Token: 0x06000700 RID: 1792
		public extern int characterLimit
		{
			[NativeName("SetCharacterLimit")]
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x06000701 RID: 1793
		public extern bool canGetSelection
		{
			[NativeName("CanGetSelection")]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x06000702 RID: 1794
		public extern bool canSetSelection
		{
			[NativeName("CanSetSelection")]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x06000703 RID: 1795 RVA: 0x00010FAC File Offset: 0x0000F1AC
		// (set) Token: 0x06000704 RID: 1796 RVA: 0x00010FD4 File Offset: 0x0000F1D4
		public RangeInt selection
		{
			get
			{
				RangeInt rangeInt;
				TouchScreenKeyboard.GetSelection(out rangeInt.start, out rangeInt.length);
				return rangeInt;
			}
			set
			{
				bool flag = value.start < 0 || value.length < 0 || value.start + value.length > this.text.Length;
				if (flag)
				{
					throw new ArgumentOutOfRangeException("selection", "Selection is out of range.");
				}
				TouchScreenKeyboard.SetSelection(value.start, value.length);
			}
		}

		// Token: 0x06000705 RID: 1797
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void GetSelection(out int start, out int length);

		// Token: 0x06000706 RID: 1798
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void SetSelection(int start, int length);

		// Token: 0x0400050C RID: 1292
		[NonSerialized]
		internal IntPtr m_Ptr;

		// Token: 0x0200014E RID: 334
		public enum Status
		{
			// Token: 0x0400050F RID: 1295
			Visible,
			// Token: 0x04000510 RID: 1296
			Done,
			// Token: 0x04000511 RID: 1297
			Canceled,
			// Token: 0x04000512 RID: 1298
			LostFocus
		}
	}
}
