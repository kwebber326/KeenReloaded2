using KeenReloaded.Framework;
using KeenReloaded2.Framework.Enums;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KeenReloaded2.Framework.GameEntities.Tiles.Walls
{
    public class Keen6RootsGround : MaskedTile
    {
        public Keen6RootsGround(Rectangle area, SpaceHashGrid grid, int zIndex)
            : base(area, grid, area, null, zIndex)
        {
            _image = SpriteSheet.SpriteSheet.Keen6RootsBlock;
            _initialImageName = nameof(Properties.Resources.keen6_roots_block);
        }

        public override CollisionType CollisionType => CollisionType.BLOCK;
    }
}
