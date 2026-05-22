using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace GAudio
{
	// Token: 0x020003F4 RID: 1012
	public class DrawAudioModule : AGATChunkCopyClientBehaviour
	{
		// Token: 0x170009FF RID: 2559
		// (get) Token: 0x06002975 RID: 10613 RVA: 0x000FCA91 File Offset: 0x000FAC91
		public LineRenderer Line
		{
			get
			{
				return this._lineRenderer;
			}
		}

		// Token: 0x06002976 RID: 10614 RVA: 0x000FCA9C File Offset: 0x000FAC9C
		protected override void Start()
		{
			base.Start();
			this._lineRenderer = base.gameObject.AddComponent<LineRenderer>();
			this._lineRenderer.shadowCastingMode = ShadowCastingMode.Off;
			this._lineRenderer.receiveShadows = false;
			this.SetVertexCount();
			this._lineRenderer.startColor = this.startColor;
			this._lineRenderer.endColor = this.endColor;
			this._lineRenderer.startWidth = this.lineWidthStart;
			this._lineRenderer.endWidth = this.lineWidthEnd;
			this._lineRenderer.material = this.lineMaterial;
			this._lineRenderer.useWorldSpace = false;
			if (this.handleNoMoreDataInStart)
			{
				this.HandleNoMoreData();
			}
		}

		// Token: 0x06002977 RID: 10615 RVA: 0x000FCB4D File Offset: 0x000FAD4D
		protected virtual void SetVertexCount()
		{
			this._lineRenderer.positionCount = this._data.Length;
		}

		// Token: 0x06002978 RID: 10616 RVA: 0x000FCB64 File Offset: 0x000FAD64
		protected override void HandleAudioDataUpdate()
		{
			int num = this._data.Length;
			for (int i = 0; i < num; i++)
			{
				this._lineRenderer.SetPosition(i, new Vector3((float)i * this.xFactor, this._data[i] * this.yFactor, 0f));
			}
		}

		// Token: 0x06002979 RID: 10617 RVA: 0x000FCBB4 File Offset: 0x000FADB4
		protected override void HandleNoMoreData()
		{
			int num = this._data.Length;
			for (int i = 0; i < num; i++)
			{
				this._lineRenderer.SetPosition(i, new Vector3((float)i * this.xFactor, 0f, 0f));
			}
		}

		// Token: 0x04001C67 RID: 7271
		public Color startColor;

		// Token: 0x04001C68 RID: 7272
		public Color endColor;

		// Token: 0x04001C69 RID: 7273
		public float lineWidthStart = 1f;

		// Token: 0x04001C6A RID: 7274
		public float lineWidthEnd = 1f;

		// Token: 0x04001C6B RID: 7275
		public float xFactor = 0.01f;

		// Token: 0x04001C6C RID: 7276
		public float yFactor = 5f;

		// Token: 0x04001C6D RID: 7277
		public Material lineMaterial;

		// Token: 0x04001C6E RID: 7278
		public bool handleNoMoreDataInStart;

		// Token: 0x04001C6F RID: 7279
		protected LineRenderer _lineRenderer;
	}
}
