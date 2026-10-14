using DynamicsImprovments.Common.WeaponArts;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace DynamicsImprovments.Content.Projectiles
{
	/// <summary>
	/// Mad Attack: the Scourge is hurled straight down and bursts into fifteen javelins instead of the
	/// usual three. ai[0] = item type.
	/// </summary>
	public class MadScourge : ModProjectile
	{
		private const int Splinters = 15;
		private const float SplinterSpeed = 13f;
		private const float SplinterDamageMultiplier = 0.5f;
		private const float Gravity = 0.3f;

		private int ItemType => (int)Projectile.ai[0];

		public override string Texture => $"Terraria/Images/Item_{ItemID.ScourgeoftheCorruptor}";

		public override void SetDefaults()
		{
			Projectile.width = 18;
			Projectile.height = 18;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = 2;
			Projectile.timeLeft = 180;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI()
		{
			Projectile.velocity.Y = MathHelper.Min(Projectile.velocity.Y + Gravity, 22f);
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4;

			Lighting.AddLight(Projectile.Center, 0.35f, 0.15f, 0.45f);

			if (!Main.dedServ && Main.rand.NextBool(2))
			{
				Dust trail = Dust.NewDustPerfect(Projectile.Center, DustID.CorruptGibs, -Projectile.velocity * 0.15f, 100, default, 1.2f);
				trail.noGravity = true;
			}
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => Burst();

		public override bool OnTileCollide(Vector2 oldVelocity)
		{
			Burst();
			return true;
		}

		public override void OnKill(int timeLeft) => Burst();

		/// <summary>The swarm it breaks into, once per projectile.</summary>
		private void Burst()
		{
			if (Projectile.owner != Main.myPlayer || Projectile.ai[1] == 1f)
			{
				return;
			}

			Projectile.ai[1] = 1f;
			SoundEngine.PlaySound(SoundID.NPCDeath13 with { Pitch = 0.3f }, Projectile.Center);

			// The swarm is the weapon's own projectile, so it keeps whatever the Scourge normally throws.
			int splinter = ContentSamples.ItemsByType.TryGetValue(ItemType, out Item sample) && sample.shoot > ProjectileID.None
				? sample.shoot
				: ProjectileID.None;

			if (splinter <= ProjectileID.None)
			{
				return;
			}

			for (int i = 0; i < Splinters; i++)
			{
				Vector2 velocity = (MathHelper.TwoPi * i / Splinters).ToRotationVector2() * SplinterSpeed * Main.rand.NextFloat(0.7f, 1.1f);

				Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, velocity,
					splinter, (int)(Projectile.damage * SplinterDamageMultiplier),
					Projectile.knockBack, Projectile.owner);
			}
		}

		public override bool PreDraw(ref Color lightColor)
		{
			// The javelin the weapon actually throws.
			WeaponSprite.Shot(ItemType, -MathHelper.PiOver4)
				.DrawCentered(Projectile.Center, Projectile.velocity.ToRotation(), System.MathF.Cos(Projectile.rotation) < 0f, Projectile.GetAlpha(lightColor), Projectile.scale);

			return false;
		}
	}
}
