using System;
using UnityEngine;

namespace UI
{
	// Token: 0x020003AB RID: 939
	public class DogEarButton : HitboxButton
	{
		// Token: 0x060026AB RID: 9899 RVA: 0x000ED028 File Offset: 0x000EB228
		public DogEarButton(ButtonContext context = null)
			: base(context)
		{
			FPath fpath = new FPath(3, true);
			fpath.SetPoint(0, new Vector2(-1f, 0f));
			fpath.SetPoint(1, new Vector2(0f, 0f));
			fpath.SetPoint(2, new Vector2(0f, -1f));
			this.nextPageCornerSprite = new FInstancedGeoSprite(fpath.Fill(FFillType.TriangleFan, null, true), Main.Instance.Scene.MenuGeoPartitionId, 1, FInstancedGeoShader.Standard);
			this.nextPageCornerSprite.color = Constants.DARK_GREY;
			this.AddChild(this.nextPageCornerSprite);
			fpath.SetPoint(0, new Vector2(-1f, 0f));
			fpath.SetPoint(1, new Vector2(0f, -1f));
			fpath.SetPoint(2, new Vector2(-1f, -1f));
			this.backCornerSprite = new FInstancedGeoSprite(fpath.Fill(FFillType.TriangleFan, null, true), Main.Instance.Scene.MenuGeoPartitionId, 1, FInstancedGeoShader.Standard);
			this.backCornerSprite.color = new Color32(233, 233, 233, byte.MaxValue);
			this.AddChild(this.backCornerSprite);
			this.Size = 0f;
			base.Hitbox = new Rect(-55f, -65f, 75f, 100f);
			base.AudioProfile = UIAudioProfile.Checkbox;
		}

		// Token: 0x17000981 RID: 2433
		// (get) Token: 0x060026AC RID: 9900 RVA: 0x0000F230 File Offset: 0x0000D430
		public override bool IsHighPriority
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060026AD RID: 9901 RVA: 0x000ED1A8 File Offset: 0x000EB3A8
		public override void HandleOverChanged(bool isOver)
		{
			if (isOver != this.isOver)
			{
				this.isOver = isOver;
				this.StopAnim();
				if (this.isOver)
				{
					this.PlayOverAnim();
					return;
				}
				this.PlayOutAnim();
			}
		}

		// Token: 0x060026AE RID: 9902 RVA: 0x000ED1D5 File Offset: 0x000EB3D5
		public override string ToString()
		{
			return "[UI.DogEarButton]";
		}

		// Token: 0x17000982 RID: 2434
		// (get) Token: 0x060026AF RID: 9903 RVA: 0x000ED1DC File Offset: 0x000EB3DC
		// (set) Token: 0x060026B0 RID: 9904 RVA: 0x000ED1E9 File Offset: 0x000EB3E9
		public float Size
		{
			get
			{
				return this.nextPageCornerSprite.scale;
			}
			set
			{
				this.nextPageCornerSprite.scale = value;
				this.backCornerSprite.scale = value;
			}
		}

		// Token: 0x17000983 RID: 2435
		// (set) Token: 0x060026B1 RID: 9905 RVA: 0x000ED204 File Offset: 0x000EB404
		public float AlternateColorT
		{
			set
			{
				this.nextPageCornerSprite.color = Color32.Lerp(DogEarButton.NEXT_PAGE_CORNER_COLOR, DogEarButton.NEXT_PAGE_CORNER_ALTERNATE_COLOR, value);
				this.backCornerSprite.color = Color32.Lerp(DogEarButton.BACK_CORNER_COLOR, DogEarButton.BACK_CORNER_ALTERNATE_COLOR, value);
			}
		}

		// Token: 0x060026B2 RID: 9906 RVA: 0x000ED25C File Offset: 0x000EB45C
		private void PlayOverAnim()
		{
			GoTweenChain goTweenChain = new GoTweenChain();
			goTweenChain.append(new GoTween(this, 0.1f, DogEarButton.overAnimPrimary, null));
			goTweenChain.append(new GoTween(this, 0.333f, DogEarButton.overAnimSecondary, null));
			goTweenChain.play();
			this.currentTween = goTweenChain;
		}

		// Token: 0x060026B3 RID: 9907 RVA: 0x000ED2AC File Offset: 0x000EB4AC
		private void PlayOutAnim()
		{
			this.currentTween = Go.to(this, 0.1f, DogEarButton.outAnim);
		}

		// Token: 0x060026B4 RID: 9908 RVA: 0x000ED2C4 File Offset: 0x000EB4C4
		private void StopAnim()
		{
			if (this.currentTween != null)
			{
				this.currentTween.destroy();
				this.currentTween = null;
			}
		}

		// Token: 0x04001A3A RID: 6714
		private FInstancedGeoSprite nextPageCornerSprite;

		// Token: 0x04001A3B RID: 6715
		private FInstancedGeoSprite backCornerSprite;

		// Token: 0x04001A3C RID: 6716
		private AbstractGoTween currentTween;

		// Token: 0x04001A3D RID: 6717
		private bool isOver;

		// Token: 0x04001A3E RID: 6718
		private static GoTweenConfig overAnimPrimary = new GoTweenConfig().floatProp("scale", 1.2f, false).setEaseType(GoEaseType.QuadIn);

		// Token: 0x04001A3F RID: 6719
		private static GoTweenConfig overAnimSecondary = new GoTweenConfig().floatProp("scale", 1.25f, false).setEaseType(GoEaseType.QuadOut);

		// Token: 0x04001A40 RID: 6720
		private static GoTweenConfig outAnim = new GoTweenConfig().floatProp("scale", 1f, false).setEaseType(GoEaseType.QuadInOut);

		// Token: 0x04001A41 RID: 6721
		private static CircadianColor NEXT_PAGE_CORNER_COLOR = new CircadianColor(new Color32(97, 97, 89, byte.MaxValue), new Color32(177, 169, 160, byte.MaxValue));

		// Token: 0x04001A42 RID: 6722
		private static CircadianColor NEXT_PAGE_CORNER_ALTERNATE_COLOR = new CircadianColor(new Color32(177, 169, 160, byte.MaxValue), new Color32(179, 175, 168, byte.MaxValue));

		// Token: 0x04001A43 RID: 6723
		private static CircadianColor BACK_CORNER_COLOR = new CircadianColor(new Color32(233, 233, 233, byte.MaxValue), new Color32(217, 217, 217, byte.MaxValue));

		// Token: 0x04001A44 RID: 6724
		private static CircadianColor BACK_CORNER_ALTERNATE_COLOR = new CircadianColor(new Color32(217, 217, 217, byte.MaxValue), new Color32(235, 235, 235, byte.MaxValue));
	}
}
