using KeenReloaded.Framework;
using KeenReloaded2.Constants;
using KeenReloaded2.Framework.Enums;
using KeenReloaded2.Framework.GameEntities.Interfaces;
using KeenReloaded2.Framework.GameEntities.WorldMapEntities;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KeenReloaded2.Framework.GameEntities.Items
{
    public class Keen6RocketCard : CollisionObject, ISprite, IItemLevelObjective
    {
        private readonly int _zIndex;
        private bool _acquired;

        public Keen6RocketCard(Rectangle area, SpaceHashGrid grid, int zIndex) : base(grid, area)
        {
            _zIndex = zIndex;
            this.HitBox = area;
        }

        public override CollisionType CollisionType => CollisionType.EXIT;

        public int ZIndex => _zIndex;

        public Image Image => SpriteSheet.SpriteSheet.Keen6RocketCardIdle;

        public Point Location => this.HitBox.Location;

        public bool CanUpdate => false;

        public ObjectiveEventType EventType => ObjectiveEventType.LEVEL_EXIT;

        public bool ObjectiveComplete => _acquired;

        public WorldMapItemType ItemType => WorldMapItemType.ROCKET_CARD;

        public override string ToString()
        {
            string separator = MapMakerConstants.MAP_MAKER_PROPERTY_SEPARATOR;
            string name = nameof(Properties.Resources.keen6_rocket_card);
            return $"{name}{separator}{this.Location.X}{separator}{this.Location.Y}{separator}" +
                   $"{this.HitBox.Width}{separator}{this.HitBox.Height}{separator}{_zIndex}";
        }

        public void CompleteObjective()
        {
            _acquired = true;
        }
    }
}
