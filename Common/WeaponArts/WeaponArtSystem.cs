using System.Collections.Generic;
using DynamicsImprovments.Common.Integration;
using Microsoft.Xna.Framework.Input;
using Terraria;
using Terraria.GameInput;
using Terraria.Localization;
using Terraria.ModLoader;

namespace DynamicsImprovments.Common.WeaponArts
{
	public class WeaponArtSystem : ModSystem
	{
		/// <summary>Always works, even while MultiEquip owns the mouse buttons.</summary>
		private const Keys FallbackKey = Keys.F;

		/// <summary>Switches the twin arts between running in sequence and all at once.</summary>
		private const Keys ToggleModeKey = Keys.Q;

		public static readonly List<WeaponArt> Arts = new();

		public static ModKeybind Keybind { get; private set; }

		// tModLoader never assigns a keybind's default on its own (it is only offered by the
		// "Reset" button in Controls), so while nothing is bound the arts use F and the middle
		// mouse button. MultiEquip maps its own items to the middle button, so while it is running
		// only F is left.
		private static bool IsBound => Keybind.GetAssignedKeys().Count > 0;

		private static bool MiddleMouseFree => !MultiEquipApi.IsActive(Main.LocalPlayer);

		public static bool JustPressed
		{
			get
			{
				if (IsBound)
				{
					return Keybind.JustPressed;
				}

				return FallbackJustPressed || (MiddleMouseFree && PlayerInput.Triggers.JustPressed.MouseMiddle);
			}
		}

		public static bool Current
		{
			get
			{
				if (IsBound)
				{
					return Keybind.Current;
				}

				return FallbackHeld || (MiddleMouseFree && PlayerInput.Triggers.Current.MouseMiddle);
			}
		}

		private static bool FallbackHeld => !PlayerInput.WritingText && Main.keyState.IsKeyDown(FallbackKey);

		private static bool FallbackJustPressed => FallbackHeld && !Main.oldKeyState.IsKeyDown(FallbackKey);

		public static ModKeybind ToggleModeKeybind { get; private set; }

		private static bool ToggleModeBound => ToggleModeKeybind.GetAssignedKeys().Count > 0;

		public static bool ToggleModeJustPressed
		{
			get
			{
				if (ToggleModeBound)
				{
					return ToggleModeKeybind.JustPressed;
				}

				return !PlayerInput.WritingText && Main.keyState.IsKeyDown(ToggleModeKey) && !Main.oldKeyState.IsKeyDown(ToggleModeKey);
			}
		}

		public static string ToggleModeKeyName => ToggleModeBound ? ToggleModeKeybind.GetAssignedKeys()[0] : ToggleModeKey.ToString();

		public static string KeyName
		{
			get
			{
				if (IsBound)
				{
					string key = Keybind.GetAssignedKeys()[0];
					return key == "Mouse3" ? Language.GetTextValue("tModLoader.MouseMiddle") : key;
				}

				string fallback = FallbackKey.ToString();

				return MiddleMouseFree
					? $"{fallback} / {Language.GetTextValue("tModLoader.MouseMiddle")}"
					: fallback;
			}
		}

		public override void Load()
		{
			Keybind = KeybindLoader.RegisterKeybind(Mod, "WeaponArt", "Mouse3");
			ToggleModeKeybind = KeybindLoader.RegisterKeybind(Mod, "ToggleArtMode", ToggleModeKey.ToString());
		}

		public override void PostSetupContent()
		{
			MultiEquipApi.Load();
		}

		public override void Unload()
		{
			Keybind = null;
			ToggleModeKeybind = null;
			Arts.Clear();
			MultiEquipApi.Unload();
		}

		public static WeaponArt GetArt(Item item)
		{
			if (item == null || item.IsAir)
			{
				return null;
			}

			WeaponArt best = null;

			foreach (WeaponArt art in Arts)
			{
				if ((best == null || art.Priority > best.Priority) && art.AppliesTo(item))
				{
					best = art;
				}
			}

			return best;
		}
	}
}
