using AstralFx.Systems;
using DynamicsImprovments.Common.Effects;
using DynamicsImprovments.Common.WeaponArts;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace DynamicsImprovments.Content.Projectiles
{
	/// <summary>
	/// The Daybreak's Apocalypse: one spear thrown with the air bending around it. Where it lands, ten
	/// more come down. ai[0] = item type.
	/// </summary>
	public class ApocalypseSpear : ModProjectile
	{
		private const int MinRain = 10;
		private const int MaxRain = 50;
		private const float RainSpeed = 24f;
		private const float RainSpread = 260f;
		private const float RainHeight = 900f;
		private const float RainDamageMultiplier = 0.7f;
		private const float SpriteScale = 1.4f;

		private static readonly Color Sun = new(255, 190, 70);

		private int ItemType => (int)Projectile.ai[0];

		/// <summary>How long the throw was wound up for, from 0 to 1.</summary>
		private float Charge => MathHelper.Clamp(Projectile.ai[2], 0f, 1f);

		private int RainCount => (int)MathHelper.Lerp(MinRain, MaxRain, Charge);

		public override string Texture => $"Terraria/Images/Item_{ItemID.DayBreak}";

		public override void SetDefaults()
		{
			Projectile.width = 20;
			Projectile.height = 20;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = 3;
			Projectile.tileCollide = true;
			Projectile.ignoreWater = true;
			Projectile.timeLeft = 300;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI()
		{
			Projectile.rotation = Projectile.velocity.ToRotation();
			Projectile.velocity.Y = MathHelper.Min(Projectile.velocity.Y + 0.15f, 20f);

			Lighting.AddLight(Projectile.Center, Sun.ToVector3() * 0.8f);

			if (Main.dedServ)
			{
				return;
			}

			// A light wobble in the air around the spear, not a screen-wide warp.
			DistortionSystem.Add(Projectile.Center, 70f, 0.2f, DistortionKind.Heat, 0f, Sun, 0.1f);

			if (Main.rand.NextBool(2))
			{
				Dust flame = Dust.NewDustPerfect(Projectile.Center, DustID.SolarFlare, -Projectile.velocity * 0.1f, 0, default, 1.4f);
				flame.noGravity = true;
			}
		}

		public override bool OnTileCollide(Vector2 oldVelocity)
		{
			CallRain(Projectile.Center);
			return true;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => CallRain(target.Center);

		/// <summary>Ten more spears, straight down onto the spot it struck.</summary>
		private void CallRain(Vector2 at)
		{
			if (Projectile.owner != Main.myPlayer || Projectile.ai[1] == 1f)
			{
				return;
			}

			Projectile.ai[1] = 1f;
			SoundEngine.PlaySound(SoundID.Item60 with { Pitch = -0.3f }, at);

			int spear = ContentSamples.ItemsByType.TryGetValue(ItemType, out Item sample) && sample.shoot > ProjectileID.None
				? sample.shoot
				: ProjectileID.Daybreak;

			// They come down one after another, and there are more of them the longer it was held.
			Projectile.NewProjectile(Projectile.GetSource_FromThis(), at, Vector2.Zero,
				ModContent.ProjectileType<SpearRain>(), (int)(Projectile.damage * RainDamageMultiplier),
				Projectile.knockBack, Projectile.owner, spear, RainCount);
		}

		public override bool PreDraw(ref Color lightColor)
		{
			// The weapon's own spear, pointing the way it flies.
			WeaponSprite sprite = WeaponSprite.Shot(ItemType, -MathHelper.PiOver2);

			ArtTextures.DrawGlow(Projectile.Center, Sun * 0.6f, sprite.Length * 1.6f);
			sprite.DrawCentered(Projectile.Center, Projectile.velocity.ToRotation(), false, Color.White, SpriteScale * (1f + 0.5f * Charge));

			return false;
		}
	}
}
