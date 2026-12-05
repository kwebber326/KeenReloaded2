using KeenReloaded.Framework;
using KeenReloaded2.Framework.Enums;
using KeenReloaded2.Framework.GameEntities.Interfaces;
using KeenReloaded2.Framework.GameEventArgs;
using KeenReloaded2.Framework.ReferenceDataClasses;
using KeenReloaded2.Utilities;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KeenReloaded2.Framework.GameEntities.Tiles
{
    public class LeftEdgeFloorTile : MaskedTile, IBiomeTile
    {
        protected string _biome;
        public LeftEdgeFloorTile(Rectangle area, SpaceHashGrid grid, Rectangle hitbox, string imageFile, int zIndex, string biome) : base(area, grid, hitbox, imageFile, zIndex)
        {
            _biome = biome;
            SetImageFromBiome();
            _downwardCollisionOffset = 32;
            _rightwardCollisionOffset = 8;
            this.AdjustHitboxBasedOnOffsets();
        }

        public override CollisionType CollisionType => CollisionType.BLOCK;

        public event EventHandler<ObjectEventArgs> BiomeChanged;

        public string Biome => _biome;

        public void ChangeBiome(string biome)
        {
            _biome = biome;
            this.SetImageFromBiome();
            ObjectEventArgs e = new ObjectEventArgs()
            {
                ObjectSprite = this
            };
            BiomeChanged?.Invoke(this, e);
        }

        protected virtual void SetImageFromBiome()
        {
            switch (_biome)
            {
                case Biomes.BIOME_KEEN4_CAVE:
                    _image = SpriteSheet.SpriteSheet.Keen4CaveAirFloorEdgeLeft;
                    break;
                case Biomes.BIOME_KEEN4_FOREST:
                    _image = SpriteSheet.SpriteSheet.Keen4ForestFloorEdgeLeft;
                    break;
                case Biomes.BIOME_KEEN4_PYRAMID:
                    _image = SpriteSheet.SpriteSheet.Keen4PyramidFloorEdgeLeft;
                    break;
                case Biomes.BIOME_KEEN4_MIRAGE:
                    _image = SpriteSheet.SpriteSheet.Keen4MirageFloorEdgeLeft;
                    break;
                case Biomes.BIOME_KEEN5_BLACK:
                    _image = SpriteSheet.SpriteSheet.Keen5BlackFloorEdgeLeft;
                    break;
                case Biomes.BIOME_KEEN5_GREEN:
                    _image = SpriteSheet.SpriteSheet.Keen5GreenFloorEdgeLeft;
                    break;
                case Biomes.BIOME_KEEN5_RED:
                    _image = SpriteSheet.SpriteSheet.Keen5RedFloorEdgeLeft;
                    break;
                case Biomes.BIOME_KEEN6_DOME:
                    _image = SpriteSheet.SpriteSheet.Keen6DomeFloorEdgeLeft;
                    break;
                case Biomes.BIOME_KEEN6_FOREST:
                    _image = SpriteSheet.SpriteSheet.Keen6ForestFloorEdgeLeft;
                    break;
                case Biomes.BIOME_KEEN6_INDUSTRIAL:
                    _image = SpriteSheet.SpriteSheet.Keen6IndustrialFloorEdgeLeft;
                    break;
            }
            if (_image != null)
                _image = CommonGameFunctions.DrawImage(_area, _image);
        }
    }
}
