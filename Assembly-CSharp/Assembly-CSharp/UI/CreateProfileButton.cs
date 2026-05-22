using System;
using UnityEngine;

namespace UI
{
	// Token: 0x020003A9 RID: 937
	public class CreateProfileButton : CityScreenButton
	{
		// Token: 0x060026A6 RID: 9894 RVA: 0x000ECCBC File Offset: 0x000EAEBC
		public CreateProfileButton(Theme theme, ButtonContext buttonContext)
			: base(buttonContext)
		{
			this.metadataFont = CreateProfileButton.MetadataFont;
			this.textColor = new CircadianColor(Constants.BLACK.DayColor, Constants.BLACK.NightColor);
			this.backgroundColor = new CircadianColor(Constants.CITY_BACKGROUND.DayColor, Constants.CITY_BACKGROUND.NightColor);
			this.header = new FInstancedGeoSprite(GeoFactory.Instance.UnitSquare, Main.Instance.Scene.MenuGeoPartitionId, 0, FInstancedGeoShader.Standard);
			this.header.scaleX = CreateProfileButton.HeaderDimensions.x * 0.5f;
			this.header.scaleY = CreateProfileButton.HeaderDimensions.y * 0.5f;
			this.header.color = Constants.CITY_BACKGROUND;
			this.AddChild(this.header);
			this.header.SetPosition(CreateProfileButton.HeaderPosition);
			this.plusIcon = GeoFactory.Instance.GetPlus(100f, Constants.BLACK.GetColor(theme), Main.Instance.Scene.MenuDetailPartitionId, 0);
			this.AddChild(this.plusIcon);
			this.plusIcon.SetPosition(CreateProfileButton.PlusIconPosition);
		}

		// Token: 0x04001A2D RID: 6701
		private global::Font metadataFont;

		// Token: 0x04001A2E RID: 6702
		private CircadianColor textColor;

		// Token: 0x04001A2F RID: 6703
		private CircadianColor backgroundColor;

		// Token: 0x04001A30 RID: 6704
		private FInstancedGeoSprite header;

		// Token: 0x04001A31 RID: 6705
		private FInstancedGeoSprite plusIcon;

		// Token: 0x04001A32 RID: 6706
		private Label newProfileHeading;

		// Token: 0x04001A33 RID: 6707
		private static DeviceVariable<global::Font> MetadataFont = new DeviceVariable<global::Font>(new global::Font[]
		{
			FontDatabase.Helvetica22,
			FontDatabase.Helvetica22
		});

		// Token: 0x04001A34 RID: 6708
		private static DeviceVariable<Vector2> HeaderDimensions = new DeviceVariable<Vector2>(new Vector2[]
		{
			new Vector2(208f, 208f),
			new Vector2(233f, 233f)
		});

		// Token: 0x04001A35 RID: 6709
		private static DeviceVariable<Vector2> HeaderPosition = new DeviceVariable<Vector2>(new Vector2[]
		{
			new Vector2(110f, 10f),
			new Vector2(109f, -80f)
		});

		// Token: 0x04001A36 RID: 6710
		private static DeviceVariable<Vector2> PlusIconPosition = new DeviceVariable<Vector2>(new Vector2[]
		{
			new Vector2(110f, 10f),
			new Vector2(109f, -80f)
		});

		// Token: 0x04001A37 RID: 6711
		private static DeviceVariable<Vector2> NewProfileHeadingPosition = new DeviceVariable<Vector2>(new Vector2[]
		{
			new Vector2(110f, -120f),
			new Vector2(110f, -120f)
		});
	}
}
