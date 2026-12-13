using DragonQuest3Editor.GameDataFileOps;
using System.Collections.ObjectModel;
using System.Linq;

namespace DragonQuest3Editor.ViewModels
{
   public class StartupInfoViewModel : ViewModelBase
   {
      private uint _playerCount;
      public uint PlayerCount
      {
         get => _playerCount;
         set
         {
            var clampedValue = Math.Clamp( value, 1, Constants.MaxPlayers );
            SetProperty( ref _playerCount, clampedValue );
         }
      }

      private int _playerSpriteSizeX;
      public int PlayerSpriteSizeX
      {
         get => _playerSpriteSizeX;
         set
         {
            var clampedValue = Math.Clamp( value, 1, (int)Constants.SpriteFrameSize );
            SetProperty( ref _playerSpriteSizeX, clampedValue );
         }
      }

      private int _playerSpriteSizeY;
      public int PlayerSpriteSizeY
      {
         get => _playerSpriteSizeY;
         set
         {
            var clampedValue = Math.Clamp( value, 1, (int)Constants.SpriteFrameSize );
            SetProperty( ref _playerSpriteSizeY, clampedValue );
         }
      }

      private int _playerSpriteOffsetX;
      public int PlayerSpriteOffsetX
      {
         get => _playerSpriteOffsetX;
         set => SetProperty( ref _playerSpriteOffsetX, value );
      }

      private int _playerSpriteOffsetY;
      public int PlayerSpriteOffsetY
      {
         get => _playerSpriteOffsetY;
         set => SetProperty( ref _playerSpriteOffsetY, value );
      }

      public ObservableCollection<TileMapViewModel> TileMapViewModels { get; }

      private TileMapViewModel? _selectedStartTileMap;
      public TileMapViewModel? SelectedStartTileMap
      {
         get => _selectedStartTileMap;
         set
         {
            if ( SetProperty( ref _selectedStartTileMap, value ) )
            {
               StartTileMapTileIndex = 0;
            }
         }
      }

      private uint _startTileMapTileIndex;
      public uint StartTileMapTileIndex
      {
         get => _startTileMapTileIndex;
         set => SetProperty( ref _startTileMapTileIndex, value );
      }

      private int _startPlayerDirection;
      public int StartPlayerDirection
      {
         get => _startPlayerDirection;
         set => SetProperty( ref _startPlayerDirection, value );
      }

      private int _isAM;
      public int IsAM
      {
         get => _isAM;
         set => SetProperty( ref _isAM, value );
      }

      private float _daylightFactor;
      public float DaylightFactor
      {
         get => _daylightFactor;
         set => SetProperty( ref _daylightFactor, value );
      }

      public StartupInfoViewModel( GameDataStartupInfo gameDataStartupInfo, ObservableCollection<TileMapViewModel> tileMapViewModels )
      {
         TileMapViewModels = tileMapViewModels;

         PlayerCount = gameDataStartupInfo.PlayerCount;
         PlayerSpriteSizeX = gameDataStartupInfo.PlayerSpriteSizeX;
         PlayerSpriteSizeY = gameDataStartupInfo.PlayerSpriteSizeY;
         PlayerSpriteOffsetX = gameDataStartupInfo.PlayerSpriteOffsetX;
         PlayerSpriteOffsetY = gameDataStartupInfo.PlayerSpriteOffsetY;
         SelectedStartTileMap = TileMapViewModels.FirstOrDefault( vm => vm.Id == gameDataStartupInfo.StartTileMapId );
         StartTileMapTileIndex = gameDataStartupInfo.StartTileMapTileIndex;
         StartPlayerDirection = gameDataStartupInfo.StartPlayerDirection;
         IsAM = gameDataStartupInfo.IsAM;
         DaylightFactor = gameDataStartupInfo.DaylightFactor;
      }

      public GameDataStartupInfo GetGameDataStartupInfo()
      {
         GameDataStartupInfo gameDataStartupInfo = new()
         {
            PlayerCount = PlayerCount,
            PlayerSpriteSizeX = PlayerSpriteSizeX,
            PlayerSpriteSizeY = PlayerSpriteSizeY,
            PlayerSpriteOffsetX = PlayerSpriteOffsetX,
            PlayerSpriteOffsetY = PlayerSpriteOffsetY,
            StartTileMapId = SelectedStartTileMap?.Id ?? 0,
            StartTileMapTileIndex = StartTileMapTileIndex,
            StartPlayerDirection = StartPlayerDirection,
            IsAM = IsAM,
            DaylightFactor = DaylightFactor
         };

         return gameDataStartupInfo;
      }
   }
}
