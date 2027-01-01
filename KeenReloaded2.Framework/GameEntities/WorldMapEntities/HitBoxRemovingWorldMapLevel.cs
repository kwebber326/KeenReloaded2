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
    public class HitBoxRemovingWorldMapLevel : ForeGroundMultiHitboxWorldMapLevel
    {
        private readonly Rectangle[] _removableHitboxes;
        private readonly InvisibleTile[] _removableCollisionTiles;

        public HitBoxRemovingWorldMapLevel(Rectangle area, SpaceHashGrid grid, int zIndex, 
            Image sprite, string levelName, string levelEntryText, 
            string episode, string music, Guid activationId, Rectangle[] entryPoints,
            Rectangle[] hitboxes, Rectangle[] foregroundAreas, Rectangle[] removableHitboxes) 
            : base(area, grid, zIndex, sprite, levelName, levelEntryText, episode, music, activationId, entryPoints, hitboxes, foregroundAreas)
        {
            _removableHitboxes = removableHitboxes;
            _removableCollisionTiles = removableHitboxes.Select(x => 
                new InvisibleTile(grid, new Rectangle(this.HitBox.X + x.X, 
                this.HitBox.Y + x.Y, x.Width, x.Height))).ToArray();
        }

        public override void Deactivate()
        {
            _isActive = false;
            if (_removableCollisionTiles?.Any() ?? false)
            {
                foreach (var hitbox in _removableCollisionTiles)
                {
                    hitbox.RemoveTileFromGrid();
                }
            }
        }

        public override string ToString()
        {
            string separator = MapMakerConstants.MAP_MAKER_PROPERTY_SEPARATOR;
            string hbRemoveArray = BuildRectangleArrayStringRepresentation(_removableHitboxes);
            return base.ToString() + $"{separator}{hbRemoveArray}";
        }
    }
}
