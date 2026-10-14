using DynamicsImprovments.Common.Effects;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace DynamicsImprovments.Content.Projectiles
{
	/// <summary>
	/// Hallowe'en's wall of pumpkin fire, marching away from the player and burning what it passes.
	/// Its velocity says which way it goes.
	/// </summary>
	public class FireWall : ModProjectile
	{
		private const int Lifetime = 90;
		private const float Speed = 11f;
		private const float Height = 150f;
		private const float Thickness = 40f;

		private static readonly Color Flame = new(255, 150, 40);
		private static readonly Color Core = new(255, 235, 170);

		private int Age => Lifetime - Projectile.timeLeft;

		public override string Texture => $"Terraria/Images/Item_{ItemID.TheHorsemansBlade}";

		public override void SetDefaults()
		{
			Projectile.width = (int)Thickness;
			Projectile.height = (int)Height;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.timeLeft = Lifetime;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 20;
		}

		public override void AI()
		{
			Projectile.velocity = new Vector2(Speed * (Projectile.velocity.X < 0f ? -1f : 1f), 0f);
			Projectile.Opacity = Utils.GetLerpValue(0f, 6f, Age, true) * Utils.GetLerpValue(0f, 25f, Projectile.timeLeft, true);

			Lighting.AddLight(Projectile.Center, Flame.ToVector3() * Projectile.Opacity);

			if (Age == 1)
			{
				SoundEngine.PlaySound(SoundID.Item34 with { Pitch = -0.3f }, Projectile.Center);
			}

			if (Main.dedServ)
			{
				return;
			}

			for (int i = 0; i < 4; i++)
			{
				Vector2 position = Projectile.Center + new Vector2(Main.rand.NextFloat(-Thickness, Thickness) * 0.5f, Main.rand.NextFloat(-Height, Height) * 0.5f);
				Dust fire = Dust.NewDustPerfect(position, Main.rand.NextBool(3) ? DustID.Torch : DustID.Pumpkin,
					new Vector2(Projectile.velocity.X * 0.2f, Main.rand.NextFloat(-3f, -0.5f)), 100, default, 1.6f);
				fire.noGravity = true;
			}
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
		{
			target.AddBuff(BuffID.OnFire, 240);
		}

		public override bool PreDraw(ref Color lightColor)
		{
			float opacity = Projectile.Opacity;
			Vector2 bottom = Projectile.Bottom;

			ArtTextures.DrawBlade(bottom, -MathHelper.PiOver2, Height, Thickness * 2f, Flame * (0.5f * opacity));
			ArtTextures.DrawBlade(bottom, -MathHelper.PiOver2, Height, Thickness * 0.8f, Core * (0.7f * opacity));
			ArtTextures.DrawGlow(Projectile.Center, Flame * (0.4f * opacity), Height);

			return false;
		}
	}
}
