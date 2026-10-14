using DynamicsImprovments.Common.Effects;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace DynamicsImprovments.Content.Projectiles
{
	/// <summary>
	/// The whip art: a line thrown at the cursor. Light enemies are yanked to the player, heavy ones
	/// pull the player to them. ai[0] = item type, ai[1] = the enemy caught, plus one.
	/// </summary>
	public class LassoProjectile : ModProjectile
	{
		private const float Range = 420f;
		private const float PullSpeed = 16f;
		private const float HeavyThreshold = 0.1f;
		private const int HoldTime = 8;

		private static readonly Color Rope = new(220, 200, 150);

		private Player Owner => Main.player[Projectile.owner];

		private int Caught => (int)Projectile.ai[1] - 1;

		private ref float HoldTimer => ref Projectile.ai[2];

		public override string Texture => $"Terraria/Images/Item_{ItemID.BlandWhip}";

		public override void SetDefaults()
		{
			Projectile.width = 12;
			Projectile.height = 12;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.SummonMeleeSpeed;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.timeLeft = 60;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI()
		{
			if (Caught >= 0)
			{
				NPC target = Main.npc[Caught];

				if (!target.active || ++HoldTimer > HoldTime)
				{
					Projectile.Kill();
					return;
				}

				// Stays latched on while it pulls.
				Projectile.Center = target.Center;
				Projectile.velocity = Vector2.Zero;
				return;
			}

			// Nothing caught: fly out to the end of the rope, then snap back.
			if (Vector2.Distance(Projectile.Center, Owner.MountedCenter) > Range)
			{
				Projectile.Kill();
			}
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
		{
			if (Caught >= 0)
			{
				return;
			}

			Projectile.ai[1] = target.whoAmI + 1;
			Projectile.netUpdate = true;

			SoundEngine.PlaySound(SoundID.Item119 with { Pitch = 0.2f }, Projectile.Center);

			if (Projectile.owner != Main.myPlayer)
			{
				return;
			}

			Vector2 toPlayer = Owner.MountedCenter - target.Center;

			if (target.knockBackResist > HeavyThreshold)
			{
				// Light enough to reel in.
				target.velocity = toPlayer.SafeNormalize(Vector2.UnitY) * PullSpeed * target.knockBackResist;
				target.netUpdate = true;
			}
			else
			{
				// Too heavy: the player goes to it instead.
				Owner.velocity = -toPlayer.SafeNormalize(Vector2.UnitY) * PullSpeed;
				Owner.fallStart = (int)(Owner.position.Y / 16f);
			}
		}

		public override bool PreDraw(ref Color lightColor)
		{
			Vector2 hand = Owner.MountedCenter;
			Vector2 toHand = hand - Projectile.Center;

			ArtTextures.DrawBlade(Projectile.Center, toHand.ToRotation(), toHand.Length(), 5f, Rope * 0.8f);
			ArtTextures.DrawGlow(Projectile.Center, Rope, 26f);

			return false;
		}
	}
}
