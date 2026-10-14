using DynamicsImprovments.Common.Freeze;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace DynamicsImprovments.Content.Buffs
{
	/// <summary>Frozen solid: the enemy stops moving, acting and animating. See <see cref="FreezeGlobalNPC"/>.</summary>
	public class DeepFreeze : ModBuff
	{
		public override string Texture => $"Terraria/Images/Buff_{BuffID.Frozen}";

		public override void SetStaticDefaults()
		{
			Main.debuff[Type] = true;
		}
	}
}
