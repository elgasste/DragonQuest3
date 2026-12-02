using System.Runtime.InteropServices;

namespace DragonQuest3Editor.GameDataFileOps
{
   [StructLayout(LayoutKind.Sequential, Pack = 1)]
   public struct GameDataNpcInfo
   {
      public uint TileIndex;
      public int Width;
      public int Height;
      public int SpriteOffsetX;
      public int SpriteOffsetY;
      public int Direction;
      public uint SpriteTextureIndex;
      public int Wanders;
   }
}
