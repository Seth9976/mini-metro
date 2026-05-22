using System;
using UnityEngine;

// Token: 0x02000238 RID: 568
public interface ITouchable
{
	// Token: 0x060018E7 RID: 6375
	void HandleTouchBegan(Game game, Vector2 position);

	// Token: 0x060018E8 RID: 6376
	void HandleTouchMoved(Game game, Vector2 position);

	// Token: 0x060018E9 RID: 6377
	void HandleTouchEnded(Game game, Vector2 position);

	// Token: 0x060018EA RID: 6378
	void HandleTouchOver(Game game, Vector2 position);

	// Token: 0x060018EB RID: 6379
	void HandleTouchOut(Game game, Vector2 position);

	// Token: 0x060018EC RID: 6380
	void HandleSingleTap(Game game);

	// Token: 0x060018ED RID: 6381
	void HandleDoubleTap(Game game);

	// Token: 0x170006BE RID: 1726
	// (get) Token: 0x060018EE RID: 6382
	bool OnlyTouchOnMove { get; }
}
