using System.IO;
using System.Runtime.InteropServices;

namespace DragonQuest3Editor.GameDataFileOps
{
   public class GameDataWriter
   {
      public void WriteToFile( GameData gameData, string filePath )
      {
         using FileStream fs = new( filePath, FileMode.Create, FileAccess.Write );

         WriteHeader( fs, ref gameData.Header );
      }

      private void WriteHeader( FileStream fs, ref GameDataHeader header )
      {
         ReadOnlySpan<byte> bytes = MemoryMarshal.AsBytes( MemoryMarshal.CreateReadOnlySpan( ref header, 1 ) );
         fs.Write( bytes );
      }
   }
}
