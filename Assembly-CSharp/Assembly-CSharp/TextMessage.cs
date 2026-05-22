using System;
using UI;
using UnityEngine;

// Token: 0x02000337 RID: 823
public class TextMessage : FContainer
{
	// Token: 0x060022B2 RID: 8882 RVA: 0x000DD308 File Offset: 0x000DB508
	public TextMessage(LocalizedString message, Theme theme, int layer)
	{
		bool flag = ((theme == null) ? Profile.Instance.IsNightModeOn : theme.IsDark);
		this.label = new Label(theme, message, FontDatabase.UseBigFonts ? TextMessage.MessageFontBig : TextMessage.MessageFont, global::UI.Constants.WHITE, TextJustification.Center, Futile.screen.width - TextMessage.MessageMargin, Main.Instance.Scene.MenuDetailPartitionId, layer, null);
		this.label.alignToPixel = true;
		this.dimensions = new Rect(this.label.textRect.x - 5f, this.label.textRect.y - 5f, this.label.textRect.width + 10f, this.label.textRect.height + 10f);
		FPath fpath = new FPath(4, true);
		fpath.SetPoint(0, new Vector2(this.dimensions.xMin, this.dimensions.yMin));
		fpath.SetPoint(1, new Vector2(this.dimensions.xMin, this.dimensions.yMax));
		fpath.SetPoint(2, new Vector2(this.dimensions.xMax, this.dimensions.yMax));
		fpath.SetPoint(3, new Vector2(this.dimensions.xMax, this.dimensions.yMin));
		this.background = new FGeoSprite(fpath.Fill(FFillType.TriangleFanMidpoint, null, true), Main.Instance.Scene.MenuGeoPartitionId, layer, null, -1, null);
		this.background.color = (flag ? global::UI.Constants.TIP_BACKGROUND_GREY.NightColor : global::UI.Constants.TIP_BACKGROUND_GREY.DayColor);
		this.AddChild(this.background);
		this.AddChild(this.label);
	}

	// Token: 0x060022B3 RID: 8883 RVA: 0x000DD4F8 File Offset: 0x000DB6F8
	public void Show()
	{
		this.FadeIn(1f, 0f);
		AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateEvent(AudioSystem.Instance.DspTime, AudioEventType.TextMessageShown, null, 0.5f, 1f, null, -1f));
	}

	// Token: 0x170008BD RID: 2237
	// (get) Token: 0x060022B4 RID: 8884 RVA: 0x000DD545 File Offset: 0x000DB745
	public Rect Dimensions
	{
		get
		{
			return this.dimensions;
		}
	}

	// Token: 0x170008BE RID: 2238
	// (get) Token: 0x060022B5 RID: 8885 RVA: 0x000DD54D File Offset: 0x000DB74D
	public string Text
	{
		get
		{
			return this.label.GetText();
		}
	}

	// Token: 0x040017AF RID: 6063
	private Label label;

	// Token: 0x040017B0 RID: 6064
	private FGeoSprite background;

	// Token: 0x040017B1 RID: 6065
	private Rect dimensions;

	// Token: 0x040017B2 RID: 6066
	private const float MARGIN = 5f;

	// Token: 0x040017B3 RID: 6067
	public static DeviceVariable<global::Font> MessageFont = new DeviceVariable<global::Font>(new global::Font[]
	{
		FontDatabase.Helvetica18,
		FontDatabase.Helvetica28
	});

	// Token: 0x040017B4 RID: 6068
	private static global::Font MessageFontBig = FontDatabase.Helvetica22;

	// Token: 0x040017B5 RID: 6069
	private static DeviceVariable<float> MessageMargin = new DeviceVariable<float>(new float[] { 100f, 250f });
}
