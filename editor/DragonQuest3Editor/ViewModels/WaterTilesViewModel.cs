using DragonQuest3Editor.EditorDataFileOps;

namespace DragonQuest3Editor.ViewModels
{
   public class WaterTilesViewModel : ViewModelBase
   {
      private uint _waterTileTextureIndex;
      public uint WaterTileTextureIndex
      {
         get => _waterTileTextureIndex;
         set => SetProperty( ref _waterTileTextureIndex, value );
      }

      private uint _leftShoreTileTextureIndex;
      public uint LeftShoreTileTextureIndex
      {
         get => _leftShoreTileTextureIndex;
         set => SetProperty( ref _leftShoreTileTextureIndex, value );
      }

      private uint _topShoreTileTextureIndex;
      public uint TopShoreTileTextureIndex
      {
         get => _topShoreTileTextureIndex;
         set => SetProperty( ref _topShoreTileTextureIndex, value );
      }

      private uint _rightShoreTileTextureIndex;
      public uint RightShoreTileTextureIndex
      {
         get => _rightShoreTileTextureIndex;
         set => SetProperty( ref _rightShoreTileTextureIndex, value );
      }

      private uint _bottomShoreTileTextureIndex;
      public uint BottomShoreTileTextureIndex
      {
         get => _bottomShoreTileTextureIndex;
         set => SetProperty( ref _bottomShoreTileTextureIndex, value );
      }

      private uint _leftTopShoreTileTextureIndex;
      public uint LeftTopShoreTileTextureIndex
      {
         get => _leftTopShoreTileTextureIndex;
         set => SetProperty( ref _leftTopShoreTileTextureIndex, value );
      }

      private uint _topRightShoreTileTextureIndex;
      public uint TopRightShoreTileTextureIndex
      {
         get => _topRightShoreTileTextureIndex;
         set => SetProperty( ref _topRightShoreTileTextureIndex, value );
      }

      private uint _rightBottomShoreTileTextureIndex;
      public uint RightBottomShoreTileTextureIndex
      {
         get => _rightBottomShoreTileTextureIndex;
         set => SetProperty( ref _rightBottomShoreTileTextureIndex, value );
      }

      private uint _bottomLeftShoreTileTextureIndex;
      public uint BottomLeftShoreTileTextureIndex
      {
         get => _bottomLeftShoreTileTextureIndex;
         set => SetProperty( ref _bottomLeftShoreTileTextureIndex, value );
      }

      private uint _leftTopRightShoreTileTextureIndex;
      public uint LeftTopRightShoreTileTextureIndex
      {
         get => _leftTopRightShoreTileTextureIndex;
         set => SetProperty( ref _leftTopRightShoreTileTextureIndex, value );
      }

      private uint _topRightBottomShoreTileTextureIndex;
      public uint TopRightBottomShoreTileTextureIndex
      {
         get => _topRightBottomShoreTileTextureIndex;
         set => SetProperty( ref _topRightBottomShoreTileTextureIndex, value );
      }

      private uint _rightBottomLeftShoreTileTextureIndex;
      public uint RightBottomLeftShoreTileTextureIndex
      {
         get => _rightBottomLeftShoreTileTextureIndex;
         set => SetProperty( ref _rightBottomLeftShoreTileTextureIndex, value );
      }

      private uint _bottomLeftTopShoreTileTextureIndex;
      public uint BottomLeftTopShoreTileTextureIndex
      {
         get => _bottomLeftTopShoreTileTextureIndex;
         set => SetProperty( ref _bottomLeftTopShoreTileTextureIndex, value );
      }

      private uint _leftRightShoreTileTextureIndex;
      public uint LeftRightShoreTileTextureIndex
      {
         get => _leftRightShoreTileTextureIndex;
         set => SetProperty( ref _leftRightShoreTileTextureIndex, value );
      }

      private uint _topBottomShoreTileTextureIndex;
      public uint TopBottomShoreTileTextureIndex
      {
         get => _topBottomShoreTileTextureIndex;
         set => SetProperty( ref _topBottomShoreTileTextureIndex, value );
      }

