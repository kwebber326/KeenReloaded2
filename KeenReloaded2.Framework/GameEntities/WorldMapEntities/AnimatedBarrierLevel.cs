using KeenReloaded.Framework;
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
        protected int _currentSpriteDelaytick;
        protected int _currentSpriteIndex;

        public AnimatedBarrierLevel(Rectangle area, SpaceHashGrid grid, int zIndex, Image sprite, string levelName, string levelEntryText, string episode, string music, Guid activationId, Rectangle[] entryPoints, Rectangle[] hitboxes, Rectangle[] foregroundAreas, bool isActive, Image[] spriteSheet, int updateDelay)
            : base(area, grid, zIndex, sprite, levelName, levelEntryText, episode, music, activationId, entryPoints, hitboxes, foregroundAreas, isActive)
        {
            _updateDelay = updateDelay;
            _sprites = spriteSheet;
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
    }
}
