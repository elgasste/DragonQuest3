using System.Runtime.InteropServices;

namespace DragonQuest3Editor.GameDataFileOps
{
   [StructLayout(LayoutKind.Sequential, Pack = 1)]
   public struct GameDataActiveSpriteTexture
   {
      [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 8)]
      public string Name;

      public uint[] Pixels;
   }
}
