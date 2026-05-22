using System;
using UI;
using UnityEngine;

// Token: 0x02000276 RID: 630
public class MenuScreen : global::UI.Screen
{
	// Token: 0x06001B61 RID: 7009 RVA: 0x000BB0E6 File Offset: 0x000B92E6
	public MenuScreen(Menu menu)
		: base(menu.City.City.Theme)
	{
		this.menu = menu;
		base.AddToCity(menu.City.City);
	}

	// Token: 0x06001B62 RID: 7010 RVA: 0x00004B87 File Offset: 0x00002D87
	public virtual void FixedUpdate(TimeInterval time)
	{
	}

	// Token: 0x06001B63 RID: 7011 RVA: 0x00003D18 File Offset: 0x00001F18
	public virtual bool IsOtherScreenVisible(MenuOption otherScreen)
	{
		return false;
	}

	// Token: 0x06001B64 RID: 7012 RVA: 0x000BB11D File Offset: 0x000B931D
	protected void SetPosition(Station station, Vector2 stationOffset)
	{
		base.Position = this.GetLocalPosition(station, stationOffset);
	}

	// Token: 0x06001B65 RID: 7013 RVA: 0x000BB130 File Offset: 0x000B9330
	protected Vector2 GetLocalPosition(Station station, Vector2 stationOffset)
	{
		Vector2 zero = Vector2.zero;
		if (station != null)
		{
			zero = station.Position;
		}
		return this.GetLocalPosition(zero, stationOffset);
	}

	// Token: 0x06001B66 RID: 7014 RVA: 0x000BB155 File Offset: 0x000B9355
	protected Vector2 GetLocalPosition(Vector2 position, Vector2 offset)
	{
		position += offset.GetRotatedVector(-base.Rotation) * base.Scale;
		return position;
	}

	// Token: 0x17000732 RID: 1842
	// (get) Token: 0x06001B67 RID: 7015 RVA: 0x000BB178 File Offset: 0x000B9378
	protected Menu Menu
	{
		get
		{
			return this.menu;
		}
	}

	// Token: 0x17000733 RID: 1843
	// (get) Token: 0x06001B68 RID: 7016 RVA: 0x000BB180 File Offset: 0x000B9380
	public MenuOption Option
	{
		get
		{
			for (int i = 0; i < 17; i++)
			{
				if (this.menu.GetScreen((MenuOption)i) == this)
				{
					return (MenuOption)i;
				}
			}
			return MenuOption.None;
		}
	}

	// Token: 0x06001B69 RID: 7017 RVA: 0x000BB1AC File Offset: 0x000B93AC
	protected void SetBackOption(MenuOption backOption, CardinalDirection arrowDirection, KeyCode shortcutKey = KeyCode.Escape)
	{
		this.backOption = backOption;
		if (this.backOption == MenuOption.None)
		{
			base.BackDirection = CardinalDirection.NONE;
			return;
		}
		this.ConfigureBackButton(arrowDirection, shortcutKey, 0, -1f, KeyCode.None);
	}

	// Token: 0x06001B6A RID: 7018 RVA: 0x000BB1D5 File Offset: 0x000B93D5
	protected MenuOption GetBackOption()
	{
		return this.backOption;
	}

	// Token: 0x06001B6B RID: 7019 RVA: 0x000BB1DD File Offset: 0x000B93DD
	protected override void OnBack(Button button, FTouch touch)
	{
		this.Menu.Option = this.backOption;
	}

	// Token: 0x040012EB RID: 4843
	private Menu menu;

	// Token: 0x040012EC RID: 4844
	private Vector2 position;

	// Token: 0x040012ED RID: 4845
	private MenuOption backOption = MenuOption.None;
}
