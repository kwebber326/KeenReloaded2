using KeenReloaded2.Constants;
using KeenReloaded2.DialogWindows;
using KeenReloaded2.Entities;
using KeenReloaded2.Entities.Statistics.HighScores;
using KeenReloaded2.Framework.GameEntities.Constructs.Checkpoints;
using KeenReloaded2.Framework.GameEntities.Interfaces;
using KeenReloaded2.Framework.GameEntities.Items;
using KeenReloaded2.Framework.GameEntities.Players;
using KeenReloaded2.Framework.GameEntities.Weapons;
using KeenReloaded2.Framework.GameEntities.WorldMapEntities;
using KeenReloaded2.Framework.GameEventArgs;
using KeenReloaded2.UserControls.InventoryPanel;
using KeenReloaded2.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace KeenReloaded2
{
    public partial class WorldMapPlayerForm : Form
    {
        private WorldMapPlayer _player;
        private CommanderKeen _playerState;
        private CommanderKeenGame _game;
        private const int VIEW_RADIUS = GeneralGameConstants.VIEW_RADIUS;
        private readonly bool _mapMakerMode;
        private readonly string _songOverride;
        private int _maxVisionY;
        private int _maxVisionX;
        private bool _paused;
        private bool _suppressingScrollBars;
        private bool _loadedSavedState;
        private Timer _gameUpdateTimer;
        private KeenReloadedLoadingWindow _loadingWindow;
        private WorldMapObjectiveManager _worldMapObjectiveData
            = new WorldMapObjectiveManager();

        private WorldMapStatusBoard _statusBoard
            = new WorldMapStatusBoard();
        private Timer _statusBoardTimer;
        private const int STATUS_BOARD_MOVE_SPEED = 50;
        private bool _gameStateDialogOpen;
        private bool _isMovingStatusBoard;

        private WorldMapMenuOptionDecision? _menuDecision;


        public WorldMapMenuOptionDecision? MenuDecision => _menuDecision;

        public WorldMapModeMainMenu LastRequestedMenu { get; private set; }

        private void UpdateViewRectangle()
        {
            // pnlGameWindow.AutoScroll = false;
            int x = _player.HitBox.X - VIEW_RADIUS;
            int y = (_player.HitBox.Y - VIEW_RADIUS < 0 ? 0 : _player.HitBox.Y - VIEW_RADIUS);

            if (Math.Abs(x) > _maxVisionX)
                x = x < 0 ? _maxVisionX * -1 : _maxVisionX;
            if (Math.Abs(y) > _maxVisionY)
                y = y < 0 ? _maxVisionY * -1 : _maxVisionY;

            pnlGameWindow.AutoScrollPosition = new Point(x, y);
        }

        private Rectangle GetViewRectangle()
        {
            int x = pnlGameWindow.DisplayRectangle.X * -1;
            int y = pnlGameWindow.DisplayRectangle.Y * -1;
            int width = pnlGameWindow.Width;
            int height = pnlGameWindow.Height;

            return new Rectangle(x, y, width, height);
        }

        private void _game_BackgroundImageRedrawn(object sender, EventArgs e)
        {
            pbBackgroundImage.Image = _game.BackGroundImage;
        }

        private void _statusBoardTimer_Tick(object sender, EventArgs e)
        {
            int boardY = _statusBoard.Location.Y;
            if (_gameStateDialogOpen)
            {
                if (boardY < 0)
                {
                    if (boardY >= STATUS_BOARD_MOVE_SPEED * -1)
                        _statusBoard.Location = new Point(
                            _statusBoard.Location.X, 0);
                    else
                        _statusBoard.Location = new Point(
                            _statusBoard.Location.X, boardY + STATUS_BOARD_MOVE_SPEED);
                }
                else
                {
                    _isMovingStatusBoard = false;
                    _statusBoardTimer.Stop();
                }
            }
            else
            {
                if (boardY > _statusBoard.Size.Height * -1)
                {
                    if (boardY <= (_statusBoard.Size.Height * -1) + STATUS_BOARD_MOVE_SPEED)
                        _statusBoard.Location = new Point(
                            _statusBoard.Location.X, _statusBoard.Size.Height * -1);
                    else
                        _statusBoard.Location = new Point(
                            _statusBoard.Location.X, boardY - STATUS_BOARD_MOVE_SPEED);
                }
                else
                {
                    _isMovingStatusBoard = false;
                    _statusBoardTimer.Stop();
                    if (!_gameUpdateTimer.Enabled)
                        _gameUpdateTimer.Start();
                    this.Controls.Remove(_statusBoard);
                }
            }
        }

        private void _gameUpdateTimer_Tick(object sender, EventArgs e)
        {
            if (_loadedSavedState)
            {
                PauseGame();
            }
            if (!_paused && !_game.IsDisposed)
            {
                var rectangle = GetViewRectangle();
                var oldFrame = pbGameImage.Image;
                pbGameImage.Image = _game.UpdateGame(rectangle);
                oldFrame?.Dispose();
            }
        }

        public WorldMapPlayerForm()
        {
            InitializeComponent();
        }

        public WorldMapPlayerForm(MapMakerData data, bool mapMakerMode, WorldMapObjectiveManager objectiveData = null)
        {
            InitializeComponent();
            _worldMapObjectiveData = objectiveData ?? new WorldMapObjectiveManager();
            _loadingWindow = new KeenReloadedLoadingWindow();
            _loadingWindow.WorldMapLoadError += _loadingWindow_WorldMapLoadError;
            if (MapUtility.LoadWorldMapMusic(data.MapName, out string music))
            {
                _songOverride = music;
                _loadingWindow.ChangeSong(music);
            }

            InitializeGameData(data);
            _mapMakerMode = mapMakerMode;
            pbBackgroundImage.SendToBack();
            pbGameImage.Parent = pbBackgroundImage;
            pbBackgroundImage.Image = _game.BackGroundImage;
            pbGameImage.Location = new Point(0, 0);
            _worldMapObjectiveData.GameBeaten += _worldMapObjectiveData_GameBeaten;

        }

        public WorldMapPlayerForm(WorldMapSaveState state)
        {
            InitializeComponent();
            _worldMapObjectiveData = state.WorldObjectiveState;
            _loadingWindow = new KeenReloadedLoadingWindow();
            _loadingWindow.WorldMapLoadError += _loadingWindow_WorldMapLoadError;
            if (MapUtility.LoadWorldMapMusic(state.WorldMapData.MapName, out string music))
            {
                _songOverride = music;
                _loadingWindow.ChangeSong(music);
            }

            LoadSavedState(state);
            _mapMakerMode = false;
            pbBackgroundImage.SendToBack();
            pbGameImage.Parent = pbBackgroundImage;
            pbBackgroundImage.Image = _game.BackGroundImage;
            pbGameImage.Location = new Point(0, 0);
            _worldMapObjectiveData.GameBeaten += _worldMapObjectiveData_GameBeaten;
            //if (state.LevelData != null)
            //{
            //    IWorldMapLevel level = _game.Map.MapData.Select(d => d.GameObject)
            //        .OfType<IWorldMapLevel>().FirstOrDefault(l => l.LevelName == state.LevelData.MapName.Replace(".txt", ""));

            //    if (level != null)
            //    {
            //        InitializeGameState();
            //        _game_LevelEntered(level, EventArgs.Empty);
            //    }
            //}
            //else
            //{
            //    _loadedSavedState = true;
            //}
            _loadedSavedState = true;
        }

        private void PauseGame()
        {
            _paused = true;
            _gameUpdateTimer?.Stop();
            KeenReloadedMessageWindow messageWindow
                = new KeenReloadedMessageWindow("Paused", 1000);
            messageWindow.ShowDialog();
            _paused = false;
            _loadedSavedState = false;
            _gameUpdateTimer?.Start();
        }

        private void _worldMapObjectiveData_GameBeaten(object sender, EventArgs e)
        {
            _worldMapObjectiveData.GameBeaten -= _worldMapObjectiveData_GameBeaten;
            if (!_mapMakerMode)
            {
                IHighScore score = new WorldModeHighScore(string.Empty, _game.Map.MapName, _playerState?.Points ?? 0);
                HighScoreForm highScoreForm = score != null
                    ? new HighScoreForm(score, MainMenuConstants.OPTION_LABEL_WORLD_MODE, _game?.Map?.MapName)
                    : new HighScoreForm(MainMenuConstants.OPTION_LABEL_WORLD_MODE, _game?.Map?.MapName);
                highScoreForm.ShowDialog();
            }
            this.Close();
        }

        private void _loadingWindow_WorldMapLoadError(object sender, EventArgs e)
        {
            HandleMapError("Error loading level");
        }

        private void WorldMapPlayerForm_Load(object sender, EventArgs e)
        {
            InitializeGameState();
            UpdateViewRectangle();
        }

        private void _keen_KeenMoved(object sender, EventArgs e)
        {
            UpdateViewRectangle();
        }

        private void PnlGameWindow_MouseWheel(object sender, MouseEventArgs e)
        {
            this.UpdateViewRectangle();
        }

        private void LoadSavedState(WorldMapSaveState state)
        {
            if (_game != null)
            {
                _game.BackgroundImageRedrawn -= _game_BackgroundImageRedrawn;
                _game.LevelEntered -= _game_LevelEntered;
                _game.Dispose();
            }

            _game = new CommanderKeenGame(state.WorldMapData);
            pbBackgroundImage.Image = _game.BackGroundImage;
            _game.BackgroundImageRedrawn += _game_BackgroundImageRedrawn;
            _game.LevelEntered += _game_LevelEntered;
            var gameObjects = state.WorldMapData.MapData.Select(d => d.GameObject);

            _player = gameObjects.OfType<WorldMapPlayer>().FirstOrDefault();
            var worldMapItems = state.PlayerInventoryState.WorldMapItems ?? new List<WorldMapItemType>();
            foreach (var item in worldMapItems)
            {
                _player.AcquireItem(item);
            }

            var weaponSet = state.PlayerInventoryState.PlayerWeapons ?? new List<NeuralStunner>()
            {
                new NeuralStunner(null, Rectangle.Empty)
            };

            _playerState = new CommanderKeen(new Rectangle(), null, Framework.Enums.Direction.LEFT,
                state.PlayerInventoryState.PlayerLives, state.PlayerInventoryState.PlayerPoints);

            _playerState.InitializeWeapons(weaponSet);

            if (state.BeatenLevels.Any())
            {
                var beatenLevels = _game.Map.MapData.Select(g => g.GameObject)
                    .OfType<Checkpoint>()?
                    .Where(c => state.BeatenLevels.Contains(c.ToString())).ToList() ?? new List<Checkpoint>();
                foreach (var level in beatenLevels)
                {
                    var activator = level as IActivator;
                    if (activator != null)
                    {
                        activator.Toggle();
                    }
                }
            }

            _maxVisionY = _game.Map.MapSize.Height - VIEW_RADIUS;
            _maxVisionX = _game.Map.MapSize.Width - VIEW_RADIUS;
        }

        private void InitializeGameData(MapMakerData data)
        {
            if (_game != null)
            {
                _game.BackgroundImageRedrawn -= _game_BackgroundImageRedrawn;
                _game.LevelEntered -= _game_LevelEntered;
                _game.Dispose();
            }

            _game = new CommanderKeenGame(data);
            pbBackgroundImage.Image = _game.BackGroundImage;
            _game.BackgroundImageRedrawn += _game_BackgroundImageRedrawn;
            _game.LevelEntered += _game_LevelEntered;
            var gameObjects = data.MapData.Select(d => d.GameObject);

            _player = gameObjects.OfType<WorldMapPlayer>().FirstOrDefault();

            _maxVisionY = _game.Map.MapSize.Height - VIEW_RADIUS;
            _maxVisionX = _game.Map.MapSize.Width - VIEW_RADIUS;
        }

        private void _game_LevelEntered(object sender, EventArgs e)
        {
            _gameUpdateTimer.Stop();
            IWorldMapLevel level = sender as IWorldMapLevel;

            if (level != null && string.IsNullOrEmpty(level.LevelName))
            {
                _gameUpdateTimer.Start();
                return;
            }

            if (level == null || !_loadingWindow.IsMapValid(level.LevelName))
            {
                HandleMapError("Error loading level");
                return;
            }

            string levelName = level.LevelName;
            string levelEntryText = level.LevelEntryText;
            string episode = level.Episode;
            string music = level.Music;
            _player.ClearAllKeyPressStates();

            if (string.IsNullOrEmpty(levelName))
            {
                _gameUpdateTimer.Start();
                return;
            }

            _loadingWindow.LoadLevel(levelName, episode, levelEntryText);
            if (_loadingWindow.DialogResult == DialogResult.OK)
            {
                Form1 form1 = new Form1(
                   MainMenuConstants.OPTION_LABEL_NORMAL_MODE,
                   _loadingWindow.MapData, true, true, _playerState, music);
                form1.WorldMapPath = _game.Map.MapPath;
                form1.WorldMapState = BuildSaveState();
                form1.KeenStateChanged += Form1_KeenStateChanged;
                form1.ShowDialog();
                form1.KeenStateChanged -= Form1_KeenStateChanged;
                var settings = FileIOUtility.LoadAudioSettings();
                if (settings.Music) _loadingWindow.UnmuteMusic();
                else _loadingWindow.MuteMusic();

                if (settings.Sounds) _loadingWindow.UnMuteSounds();
                else _loadingWindow.MuteSounds();

                if (form1.LevelCompleted)
                {
                    ProcessLevelCompletion(level, levelName, form1.LoadedMapData);
                    EmitSongOverrideEventForWorldMapMusic();
                    _gameUpdateTimer.Start();
                    if (level is BarrierLevel)
                    {
                        ((BarrierLevel)level).Deactivate();
                    }
                }
                else if (form1.GameOver)
                {
                    if (form1.MenuDecision == WorldMapMenuOptionDecision.START_NEW
                        || form1.MenuDecision == WorldMapMenuOptionDecision.LOAD_EXISTING)
                    {
                        _menuDecision = form1.MenuDecision;
                        this.LastRequestedMenu = form1.LastRequestedMenu;
                        this.Close();
                    }
                    else if (form1.MenuDecision == WorldMapMenuOptionDecision.QUIT)
                    {
                        this.Close();
                    }
                    else if (form1.MenuDecision == null)
                    {
                        //TODO: Insert game over animation here and await the closing of the 
                        //gameover animation form before closing
                        this.Close();
                    }
                    else if (form1.MenuDecision == WorldMapMenuOptionDecision.LOAD_EXISTING)
                    {

                    }
                }
                else
                {
                    _gameUpdateTimer.Start();
                    EmitSongOverrideEventForWorldMapMusic();
                }
            }
        }

        private void ProcessLevelCompletion(IWorldMapLevel level, string levelName, MapMakerData mapData)
        {
            _game.MarkLevelComplete(level);
            var worldMapGameObjects = _game.Map.MapData.Select(d => d.GameObject);
            var levelGameObjects = mapData.MapData.Select(d => d.GameObject);

            //activators
            var activatorObjectives = levelGameObjects.Where(g =>
            {
                if (!(g is ILevelObjective))
                    return false;

                if (g is IActivator)
                {
                    var act = g as IActivator;
                    return !act.IsActive;
                }

                return true;
            }).ToList();
            var relevantActivateables = worldMapGameObjects.OfType<IActivateable>()?.ToList();
            _worldMapObjectiveData.UpdateWorldMapObjectives(levelName, _player, activatorObjectives, relevantActivateables);

            //items
            var itemObjectives = levelGameObjects.Where(l => l is IItemLevelObjective
                && ((IItemLevelObjective)l).ObjectiveComplete).OfType<ISprite>();
            if (itemObjectives.Any())
            {
                _worldMapObjectiveData.UpdateWorldMapObjectives(levelName, _player,
                   itemObjectives.ToList());
            }
            //end goals
            var endGoalObjectives = levelGameObjects.OfType<ILevelObjective>();
            if (endGoalObjectives.Any())
            {
                var endGoalObjects = endGoalObjectives.Where(
                    e => e.EventType == Framework.Enums.ObjectiveEventType.LEVEL_EXIT
                     && e.ObjectiveComplete)
                    .OfType<ISprite>();
                if (endGoalObjects.Any())
                {
                    _worldMapObjectiveData.UpdateWorldMapObjectives(levelName, _player,
                        endGoalObjects.ToList());
                }
            }
        }

        private void HandleMapError(string message)
        {
            _player.ClearAllKeyPressStates();

            EventStore<SoundPlayEventArgs>.Publish(MapMakerConstants.EventStoreEventNames.EVENT_SOUND_PLAY,
              new SoundPlayEventArgs()
              {
                  SenderPosition = null,
                  Sound = GeneralGameConstants.Sounds.KEEN_ACCESS_DENIED
              });

            KeenReloadedErrorMessageWindow errorMessageWindow =
                new KeenReloadedErrorMessageWindow(message);

            errorMessageWindow.ShowDialog();

            if (!_gameUpdateTimer.Enabled)
                _gameUpdateTimer.Start();
        }

        private void Form1_KeenStateChanged(object sender, Framework.GameEventArgs.ObjectEventArgs e)
        {
            _playerState = e?.ObjectSprite as CommanderKeen;
        }

        protected override bool IsInputKey(Keys keyData)
        {
            return base.IsInputKey(keyData);
        }

        private void DetachEvents()
        {
            if (_player != null)
            {
                _player.Moved -= _keen_KeenMoved;
            }
            if (_gameUpdateTimer != null)
            {
                _gameUpdateTimer.Tick -= _gameUpdateTimer_Tick;
            }
            if (_statusBoardTimer != null)
            {
                _statusBoardTimer.Tick -= _statusBoardTimer_Tick;
            }
            _statusBoard.KeyUp -= WorldMapPlayerForm_KeyUp;
            pnlGameWindow.SizeChanged -= PnlGameWindow_SizeChanged;
            pnlGameWindow.Scroll -= PnlGameWindow_Scroll;
            pnlGameWindow.MouseWheel -= PnlGameWindow_MouseWheel;
            this.MouseWheel -= PnlGameWindow_MouseWheel;

            if (_game != null && !_game.IsDisposed)
            {
                _game.BackgroundImageRedrawn -= _game_BackgroundImageRedrawn;
                _game.LevelEntered -= _game_LevelEntered;
            }

            _worldMapObjectiveData.GameBeaten -= _worldMapObjectiveData_GameBeaten;
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.Up:
                case Keys.Down:
                case Keys.Left:
                case Keys.Right:
                    KeyEventArgs args = new KeyEventArgs(keyData);
                    base.OnKeyDown(args);
                    break;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void DisposeBitmaps()
        {
            // Only dispose if the image hasn't already been disposed by another component
            try
            {
                var tmp = pbGameImage.Image;
                pbGameImage.Image = null;
                if (tmp != null && !IsImageDisposed(tmp))
                    tmp.Dispose();
            }
            catch { /* Already disposed */ }

            try
            {
                var tmp2 = pbBackgroundImage.Image;
                pbBackgroundImage.Image = null;
                if (tmp2 != null && !IsImageDisposed(tmp2))
                    tmp2.Dispose();
            }
            catch { /* Already disposed */ }
        }

        private bool IsImageDisposed(Image image)
        {
            try
            {
                // Try to access a property - will throw if disposed
                var _ = image.Width;
                return false;
            }
            catch
            {
                return true;
            }
        }

        private void InitializeGameState()
        {
            // Dispose old timer if it exists
            if (_gameUpdateTimer != null)
            {
                _gameUpdateTimer.Stop();
                _gameUpdateTimer.Dispose();
            }
            if (_statusBoardTimer != null)
            {
                _statusBoardTimer.Stop();
                _statusBoardTimer.Dispose();
            }

            _gameUpdateTimer = new Timer();
            _gameUpdateTimer.Interval = 50;
            _gameUpdateTimer.Tick += _gameUpdateTimer_Tick;
            _gameUpdateTimer.Start();

            _isMovingStatusBoard = false;
            _gameStateDialogOpen = false;
            _statusBoardTimer = new Timer();
            _statusBoardTimer.Interval = 50;
            _statusBoardTimer.Tick += _statusBoardTimer_Tick;
            _statusBoard.KeyUp += WorldMapPlayerForm_KeyUp;

            if (_player == null)
            {
                this.Close();
                return;
            }

            _player.Moved += _keen_KeenMoved;
            _player.PlayerError += _player_PlayerError;
            UpdateViewRectangle();
            EnableScrollingWithoutScrollBars();
            pnlGameWindow.SizeChanged += PnlGameWindow_SizeChanged;
            pnlGameWindow.Scroll += PnlGameWindow_Scroll; ;
            pnlGameWindow.MouseWheel += PnlGameWindow_MouseWheel;
            this.MouseWheel += PnlGameWindow_MouseWheel;
        }

        private void EnableScrollingWithoutScrollBars()
        {
            if (_suppressingScrollBars)
                return;

            _suppressingScrollBars = true;
            try
            {
                pnlGameWindow.AutoScroll = false;
                pnlGameWindow.HorizontalScroll.Maximum = 0;
                pnlGameWindow.VerticalScroll.Maximum = 0;
                pnlGameWindow.AutoScroll = true;
            }
            finally
            {
                _suppressingScrollBars = false;
            }
        }

        private void PnlGameWindow_SizeChanged(object sender, EventArgs e)
        {
            EnableScrollingWithoutScrollBars();
            this.UpdateViewRectangle();
        }

        private void PnlGameWindow_Scroll(object sender, ScrollEventArgs e)
        {
            this.UpdateViewRectangle();
        }

        private void _player_PlayerError(object sender, string e)
        {
            HandleMapError(e);
        }

        private void WorldMapPlayerForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Stop timers
            if (_gameUpdateTimer != null)
            {
                _gameUpdateTimer.Stop();
                _gameUpdateTimer.Dispose();
            }

            // Detach all event handlers
            DetachEvents();

            //dispose sound player
            _loadingWindow.KillMusicPlayer();
        }

        private void WorldMapPlayerForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            this.DisposeBitmaps();

            if (_game != null && !_game.IsDisposed)
                _game.Dispose();
        }

        private void WorldMapPlayerForm_KeyDown(object sender, KeyEventArgs e)
        {
            _game.SetKeyPressed(e.KeyCode.ToString(), true);
            if (e.KeyCode == Keys.Alt)
            {
                e.SuppressKeyPress = true;
                this.Focus();
            }
        }

        private void WorldMapPlayerForm_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                OpenGameIODialog();
            }
            else if (e.KeyCode == Keys.Enter)
            {
                if (_isMovingStatusBoard)
                    return;

                if (_gameStateDialogOpen) CloseGameStateDialog();
                else OpenGameStateDialog();
            }

            _game.SetKeyPressed(e.KeyCode.ToString(), false);
        }

        private void EmitSongOverrideEventForWorldMapMusic()
        {
            var settings = FileIOUtility.LoadAudioSettings();
            if (_songOverride != null)
            {
                settings.SelectedSong = _songOverride;
                EventStore<AudioSettings>.Publish(
                    MapMakerConstants.EventStoreEventNames.EVENT_AUDIO_SETTINGS_CHANGED,
                    settings);
            }
        }

        public void PublishSoundPlayEvent(string soundName)
        {
            SoundPlayEventArgs soundPlayEventArgs = new SoundPlayEventArgs()
            {
                SenderPosition = null,
                Sound = soundName
            };
            EventStore<SoundPlayEventArgs>.Publish(MapMakerConstants.EventStoreEventNames.EVENT_SOUND_PLAY,
                soundPlayEventArgs);
        }

        private void CloseGameStateDialog()
        {
            this.PublishSoundPlayEvent(GeneralGameConstants.Sounds.STATUS_BOARD_PAN_UP);
            _player.ClearAllKeyPressStates();
            _gameStateDialogOpen = false;
            _isMovingStatusBoard = true;
            _statusBoardTimer.Start();
        }


        private void OpenGameStateDialog()
        {
            this.PublishSoundPlayEvent(GeneralGameConstants.Sounds.STATUS_BOARD_PAN_DOWN);
            _player.ClearAllKeyPressStates();
            _statusBoard.WritePlayerStatus(_game.Map.MapName,
                _worldMapObjectiveData.LevelObjectives, _playerState, _player);
            _statusBoard.Location = new Point((this.Width / 2) - (_statusBoard.Width / 2),
                _statusBoard.Height * -1);
            this.Controls.Add(_statusBoard);
            _statusBoard.BringToFront();
            _statusBoard.BringToFront();
            _gameUpdateTimer.Stop();
            _gameStateDialogOpen = true;
            _isMovingStatusBoard = true;
            _statusBoardTimer.Start();
        }

        private WorldMapSaveState BuildSaveState()
        {
            WorldMapSaveState saveState = new WorldMapSaveState();
            saveState.WorldObjectiveState = this._worldMapObjectiveData;
            saveState.WorldMapData = this._game.Map;
            saveState.LevelData = null;
            saveState.PlayerInventoryState = new WorldMapPlayerInventoryState()
            {
                PlayerGems = _playerState?.Gems ?? new List<Gem>(),
                PlayerLives = _playerState?.Lives ?? 3,
                PlayerPoints = _playerState?.Points ?? 0,
                PlayerWeapons = _playerState?.Weapons ?? new List<NeuralStunner>()
                {
                    new NeuralStunner(null, Rectangle.Empty, 5)
                },
                WorldMapItems = _player?.ItemsAcquired?.ToList() ?? new List<WorldMapItemType>()
            };
            saveState.BeatenLevels = saveState.WorldMapData.MapData
                .Select(d => d.GameObject).OfType<Checkpoint>()?
                .Where(c => c.IsCheckPointHit)?
                .Select(w => w.ToString())?.ToList() ?? new List<string>();

            return saveState;
        }

        private void OpenGameIODialog()
        {
            _paused = !_paused;
            if (_paused)
            {
                WorldMapSaveState state = BuildSaveState();
                WorldMapModeMainMenu menu = new WorldMapModeMainMenu(_game.Map.MapPath, true, _songOverride, state);
                var result = menu.ShowDialog();
                this.LastRequestedMenu = menu;
                if (result == DialogResult.Cancel)
                {
                    _paused = false;
                }
                else if (result == DialogResult.Abort)
                {
                    _menuDecision = menu.MenuDecision;
                    this.Close();
                }
            }
        }
    }
}
