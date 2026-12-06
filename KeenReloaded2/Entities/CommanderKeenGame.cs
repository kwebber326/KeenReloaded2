using KeenReloaded.Framework;
using KeenReloaded.Framework.Utilities;
using KeenReloaded2.Constants;
using KeenReloaded2.Entities.DataStructures;
using KeenReloaded2.Entities.ReferenceData;
using KeenReloaded2.Framework.Enums;
using KeenReloaded2.Framework.Factories;
using KeenReloaded2.Framework.GameEntities;
using KeenReloaded2.Framework.GameEntities.AltCharacters;
using KeenReloaded2.Framework.GameEntities.Backgrounds;
using KeenReloaded2.Framework.GameEntities.Constructs;
using KeenReloaded2.Framework.GameEntities.Constructs.Checkpoints;
using KeenReloaded2.Framework.GameEntities.Enemies;
using KeenReloaded2.Framework.GameEntities.Interfaces;
using KeenReloaded2.Framework.GameEntities.Items;
using KeenReloaded2.Framework.GameEntities.Players;
using KeenReloaded2.Framework.GameEntities.Tiles;
using KeenReloaded2.Framework.GameEntities.Weapons;
using KeenReloaded2.Framework.GameEntities.WorldMapEntities;
using KeenReloaded2.Framework.GameEventArgs;
using KeenReloaded2.Framework.Interfaces;
using KeenReloaded2.Utilities;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;

namespace KeenReloaded2.Entities
{
    public class CommanderKeenGame : IDisposable
    {
        private Dictionary<string, bool> _keysPressed;
        private CommanderKeen _keen;
        private WorldMapPlayer _worldMapKeen;
        private OrderedList<ISprite> _gameObjects;
        private OrderedList<ISprite> _backgroundsAndTiles;
        private List<IUpdatable> _updatableGameObjects = new List<IUpdatable>();
        private List<AnimatedBackground> _animatedBackgrounds = new List<AnimatedBackground>();
        private Bitmap _backgroundImage;
        private bool _disposed;

        public event EventHandler BackgroundImageRedrawn;
        public event EventHandler LevelEntered;
        public event EventHandler<string> InGameMessageReceived;

        private Func<ISprite, ISprite, int> _compareFunction = (x1, x2) =>
        {
            if (x1.ZIndex == x2.ZIndex)
                return 0;
            if (x1.ZIndex > x2.ZIndex)
                return 1;

            return -1;
        };
        public CommanderKeenGame(MapMakerData map)
        {
            _keysPressed = new Dictionary<string, bool>();
            _keysPressed.Add("Left", false);
            _keysPressed.Add("Right", false);
            _keysPressed.Add("Up", false);
            _keysPressed.Add("Down", false);
            _keysPressed.Add("ControlKey", false);
            _keysPressed.Add("Space", false);
            _keysPressed.Add("D1", false);
            _keysPressed.Add("D2", false);
            _keysPressed.Add("D3", false);
            _keysPressed.Add("D4", false);
            _keysPressed.Add("D5", false);
            _keysPressed.Add("D6", false);
            _keysPressed.Add("Return", false);
            _keysPressed.Add("ShiftKey", false);
            _keysPressed.Add("Menu", false);
            LevelCompleteObjectives.ClearCheckPointMarker();
            if (map != null && map.MapData != null)
            {
                _keen = map.MapData.Select(d => d.GameObject).OfType<CommanderKeen>().FirstOrDefault();
                if (_keen == null)
                {
                    _worldMapKeen = map.MapData.Select(d => d.GameObject)
                        .OfType<WorldMapPlayer>().FirstOrDefault();
                }
                //populate non backgrounds
                Func<GameObjectMapping, bool> backgroundTypeFunc = (c) => (!c.GameObject?.CanUpdate ?? false) && !(c.GameObject is MapEdgeTile);
                var nonBackGrounds = map.MapData.Where(c => !backgroundTypeFunc(c)).Select(d => d.GameObject).ToList();
                _gameObjects = OrderedList<ISprite>.FromEnumerable(nonBackGrounds, _compareFunction, true);
                //combine all backgrounds into one image
                FillBackGround(map, backgroundTypeFunc);

                //this will get all tiles in front of an animated background to be redrawn
                SetStaticTilesThatWillNeedToBeRedrawn();

                //get updatables
                var updatables = _gameObjects.OfType<IUpdatable>();
                if (updatables.Any())
                    _updatableGameObjects = updatables.ToList();

                //initialize events
                foreach (var obj in _gameObjects)
                {
                    this.RegisterItemEventsForObject(obj);
                }
                foreach (var obj in _backgroundsAndTiles)
                {
                    this.RegisterItemEventsForObject(obj);
                }
                //initialize any enemy spawners placed on the map
                var enemySpawners = _gameObjects.OfType<EnemySpawner>();
                if (enemySpawners.Any())
                {
                    var biomeTiles = _backgroundsAndTiles.OfType<IBiomeTile>()?.ToList()
                        ?? new List<IBiomeTile>();
                    foreach (var spawner in enemySpawners)
                    {
                        spawner.Initialize(biomeTiles);
                    }
                }
            }
            this.Map = map;
            _usePartialAlgo = FileIOUtility.LoadUsePartialAlgoSettings();
        }

