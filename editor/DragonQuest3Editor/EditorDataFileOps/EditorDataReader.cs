using System.IO;
using System.Text.Json;

namespace DragonQuest3Editor.EditorDataFileOps
{
   public class EditorDataReader
   {
      public static EditorData GetDefaultEditorData()
      {
         return new EditorData();
      }

      public EditorData ReadFromFile( string filePath )
      {
         if ( !File.Exists( filePath ) )
         {
            throw new FileNotFoundException( $"Editor data file not found: {filePath}" );
         }

         string json = File.ReadAllText( filePath );
         return JsonSerializer.Deserialize<EditorData>( json ) ?? GetDefaultEditorData();
      }
   }
}