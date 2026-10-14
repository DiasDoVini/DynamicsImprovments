using Terraria;
using Terraria.ModLoader;

namespace DynamicsImprovments.Common.WeaponArts
{
	/// <summary>Gives the damage bonus from the summoner art to the minions of a rallied player.</summary>
	public class RallyGlobalProjectile : GlobalProjectile
	{
		private const float DamageBonus = 0.3f;

		public override void ModifyHitNPC(Projectile projectile, NPC target, ref NPC.HitModifiers modifiers)
		{
			if (!projectile.minion && projectile.DamageType != DamageClass.Summon)
			{
				return;
			}

			if (projectile.owner >= 0 && projectile.owner < Main.maxPlayers
				&& Main.player[projectile.owner].GetModPlayer<WeaponArtPlayer>().Rallied)
			{
				modifiers.SourceDamage *= 1f + DamageBonus;
			}
		}
	}
}
