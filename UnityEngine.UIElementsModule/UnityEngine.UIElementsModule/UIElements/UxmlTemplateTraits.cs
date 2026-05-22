using System;

namespace UnityEngine.UIElements
{
	// Token: 0x0200032F RID: 815
	public class UxmlTemplateTraits : UxmlTraits
	{
		// Token: 0x04000B5D RID: 2909
		private UxmlStringAttributeDescription m_Name = new UxmlStringAttributeDescription
		{
			name = "name",
			use = UxmlAttributeDescription.Use.Required
		};

		// Token: 0x04000B5E RID: 2910
		private UxmlStringAttributeDescription m_Path = new UxmlStringAttributeDescription
		{
			name = "path"
		};

		// Token: 0x04000B5F RID: 2911
		private UxmlStringAttributeDescription m_Src = new UxmlStringAttributeDescription
		{
			name = "src"
		};
	}
}
