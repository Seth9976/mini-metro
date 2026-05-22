using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000014 RID: 20
	[AssetFileNameExtension("guiskin", new string[] { })]
	[RequiredByNativeCode]
	[ExecuteInEditMode]
	[Serializable]
	public sealed class GUISkin : ScriptableObject
	{
		// Token: 0x0600008D RID: 141 RVA: 0x000046C6 File Offset: 0x000028C6
		public GUISkin()
		{
			this.m_CustomStyles = new GUIStyle[1];
		}

		// Token: 0x0600008E RID: 142 RVA: 0x000046EE File Offset: 0x000028EE
		internal void OnEnable()
		{
			this.Apply();
		}

		// Token: 0x0600008F RID: 143 RVA: 0x000046F8 File Offset: 0x000028F8
		internal static void CleanupRoots()
		{
			GUISkin.current = null;
			GUISkin.ms_Error = null;
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000090 RID: 144 RVA: 0x00004708 File Offset: 0x00002908
		// (set) Token: 0x06000091 RID: 145 RVA: 0x00004720 File Offset: 0x00002920
		public Font font
		{
			get
			{
				return this.m_Font;
			}
			set
			{
				this.m_Font = value;
				bool flag = GUISkin.current == this;
				if (flag)
				{
					GUIStyle.SetDefaultFont(this.m_Font);
				}
				this.Apply();
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000092 RID: 146 RVA: 0x00004758 File Offset: 0x00002958
		// (set) Token: 0x06000093 RID: 147 RVA: 0x00004770 File Offset: 0x00002970
		public GUIStyle box
		{
			get
			{
				return this.m_box;
			}
			set
			{
				this.m_box = value;
				this.Apply();
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000094 RID: 148 RVA: 0x00004784 File Offset: 0x00002984
		// (set) Token: 0x06000095 RID: 149 RVA: 0x0000479C File Offset: 0x0000299C
		public GUIStyle label
		{
			get
			{
				return this.m_label;
			}
			set
			{
				this.m_label = value;
				this.Apply();
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000096 RID: 150 RVA: 0x000047B0 File Offset: 0x000029B0
		// (set) Token: 0x06000097 RID: 151 RVA: 0x000047C8 File Offset: 0x000029C8
		public GUIStyle textField
		{
			get
			{
				return this.m_textField;
			}
			set
			{
				this.m_textField = value;
				this.Apply();
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000098 RID: 152 RVA: 0x000047DC File Offset: 0x000029DC
		// (set) Token: 0x06000099 RID: 153 RVA: 0x000047F4 File Offset: 0x000029F4
		public GUIStyle textArea
		{
			get
			{
				return this.m_textArea;
			}
			set
			{
				this.m_textArea = value;
				this.Apply();
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600009A RID: 154 RVA: 0x00004808 File Offset: 0x00002A08
		// (set) Token: 0x0600009B RID: 155 RVA: 0x00004820 File Offset: 0x00002A20
		public GUIStyle button
		{
			get
			{
				return this.m_button;
			}
			set
			{
				this.m_button = value;
				this.Apply();
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x0600009C RID: 156 RVA: 0x00004834 File Offset: 0x00002A34
		// (set) Token: 0x0600009D RID: 157 RVA: 0x0000484C File Offset: 0x00002A4C
		public GUIStyle toggle
		{
			get
			{
				return this.m_toggle;
			}
			set
			{
				this.m_toggle = value;
				this.Apply();
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x0600009E RID: 158 RVA: 0x00004860 File Offset: 0x00002A60
		// (set) Token: 0x0600009F RID: 159 RVA: 0x00004878 File Offset: 0x00002A78
		public GUIStyle window
		{
			get
			{
				return this.m_window;
			}
			set
			{
				this.m_window = value;
				this.Apply();
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000A0 RID: 160 RVA: 0x0000488C File Offset: 0x00002A8C
		// (set) Token: 0x060000A1 RID: 161 RVA: 0x000048A4 File Offset: 0x00002AA4
		public GUIStyle horizontalSlider
		{
			get
			{
				return this.m_horizontalSlider;
			}
			set
			{
				this.m_horizontalSlider = value;
				this.Apply();
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000A2 RID: 162 RVA: 0x000048B8 File Offset: 0x00002AB8
		// (set) Token: 0x060000A3 RID: 163 RVA: 0x000048D0 File Offset: 0x00002AD0
		public GUIStyle horizontalSliderThumb
		{
			get
			{
				return this.m_horizontalSliderThumb;
			}
			set
			{
				this.m_horizontalSliderThumb = value;
				this.Apply();
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000A4 RID: 164 RVA: 0x000048E4 File Offset: 0x00002AE4
		// (set) Token: 0x060000A5 RID: 165 RVA: 0x000048FC File Offset: 0x00002AFC
		internal GUIStyle horizontalSliderThumbExtent
		{
			get
			{
				return this.m_horizontalSliderThumbExtent;
			}
			set
			{
				this.m_horizontalSliderThumbExtent = value;
				this.Apply();
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000A6 RID: 166 RVA: 0x00004910 File Offset: 0x00002B10
		// (set) Token: 0x060000A7 RID: 167 RVA: 0x00004928 File Offset: 0x00002B28
		internal GUIStyle sliderMixed
		{
			get
			{
				return this.m_SliderMixed;
			}
			set
			{
				this.m_SliderMixed = value;
				this.Apply();
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060000A8 RID: 168 RVA: 0x0000493C File Offset: 0x00002B3C
		// (set) Token: 0x060000A9 RID: 169 RVA: 0x00004954 File Offset: 0x00002B54
		public GUIStyle verticalSlider
		{
			get
			{
				return this.m_verticalSlider;
			}
			set
			{
				this.m_verticalSlider = value;
				this.Apply();
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060000AA RID: 170 RVA: 0x00004968 File Offset: 0x00002B68
		// (set) Token: 0x060000AB RID: 171 RVA: 0x00004980 File Offset: 0x00002B80
		public GUIStyle verticalSliderThumb
		{
			get
			{
				return this.m_verticalSliderThumb;
			}
			set
			{
				this.m_verticalSliderThumb = value;
				this.Apply();
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060000AC RID: 172 RVA: 0x00004994 File Offset: 0x00002B94
		// (set) Token: 0x060000AD RID: 173 RVA: 0x000049AC File Offset: 0x00002BAC
		internal GUIStyle verticalSliderThumbExtent
		{
			get
			{
				return this.m_verticalSliderThumbExtent;
			}
			set
			{
				this.m_verticalSliderThumbExtent = value;
				this.Apply();
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060000AE RID: 174 RVA: 0x000049C0 File Offset: 0x00002BC0
		// (set) Token: 0x060000AF RID: 175 RVA: 0x000049D8 File Offset: 0x00002BD8
		public GUIStyle horizontalScrollbar
		{
			get
			{
				return this.m_horizontalScrollbar;
			}
			set
			{
				this.m_horizontalScrollbar = value;
				this.Apply();
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060000B0 RID: 176 RVA: 0x000049EC File Offset: 0x00002BEC
		// (set) Token: 0x060000B1 RID: 177 RVA: 0x00004A04 File Offset: 0x00002C04
		public GUIStyle horizontalScrollbarThumb
		{
			get
			{
				return this.m_horizontalScrollbarThumb;
			}
			set
			{
				this.m_horizontalScrollbarThumb = value;
				this.Apply();
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000B2 RID: 178 RVA: 0x00004A18 File Offset: 0x00002C18
		// (set) Token: 0x060000B3 RID: 179 RVA: 0x00004A30 File Offset: 0x00002C30
		public GUIStyle horizontalScrollbarLeftButton
		{
			get
			{
				return this.m_horizontalScrollbarLeftButton;
			}
			set
			{
				this.m_horizontalScrollbarLeftButton = value;
				this.Apply();
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000B4 RID: 180 RVA: 0x00004A44 File Offset: 0x00002C44
		// (set) Token: 0x060000B5 RID: 181 RVA: 0x00004A5C File Offset: 0x00002C5C
		public GUIStyle horizontalScrollbarRightButton
		{
			get
			{
				return this.m_horizontalScrollbarRightButton;
			}
			set
			{
				this.m_horizontalScrollbarRightButton = value;
				this.Apply();
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060000B6 RID: 182 RVA: 0x00004A70 File Offset: 0x00002C70
		// (set) Token: 0x060000B7 RID: 183 RVA: 0x00004A88 File Offset: 0x00002C88
		public GUIStyle verticalScrollbar
		{
			get
			{
				return this.m_verticalScrollbar;
			}
			set
			{
				this.m_verticalScrollbar = value;
				this.Apply();
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060000B8 RID: 184 RVA: 0x00004A9C File Offset: 0x00002C9C
		// (set) Token: 0x060000B9 RID: 185 RVA: 0x00004AB4 File Offset: 0x00002CB4
		public GUIStyle verticalScrollbarThumb
		{
			get
			{
				return this.m_verticalScrollbarThumb;
			}
			set
			{
				this.m_verticalScrollbarThumb = value;
				this.Apply();
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060000BA RID: 186 RVA: 0x00004AC8 File Offset: 0x00002CC8
		// (set) Token: 0x060000BB RID: 187 RVA: 0x00004AE0 File Offset: 0x00002CE0
		public GUIStyle verticalScrollbarUpButton
		{
			get
			{
				return this.m_verticalScrollbarUpButton;
			}
			set
			{
				this.m_verticalScrollbarUpButton = value;
				this.Apply();
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060000BC RID: 188 RVA: 0x00004AF4 File Offset: 0x00002CF4
		// (set) Token: 0x060000BD RID: 189 RVA: 0x00004B0C File Offset: 0x00002D0C
		public GUIStyle verticalScrollbarDownButton
		{
			get
			{
				return this.m_verticalScrollbarDownButton;
			}
			set
			{
				this.m_verticalScrollbarDownButton = value;
				this.Apply();
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060000BE RID: 190 RVA: 0x00004B20 File Offset: 0x00002D20
		// (set) Token: 0x060000BF RID: 191 RVA: 0x00004B38 File Offset: 0x00002D38
		public GUIStyle scrollView
		{
			get
			{
				return this.m_ScrollView;
			}
			set
			{
				this.m_ScrollView = value;
				this.Apply();
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060000C0 RID: 192 RVA: 0x00004B4C File Offset: 0x00002D4C
		// (set) Token: 0x060000C1 RID: 193 RVA: 0x00004B64 File Offset: 0x00002D64
		public GUIStyle[] customStyles
		{
			get
			{
				return this.m_CustomStyles;
			}
			set
			{
				this.m_CustomStyles = value;
				this.Apply();
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060000C2 RID: 194 RVA: 0x00004B78 File Offset: 0x00002D78
		public GUISettings settings
		{
			get
			{
				return this.m_Settings;
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060000C3 RID: 195 RVA: 0x00004B90 File Offset: 0x00002D90
		internal static GUIStyle error
		{
			get
			{
				bool flag = GUISkin.ms_Error == null;
				if (flag)
				{
					GUISkin.ms_Error = new GUIStyle();
					GUISkin.ms_Error.name = "StyleNotFoundError";
				}
				return GUISkin.ms_Error;
			}
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x00004BD0 File Offset: 0x00002DD0
		internal void Apply()
		{
			bool flag = this.m_CustomStyles == null;
			if (flag)
			{
				Debug.Log("custom styles is null");
			}
			this.BuildStyleCache();
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x00004C00 File Offset: 0x00002E00
		private void BuildStyleCache()
		{
			bool flag = this.m_box == null;
			if (flag)
			{
				this.m_box = new GUIStyle();
			}
			bool flag2 = this.m_button == null;
			if (flag2)
			{
				this.m_button = new GUIStyle();
			}
			bool flag3 = this.m_toggle == null;
			if (flag3)
			{
				this.m_toggle = new GUIStyle();
			}
			bool flag4 = this.m_label == null;
			if (flag4)
			{
				this.m_label = new GUIStyle();
			}
			bool flag5 = this.m_window == null;
			if (flag5)
			{
				this.m_window = new GUIStyle();
			}
			bool flag6 = this.m_textField == null;
			if (flag6)
			{
				this.m_textField = new GUIStyle();
			}
			bool flag7 = this.m_textArea == null;
			if (flag7)
			{
				this.m_textArea = new GUIStyle();
			}
			bool flag8 = this.m_horizontalSlider == null;
			if (flag8)
			{
				this.m_horizontalSlider = new GUIStyle();
			}
			bool flag9 = this.m_horizontalSliderThumb == null;
			if (flag9)
			{
				this.m_horizontalSliderThumb = new GUIStyle();
			}
			bool flag10 = this.m_verticalSlider == null;
			if (flag10)
			{
				this.m_verticalSlider = new GUIStyle();
			}
			bool flag11 = this.m_verticalSliderThumb == null;
			if (flag11)
			{
				this.m_verticalSliderThumb = new GUIStyle();
			}
			bool flag12 = this.m_horizontalScrollbar == null;
			if (flag12)
			{
				this.m_horizontalScrollbar = new GUIStyle();
			}
			bool flag13 = this.m_horizontalScrollbarThumb == null;
			if (flag13)
			{
				this.m_horizontalScrollbarThumb = new GUIStyle();
			}
			bool flag14 = this.m_horizontalScrollbarLeftButton == null;
			if (flag14)
			{
				this.m_horizontalScrollbarLeftButton = new GUIStyle();
			}
			bool flag15 = this.m_horizontalScrollbarRightButton == null;
			if (flag15)
			{
				this.m_horizontalScrollbarRightButton = new GUIStyle();
			}
			bool flag16 = this.m_verticalScrollbar == null;
			if (flag16)
			{
				this.m_verticalScrollbar = new GUIStyle();
			}
			bool flag17 = this.m_verticalScrollbarThumb == null;
			if (flag17)
			{
				this.m_verticalScrollbarThumb = new GUIStyle();
			}
			bool flag18 = this.m_verticalScrollbarUpButton == null;
			if (flag18)
			{
				this.m_verticalScrollbarUpButton = new GUIStyle();
			}
			bool flag19 = this.m_verticalScrollbarDownButton == null;
			if (flag19)
			{
				this.m_verticalScrollbarDownButton = new GUIStyle();
			}
			bool flag20 = this.m_ScrollView == null;
			if (flag20)
			{
				this.m_ScrollView = new GUIStyle();
			}
			this.m_Styles = new Dictionary<string, GUIStyle>(StringComparer.OrdinalIgnoreCase);
			this.m_Styles["box"] = this.m_box;
			this.m_box.name = "box";
			this.m_Styles["button"] = this.m_button;
			this.m_button.name = "button";
			this.m_Styles["toggle"] = this.m_toggle;
			this.m_toggle.name = "toggle";
			this.m_Styles["label"] = this.m_label;
			this.m_label.name = "label";
			this.m_Styles["window"] = this.m_window;
			this.m_window.name = "window";
			this.m_Styles["textfield"] = this.m_textField;
			this.m_textField.name = "textfield";
			this.m_Styles["textarea"] = this.m_textArea;
			this.m_textArea.name = "textarea";
			this.m_Styles["horizontalslider"] = this.m_horizontalSlider;
			this.m_horizontalSlider.name = "horizontalslider";
			this.m_Styles["horizontalsliderthumb"] = this.m_horizontalSliderThumb;
			this.m_horizontalSliderThumb.name = "horizontalsliderthumb";
			this.m_Styles["verticalslider"] = this.m_verticalSlider;
			this.m_verticalSlider.name = "verticalslider";
			this.m_Styles["verticalsliderthumb"] = this.m_verticalSliderThumb;
			this.m_verticalSliderThumb.name = "verticalsliderthumb";
			this.m_Styles["horizontalscrollbar"] = this.m_horizontalScrollbar;
			this.m_horizontalScrollbar.name = "horizontalscrollbar";
			this.m_Styles["horizontalscrollbarthumb"] = this.m_horizontalScrollbarThumb;
			this.m_horizontalScrollbarThumb.name = "horizontalscrollbarthumb";
			this.m_Styles["horizontalscrollbarleftbutton"] = this.m_horizontalScrollbarLeftButton;
			this.m_horizontalScrollbarLeftButton.name = "horizontalscrollbarleftbutton";
			this.m_Styles["horizontalscrollbarrightbutton"] = this.m_horizontalScrollbarRightButton;
			this.m_horizontalScrollbarRightButton.name = "horizontalscrollbarrightbutton";
			this.m_Styles["verticalscrollbar"] = this.m_verticalScrollbar;
			this.m_verticalScrollbar.name = "verticalscrollbar";
			this.m_Styles["verticalscrollbarthumb"] = this.m_verticalScrollbarThumb;
			this.m_verticalScrollbarThumb.name = "verticalscrollbarthumb";
			this.m_Styles["verticalscrollbarupbutton"] = this.m_verticalScrollbarUpButton;
			this.m_verticalScrollbarUpButton.name = "verticalscrollbarupbutton";
			this.m_Styles["verticalscrollbardownbutton"] = this.m_verticalScrollbarDownButton;
			this.m_verticalScrollbarDownButton.name = "verticalscrollbardownbutton";
			this.m_Styles["scrollview"] = this.m_ScrollView;
			this.m_ScrollView.name = "scrollview";
			bool flag21 = this.m_CustomStyles != null;
			if (flag21)
			{
				for (int i = 0; i < this.m_CustomStyles.Length; i++)
				{
					bool flag22 = this.m_CustomStyles[i] == null;
					if (!flag22)
					{
						this.m_Styles[this.m_CustomStyles[i].name] = this.m_CustomStyles[i];
					}
				}
			}
			bool flag23 = !this.m_Styles.TryGetValue("HorizontalSliderThumbExtent", out this.m_horizontalSliderThumbExtent);
			if (flag23)
			{
				this.m_horizontalSliderThumbExtent = new GUIStyle();
				this.m_horizontalSliderThumbExtent.name = "horizontalsliderthumbextent";
				this.m_Styles["HorizontalSliderThumbExtent"] = this.m_horizontalSliderThumbExtent;
			}
			bool flag24 = !this.m_Styles.TryGetValue("SliderMixed", out this.m_SliderMixed);
			if (flag24)
			{
				this.m_SliderMixed = new GUIStyle();
				this.m_SliderMixed.name = "SliderMixed";
				this.m_Styles["SliderMixed"] = this.m_SliderMixed;
			}
			bool flag25 = !this.m_Styles.TryGetValue("VerticalSliderThumbExtent", out this.m_verticalSliderThumbExtent);
			if (flag25)
			{
				this.m_verticalSliderThumbExtent = new GUIStyle();
				this.m_Styles["VerticalSliderThumbExtent"] = this.m_verticalSliderThumbExtent;
				this.m_verticalSliderThumbExtent.name = "verticalsliderthumbextent";
			}
			GUISkin.error.stretchHeight = true;
			GUISkin.error.normal.textColor = Color.red;
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x000052C4 File Offset: 0x000034C4
		public GUIStyle GetStyle(string styleName)
		{
			GUIStyle guistyle = this.FindStyle(styleName);
			bool flag = guistyle != null;
			GUIStyle guistyle2;
			if (flag)
			{
				guistyle2 = guistyle;
			}
			else
			{
				Debug.LogWarning(string.Concat(new string[]
				{
					"Unable to find style '",
					styleName,
					"' in skin '",
					base.name,
					"' ",
					(Event.current != null) ? Event.current.type.ToString() : "<called outside OnGUI>"
				}));
				guistyle2 = GUISkin.error;
			}
			return guistyle2;
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x00005350 File Offset: 0x00003550
		public GUIStyle FindStyle(string styleName)
		{
			bool flag = this.m_Styles == null;
			if (flag)
			{
				this.BuildStyleCache();
			}
			GUIStyle guistyle;
			bool flag2 = this.m_Styles.TryGetValue(styleName, out guistyle);
			GUIStyle guistyle2;
			if (flag2)
			{
				guistyle2 = guistyle;
			}
			else
			{
				guistyle2 = null;
			}
			return guistyle2;
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x00005390 File Offset: 0x00003590
		internal void MakeCurrent()
		{
			GUISkin.current = this;
			GUIStyle.SetDefaultFont(this.font);
			bool flag = GUISkin.m_SkinChanged != null;
			if (flag)
			{
				GUISkin.m_SkinChanged();
			}
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x000053C8 File Offset: 0x000035C8
		public IEnumerator GetEnumerator()
		{
			bool flag = this.m_Styles == null;
			if (flag)
			{
				this.BuildStyleCache();
			}
			return this.m_Styles.Values.GetEnumerator();
		}

		// Token: 0x04000077 RID: 119
		[SerializeField]
		private Font m_Font;

		// Token: 0x04000078 RID: 120
		[SerializeField]
		private GUIStyle m_box;

		// Token: 0x04000079 RID: 121
		[SerializeField]
		private GUIStyle m_button;

		// Token: 0x0400007A RID: 122
		[SerializeField]
		private GUIStyle m_toggle;

		// Token: 0x0400007B RID: 123
		[SerializeField]
		private GUIStyle m_label;

		// Token: 0x0400007C RID: 124
		[SerializeField]
		private GUIStyle m_textField;

		// Token: 0x0400007D RID: 125
		[SerializeField]
		private GUIStyle m_textArea;

		// Token: 0x0400007E RID: 126
		[SerializeField]
		private GUIStyle m_window;

		// Token: 0x0400007F RID: 127
		[SerializeField]
		private GUIStyle m_horizontalSlider;

		// Token: 0x04000080 RID: 128
		[SerializeField]
		private GUIStyle m_horizontalSliderThumb;

		// Token: 0x04000081 RID: 129
		[NonSerialized]
		private GUIStyle m_horizontalSliderThumbExtent;

		// Token: 0x04000082 RID: 130
		[SerializeField]
		private GUIStyle m_verticalSlider;

		// Token: 0x04000083 RID: 131
		[SerializeField]
		private GUIStyle m_verticalSliderThumb;

		// Token: 0x04000084 RID: 132
		[NonSerialized]
		private GUIStyle m_verticalSliderThumbExtent;

		// Token: 0x04000085 RID: 133
		[NonSerialized]
		private GUIStyle m_SliderMixed;

		// Token: 0x04000086 RID: 134
		[SerializeField]
		private GUIStyle m_horizontalScrollbar;

		// Token: 0x04000087 RID: 135
		[SerializeField]
		private GUIStyle m_horizontalScrollbarThumb;

		// Token: 0x04000088 RID: 136
		[SerializeField]
		private GUIStyle m_horizontalScrollbarLeftButton;

		// Token: 0x04000089 RID: 137
		[SerializeField]
		private GUIStyle m_horizontalScrollbarRightButton;

		// Token: 0x0400008A RID: 138
		[SerializeField]
		private GUIStyle m_verticalScrollbar;

		// Token: 0x0400008B RID: 139
		[SerializeField]
		private GUIStyle m_verticalScrollbarThumb;

		// Token: 0x0400008C RID: 140
		[SerializeField]
		private GUIStyle m_verticalScrollbarUpButton;

		// Token: 0x0400008D RID: 141
		[SerializeField]
		private GUIStyle m_verticalScrollbarDownButton;

		// Token: 0x0400008E RID: 142
		[SerializeField]
		private GUIStyle m_ScrollView;

		// Token: 0x0400008F RID: 143
		[SerializeField]
		internal GUIStyle[] m_CustomStyles;

		// Token: 0x04000090 RID: 144
		[SerializeField]
		private GUISettings m_Settings = new GUISettings();

		// Token: 0x04000091 RID: 145
		internal static GUIStyle ms_Error;

		// Token: 0x04000092 RID: 146
		private Dictionary<string, GUIStyle> m_Styles = null;

		// Token: 0x04000093 RID: 147
		internal static GUISkin.SkinChangedDelegate m_SkinChanged;

		// Token: 0x04000094 RID: 148
		internal static GUISkin current;

		// Token: 0x02000015 RID: 21
		// (Invoke) Token: 0x060000CB RID: 203
		internal delegate void SkinChangedDelegate();
	}
}
