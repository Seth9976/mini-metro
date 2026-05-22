using System;
using UnityEngine;

namespace UI
{
	// Token: 0x020003B7 RID: 951
	public class IconCircleCountButton : IconCircleButton
	{
		// Token: 0x0600272D RID: 10029 RVA: 0x000F06AC File Offset: 0x000EE8AC
		public IconCircleCountButton(Theme theme, Icon.Type type, CircadianColor color, ButtonContext context = null, bool useSmallCircle = true, int layer = 1, float scale = 1f)
			: base(theme, type, color, context, useSmallCircle, layer, scale, 2.2f)
		{
			Locale currentLocale = LocaleDatabase.Instance.CurrentLocale;
			this.outlineCircle = new FInstancedGeoSprite(GeoFactory.Instance.UnitCircleSmall, Main.Instance.Scene.MenuGeoPartitionId, layer, FInstancedGeoShader.Standard);
			this.outlineCircle.SetPosition(IconCircleCountButton.CountCenter);
			this.outlineCircle.scale = 0.45f;
			this.circleContainer.AddChild(this.outlineCircle);
			this.countCircle = new FInstancedGeoSprite(GeoFactory.Instance.UnitCircleSmall, Main.Instance.Scene.MenuGeoPartitionId, layer, FInstancedGeoShader.Standard);
			this.countCircle.SetPosition(IconCircleCountButton.CountCenter);
			this.countCircle.scale = 0.35f;
			this.circleContainer.AddChild(this.countCircle);
			this.countLabel = new FLabel(FontDatabase.Helvetica22Bold.GetFFont(currentLocale), currentLocale.FormatNumber(this.Count), TextDirection.LEFT_TO_RIGHT, Main.Instance.Scene.MenuDetailPartitionId, layer, null);
			this.countLabel.SetPosition(IconCircleCountButton.CountCenter + IconCircleCountButton.TextOffset);
			this.circleContainer.AddChild(this.countLabel);
			this.countLabel.scale *= 0.025f;
			this.HandleThemeChanged(this.theme);
		}

		// Token: 0x170009A1 RID: 2465
		// (get) Token: 0x0600272E RID: 10030 RVA: 0x000F080D File Offset: 0x000EEA0D
		// (set) Token: 0x0600272F RID: 10031 RVA: 0x000F0815 File Offset: 0x000EEA15
		public int Count
		{
			get
			{
				return this.count;
			}
			set
			{
				if (this.count == value)
				{
					return;
				}
				this.count = value;
				this.countLabel.SetText(LocaleDatabase.Instance.CurrentLocale.FormatNumber(this.Count), TextDirection.LEFT_TO_RIGHT);
			}
		}

		// Token: 0x170009A2 RID: 2466
		// (get) Token: 0x06002730 RID: 10032 RVA: 0x000F0849 File Offset: 0x000EEA49
		// (set) Token: 0x06002731 RID: 10033 RVA: 0x000F0854 File Offset: 0x000EEA54
		public override Color32 Color
		{
			get
			{
				return base.Color;
			}
			set
			{
				base.Color = value;
				this.outlineCircle.color = this.Color;
				this.countCircle.color = base.IconColor.GetColor(this.theme);
				this.countLabel.color = this.Color;
			}
		}

		// Token: 0x04001AC9 RID: 6857
		private FInstancedGeoSprite outlineCircle;

		// Token: 0x04001ACA RID: 6858
		private FInstancedGeoSprite countCircle;

		// Token: 0x04001ACB RID: 6859
		private FLabel countLabel;

		// Token: 0x04001ACC RID: 6860
		private int count;

		// Token: 0x04001ACD RID: 6861
		private static readonly Vector2 CountCenter = new Vector2(1.07f, 0f);

		// Token: 0x04001ACE RID: 6862
		private static readonly Vector2 TextOffset = new Vector2(0.01f, -0.03f);

		// Token: 0x04001ACF RID: 6863
		private const float TextScale = 0.025f;
	}
}
