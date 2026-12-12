using System.Runtime.InteropServices;

namespace DragonQuest3Editor.GameDataFileOps
{
   [StructLayout(LayoutKind.Sequential, Pack = 1)]
   public struct GameDataActiveSpriteTextureSet
   {
      public GameDataActiveSpriteTextureSetHeader Header;
      public GameDataActiveSpriteTexture[] Textures;
   }
}