        private void SetStaticTilesThatWillNeedToBeRedrawn()
        {
            _animatedBackgrounds = _gameObjects.OfType<AnimatedBackground>()?.ToList() ??
           new List<AnimatedBackground>();

            if (_animatedBackgrounds.Any())
            {
                List<ISprite> tilesToBeRedrawn = new List<ISprite>();
                var tiles = _backgroundsAndTiles.Where(c => !(c is Background)).ToList();
                foreach (var bg in _animatedBackgrounds)
                {
                    Rectangle collisionRectBG = new Rectangle(bg.Location, bg.Image.Size);
                    var collidingTiles = tiles.Where(t =>
                    {
                        Rectangle tileCollisionRect = new Rectangle(t.Location, t.Image.Size);
                        bool collides = tileCollisionRect.IntersectsWith(collisionRectBG);
                        return collides;
                    });
                    foreach (var tile in collidingTiles)
                    {
                        if (!_gameObjects.Contains(tile))
                        {
                            _gameObjects.InsertAscending(tile);
                        }
                    }
                }
            }
        }

        public Bitmap BackGroundImage
        {
            get
            {
                return _backgroundImage;
            }
        }

        public bool IsDisposed
        {
            get
            {
                return _disposed;
            }
        }

        private void FillBackGround(MapMakerData map, Func<GameObjectMapping, bool> backgroundTypeFunc)
        {
            var backgrounds = map.MapData.Where(c => backgroundTypeFunc(c))
                .Select(c => c.GameObject)
                .OrderBy(c => c.ZIndex);
            //set relevant background collections
            _backgroundsAndTiles = OrderedList<ISprite>.FromEnumerable(backgrounds, _compareFunction, true);

            var backgroundImages = backgrounds.Select(i => i.Image).ToArray();
            var backgroundLocations = backgrounds.Select(i => i.Location).ToArray();
            _backgroundImage = BitMapTool.DrawImagesOnCanvas(map.MapSize, _backgroundImage, backgroundImages, backgroundLocations);
            BackgroundImageRedrawn?.Invoke(this, EventArgs.Empty);
        }

        public MapMakerData Map
        {
            get;
            private set;
        }

        private readonly bool _usePartialAlgo;

        public MapMakerData GetCurrentMapState()
        {
            var mapdata = _animatedBackgrounds
                .Union(_backgroundsAndTiles)
                .Union(_gameObjects).ToList();

            MapMakerData data = new MapMakerData()
            {
                MapPath = this.Map?.MapPath ?? string.Empty,
                MapName = this.Map?.MapName ?? string.Empty,
                MapData = mapdata.Select(d => 
                    new GameObjectMapping() { GameObject = d }).ToList(),
                MapSize = this.Map?.MapSize ?? new Size(0, 0),
                GameMode = MainMenuConstants.OPTION_LABEL_WORLD_MODE
            };

            return data;
        }

        public void SetKeyPressed(string key, bool isPressed)
        {
            if (_keen != null)
                _keen.SetKeyPressed(key, isPressed);
            else if (_worldMapKeen != null)
                _worldMapKeen.SetKeyPressed(key, isPressed);
        }

        public bool IsKeyPressed(string key)
        {
            if (_keen != null)
                return _keen.IsKeyPressed(key);
            else if (_worldMapKeen != null)
                return _worldMapKeen.IsKeyPressed(key);

            return false;
        }

        public void ResetGameStateAfterCheckpoint()
        {
            if (!_gameObjects.Contains(_keen))
                _gameObjects.Add(_keen);

            if (!_updatableGameObjects.Contains(_keen))
                _updatableGameObjects.Add(_keen);

            //if there are any dopefish, we need to reset them to
            //their beginning state so they can attack the player
            //upon respawn
            var dopeFish = _updatableGameObjects.OfType<Dopefish>();
            if (dopeFish.Any())
            {
                foreach (var fish in dopeFish)
                {
                    fish.ResetState();
                }
            }
        }

