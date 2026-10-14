using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

namespace DynamicsImprovments.Common.Tools
{
	/// <summary>
	/// Shared digging for the tool arts. Everything here must run on the mining player's own client:
	/// Player.PickTile handles drops and tells the server, and the other helpers send their own packet.
	/// </summary>
	public static class MiningHelper
	{
		// PickTile deals one hit worth of damage, so a tile takes several calls to come out.
		private const int HitsPerTile = 12;

		/// <summary>Mines one tile outright, as long as the tool is strong enough for it.</summary>
		public static void MineTile(Player player, int x, int y, int pickPower)
		{
			if (!WorldGen.InWorld(x, y, 2) || !Main.tile[x, y].HasTile)
			{
				return;
			}

			for (int hit = 0; hit < HitsPerTile && Main.tile[x, y].HasTile; hit++)
			{
				player.PickTile(x, y, pickPower);
			}
		}

		/// <summary>
		/// Mines a whole vein: the tile at the point and every tile of the same kind joined to it,
		/// up to a budget. Dirt and stone are never veins, or the first swing takes the world with it.
		/// </summary>
		public static int MineVein(Player player, Point start, int pickPower, int budget = 80)
		{
			if (!WorldGen.InWorld(start.X, start.Y, 5) || !Main.tile[start.X, start.Y].HasTile)
			{
				return 0;
			}

			ushort kind = Main.tile[start.X, start.Y].TileType;

			if (!IsVeinTile(kind))
			{
				return 0;
			}

			HashSet<Point> seen = new() { start };
			Queue<Point> pending = new();
			pending.Enqueue(start);

			int mined = 0;

			while (pending.Count > 0 && mined < budget)
			{
				Point at = pending.Dequeue();

				if (!WorldGen.InWorld(at.X, at.Y, 5) || !Main.tile[at.X, at.Y].HasTile || Main.tile[at.X, at.Y].TileType != kind)
				{
					continue;
				}

				MineTile(player, at.X, at.Y, pickPower);
				mined++;

				foreach (Point step in Neighbours)
				{
					Point next = new(at.X + step.X, at.Y + step.Y);

					if (seen.Add(next))
					{
						pending.Enqueue(next);
					}
				}
			}

			return mined;
		}

		/// <summary>
		/// A tile a vein art is allowed to follow: ore and the odd valuable, never the ground itself.
		/// </summary>
		public static bool IsVeinTile(ushort type)
		{
			return TileID.Sets.Ore[type]
				|| type == TileID.Hellstone
				|| type == TileID.Obsidian
				|| type == TileID.Amethyst || type == TileID.Topaz || type == TileID.Sapphire
				|| type == TileID.Emerald || type == TileID.Ruby || type == TileID.Diamond
				|| type == TileID.AmberStoneBlock;
		}

		/// <summary>Every ore tile within reach of a point, for the arts that go looking.</summary>
		public static List<Point> FindOre(Point center, int radius)
		{
			List<Point> found = new();

			for (int x = center.X - radius; x <= center.X + radius; x++)
			{
				for (int y = center.Y - radius; y <= center.Y + radius; y++)
				{
					if (!WorldGen.InWorld(x, y, 5) || !Main.tile[x, y].HasTile)
					{
						continue;
					}

					if (IsVeinTile(Main.tile[x, y].TileType))
					{
						found.Add(new Point(x, y));
					}
				}
			}

			return found;
		}

		/// <summary>The things down there waiting to go off, for the arts that warn about them.</summary>
		public static List<Point> FindTraps(Point center, int radius)
		{
			List<Point> found = new();

			for (int x = center.X - radius; x <= center.X + radius; x++)
			{
				for (int y = center.Y - radius; y <= center.Y + radius; y++)
				{
					if (!WorldGen.InWorld(x, y, 5) || !Main.tile[x, y].HasTile)
					{
						continue;
					}

					ushort kind = Main.tile[x, y].TileType;

					if (kind == TileID.Traps || kind == TileID.PressurePlates || kind == TileID.Boulder
						|| kind == TileID.Explosives || kind == TileID.GeyserTrap || kind == TileID.LandMine)
					{
						found.Add(new Point(x, y));
					}
				}
			}

			return found;
		}

		/// <summary>The nearest gold or platinum, for the pick that goes looking for its own.</summary>
		public static Point? NearestGold(Point center, int radius)
		{
			Point? best = null;
			float closest = float.MaxValue;

			for (int x = center.X - radius; x <= center.X + radius; x++)
			{
				for (int y = center.Y - radius; y <= center.Y + radius; y++)
				{
					if (!WorldGen.InWorld(x, y, 5) || !Main.tile[x, y].HasTile)
					{
						continue;
					}

					ushort kind = Main.tile[x, y].TileType;

					if (kind != TileID.Gold && kind != TileID.Platinum)
					{
						continue;
					}

					float away = Vector2.DistanceSquared(new Vector2(x, y), new Vector2(center.X, center.Y));

					if (away < closest)
					{
						closest = away;
						best = new Point(x, y);
					}
				}
			}

			return best;
		}

		private static readonly Point[] Neighbours =
		{
			new(1, 0), new(-1, 0), new(0, 1), new(0, -1),
			new(1, 1), new(1, -1), new(-1, 1), new(-1, -1),
		};

		/// <summary>Mines a square of tiles centred on a point.</summary>
		public static void MineArea(Player player, Point center, int radius, int pickPower)
		{
			for (int x = center.X - radius; x <= center.X + radius; x++)
			{
				for (int y = center.Y - radius; y <= center.Y + radius; y++)
				{
					MineTile(player, x, y, pickPower);
				}
			}
		}

		/// <summary>Removes the background walls in a square, dropping them.</summary>
		public static int BreakWalls(Player player, Point center, int radius)
		{
			int broken = 0;

			for (int x = center.X - radius; x <= center.X + radius; x++)
			{
				for (int y = center.Y - radius; y <= center.Y + radius; y++)
				{
					if (!WorldGen.InWorld(x, y, 2) || Main.tile[x, y].WallType == WallID.None)
					{
						continue;
					}

					WorldGen.KillWall(x, y);

					if (Main.netMode == NetmodeID.MultiplayerClient)
					{
						NetMessage.SendData(MessageID.TileManipulation, -1, -1, null, 2, x, y);
					}

					broken++;
				}
			}

			return broken;
		}

		/// <summary>
		/// Fells the whole tree a tile belongs to. Breaking the trunk's bottom tile is what makes
		/// vanilla drop the entire tree. Returns the base tile, or null if there was no tree.
		/// </summary>
		public static Point? FellTree(int x, int y)
		{
			if (!WorldGen.InWorld(x, y, 5) || !IsTrunk(x, y))
			{
				return null;
			}

			// Walk down to the bottom of the trunk.
			while (IsTrunk(x, y + 1))
			{
				y++;
			}

			WorldGen.KillTile(x, y);

			if (Main.netMode == NetmodeID.MultiplayerClient)
			{
				NetMessage.SendData(MessageID.TileManipulation, -1, -1, null, 0, x, y);
			}

			return new Point(x, y);
		}

		public static bool IsTrunk(int x, int y)
		{
			if (!WorldGen.InWorld(x, y, 2))
			{
				return false;
			}

			Tile tile = Main.tile[x, y];
			return tile.HasTile && (tile.TileType == TileID.Trees || tile.TileType == TileID.PalmTree);
		}
	}
}
