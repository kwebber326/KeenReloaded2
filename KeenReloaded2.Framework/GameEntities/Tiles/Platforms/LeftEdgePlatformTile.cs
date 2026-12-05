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
    public class LeftEdgePlatformTile : MaskedTile, IBiomeTile
    {
        protected string _biome;

        public LeftEdgePlatformTile(Rectangle area, SpaceHashGrid grid, Rectangle hitbox, string imageFile, int zIndex, string biome) : base(area, grid, hitbox, imageFile, zIndex)
        {
            _biome = biome;
            this.SetImageFromBiome();
            _downwardCollisionOffset = 8;
            _leftwardCollisionOffset = 8;
            this.AdjustHitboxBasedOnOffsets();
        }

        public override CollisionType CollisionType => CollisionType.PLATFORM;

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
                    _image = SpriteSheet.SpriteSheet.Keen4CavePlatformLeftEdge;
                    break;
                case Biomes.BIOME_KEEN4_FOREST:
                case Biomes.BIOME_KEEN4_PYRAMID:
                    _image = SpriteSheet.SpriteSheet.Keen4ForestPlatformLeftEdge;
                    break;
                case Biomes.BIOME_KEEN4_MIRAGE:
                    _image = SpriteSheet.SpriteSheet.Keen4MiragePlatformLeftEdge;
                    break;
                case Biomes.BIOME_KEEN5_BLACK:
                    _image = SpriteSheet.SpriteSheet.Keen5PlatformBlueEdgeLeft;
                    break;
                case Biomes.BIOME_KEEN5_GREEN:
                    _image = SpriteSheet.SpriteSheet.Keen5PlatformGreenEdgeLeft;
                    break;
                case Biomes.BIOME_KEEN5_RED:
                    _image = SpriteSheet.SpriteSheet.Keen5PlatformRedEdgeLeft;
                    break;
                case Biomes.BIOME_KEEN6_DOME:
                case Biomes.BIOME_KEEN6_FOREST:
                    _image = SpriteSheet.SpriteSheet.Keen6DomePlatformEdgeLeft;
                    break;
                case Biomes.BIOME_KEEN6_INDUSTRIAL:
                    _image = SpriteSheet.SpriteSheet.Keen6IndustrialPlatformLeftEdge;
                    break;
            }
            if (_image != null)
                _image = CommonGameFunctions.DrawImage(_area, _image);
        }
    }
}