        public void ChangeKeenSkin(string characterName, out CommanderKeen keen, CommanderKeen keenOverride = null)
        {
            //detach keen from events, updatable objects and collision detection
            _updatableGameObjects.Remove(_keen);
            _gameObjects.Remove(_keen);
            DetachEventsForObject(_keen);
            var nodes = _keen.CollisionGrid.GetCurrentHashes(_keen);
            foreach (var node in nodes)
            {
                node.Objects.Remove(_keen);
                node.NonEnemies.Remove(_keen);
            }
            var points = keenOverride != null ? keenOverride.Points : _keen.Points;
            var lives = keenOverride != null ? keenOverride.Lives : _keen.Lives; 
            //build new character and attach it to collision detection
            switch (characterName)
            {
                case MainMenuConstants.Characters.ORACLE_ELDER:
                    _keen = new OracleElder(_keen.CollisionGrid, _keen.HitBox, _keen.Direction, lives, points);
                    break;
                case MainMenuConstants.Characters.COMMANDER_KEEN:
                    _keen = new CommanderKeen(_keen.HitBox, _keen.CollisionGrid, _keen.Direction, lives, points);
                    break;
                case MainMenuConstants.Characters.LT_BARKER:
                    _keen = new BabyLouie(_keen.CollisionGrid, _keen.HitBox, _keen.Direction, lives, points);
                    break;
                case MainMenuConstants.Characters.COUNCIL_PAGE:
                    _keen = new CouncilPage(_keen.CollisionGrid, _keen.HitBox, _keen.Direction, lives, points);
                    break;
                case MainMenuConstants.Characters.BILLY_BLAZE:
                    _keen = new KChirps(_keen.CollisionGrid, _keen.HitBox, _keen.Direction, lives, points);
                    break;
                case MainMenuConstants.Characters.YORP:
                    _keen = new Locoyorp(_keen.CollisionGrid, _keen.HitBox, _keen.Direction, lives, points);
                    break;
                case MainMenuConstants.Characters.MORTIMER_MCMIRE:
                    _keen = new MortimerMcMire(_keen.CollisionGrid, _keen.HitBox, _keen.Direction, lives, points);
                    break;
                case MainMenuConstants.Characters.PRINCESS_LINDSEY:
                    _keen = new PrincessIndi(_keen.CollisionGrid, _keen.HitBox, _keen.Direction, lives, points);
                    break;
            }

            if (keenOverride != null)
            {
                _keen.InitializeWeapons(keenOverride.Weapons);
            }
            //assign output variable
            keen = _keen;
            //attach new keen object to events and updatable objects
            _gameObjects.InsertAscending(_keen);
            _updatableGameObjects.Add(_keen);
            RegisterItemEventsForObject(_keen);
        }

        public Bitmap UpdateGame(Rectangle viewRectangle)
        {
            int viewRectangleExpansionWidthAmount = viewRectangle.Width * 2;
            int viewRectangleExpansionHeightAmount = viewRectangle.Height * 2;
            Rectangle updateRectangle = new Rectangle(viewRectangle.X - viewRectangleExpansionWidthAmount,
                viewRectangle.Y - viewRectangleExpansionHeightAmount,
                viewRectangleExpansionWidthAmount * 2 + viewRectangle.Width,
                viewRectangleExpansionHeightAmount * 2 + viewRectangle.Height);
            if (this.Map != null && _updatableGameObjects != null)
            {
                int length = _updatableGameObjects.Count;
                for (int i = 0; i < length; i++)
                {
                    try
                    {
                        if (i < _updatableGameObjects.Count)
                        {
                            var obj = _updatableGameObjects[i];
                            if (_usePartialAlgo)
                            {
                                ISprite spriteObj = obj as ISprite;
                                if (spriteObj != null && spriteObj.Image != null)
                                {
                                    Rectangle hitbox = new Rectangle(spriteObj.Location, spriteObj.Image.Size);
                                    if (updateRectangle.IntersectsWith(hitbox))
                                        obj.Update();
                                }
                                else
                                {
                                    obj.Update();
                                }
                            }
                            else
                            {
                                obj.Update();
                            }
                        }
                    }

                    catch (Exception ex)
                    {
                        Debug.WriteLine(ex.Message);
                    }
                }
                return DrawMapImage(_gameObjects, viewRectangle);
            }
            return null;
        }

