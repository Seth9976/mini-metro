using System;
using UnityEngine.EventSystems;

namespace UnityEngine.UI
{
	// Token: 0x02000075 RID: 117
	[ExecuteAlways]
	public abstract class BaseMeshEffect : UIBehaviour, IMeshModifier
	{
		// Token: 0x17000150 RID: 336
		// (get) Token: 0x060004E3 RID: 1251 RVA: 0x000158B9 File Offset: 0x00013AB9
		protected Graphic graphic
		{
			get
			{
				if (this.m_Graphic == null)
				{
					this.m_Graphic = base.GetComponent<Graphic>();
				}
				return this.m_Graphic;
			}
		}

		// Token: 0x060004E4 RID: 1252 RVA: 0x000158DB File Offset: 0x00013ADB
		protected override void OnEnable()
		{
			base.OnEnable();
			if (this.graphic != null)
			{
				this.graphic.SetVerticesDirty();
			}
		}

		// Token: 0x060004E5 RID: 1253 RVA: 0x000158FC File Offset: 0x00013AFC
		protected override void OnDisable()
		{
			if (this.graphic != null)
			{
				this.graphic.SetVerticesDirty();
			}
			base.OnDisable();
		}

		// Token: 0x060004E6 RID: 1254 RVA: 0x0001591D File Offset: 0x00013B1D
		protected override void OnDidApplyAnimationProperties()
		{
			if (this.graphic != null)
			{
				this.graphic.SetVerticesDirty();
			}
			base.OnDidApplyAnimationProperties();
		}

		// Token: 0x060004E7 RID: 1255 RVA: 0x00015940 File Offset: 0x00013B40
		public virtual void ModifyMesh(Mesh mesh)
		{
			using (VertexHelper vertexHelper = new VertexHelper(mesh))
			{
				this.ModifyMesh(vertexHelper);
				vertexHelper.FillMesh(mesh);
			}
		}

		// Token: 0x060004E8 RID: 1256
		public abstract void ModifyMesh(VertexHelper vh);

		// Token: 0x04000241 RID: 577
		[NonSerialized]
		private Graphic m_Graphic;
	}
}
