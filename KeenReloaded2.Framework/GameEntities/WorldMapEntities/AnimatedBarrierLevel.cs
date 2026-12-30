using KeenReloaded.Framework;
using KeenReloaded2.Constants;
using KeenReloaded2.Framework.GameEntities.Tiles;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KeenReloaded2.Framework.GameEntities.WorldMapEntities
{
    public class AnimatedBarrierLevel : BarrierLevel
    {
        protected readonly int _updateDelay;
        protected readonly Image[] _sprites;
        private readonly Rectangle[] _hitBoxesToRemove;
        protected int _currentSpriteDelaytick;
        protected int _currentSpriteIndex;

        public AnimatedBarrierLevel(Rectangle area, SpaceHashGrid grid, int zIndex, Image sprite, string levelName, string levelEntryText, string episode, string music, Guid activationId, Rectangle[] entryPoints, Rectangle[] hitboxes, Rectangle[] foregroundAreas, bool isActive, Image[] spriteSheet, int updateDelay, Rectangle[] hitboxesToRemove)
            : base(area, grid, zIndex, sprite, levelName, levelEntryText, episode, music, activationId, entryPoints, hitboxes, foregroundAreas, isActive)
        {
            _updateDelay = updateDelay;
            _sprites = spriteSheet;
            _hitBoxesToRemove = hitboxesToRemove.Select(h => 
                new Rectangle(h.X + _area.X, h.Y + _area.Y, h.Width, h.Height)).ToArray();
        }

        public override void Deactivate()
        {
            _isActive = false;
            _sprite = null;
            if (_hitBoxesToRemove != null)
            {
                var removalTiles = _collisionTiles.Where(t =>
                    _hitBoxesToRemove.Any(h => h.Equals(t.HitBox)));
                foreach (InvisibleTile tile in removalTiles)
                {
                    tile.RemoveTileFromGrid();
                }
            }
        }

        public override void Update()
        {
            base.Update();
            UpdateSpriteByDelayBase(ref _currentSpriteDelaytick, ref _currentSpriteIndex, _updateDelay,
                () =>
                {
                    if (_currentSpriteIndex >= _sprites.Length)
                        _currentSpriteIndex = 0;

                    _sprite = _sprites[_currentSpriteIndex];
                    _updated = false;
                });
        }

        public override string ToString()
        {
            string separator = MapMakerConstants.MAP_MAKER_PROPERTY_SEPARATOR;
            return base.ToString() + $"{separator}{_updateDelay}";
        }
    }
}
