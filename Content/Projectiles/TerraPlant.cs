using DynamicsImprovments.Common.WeaponArts;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace DynamicsImprovments.Content.Projectiles
{
	/// <summary>
	/// The Terra Blade's art: the sword is driven into the ground and beams of its own green light
	/// keep bursting out of the ground around the player.
	/// </summary>
	public class TerraPlant : HeldArtProjectile
	{
		private const int PlantTime = 8;
		private const int HoldTime = 60;
		private const int BeamInterval = 5;
		private const float Spread = 420f;
		private const float BeamDamageMultiplier = 0.9f;

		// Angles for a player facing right; the blade goes point-down into the ground.
		private const float RaisedAngle = -MathHelper.PiOver2 + 0.4f;
		private const float PlantedAngle = MathHelper.PiOver2;

		public override int Duration => PlantTime + HoldTime;

		private bool Planted => Timer > PlantTime;

		public override bool? CanDamage() => false;

		private float AngleAt(float time)
		{
			float t = MathHelper.Clamp(time / PlantTime, 0f, 1f);
			float angle = MathHelper.Lerp(RaisedAngle, PlantedAngle, 1f - (1f - t) * (1f - t) * (1f - t));

			return AimDirection == 1 ? angle : MathHelper.Pi - angle;
		}

		protected override void UpdateBlade()
		{
			BladeAngle = AngleAt(Timer);
			Handle = HandPosition + new Vector2(6f * AimDirection, 6f);

			if (Timer == PlantTime)
			{
				SoundEngine.PlaySound(SoundID.Item70 with { Pitch = -0.2f }, Owner.Center);
			}

			if (!Planted)
			{
				return;
			}

			// Rooted while the ground answers.
			if (!IsPhantom && Projectile.owner == Main.myPlayer)
			{
				Owner.velocity.X *= 0.8f;
			}

			if ((int)Timer % BeamInterval == 0)
			{
				SproutBeam();
			}
		}

		/// <summary>One beam somewhere around the player, rising from the first ground below that spot.</summary>
		private void SproutBeam()
		{
			if (Projectile.owner != Main.myPlayer)
			{
				return;
			}

			Vector2 spot = HandPosition + new Vector2(Main.rand.NextFloat(-Spread, Spread), Main.rand.NextFloat(-60f, 120f));

			if (!FindSurface(spot, out Vector2 ground))
			{
				return;
			}

			Projectile.NewProjectile(Projectile.GetSource_FromThis(), ground, Vector2.Zero,
				ModContent.ProjectileType<TerraGroundBeam>(), (int)(Projectile.damage * BeamDamageMultiplier),
				Projectile.knockBack, Projectile.owner, Main.rand.NextFloat(520f, 900f));
		}

		/// <summary>
		/// The top of the ground under a point: the first solid tile with open air above it. Starting
		/// inside the ground would otherwise sprout a beam buried in the dirt, so the search climbs out
		/// of any solid it begins in before looking down.
		/// </summary>
		private static bool FindSurface(Vector2 from, out Vector2 ground)
		{
			Point tile = from.ToTileCoordinates();

			// Climb out of the ground first.
			for (int climb = 0; climb < 20 && IsSolid(tile.X, tile.Y); climb++)
			{
				tile.Y--;
			}

			for (int offset = 0; offset < 16; offset++)
			{
				int y = tile.Y + offset;

				if (!WorldGen.InWorld(tile.X, y, 2))
				{
					break;
				}

				if (IsSolid(tile.X, y) && !IsSolid(tile.X, y - 1))
				{
					ground = new Vector2(from.X, y * 16f);
					return true;
				}
			}

			ground = Vector2.Zero;
			return false;
		}

		private static bool IsSolid(int x, int y)
		{
			if (!WorldGen.InWorld(x, y, 2))
			{
				return false;
			}

			Tile tile = Main.tile[x, y];
			return tile.HasUnactuatedTile && Main.tileSolid[tile.TileType];
		}

		protected override void DrawAfterimages(WeaponSprite sprite, Color color)
		{
			if (!Planted)
			{
				DrawSwingTrail(sprite, color, AngleAt, 0f);
			}
		}
	}
}
