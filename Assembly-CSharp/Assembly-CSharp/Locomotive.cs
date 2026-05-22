using System;
using UnityEngine;

// Token: 0x0200015B RID: 347
public class Locomotive : Railcar
{
	// Token: 0x06000F81 RID: 3969 RVA: 0x00059491 File Offset: 0x00057691
	public Locomotive(Train train, int id)
		: base(train, id)
	{
	}

	// Token: 0x06000F82 RID: 3970 RVA: 0x0005949B File Offset: 0x0005769B
	public Locomotive(Train train, RailcarArchive archive)
		: base(train, archive)
	{
	}

	// Token: 0x06000F83 RID: 3971 RVA: 0x000594A5 File Offset: 0x000576A5
	public override void Update(TimeInterval time)
	{
		base.Update(time);
	}

	// Token: 0x06000F84 RID: 3972 RVA: 0x000594B0 File Offset: 0x000576B0
	public void UpdateSpeed(TimeInterval time, float maxSpeed, float distanceToNextStop)
	{
		if (distanceToNextStop > 0f)
		{
			float num = this.speed * this.speed / (2f * distanceToNextStop);
			if (num >= base.Train.Definition.Deceleration)
			{
				this.speed -= Mathf.Max(base.Train.Definition.Deceleration, num) * time.ScaledDelta;
				this.speed = Mathf.Max(this.speed, 0f);
				return;
			}
		}
		if (maxSpeed < this.speed)
		{
			this.speed -= base.Train.Definition.Deceleration * time.ScaledDelta;
			this.speed = Mathf.Max(this.speed, maxSpeed);
			return;
		}
		this.speed += base.Train.Definition.Acceleration * time.ScaledDelta;
		this.speed = Mathf.Min(this.speed, base.Train.Definition.Speed);
	}

	// Token: 0x06000F85 RID: 3973 RVA: 0x000595B4 File Offset: 0x000577B4
	public void Stop()
	{
		this.speed = 0f;
	}

	// Token: 0x1700045A RID: 1114
	// (get) Token: 0x06000F86 RID: 3974 RVA: 0x000595C1 File Offset: 0x000577C1
	// (set) Token: 0x06000F87 RID: 3975 RVA: 0x000595C9 File Offset: 0x000577C9
	public float Speed
	{
		get
		{
			return this.speed;
		}
		set
		{
			this.speed = value;
		}
	}

	// Token: 0x1700045B RID: 1115
	// (get) Token: 0x06000F88 RID: 3976 RVA: 0x000595D2 File Offset: 0x000577D2
	public float StoppingDistance
	{
		get
		{
			return this.GetBrakingDistance(0f);
		}
	}

	// Token: 0x06000F89 RID: 3977 RVA: 0x000595DF File Offset: 0x000577DF
	public float GetBrakingDistance(float speed)
	{
		if (this.speed <= speed)
		{
			return 0f;
		}
		return (speed * speed - this.speed * this.speed) / (2f * -base.Train.Definition.Deceleration);
	}

	// Token: 0x1700045C RID: 1116
	// (get) Token: 0x06000F8A RID: 3978 RVA: 0x00059619 File Offset: 0x00057819
	public override AssetType AssetType
	{
		get
		{
			return base.Train.Definition.Type;
		}
	}

	// Token: 0x06000F8B RID: 3979 RVA: 0x0005962C File Offset: 0x0005782C
	protected override void HandleStateChanged(RailcarState newState)
	{
		if (base.Train == null)
		{
			return;
		}
		if (newState == RailcarState.MOTHBALLED)
		{
			base.Train.CancelAllReservations();
		}
		for (int i = 1; i < base.Train.RailcarCount; i++)
		{
			Railcar railcar = base.Train.GetRailcar(i);
			if (railcar.LinkedRailcar == null)
			{
				if (newState == RailcarState.ACTIVE)
				{
					if (railcar.State == RailcarState.PENDING || railcar.State == RailcarState.MOTHBALLED)
					{
						railcar.State = RailcarState.ACTIVE;
					}
				}
				else if (newState == RailcarState.MOTHBALLED && railcar.State == RailcarState.ACTIVE)
				{
					railcar.State = RailcarState.MOTHBALLED;
				}
			}
		}
	}

	// Token: 0x0400085A RID: 2138
	private float speed;
}
