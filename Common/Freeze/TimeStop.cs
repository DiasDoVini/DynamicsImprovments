using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.UI;

namespace DynamicsImprovments.Common.Freeze
{
	/// <summary>
	/// Time held still: enemies stop where they stand and the shots already in the air hang there,
	/// while the player goes on as normal. Bosses are only dragged down to a crawl — stopping one
	/// outright breaks its fight.
	/// </summary>
	public class TimeStop : ModSystem
	{
		/// <summary>How much of a boss's speed is left while time is held.</summary>
		public const float BossSpeed = 0.12f;

		private static readonly Color Chill = new(120, 180, 255);

		/// <summary>How much of its speed an enemy keeps while the world drags.</summary>
		public const float GripDrag = 0.1f;

		public const float GripBossDrag = 0.4f;

		// Ticks left on the hold and on the grip, counted down wherever the world updates.
		private static int ticks;
		private static int grip;

		public static bool Held => ticks > 0;

		/// <summary>True for the handful of ticks after a heavy blow, when the world drags.</summary>
		public static bool Gripped => grip > 0;

		/// <summary>
		/// A moment of drag on everything, for the instant a heavy art lands. Much shorter and much
		/// cheaper than holding time: enemies keep thinking, they just crawl.
		/// </summary>
		public static void Grab(int duration)
		{
			grip = System.Math.Max(grip, duration);
		}

		/// <summary>Holds time for a while. Calling it again while it holds only extends it.</summary>
		public static void Hold(int duration)
		{
			ticks = System.Math.Max(ticks, duration);
		}

		public override void PostUpdateEverything()
		{
			if (ticks > 0)
			{
				ticks--;
			}

			if (grip > 0)
			{
				grip--;
			}
		}

		public override void OnWorldUnload()
		{
			ticks = 0;
			grip = 0;
		}

		/// <summary>The world behind a pane of ice: everything goes blue and still.</summary>
		public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
		{
			int index = layers.FindIndex(layer => layer.Name == "Vanilla: Interface Logic 1");

			if (index < 0)
			{
				return;
			}

			layers.Insert(index, new LegacyGameInterfaceLayer("DynamicsImprovments: Frozen Time", () =>
			{
				if (Held)
				{
					Main.spriteBatch.Draw(TextureAssets.MagicPixel.Value,
						new Rectangle(0, 0, Main.screenWidth, Main.screenHeight), Chill * 0.22f);
				}

				return true;
			}, InterfaceScaleType.None));
		}
	}

	/// <summary>Holds enemies where they stand while time is held, and bosses down to a crawl.</summary>
	public class TimeStopGlobalNPC : GlobalNPC
	{
		public override bool InstancePerEntity => false;

		public override bool PreAI(NPC npc)
		{
			if (!TimeStop.Held || npc.friendly || npc.townNPC)
			{
				return true;
			}

			// A boss keeps thinking, or its fight falls apart; it just barely moves.
			if (npc.boss || NPCID.Sets.ShouldBeCountedAsBoss[npc.type])
			{
				return true;
			}

			npc.velocity = Vector2.Zero;

			return false;
		}

		public override void PostAI(NPC npc)
		{
			bool boss = npc.boss || NPCID.Sets.ShouldBeCountedAsBoss[npc.type];

			if (TimeStop.Held && boss)
			{
				npc.velocity *= TimeStop.BossSpeed;
			}

			// The drag of a heavy landing, which even a boss feels for a moment.
			if (TimeStop.Gripped && !npc.friendly)
			{
				npc.velocity *= boss ? TimeStop.GripBossDrag : TimeStop.GripDrag;
			}
		}

		public override bool CanHitPlayer(NPC npc, Player target, ref int cooldownSlot)
		{
			return !TimeStop.Held || npc.boss || NPCID.Sets.ShouldBeCountedAsBoss[npc.type];
		}
	}

	/// <summary>
	/// Hangs every hostile shot in the air for as long as time is held, and hands its speed back
	/// untouched when it starts again.
	/// </summary>
	public class TimeStopGlobalProjectile : GlobalProjectile
	{
		public override bool InstancePerEntity => true;

		// The speed the shot had when time stopped, kept until it is given back.
		private Vector2 held;

		public override bool PreAI(Projectile projectile)
		{
			if (!TimeStop.Held)
			{
				if (held != Vector2.Zero)
				{
					projectile.velocity = held;
					held = Vector2.Zero;
				}

				return true;
			}

			if (!projectile.hostile)
			{
				return true;
			}

			if (held == Vector2.Zero && projectile.velocity != Vector2.Zero)
			{
				held = projectile.velocity;
			}

			projectile.velocity = Vector2.Zero;

			// Frozen in the air, it also stops running out.
			projectile.timeLeft++;

			return false;
		}
	}
}