        public void RegisterItemEventsForObject(object obj)
        {
            if (obj is Item)
            {
                var item = obj as Item;
                item.Acquired += Item_Acquired;
            }
            if (obj is NeuralStunner)
            {
                var item = obj as NeuralStunner;
                item.CreatedObject += new EventHandler<ObjectEventArgs>(item_CreatedObject);
                item.RemovedObject += new EventHandler<ObjectEventArgs>(item_RemovedObject);
            }
            else if (obj is ICreateRemove)
            {
                var item = obj as ICreateRemove;
                item.Create += new EventHandler<ObjectEventArgs>(item_CreatedObject);
                item.Remove += new EventHandler<ObjectEventArgs>(item_RemovedObject);
                if (obj is IFlag)
                {
                    var flag = (IFlag)obj;
                    flag.FlagCaptured += Flag_FlagCaptured;
                }
                else if (obj is Checkpoint)
                {
                    var checkpoint = item as Checkpoint;
                    checkpoint.CheckPointHit += Checkpoint_CheckPointHit;
                }
            }

            if (obj is IBiomeTile)
            {
                var item = obj as IBiomeTile;
                item.BiomeChanged += Item_BiomeChanged;
            }

            if (obj is IWorldMapLevel)
            {
                var item = obj as IWorldMapLevel;
                item.WorldMapEntered += Item_WorldMapEntered;
            }

            if (obj is IHintMessenger)
            {
                var item = obj as IHintMessenger;
                item.Message += Item_Message;
            }

            RegisterZombieEnemy(obj);
        }

        private void Item_Message(object sender, string e)
        {
            InGameMessageReceived?.Invoke(this, e);
        }

        private void Item_WorldMapEntered(object sender, EventArgs e)
        {
            LevelEntered?.Invoke(sender, EventArgs.Empty);
        }

        private void Checkpoint_CheckPointHit(object sender, EventArgs e)
        {
            Checkpoint checkpoint = sender as Checkpoint;
            if (checkpoint != null)
                LevelCompleteObjectives.UpdateLastHitCheckPoint(checkpoint, _keen);
        }

        private void Item_BiomeChanged(object sender, ObjectEventArgs e)
        {
            var img = e?.ObjectSprite?.Image;
            if (img == null)
                return;

            Image[] images = new Image[] { img };
            Point[] locations = new Point[] { e.ObjectSprite.Location };

            var oldBackground = _backgroundImage;
            _backgroundImage = BitMapTool.DrawImagesOnCanvas(oldBackground.Size, oldBackground, images, locations);
            BackgroundImageRedrawn?.Invoke(this, EventArgs.Empty);
            //dispose only after subscribers have switched to the new background
            oldBackground.Dispose();
        }

        private void Item_Acquired(object sender, EventArgs e)
        {
            Item item = sender as Item;

            if (item == null)
                return;

            int itemIndex = _gameObjects.IndexOf(item);
            if (itemIndex == -1)
                return;

            _gameObjects.Remove(item);
            _gameObjects.InsertAscending(item);
        }

        private void ZombieEnemy_Killed(object sender, ObjectEventArgs e)
        {
            var removedObject = e.ObjectSprite;
            if (this.Map?.GameMode == MainMenuConstants.OPTION_LABEL_ZOMBIE_MODE)
            {
                var zombieBountyEnemy = (IZombieBountyEnemy)removedObject;
                PointItem item = PointItemFactory.GeneratePointItemFromType(zombieBountyEnemy);
                if (item != null)
                {
                    RegisterItemEventsForObject(item);
                    item_CreatedObject(this, new ObjectEventArgs() { ObjectSprite = item });
                }
            }
        }

        public void DetachEventsForObject(object obj)
        {
            if (obj is NeuralStunner)
            {
                var item = obj as NeuralStunner;
                item.CreatedObject -= item_CreatedObject;
                item.RemovedObject -= item_RemovedObject;
            }
            else if (obj is ICreateRemove)
            {
                var item = obj as ICreateRemove;
                item.Create -= item_CreatedObject;
                item.Remove -= item_RemovedObject;
                if (obj is IFlag)
                {
                    var flag = (IFlag)obj;
                    flag.FlagCaptured -= Flag_FlagCaptured;
                }
                else if (obj is Checkpoint)
                {
                    var checkpoint = item as Checkpoint;
                    checkpoint.CheckPointHit -= Checkpoint_CheckPointHit;
                }
            }
            if (obj is Item)
            {
                var item = obj as Item;
                item.Acquired -= Item_Acquired;
            }

            if (obj is IBiomeTile)
            {
                var item = obj as IBiomeTile;
                item.BiomeChanged -= Item_BiomeChanged;
            }
            if (obj is IWorldMapLevel)
            {
                var item = obj as IWorldMapLevel;
                item.WorldMapEntered -= Item_WorldMapEntered;
            }

            if (obj is IHintMessenger)
            {
                var item = obj as IHintMessenger;
                item.Message -= Item_Message;
            }

            UnRegisterZombieEnemy(obj);
        }

