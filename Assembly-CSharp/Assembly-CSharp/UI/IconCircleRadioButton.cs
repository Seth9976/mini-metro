using System;
using UnityEngine;

namespace UI
{
	// Token: 0x020003B8 RID: 952
	public class IconCircleRadioButton : AnimButton
	{
		// Token: 0x06002733 RID: 10035 RVA: 0x000F08D0 File Offset: 0x000EEAD0
		public IconCircleRadioButton(Icon icon, ButtonContext context = null)
			: base(context)
		{
			float num = 24f;
			base.IsRadio = true;
			this.circleContainer = new FContainer();
			this.AddChild(this.circleContainer);
			this.circleContainer.scale = num;
			FGeo unitCircleSmall = GeoFactory.Instance.UnitCircleSmall;
			this.circle = new FInstancedGeoSprite(unitCircleSmall, Main.Instance.Scene.MenuGeoPartitionId, 0, FInstancedGeoShader.Standard);
			this.circle.color = Constants.BLACK;
			this.circleContainer.AddChild(this.circle);
			float num2 = num * 0.9f;
			if (icon.IconType == Icon.Type.LEADERBOARD)
			{
				num2 *= 2f;
			}
			this.icon = icon;
			this.icon.Size = num2;
			this.icon.SecondaryColor = Constants.BLACK;
			this.icon.UpdateColor();
			this.AddChild(this.icon);
			this.dimensions = new Rect(num * -1f, num * -1f, num * 2f, num * 2f);
			base.TouchTolerance = 9f;
			base.Hitbox = this.Dimensions;
		}

		// Token: 0x170009A3 RID: 2467
		// (get) Token: 0x06002734 RID: 10036 RVA: 0x000F09F3 File Offset: 0x000EEBF3
		// (set) Token: 0x06002735 RID: 10037 RVA: 0x000F0A00 File Offset: 0x000EEC00
		public CircadianColor Color
		{
			get
			{
				return this.icon.Color;
			}
			set
			{
				this.icon.Color = value;
			}
		}

		// Token: 0x170009A4 RID: 2468
		// (get) Token: 0x06002736 RID: 10038 RVA: 0x000F0A0E File Offset: 0x000EEC0E
		public Rect Dimensions
		{
			get
			{
				return this.dimensions;
			}
		}

		// Token: 0x06002737 RID: 10039 RVA: 0x000F0A16 File Offset: 0x000EEC16
		public override void HandleThemeChanged(Theme theme)
		{
			base.HandleThemeChanged(theme);
			this.circle.color = Constants.BLACK;
			this.icon.HandleThemeChanged(theme);
		}

		// Token: 0x04001AD0 RID: 6864
		private FContainer circleContainer;

		// Token: 0x04001AD1 RID: 6865
		private FInstancedGeoSprite circle;

		// Token: 0x04001AD2 RID: 6866
		private readonly Icon icon;

		// Token: 0x04001AD3 RID: 6867
		private Rect dimensions;
	}
}
