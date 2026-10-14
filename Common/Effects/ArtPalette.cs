using Microsoft.Xna.Framework;

namespace DynamicsImprovments.Common.Effects
{
	/// <summary>
	/// The families weapons are grouped into, by what they are made of. An art takes its colours and
	/// its flavour from its family, so everything forged from the same stuff looks related.
	/// <para/>
	/// The values ride in projectile ai slots, so they must stay stable.
	/// </summary>
	public enum WeaponTheme
	{
		None = 0,
		Copper = 1,
		Iron = 2,
		Silver = 3,
		Gold = 4,
		Meteor = 5,
		Corruption = 6,
		Crimson = 7,
		Hellstone = 8,
		Cobalt = 9,
		Mythril = 10,
		Adamantite = 11,
		Hallowed = 12,
		Chlorophyte = 13,
		Spectre = 14,
		Shroomite = 15,
		Solar = 16,
		Vortex = 17,
		Nebula = 18,
		Stardust = 19,
		Ice = 20,
		Jungle = 21,
		Bone = 22,
		Pumpkin = 23,
		Beetle = 24,
		Marine = 25,
		Bee = 26,
		Shadow = 27,
		Storm = 28,
		Martian = 29,
		Pirate = 30,
		Goblin = 31,
		Luminite = 32,
		Wood = 33,
		Crystal = 34,
		Desert = 35,
		Sky = 36,
	}

	/// <summary>
	/// The three colours an art draws with: the wide haze, the body of the effect and the core that
	/// burns through the middle of it.
	/// </summary>
	public readonly struct ArtPalette
	{
		public readonly Color Hot;
		public readonly Color Cool;
		public readonly Color Core;

		public ArtPalette(Color hot, Color cool, Color core)
		{
			Hot = hot;
			Cool = cool;
			Core = core;
		}

		/// <summary>The colours of a family. Picked by hand so families read apart at a glance.</summary>
		public static ArtPalette Of(WeaponTheme theme)
		{
			return theme switch
			{
				WeaponTheme.Copper => new ArtPalette(new Color(225, 145, 85), new Color(150, 80, 45), new Color(255, 225, 190)),
				WeaponTheme.Iron => new ArtPalette(new Color(190, 190, 200), new Color(95, 100, 115), new Color(245, 248, 255)),
				WeaponTheme.Silver => new ArtPalette(new Color(215, 235, 255), new Color(130, 165, 205), new Color(255, 255, 255)),
				WeaponTheme.Gold => new ArtPalette(new Color(255, 205, 80), new Color(200, 140, 20), new Color(255, 245, 200)),
				WeaponTheme.Meteor => new ArtPalette(new Color(255, 130, 70), new Color(140, 60, 55), new Color(255, 215, 175)),
				WeaponTheme.Corruption => new ArtPalette(new Color(160, 95, 220), new Color(80, 45, 130), new Color(225, 200, 255)),
				WeaponTheme.Crimson => new ArtPalette(new Color(235, 55, 70), new Color(120, 20, 35), new Color(255, 180, 175)),
				WeaponTheme.Hellstone => new ArtPalette(new Color(255, 125, 35), new Color(190, 40, 15), new Color(255, 230, 160)),
				WeaponTheme.Cobalt => new ArtPalette(new Color(90, 190, 235), new Color(35, 105, 165), new Color(215, 245, 255)),
				WeaponTheme.Mythril => new ArtPalette(new Color(120, 235, 180), new Color(45, 140, 115), new Color(225, 255, 240)),
				WeaponTheme.Adamantite => new ArtPalette(new Color(235, 75, 150), new Color(140, 30, 90), new Color(255, 210, 235)),
				WeaponTheme.Hallowed => new ArtPalette(new Color(255, 240, 175), new Color(150, 215, 255), new Color(255, 255, 255)),
				WeaponTheme.Chlorophyte => new ArtPalette(new Color(140, 235, 90), new Color(60, 140, 55), new Color(230, 255, 205)),
				WeaponTheme.Spectre => new ArtPalette(new Color(160, 230, 255), new Color(70, 130, 180), new Color(240, 255, 255)),
				WeaponTheme.Shroomite => new ArtPalette(new Color(110, 225, 205), new Color(45, 120, 125), new Color(220, 255, 250)),
				WeaponTheme.Solar => new ArtPalette(new Color(255, 170, 50), new Color(210, 60, 20), new Color(255, 240, 185)),
				WeaponTheme.Vortex => new ArtPalette(new Color(95, 235, 185), new Color(20, 125, 110), new Color(215, 255, 235)),
				WeaponTheme.Nebula => new ArtPalette(new Color(255, 90, 205), new Color(140, 40, 195), new Color(255, 215, 245)),
				WeaponTheme.Stardust => new ArtPalette(new Color(95, 180, 255), new Color(40, 90, 225), new Color(225, 245, 255)),
				WeaponTheme.Ice => new ArtPalette(new Color(160, 225, 255), new Color(70, 130, 225), new Color(240, 252, 255)),
				WeaponTheme.Jungle => new ArtPalette(new Color(170, 220, 70), new Color(80, 130, 40), new Color(240, 255, 200)),
				WeaponTheme.Bone => new ArtPalette(new Color(235, 230, 205), new Color(120, 115, 100), new Color(255, 255, 240)),
				WeaponTheme.Pumpkin => new ArtPalette(new Color(255, 150, 45), new Color(130, 65, 20), new Color(255, 225, 165)),
				WeaponTheme.Beetle => new ArtPalette(new Color(140, 210, 175), new Color(60, 100, 90), new Color(230, 250, 240)),
				WeaponTheme.Marine => new ArtPalette(new Color(70, 175, 255), new Color(25, 85, 170), new Color(210, 240, 255)),
				WeaponTheme.Bee => new ArtPalette(new Color(255, 220, 90), new Color(180, 130, 25), new Color(255, 250, 205)),
				WeaponTheme.Shadow => new ArtPalette(new Color(120, 90, 190), new Color(45, 30, 80), new Color(200, 185, 235)),
				WeaponTheme.Storm => new ArtPalette(new Color(255, 245, 130), new Color(110, 105, 220), new Color(255, 255, 230)),
				WeaponTheme.Martian => new ArtPalette(new Color(90, 255, 210), new Color(40, 130, 150), new Color(225, 255, 250)),
				WeaponTheme.Pirate => new ArtPalette(new Color(215, 175, 110), new Color(120, 85, 45), new Color(255, 240, 210)),
				WeaponTheme.Goblin => new ArtPalette(new Color(150, 200, 110), new Color(80, 105, 55), new Color(235, 250, 215)),
				WeaponTheme.Luminite => new ArtPalette(new Color(190, 235, 255), new Color(120, 90, 215), new Color(255, 255, 255)),
				WeaponTheme.Wood => new ArtPalette(new Color(190, 140, 85), new Color(110, 75, 45), new Color(245, 220, 175)),
				WeaponTheme.Crystal => new ArtPalette(new Color(215, 150, 255), new Color(120, 60, 190), new Color(250, 235, 255)),
				WeaponTheme.Desert => new ArtPalette(new Color(235, 205, 135), new Color(160, 120, 60), new Color(255, 245, 215)),
				WeaponTheme.Sky => new ArtPalette(new Color(185, 230, 255), new Color(95, 150, 215), new Color(250, 255, 255)),
				_ => new ArtPalette(new Color(255, 250, 220), new Color(160, 160, 170), Color.White),
			};
		}

		/// <summary>The family stored in a projectile's ai slot.</summary>
		public static ArtPalette FromAi(float value) => Of((WeaponTheme)(int)value);
	}
}
