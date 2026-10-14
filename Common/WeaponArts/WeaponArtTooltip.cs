using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace DynamicsImprovments.Common.WeaponArts
{
	public class WeaponArtTooltip : GlobalItem
	{
		private static readonly Color ArtColor = new(255, 190, 90);
		private static readonly Color LockedColor = new(170, 130, 110);

		public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
		{
			WeaponArt art = WeaponArtSystem.GetArt(item);

			if (art == null)
			{
				return;
			}

			string text = Language.GetTextValue("Mods.DynamicsImprovments.WeaponArts.Tooltip", art.DisplayName.Value, WeaponArtSystem.KeyName);

			tooltips.Add(new TooltipLine(Mod, "WeaponArt", text)
			{
				OverrideColor = ArtColor,
			});

			string description = art.Description.Value;

			if (!string.IsNullOrEmpty(description))
			{
				tooltips.Add(new TooltipLine(Mod, "WeaponArtDescription", description));
			}

			// The art is there, but it stays locked until the emblem is worn.
			if (!Main.LocalPlayer.GetModPlayer<WeaponArtPlayer>().HasEmblem)
			{
				tooltips.Add(new TooltipLine(Mod, "WeaponArtLocked", Language.GetTextValue("Mods.DynamicsImprovments.WeaponArts.NeedsEmblem"))
				{
					OverrideColor = LockedColor,
				});
			}
		}
	}
}
