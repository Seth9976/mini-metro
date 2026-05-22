using System;
using UnityEngine;

namespace UI
{
	// Token: 0x020003AE RID: 942
	public class FAQSelectButton : AnimButton
	{
		// Token: 0x060026D9 RID: 9945 RVA: 0x000EE0B8 File Offset: 0x000EC2B8
		public FAQSelectButton(int index, float size, bool initialState, ButtonContext context = null)
			: base(context)
		{
			base.AudioProfile = UIAudioProfile.Checkbox;
			this.FAQIndex = index;
			FPath fpath = new FPath(true);
			float num = size * 0.5f;
			fpath.AddCircle(Vector2.zero, num, 1f);
			this.circle = new FGeoSprite(fpath.Fill(FFillType.TriangleFanMidpoint, null, true), Main.Instance.Scene.MenuGeoPartitionId, 1, null, -1, null);
			this.UpdateColor();
			this.AddChild(this.circle);
			base.IsRadio = true;
			base.Hitbox = new Rect(-num * 1.5f, -num * 1.5f, num * 3f, num * 3f);
		}

		// Token: 0x060026DA RID: 9946 RVA: 0x000EE170 File Offset: 0x000EC370
		public void SetSelectedColor(Color32 selectedColor)
		{
			this.circle.color = selectedColor;
		}

		// Token: 0x060026DB RID: 9947 RVA: 0x000EE17E File Offset: 0x000EC37E
		public override void HandleThemeChanged(Theme theme)
		{
			this.UpdateColor();
		}

		// Token: 0x060026DC RID: 9948 RVA: 0x000EE186 File Offset: 0x000EC386
		public override void HandleSelectedButtonChanged(Button selectedButton)
		{
			base.HandleSelectedButtonChanged(selectedButton);
			this.UpdateColor();
		}

		// Token: 0x060026DD RID: 9949 RVA: 0x000EE195 File Offset: 0x000EC395
		private void UpdateColor()
		{
			if (base.IsSelected)
			{
				this.SetSelectedColor(Constants.BLACK);
				return;
			}
			this.SetSelectedColor(Constants.GREY);
		}

		// Token: 0x04001A62 RID: 6754
		private FGeoSprite circle;

		// Token: 0x04001A63 RID: 6755
		public int FAQIndex;
	}
}
