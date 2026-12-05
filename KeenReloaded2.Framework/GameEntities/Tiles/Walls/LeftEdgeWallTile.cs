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
    public class LeftEdgeWallTile : MaskedTile, IBiomeTile
    {
        protected string _biome;

        public LeftEdgeWallTile(Rectangle area, SpaceHashGrid grid, Rectangle hitbox, string imageFile, int zIndex, string biome) : base(area, grid, hitbox, imageFile, zIndex)
        {
            _biome = biome;
            this.SetImageFromBiome();
        }

        public override CollisionType CollisionType => CollisionType.BLOCK;

        public event EventHandler<ObjectEventArgs> BiomeChanged;

        public string Biome => _biome;

        protected virtual void SetImageFromBiome()
        {
            switch (_biome)
            {
                case Biomes.BIOME_KEEN4_CAVE:
                    _image = SpriteSheet.SpriteSheet.Keen4CaveWallEdgeLeft;
                    break;
                case Biomes.BIOME_KEEN4_FOREST:
                    _image = SpriteSheet.SpriteSheet.Keen4ForestWallLeftEdge;
                    break;
                case Biomes.BIOME_KEEN4_PYRAMID:
                    _image = SpriteSheet.SpriteSheet.Keen4PyramidWallEdgeLeft;
                    break;
                case Biomes.BIOME_KEEN4_MIRAGE:
                    _image = SpriteSheet.SpriteSheet.Keen4MirageWallLeftEdge;
                    break;
                case Biomes.BIOME_KEEN5_BLACK:
                    _image = SpriteSheet.SpriteSheet.Keen5WallBlackEdgeLeft;
                    break;
                case Biomes.BIOME_KEEN5_GREEN:
                    _image = SpriteSheet.SpriteSheet.Keen5WallGreenEdgeLeft;
                    break;
                case Biomes.BIOME_KEEN5_RED:
                    _image = SpriteSheet.SpriteSheet.Keen5WallRedEdgeLeft;
                    break;
                case Biomes.BIOME_KEEN6_DOME:
                    _image = SpriteSheet.SpriteSheet.Keen6DomeWallEdgeLeft;
                    break;
                case Biomes.BIOME_KEEN6_FOREST:
                    _image = SpriteSheet.SpriteSheet.Keen6ForestWallEdgeLeft;
                    break;
                case Biomes.BIOME_KEEN6_INDUSTRIAL:
                    _image = SpriteSheet.SpriteSheet.Keen6IndustrialWallEdgeLeft;
                    break;
            }
            if (_image != null)
                _image = CommonGameFunctions.DrawImage(_area, _image);
        }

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
    }
}
