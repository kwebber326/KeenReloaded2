using KeenReloaded.Framework;
using KeenReloaded.Framework.Utilities;
using KeenReloaded2.Framework.Enums;
using KeenReloaded2.Framework.GameEntities.Backgrounds;
using KeenReloaded2.Framework.GameEntities.Interfaces;
using KeenReloaded2.Framework.GameEventArgs;
using KeenReloaded2.Framework.Interfaces;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KeenReloaded2.Framework.GameEntities.Tiles.CustomTiles
{
    public class UpdatableCustomStructure : CustomStructure, IUpdatable, ICreateRemove
    {
        private readonly Rectangle[] _foregroundAreas;
        private bool _updated;

        public UpdatableCustomStructure(Rectangle area, SpaceHashGrid grid, int zIndex, CollisionType collisionType, string imageFile, Rectangle[] hitBoxes
            , Rectangle[] foregroundAreas) 
            : base(area, grid, zIndex, collisionType, imageFile, hitBoxes)
        {
            _foregroundAreas = foregroundAreas;
        }

        public override bool CanUpdate =>  true;

        public event EventHandler<ObjectEventArgs> Create;
        public event EventHandler<ObjectEventArgs> Remove;

        protected void OnCreate(ObjectEventArgs e)
        {
            Create?.Invoke(this, e);
        }

        public void Update()
        {
            if (!_updated)
            {
                foreach (var foregroundArea in _foregroundAreas)
                {
                    Image image = _sprite;
                    var area = new Rectangle(this.HitBox.X + foregroundArea.X,
                        this.HitBox.Y + foregroundArea.Y, foregroundArea.Width, foregroundArea.Height);
                    image = BitMapTool.CropImage(image, foregroundArea);
                    Background background = new Background(area
                        , image, false, _zIndex + 200);
                    ObjectEventArgs e = new ObjectEventArgs()
                    {
                        ObjectSprite = background
                    };
                    OnCreate(e);
                }
                _updated = true;
            }
        }
    }
}
