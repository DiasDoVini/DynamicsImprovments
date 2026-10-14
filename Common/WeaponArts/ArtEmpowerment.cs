using System;
using DynamicsImprovments.Common.Freeze;
using DynamicsImprovments.Content.Buffs;
using DynamicsImprovments.Content.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace DynamicsImprovments.Common.WeaponArts
{
	/// <summary>
	/// Extras an art hands to a shot it spawns: a bigger body, longer debuffs, a finishing blow
	/// against the wounded, or nails that pin. Set on the owning client, where hits are worked out.
	/// </summary>
	public class ArtEmpowerment : GlobalProjectile
	{
		public override bool InstancePerEntity => true;

		/// <summary>Stretches the debuffs the hit leaves behind.</summary>
		public float DebuffMultiplier;

		/// <summary>Extra damage against enemies already below half their life.</summary>
		public float ExecutionBonus;

		/// <summary>Ticks the enemy is pinned where it stands.</summary>
		public int PinTime;

		/// <summary>What the shot leaves on the ground when it hits nothing, for the Coin Gun's art.</summary>
		public int RefundItem;

		/// <summary>Ticks the enemy is frozen solid where it stands.</summary>
		public int FreezeTime;

		/// <summary>How many more enemies the shot bounces on to after a hit.</summary>
		public int ChainJumps;

		/// <summary>Traps laid as one line: when any of them goes off, they all do.</summary>
		public int ChainGroup;

		/// <summary>A debuff the hit leaves behind, and how long it lasts.</summary>
		public int BuffOnHit;

		public int BuffOnHitTime;

		/// <summary>How often the shot sets the ground under it alight; 0 for shots that leave nothing.</summary>
		public int ScorchInterval;

		// Counts up to the next pool of fire dropped behind.
		private int scorchTimer;

		// How far below a shot the art looks for a floor to set alight.
		private const int ScorchReach = 8;

		// How far a bouncing shot will look for its next target.
		private const float ChainRange = 420f;

		// Whether this shot ever found a target, so a miss can be picked back up.
		private bool hitSomething;

		// The debuffs an art is allowed to stretch: the ones ammo normally leaves behind.
		private static readonly int[] Stretchable =
		{
			BuffID.Poisoned, BuffID.Venom, BuffID.Ichor, BuffID.CursedInferno, BuffID.OnFire, BuffID.OnFire3,
			BuffID.Frostburn, BuffID.Frostburn2, BuffID.ShadowFlame, BuffID.Confused, BuffID.Slow, BuffID.Oiled,
			BuffID.BoneJavelin, BuffID.TentacleSpike,
		};

		public override void AI(Projectile projectile)
		{
			if (ScorchInterval <= 0 || projectile.owner != Main.myPlayer || ++scorchTimer < ScorchInterval)
			{
				return;
			}

			scorchTimer = 0;

			Scorch(projectile);
		}

		/// <summary>Drops a pool of fire on the floor under the shot, if there is one close below.</summary>
		private static void Scorch(Projectile projectile)
		{
			Point tile = projectile.Center.ToTileCoordinates();

			for (int step = 1; step < ScorchReach; step++)
			{
				if (!WorldGen.InWorld(tile.X, tile.Y + step, 5) || !WorldGen.SolidTile(tile.X, tile.Y + step))
				{
					continue;
				}

				Projectile.NewProjectile(projectile.GetSource_FromThis(),
					new Vector2(projectile.Center.X, (tile.Y + step) * 16f - 24f), Vector2.Zero,
					ModContent.ProjectileType<FlameCarpet>(), projectile.damage / 2, 0f, projectile.owner);

				return;
			}
		}

		public override void ModifyHitNPC(Projectile projectile, NPC target, ref NPC.HitModifiers modifiers)
		{
			if (ExecutionBonus > 0f && target.life * 2 < target.lifeMax)
			{
				modifiers.FinalDamage *= 1f + ExecutionBonus;
			}
		}

		public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone)
		{
			hitSomething = true;

			if (DebuffMultiplier > 1f)
			{
				StretchDebuffs(target);
			}

			if (PinTime > 0)
			{
				target.AddBuff(ModContent.BuffType<Pinned>(), PinTime);
			}

			if (FreezeTime > 0)
			{
				FreezeGlobalNPC.Freeze(target, FreezeTime);
			}

			if (BuffOnHit > 0)
			{
				target.AddBuff(BuffOnHit, BuffOnHitTime);
			}

			if (ChainJumps > 0)
			{
				JumpOn(projectile, target);
			}
		}

		/// <summary>Sends the shot on to the next enemy within reach, one jump poorer.</summary>
		private void JumpOn(Projectile projectile, NPC hit)
		{
			if (projectile.owner != Main.myPlayer)
			{
				return;
			}

			NPC next = null;
			float closest = ChainRange;

			foreach (NPC npc in Main.ActiveNPCs)
			{
				if (npc.whoAmI == hit.whoAmI || npc.friendly || npc.dontTakeDamage)
				{
					continue;
				}

				float distance = Vector2.Distance(npc.Center, hit.Center);

				if (distance < closest)
				{
					closest = distance;
					next = npc;
				}
			}

			if (next == null)
			{
				return;
			}

			Vector2 velocity = (next.Center - hit.Center).SafeNormalize(Vector2.UnitX) * projectile.velocity.Length();

			int index = Projectile.NewProjectile(projectile.GetSource_FromThis(), hit.Center, velocity,
				projectile.type, projectile.damage, projectile.knockBack, projectile.owner);

			Empower(index, chainJumps: ChainJumps - 1);
		}

		/// <summary>One of the line went off, so the rest of the line goes off with it.</summary>
		private void SetOffGroup(Projectile source)
		{
			int group = ChainGroup;

			// Cleared first, so the blast does not come back around to this one.
			ChainGroup = 0;

			foreach (Projectile other in Main.ActiveProjectiles)
			{
				if (other.whoAmI == source.whoAmI || other.owner != source.owner || other.type != source.type)
				{
					continue;
				}

				ArtEmpowerment art = other.GetGlobalProjectile<ArtEmpowerment>();

				if (art.ChainGroup == group)
				{
					art.ChainGroup = 0;
					other.Kill();
				}
			}
		}

		public override void OnKill(Projectile projectile, int timeLeft)
		{
			// A shot that found nobody is still lying there to be picked up.
			if (RefundItem > ItemID.None && !hitSomething && projectile.owner == Main.myPlayer)
			{
				Item.NewItem(projectile.GetSource_DropAsItem(), projectile.Hitbox, RefundItem);
			}

			if (ChainGroup > 0 && projectile.owner == Main.myPlayer)
			{
				SetOffGroup(projectile);
			}
		}

		/// <summary>Puts every debuff the shot just applied back on, lasting several times longer.</summary>
		private void StretchDebuffs(NPC target)
		{
			for (int i = 0; i < NPC.maxBuffs; i++)
			{
				int type = target.buffType[i];

				if (target.buffTime[i] > 0 && Array.IndexOf(Stretchable, type) >= 0)
				{
					target.AddBuff(type, (int)(target.buffTime[i] * DebuffMultiplier));
				}
			}
		}

		/// <summary>
		/// Hands a freshly spawned shot the art's extras. Growing it moves the hitbox too, so a
		/// charged round really is harder to miss with.
		/// </summary>
		public static Projectile Empower(int index, float scale = 1f, float debuffMultiplier = 0f,
			float executionBonus = 0f, int pinTime = 0, int extraPierce = 0, int refundItem = ItemID.None,
			int freezeTime = 0, int chainJumps = 0, int chainGroup = 0, int buffOnHit = 0, int buffOnHitTime = 0,
			int scorchInterval = 0)
		{
			if (index < 0 || index >= Main.maxProjectiles)
			{
				return null;
			}

			Projectile projectile = Main.projectile[index];

			if (scale != 1f)
			{
				Vector2 center = projectile.Center;

				projectile.scale *= scale;
				projectile.width = Math.Max(1, (int)(projectile.width * scale));
				projectile.height = Math.Max(1, (int)(projectile.height * scale));
				projectile.Center = center;
			}

			// Only shots with a pierce budget get more; the ones that pierce forever already do.
			if (extraPierce > 0 && projectile.penetrate > 0)
			{
				projectile.penetrate += extraPierce;
			}

			ArtEmpowerment art = projectile.GetGlobalProjectile<ArtEmpowerment>();

			art.DebuffMultiplier = debuffMultiplier;
			art.ExecutionBonus = executionBonus;
			art.PinTime = pinTime;
			art.RefundItem = refundItem;
			art.FreezeTime = freezeTime;
			art.ChainJumps = chainJumps;
			art.ChainGroup = chainGroup;
			art.BuffOnHit = buffOnHit;
			art.BuffOnHitTime = buffOnHitTime;
			art.ScorchInterval = scorchInterval;

			projectile.netUpdate = true;

			return projectile;
		}
	}
}
