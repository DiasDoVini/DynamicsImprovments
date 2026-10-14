using DynamicsImprovments.Content.Buffs;
using Terraria;
using Terraria.ModLoader;

namespace DynamicsImprovments.Common.Freeze
{
	/// <summary>Holding an enemy still without freezing it solid, for arts that trap rather than chill.</summary>
	public static class ArtFreeze
	{
		/// <summary>Keeps the enemy from moving or acting for a moment; call it again to keep holding.</summary>
		public static void Hold(NPC npc, int ticks)
		{
			if (npc.realLife >= 0 && npc.realLife != npc.whoAmI)
			{
				npc = Main.npc[npc.realLife];
			}

			// A boss shrugs a hold off; stopping its AI outright would break the fight.
			if (npc.boss || Terraria.ID.NPCID.Sets.ShouldBeCountedAsBoss[npc.type])
			{
				return;
			}

			npc.AddBuff(ModContent.BuffType<Bubbled>(), ticks);
		}
	}
}