      private uint _allSidesShoreTileTextureIndex;
      public uint AllSidesShoreTileTextureIndex
      {
         get => _allSidesShoreTileTextureIndex;
         set => SetProperty( ref _allSidesShoreTileTextureIndex, value );
      }

      public WaterTilesViewModel() { }

      public WaterTilesViewModel( EditorDataWaterTiles editorDataWaterTiles )
      {
         WaterTileTextureIndex = editorDataWaterTiles.WaterTileTextureIndex;
         LeftShoreTileTextureIndex = editorDataWaterTiles.LeftShoreTileTextureIndex;
         TopShoreTileTextureIndex = editorDataWaterTiles.TopShoreTileTextureIndex;
         RightShoreTileTextureIndex = editorDataWaterTiles.RightShoreTileTextureIndex;
         BottomShoreTileTextureIndex = editorDataWaterTiles.BottomShoreTileTextureIndex;
         LeftTopShoreTileTextureIndex = editorDataWaterTiles.LeftTopShoreTileTextureIndex;
         TopRightShoreTileTextureIndex = editorDataWaterTiles.TopRightShoreTileTextureIndex;
         RightBottomShoreTileTextureIndex = editorDataWaterTiles.RightBottomShoreTileTextureIndex;
         BottomLeftShoreTileTextureIndex = editorDataWaterTiles.BottomLeftShoreTileTextureIndex;
         LeftTopRightShoreTileTextureIndex = editorDataWaterTiles.LeftTopRightShoreTileTextureIndex;
         TopRightBottomShoreTileTextureIndex = editorDataWaterTiles.TopRightBottomShoreTileTextureIndex;
         RightBottomLeftShoreTileTextureIndex = editorDataWaterTiles.RightBottomLeftShoreTileTextureIndex;
         BottomLeftTopShoreTileTextureIndex = editorDataWaterTiles.BottomLeftTopShoreTileTextureIndex;
         LeftRightShoreTileTextureIndex = editorDataWaterTiles.LeftRightShoreTileTextureIndex;
         TopBottomShoreTileTextureIndex = editorDataWaterTiles.TopBottomShoreTileTextureIndex;
         AllSidesShoreTileTextureIndex = editorDataWaterTiles.AllSidesShoreTileTextureIndex;
      }

      public EditorDataWaterTiles GetEditorDataWaterTiles()
      {
         return new EditorDataWaterTiles
         {
            WaterTileTextureIndex = WaterTileTextureIndex,
            LeftShoreTileTextureIndex = LeftShoreTileTextureIndex,
            TopShoreTileTextureIndex = TopShoreTileTextureIndex,
            RightShoreTileTextureIndex = RightShoreTileTextureIndex,
            BottomShoreTileTextureIndex = BottomShoreTileTextureIndex,
            LeftTopShoreTileTextureIndex = LeftTopShoreTileTextureIndex,
            TopRightShoreTileTextureIndex = TopRightShoreTileTextureIndex,
            RightBottomShoreTileTextureIndex = RightBottomShoreTileTextureIndex,
            BottomLeftShoreTileTextureIndex = BottomLeftShoreTileTextureIndex,
            LeftTopRightShoreTileTextureIndex = LeftTopRightShoreTileTextureIndex,
            TopRightBottomShoreTileTextureIndex = TopRightBottomShoreTileTextureIndex,
            RightBottomLeftShoreTileTextureIndex = RightBottomLeftShoreTileTextureIndex,
            BottomLeftTopShoreTileTextureIndex = BottomLeftTopShoreTileTextureIndex,
            LeftRightShoreTileTextureIndex = LeftRightShoreTileTextureIndex,
            TopBottomShoreTileTextureIndex = TopBottomShoreTileTextureIndex,
            AllSidesShoreTileTextureIndex = AllSidesShoreTileTextureIndex
         };
      }
   }
}
