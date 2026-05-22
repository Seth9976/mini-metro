using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200016B RID: 363
public class DebugView : FContainer
{
	// Token: 0x0600108C RID: 4236 RVA: 0x0005F687 File Offset: 0x0005D887
	public DebugView(int partitionId)
	{
		this.partitionId = partitionId;
		this.nextId = 1;
	}

	// Token: 0x0600108D RID: 4237 RVA: 0x0005F6A8 File Offset: 0x0005D8A8
	public int SetCircle(Vector2 position, float radius, Color color, int id = -1)
	{
		FPath fpath = new FPath(Constants.CIRCLE_RESOLUTION, true);
		for (int i = 0; i < Constants.CIRCLE_RESOLUTION; i++)
		{
			float num = (float)i / (float)Constants.CIRCLE_RESOLUTION * 3.1415927f * 2f;
			fpath.SetPoint(i, new Vector2(Mathf.Cos(num) * radius, Mathf.Sin(num) * radius));
		}
		return this.SetMarker(fpath.Stroke(new FSolidBrush(1f, -1f, -1f), FStrokePosition.CENTER, false, 0f, null, FStrokeAlphaFringeGeneration.All), position, color, id);
	}

	// Token: 0x0600108E RID: 4238 RVA: 0x0005F738 File Offset: 0x0005D938
	public int SetSquare(Vector2 position, float size, Color color, int id = -1)
	{
		FPath fpath = new FPath(4, true);
		fpath.SetPoint(0, new Vector2(size * -0.5f, size * -0.5f));
		fpath.SetPoint(1, new Vector2(size * -0.5f, size * 0.5f));
		fpath.SetPoint(2, new Vector2(size * 0.5f, size * 0.5f));
		fpath.SetPoint(3, new Vector2(size * 0.5f, size * -0.5f));
		return this.SetMarker(fpath.Fill(FFillType.TriangleFan, null, false), position, color, id);
	}

	// Token: 0x0600108F RID: 4239 RVA: 0x0005F7D0 File Offset: 0x0005D9D0
	public int SetRectangle(Vector2 position, float width, float height, Color color, int id = -1)
	{
		FPath fpath = new FPath(4, true);
		fpath.SetPoint(0, new Vector2(width * -0.5f, height * -0.5f));
		fpath.SetPoint(1, new Vector2(width * -0.5f, height * 0.5f));
		fpath.SetPoint(2, new Vector2(width * 0.5f, height * 0.5f));
		fpath.SetPoint(3, new Vector2(width * 0.5f, height * -0.5f));
		return this.SetMarker(fpath.Fill(FFillType.TriangleFan, null, false), position, color, id);
	}

	// Token: 0x06001090 RID: 4240 RVA: 0x0005F86C File Offset: 0x0005DA6C
	public int SetLine(Vector2 start, Vector2 end, Color color, int id = -1)
	{
		FPath fpath = new FPath(2, false);
		fpath.SetPoint(0, start);
		fpath.SetPoint(1, end);
		return this.SetMarker(fpath.Stroke(new FSolidBrush(3f, -1f, -1f), FStrokePosition.CENTER, false, 0f, null, FStrokeAlphaFringeGeneration.None), new Vector2(0f, 0f), color, id);
	}

	// Token: 0x06001091 RID: 4241 RVA: 0x0005F8D4 File Offset: 0x0005DAD4
	public int SetRect(Rect rect, Color color, int id = -1)
	{
		FPath fpath = new FPath(4, true);
		fpath.SetPoint(0, new Vector2(rect.xMin, rect.yMin));
		fpath.SetPoint(1, new Vector2(rect.xMax, rect.yMin));
		fpath.SetPoint(2, new Vector2(rect.xMax, rect.yMax));
		fpath.SetPoint(3, new Vector2(rect.xMin, rect.yMax));
		return this.SetMarker(fpath.Stroke(new FSolidBrush(3f, -1f, -1f), FStrokePosition.INNER, false, 0f, null, FStrokeAlphaFringeGeneration.All), new Vector2(0f, 0f), color, id);
	}

	// Token: 0x06001092 RID: 4242 RVA: 0x0005F994 File Offset: 0x0005DB94
	public int SetText(Vector2 position, string text, Color color, int id = -1)
	{
		FLabel flabel = new FLabel(FontDatabase.Helvetica18.GetFFont(LocaleDatabase.Instance.FallbackLocale), text, LocaleDatabase.Instance.FallbackLocale.TextDirection, this.partitionId, 1, null);
		flabel.scale = 0.5f;
		flabel.SetAnchor(0f, 1f);
		return this.SetMarker(flabel, position, color, id);
	}

	// Token: 0x06001093 RID: 4243 RVA: 0x0005F9F9 File Offset: 0x0005DBF9
	public void RemoveMarker(int id)
	{
		if (this.markers.ContainsKey(id))
		{
			this.markers[id].RemoveFromContainer();
			this.markers.Remove(id);
		}
	}

	// Token: 0x06001094 RID: 4244 RVA: 0x0005FA27 File Offset: 0x0005DC27
	public void RemoveAllMarkers()
	{
		this.markers.Clear();
		base.RemoveAllChildren();
	}

	// Token: 0x170004BE RID: 1214
	// (get) Token: 0x06001095 RID: 4245 RVA: 0x0005FA3A File Offset: 0x0005DC3A
	public int PartitionId
	{
		get
		{
			return this.partitionId;
		}
	}

	// Token: 0x06001096 RID: 4246 RVA: 0x0005FA42 File Offset: 0x0005DC42
	private int SetMarker(FLabel label, Vector2 position, Color color, int id)
	{
		label.color = color;
		return this.SetMarker(label, position, id);
	}

	// Token: 0x06001097 RID: 4247 RVA: 0x0005FA5C File Offset: 0x0005DC5C
	private int SetMarker(FGeo geo, Vector2 position, Color color, int id)
	{
		return this.SetMarker(new FGeoSprite(geo, this.partitionId, 1, null, -1, null)
		{
			color = color
		}, position, id);
	}

	// Token: 0x06001098 RID: 4248 RVA: 0x0005FA90 File Offset: 0x0005DC90
	private int SetMarker(FFacetNode node, Vector2 position, int id)
	{
		if (id > 0)
		{
			this.RemoveMarker(id);
		}
		else
		{
			int num = this.nextId;
			this.nextId = num + 1;
			id = num;
		}
		node.SetPosition(position);
		this.markers[id] = node;
		this.AddChild(node);
		return id;
	}

	// Token: 0x0400097E RID: 2430
	private int partitionId;

	// Token: 0x0400097F RID: 2431
	private int nextId;

	// Token: 0x04000980 RID: 2432
	private Dictionary<int, FFacetNode> markers = new Dictionary<int, FFacetNode>();
}
