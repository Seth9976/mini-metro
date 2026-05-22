using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000250 RID: 592
public struct StringKey
{
	// Token: 0x060019A2 RID: 6562 RVA: 0x000AC52B File Offset: 0x000AA72B
	public StringKey(StringId id, Dictionary<StringParameterId, string> parameters = null)
	{
		this.id = id;
		this.parameters = parameters;
		this.count = 0;
		this.isPlural = false;
	}

	// Token: 0x060019A3 RID: 6563 RVA: 0x000AC549 File Offset: 0x000AA749
	public StringKey(StringId id, int count, Dictionary<StringParameterId, string> parameters = null)
	{
		this.id = id;
		this.parameters = parameters;
		this.count = count;
		this.isPlural = true;
	}

	// Token: 0x060019A4 RID: 6564 RVA: 0x000AC568 File Offset: 0x000AA768
	public StringKey(StringId id, float count, Dictionary<StringParameterId, string> parameters = null)
	{
		this.id = id;
		this.parameters = parameters;
		if (count < 1f)
		{
			this.count = Mathf.FloorToInt(count);
		}
		else if (count > 1f)
		{
			this.count = Mathf.CeilToInt(count);
		}
		else
		{
			this.count = 1;
		}
		this.isPlural = true;
	}

	// Token: 0x060019A5 RID: 6565 RVA: 0x000AC5BD File Offset: 0x000AA7BD
	public static implicit operator StringKey(StringId id)
	{
		return new StringKey(id, null);
	}

	// Token: 0x060019A6 RID: 6566 RVA: 0x000AC5C6 File Offset: 0x000AA7C6
	public override bool Equals(object obj)
	{
		return obj is StringKey && this == (StringKey)obj;
	}

	// Token: 0x060019A7 RID: 6567 RVA: 0x000AC5E3 File Offset: 0x000AA7E3
	public static bool operator ==(StringKey x, StringKey y)
	{
		return x.id == y.id && x.parameters == y.parameters && x.count == y.count && x.isPlural == y.isPlural;
	}

	// Token: 0x060019A8 RID: 6568 RVA: 0x000AC61F File Offset: 0x000AA81F
	public static bool operator !=(StringKey x, StringKey y)
	{
		return !(x == y);
	}

	// Token: 0x060019A9 RID: 6569 RVA: 0x000AC62B File Offset: 0x000AA82B
	public override int GetHashCode()
	{
		return this.id.GetHashCode() ^ this.parameters.GetHashCode() ^ this.count.GetHashCode() ^ this.isPlural.GetHashCode();
	}

	// Token: 0x04001195 RID: 4501
	public StringId id;

	// Token: 0x04001196 RID: 4502
	public Dictionary<StringParameterId, string> parameters;

	// Token: 0x04001197 RID: 4503
	public int count;

	// Token: 0x04001198 RID: 4504
	public bool isPlural;
}
