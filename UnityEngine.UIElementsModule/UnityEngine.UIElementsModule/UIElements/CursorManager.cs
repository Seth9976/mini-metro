using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000138 RID: 312
	internal class CursorManager : ICursorManager
	{
		// Token: 0x170001AE RID: 430
		// (get) Token: 0x06000897 RID: 2199 RVA: 0x00028059 File Offset: 0x00026259
		// (set) Token: 0x06000898 RID: 2200 RVA: 0x00028061 File Offset: 0x00026261
		public bool isCursorOverriden { get; private set; }

		// Token: 0x06000899 RID: 2201 RVA: 0x0002806C File Offset: 0x0002626C
		public void SetCursor(Cursor cursor)
		{
			bool flag = cursor.texture != null;
			if (flag)
			{
				Cursor.SetCursor(cursor.texture, cursor.hotspot, CursorMode.Auto);
				this.isCursorOverriden = true;
			}
			else
			{
				bool flag2 = cursor.defaultCursorId != 0;
				if (flag2)
				{
					Debug.LogWarning("Runtime cursors other than the default cursor need to be defined using a texture.");
				}
				this.ResetCursor();
			}
		}

		// Token: 0x0600089A RID: 2202 RVA: 0x000280D0 File Offset: 0x000262D0
		public void ResetCursor()
		{
			bool isCursorOverriden = this.isCursorOverriden;
			if (isCursorOverriden)
			{
				Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
			}
			this.isCursorOverriden = false;
		}
	}
}
