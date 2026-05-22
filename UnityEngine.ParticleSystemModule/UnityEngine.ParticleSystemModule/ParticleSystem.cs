using System;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000002 RID: 2
	[NativeHeader("Modules/ParticleSystem/ParticleSystem.h")]
	[NativeHeader("Modules/ParticleSystem/ScriptBindings/ParticleSystemModulesScriptBindings.h")]
	[NativeHeader("Modules/ParticleSystem/ScriptBindings/ParticleSystemScriptBindings.h")]
	[NativeHeader("ParticleSystemScriptingClasses.h")]
	[NativeHeader("Modules/ParticleSystem/ParticleSystem.h")]
	[NativeHeader("Modules/ParticleSystem/ParticleSystemGeometryJob.h")]
	[NativeHeader("Modules/ParticleSystem/ScriptBindings/ParticleSystemScriptBindings.h")]
	[RequireComponent(typeof(Transform))]
	[NativeHeader("ParticleSystemScriptingClasses.h")]
	[UsedByNativeCode]
	public sealed class ParticleSystem : Component
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		[Obsolete("Emit with specific parameters is deprecated. Pass a ParticleSystem.EmitParams parameter instead, which allows you to override some/all of the emission properties", false)]
		public void Emit(Vector3 position, Vector3 velocity, float size, float lifetime, Color32 color)
		{
			ParticleSystem.Particle particle = default(ParticleSystem.Particle);
			particle.position = position;
			particle.velocity = velocity;
			particle.lifetime = lifetime;
			particle.startLifetime = lifetime;
			particle.startSize = size;
			particle.rotation3D = Vector3.zero;
			particle.angularVelocity3D = Vector3.zero;
			particle.startColor = color;
			particle.randomSeed = 5U;
			this.EmitOld_Internal(ref particle);
		}

		// Token: 0x06000002 RID: 2 RVA: 0x000020CB File Offset: 0x000002CB
		[Obsolete("Emit with a single particle structure is deprecated. Pass a ParticleSystem.EmitParams parameter instead, which allows you to override some/all of the emission properties", false)]
		public void Emit(ParticleSystem.Particle particle)
		{
			this.EmitOld_Internal(ref particle);
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000020D7 File Offset: 0x000002D7
		[RequiredByNativeCode]
		public void Emit(int count)
		{
			this.Emit_Internal(count);
		}

		// Token: 0x06000004 RID: 4
		[NativeName("SyncJobs()->Emit")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void Emit_Internal(int count);

		// Token: 0x06000005 RID: 5 RVA: 0x000020E2 File Offset: 0x000002E2
		[NativeName("SyncJobs()->EmitParticlesExternal")]
		public void Emit(ParticleSystem.EmitParams emitParams, int count)
		{
			this.Emit_Injected(ref emitParams, count);
		}

		// Token: 0x06000006 RID: 6
		[NativeName("SyncJobs()->EmitParticleExternal")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void EmitOld_Internal(ref ParticleSystem.Particle particle);

		// Token: 0x06000007 RID: 7
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void Emit_Injected(ref ParticleSystem.EmitParams emitParams, int count);

		// Token: 0x02000003 RID: 3
		[RequiredByNativeCode("particleSystemParticle", Optional = true)]
		public struct Particle
		{
			// Token: 0x17000001 RID: 1
			// (set) Token: 0x06000008 RID: 8 RVA: 0x000020ED File Offset: 0x000002ED
			[Obsolete("Please use Particle.remainingLifetime instead. (UnityUpgradable) -> UnityEngine.ParticleSystem/Particle.remainingLifetime", false)]
			public float lifetime
			{
				set
				{
					this.remainingLifetime = value;
				}
			}

			// Token: 0x17000002 RID: 2
			// (set) Token: 0x06000009 RID: 9 RVA: 0x000020F8 File Offset: 0x000002F8
			public Vector3 position
			{
				set
				{
					this.m_Position = value;
				}
			}

			// Token: 0x17000003 RID: 3
			// (set) Token: 0x0600000A RID: 10 RVA: 0x00002102 File Offset: 0x00000302
			public Vector3 velocity
			{
				set
				{
					this.m_Velocity = value;
				}
			}

			// Token: 0x17000004 RID: 4
			// (set) Token: 0x0600000B RID: 11 RVA: 0x0000210C File Offset: 0x0000030C
			public float remainingLifetime
			{
				set
				{
					this.m_Lifetime = value;
				}
			}

			// Token: 0x17000005 RID: 5
			// (set) Token: 0x0600000C RID: 12 RVA: 0x00002116 File Offset: 0x00000316
			public float startLifetime
			{
				set
				{
					this.m_StartLifetime = value;
				}
			}

			// Token: 0x17000006 RID: 6
			// (set) Token: 0x0600000D RID: 13 RVA: 0x00002120 File Offset: 0x00000320
			public Color32 startColor
			{
				set
				{
					this.m_StartColor = value;
				}
			}

			// Token: 0x17000007 RID: 7
			// (set) Token: 0x0600000E RID: 14 RVA: 0x0000212A File Offset: 0x0000032A
			public uint randomSeed
			{
				set
				{
					this.m_RandomSeed = value;
				}
			}

			// Token: 0x17000008 RID: 8
			// (set) Token: 0x0600000F RID: 15 RVA: 0x00002134 File Offset: 0x00000334
			public float startSize
			{
				set
				{
					this.m_StartSize = new Vector3(value, value, value);
				}
			}

			// Token: 0x17000009 RID: 9
			// (set) Token: 0x06000010 RID: 16 RVA: 0x00002145 File Offset: 0x00000345
			public Vector3 rotation3D
			{
				set
				{
					this.m_Rotation = value * 0.017453292f;
					this.m_Flags |= 2U;
				}
			}

			// Token: 0x1700000A RID: 10
			// (set) Token: 0x06000011 RID: 17 RVA: 0x00002167 File Offset: 0x00000367
			public Vector3 angularVelocity3D
			{
				set
				{
					this.m_AngularVelocity = value * 0.017453292f;
					this.m_Flags |= 2U;
				}
			}

			// Token: 0x04000001 RID: 1
			private Vector3 m_Position;

			// Token: 0x04000002 RID: 2
			private Vector3 m_Velocity;

			// Token: 0x04000003 RID: 3
			private Vector3 m_AnimatedVelocity;

			// Token: 0x04000004 RID: 4
			private Vector3 m_InitialVelocity;

			// Token: 0x04000005 RID: 5
			private Vector3 m_AxisOfRotation;

			// Token: 0x04000006 RID: 6
			private Vector3 m_Rotation;

			// Token: 0x04000007 RID: 7
			private Vector3 m_AngularVelocity;

			// Token: 0x04000008 RID: 8
			private Vector3 m_StartSize;

			// Token: 0x04000009 RID: 9
			private Color32 m_StartColor;

			// Token: 0x0400000A RID: 10
			private uint m_RandomSeed;

			// Token: 0x0400000B RID: 11
			private uint m_ParentRandomSeed;

			// Token: 0x0400000C RID: 12
			private float m_Lifetime;

			// Token: 0x0400000D RID: 13
			private float m_StartLifetime;

			// Token: 0x0400000E RID: 14
			private int m_MeshIndex;

			// Token: 0x0400000F RID: 15
			private float m_EmitAccumulator0;

			// Token: 0x04000010 RID: 16
			private float m_EmitAccumulator1;

			// Token: 0x04000011 RID: 17
			private uint m_Flags;
		}

		// Token: 0x02000004 RID: 4
		public struct EmitParams
		{
			// Token: 0x04000012 RID: 18
			[NativeName("particle")]
			private ParticleSystem.Particle m_Particle;

			// Token: 0x04000013 RID: 19
			[NativeName("positionSet")]
			private bool m_PositionSet;

			// Token: 0x04000014 RID: 20
			[NativeName("velocitySet")]
			private bool m_VelocitySet;

			// Token: 0x04000015 RID: 21
			[NativeName("axisOfRotationSet")]
			private bool m_AxisOfRotationSet;

			// Token: 0x04000016 RID: 22
			[NativeName("rotationSet")]
			private bool m_RotationSet;

			// Token: 0x04000017 RID: 23
			[NativeName("rotationalSpeedSet")]
			private bool m_AngularVelocitySet;

			// Token: 0x04000018 RID: 24
			[NativeName("startSizeSet")]
			private bool m_StartSizeSet;

			// Token: 0x04000019 RID: 25
			[NativeName("startColorSet")]
			private bool m_StartColorSet;

			// Token: 0x0400001A RID: 26
			[NativeName("randomSeedSet")]
			private bool m_RandomSeedSet;

			// Token: 0x0400001B RID: 27
			[NativeName("startLifetimeSet")]
			private bool m_StartLifetimeSet;

			// Token: 0x0400001C RID: 28
			[NativeName("meshIndexSet")]
			private bool m_MeshIndexSet;

			// Token: 0x0400001D RID: 29
			[NativeName("applyShapeToPosition")]
			private bool m_ApplyShapeToPosition;
		}
	}
}
