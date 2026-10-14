using DynamicsImprovments.Content.Buffs;
using DynamicsImprovments.Content.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace DynamicsImprovments.Common.WeaponArts
{
	/// <summary>Carries what the flare and the nails do to an enemy: a target painted on it, or its feet nailed down.</summary>
	public class ArtMarkGlobalNPC : GlobalNPC
	{
		private const float MarkedBonus = 0.25f;
		private const float PinnedSpeed = 0.25f;

		private const float LockPayback = 1f;
		private const int FlightTime = 90;
		private const float SlamReach = 900f;

		public override bool InstancePerEntity => true;

		// The Keybrand's lock: what this enemy takes while it holds is handed back when it turns.
		private int lockTime;
		private float locked;
		private int lockOwner = -1;

		// The Clubberfish's swing: where it was sent from, and what the landing is worth.
		private int flightTime;
		private int slamDamage;
		private int slamOwner = -1;
		private Vector2 flightStart;

		/// <summary>Starts counting everything this enemy takes, to give it back all at once.</summary>
		public static void Lock(NPC npc, int time, int owner)
		{
			ArtMarkGlobalNPC mark = npc.GetGlobalNPC<ArtMarkGlobalNPC>();

			mark.lockTime = time;
			mark.locked = 0f;
			mark.lockOwner = owner;
		}

		/// <summary>Sends the enemy flying, with the landing already paid for.</summary>
		public static void Launch(NPC npc, Vector2 velocity, int damage, int owner)
		{
			// A boss is not going anywhere, but it still gets shoved.
			npc.velocity = npc.boss || npc.knockBackResist <= 0f ? velocity * 0.15f : velocity;
			npc.netUpdate = true;

			ArtMarkGlobalNPC mark = npc.GetGlobalNPC<ArtMarkGlobalNPC>();

			mark.flightTime = FlightTime;
			mark.slamDamage = damage;
			mark.slamOwner = owner;
			mark.flightStart = npc.Center;
		}

		public override void OnHitByItem(NPC npc, Player player, Item item, NPC.HitInfo hit, int damageDone)
		{
			Store(player.whoAmI, damageDone);
		}

		public override void OnHitByProjectile(NPC npc, Projectile projectile, NPC.HitInfo hit, int damageDone)
		{
			Store(projectile.owner, damageDone);
		}

		private void Store(int owner, int damageDone)
		{
			if (lockTime > 0 && owner == lockOwner)
			{
				locked += damageDone;
			}
		}

		public override void PostAI(NPC npc)
		{
			if (lockTime > 0 && --lockTime == 0)
			{
				Unlock(npc);
			}

			if (flightTime > 0)
			{
				Fly(npc);
			}
		}

		/// <summary>The lock turns, and everything it was holding lands at once.</summary>
		private void Unlock(NPC npc)
		{
			if (locked >= 1f && lockOwner == Main.myPlayer)
			{
				Projectile.NewProjectile(Main.player[lockOwner].GetSource_Misc("WeaponArt"), npc.Center, Vector2.Zero,
					ModContent.ProjectileType<LightBurst>(), (int)(locked * LockPayback), 0f, lockOwner, 90f);
			}

			locked = 0f;
			lockOwner = -1;
		}

		/// <summary>While it is in the air, whatever it meets on the way down is the second hit.</summary>
		private void Fly(NPC npc)
		{
			flightTime--;

			bool stopped = npc.collideX || npc.collideY || npc.velocity.Length() < 2f;

			if (!stopped && flightTime > 0)
			{
				return;
			}

			float flown = MathHelper.Clamp(Vector2.Distance(npc.Center, flightStart) / SlamReach, 0f, 1f);

			if (slamOwner == Main.myPlayer && flown > 0.1f)
			{
				// The further it flew, the harder the wall it found.
				Projectile.NewProjectile(Main.player[slamOwner].GetSource_Misc("WeaponArt"), npc.Center, Vector2.Zero,
					ModContent.ProjectileType<LightBurst>(), (int)(slamDamage * (0.5f + flown)), 0f, slamOwner, 110f, 1f);
			}

			flightTime = 0;
			slamOwner = -1;
		}

		public override void ModifyIncomingHit(NPC npc, ref NPC.HitModifiers modifiers)
		{
			if (npc.HasBuff(ModContent.BuffType<Marked>()))
			{
				modifiers.FinalDamage *= 1f + MarkedBonus;
			}

			// Shattered armour counts for nothing at all.
			if (npc.HasBuff(ModContent.BuffType<Sundered>()))
			{
				modifiers.ScalingArmorPenetration += 1f;
			}
		}

		public override void AI(NPC npc)
		{
			// Pinned enemies can still struggle, but they barely get anywhere.
			if (npc.HasBuff(ModContent.BuffType<Pinned>()) && !npc.boss)
			{
				npc.velocity *= PinnedSpeed;
			}
		}

		public override void DrawEffects(NPC npc, ref Color drawColor)
		{
			if (npc.HasBuff(ModContent.BuffType<Marked>()))
			{
				// The flare keeps burning on whatever it stuck to, so it is easy to pick out.
				drawColor = Color.Lerp(drawColor, new Color(255, 170, 60), 0.4f);
				Lighting.AddLight(npc.Center, 0.6f, 0.35f, 0.1f);

				if (Main.rand.NextBool(6))
				{
					Dust ember = Dust.NewDustDirect(npc.position, npc.width, npc.height, DustID.Torch,
						0f, -1f, 100, default, 1.1f);
					ember.noGravity = true;
				}
			}
		}
	}
}
