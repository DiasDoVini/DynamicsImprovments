using AstralFx.Graphics;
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
	/// The Zenith's Sword Brothers: the blades it was forged from gather around the player one by one,
	/// turn faster and faster, and fly off when the art key is let go. A rain of light swords follows.
	/// </summary>
	public class ZenithCircle : HeldArtProjectile
	{
		/// <summary>The blades the Zenith is made of, in the order they join the circle.</summary>
		public static readonly int[] Brothers =
		{
			ItemID.CopperShortsword,
			ItemID.EnchantedSword,
			ItemID.Starfury,
			ItemID.BladeofGrass,
			ItemID.FieryGreatsword,
			ItemID.NightsEdge,
			ItemID.Excalibur,
			ItemID.TrueExcalibur,
			ItemID.TrueNightsEdge,
			ItemID.TerraBlade,
			ItemID.Seedler,
			ItemID.InfluxWaver,
			ItemID.StarWrath,
			ItemID.Meowmere,
		};

		private const int SummonInterval = 4;
		private const int MaxTime = 600;
		private const int MinHoldTime = 6;
		private const float BladeDamageMultiplier = 0.5f;

		private int summoned;

		public override int Duration => MaxTime;

		public override bool? CanDamage() => false;

		protected override void UpdateBlade()
		{
			// The Zenith itself is held up while its brothers answer.
			BladeAngle = AimDirection == 1 ? -MathHelper.PiOver2 - 0.3f : MathHelper.Pi + MathHelper.PiOver2 + 0.3f;
			Handle = HandPosition;

			if (summoned < Brothers.Length && (int)Timer % SummonInterval == 1)
			{
				Summon(summoned++);
			}

			// They keep turning for as long as the key is held; letting go sends them all flying.
			if (Projectile.owner == Main.myPlayer && Timer >= MinHoldTime && !WeaponArtSystem.Current)
			{
				Release();
			}
		}

		public override bool PreDraw(ref Color lightColor)
		{
			base.PreDraw(ref lightColor);
			DrawOrbits();

			return false;
		}

		/// <summary>The three rings the blades run, crossing over the player like an atom's shells.</summary>
		private void DrawOrbits()
		{
			if (Main.dedServ)
			{
				return;
			}

			float opacity = MathHelper.Min(1f, Timer / 20f) * 0.5f;
			Vector2 center = Owner.Center - Main.screenPosition;

			for (int ring = 0; ring < ZenithBlade.Rings; ring++)
			{
				Color color = Main.hslToRgb(ring / (float)ZenithBlade.Rings, 0.5f, 0.75f) with { A = 0 };

				ProceduralTextures.DrawTilted(ProceduralTextures.PhotonRing, center, color * opacity,
					ZenithBlade.OrbitDiameter, ZenithBlade.Flatten, ZenithBlade.RingTilt(ring));
			}

			// The nucleus they all turn around.
			ArtTextures.DrawGlow(Owner.Center, new Color(255, 245, 210) * (0.5f * opacity * 2f), 120f);
		}

		private void Summon(int index)
		{
			SoundEngine.PlaySound(SoundID.Item9 with { Pitch = 0.2f + index * 0.03f, Volume = 0.5f }, Owner.Center);

			if (Projectile.owner != Main.myPlayer)
			{
				return;
			}

			Projectile.NewProjectile(Projectile.GetSource_FromThis(), Owner.Center, Vector2.Zero,
				ModContent.ProjectileType<ZenithBlade>(), (int)(Projectile.damage * BladeDamageMultiplier),
				Projectile.knockBack, Projectile.owner, Brothers[index], index);
		}

		/// <summary>Every blade breaks orbit at once, and the sky answers.</summary>
		private void Release()
		{
			Timer = Duration;

			foreach (Projectile blade in Main.ActiveProjectiles)
			{
				if (blade.owner == Projectile.owner && blade.type == ModContent.ProjectileType<ZenithBlade>())
				{
					blade.ai[2] = 1f;
					blade.netUpdate = true;
				}
			}

			SoundEngine.PlaySound(SoundID.Item60 with { Pitch = -0.2f }, Owner.Center);

			Projectile.NewProjectile(Projectile.GetSource_FromThis(), Owner.Center, Vector2.Zero,
				ModContent.ProjectileType<LightSwordRain>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
		}
	}
}