        private void UnRegisterZombieEnemy(object obj)
        {
            if (obj is IZombieBountyEnemy)
            {
                var zombieEnemy = (IZombieBountyEnemy)obj;
                zombieEnemy.Killed -= ZombieEnemy_Killed;
            }
        }

        private void RegisterZombieEnemy(object obj)
        {
            if (obj is IZombieBountyEnemy)
            {
                var zombieEnemy = (IZombieBountyEnemy)obj;
                zombieEnemy.Killed += ZombieEnemy_Killed;
            }
        }

        public Bitmap DrawMapImage<T>(IEnumerable<T> collection, Rectangle viewRect) where T : ISprite
        {
            if (collection == null)
                return null;

            int mapWidth = this.Map.MapSize.Width;
            int mapHeight = this.Map.MapSize.Height;

            Bitmap mapCanvas = new Bitmap(mapWidth, mapHeight);
            try
            {
                using (Graphics g = Graphics.FromImage(mapCanvas))
                {
                    g.CompositingMode = System.Drawing.Drawing2D.CompositingMode.SourceOver;

                    foreach (var item in collection)
                    {
                        if (item?.Image == null)
                            continue;
                        var bitmap = ((Bitmap)item.Image);
                        var drawRect = new Rectangle(item.Location, bitmap.Size);
                        //only render what the user would be able to see
                        if (viewRect.IntersectsWith(drawRect))
                            g.DrawImage(bitmap, drawRect);
                    }
                }
                return mapCanvas;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"{ex.Message}\n{ex}");
                mapCanvas.Dispose();
            }
            return null;
        }

        private void Flag_FlagCaptured(object sender, FlagCapturedEventArgs e)
        {
            var flag = e.Flag;
            if (flag != null)
            {
                var newFlag = flag.Copy();

                this.RegisterItemEventsForObject(newFlag);

                item_CreatedObject(this, new ObjectEventArgs() { ObjectSprite = newFlag });
            }
        }

        void item_RemovedObject(object sender, ObjectEventArgs e)
        {
            ISprite removedObject = e.ObjectSprite as ISprite;
            if (removedObject != null)
            {
                _gameObjects.Remove(removedObject);

                IUpdatable updatable = e.ObjectSprite as IUpdatable;
                if (updatable != null)
                {
                    _updatableGameObjects.Remove(updatable);
                }
            }
        }

        void item_CreatedObject(object sender, ObjectEventArgs e)
        {
            ISprite addedObject = e.ObjectSprite;
            if (addedObject != null)
            {
                _gameObjects.InsertAscending(addedObject);
                IUpdatable obj = e.ObjectSprite as IUpdatable;
                if (obj != null)
                {
                    _updatableGameObjects.Add(obj);
                    RegisterZombieEnemy(obj);
                }
            }
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (_disposed) return;

            if (disposing)
            {
                DisposeGameObjects();
                if (_backgroundImage != null)
                {
                    _backgroundImage.Dispose();
                    _backgroundImage = null;
                }
            }
            _disposed = true;
        }

        private void DisposeGameObjects()
        {
            foreach (var obj in _gameObjects)
            {
                this.DetachEventsForObject(obj);
            }

            foreach (var obj in _updatableGameObjects)
            {
                this.DetachEventsForObject(obj);
                (obj as IDisposable)?.Dispose();
            }

            foreach (var obj in _animatedBackgrounds)
            {
                this.DetachEventsForObject(obj);
            }

            foreach (var obj in _backgroundsAndTiles)
            {
                this.DetachEventsForObject(obj);
            }

            _gameObjects = new OrderedList<ISprite>(_compareFunction);
            _updatableGameObjects = new List<IUpdatable>();
            _animatedBackgrounds = new List<AnimatedBackground>();
            _backgroundsAndTiles = new OrderedList<ISprite>(_compareFunction);
        }

        public void MarkLevelComplete(IWorldMapLevel level)
        {
            if (level == null)
                return;

            var activators = _gameObjects.OfType<IActivator>();
            if (activators.Any())
            {
                var activator = activators.FirstOrDefault(f => f.ToggleObjects.Contains(level));
                if (activator != null)
                {
                    activator.Toggle();
                }
            }
        }
    }

    internal static class ImageHelper
    {
        public static void DisposeBitmap(Image img)
        {
            img?.Dispose();
        }
    }
}
