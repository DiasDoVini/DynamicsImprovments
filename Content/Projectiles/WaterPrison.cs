using DynamicsImprovments.Common.Effects;
using DynamicsImprovments.Common.WeaponArts;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace DynamicsImprovments.Content.Projectiles
{
	/// <summary>
	/// The bubble the Flairon traps an enemy in: it sits on its prisoner, holds it still and keeps
	/// grinding away at it. ai[0] = the enemy it holds, plus one.
	/// </summary>
	public class WaterPrison : ModProjectile
	{
		private const int Lifetime = 26;
		private const float Radius = 60f;

		private static readonly Color Water = new(90, 180, 255);
		private static readonly Color Foam = new(225, 245, 255);

		private int Prisoner => (int)Projectile.ai[0] - 1;

		private int Age => Lifetime - Projectile.timeLeft;

		public override string Texture => $"Terraria/Images/Item_{ItemID.Flairon}";

		public override void SetDefaults()
		{
			Projectile.width = (int)Radius;
			Projectile.height = (int)Radius;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.timeLeft = Lifetime;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 12;
		}

		public override void AI()
		{
			Projectile.velocity = Vector2.Zero;

			if (Prisoner >= 0 && Prisoner < Main.maxNPCs && Main.npc[Prisoner].active)
			{
				Projectile.Center = Main.npc[Prisoner].Center;
			}

			Projectile.Opacity = Utils.GetLerpValue(0f, 4f, Age, true) * Utils.GetLerpValue(0f, 8f, Projectile.timeLeft, true);
			Lighting.AddLight(Projectile.Center, Water.ToVector3() * 0.4f * Projectile.Opacity);

			if (Main.dedServ || !Main.rand.NextBool(2))
			{
				return;
			}

			float angle = Main.rand.NextFloat(MathHelper.TwoPi);
			Vector2 position = Projectile.Center + angle.ToRotationVector2() * Radius * Main.rand.NextFloat(0.5f, 1f);
			Dust bubble = Dust.NewDustPerfect(position, DustID.BubbleBurst_Blue, (angle + MathHelper.PiOver2).ToRotationVector2() * 2f, 120, default, 0.9f);
			bubble.noGravity = true;
		}

		public override bool PreDraw(ref Color lightColor)
		{
			float opacity = Projectile.Opacity;
			float wobble = 1f + 0.06f * System.MathF.Sin(Age * 0.4f);

			ArtTextures.DrawGlow(Projectile.Center, Water * (0.35f * opacity), Radius * 2.2f * wobble);

			// The weapon's own bubble, blown up to hold an enemy.
			WeaponSprite.Projectile(ProjectileID.FlaironBubble, 0f)
				.DrawCentered(Projectile.Center, 0f, false, Foam * opacity, Radius * 2f * wobble / 20f);

			return false;
		}
	}
}
