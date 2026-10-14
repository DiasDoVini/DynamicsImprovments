using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;

namespace DynamicsImprovments.Common.WeaponArts
{
	/// <summary>Finding what an art should hit.</summary>
	public static class ArtTargeting
	{
		/// <summary>The closest enemy worth attacking, or null.</summary>
		public static NPC Nearest(Vector2 from, float range, Projectile forProjectile = null)
		{
			NPC best = null;
			float bestDistance = range;

			foreach (NPC npc in Main.ActiveNPCs)
			{
				if (!CanTarget(npc, forProjectile))
				{
					continue;
				}

				float distance = Vector2.Distance(npc.Center, from);

				if (distance < bestDistance)
				{
					best = npc;
					bestDistance = distance;
				}
			}

			return best;
		}

		/// <summary>
		/// Where a beam from one point toward another first meets a wall, or the far end when it meets
		/// none. Beams are drawn to this point and hit only up to it, so what is seen and what is hurt
		/// are the same thing.
		/// </summary>
		public static Vector2 ClipToWall(Vector2 from, Vector2 to, float step = 8f)
		{
			Vector2 direction = to - from;
			float length = direction.Length();

			if (length <= step)
			{
				return to;
			}

			direction /= length;

			for (float walked = step; walked < length; walked += step)
			{
				Vector2 point = from + direction * walked;

				if (Collision.SolidCollision(point - new Vector2(4f), 8, 8))
				{
					return point;
				}
			}

			return to;
		}

		/// <summary>Up to <paramref name="count"/> enemies, closest first.</summary>
		public static List<NPC> Closest(Vector2 from, float range, int count)
		{
			List<NPC> found = new();

			foreach (NPC npc in Main.ActiveNPCs)
			{
				if (CanTarget(npc, null) && Vector2.Distance(npc.Center, from) <= range)
				{
					found.Add(npc);
				}
			}

			found.Sort((a, b) => Vector2.Distance(a.Center, from).CompareTo(Vector2.Distance(b.Center, from)));

			if (found.Count > count)
			{
				found.RemoveRange(count, found.Count - count);
			}

			return found;
		}

		private static bool CanTarget(NPC npc, Projectile forProjectile)
		{
			return forProjectile != null
				? npc.CanBeChasedBy(forProjectile)
				: npc.active && npc.chaseable && !npc.friendly && !npc.dontTakeDamage && npc.lifeMax > 5;
		}
	}
}
