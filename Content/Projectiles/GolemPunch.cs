using DynamicsImprovments.Common.WeaponArts;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace DynamicsImprovments.Content.Projectiles
{
	/// <summary>
	/// One of Calidus's fists: it appears over the player, picks an enemy and slams into it once.
	/// ai[0] = which enemy it wants, plus one, ai[1] = the tick it starts moving on.
	/// </summary>
	public class GolemPunch : ModProjectile
	{
		private const int Lifetime = 90;
		private const float Speed = 26f;
		private const float Reach = 900f;

		private int Target => (int)Projectile.ai[0] - 1;

		private int Delay => (int)Projectile.ai[1];

		private int Age => Lifetime - Projectile.timeLeft;

		public override string Texture => $"Terraria/Images/Item_{ItemID.GolemFist}";

		public override void SetDefaults()
		{
			Projectile.width = 36;
			Projectile.height = 36;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = 1;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.timeLeft = Lifetime;
		}

		public override void AI()
		{
			// Hangs in the air for its turn, then drives at the enemy it was given.
			if (Age < Delay)
			{
				Projectile.velocity = Vector2.Zero;
				Projectile.Opacity = Utils.GetLerpValue(0f, 6f, Age, true);
				Projectile.rotation = MathHelper.PiOver4;
				return;
			}

			NPC target = Target >= 0 && Target < Main.maxNPCs ? Main.npc[Target] : null;

			if (target == null || !target.active)
			{
				target = ArtTargeting.Nearest(Projectile.Center, Reach, Projectile);
			}

			if (target != null)
			{
				Vector2 desired = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitY) * Speed;
				Projectile.velocity = Vector2.Lerp(Projectile.velocity, desired, 0.35f);
			}
			else if (Projectile.velocity == Vector2.Zero)
			{
				Projectile.velocity = Vector2.UnitY * Speed;
			}

			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4;
			Projectile.Opacity = Utils.GetLerpValue(0f, 10f, Projectile.timeLeft, true);

			Lighting.AddLight(Projectile.Center, 0.5f, 0.35f, 0.15f);

			if (!Main.dedServ && Main.rand.NextBool(2))
			{
				Dust ember = Dust.NewDustPerfect(Projectile.Center, DustID.Torch, -Projectile.velocity * 0.1f, 100, default, 1.2f);
				ember.noGravity = true;
			}
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
		{
			SoundEngine.PlaySound(SoundID.Item14 with { Pitch = 0.3f, Volume = 0.6f }, Projectile.Center);

			if (Main.dedServ)
			{
				return;
			}

			for (int i = 0; i < 14; i++)
			{
				Dust rubble = Dust.NewDustPerfect(target.Center, DustID.Stone, Main.rand.NextVector2Circular(5f, 5f), 0, default, 1.3f);
				rubble.noGravity = Main.rand.NextBool();
			}
		}

		public override bool PreDraw(ref Color lightColor)
		{
			// The fist the weapon actually punches with.
			WeaponSprite.Shot(ItemID.GolemFist, 0f)
				.DrawCentered(Projectile.Center, Projectile.rotation, false, Projectile.GetAlpha(lightColor), Projectile.scale);

			return false;
		}
	}
}
