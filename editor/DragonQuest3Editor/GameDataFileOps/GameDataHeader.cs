using System.Runtime.InteropServices;

namespace DragonQuest3Editor.GameDataFileOps
{
   [StructLayout(LayoutKind.Sequential, Pack = 1)]
   public struct GameDataHeader
   {
      public byte MagicNumber0;
      public byte MagicNumber1;
      public byte MagicNumber2;
      public byte MagicNumber3;
      public GameDataVersion Version;
      public GameDataFileOffsets FileOffsets;
   }
}
