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
	/// The Force: the phasesaber spins out, follows the cursor and bats away enemy shots, then comes
	/// back to hand. ai[0] = item type.
	/// </summary>
	public class ThrownSaber : ModProjectile
	{
		private const int FlightTime = 240; // 4 seconds out
		private const float Speed = 17f;
		private const float Turn = 0.14f;
		private const int DeflectableDamage = 80;
		private const float DeflectRange = 46f;

		private Player Owner => Main.player[Projectile.owner];

		private int ItemType => (int)Projectile.ai[0];

		private ref float Timer => ref Projectile.ai[1];

		private bool Returning => Timer > FlightTime;

		public override string Texture => $"Terraria/Images/Item_{ItemID.BluePhasesaber}";

		public override void SetDefaults()
		{
			Projectile.width = 30;
			Projectile.height = 30;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.timeLeft = FlightTime + 120;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 12;
		}

		public override void AI()
		{
			Timer++;
			Projectile.rotation += 0.6f;

			if (!Owner.active || Owner.dead)
			{
				Projectile.Kill();
				return;
			}

			// Out with the cursor, then home back to the hand.
			Vector2 destination = Returning ? Owner.MountedCenter : CursorTarget();
			Vector2 desired = (destination - Projectile.Center).SafeNormalize(Vector2.UnitX) * Speed;
			Projectile.velocity = Vector2.Lerp(Projectile.velocity, desired, Turn);

			if (Returning && Vector2.Distance(Projectile.Center, Owner.MountedCenter) < 36f)
			{
				SoundEngine.PlaySound(SoundID.Item7 with { Pitch = 0.4f }, Owner.Center);
				Projectile.Kill();
				return;
			}

			Deflect();
			Lighting.AddLight(Projectile.Center, 0.4f, 0.5f, 0.7f);

			if (!Main.dedServ && Main.rand.NextBool(2))
			{
				Dust hum = Dust.NewDustPerfect(Projectile.Center, DustID.MagicMirror, -Projectile.velocity * 0.1f, 120, default, 0.9f);
				hum.noGravity = true;
			}
		}

		/// <summary>The saber only follows the cursor for its owner; everyone else sees it fly by sync.</summary>
		private Vector2 CursorTarget()
		{
			return Projectile.owner == Main.myPlayer ? Main.MouseWorld : Projectile.Center + Projectile.velocity;
		}

		/// <summary>Batting enemy shots out of the air, the way the saber is supposed to.</summary>
		private void Deflect()
		{
			if (Projectile.owner != Main.myPlayer)
			{
				return;
			}

			foreach (Projectile other in Main.ActiveProjectiles)
			{
				if (!other.hostile || other.friendly || other.damage > DeflectableDamage
					|| Vector2.Distance(other.Center, Projectile.Center) > DeflectRange)
				{
					continue;
				}

				SoundEngine.PlaySound(SoundID.Item15 with { Pitch = 0.5f, Volume = 0.6f }, other.Center);

				if (!Main.dedServ)
				{
					for (int i = 0; i < 8; i++)
					{
						Dust.NewDustPerfect(other.Center, DustID.MagicMirror, Main.rand.NextVector2Circular(4f, 4f), 0, default, 1.1f).noGravity = true;
					}
				}

				other.Kill();
			}
		}

		public override bool PreDraw(ref Color lightColor)
		{
			WeaponSprite sprite = WeaponSprite.For(ItemType);
			Color color = Projectile.GetAlpha(lightColor);

			Vector2 handle = Projectile.Center - Projectile.rotation.ToRotationVector2() * (sprite.Length * 0.5f);

			ArtTextures.DrawGlow(Projectile.Center, new Color(120, 180, 255) * 0.5f, sprite.Length * 1.4f);
			sprite.Draw(handle, Projectile.rotation, false, color, Projectile.scale);

			return false;
		}
	}
}
