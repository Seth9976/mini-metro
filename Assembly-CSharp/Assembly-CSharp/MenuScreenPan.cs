using System;
using GAudio;
using UnityEngine;

// Token: 0x020000D4 RID: 212
public class MenuScreenPan : GATDynamicPanInfo
{
	// Token: 0x06000711 RID: 1809 RVA: 0x0002D772 File Offset: 0x0002B972
	public MenuScreenPan(MenuOption screen, Vector2 offset, float listenerRadius = -1f, float falloffRadius = -1f)
		: base(GATManager.DefaultPlayer, true)
	{
		this.screenType = screen;
		this.offset = offset;
		this.listenerRadius = listenerRadius;
		this.falloffRadius = falloffRadius;
	}

	// Token: 0x06000712 RID: 1810 RVA: 0x0002D7A0 File Offset: 0x0002B9A0
	public void Update(Menu menu)
	{
		if (menu == null)
		{
			base.SetGainForChannel(1f, 0);
			base.SetGainForChannel(1f, 1);
			return;
		}
		MenuScreen screen = menu.GetScreen(this.screenType);
		Vector2 vector = screen.Position;
		vector += this.offset.GetRotatedVector(-screen.Rotation) * screen.Scale;
		float pan = menu.City.City.GetPan(vector);
		float gain = menu.City.City.GetGain(vector, this.listenerRadius, this.falloffRadius);
		base.SetGainForChannel((1f - pan) * gain, 0);
		base.SetGainForChannel(pan * gain, 1);
	}

	// Token: 0x04000434 RID: 1076
	private MenuOption screenType;

	// Token: 0x04000435 RID: 1077
	private Vector2 offset;

	// Token: 0x04000436 RID: 1078
	private float listenerRadius;

	// Token: 0x04000437 RID: 1079
	private float falloffRadius;
}
