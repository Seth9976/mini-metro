using System;
using UnityEngine;

namespace UI
{
	// Token: 0x020003B1 RID: 945
	public class HitboxButton : Button
	{
		// Token: 0x060026EC RID: 9964 RVA: 0x000EE5E4 File Offset: 0x000EC7E4
		public HitboxButton(ButtonContext context = null)
			: base(context)
		{
		}

		// Token: 0x060026ED RID: 9965 RVA: 0x000EE5ED File Offset: 0x000EC7ED
		public HitboxButton(Rect hitbox, float touchTolerance = 0f, ButtonContext context = null)
			: base(context)
		{
			this.TouchTolerance = touchTolerance;
			this.Hitbox = hitbox;
		}

		// Token: 0x060026EE RID: 9966 RVA: 0x000EE604 File Offset: 0x000EC804
		protected override bool ContainsPoint(Vector2 point)
		{
			return this.hitbox.Contains(point - this.HitboxPosition);
		}

		// Token: 0x1700098D RID: 2445
		// (get) Token: 0x060026EF RID: 9967 RVA: 0x000EE61D File Offset: 0x000EC81D
		// (set) Token: 0x060026F0 RID: 9968 RVA: 0x000EE625 File Offset: 0x000EC825
		protected Rect Hitbox
		{
			get
			{
				return this.hitbox;
			}
			set
			{
				this.hitbox = this.AdjustHitboxForTolerance(value);
			}
		}

		// Token: 0x1700098E RID: 2446
		// (get) Token: 0x060026F1 RID: 9969 RVA: 0x000EE634 File Offset: 0x000EC834
		// (set) Token: 0x060026F2 RID: 9970 RVA: 0x000EE63C File Offset: 0x000EC83C
		protected Vector2 HitboxPosition
		{
			get
			{
				return this.hitboxPosition;
			}
			set
			{
				this.hitboxPosition = value;
			}
		}

		// Token: 0x060026F3 RID: 9971 RVA: 0x000EE645 File Offset: 0x000EC845
		protected virtual Rect AdjustHitboxForTolerance(Rect hitbox)
		{
			if (this.touchTolerance > 0f)
			{
				return hitbox.CloneWithExpansion(this.touchTolerance);
			}
			return hitbox;
		}

		// Token: 0x1700098F RID: 2447
		// (get) Token: 0x060026F4 RID: 9972 RVA: 0x000EE662 File Offset: 0x000EC862
		// (set) Token: 0x060026F5 RID: 9973 RVA: 0x000EE66A File Offset: 0x000EC86A
		protected float TouchTolerance
		{
			get
			{
				return this.touchTolerance;
			}
			set
			{
				this.touchTolerance = value;
			}
		}

		// Token: 0x04001A76 RID: 6774
		private Rect hitbox;

		// Token: 0x04001A77 RID: 6775
		private Vector2 hitboxPosition;

		// Token: 0x04001A78 RID: 6776
		private float touchTolerance;
	}
}
