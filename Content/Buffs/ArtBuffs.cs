using DynamicsImprovments.Common.WeaponArts;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace DynamicsImprovments.Content.Buffs
{
	/// <summary>Minions are charging: they hit harder. Applied by the summoner art.</summary>
	public class Rallied : ModBuff
	{
		public override string Texture => $"Terraria/Images/Buff_{BuffID.Summoning}";

		public override void SetStaticDefaults()
		{
			Main.buffNoTimeDisplay[Type] = false;
		}

		public override void Update(Player player, ref int buffIndex)
		{
			player.GetModPlayer<WeaponArtPlayer>().Rallied = true;
		}
	}

	/// <summary>A blessed line: the fishing art's bonus fishing power.</summary>
	public class FishersCall : ModBuff
	{
		public override string Texture => $"Terraria/Images/Buff_{BuffID.Fishing}";

		public override void Update(Player player, ref int buffIndex)
		{
			player.GetModPlayer<WeaponArtPlayer>().FishingBoost = true;
		}
	}

	/// <summary>Every hit rattles the enemy senseless. Applied by the Knockout Cannon art.</summary>
	public class Trauma : ModBuff
	{
		public override string Texture => $"Terraria/Images/Buff_{BuffID.Confused}";

		public override void Update(Player player, ref int buffIndex)
		{
			player.GetModPlayer<WeaponArtPlayer>().Trauma = true;
		}
	}

	/// <summary>The Arkhalis at full tilt: far faster and far heavier for a while.</summary>
	public class FinalCut : ModBuff
	{
		public override string Texture => $"Terraria/Images/Buff_{BuffID.Swiftness}";

		public override void Update(Player player, ref int buffIndex)
		{
			player.GetModPlayer<WeaponArtPlayer>().FinalCut = true;
		}
	}

	/// <summary>Held inside a bubble: the enemy cannot move or act while it lasts.</summary>
	public class Bubbled : ModBuff
	{
		public override string Texture => $"Terraria/Images/Buff_{BuffID.Wet}";

		public override void SetStaticDefaults()
		{
			Main.debuff[Type] = true;
		}
	}

	/// <summary>Mining tools tear through a 3x3 area. Applied by the drill art.</summary>
	public class Overdrive : ModBuff
	{
		public override string Texture => $"Terraria/Images/Buff_{BuffID.Swiftness}";

		public override void Update(Player player, ref int buffIndex)
		{
			player.GetModPlayer<WeaponArtPlayer>().Overdrive = true;
		}
	}

	/// <summary>Lit up by a flare: everything hits this enemy harder. Applied by the Flare Gun art.</summary>
	public class Marked : ModBuff
	{
		public override string Texture => $"Terraria/Images/Buff_{BuffID.Midas}";

		public override void SetStaticDefaults()
		{
			Main.debuff[Type] = true;
			Main.pvpBuff[Type] = true;
		}
	}

	/// <summary>Nailed to the spot: the enemy can hardly move. Applied by the Nail Gun art.</summary>
	public class Pinned : ModBuff
	{
		public override string Texture => $"Terraria/Images/Buff_{BuffID.Slow}";

		public override void SetStaticDefaults()
		{
			Main.debuff[Type] = true;
			Main.pvpBuff[Type] = true;
		}
	}

	/// <summary>The school answers all at once: the Piranha Gun lets ten out instead of a handful.</summary>
	public class FeedingFrenzy : ModBuff
	{
		public override string Texture => $"Terraria/Images/Buff_{BuffID.Rage}";

		public override void Update(Player player, ref int buffIndex)
		{
			player.GetModPlayer<WeaponArtPlayer>().PiranhaFrenzy = true;
		}
	}

	/// <summary>Deep in the channel: it costs no mana at all and bites far harder.</summary>
	public class Trance : ModBuff
	{
		public override string Texture => $"Terraria/Images/Buff_{BuffID.ManaRegeneration}";

		public override void Update(Player player, ref int buffIndex)
		{
			player.GetModPlayer<WeaponArtPlayer>().Trance = true;
		}
	}

	/// <summary>Armour shattered by the Breaker Blade: what is left of it counts for nothing.</summary>
	public class Sundered : ModBuff
	{
		public override string Texture => $"Terraria/Images/Buff_{BuffID.BrokenArmor}";

		public override void SetStaticDefaults()
		{
			Main.debuff[Type] = true;
			Main.pvpBuff[Type] = true;
		}
	}

	/// <summary>The Starfury's step: every swing carries the player a hop toward the cursor.</summary>
	public class StarStep : ModBuff
	{
		public override string Texture => $"Terraria/Images/Buff_{BuffID.Swiftness}";

		public override void Update(Player player, ref int buffIndex)
		{
			player.GetModPlayer<WeaponArtPlayer>().StarStep = true;
		}
	}

	/// <summary>The Light's Bane at work: every swing throws a wave of shadow.</summary>
	public class DarkOmen : ModBuff
	{
		public override string Texture => $"Terraria/Images/Buff_{BuffID.ShadowDodge}";

		public override void Update(Player player, ref int buffIndex)
		{
			player.GetModPlayer<WeaponArtPlayer>().DarkOmen = true;
		}
	}

	/// <summary>The Blood Butcherer drinking: a share of every hit comes back as life.</summary>
	public class BloodThirst : ModBuff
	{
		public override string Texture => $"Terraria/Images/Buff_{BuffID.Regeneration}";

		public override void Update(Player player, ref int buffIndex)
		{
			player.GetModPlayer<WeaponArtPlayer>().BloodThirst = true;
		}
	}

	/// <summary>Marked by the Keybrand: everything it takes is being counted, and comes back at once.</summary>
	public class Locked : ModBuff
	{
		public override string Texture => $"Terraria/Images/Buff_{BuffID.Midas}";

		public override void SetStaticDefaults()
		{
			Main.debuff[Type] = true;
			Main.pvpBuff[Type] = true;
		}
	}

	/// <summary>Behind the guard: what the iron turns aside is handed straight back.</summary>
	public class Guarding : ModBuff
	{
		public override string Texture => $"Terraria/Images/Buff_{BuffID.Endurance}";

		public override void Update(Player player, ref int buffIndex)
		{
			player.GetModPlayer<WeaponArtPlayer>().Guarding = true;
		}
	}

	/// <summary>The hallowed pick's light: ore, traps and what is waiting in the dark all show up.</summary>
	public class OreSight : ModBuff
	{
		public override string Texture => $"Terraria/Images/Buff_{BuffID.Spelunker}";

		public override void Update(Player player, ref int buffIndex)
		{
			player.GetModPlayer<WeaponArtPlayer>().OreSight = true;
		}
	}

	/// <summary>The gold pick's nose: it knows where the nearest gold is and will not shut up about it.</summary>
	public class GoldenNose : ModBuff
	{
		public override string Texture => $"Terraria/Images/Buff_{BuffID.Hunter}";

		public override void Update(Player player, ref int buffIndex)
		{
			player.GetModPlayer<WeaponArtPlayer>().GoldenNose = true;
		}
	}
}
