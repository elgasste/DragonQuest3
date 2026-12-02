using System.Runtime.InteropServices;

namespace DragonQuest3Editor.GameData
{
   [StructLayout(LayoutKind.Sequential, Pack = 1)]
   public struct GameDataActiveSpriteTextureSet
   {
      public GameDataActiveSpriteTextureSetHeader Header;
      public uint[] Pixels;
   }
}
