using System.Collections.Generic;
using DynamicsImprovments.Common.Effects;
using DynamicsImprovments.Content.Buffs;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace DynamicsImprovments.Content.Projectiles
{
	/// <summary>
	/// The Chlorophyte Claymore's hedge: leaves grow into a cage around whatever is standing there,
	/// and are taken away again when it withers. Only empty space is ever filled, and only what was
	/// grown is removed, so the world is left exactly as it was found.
	/// </summary>
	public class LeafCage : ModProjectile
	{
		private const int Lifetime = 7 * 60;
		private const int Radius = 3;
		private const int RootTime = 5 * 60;
		private const int MaxTiles = 40;

		private static readonly Color Leaf = new(120, 210, 80);

		// Exactly the tiles this cage grew, so exactly those can be taken back.
		private readonly List<Point> grown = new();

		private int Age => Lifetime - Projectile.timeLeft;

		public override string Texture => $"Terraria/Images/Item_{ItemID.ChlorophyteClaymore}";

		public override void SetDefaults()
		{
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.timeLeft = Lifetime;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 40;
		}

		public override void OnSpawn(IEntitySource source)
		{
			SoundEngine.PlaySound(SoundID.Grass, Projectile.Center);

			if (Projectile.owner == Main.myPlayer)
			{
				Grow();
			}
		}

		/// <summary>A ring of leaves around the spot, filling nothing that is already something.</summary>
		private void Grow()
		{
			Point centre = Projectile.Center.ToTileCoordinates();

			for (int x = -Radius; x <= Radius && grown.Count < MaxTiles; x++)
			{
				for (int y = -Radius; y <= Radius && grown.Count < MaxTiles; y++)
				{
					// Only the wall of the box: the inside has to stay open to hold anything.
					if (System.Math.Abs(x) != Radius && System.Math.Abs(y) != Radius)
					{
						continue;
					}

					int tileX = centre.X + x;
					int tileY = centre.Y + y;

					if (!WorldGen.InWorld(tileX, tileY, 10) || Main.tile[tileX, tileY].HasTile)
					{
						continue;
					}

					if (WorldGen.PlaceTile(tileX, tileY, TileID.LeafBlock, mute: true, forced: false, Projectile.owner))
					{
						grown.Add(new Point(tileX, tileY));

						if (Main.netMode == NetmodeID.MultiplayerClient)
						{
							NetMessage.SendData(MessageID.TileManipulation, -1, -1, null, 1, tileX, tileY, TileID.LeafBlock);
						}
					}
				}
			}
		}

		public override void AI()
		{
			Projectile.velocity = Vector2.Zero;
			Projectile.Opacity = Utils.GetLerpValue(0f, 10f, Age, true) * Utils.GetLerpValue(0f, 30f, Projectile.timeLeft, true);

			Lighting.AddLight(Projectile.Center, Leaf.ToVector3() * 0.4f * Projectile.Opacity);

			Hold();

			if (Main.dedServ || !Main.rand.NextBool(2))
			{
				return;
			}

			Vector2 at = Projectile.Center + Main.rand.NextVector2Circular(Radius * 16f, Radius * 16f);

			Dust leaf = Dust.NewDustPerfect(at, DustID.GrassBlades, Main.rand.NextVector2Circular(1.5f, 1.5f), 0, default, 1.2f);
			leaf.noGravity = true;
		}

		/// <summary>What the bars cannot hold — anything that flies — is held by the roots instead.</summary>
		private void Hold()
		{
			if (Projectile.owner != Main.myPlayer || Age % 30 != 0)
			{
				return;
			}

			foreach (NPC npc in Main.ActiveNPCs)
			{
				if (npc.friendly || npc.dontTakeDamage || npc.boss)
				{
					continue;
				}

				if (Vector2.Distance(npc.Center, Projectile.Center) <= Radius * 16f + 8f)
				{
					npc.AddBuff(ModContent.BuffType<Pinned>(), RootTime);
				}
			}
		}

		public override void OnKill(int timeLeft)
		{
			SoundEngine.PlaySound(SoundID.Grass with { Pitch = -0.3f }, Projectile.Center);

			if (Projectile.owner != Main.myPlayer)
			{
				return;
			}

			// Everything it grew comes out again, and nothing else does.
			foreach (Point tile in grown)
			{
				if (!WorldGen.InWorld(tile.X, tile.Y, 10) || Main.tile[tile.X, tile.Y].TileType != TileID.LeafBlock)
				{
					continue;
				}

				WorldGen.KillTile(tile.X, tile.Y, fail: false, effectOnly: false, noItem: true);

				if (Main.netMode == NetmodeID.MultiplayerClient)
				{
					NetMessage.SendData(MessageID.TileManipulation, -1, -1, null, 0, tile.X, tile.Y);
				}
			}

			grown.Clear();
		}

		public override bool PreDraw(ref Color lightColor)
		{
			ArtTextures.DrawRing(Projectile.Center, ArtTextures.Additive(Leaf) * (0.5f * Projectile.Opacity), Radius * 34f);

			return false;
		}
	}
}
