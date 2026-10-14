using DynamicsImprovments.Common.Effects;
using DynamicsImprovments.Common.WeaponArts;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace DynamicsImprovments.Content.Projectiles
{
	/// <summary>
	/// Python: the chained blade is thrown into the ground in front of the player and bursts back out
	/// under the nearest enemy, chain and all. ai[0] = item type, ai[1] = 1 to come up from below,
	/// -1 to drop from above.
	/// </summary>
	public class ChainStrike : ModProjectile
	{
		private const int DiveTime = 8;
		private const int RiseTime = 10;
		private const int HoldTime = 6;
		private const int RetractTime = 8;
		private const float DiveReach = 150f;
		private const float Rise = 150f;
		private const float SearchRange = 800f;
		private const float BladeWidth = 30f;

		private static readonly Color Chain = new(175, 180, 195);

		private Player Owner => Main.player[Projectile.owner];

		private int ItemType => (int)Projectile.ai[0];

		/// <summary>1 when the blade comes up from under the enemy, -1 when it drops from over it.</summary>
		private float Facing => Projectile.ai[1] < 0f ? -1f : 1f;

		// Worked out once, when it is thrown: where the chain goes in and where it comes back out.
		private Vector2 entry;
		private Vector2 exit;

		private int Age => Lifetime - Projectile.timeLeft;

		private const int Lifetime = DiveTime + RiseTime + HoldTime + RetractTime;

		private bool Erupting => Age > DiveTime && Age <= DiveTime + RiseTime + HoldTime;

		/// <summary>How far the blade has come out of the ground, from 0 to 1.</summary>
		private float Extension
		{
			get
			{
				if (Age <= DiveTime)
				{
					return 0f;
				}

				if (Age <= DiveTime + RiseTime)
				{
					float t = (Age - DiveTime) / (float)RiseTime;
					return 1f - (1f - t) * (1f - t) * (1f - t);
				}

				if (Age <= DiveTime + RiseTime + HoldTime)
				{
					return 1f;
				}

				return MathHelper.Clamp(1f - (Age - DiveTime - RiseTime - HoldTime) / (float)RetractTime, 0f, 1f);
			}
		}

		/// <summary>How much of the chain has been fed into the ground, from 0 to 1.</summary>
		private float DiveProgress => MathHelper.Clamp(Age / (float)DiveTime, 0f, 1f);

		private Vector2 BladeTip => exit - Vector2.UnitY * Facing * Rise * Extension;

		public override string Texture => $"Terraria/Images/Item_{ItemID.ChainKnife}";

		public override void SetDefaults()
		{
			Projectile.width = (int)BladeWidth;
			Projectile.height = 16;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.timeLeft = Lifetime;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void OnSpawn(IEntitySource source)
		{
			// Into the ground just in front of the player...
			Vector2 hand = Owner.MountedCenter;
			Vector2 ahead = hand + new Vector2(Owner.direction * DiveReach * 0.6f, DiveReach * 0.5f);
			entry = GroundAt(ahead, hand + new Vector2(Owner.direction * 40f, 30f));

			// ...and back out under whoever is closest.
			NPC target = ArtTargeting.Nearest(hand, SearchRange, Projectile);
			Vector2 spot = target != null
				? (Facing > 0f ? target.Bottom : target.Top)
				: Main.MouseWorld;

			exit = Facing > 0f ? GroundAt(spot, spot) : spot;
			Projectile.Center = exit;
		}

		/// <summary>The surface under a point, or the fallback if there is none nearby.</summary>
		private static Vector2 GroundAt(Vector2 from, Vector2 fallback)
		{
			Point tile = from.ToTileCoordinates();

			for (int offset = 0; offset < 12; offset++)
			{
				int y = tile.Y + offset;

				if (!WorldGen.InWorld(tile.X, y, 2))
				{
					break;
				}

				Tile candidate = Main.tile[tile.X, y];

				if (candidate.HasUnactuatedTile && Main.tileSolid[candidate.TileType])
				{
					return new Vector2(from.X, y * 16f);
				}
			}

			return fallback;
		}

		public override void AI()
		{
			Projectile.velocity = Vector2.Zero;
			Projectile.Center = exit;
			Projectile.Opacity = Utils.GetLerpValue(0f, 3f, Age, true);

			if (Age == 1)
			{
				SoundEngine.PlaySound(SoundID.Item1 with { Pitch = -0.4f, Volume = 0.8f }, Owner.Center);
			}

			if (Age == DiveTime + 1)
			{
				SoundEngine.PlaySound(SoundID.Item70 with { Pitch = 0.4f }, exit);

				if (!Main.dedServ)
				{
					// The ground breaks where the blade comes through.
					for (int i = 0; i < 14; i++)
					{
						Dust rubble = Dust.NewDustPerfect(exit, DustID.Stone,
							new Vector2(Main.rand.NextFloat(-3f, 3f), Main.rand.NextFloat(-6f, -1f) * Facing), 0, default, 1.3f);
						rubble.noGravity = Main.rand.NextBool();
					}
				}
			}

			if (!Main.dedServ && Erupting && Main.rand.NextBool(2))
			{
				Dust spark = Dust.NewDustPerfect(BladeTip, DustID.Silver, Main.rand.NextVector2Circular(2f, 2f), 100, default, 1.1f);
				spark.noGravity = true;
			}
		}

		public override bool? CanDamage() => Erupting ? null : false;

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
		{
			float _ = 0f;

			return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(),
				exit, BladeTip, BladeWidth, ref _);
		}

		public override bool PreDraw(ref Color lightColor)
		{
			float opacity = Projectile.Opacity;

			// The chain runs from the hand to where it went into the ground, paying out as it dives.
			Vector2 hand = Owner.MountedCenter;
			DrawChain(hand, Vector2.Lerp(hand, entry, DiveProgress), opacity);

			if (Age > DiveTime)
			{
				// And back out of the ground, trailing behind the blade.
				DrawChain(exit, BladeTip, opacity);
			}

			if (Extension > 0f)
			{
				// The blade the weapon actually throws, point first.
				WeaponSprite sprite = WeaponSprite.Shot(ItemType, -MathHelper.PiOver2);
				float angle = Facing > 0f ? -MathHelper.PiOver2 : MathHelper.PiOver2;

				ArtTextures.DrawGlow(BladeTip, Chain * (0.4f * opacity), 50f);
				sprite.DrawCentered(BladeTip, angle, false, Projectile.GetAlpha(lightColor), 1.4f);
			}

			return false;
		}

		/// <summary>The chain itself: short links laid end to end along a line.</summary>
		private static void DrawChain(Vector2 from, Vector2 to, float opacity)
		{
			Vector2 span = to - from;
			float length = span.Length();

			if (length < 1f)
			{
				return;
			}

			ArtTextures.DrawChain(from, to, Color.White * opacity);
		}
	}
}
