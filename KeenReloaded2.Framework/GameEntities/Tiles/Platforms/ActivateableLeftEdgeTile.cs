using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using KeenReloaded.Framework;
using KeenReloaded2.Constants;
using KeenReloaded2.Framework.GameEntities.Interfaces;
using KeenReloaded2.Framework.ReferenceDataClasses;
using KeenReloaded2.Utilities;

namespace KeenReloaded2.Framework.GameEntities.Tiles.Platforms
{
    public class ActivateableLeftEdgeTile : LeftEdgeFloorTile, IActivateable
    {
        private bool _isActive;
        private readonly Guid _activationId;

        public ActivateableLeftEdgeTile(Rectangle area, SpaceHashGrid grid, Rectangle hitbox, string imageFile, int zIndex, string biome, bool isActive, Guid activationId) 
            : base(area, grid, hitbox, imageFile, zIndex, biome)
        {
            _isActive = isActive;
            _activationId = activationId;
            this.SetImageFromBiome();
        }

        public bool IsActive
        {
            get
            {
                return _isActive;
            }
            protected set
            {
                _isActive = value;
                this.SetImageFromBiome();
            }
        }


        public Guid ActivationID => _activationId;

        public void Activate()
        {
            this.IsActive = true;
        }

        public void Deactivate()
        {
            this.IsActive = false;
        }

        protected override void SetImageFromBiome()
        {
            switch (_biome)
            {
                case Biomes.BIOME_KEEN4_CAVE:
                case Biomes.BIOME_KEEN4_FOREST:
                case Biomes.BIOME_KEEN4_MIRAGE:
                    _image = _isActive 
                        ? SpriteSheet.SpriteSheet.Keen4RemovablePlatformLeftEdgeFilled
                        : SpriteSheet.SpriteSheet.Keen4RemovablePlatformLeftEdge;
                    break;
                case Biomes.BIOME_KEEN4_PYRAMID:
                    _image = _isActive
                        ? SpriteSheet.SpriteSheet.Keen4RemovablePlatformLeftEdgeFilledPyramid
                        : SpriteSheet.SpriteSheet.Keen4RemovablePlatformLeftEdgePyramid;
                    break;
                case Biomes.BIOME_KEEN5_BLACK:
                    _image = _isActive
                         ? SpriteSheet.SpriteSheet.Keen5RemovablePlatformLeftEdgeFilledBlack
                         : SpriteSheet.SpriteSheet.Keen5RemovablePlatformLeftEdgeBlack;
                    break;
                case Biomes.BIOME_KEEN5_GREEN:
                    _image = _isActive
                         ? SpriteSheet.SpriteSheet.Keen5RemovablePlatformLeftEdgeFilledGreen
                         : SpriteSheet.SpriteSheet.Keen5RemovablePlatformLeftEdgeGreen;
                    break;
                case Biomes.BIOME_KEEN5_RED:
                    _image = _isActive
                         ? SpriteSheet.SpriteSheet.Keen5RemovablePlatformLeftEdgeFilledRed
                         : SpriteSheet.SpriteSheet.Keen5RemovablePlatformLeftEdgeRed;
                    break;
                case Biomes.BIOME_KEEN6_DOME:
                    _image = _isActive
                        ? SpriteSheet.SpriteSheet.Keen6RemovablePlatformLeftEdgeFilledDome
                        : SpriteSheet.SpriteSheet.Keen6RemovablePlatformLeftEdgeDome;
                    break;
                case Biomes.BIOME_KEEN6_FOREST:
                case Biomes.BIOME_KEEN6_INDUSTRIAL:
                    _image = _isActive
                        ? SpriteSheet.SpriteSheet.Keen6RemovablePlatformForestLeftEdgeFilled
                        : SpriteSheet.SpriteSheet.Keen6RemovablePlatformForestLeftEdge;
                    break;
            }
            if (_image != null)
                _image = CommonGameFunctions.DrawImage(_area, _image);
        }

        public override bool CanUpdate => true;

        public override string ToString()
        {
            string separator = MapMakerConstants.MAP_MAKER_PROPERTY_SEPARATOR;

            return $"{_initialImageName}{separator}{_area.X}{separator}{_area.Y}{separator}{_area.Width}{separator}{_area.Height}{separator}{_zIndex}{separator}{_biome}{separator}{IsActive}{separator}{_activationId}";
        }
    }
}
