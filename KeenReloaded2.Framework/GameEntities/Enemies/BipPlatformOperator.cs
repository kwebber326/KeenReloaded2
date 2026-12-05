using KeenReloaded2.Framework.Enums;
using KeenReloaded2.Framework.GameEntities.Interfaces;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KeenReloaded2.Framework.GameEntities.Enemies
{
    public class BipPlatformOperator : ISprite
    {
        private readonly int _zIndex;
        private Image _sprite;
        private Point _location;
        private Direction _direction;

        public BipPlatformOperator(Point location, int zIndex)
        {
            _location = location;
            _zIndex = zIndex;
            this.Direction = Direction.DOWN;
        }

        public Direction Direction
        {
            get
            {
                return _direction;
            }
            set
            {
                _direction = value;
                _sprite = GetImageFromCurrentDirection();
            }
        }

        public void SetLocation(Point location)
        {
            _location = location;
        }

        private Image GetImageFromCurrentDirection()
        {
            switch (_direction)
            {
                case Direction.DOWN:
                default:
                    return SpriteSheet.SpriteSheet.BipPlatformOperatorDown;
                case Direction.UP:
                    return SpriteSheet.SpriteSheet.BipPlatformOperatorUp;
                case Direction.LEFT:
                    return SpriteSheet.SpriteSheet.BipPlatformOperatorLeft;
                case Direction.RIGHT:
                    return SpriteSheet.SpriteSheet.BipPlatformOperatorRight;
                case Direction.UP_LEFT:
                    return SpriteSheet.SpriteSheet.BipPlatformOperatorUpLeft;
                case Direction.UP_RIGHT:
                    return SpriteSheet.SpriteSheet.BipPlatformOperatorUpRight;
                case Direction.DOWN_LEFT:
                    return SpriteSheet.SpriteSheet.BipPlatformOperatorDownLeft;
                case Direction.DOWN_RIGHT:
                    return SpriteSheet.SpriteSheet.BipPlatformOperatorDownRight;
            }
        }

        public int ZIndex => _zIndex;

        public Image Image => _sprite;

        public Point Location => _location;

        public bool CanUpdate => true;
    }
}
