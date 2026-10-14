using DynamicsImprovments.Common.WeaponArts;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace DynamicsImprovments.Content.Projectiles
{
	/// <summary>
	/// The Katana's Iaijutsu: the player blinks forward in short hops, untouchable while doing it, and
	/// every hop leaves a <see cref="PhantomSlash"/> behind. The marks do the cutting, not the blade.
	/// </summary>
	public class KatanaIai : HeldArtProjectile
	{
		private const int Windup = 3;
		private const int Hops = 6;
		private const int HopTime = 2;
		private const float HopDistance = 58f;
		private const int Recovery = 12;

		// Cuts lean alternately, so the trail reads as a flurry instead of a fence.
		private static readonly float[] Tilts = { 0.9f, -0.75f, 0.6f, -0.9f, 0.75f, -0.6f };

		// Angles for a player facing right (0 = forward, negative = up); mirrored when facing left.
		private const float SheathedAngle = 2.5f;
		private const float CutAngle = -0.25f;

		private int DashStart => Windup;

		private int DashEnd => Windup + Hops * HopTime;

		public override int Duration => DashEnd + Recovery;

		private bool Dashing => Timer > DashStart && Timer <= DashEnd;

		// The draw rises across the body; mirror the sprite so the edge leads.
		protected override bool FlipSprite => AimDirection == 1;

		// The blade itself never connects: the marks left behind carry the damage.
		public override bool? CanDamage() => false;

		private float AngleAt(float time)
		{
			float t = MathHelper.Clamp((time - DashStart) / 4f, 0f, 1f);
			float angle = MathHelper.Lerp(SheathedAngle, CutAngle, 1f - (1f - t) * (1f - t) * (1f - t));

			return AimDirection == 1 ? angle : MathHelper.Pi - angle;
		}

		protected override void UpdateBlade()
		{
			BladeAngle = AngleAt(Timer);
			Handle = HandPosition;

			if (Timer == DashStart + 1)
			{
				SoundEngine.PlaySound(SoundID.Item1 with { Pitch = 0.5f }, Owner.Center);
			}

			if (!Dashing)
			{
				return;
			}

			if (!IsPhantom)
			{
				// Untouchable mid-dash, so passing straight through enemies costs nothing.
				Owner.immune = true;
				Owner.immuneTime = System.Math.Max(Owner.immuneTime, 6);
				Owner.velocity = Vector2.Zero;
				Owner.fallStart = (int)(Owner.position.Y / 16f);
			}

			if ((int)(Timer - DashStart - 1) % HopTime == 0)
			{
				Hop((int)(Timer - DashStart - 1) / HopTime);
			}
		}

		/// <summary>One blink forward, leaving a cut hanging where the player just was.</summary>
		private void Hop(int index)
		{
			Vector2 direction = AimAngle.ToRotationVector2();
			Vector2 from = HandPosition;

			if (IsPhantom)
			{
				// The clone blinks on its own, leaving the player where they stand.
				MovePhantom(direction * HopDistance);
			}

			if (Projectile.owner == Main.myPlayer)
			{
				if (!IsPhantom)
				{
					Vector2 destination = Owner.position + direction * HopDistance;

					// Blink only as far as there is room; a wall ends the dash right there.
					if (Collision.SolidCollision(destination, Owner.width, Owner.height))
					{
						Timer = DashEnd;
					}
					else
					{
						Owner.position = destination;
					}
				}

				Vector2 middle = (from + HandPosition) * 0.5f;
				float tilt = Tilts[index % Tilts.Length] * AimDirection;

				Projectile.NewProjectile(Projectile.GetSource_FromThis(), middle, Vector2.Zero,
					ModContent.ProjectileType<PhantomSlash>(), Projectile.damage, Projectile.knockBack,
					Projectile.owner, 1f, AimAngle + tilt);
			}

			SoundEngine.PlaySound(SoundID.Item71 with { Pitch = 0.4f, Volume = 0.5f }, from);

			if (Main.dedServ)
			{
				return;
			}

			// A streak of afterimages along the hop.
			for (int i = 0; i < 10; i++)
			{
				Vector2 position = Vector2.Lerp(from, HandPosition, i / 10f);
				Dust ghost = Dust.NewDustPerfect(position, DustID.SilverCoin, Vector2.Zero, 150, default, 1.2f);
				ghost.noGravity = true;
				ghost.velocity = direction * 0.5f;
			}
		}

		protected override void DrawAfterimages(WeaponSprite sprite, Color color)
		{
			DrawSwingTrail(sprite, color, AngleAt, DashStart);
		}
	}
}
