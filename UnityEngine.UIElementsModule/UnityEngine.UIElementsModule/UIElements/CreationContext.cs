using System;
using System.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x0200036B RID: 875
	public struct CreationContext : IEquatable<CreationContext>
	{
		// Token: 0x170005AF RID: 1455
		// (get) Token: 0x06001806 RID: 6150 RVA: 0x00065F17 File Offset: 0x00064117
		// (set) Token: 0x06001807 RID: 6151 RVA: 0x00065F1F File Offset: 0x0006411F
		public VisualElement target { readonly get; private set; }

		// Token: 0x170005B0 RID: 1456
		// (get) Token: 0x06001808 RID: 6152 RVA: 0x00065F28 File Offset: 0x00064128
		// (set) Token: 0x06001809 RID: 6153 RVA: 0x00065F30 File Offset: 0x00064130
		public VisualTreeAsset visualTreeAsset { readonly get; private set; }

		// Token: 0x170005B1 RID: 1457
		// (get) Token: 0x0600180A RID: 6154 RVA: 0x00065F39 File Offset: 0x00064139
		// (set) Token: 0x0600180B RID: 6155 RVA: 0x00065F41 File Offset: 0x00064141
		public Dictionary<string, VisualElement> slotInsertionPoints { readonly get; private set; }

		// Token: 0x170005B2 RID: 1458
		// (get) Token: 0x0600180C RID: 6156 RVA: 0x00065F4A File Offset: 0x0006414A
		// (set) Token: 0x0600180D RID: 6157 RVA: 0x00065F52 File Offset: 0x00064152
		internal List<TemplateAsset.AttributeOverride> attributeOverrides { readonly get; private set; }

		// Token: 0x0600180E RID: 6158 RVA: 0x00065F5B File Offset: 0x0006415B
		internal CreationContext(Dictionary<string, VisualElement> slotInsertionPoints, VisualTreeAsset vta, VisualElement target)
		{
			this = new CreationContext(slotInsertionPoints, null, vta, target);
		}

		// Token: 0x0600180F RID: 6159 RVA: 0x00065F69 File Offset: 0x00064169
		internal CreationContext(Dictionary<string, VisualElement> slotInsertionPoints, List<TemplateAsset.AttributeOverride> attributeOverrides, VisualTreeAsset vta, VisualElement target)
		{
			this.target = target;
			this.slotInsertionPoints = slotInsertionPoints;
			this.attributeOverrides = attributeOverrides;
			this.visualTreeAsset = vta;
		}

		// Token: 0x06001810 RID: 6160 RVA: 0x00065F90 File Offset: 0x00064190
		public override bool Equals(object obj)
		{
			return obj is CreationContext && this.Equals((CreationContext)obj);
		}

		// Token: 0x06001811 RID: 6161 RVA: 0x00065FBC File Offset: 0x000641BC
		public bool Equals(CreationContext other)
		{
			return EqualityComparer<VisualElement>.Default.Equals(this.target, other.target) && EqualityComparer<VisualTreeAsset>.Default.Equals(this.visualTreeAsset, other.visualTreeAsset) && EqualityComparer<Dictionary<string, VisualElement>>.Default.Equals(this.slotInsertionPoints, other.slotInsertionPoints);
		}

		// Token: 0x06001812 RID: 6162 RVA: 0x0006601C File Offset: 0x0006421C
		public override int GetHashCode()
		{
			int num = -2123482148;
			num = num * -1521134295 + EqualityComparer<VisualElement>.Default.GetHashCode(this.target);
			num = num * -1521134295 + EqualityComparer<VisualTreeAsset>.Default.GetHashCode(this.visualTreeAsset);
			return num * -1521134295 + EqualityComparer<Dictionary<string, VisualElement>>.Default.GetHashCode(this.slotInsertionPoints);
		}

		// Token: 0x04000BD0 RID: 3024
		public static readonly CreationContext Default = default(CreationContext);
	}
}
