using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.Remoting;
using System.Text;
using System.Threading.Tasks;

namespace KeenReloaded2.Framework.SpriteSheet
{
    public static class SpriteSheet
    {
        #region ceilings

        #region keen4
        private static Image[] _keen4CaveCeilings;

        public static Image[] Keen4CaveCeilings
        {
            get
            {
                if (_keen4CaveCeilings == null)
                {
                    _keen4CaveCeilings = new Image[]
                    {
                        Properties.Resources.keen4_cave_wall_bottom1,
                        Properties.Resources.keen4_cave_wall_bottom2,
                        Properties.Resources.keen4_cave_wall_bottom3,
                        Properties.Resources.keen4_cave_wall_bottom4,
                        Properties.Resources.keen4_cave_wall_bottom5,
                        Properties.Resources.keen4_cave_wall_bottom6,
                        Properties.Resources.keen4_cave_wall_bottom7
                    };
                }
                return _keen4CaveCeilings;
            }
        }


        private static Image[] _keen4ForestCeilings;

        public static Image[] Keen4ForestCeilings
        {
            get
            {
                if (_keen4ForestCeilings == null)
                {
                    _keen4ForestCeilings = new Image[]
                    {
                        Properties.Resources.keen4_forest_wall_bottom1,
                        Properties.Resources.keen4_forest_wall_bottom2
                    };
                }
                return _keen4ForestCeilings;
            }
        }

        private static Image[] _keen4PyramidCeilings;

        public static Image[] Keen4PyramidCeilings
        {
            get
            {
                if (_keen4PyramidCeilings == null)
                {
                    _keen4PyramidCeilings = new Image[]
                    {
                        Properties.Resources.keen4_pyramid_wall_bottom1,
                        Properties.Resources.keen4_pyramid_wall_bottom2
                    };
                }
                return _keen4PyramidCeilings;
            }
        }

        private static Image[] _keen4MirageCeilings;

        public static Image[] Keen4MirageCeilings
        {
            get
            {
                if (_keen4MirageCeilings == null)
                {
                    _keen4MirageCeilings = new Image[]
                    {
                        Properties.Resources.keen4_mirage_wall_bottom1,
                        Properties.Resources.keen4_mirage_wall_bottom2,
                        Properties.Resources.keen4_mirage_wall_bottom3,
                    };
                }
                return _keen4MirageCeilings;
            }
        }
        #endregion

        #region keen5

        private static Image[] _keen5BlackCeilings;

        public static Image[] Keen5BlackCeilings
        {
            get
            {
                if (_keen5BlackCeilings == null)
                {
                    _keen5BlackCeilings = new Image[]
                    {
                        Properties.Resources.keen5_wall_black_bottom
                    };
                }
                return _keen5BlackCeilings;
            }
        }

        private static Image[] _keen5RedCeilings;

        public static Image[] Keen5RedCeilings
        {
            get
            {
                if (_keen5RedCeilings == null)
                {
                    _keen5RedCeilings = new Image[]
                    {
                        Properties.Resources.keen5_ceiling_red
                    };
                }
                return _keen5RedCeilings;
            }
        }

        private static Image[] _keen5GreenCeilings;

        public static Image[] Keen5GreenCeilings
        {
            get
            {
                if (_keen5GreenCeilings == null)
                {
                    _keen5GreenCeilings = new Image[]
                    {
                        Properties.Resources.keen5_ceiling_green
                    };
                }
                return _keen5GreenCeilings;
            }
        }


        #endregion

        #region keen6

        private static Image[] _keen6DomeCeilings;

        public static Image[] Keen6DomeCeilings
        {
            get
            {
                if (_keen6DomeCeilings == null)
                {
                    _keen6DomeCeilings = new Image[]
                    {
                        Properties.Resources.keen6_dome_ceiling1,
                        Properties.Resources.keen6_dome_ceiling2,
                        Properties.Resources.keen6_dome_ceiling3,
                    };
                }
                return _keen6DomeCeilings;
            }
        }

        private static Image[] _keen6ForestCeilings;

        public static Image[] Keen6ForestCeilings
        {
            get
            {
                if (_keen6ForestCeilings == null)
                {
                    _keen6ForestCeilings = new Image[]
                    {
                        Properties.Resources.keen6_forest_ceiling1,
                        Properties.Resources.keen6_forest_ceiling2,
                    };
                }
                return _keen6ForestCeilings;
            }
        }

        private static Image[] _keen6IndustrialCeilings;

        public static Image[] Keen6IndustrialCeilings
        {
            get
            {
                if (_keen6IndustrialCeilings == null)
                {
                    _keen6IndustrialCeilings = new Image[]
                    {
                        Properties.Resources.keen6_industrial_ceiling
                    };
                }
                return _keen6IndustrialCeilings;
            }
        }

        #endregion

        #endregion

        #region floors

        #region keen4

        private static Image _keen4CaveFloorMiddle;

        public static Image Keen4CaveFloorMiddle
        {
            get
            {
                if (_keen4CaveFloorMiddle == null)
                {
                    _keen4CaveFloorMiddle = Properties.Resources.keen4_cave_floor_middle;
                }
                return _keen4CaveFloorMiddle;
            }
        }

        private static Image _keen4CaveFloorEdgeRight;

        public static Image Keen4CaveFloorEdgeRight
        {
            get
            {
                if (_keen4CaveFloorEdgeRight == null)
                {
                    _keen4CaveFloorEdgeRight = Properties.Resources.keen4_cave_floor_edge_right;
                }
                return _keen4CaveFloorEdgeRight;
            }
        }

        private static Image _keen4CaveAirFloorEdgeLeft;

        public static Image Keen4CaveAirFloorEdgeLeft
        {
            get
            {
                if (_keen4CaveAirFloorEdgeLeft == null)
                {
                    _keen4CaveAirFloorEdgeLeft = Properties.Resources.keen4_cave_air_floor_edge_left;
                }
                return _keen4CaveAirFloorEdgeLeft;
            }
        }

        private static Image _keen4CaveAirFloorEdgeRight;

        public static Image Keen4CaveAirFloorEdgeRight
        {
            get
            {
                if (_keen4CaveAirFloorEdgeRight == null)
                {
                    _keen4CaveAirFloorEdgeRight = Properties.Resources.keen4_cave_air_floor_edge_right;
                }
                return _keen4CaveAirFloorEdgeRight;
            }
        }

        private static Image _keen4ForestFloorMiddle;

        public static Image Keen4ForestFloorMiddle
        {
            get
            {
                if (_keen4ForestFloorMiddle == null)
                {
                    _keen4ForestFloorMiddle = Properties.Resources.keen4_forest_floor_middle;
                }
                return _keen4ForestFloorMiddle;
            }
        }

        private static Image _keen4ForestFloorEdgeLeft;

        public static Image Keen4ForestFloorEdgeLeft
        {
            get
            {
                if (_keen4ForestFloorEdgeLeft == null)
                {
                    _keen4ForestFloorEdgeLeft = Properties.Resources.keen4_forest_floor_edge_left;
                }
                return _keen4ForestFloorEdgeLeft;
            }
        }

        private static Image _keen4ForestFloorEdgeRight;

        public static Image Keen4ForestFloorEdgeRight
        {
            get
            {
                if (_keen4ForestFloorEdgeRight == null)
                {
                    _keen4ForestFloorEdgeRight = Properties.Resources.keen4_forest_floor_edge_right;
                }
                return _keen4ForestFloorEdgeRight;
            }
        }

        private static Image _keen4PyramidFloorMiddle;

        public static Image Keen4PyramidFloorMiddle
        {
            get
            {
                if (_keen4PyramidFloorMiddle == null)
                {
                    _keen4PyramidFloorMiddle = Properties.Resources.keen4_pyramid_floor_middle;
                }
                return _keen4PyramidFloorMiddle;
            }
        }

        private static Image _keen4PyramidFloorEdgeLeft;

        public static Image Keen4PyramidFloorEdgeLeft
        {
            get
            {
                if (_keen4PyramidFloorEdgeLeft == null)
                {
                    _keen4PyramidFloorEdgeLeft = Properties.Resources.keen4_pyramid_floor_edge_left;
                }
                return _keen4PyramidFloorEdgeLeft;
            }
        }

        private static Image _keen4PyramidFloorEdgeRight;

        public static Image Keen4PyramidFloorEdgeRight
        {
            get
            {
                if (_keen4PyramidFloorEdgeRight == null)
                {
                    _keen4PyramidFloorEdgeRight = Properties.Resources.keen4_pyramid_floor_edge_right;
                }
                return _keen4PyramidFloorEdgeRight;
            }
        }

        private static Image _keen4MirageFloorMiddle;

        public static Image Keen4MirageFloorMiddle
        {
            get
            {
                if (_keen4MirageFloorMiddle == null)
                {
                    _keen4MirageFloorMiddle = Properties.Resources.keen4_mirage_floor_middle;
                }
                return _keen4MirageFloorMiddle;
            }
        }

        private static Image _keen4MirageFloorEdgeLeft;

        public static Image Keen4MirageFloorEdgeLeft
        {
            get
            {
                if (_keen4MirageFloorEdgeLeft == null)
                {
                    _keen4MirageFloorEdgeLeft = Properties.Resources.keen4_mirage_floor_edge_left;
                }
                return _keen4MirageFloorEdgeLeft;
            }
        }

        private static Image _keen4MirageFloorEdgeRight;

        public static Image Keen4MirageFloorEdgeRight
        {
            get
            {
                if (_keen4MirageFloorEdgeRight == null)
                {
                    _keen4MirageFloorEdgeRight = Properties.Resources.keen4_mirage_floor_edge_right;
                }
                return _keen4MirageFloorEdgeRight;
            }
        }

        private static Image _keen4MirageFloorToPlatformLeft;

        public static Image Keen4MirageFloorToPlatformLeft
        {
            get
            {
                if (_keen4MirageFloorToPlatformLeft == null)
                {
                    _keen4MirageFloorToPlatformLeft = Properties.Resources.keen4_mirage_floor_to_platform_left;
                }
                return _keen4MirageFloorToPlatformLeft;
            }
        }

        #endregion

        #region keen5

        private static Image _keen5BlackFloorMiddle;

        public static Image Keen5BlackFloorMiddle
        {
            get
            {
                if (_keen5BlackFloorMiddle == null)
                {
                    _keen5BlackFloorMiddle = Properties.Resources.keen5_floor_black_middle;
                }
                return _keen5BlackFloorMiddle;
            }
        }

        private static Image _keen5BlackFloorEdgeLeft;

        public static Image Keen5BlackFloorEdgeLeft
        {
            get
            {
                if (_keen5BlackFloorEdgeLeft == null)
                {
                    _keen5BlackFloorEdgeLeft = Properties.Resources.keen5_floor_black_floor_edge_left;
                }
                return _keen5BlackFloorEdgeLeft;
            }
        }

        private static Image _keen5BlackFloorEdgeRight;

        public static Image Keen5BlackFloorEdgeRight
        {
            get
            {
                if (_keen5BlackFloorEdgeRight == null)
                {
                    _keen5BlackFloorEdgeRight = Properties.Resources.keen5_floor_black_floor_edge_right;
                }
                return _keen5BlackFloorEdgeRight;
            }
        }

        private static Image _keen5BlackFloorToPlatformLeft;

        public static Image Keen5BlackFloorToPlatformLeft
        {
            get
            {
                if (_keen5BlackFloorToPlatformLeft == null)
                {
                    _keen5BlackFloorToPlatformLeft = Properties.Resources.keen5_black_floor_to_platform_left;
                }
                return _keen5BlackFloorToPlatformLeft;
            }
        }

        private static Image _keen5GreenFloorMiddle;

        public static Image Keen5GreenFloorMiddle
        {
            get
            {
                if (_keen5GreenFloorMiddle == null)
                {
                    _keen5GreenFloorMiddle = Properties.Resources.keen5_floor_green_middle;
                }
                return _keen5GreenFloorMiddle;
            }
        }

        private static Image _keen5GreenFloorEdgeLeft;

        public static Image Keen5GreenFloorEdgeLeft
        {
            get
            {
                if (_keen5GreenFloorEdgeLeft == null)
                {
                    _keen5GreenFloorEdgeLeft = Properties.Resources.keen5_floor_green_edge_left;
                }
                return _keen5GreenFloorEdgeLeft;
            }
        }

        private static Image _keen5GreenFloorEdgeRight;

        public static Image Keen5GreenFloorEdgeRight
        {
            get
            {
                if (_keen5GreenFloorEdgeRight == null)
                {
                    _keen5GreenFloorEdgeRight = Properties.Resources.keen5_floor_green_edge_right;
                }
                return _keen5GreenFloorEdgeRight;
            }
        }

        private static Image _keen5RedFloorMiddle;

        public static Image Keen5RedFloorMiddle
        {
            get
            {
                if (_keen5RedFloorMiddle == null)
                {
                    _keen5RedFloorMiddle = Properties.Resources.keen5_floor_red_middle;
                }
                return _keen5RedFloorMiddle;
            }
        }

        private static Image _keen5RedFloorEdgeLeft;

        public static Image Keen5RedFloorEdgeLeft
        {
            get
            {
                if (_keen5RedFloorEdgeLeft == null)
                {
                    _keen5RedFloorEdgeLeft = Properties.Resources.keen5_floor_red_edge_left;
                }
                return _keen5RedFloorEdgeLeft;
            }
        }

        private static Image _keen5RedFloorEdgeRight;

        public static Image Keen5RedFloorEdgeRight
        {
            get
            {
                if (_keen5RedFloorEdgeRight == null)
                {
                    _keen5RedFloorEdgeRight = Properties.Resources.keen5_floor_red_edge_right;
                }
                return _keen5RedFloorEdgeRight;
            }
        }

        private static Image _keen5RedFloorToPlatformLeft;

        public static Image Keen5RedFloorToPlatformLeft
        {
            get
            {
                if (_keen5RedFloorToPlatformLeft == null)
                {
                    _keen5RedFloorToPlatformLeft = Properties.Resources.keen5_red_floor_to_platform_left;
                }
                return _keen5RedFloorToPlatformLeft;
            }
        }

        #endregion

        #region keen6

        private static Image _keen6DomeFloorMiddle;

        public static Image Keen6DomeFloorMiddle
        {
            get
            {
                if (_keen6DomeFloorMiddle == null)
                {
                    _keen6DomeFloorMiddle = Properties.Resources.keen6_dome_floor_middle;
                }
                return _keen6DomeFloorMiddle;
            }
        }

        private static Image _keen6DomeFloorEdgeLeft;

        public static Image Keen6DomeFloorEdgeLeft
        {
            get
            {
                if (_keen6DomeFloorEdgeLeft == null)
                {
                    _keen6DomeFloorEdgeLeft = Properties.Resources.keen6_dome_floor_edge_left;
                }
                return _keen6DomeFloorEdgeLeft;
            }
        }

        private static Image _keen6DomeFloorEdgeRight;

        public static Image Keen6DomeFloorEdgeRight
        {
            get
            {
                if (_keen6DomeFloorEdgeRight == null)
                {
                    _keen6DomeFloorEdgeRight = Properties.Resources.keen6_dome_floor_edge_right;
                }
                return _keen6DomeFloorEdgeRight;
            }
        }

        private static Image _keen6ForestFloorMiddle;

        public static Image Keen6ForestFloorMiddle
        {
            get
            {
                if (_keen6ForestFloorMiddle == null)
                {
                    _keen6ForestFloorMiddle = Properties.Resources.keen6_forest_floor_middle;
                }
                return _keen6ForestFloorMiddle;
            }
        }

        private static Image _keen6ForestFloorEdgeLeft;

        public static Image Keen6ForestFloorEdgeLeft
        {
            get
            {
                if (_keen6ForestFloorEdgeLeft == null)
                {
                    _keen6ForestFloorEdgeLeft = Properties.Resources.keen6_forest_floor_edge_left;
                }
                return _keen6ForestFloorEdgeLeft;
            }
        }

        private static Image _keen6ForestFloorEdgeRight;

        public static Image Keen6ForestFloorEdgeRight
        {
            get
            {
                if (_keen6ForestFloorEdgeRight == null)
                {
                    _keen6ForestFloorEdgeRight = Properties.Resources.keen6_forest_floor_edge_right;
                }
                return _keen6ForestFloorEdgeRight;
            }
        }

        private static Image _keen6IndustrialFloorMiddle;

        public static Image Keen6IndustrialFloorMiddle
        {
            get
            {
                if (_keen6IndustrialFloorMiddle == null)
                {
                    _keen6IndustrialFloorMiddle = Properties.Resources.keen6_industrial_floor_middle;
                }
                return _keen6IndustrialFloorMiddle;
            }
        }

        private static Image _keen6IndustrialFloorEdgeLeft;

        public static Image Keen6IndustrialFloorEdgeLeft
        {
            get
            {
                if (_keen6IndustrialFloorEdgeLeft == null)
                {
                    _keen6IndustrialFloorEdgeLeft = Properties.Resources.keen6_industrial_floor_edge_left;
                }
                return _keen6IndustrialFloorEdgeLeft;
            }
        }

        private static Image _keen6IndustrialFloorEdgeRight;

        public static Image Keen6IndustrialFloorEdgeRight
        {
            get
            {
                if (_keen6IndustrialFloorEdgeRight == null)
                {
                    _keen6IndustrialFloorEdgeRight = Properties.Resources.keen6_industrial_floor_edge_right;
                }
                return _keen6IndustrialFloorEdgeRight;
            }
        }

        private static Image _keen6IndustrialSingleBlock;

        public static Image Keen6IndustrialSingleBlock
        {
            get
            {
                if (_keen6IndustrialSingleBlock == null)
                {
                    _keen6IndustrialSingleBlock = Properties.Resources.keen6_industrial_single_block;
                }
                return _keen6IndustrialSingleBlock;
            }
        }

        #endregion

        #endregion

        #region platforms

        #region common

        private static Image[] _flippingPlatformImages;

        public static Image[] FlippingPlatformImages
        {
            get
            {
                if (_flippingPlatformImages == null)
                {
                    _flippingPlatformImages = new Image[]
                    {
                        Properties.Resources.flipping_platform_still,
                        Properties.Resources.flipping_platform_flip_45,
                        Properties.Resources.flipping_platform_flip_90,
                        Properties.Resources.flipping_platform_flip_135
                    };
                }
                return _flippingPlatformImages;
            }
        }

        #endregion

        #region keen4

        private static Image _keen4CavePlatformLeftEdge;

        public static Image Keen4CavePlatformLeftEdge
        {
            get
            {
                if (_keen4CavePlatformLeftEdge == null)
                {
                    _keen4CavePlatformLeftEdge = Properties.Resources.keen4_cave_platform_left_edge;
                }
                return _keen4CavePlatformLeftEdge;
            }
        }

        private static Image _keen4CavePlatformMiddle;

        public static Image Keen4CavePlatformMiddle
        {
            get
            {
                if (_keen4CavePlatformMiddle == null)
                {
                    _keen4CavePlatformMiddle = Properties.Resources.keen4_cave_platform_middle;
                }
                return _keen4CavePlatformMiddle;
            }
        }

        private static Image _keen4CavePlatformRightEdge;

        public static Image Keen4CavePlatformRightEdge
        {
            get
            {
                if (_keen4CavePlatformRightEdge == null)
                {
                    _keen4CavePlatformRightEdge = Properties.Resources.keen4_cave_platform_right_edge;
                }
                return _keen4CavePlatformRightEdge;
            }
        }

        private static Image _keen4ForestPlatformLeftEdge;

        public static Image Keen4ForestPlatformLeftEdge
        {
            get
            {
                if (_keen4ForestPlatformLeftEdge == null)
                {
                    _keen4ForestPlatformLeftEdge = Properties.Resources.keen4_forest_platform_left_edge;
                }
                return _keen4ForestPlatformLeftEdge;
            }
        }

        private static Image _keen4ForestPlatformMiddle;

        public static Image Keen4ForestPlatformMiddle
        {
            get
            {
                if (_keen4ForestPlatformMiddle == null)
                {
                    _keen4ForestPlatformMiddle = Properties.Resources.keen4_forest_platform_middle;
                }
                return _keen4ForestPlatformMiddle;
            }
        }

        private static Image _keen4ForestPlatformRightEdge;

        public static Image Keen4ForestPlatformRightEdge
        {
            get
            {
                if (_keen4ForestPlatformRightEdge == null)
                {
                    _keen4ForestPlatformRightEdge = Properties.Resources.keen4_forest_platform_right_edge;
                }
                return _keen4ForestPlatformRightEdge;
            }
        }

        private static Image _keen4ForestPlatformSingle;

        public static Image Keen4ForestPlatformSingle
        {
            get
            {
                if (_keen4ForestPlatformSingle == null)
                {
                    _keen4ForestPlatformSingle = Properties.Resources.keen4_forest_platform_single;
                }
                return _keen4ForestPlatformSingle;
            }
        }

        private static Image[] _keen4MiragePlatformImages;

        public static Image[] Keen4MiragePlatformImages
        {
            get
            {
                if (_keen4MiragePlatformImages == null)
                {
                    _keen4MiragePlatformImages = new Image[]
                    {
                        Properties.Resources.keen4_mirage_platform1,
                        Properties.Resources.keen4_mirage_platform2,
                        Properties.Resources.keen4_mirage_platform3,
                        Properties.Resources.keen4_mirage_platform4
                    };
                }
                return _keen4MiragePlatformImages;
            }
        }

        private static Image _keen4MiragePlatformLeftEdge;

        public static Image Keen4MiragePlatformLeftEdge
        {
            get
            {
                if (_keen4MiragePlatformLeftEdge == null)
                {
                    _keen4MiragePlatformLeftEdge = Properties.Resources.keen4_mirage_platform_left_edge;
                }
                return _keen4MiragePlatformLeftEdge;
            }
        }

        private static Image _keen4MiragePlatformMiddle;

        public static Image Keen4MiragePlatformMiddle
        {
            get
            {
                if (_keen4MiragePlatformMiddle == null)
                {
                    _keen4MiragePlatformMiddle = Properties.Resources.keen4_mirage_platform_middle;
                }
                return _keen4MiragePlatformMiddle;
            }
        }

        private static Image _keen4MiragePlatformRightEdge;

        public static Image Keen4MiragePlatformRightEdge
        {
            get
            {
                if (_keen4MiragePlatformRightEdge == null)
                {
                    _keen4MiragePlatformRightEdge = Properties.Resources.keen4_mirage_platform_right_edge;
                }
                return _keen4MiragePlatformRightEdge;
            }
        }

        private static Image _keen4MiragePlatformSingle;

        public static Image Keen4MiragePlatformSingle
        {
            get
            {
                if (_keen4MiragePlatformSingle == null)
                {
                    _keen4MiragePlatformSingle = Properties.Resources.keen4_mirage_platform_single;
                }
                return _keen4MiragePlatformSingle;
            }
        }

        private static Image _keen4PlatformStationary;

        public static Image Keen4PlatformStationary
        {
            get
            {
                if (_keen4PlatformStationary == null)
                {
                    _keen4PlatformStationary = Properties.Resources.keen4_platform_stationary;
                }
                return _keen4PlatformStationary;
            }
        }

        private static Image _keen4RemovablePlatform;

        public static Image Keen4RemovablePlatform
        {
            get
            {
                if (_keen4RemovablePlatform == null)
                {
                    _keen4RemovablePlatform = Properties.Resources.keen4_removable_platform;
                }
                return _keen4RemovablePlatform;
            }
        }

        private static Image _keen4RemovablePlatformInactive;

        public static Image Keen4RemovablePlatformInactive
        {
            get
            {
                if (_keen4RemovablePlatformInactive == null)
                {
                    _keen4RemovablePlatformInactive = Properties.Resources.keen4_removable_platform_inactive;
                }
                return _keen4RemovablePlatformInactive;
            }
        }

        private static Image _keen4RemovablePlatformLeftEdge;

        public static Image Keen4RemovablePlatformLeftEdge
        {
            get
            {
                if (_keen4RemovablePlatformLeftEdge == null)
                {
                    _keen4RemovablePlatformLeftEdge = Properties.Resources.keen4_removable_platform_left_edge;
                }
                return _keen4RemovablePlatformLeftEdge;
            }
        }

        private static Image _keen4RemovablePlatformLeftEdgeFilled;

        public static Image Keen4RemovablePlatformLeftEdgeFilled
        {
            get
            {
                if (_keen4RemovablePlatformLeftEdgeFilled == null)
                {
                    _keen4RemovablePlatformLeftEdgeFilled = Properties.Resources.keen4_removable_platform_left_edge_filled;
                }
                return _keen4RemovablePlatformLeftEdgeFilled;
            }
        }

        private static Image _keen4RemovablePlatformLeftEdgeFilledPyramid;

        public static Image Keen4RemovablePlatformLeftEdgeFilledPyramid
        {
            get
            {
                if (_keen4RemovablePlatformLeftEdgeFilledPyramid == null)
                {
                    _keen4RemovablePlatformLeftEdgeFilledPyramid = Properties.Resources.keen4_removable_platform_left_edge_filled_pyramid;
                }
                return _keen4RemovablePlatformLeftEdgeFilledPyramid;
            }
        }

        private static Image _keen4RemovablePlatformLeftEdgePyramid;

        public static Image Keen4RemovablePlatformLeftEdgePyramid
        {
            get
            {
                if (_keen4RemovablePlatformLeftEdgePyramid == null)
                {
                    _keen4RemovablePlatformLeftEdgePyramid = Properties.Resources.keen4_removable_platform_left_edge_pyramid;
                }
                return _keen4RemovablePlatformLeftEdgePyramid;
            }
        }

        private static Image _keen4RemovablePlatformRightEdge;

        public static Image Keen4RemovablePlatformRightEdge
        {
            get
            {
                if (_keen4RemovablePlatformRightEdge == null)
                {
                    _keen4RemovablePlatformRightEdge = Properties.Resources.keen4_removable_platform_right_edge;
                }
                return _keen4RemovablePlatformRightEdge;
            }
        }

        private static Image _keen4RemovablePlatformRightEdgeFilled;

        public static Image Keen4RemovablePlatformRightEdgeFilled
        {
            get
            {
                if (_keen4RemovablePlatformRightEdgeFilled == null)
                {
                    _keen4RemovablePlatformRightEdgeFilled = Properties.Resources.keen4_removable_platform_right_edge_filled;
                }
                return _keen4RemovablePlatformRightEdgeFilled;
            }
        }

        private static Image _keen4RemovablePlatformRightEdgeFilledPyramid;

        public static Image Keen4RemovablePlatformRightEdgeFilledPyramid
        {
            get
            {
                if (_keen4RemovablePlatformRightEdgeFilledPyramid == null)
                {
                    _keen4RemovablePlatformRightEdgeFilledPyramid = Properties.Resources.keen4_removable_platform_right_edge_filled_pyramid;
                }
                return _keen4RemovablePlatformRightEdgeFilledPyramid;
            }
        }

        private static Image _keen4RemovablePlatformRightEdgePyramid;

        public static Image Keen4RemovablePlatformRightEdgePyramid
        {
            get
            {
                if (_keen4RemovablePlatformRightEdgePyramid == null)
                {
                    _keen4RemovablePlatformRightEdgePyramid = Properties.Resources.keen4_removable_platform_right_edge_pyramid;
                }
                return _keen4RemovablePlatformRightEdgePyramid;
            }
        }

        #endregion

        #region keen5

        private static Image _keen5BlueCylinderMiddle;

        public static Image Keen5BlueCylinderMiddle
        {
            get
            {
                if (_keen5BlueCylinderMiddle == null)
                {
                    _keen5BlueCylinderMiddle = Properties.Resources.keen5_blue_cylinder_middle;
                }
                return _keen5BlueCylinderMiddle;
            }
        }

        private static Image _keen5GreenCylinderMiddle;

        public static Image Keen5GreenCylinderMiddle
        {
            get
            {
                if (_keen5GreenCylinderMiddle == null)
                {
                    _keen5GreenCylinderMiddle = Properties.Resources.keen5_green_cylinder_middle;
                }
                return _keen5GreenCylinderMiddle;
            }
        }

        private static Image _keen5ManholeBlack;

        public static Image Keen5ManholeBlack
        {
            get
            {
                if (_keen5ManholeBlack == null)
                {
                    _keen5ManholeBlack = Properties.Resources.keen5_manhole_black;
                }
                return _keen5ManholeBlack;
            }
        }

        private static Image _keen5ManholeGreen;

        public static Image Keen5ManholeGreen
        {
            get
            {
                if (_keen5ManholeGreen == null)
                {
                    _keen5ManholeGreen = Properties.Resources.keen5_manhole_green;
                }
                return _keen5ManholeGreen;
            }
        }

        private static Image _keen5ManholeRed;

        public static Image Keen5ManholeRed
        {
            get
            {
                if (_keen5ManholeRed == null)
                {
                    _keen5ManholeRed = Properties.Resources.keen5_manhole_red;
                }
                return _keen5ManholeRed;
            }
        }

        private static Image _keen5OrangePlatform;

        public static Image Keen5OrangePlatform
        {
            get
            {
                if (_keen5OrangePlatform == null)
                {
                    _keen5OrangePlatform = Properties.Resources.keen5_orange_platform;
                }
                return _keen5OrangePlatform;
            }
        }

        private static Image _keen5PinkPlatform;

        public static Image Keen5PinkPlatform
        {
            get
            {
                if (_keen5PinkPlatform == null)
                {
                    _keen5PinkPlatform = Properties.Resources.keen5_pink_platform;
                }
                return _keen5PinkPlatform;
            }
        }

        private static Image _keen5PipePlatform;

        public static Image Keen5PipePlatform
        {
            get
            {
                if (_keen5PipePlatform == null)
                {
                    _keen5PipePlatform = Properties.Resources.keen5_pipe_platform;
                }
                return _keen5PipePlatform;
            }
        }

        private static Image _keen5PlatformBlueEdgeLeft;

        public static Image Keen5PlatformBlueEdgeLeft
        {
            get
            {
                if (_keen5PlatformBlueEdgeLeft == null)
                {
                    _keen5PlatformBlueEdgeLeft = Properties.Resources.keen5_platform_blue_edge_left;
                }
                return _keen5PlatformBlueEdgeLeft;
            }
        }

        private static Image _keen5PlatformBlueEdgeRight;

        public static Image Keen5PlatformBlueEdgeRight
        {
            get
            {
                if (_keen5PlatformBlueEdgeRight == null)
                {
                    _keen5PlatformBlueEdgeRight = Properties.Resources.keen5_platform_blue_edge_right;
                }
                return _keen5PlatformBlueEdgeRight;
            }
        }

        private static Image _keen5PlatformBlueMiddle;

        public static Image Keen5PlatformBlueMiddle
        {
            get
            {
                if (_keen5PlatformBlueMiddle == null)
                {
                    _keen5PlatformBlueMiddle = Properties.Resources.keen5_platform_blue_middle;
                }
                return _keen5PlatformBlueMiddle;
            }
        }

        private static Image _keen5PlatformGreenEdgeLeft;

        public static Image Keen5PlatformGreenEdgeLeft
        {
            get
            {
                if (_keen5PlatformGreenEdgeLeft == null)
                {
                    _keen5PlatformGreenEdgeLeft = Properties.Resources.keen5_platform_green_edge_left;
                }
                return _keen5PlatformGreenEdgeLeft;
            }
        }

        private static Image _keen5PlatformGreenEdgeRight;

        public static Image Keen5PlatformGreenEdgeRight
        {
            get
            {
                if (_keen5PlatformGreenEdgeRight == null)
                {
                    _keen5PlatformGreenEdgeRight = Properties.Resources.keen5_platform_green_edge_right;
                }
                return _keen5PlatformGreenEdgeRight;
            }
        }

        private static Image _keen5PlatformGreenMiddle;

        public static Image Keen5PlatformGreenMiddle
        {
            get
            {
                if (_keen5PlatformGreenMiddle == null)
                {
                    _keen5PlatformGreenMiddle = Properties.Resources.keen5_platform_green_middle;
                }
                return _keen5PlatformGreenMiddle;
            }
        }

        private static Image _keen5PlatformRedEdgeLeft;

        public static Image Keen5PlatformRedEdgeLeft
        {
            get
            {
                if (_keen5PlatformRedEdgeLeft == null)
                {
                    _keen5PlatformRedEdgeLeft = Properties.Resources.keen5_platform_red_edge_left;
                }
                return _keen5PlatformRedEdgeLeft;
            }
        }

        private static Image _keen5PlatformRedEdgeRight;

        public static Image Keen5PlatformRedEdgeRight
        {
            get
            {
                if (_keen5PlatformRedEdgeRight == null)
                {
                    _keen5PlatformRedEdgeRight = Properties.Resources.keen5_platform_red_edge_right;
                }
                return _keen5PlatformRedEdgeRight;
            }
        }

        private static Image _keen5PlatformRedMiddle;

        public static Image Keen5PlatformRedMiddle
        {
            get
            {
                if (_keen5PlatformRedMiddle == null)
                {
                    _keen5PlatformRedMiddle = Properties.Resources.keen5_platform_red_middle;
                }
                return _keen5PlatformRedMiddle;
            }
        }

        private static Image _keen5RedCylinderMiddle;

        public static Image Keen5RedCylinderMiddle
        {
            get
            {
                if (_keen5RedCylinderMiddle == null)
                {
                    _keen5RedCylinderMiddle = Properties.Resources.keen5_red_cylinder_middle;
                }
                return _keen5RedCylinderMiddle;
            }
        }

        private static Image _keen5RemovablePlatformLeftEdgeBlack;

        public static Image Keen5RemovablePlatformLeftEdgeBlack
        {
            get
            {
                if (_keen5RemovablePlatformLeftEdgeBlack == null)
                {
                    _keen5RemovablePlatformLeftEdgeBlack = Properties.Resources.keen5_removable_platform_left_edge_black;
                }
                return _keen5RemovablePlatformLeftEdgeBlack;
            }
        }

        private static Image _keen5RemovablePlatformLeftEdgeFilledBlack;

        public static Image Keen5RemovablePlatformLeftEdgeFilledBlack
        {
            get
            {
                if (_keen5RemovablePlatformLeftEdgeFilledBlack == null)
                {
                    _keen5RemovablePlatformLeftEdgeFilledBlack = Properties.Resources.keen5_removable_platform_left_edge_filled_black;
                }
                return _keen5RemovablePlatformLeftEdgeFilledBlack;
            }
        }

        private static Image _keen5RemovablePlatformLeftEdgeFilledGreen;

        public static Image Keen5RemovablePlatformLeftEdgeFilledGreen
        {
            get
            {
                if (_keen5RemovablePlatformLeftEdgeFilledGreen == null)
                {
                    _keen5RemovablePlatformLeftEdgeFilledGreen = Properties.Resources.keen5_removable_platform_left_edge_filled_green;
                }
                return _keen5RemovablePlatformLeftEdgeFilledGreen;
            }
        }

        private static Image _keen5RemovablePlatformLeftEdgeFilledRed;

        public static Image Keen5RemovablePlatformLeftEdgeFilledRed
        {
            get
            {
                if (_keen5RemovablePlatformLeftEdgeFilledRed == null)
                {
                    _keen5RemovablePlatformLeftEdgeFilledRed = Properties.Resources.keen5_removable_platform_left_edge_filled_red;
                }
                return _keen5RemovablePlatformLeftEdgeFilledRed;
            }
        }

        private static Image _keen5RemovablePlatformLeftEdgeGreen;

        public static Image Keen5RemovablePlatformLeftEdgeGreen
        {
            get
            {
                if (_keen5RemovablePlatformLeftEdgeGreen == null)
                {
                    _keen5RemovablePlatformLeftEdgeGreen = Properties.Resources.keen5_removable_platform_left_edge_green;
                }
                return _keen5RemovablePlatformLeftEdgeGreen;
            }
        }

        private static Image _keen5RemovablePlatformLeftEdgeRed;

        public static Image Keen5RemovablePlatformLeftEdgeRed
        {
            get
            {
                if (_keen5RemovablePlatformLeftEdgeRed == null)
                {
                    _keen5RemovablePlatformLeftEdgeRed = Properties.Resources.keen5_removable_platform_left_edge_red;
                }
                return _keen5RemovablePlatformLeftEdgeRed;
            }
        }

        private static Image _keen5RemovablePlatformRightEdgeBlack;

        public static Image Keen5RemovablePlatformRightEdgeBlack
        {
            get
            {
                if (_keen5RemovablePlatformRightEdgeBlack == null)
                {
                    _keen5RemovablePlatformRightEdgeBlack = Properties.Resources.keen5_removable_platform_right_edge_black;
                }
                return _keen5RemovablePlatformRightEdgeBlack;
            }
        }

        private static Image _keen5RemovablePlatformRightEdgeFilledBlack;

        public static Image Keen5RemovablePlatformRightEdgeFilledBlack
        {
            get
            {
                if (_keen5RemovablePlatformRightEdgeFilledBlack == null)
                {
                    _keen5RemovablePlatformRightEdgeFilledBlack = Properties.Resources.keen5_removable_platform_right_edge_filled_black;
                }
                return _keen5RemovablePlatformRightEdgeFilledBlack;
            }
        }

        private static Image _keen5RemovablePlatformRightEdgeFilledGreen;

        public static Image Keen5RemovablePlatformRightEdgeFilledGreen
        {
            get
            {
                if (_keen5RemovablePlatformRightEdgeFilledGreen == null)
                {
                    _keen5RemovablePlatformRightEdgeFilledGreen = Properties.Resources.keen5_removable_platform_right_edge_filled_green;
                }
                return _keen5RemovablePlatformRightEdgeFilledGreen;
            }
        }

        private static Image _keen5RemovablePlatformRightEdgeFilledRed;

        public static Image Keen5RemovablePlatformRightEdgeFilledRed
        {
            get
            {
                if (_keen5RemovablePlatformRightEdgeFilledRed == null)
                {
                    _keen5RemovablePlatformRightEdgeFilledRed = Properties.Resources.keen5_removable_platform_right_edge_filled_red;
                }
                return _keen5RemovablePlatformRightEdgeFilledRed;
            }
        }

        private static Image _keen5RemovablePlatformRightEdgeGreen;

        public static Image Keen5RemovablePlatformRightEdgeGreen
        {
            get
            {
                if (_keen5RemovablePlatformRightEdgeGreen == null)
                {
                    _keen5RemovablePlatformRightEdgeGreen = Properties.Resources.keen5_removable_platform_right_edge_green;
                }
                return _keen5RemovablePlatformRightEdgeGreen;
            }
        }

        private static Image _keen5RemovablePlatformRightEdgeRed;

        public static Image Keen5RemovablePlatformRightEdgeRed
        {
            get
            {
                if (_keen5RemovablePlatformRightEdgeRed == null)
                {
                    _keen5RemovablePlatformRightEdgeRed = Properties.Resources.keen5_removable_platform_right_edge_red;
                }
                return _keen5RemovablePlatformRightEdgeRed;
            }
        }

        private static Image _keen5SinglePlatformBlue;

        public static Image Keen5SinglePlatformBlue
        {
            get
            {
                if (_keen5SinglePlatformBlue == null)
                {
                    _keen5SinglePlatformBlue = Properties.Resources.keen5_single_platform_blue;
                }
                return _keen5SinglePlatformBlue;
            }
        }

        private static Image _keen5SinglePlatformRed;

        public static Image Keen5SinglePlatformRed
        {
            get
            {
                if (_keen5SinglePlatformRed == null)
                {
                    _keen5SinglePlatformRed = Properties.Resources.keen5_single_platform_red;
                }
                return _keen5SinglePlatformRed;
            }
        }

        #endregion

        #region keen6

        private static Image _keen6BipPlatform;

        public static Image Keen6BipPlatform
        {
            get
            {
                if (_keen6BipPlatform == null)
                {
                    _keen6BipPlatform = Properties.Resources.keen6_bip_platform;
                }
                return _keen6BipPlatform;
            }
        }

        private static Image _keen6ClawPlatform;

        public static Image Keen6ClawPlatform
        {
            get
            {
                if (_keen6ClawPlatform == null)
                {
                    _keen6ClawPlatform = Properties.Resources.keen6_claw_platform;
                }
                return _keen6ClawPlatform;
            }
        }

        private static Image _keen6ClawPlatformArm;

        public static Image Keen6ClawPlatformArm
        {
            get
            {
                if (_keen6ClawPlatformArm == null)
                {
                    _keen6ClawPlatformArm = Properties.Resources.keen6_claw_platform_arm;
                }
                return _keen6ClawPlatformArm;
            }
        }

        private static Image _keen6DomePlatformEdgeLeft;

        public static Image Keen6DomePlatformEdgeLeft
        {
            get
            {
                if (_keen6DomePlatformEdgeLeft == null)
                {
                    _keen6DomePlatformEdgeLeft = Properties.Resources.keen6_dome_platform_edge_left;
                }
                return _keen6DomePlatformEdgeLeft;
            }
        }

        private static Image _keen6DomePlatformEdgeRight;

        public static Image Keen6DomePlatformEdgeRight
        {
            get
            {
                if (_keen6DomePlatformEdgeRight == null)
                {
                    _keen6DomePlatformEdgeRight = Properties.Resources.keen6_dome_platform_edge_right;
                }
                return _keen6DomePlatformEdgeRight;
            }
        }

        private static Image _keen6DomePlatformMiddle;

        public static Image Keen6DomePlatformMiddle
        {
            get
            {
                if (_keen6DomePlatformMiddle == null)
                {
                    _keen6DomePlatformMiddle = Properties.Resources.keen6_dome_platform_middle;
                }
                return _keen6DomePlatformMiddle;
            }
        }

        private static Image _keen6DomePlatformSingle;

        public static Image Keen6DomePlatformSingle
        {
            get
            {
                if (_keen6DomePlatformSingle == null)
                {
                    _keen6DomePlatformSingle = Properties.Resources.keen6_dome_platform_single;
                }
                return _keen6DomePlatformSingle;
            }
        }

        private static Image _keen6EyeballPlatform;

        public static Image Keen6EyeballPlatform
        {
            get
            {
                if (_keen6EyeballPlatform == null)
                {
                    _keen6EyeballPlatform = Properties.Resources.keen6_eyeball_platform;
                }
                return _keen6EyeballPlatform;
            }
        }

        private static Image _keen6IndustrialPlatformLeftEdge;

        public static Image Keen6IndustrialPlatformLeftEdge
        {
            get
            {
                if (_keen6IndustrialPlatformLeftEdge == null)
                {
                    _keen6IndustrialPlatformLeftEdge = Properties.Resources.keen6_industrial_platform_left_edge;
                }
                return _keen6IndustrialPlatformLeftEdge;
            }
        }

        private static Image _keen6IndustrialPlatformMiddle;

        public static Image Keen6IndustrialPlatformMiddle
        {
            get
            {
                if (_keen6IndustrialPlatformMiddle == null)
                {
                    _keen6IndustrialPlatformMiddle = Properties.Resources.keen6_industrial_platform_middle;
                }
                return _keen6IndustrialPlatformMiddle;
            }
        }

        private static Image _keen6IndustrialPlatformRightEdge;

        public static Image Keen6IndustrialPlatformRightEdge
        {
            get
            {
                if (_keen6IndustrialPlatformRightEdge == null)
                {
                    _keen6IndustrialPlatformRightEdge = Properties.Resources.keen6_industrial_platform_right_edge;
                }
                return _keen6IndustrialPlatformRightEdge;
            }
        }

        private static Image _keen6IndustrialSinglePlatform;

        public static Image Keen6IndustrialSinglePlatform
        {
            get
            {
                if (_keen6IndustrialSinglePlatform == null)
                {
                    _keen6IndustrialSinglePlatform = Properties.Resources.keen6_industrial_single_platform;
                }
                return _keen6IndustrialSinglePlatform;
            }
        }

        private static Image _keen6RemovablePlatformForestLeftEdge;

        public static Image Keen6RemovablePlatformForestLeftEdge
        {
            get
            {
                if (_keen6RemovablePlatformForestLeftEdge == null)
                {
                    _keen6RemovablePlatformForestLeftEdge = Properties.Resources.keen6_removable_platform_forest_left_edge;
                }
                return _keen6RemovablePlatformForestLeftEdge;
            }
        }

        private static Image _keen6RemovablePlatformForestLeftEdgeFilled;

        public static Image Keen6RemovablePlatformForestLeftEdgeFilled
        {
            get
            {
                if (_keen6RemovablePlatformForestLeftEdgeFilled == null)
                {
                    _keen6RemovablePlatformForestLeftEdgeFilled = Properties.Resources.keen6_removable_platform_forest_left_edge_filled;
                }
                return _keen6RemovablePlatformForestLeftEdgeFilled;
            }
        }

        private static Image _keen6RemovablePlatformForestRightEdge;

        public static Image Keen6RemovablePlatformForestRightEdge
        {
            get
            {
                if (_keen6RemovablePlatformForestRightEdge == null)
                {
                    _keen6RemovablePlatformForestRightEdge = Properties.Resources.keen6_removable_platform_forest_right_edge;
                }
                return _keen6RemovablePlatformForestRightEdge;
            }
        }

        private static Image _keen6RemovablePlatformForestRightEdgeFilled;

        public static Image Keen6RemovablePlatformForestRightEdgeFilled
        {
            get
            {
                if (_keen6RemovablePlatformForestRightEdgeFilled == null)
                {
                    _keen6RemovablePlatformForestRightEdgeFilled = Properties.Resources.keen6_removable_platform_forest_right_edge_filled;
                }
                return _keen6RemovablePlatformForestRightEdgeFilled;
            }
        }

        private static Image _keen6RemovablePlatformLeftEdgeDome;

        public static Image Keen6RemovablePlatformLeftEdgeDome
        {
            get
            {
                if (_keen6RemovablePlatformLeftEdgeDome == null)
                {
                    _keen6RemovablePlatformLeftEdgeDome = Properties.Resources.keen6_removable_platform_left_edge_dome;
                }
                return _keen6RemovablePlatformLeftEdgeDome;
            }
        }

        private static Image _keen6RemovablePlatformLeftEdgeFilledDome;

        public static Image Keen6RemovablePlatformLeftEdgeFilledDome
        {
            get
            {
                if (_keen6RemovablePlatformLeftEdgeFilledDome == null)
                {
                    _keen6RemovablePlatformLeftEdgeFilledDome = Properties.Resources.keen6_removable_platform_left_edge_filled_dome;
                }
                return _keen6RemovablePlatformLeftEdgeFilledDome;
            }
        }

        private static Image _keen6RemovablePlatformRightEdgeDome;

        public static Image Keen6RemovablePlatformRightEdgeDome
        {
            get
            {
                if (_keen6RemovablePlatformRightEdgeDome == null)
                {
                    _keen6RemovablePlatformRightEdgeDome = Properties.Resources.keen6_removable_platform_right_edge_dome;
                }
                return _keen6RemovablePlatformRightEdgeDome;
            }
        }

        private static Image _keen6RemovablePlatformRightEdgeFilledDome;

        public static Image Keen6RemovablePlatformRightEdgeFilledDome
        {
            get
            {
                if (_keen6RemovablePlatformRightEdgeFilledDome == null)
                {
                    _keen6RemovablePlatformRightEdgeFilledDome = Properties.Resources.keen6_removable_platform_right_edge_filled_dome;
                }
                return _keen6RemovablePlatformRightEdgeFilledDome;
            }
        }

        #endregion

        #endregion

        #region walls

        #region keen4

        private static Image _keen4CaveWallEdgeLeft;

        public static Image Keen4CaveWallEdgeLeft
        {
            get
            {
                if (_keen4CaveWallEdgeLeft == null)
                {
                    _keen4CaveWallEdgeLeft = Properties.Resources.keen4_cave_wall_edge_left;
                }
                return _keen4CaveWallEdgeLeft;
            }
        }

        private static Image _keen4CaveWallEdgeRight;

        public static Image Keen4CaveWallEdgeRight
        {
            get
            {
                if (_keen4CaveWallEdgeRight == null)
                {
                    _keen4CaveWallEdgeRight = Properties.Resources.keen4_cave_wall_edge_right;
                }
                return _keen4CaveWallEdgeRight;
            }
        }

        private static Image _keen4CaveWallMiddle;

        public static Image Keen4CaveWallMiddle
        {
            get
            {
                if (_keen4CaveWallMiddle == null)
                {
                    _keen4CaveWallMiddle = Properties.Resources.keen4_cave_wall_middle;
                }
                return _keen4CaveWallMiddle;
            }
        }

        private static Image _keen4ForestWallLeftEdge;

        public static Image Keen4ForestWallLeftEdge
        {
            get
            {
                if (_keen4ForestWallLeftEdge == null)
                {
                    _keen4ForestWallLeftEdge = Properties.Resources.keen4_forest_wall_left_edge;
                }
                return _keen4ForestWallLeftEdge;
            }
        }

        private static Image _keen4ForestWallMiddle;

        public static Image Keen4ForestWallMiddle
        {
            get
            {
                if (_keen4ForestWallMiddle == null)
                {
                    _keen4ForestWallMiddle = Properties.Resources.keen4_forest_wall_middle;
                }
                return _keen4ForestWallMiddle;
            }
        }

        private static Image _keen4ForestWallRightEdge;

        public static Image Keen4ForestWallRightEdge
        {
            get
            {
                if (_keen4ForestWallRightEdge == null)
                {
                    _keen4ForestWallRightEdge = Properties.Resources.keen4_forest_wall_right_edge;
                }
                return _keen4ForestWallRightEdge;
            }
        }

        private static Image _keen4MirageWallLeftEdge;

        public static Image Keen4MirageWallLeftEdge
        {
            get
            {
                if (_keen4MirageWallLeftEdge == null)
                {
                    _keen4MirageWallLeftEdge = Properties.Resources.keen4_mirage_wall_left_edge;
                }
                return _keen4MirageWallLeftEdge;
            }
        }

        private static Image _keen4MirageWallMiddle;

        public static Image Keen4MirageWallMiddle
        {
            get
            {
                if (_keen4MirageWallMiddle == null)
                {
                    _keen4MirageWallMiddle = Properties.Resources.keen4_mirage_wall_middle;
                }
                return _keen4MirageWallMiddle;
            }
        }

        private static Image _keen4MirageWallRightEdge;

        public static Image Keen4MirageWallRightEdge
        {
            get
            {
                if (_keen4MirageWallRightEdge == null)
                {
                    _keen4MirageWallRightEdge = Properties.Resources.keen4_mirage_wall_right_edge;
                }
                return _keen4MirageWallRightEdge;
            }
        }

        private static Image _keen4MirageWallToPlatformLeft;

        public static Image Keen4MirageWallToPlatformLeft
        {
            get
            {
                if (_keen4MirageWallToPlatformLeft == null)
                {
                    _keen4MirageWallToPlatformLeft = Properties.Resources.keen4_mirage_wall_to_platform_left;
                }
                return _keen4MirageWallToPlatformLeft;
            }
        }

        private static Image _keen4MirageWallToPlatformRight;

        public static Image Keen4MirageWallToPlatformRight
        {
            get
            {
                if (_keen4MirageWallToPlatformRight == null)
                {
                    _keen4MirageWallToPlatformRight = Properties.Resources.keen4_mirage_wall_to_platform_right;
                }
                return _keen4MirageWallToPlatformRight;
            }
        }

        private static Image _keen4PyramidWallEdgeLeft;

        public static Image Keen4PyramidWallEdgeLeft
        {
            get
            {
                if (_keen4PyramidWallEdgeLeft == null)
                {
                    _keen4PyramidWallEdgeLeft = Properties.Resources.keen4_pyramid_wall_edge_left;
                }
                return _keen4PyramidWallEdgeLeft;
            }
        }

        private static Image _keen4PyramidWallEdgeRight;

        public static Image Keen4PyramidWallEdgeRight
        {
            get
            {
                if (_keen4PyramidWallEdgeRight == null)
                {
                    _keen4PyramidWallEdgeRight = Properties.Resources.keen4_pyramid_wall_edge_right;
                }
                return _keen4PyramidWallEdgeRight;
            }
        }

        private static Image _keen4PyramidWallMiddle;

        public static Image Keen4PyramidWallMiddle
        {
            get
            {
                if (_keen4PyramidWallMiddle == null)
                {
                    _keen4PyramidWallMiddle = Properties.Resources.keen4_pyramid_wall_middle;
                }
                return _keen4PyramidWallMiddle;
            }
        }

        #endregion

        #region keen5

        private static Image _keen5AlternateBlackTileLeft;

        public static Image Keen5AlternateBlackTileLeft
        {
            get
            {
                if (_keen5AlternateBlackTileLeft == null)
                {
                    _keen5AlternateBlackTileLeft = Properties.Resources.keen5_alternate_black_tile_left;
                }
                return _keen5AlternateBlackTileLeft;
            }
        }

        private static Image _keen5AlternateBlackTileRight;

        public static Image Keen5AlternateBlackTileRight
        {
            get
            {
                if (_keen5AlternateBlackTileRight == null)
                {
                    _keen5AlternateBlackTileRight = Properties.Resources.keen5_alternate_black_tile_right;
                }
                return _keen5AlternateBlackTileRight;
            }
        }

        private static Image _keen5BlackPortalWall;

        public static Image Keen5BlackPortalWall
        {
            get
            {
                if (_keen5BlackPortalWall == null)
                {
                    _keen5BlackPortalWall = Properties.Resources.keen5_black_portal_wall;
                }
                return _keen5BlackPortalWall;
            }
        }

        private static Image _keen5BlackWallToPlatformLeft;

        public static Image Keen5BlackWallToPlatformLeft
        {
            get
            {
                if (_keen5BlackWallToPlatformLeft == null)
                {
                    _keen5BlackWallToPlatformLeft = Properties.Resources.keen5_black_wall_to_platform_left;
                }
                return _keen5BlackWallToPlatformLeft;
            }
        }

        private static Image _keen5GreenWallToPlatformLeft;

        public static Image Keen5GreenWallToPlatformLeft
        {
            get
            {
                if (_keen5GreenWallToPlatformLeft == null)
                {
                    _keen5GreenWallToPlatformLeft = Properties.Resources.keen5_green_wall_to_platform_left;
                }
                return _keen5GreenWallToPlatformLeft;
            }
        }

        private static Image _keen5IronBeam;

        public static Image Keen5IronBeam
        {
            get
            {
                if (_keen5IronBeam == null)
                {
                    _keen5IronBeam = Properties.Resources.keen5_iron_beam;
                }
                return _keen5IronBeam;
            }
        }

        private static Image _keen5RedWallToPlatformLeft;

        public static Image Keen5RedWallToPlatformLeft
        {
            get
            {
                if (_keen5RedWallToPlatformLeft == null)
                {
                    _keen5RedWallToPlatformLeft = Properties.Resources.keen5_red_wall_to_platform_left;
                }
                return _keen5RedWallToPlatformLeft;
            }
        }

        private static Image _keen5WallBlackEdgeLeft;

        public static Image Keen5WallBlackEdgeLeft
        {
            get
            {
                if (_keen5WallBlackEdgeLeft == null)
                {
                    _keen5WallBlackEdgeLeft = Properties.Resources.keen5_wall_black_edge_left;
                }
                return _keen5WallBlackEdgeLeft;
            }
        }

        private static Image _keen5WallBlackEdgeRight;

        public static Image Keen5WallBlackEdgeRight
        {
            get
            {
                if (_keen5WallBlackEdgeRight == null)
                {
                    _keen5WallBlackEdgeRight = Properties.Resources.keen5_wall_black_edge_right;
                }
                return _keen5WallBlackEdgeRight;
            }
        }

        private static Image _keen5WallBlackMiddle;

        public static Image Keen5WallBlackMiddle
        {
            get
            {
                if (_keen5WallBlackMiddle == null)
                {
                    _keen5WallBlackMiddle = Properties.Resources.keen5_wall_black_middle;
                }
                return _keen5WallBlackMiddle;
            }
        }

        private static Image _keen5WallGreenEdgeLeft;

        public static Image Keen5WallGreenEdgeLeft
        {
            get
            {
                if (_keen5WallGreenEdgeLeft == null)
                {
                    _keen5WallGreenEdgeLeft = Properties.Resources.keen5_wall_green_edge_left;
                }
                return _keen5WallGreenEdgeLeft;
            }
        }

        private static Image _keen5WallGreenEdgeRight;

        public static Image Keen5WallGreenEdgeRight
        {
            get
            {
                if (_keen5WallGreenEdgeRight == null)
                {
                    _keen5WallGreenEdgeRight = Properties.Resources.keen5_wall_green_edge_right;
                }
                return _keen5WallGreenEdgeRight;
            }
        }

        private static Image _keen5WallGreenMiddle;

        public static Image Keen5WallGreenMiddle
        {
            get
            {
                if (_keen5WallGreenMiddle == null)
                {
                    _keen5WallGreenMiddle = Properties.Resources.keen5_wall_green_middle;
                }
                return _keen5WallGreenMiddle;
            }
        }

        private static Image _keen5WallRedEdgeLeft;

        public static Image Keen5WallRedEdgeLeft
        {
            get
            {
                if (_keen5WallRedEdgeLeft == null)
                {
                    _keen5WallRedEdgeLeft = Properties.Resources.keen5_wall_red_edge_left;
                }
                return _keen5WallRedEdgeLeft;
            }
        }

        private static Image _keen5WallRedEdgeRight;

        public static Image Keen5WallRedEdgeRight
        {
            get
            {
                if (_keen5WallRedEdgeRight == null)
                {
                    _keen5WallRedEdgeRight = Properties.Resources.keen5_wall_red_edge_right;
                }
                return _keen5WallRedEdgeRight;
            }
        }

        private static Image _keen5WallRedMiddle;

        public static Image Keen5WallRedMiddle
        {
            get
            {
                if (_keen5WallRedMiddle == null)
                {
                    _keen5WallRedMiddle = Properties.Resources.keen5_wall_red_middle;
                }
                return _keen5WallRedMiddle;
            }
        }

        #endregion

        #region keen6

        private static Image _keen6RootsBlock;

        public static Image Keen6RootsBlock
        {
            get
            {
                if (_keen6RootsBlock == null)
                {
                    _keen6RootsBlock = Properties.Resources.keen6_roots_block;
                }
                return _keen6RootsBlock;
            }
        }

        private static Image _keen6DomeWallEdgeLeft;

        public static Image Keen6DomeWallEdgeLeft
        {
            get
            {
                if (_keen6DomeWallEdgeLeft == null)
                {
                    _keen6DomeWallEdgeLeft = Properties.Resources.keen6_dome_wall_edge_left;
                }
                return _keen6DomeWallEdgeLeft;
            }
        }

        private static Image _keen6DomeWallEdgeRight;

        public static Image Keen6DomeWallEdgeRight
        {
            get
            {
                if (_keen6DomeWallEdgeRight == null)
                {
                    _keen6DomeWallEdgeRight = Properties.Resources.keen6_dome_wall_edge_right;
                }
                return _keen6DomeWallEdgeRight;
            }
        }

        private static Image[] _keen6DomeWallMiddleImages;

        public static Image[] Keen6DomeWallMiddleImages
        {
            get
            {
                if (_keen6DomeWallMiddleImages == null)
                {
                    _keen6DomeWallMiddleImages = new Image[]
                    {
                        Properties.Resources.keen6_dome_wall_middle1,
                        Properties.Resources.keen6_dome_wall_middle2
                    };
                }
                return _keen6DomeWallMiddleImages;
            }
        }

        private static Image _keen6DomeWallToPlatform;

        public static Image Keen6DomeWallToPlatform
        {
            get
            {
                if (_keen6DomeWallToPlatform == null)
                {
                    _keen6DomeWallToPlatform = Properties.Resources.keen6_dome_wall_to_platform;
                }
                return _keen6DomeWallToPlatform;
            }
        }

        private static Image _keen6ForestWallEdgeLeft;

        public static Image Keen6ForestWallEdgeLeft
        {
            get
            {
                if (_keen6ForestWallEdgeLeft == null)
                {
                    _keen6ForestWallEdgeLeft = Properties.Resources.keen6_forest_wall_edge_left;
                }
                return _keen6ForestWallEdgeLeft;
            }
        }

        private static Image _keen6ForestWallEdgeRight;

        public static Image Keen6ForestWallEdgeRight
        {
            get
            {
                if (_keen6ForestWallEdgeRight == null)
                {
                    _keen6ForestWallEdgeRight = Properties.Resources.keen6_forest_wall_edge_right;
                }
                return _keen6ForestWallEdgeRight;
            }
        }

        private static Image[] _keen6ForestWallMiddleImages;

        public static Image[] Keen6ForestWallMiddleImages
        {
            get
            {
                if (_keen6ForestWallMiddleImages == null)
                {
                    _keen6ForestWallMiddleImages = new Image[]
                    {
                        Properties.Resources.keen6_forest_wall_middle1,
                        Properties.Resources.keen6_forest_wall_middle2
                    };
                }
                return _keen6ForestWallMiddleImages;
            }
        }

        private static Image _keen6IndustrialWallEdgeLeft;

        public static Image Keen6IndustrialWallEdgeLeft
        {
            get
            {
                if (_keen6IndustrialWallEdgeLeft == null)
                {
                    _keen6IndustrialWallEdgeLeft = Properties.Resources.keen6_industrial_wall_edge_left;
                }
                return _keen6IndustrialWallEdgeLeft;
            }
        }

        private static Image _keen6IndustrialWallEdgeRight;

        public static Image Keen6IndustrialWallEdgeRight
        {
            get
            {
                if (_keen6IndustrialWallEdgeRight == null)
                {
                    _keen6IndustrialWallEdgeRight = Properties.Resources.keen6_industrial_wall_edge_right;
                }
                return _keen6IndustrialWallEdgeRight;
            }
        }

        private static Image _keen6IndustrialWallMiddle;

        public static Image Keen6IndustrialWallMiddle
        {
            get
            {
                if (_keen6IndustrialWallMiddle == null)
                {
                    _keen6IndustrialWallMiddle = Properties.Resources.keen6_industrial_wall_middle;
                }
                return _keen6IndustrialWallMiddle;
            }
        }

        private static Image _keen6IndustrialWallToPlatformTile;

        public static Image Keen6IndustrialWallToPlatformTile
        {
            get
            {
                if (_keen6IndustrialWallToPlatformTile == null)
                {
                    _keen6IndustrialWallToPlatformTile = Properties.Resources.keen6_industrial_wall_to_platform_tile;
                }
                return _keen6IndustrialWallToPlatformTile;
            }
        }

        #endregion

        #endregion

        #region interactive tiles

        #region keen5

        private static Image _keen5DestructibleGlassTileDestroyed;

        public static Image Keen5DestructibleGlassTileDestroyed
        {
            get
            {
                if (_keen5DestructibleGlassTileDestroyed == null)
                {
                    _keen5DestructibleGlassTileDestroyed = Properties.Resources.keen5_destructible_glass_tile_destroyed;
                }
                return _keen5DestructibleGlassTileDestroyed;
            }
        }

        private static Image _keen5OmegamaticFirstMachineCrossbar;

        public static Image Keen5OmegamaticFirstMachineCrossbar
        {
            get
            {
                if (_keen5OmegamaticFirstMachineCrossbar == null)
                {
                    _keen5OmegamaticFirstMachineCrossbar = Properties.Resources.keen5_omegamatic_first_machine_crossbar;
                }
                return _keen5OmegamaticFirstMachineCrossbar;
            }
        }

        private static Image _keen5OmegamaticFourthMachineCrossbar;

        public static Image Keen5OmegamaticFourthMachineCrossbar
        {
            get
            {
                if (_keen5OmegamaticFourthMachineCrossbar == null)
                {
                    _keen5OmegamaticFourthMachineCrossbar = Properties.Resources.keen5_omegamatic_fourth_machine_crossbar;
                }
                return _keen5OmegamaticFourthMachineCrossbar;
            }
        }

        private static Image _keen5OmegamaticSecondMachineCrossbar;

        public static Image Keen5OmegamaticSecondMachineCrossbar
        {
            get
            {
                if (_keen5OmegamaticSecondMachineCrossbar == null)
                {
                    _keen5OmegamaticSecondMachineCrossbar = Properties.Resources.keen5_omegamatic_second_machine_crossbar;
                }
                return _keen5OmegamaticSecondMachineCrossbar;
            }
        }

        private static Image _keen5OmegamaticThirdMachineCrossbar;

        public static Image Keen5OmegamaticThirdMachineCrossbar
        {
            get
            {
                if (_keen5OmegamaticThirdMachineCrossbar == null)
                {
                    _keen5OmegamaticThirdMachineCrossbar = Properties.Resources.keen5_omegamatic_third_machine_crossbar;
                }
                return _keen5OmegamaticThirdMachineCrossbar;
            }
        }

        #endregion

        #endregion

        #region gems

        private static Image[] _redGemImages;

        public static Image[] RedGemImages
        {
            get
            {
                if (_redGemImages == null)
                {
                    _redGemImages = new Image[]
                    {
                        Properties.Resources.gem_red1,
                        Properties.Resources.gem_red2
                    };
                }
                return _redGemImages;
            }
        }

        private static Image[] _blueGemImages;

        public static Image[] BlueGemImages
        {
            get
            {
                if (_blueGemImages == null)
                {
                    _blueGemImages = new Image[]
                    {
                        Properties.Resources.gem_blue1,
                        Properties.Resources.gem_blue2
                    };
                }
                return _blueGemImages;
            }
        }

        private static Image[] _greenGemImages;

        public static Image[] GreenGemImages
        {
            get
            {
                if (_greenGemImages == null)
                {
                    _greenGemImages = new Image[]
                    {
                        Properties.Resources.gem_green1,
                        Properties.Resources.gem_green2
                    };
                }
                return _greenGemImages;
            }
        }

        private static Image[] _yellowGemImages;

        public static Image[] YellowGemImages
        {
            get
            {
                if (_yellowGemImages == null)
                {
                    _yellowGemImages = new Image[]
                    {
                        Properties.Resources.gem_yellow1,
                        Properties.Resources.gem_yellow2
                    };
                }
                return _yellowGemImages;
            }
        }

        private static Image[] _gemAcquiredImages;

        public static Image[] GemAcquiredImages
        {
            get
            {
                if (_gemAcquiredImages == null)
                {
                    _gemAcquiredImages = new Image[]
                    {
                        Properties.Resources.gem_acquired
                    };
                }
                return _gemAcquiredImages;
            }
        }

        #endregion

        #region Items

        #region Points

        #region Keen4

        private static Image[] _keen4ShikadiSodaImages;

        public static Image[] Keen4ShikadiSodaImages
        {
            get
            {
                if (_keen4ShikadiSodaImages == null)
                {
                    _keen4ShikadiSodaImages = new Image[]
                    {
                        Properties.Resources.keen4_shikadi_soda1,
                        Properties.Resources.keen4_shikadi_soda2
                    };
                }
                return _keen4ShikadiSodaImages;
            }
        }


        private static Image[] _keen43ToothGum;

        public static Image[] Keen43ToothGum
        {
            get
            {
                if (_keen43ToothGum == null)
                {
                    _keen43ToothGum = new Image[]
                    {
                        Properties.Resources.keen4_three_tooth_gum1,
                        Properties.Resources.keen4_three_tooth_gum2
                    };
                }
                return _keen43ToothGum;
            }
        }

        private static Image[] _keen4ShikkersCandyBar;

        public static Image[] Keen4ShikkersCandyBar
        {
            get
            {
                if (_keen4ShikkersCandyBar == null)
                {
                    _keen4ShikkersCandyBar = new Image[]
                    {
                        Properties.Resources.keen4_candy_bar1,
                        Properties.Resources.keen4_candy_bar2
                    };
                }
                return _keen4ShikkersCandyBar;
            }
        }

        private static Image[] _keen4JawBreaker;

        public static Image[] Keen4JawBreaker
        {
            get
            {
                if (_keen4JawBreaker == null)
                {
                    _keen4JawBreaker = new Image[]
                    {
                        Properties.Resources.keen4_jawbreaker1,
                        Properties.Resources.keen4_jawbreaker2
                    };
                }
                return _keen4JawBreaker;
            }
        }


        private static Image[] _keen4Doughnut;
        public static Image[] Keen4Doughnut
        {
            get
            {
                if (_keen4Doughnut == null)
                {
                    _keen4Doughnut = new Image[]
                    {
                        Properties.Resources.keen4_doughnut1,
                        Properties.Resources.keen4_doughnut1
                    };
                }
                return _keen4Doughnut;
            }
        }


        private static Image[] _keen4IceCreamCone;
        public static Image[] Keen4IceCreamCone
        {
            get
            {
                if (_keen4IceCreamCone == null)
                {
                    _keen4IceCreamCone = new Image[]
                    {
                        Properties.Resources.keen4_icecream_cone1,
                        Properties.Resources.keen4_icecream_cone2
                    };
                }
                return _keen4IceCreamCone;
            }
        }

        #endregion

        #region Keen5
        private static Image[] _keen5ShikadiGum;
        public static Image[] Keen5ShikadiGum
        {
            get
            {
                if (_keen5ShikadiGum == null)
                {
                    _keen5ShikadiGum = new Image[]
                    {
                        Properties.Resources.keen5_shikadi_gum1,
                        Properties.Resources.keen5_shikadi_gum2
                    };
                }
                return _keen5ShikadiGum;
            }
        }

        private static Image[] _keen5Marshmallow;
        public static Image[] Keen5Marshmallow
        {
            get
            {
                if (_keen5Marshmallow == null)
                {
                    _keen5Marshmallow = new Image[]
                    {
                                   Properties.Resources.keen5_marshmallow1,
                        Properties.Resources.keen5_marshmallow2
                    };
                }
                return _keen5Marshmallow;
            }
        }

        private static Image[] _keen5ChocolateMilk;
        public static Image[] Keen5ChocolateMilk
        {
            get
            {
                if (_keen5ChocolateMilk == null)
                {
                    _keen5ChocolateMilk = new Image[]
                    {
                        Properties.Resources.keen5_chocolate_milk1,
                        Properties.Resources.keen5_chocolate_milk2
                    };
                }
                return _keen5ChocolateMilk;
            }
        }

        private static Image[] _keen5TartStix;
        public static Image[] Keen5TartStix
        {
            get
            {
                if (_keen5TartStix == null)
                {
                    _keen5TartStix = new Image[]
                    {
                         Properties.Resources.keen5_tart_stix1,
                        Properties.Resources.keen5_tart_stix1
                    };
                }
                return _keen5TartStix;
            }
        }


        private static Image[] _keen5SugarStoopiesCereal;
        public static Image[] Keen5SugarStoopiesCereal
        {
            get
            {
                if (_keen5SugarStoopiesCereal == null)
                {
                    _keen5SugarStoopiesCereal = new Image[]
                    {
                        Properties.Resources.keen5_sugar_stoopies_cereal1,
                        Properties.Resources.keen5_sugar_stoopies_cereal2
                    };
                }
                return _keen5SugarStoopiesCereal;
            }
        }

        private static Image[] _keen5BagOSugar;
        public static Image[] Keen5BagOSugar
        {
            get
            {
                if (_keen5BagOSugar == null)
                {
                    _keen5BagOSugar = new Image[]
                    {
                        Properties.Resources.keen5_bag_o_sugar1,
                        Properties.Resources.keen5_bag_o_sugar2
                    };
                }
                return _keen5BagOSugar;
            }
        }

        #endregion

        #region Keen6
        private static Image[] _keen6BloogSoda;
        public static Image[] Keen6BloogSoda
        {
            get
            {
                if (_keen6BloogSoda == null)
                {
                    _keen6BloogSoda = new Image[]
                    {
                        Properties.Resources.keen6_bloog_soda1,
                        Properties.Resources.keen6_bloog_soda2
                    };
                }
                return _keen6BloogSoda;
            }
        }

        private static Image[] _keen6IceCreamBar;
        public static Image[] Keen6IceCreamBar
        {
            get
            {
                if (_keen6IceCreamBar == null)
                {
                    _keen6IceCreamBar = new Image[]
                    {
                        Properties.Resources.keen6_ice_cream_bar1,
                        Properties.Resources.keen6_ice_cream_bar2
                    };
                }
                return _keen6IceCreamBar;
            }
        }

        private static Image[] _keen6Pudding;
        public static Image[] Keen6Pudding
        {
            get
            {
                if (_keen6Pudding == null)
                {
                    _keen6Pudding = new Image[]
                    {
                        Properties.Resources.keen6_pudding1,
                        Properties.Resources.keen6_pudding2
                    };
                }
                return _keen6Pudding;
            }
        }

        private static Image[] _keen6RootBeerFloat;
        public static Image[] Keen6RootBeerFloat
        {
            get
            {
                if (_keen6RootBeerFloat == null)
                {
                    _keen6RootBeerFloat = new Image[]
                    {
                        Properties.Resources.keen6_root_beer_float1,
                        Properties.Resources.keen6_root_beer_float2
                    };
                }
                return _keen6RootBeerFloat;
            }
        }

        private static Image[] _keen6BananaSplit;
        public static Image[] Keen6BananaSplit
        {
            get
            {
                if (_keen6BananaSplit == null)
                {
                    _keen6BananaSplit = new Image[]
                    {
                        Properties.Resources.keen6_banana_split1,
                        Properties.Resources.keen6_banana_split2
                    };
                }
                return _keen6BananaSplit;
            }
        }

        private static Image[] _keen6PizzaSlice;
        public static Image[] Keen6PizzaSlice
        {
            get
            {
                if (_keen6PizzaSlice == null)
                {
                    _keen6PizzaSlice = new Image[]
                    {
                        Properties.Resources.keen6_pizza_slice1,
                        Properties.Resources.keen6_pizza_slice2
                    };
                }
                return _keen6PizzaSlice;
            }
        }
        #endregion

        #region Point Number Labels

        private static Image[] _keenPoints100;

        public static Image[] KeenPoints100
        {
            get
            {
                if (_keenPoints100 == null)
                {
                    _keenPoints100 = new Image[]
                    {
                        Properties.Resources.keen_points_100
                    };
                }
                return _keenPoints100;
            }
        }

        private static Image[] _keenPoints200;

        public static Image[] KeenPoints200
        {
            get
            {
                if (_keenPoints200 == null)
                {
                    _keenPoints200 = new Image[]
                    {
                        Properties.Resources.keen_points_200
                    };
                }
                return _keenPoints200;
            }
        }

        private static Image[] _keenPoints500;

        public static Image[] KeenPoints500
        {
            get
            {
                if (_keenPoints500 == null)
                {
                    _keenPoints500 = new Image[]
                    {
                        Properties.Resources.keen_points_500
                    };
                }
                return _keenPoints500;
            }
        }

        private static Image[] _keenPoints1000;

        public static Image[] KeenPoints1000
        {
            get
            {
                if (_keenPoints1000 == null)
                {
                    _keenPoints1000 = new Image[]
                    {
                        Properties.Resources.keen_points_1000
                    };
                }
                return _keenPoints1000;
            }
        }

        private static Image[] _keenPoints2000;

        public static Image[] KeenPoints2000
        {
            get
            {
                if (_keenPoints2000 == null)
                {
                    _keenPoints2000 = new Image[]
                    {
                        Properties.Resources.keen_points_2000
                    };
                }
                return _keenPoints2000;
            }
        }

        private static Image[] _keenPoints5000;

        public static Image[] KeenPoints5000
        {
            get
            {
                if (_keenPoints5000 == null)
                {
                    _keenPoints5000 = new Image[]
                    {
                        Properties.Resources.keen_points_5000
                    };
                }
                return _keenPoints5000;
            }
        }

        #endregion

        #endregion

        #region life drops

        #region keen 4 rain drops

        private static Image[] _keen4RainDropImages;

        public static Image[] Keen4RainDropImages
        {
            get
            {
                if (_keen4RainDropImages == null)
                {
                    _keen4RainDropImages = new Image[]
                    {
                        Properties.Resources.keen4_drop1,
                        Properties.Resources.keen4_drop2,
                        Properties.Resources.keen4_drop3
                    };
                }
                return _keen4RainDropImages;
            }
        }


        private static Image[] _keen4RainDropAcquiredImages;

        public static Image[] Keen4RainDropAcquiredImages
        {
            get
            {
                if (_keen4RainDropAcquiredImages == null)
                {
                    _keen4RainDropAcquiredImages = new Image[]
                    {
                        Properties.Resources.keen4_drop_acquired1,
                        Properties.Resources.keen4_drop_acquired2,
                        Properties.Resources.keen4_drop_acquired3
                    };
                }
                return _keen4RainDropAcquiredImages;
            }
        }

        #endregion

        #region keen 5 vitalin
        private static Image[] _keen5VitalinImages;

        public static Image[] Keen5VitalinImages
        {
            get
            {
                if (_keen5VitalinImages == null)
                {
                    _keen5VitalinImages = new Image[]
                    {
                        Properties.Resources.keen5_vitalin1,
                        Properties.Resources.keen5_vitalin2,
                        Properties.Resources.keen5_vitalin3,
                        Properties.Resources.keen5_vitalin4
                    };
                }

                return _keen5VitalinImages;
            }
        }

        private static Image[] _keen5VitalinAcquiredImages;

        public static Image[] Keen5VitalinAcquiredImages
        {
            get
            {
                if (_keen5VitalinAcquiredImages == null)
                {
                    _keen5VitalinAcquiredImages = new Image[]
                    {
                        Properties.Resources.keen5_vitalin_acquired1,
                        Properties.Resources.keen5_vitalin_acquired2,
                        Properties.Resources.keen5_vitalin_acquired3,
                        Properties.Resources.keen5_vitalin_acquired4
                    };
                }

                return _keen5VitalinAcquiredImages;
            }
        }
        #endregion

        #region keen 6 viva

        private static Image[] _vivaFlying;

        public static Image[] VivaFlying
        {
            get
            {
                if (_vivaFlying == null)
                {
                    _vivaFlying = new Image[]
                    {
                        Properties.Resources.keen6_viva_flying1,
                        Properties.Resources.keen6_viva_flying2,
                        Properties.Resources.keen6_viva_flying3
                    };
                }
                return _vivaFlying;
            }
        }

        private static Image[] _vivaPerched;

        public static Image[] VivaPerched
        {
            get
            {
                if (_vivaPerched == null)
                {
                    _vivaPerched = new Image[]
                    {
                        Properties.Resources.keen6_viva_perched1,
                        Properties.Resources.keen6_viva_perched2,
                        Properties.Resources.keen6_viva_perched3,
                        Properties.Resources.keen6_viva_perched4
                    };
                }
                return _vivaPerched;
            }
        }

        private static Image[] _vivaAcquired;

        public static Image[] VivaAcquired
        {
            get
            {
                if (_vivaAcquired == null)
                {
                    _vivaAcquired = new Image[]
                    {
                        Properties.Resources.keen6_viva_acquired1,
                        Properties.Resources.keen6_viva_acquired2,
                        Properties.Resources.keen6_viva_acquired3,
                        Properties.Resources.keen6_viva_acquired4
                    };
                }
                return _vivaAcquired;
            }
        }

        #endregion

        #endregion

        #region Weapon Ammo

        #region BFG Ammo

        private static Image[] _bfgAmmoImages;

        public static Image[] BFGAmmoImages
        {
            get
            {
                if (_bfgAmmoImages == null)
                {
                    _bfgAmmoImages = new Image[]
                    {
                        Properties.Resources.BFG1,
                        Properties.Resources.BFG2
                    };
                }
                return _bfgAmmoImages;
            }
        }

        private static Image[] _bfgAmmoAcquiredImages;

        public static Image[] BFGAmmoAcquiredImages
        {
            get
            {
                if (_bfgAmmoAcquiredImages == null)
                {
                    _bfgAmmoAcquiredImages = new Image[]
                    {
                        Properties.Resources.BFG_acquired
                    };
                }
                return _bfgAmmoAcquiredImages;
            }
        }

        #endregion

        #region Boobus Bomb Launcher Ammo

        private static Image[] _boobusBombLauncherAmmoAcquiredImages;

        public static Image[] BoobusBombLauncherAmmoAcquiredImages
        {
            get
            {
                if (_boobusBombLauncherAmmoAcquiredImages == null)
                {
                    _boobusBombLauncherAmmoAcquiredImages = new Image[]
                    {
                        Properties.Resources.keen_dreams_boobus_bomb_acquired
                    };
                }
                return _boobusBombLauncherAmmoAcquiredImages;
            }
        }

        #endregion

        #region Neural Stunner Ammo

        private static Image[] _neuralStunnerAmmoImages;

        public static Image[] NeuralStunnerAmmoImages
        {
            get
            {
                if (_neuralStunnerAmmoImages == null)
                {
                    _neuralStunnerAmmoImages = new Image[]
                    {
                        Properties.Resources.neural_stunner1,
                        Properties.Resources.neural_stunner2
                    };
                }
                return _neuralStunnerAmmoImages;
            }
        }

        private static Image[] _neuralStunnerAmmoAcquiredImages;

        public static Image[] NeuralStunnerAmmoAcquiredImages
        {
            get
            {
                if (_neuralStunnerAmmoAcquiredImages == null)
                {
                    _neuralStunnerAmmoAcquiredImages = new Image[]
                    {
                        Properties.Resources.neural_stunner_acquired
                    };
                }
                return _neuralStunnerAmmoAcquiredImages;
            }
        }

        #endregion

        #region Railgun Neural Stunner Ammo

        private static Image[] _railgunNeuralStunnerAmmoImages;

        public static Image[] RailgunNeuralStunnerAmmoImages
        {
            get
            {
                if (_railgunNeuralStunnerAmmoImages == null)
                {
                    _railgunNeuralStunnerAmmoImages = new Image[]
                    {
                        Properties.Resources.neural_stunner_railgun1,
                        Properties.Resources.neural_stunner_railgun2
                    };
                }
                return _railgunNeuralStunnerAmmoImages;
            }
        }

        private static Image[] _railgunNeuralStunnerAmmoAcquiredImages;

        public static Image[] RailgunNeuralStunnerAmmoAcquiredImages
        {
            get
            {
                if (_railgunNeuralStunnerAmmoAcquiredImages == null)
                {
                    _railgunNeuralStunnerAmmoAcquiredImages = new Image[]
                    {
                        Properties.Resources.neural_stunner_railgun_acquired
                    };
                }
                return _railgunNeuralStunnerAmmoAcquiredImages;
            }
        }

        #endregion

        #region RPG Neural Stunner Ammo

        private static Image[] _rpgNeuralStunnerAmmoImages;

        public static Image[] RPGNeuralStunnerAmmoImages
        {
            get
            {
                if (_rpgNeuralStunnerAmmoImages == null)
                {
                    _rpgNeuralStunnerAmmoImages = new Image[]
                    {
                        Properties.Resources.neural_stunner_rocket_launcher1,
                        Properties.Resources.neural_stunner_rocket_launcher2
                    };
                }
                return _rpgNeuralStunnerAmmoImages;
            }
        }

        private static Image[] _rpgNeuralStunnerAmmoAcquiredImages;

        public static Image[] RPGNeuralStunnerAmmoAcquiredImages
        {
            get
            {
                if (_rpgNeuralStunnerAmmoAcquiredImages == null)
                {
                    _rpgNeuralStunnerAmmoAcquiredImages = new Image[]
                    {
                        Properties.Resources.neural_stunner_rocket_launcher_acquired
                    };
                }
                return _rpgNeuralStunnerAmmoAcquiredImages;
            }
        }

        #endregion

        #region Shotgun Neural Stunner Ammo

        private static Image[] _shotgunNeuralStunnerAmmoImages;

        public static Image[] ShotgunNeuralStunnerAmmoImages
        {
            get
            {
                if (_shotgunNeuralStunnerAmmoImages == null)
                {
                    _shotgunNeuralStunnerAmmoImages = new Image[]
                    {
                        Properties.Resources.neural_stunner_shotgun,
                        Properties.Resources.neural_stunner_shotgun2
                    };
                }
                return _shotgunNeuralStunnerAmmoImages;
            }
        }

        private static Image[] _shotgunNeuralStunnerAmmoAcquiredImages;

        public static Image[] ShotgunNeuralStunnerAmmoAcquiredImages
        {
            get
            {
                if (_shotgunNeuralStunnerAmmoAcquiredImages == null)
                {
                    _shotgunNeuralStunnerAmmoAcquiredImages = new Image[]
                    {
                        Properties.Resources.neural_stunner_shotgun_acquired
                    };
                }
                return _shotgunNeuralStunnerAmmoAcquiredImages;
            }
        }

        #endregion

        #region SMG Neural Stunner Ammo

        private static Image[] _smgNeuralStunnerAmmoImages;

        public static Image[] SMGNeuralStunnerAmmoImages
        {
            get
            {
                if (_smgNeuralStunnerAmmoImages == null)
                {
                    _smgNeuralStunnerAmmoImages = new Image[]
                    {
                        Properties.Resources.neural_stunner_smg_1,
                        Properties.Resources.neural_stunner_smg_2
                    };
                }
                return _smgNeuralStunnerAmmoImages;
            }
        }

        private static Image[] _smgNeuralStunnerAmmoAcquiredImages;

        public static Image[] SMGNeuralStunnerAmmoAcquiredImages
        {
            get
            {
                if (_smgNeuralStunnerAmmoAcquiredImages == null)
                {
                    _smgNeuralStunnerAmmoAcquiredImages = new Image[]
                    {
                        Properties.Resources.neural_stunner_smg_acquired
                    };
                }
                return _smgNeuralStunnerAmmoAcquiredImages;
            }
        }

        #endregion

        #region Snake Gun Ammo

        private static Image[] _snakeGunAmmoImages;

        public static Image[] SnakeGunAmmoImages
        {
            get
            {
                if (_snakeGunAmmoImages == null)
                {
                    _snakeGunAmmoImages = new Image[]
                    {
                        Properties.Resources.snake_gun1,
                        Properties.Resources.snake_gun2
                    };
                }
                return _snakeGunAmmoImages;
            }
        }

        private static Image[] _snakeGunAmmoAcquiredImages;

        public static Image[] SnakeGunAmmoAcquiredImages
        {
            get
            {
                if (_snakeGunAmmoAcquiredImages == null)
                {
                    _snakeGunAmmoAcquiredImages = new Image[]
                    {
                        Properties.Resources.snake_gun_acquired
                    };
                }
                return _snakeGunAmmoAcquiredImages;
            }
        }

        #endregion

        #endregion

        #region Special Items

        #region Keen 4 Swimsuit

        private static Image _keen4SwimsuitIdle;

        public static Image Keen4SwimsuitIdle
        {
            get
            {
                if (_keen4SwimsuitIdle == null)
                {
                    _keen4SwimsuitIdle = Properties.Resources.keen4_swimsuit;
                }
                return _keen4SwimsuitIdle;
            }
        }

        #endregion

        #region Keen 6 Grappling Hook

        private static Image _keen6GrapplingHookIdle;

        public static Image Keen6GrapplingHookIdle
        {
            get
            {
                if (_keen6GrapplingHookIdle == null)
                {
                    _keen6GrapplingHookIdle = Properties.Resources.keen6_grappling_hook;
                }
                return _keen6GrapplingHookIdle;
            }
        }

        #endregion

        #region Keen 6 Rocket Card

        private static Image _keen6RocketCardIdle;

        public static Image Keen6RocketCardIdle
        {
            get
            {
                if (_keen6RocketCardIdle == null)
                {
                    _keen6RocketCardIdle = Properties.Resources.keen6_rocket_card;
                }
                return _keen6RocketCardIdle;
            }
        }

        #endregion

        #region Keen 6 Sandwich

        private static Image _keen6SandwichIdle;

        public static Image Keen6SandwichIdle
        {
            get
            {
                if (_keen6SandwichIdle == null)
                {
                    _keen6SandwichIdle = Properties.Resources.keen6_sandwich;
                }
                return _keen6SandwichIdle;
            }
        }

        #endregion

        #region Shield

        private static Image[] _shieldImages;

        public static Image[] ShieldImages
        {
            get
            {
                if (_shieldImages == null)
                {
                    _shieldImages = new Image[]
                    {
                        Properties.Resources.Shield
                    };
                }
                return _shieldImages;
            }
        }

        #endregion

        #endregion

        #region extra lives
        private static Image[] _keen4LifeWaterFlaskImages;

        public static Image[] Keen4LifeWaterFlaskImages
        {
            get
            {
                if (_keen4LifeWaterFlaskImages == null)
                {
                    _keen4LifeWaterFlaskImages = new Image[]
                    {
                        Properties.Resources.keen4_lifewater_flask1,
                        Properties.Resources.keen4_lifewater_flask2
                    };
                }
                return _keen4LifeWaterFlaskImages;
            }
        }


        private static Image[] _keen5KegOVitalin;

        public static Image[] Keen5KegOVitalin
        {
            get
            {
                if (_keen5KegOVitalin == null)
                {
                    _keen5KegOVitalin = new Image[]
                    {
                        Properties.Resources.keen5_keg_o_vitalin1,
                        Properties.Resources.keen5_keg_o_vitalin2
                    };
                }
                return _keen5KegOVitalin;
            }
        }

        private static Image[] _keen6VivaQueenImages;

        public static Image[] Keen6VivaQueenImages
        {
            get
            {
                if (_keen6VivaQueenImages == null)
                {
                    _keen6VivaQueenImages = new Image[]
                    {
                        Properties.Resources.keen6_viva_queen2,
                        Properties.Resources.keen6_viva_queen1
                    };
                }
                return _keen6VivaQueenImages;
            }
        }
        #endregion

        #region Keen 5 KeyCard
        private static Image[] _keen5KeyCardImages;
        public static Image[] Keen5KeyCardImages
        {
            get
            {
                if (_keen5KeyCardImages == null)
                {
                    _keen5KeyCardImages = new Image[]
                    {
                        Properties.Resources.keen5_key_card1,
                        Properties.Resources.keen5_key_card2
                    };
                }
                return _keen5KeyCardImages;
            }
        }

        private static Image[] _keen5KeyCardAcquiredImages;
        public static Image[] Keen5KeyCardAcquiredImages
        {
            get
            {
                if (_keen5KeyCardAcquiredImages == null)
                {
                    _keen5KeyCardAcquiredImages = new Image[]
                    {
                        Properties.Resources.keen5_key_card_acquired
                    };
                }
                return _keen5KeyCardAcquiredImages;
            }
        }

        #endregion

        #region CTF Game Mode

        public static readonly Image FlagAcquired = Properties.Resources.Flag_Acquired;

        private static Image[] _ctfColors;

        public static Image[] CTFColors
        {
            get
            {
                if (_ctfColors == null)
                {
                    _ctfColors = new Image[]
                    {
                        Properties.Resources.Red_Flag,
                        Properties.Resources.Blue_Flag,
                        Properties.Resources.Green_Flag,
                        Properties.Resources.Yellow_Flag
                    };
                }
                return _ctfColors;
            }
        }

        private static Image[] _ctfDestinations;

        public static Image[] CTFDestinations
        {
            get
            {
                if (_ctfDestinations == null)
                {
                    _ctfDestinations = new Image[]
                    {
                        Properties.Resources.red_flag_destination,
                        Properties.Resources.blue_flag_destination,
                        Properties.Resources.green_flag_destination,
                        Properties.Resources.yellow_flag_destination
                    };
                }
                return _ctfDestinations;
            }
        }

        #endregion

        #region Keen 5 Exit Door

        private static Image[] _keen5ExitDoorOpenImages;

        public static Image[] Keen5ExitDoorOpenImages
        {
            get
            {
                if (_keen5ExitDoorOpenImages == null)
                {
                    _keen5ExitDoorOpenImages = new Image[]
                    {
                        Properties.Resources.keen5_exit_door_open1,
                        Properties.Resources.keen5_exit_door_open2,
                        Properties.Resources.keen5_exit_door_open3
                    };
                }
                return _keen5ExitDoorOpenImages;
            }
        }

        #endregion

        #endregion

        #region Hazards
        #region Keen 4 Poison Pool

        private static Image[] _keen4PoisonPoolLeftImages;

        public static Image[] Keen4PoisonPoolLeftImages
        {
            get
            {
                if (_keen4PoisonPoolLeftImages == null)
                {
                    _keen4PoisonPoolLeftImages = new Image[]
                    {
                        Properties.Resources.keen4_poison_pool1_edge_left,
                        Properties.Resources.keen4_poison_pool2_edge_left
                    };
                }
                return _keen4PoisonPoolLeftImages;
            }
        }

        private static Image[] _keen4PoisonPoolRightImages;

        public static Image[] Keen4PoisonPoolRightImages
        {
            get
            {
                if (_keen4PoisonPoolRightImages == null)
                {
                    _keen4PoisonPoolRightImages = new Image[]
                    {
                        Properties.Resources.keen4_poison_pool1_edge_right,
                        Properties.Resources.keen4_poison_pool2_edge_right
                    };
                }
                return _keen4PoisonPoolRightImages;
            }
        }

        private static Image[] _keen4PoisonPoolMiddleImages;

        public static Image[] Keen4PoisonPoolMiddleImages
        {
            get
            {
                if (_keen4PoisonPoolMiddleImages == null)
                {
                    _keen4PoisonPoolMiddleImages = new Image[]
                    {
                        Properties.Resources.keen4_poison_pool1_middle,
                        Properties.Resources.keen4_poison_pool2_middle
                    };
                }
                return _keen4PoisonPoolMiddleImages;
            }
        }
        #endregion

        #region Keen 4 TarPit
        private static Image[] _keen4TarPitImages;

        public static Image[] Keen4TarPitImages
        {
            get
            {
                if (_keen4TarPitImages == null)
                {
                    _keen4TarPitImages = new Image[]
                    {
                         Properties.Resources.keen4_tar1,
                         Properties.Resources.keen4_tar2,
                         Properties.Resources.keen4_tar3,
                         Properties.Resources.keen4_tar4
                    };
                }
                return _keen4TarPitImages;
            }
        }
        #endregion

        #region Keen 4 Rocket-Propelled Platform
        private static Image[] _rocketPropelledPlatformImages;

        public static Image[] RocketPropelledPlatformImages
        {
            get
            {
                if (_rocketPropelledPlatformImages == null)
                {
                    _rocketPropelledPlatformImages = new Image[]{
                        Properties.Resources.keen4_rocket_propelled_platform1,
                        Properties.Resources.keen4_rocket_propelled_platform2,
                        Properties.Resources.keen4_rocket_propelled_platform3,
                        Properties.Resources.keen4_rocket_propelled_platform4
                    };
                }
                return _rocketPropelledPlatformImages;
            }
        }
        #endregion

        #region Keen 4 Water Hazard
        private static Image[] _keen4WaterHazardSprites;

        public static Image[] Keen4WaterHazardSprites
        {
            get
            {
                if (_keen4WaterHazardSprites == null)
                {
                    _keen4WaterHazardSprites = new Image[]
                    {
                        Properties.Resources.keen4_water1,
                        Properties.Resources.keen4_water2,
                        Properties.Resources.keen4_water3,
                        Properties.Resources.keen4_water4,
                        Properties.Resources.keen4_water5,
                    };
                }

                return _keen4WaterHazardSprites;
            }
        }
        #endregion

        #region Keen 5 Spinning Fire
        private static Image[] _keen5SpinningFireImages;
        public static Image[] Keen5SpinningFireImages
        {
            get
            {
                if (_keen5SpinningFireImages == null)
                {
                    _keen5SpinningFireImages = new Image[]
                    {
                        Properties.Resources.keen5_spinning_fire_hazard1,
                        Properties.Resources.keen5_spinning_fire_hazard2,
                        Properties.Resources.keen5_spinning_fire_hazard3,
                        Properties.Resources.keen5_spinning_fire_hazard4,
                        Properties.Resources.keen5_spinning_fire_hazard5,
                        Properties.Resources.keen5_spinning_fire_hazard6,
                        Properties.Resources.keen5_spinning_fire_hazard7
                    };
                }
                return _keen5SpinningFireImages;
            }
        }
        #endregion


        #region Keen5 Spinning Burn Platform

        private static Image[] _spinningBurnPlatformImages;

        public static Image[] SpinningBurnPlatformImages
        {
            get
            {
                if (_spinningBurnPlatformImages == null)
                {
                    _spinningBurnPlatformImages = new Image[]
                    {
                        Properties.Resources.keen5_spinning_burn_platform1,
                        Properties.Resources.keen5_spinning_burn_platform2,
                        Properties.Resources.keen5_spinning_burn_platform3,
                        Properties.Resources.keen5_spinning_burn_platform4,
                        Properties.Resources.keen5_spinning_burn_platform5,
                        Properties.Resources.keen5_spinning_burn_platform6,
                        Properties.Resources.keen5_spinning_burn_platform7,
                        Properties.Resources.keen5_spinning_burn_platform8
                    };
                }
                return _spinningBurnPlatformImages;
            }
        }

        #endregion

        #region keen 5 generator glass
        private static Image[] _keen5GlassGeneratorSprites;

        public static Image[] Keen5GlassGeneratorSprites
        {
            get
            {
                if (_keen5GlassGeneratorSprites == null)
                {
                    _keen5GlassGeneratorSprites = new Image[]
                    {
                        Properties.Resources.keen5_destructible_glass_tile1,
                        Properties.Resources.keen5_destructible_glass_tile2
                    };
                }

                return _keen5GlassGeneratorSprites;
            }
        }
        #endregion

        #region Keen 6 Burn Hazard

        private static Image[] _keen6BurnHazardImages;

        public static Image[] Keen6BurnHazardImages
        {
            get
            {
                if (_keen6BurnHazardImages == null)
                {
                    _keen6BurnHazardImages = new Image[]
                    {
                        Properties.Resources.keen6_burn_hazard1,
                        Properties.Resources.keen6_burn_hazard2,
                        Properties.Resources.keen6_burn_hazard3,
                        Properties.Resources.keen6_burn_hazard4
                    };
                }
                return _keen6BurnHazardImages;
            }
        }

        #endregion

        #region Keen 6 Drill
        private static Image[] _keen6DrillSprites;

        public static Image[] Keen6DrillSprites
        {
            get
            {
                if (_keen6DrillSprites == null)
                {
                    _keen6DrillSprites = new Image[]
                    {
                         Properties.Resources.keen6_drill1,
                         Properties.Resources.keen6_drill2,
                         Properties.Resources.keen6_drill3,
                         Properties.Resources.keen6_drill4
                    };
                }
                return _keen6DrillSprites;
            }
        }
        #endregion

        #region Keen 6 Conveyer Belt

        private static Image[] _keen6ConveyerBeltLeftSprites;

        public static Image[] Keen6ConveyerBeltLeftSprites
        {
            get
            {
                if (_keen6ConveyerBeltLeftSprites == null)
                {
                    _keen6ConveyerBeltLeftSprites = new Image[]
                    {
                        Properties.Resources.keen6_conveyer_belt_left1,
                        Properties.Resources.keen6_conveyer_belt_left2,
                        Properties.Resources.keen6_conveyer_belt_left3,
                        Properties.Resources.keen6_conveyer_belt_left4,
                    };
                }
                return _keen6ConveyerBeltLeftSprites;
            }
        }

        private static Image[] _keen6ConveyerBeltRightSprites;

        public static Image[] Keen6ConveyerBeltRightSprites
        {
            get
            {
                if (_keen6ConveyerBeltRightSprites == null)
                {
                    _keen6ConveyerBeltRightSprites = new Image[]
                    {
                        Properties.Resources.keen6_conveyer_belt_right1,
                        Properties.Resources.keen6_conveyer_belt_right2,
                        Properties.Resources.keen6_conveyer_belt_right3,
                        Properties.Resources.keen6_conveyer_belt_right4,
                    };
                }
                return _keen6ConveyerBeltRightSprites;
            }
        }

        private static Image[] _keen6ConveyerBeltMiddleSprites;

        public static Image[] Keen6ConveyerBeltMiddleSprites
        {
            get
            {
                if (_keen6ConveyerBeltMiddleSprites == null)
                {
                    _keen6ConveyerBeltMiddleSprites = new Image[]
                    {
                        Properties.Resources.keen6_conveyer_belt_middle1,
                        Properties.Resources.keen6_conveyer_belt_middle2,
                        Properties.Resources.keen6_conveyer_belt_middle3,
                        Properties.Resources.keen6_conveyer_belt_middle4,
                    };
                }
                return _keen6ConveyerBeltMiddleSprites;
            }
        }

        #endregion

        #region Keen 6 Flame Thrower
        private static Image[] _flameThrowerBurnImages;

        public static Image[] Keen6FlameThrowerBurnImages
        {
            get
            {
                if (_flameThrowerBurnImages == null)
                {
                    _flameThrowerBurnImages = new Image[]
                    {
                        Properties.Resources.keen6_flame_thrower_off,
                        Properties.Resources.keen6_flame_thrower_on1,
                        Properties.Resources.keen6_flame_thrower_on2,
                        Properties.Resources.keen6_flame_thrower_on3,
                        Properties.Resources.keen6_flame_thrower_on2,
                        Properties.Resources.keen6_flame_thrower_on1
                    };
                }
                return _flameThrowerBurnImages;
            }
        }
        #endregion

        #region Keen 6 LaserField
        private static Image[] _keen6LaserFieldImages;

        public static Image[] Keen6LaserFieldImages
        {
            get
            {
                if (_keen6LaserFieldImages == null)
                {
                    _keen6LaserFieldImages = new Image[]{
                        Properties.Resources.keen6_laser_field_laser1,
                        Properties.Resources.keen6_laser_field_laser2,
                        Properties.Resources.keen6_laser_field_laser3
                    };
                }
                return _keen6LaserFieldImages;
            }
        }
        #endregion

        #region Keen 6 Slime Hazard
        private static Image[] _keen6SlimeHazardLeftImages;

        public static Image[] Keen6SlimeHazardLeftImages
        {
            get
            {
                if (_keen6SlimeHazardLeftImages == null)
                {
                    _keen6SlimeHazardLeftImages = new Image[]
                    {
                        Properties.Resources.keen6_slime_hazard_left1,
                        Properties.Resources.keen6_slime_hazard_left2,
                        Properties.Resources.keen6_slime_hazard_left3
                    };
                }
                return _keen6SlimeHazardLeftImages;
            }
        }

        private static Image[] _keen6SlimeHazardRightImages;

        public static Image[] Keen6SlimeHazardRightImages
        {
            get
            {
                if (_keen6SlimeHazardRightImages == null)
                {
                    _keen6SlimeHazardRightImages = new Image[]
                    {
                        Properties.Resources.keen6_slime_hazard_right1,
                        Properties.Resources.keen6_slime_hazard_right2,
                        Properties.Resources.keen6_slime_hazard_right3
                    };
                }
                return _keen6SlimeHazardRightImages;
            }
        }

        private static Image[] _keen6SlimeHazardMiddleImages;

        public static Image[] Keen6SlimeHazardMiddleImages
        {
            get
            {
                if (_keen6SlimeHazardMiddleImages == null)
                {
                    _keen6SlimeHazardMiddleImages = new Image[]
                    {
                        Properties.Resources.keen6_slime_hazard_middle1,
                        Properties.Resources.keen6_slime_hazard_middle2,
                        Properties.Resources.keen6_slime_hazard_middle3
                    };
                }
                return _keen6SlimeHazardMiddleImages;
            }
        }
        #endregion

        #region Keen 6 Electric Rods
        private static Image[] _keen6ElectricRodSprites;

        public static Image[] Keen6ElectricRodSprites
        {
            get
            {
                if (_keen6ElectricRodSprites == null)
                {
                    _keen6ElectricRodSprites = new Image[]
                    {
                        Properties.Resources.keen6_electric_rods1,
                        Properties.Resources.keen6_electric_rods2
                    };
                }
                return _keen6ElectricRodSprites;
            }
        }
        #endregion

        #region Keen 6 Water Hazard
        private static Image[] _keen6WaterHazardLeftImages;

        public static Image[] Keen6WaterHazardLeftImages
        {
            get
            {
                if (_keen6WaterHazardLeftImages == null)
                {
                    _keen6WaterHazardLeftImages = new Image[]
                    {
                        Properties.Resources.keen6_water_hazard_left1,
                        Properties.Resources.keen6_water_hazard_left2,
                        Properties.Resources.keen6_water_hazard_left3,
                        Properties.Resources.keen6_water_hazard_left4,
                    };
                }
                return _keen6WaterHazardLeftImages;
            }
        }

        private static Image[] _keen6WaterHazardRightImages;
        public static Image[] Keen6WaterHazardRightImages
        {
            get
            {
                if (_keen6WaterHazardRightImages == null)
                {
                    _keen6WaterHazardRightImages = new Image[]
                    {
                        Properties.Resources.keen6_water_hazard_right1,
                        Properties.Resources.keen6_water_hazard_right2,
                        Properties.Resources.keen6_water_hazard_right3,
                        Properties.Resources.keen6_water_hazard_right4,
                    };
                }
                return _keen6WaterHazardRightImages;
            }
        }

        #endregion

        #region Keen 6 Transport Electricity
        private static Image[] _keen6TransportElectricitySprites;
        public static Image[] Keen6TransportElectricitySprites
        {
            get
            {
                if (_keen6TransportElectricitySprites == null)
                {
                    _keen6TransportElectricitySprites = new Image[]
                    {
                        Properties.Resources.keen6_transporter_electricity1,
                        Properties.Resources.keen6_transporter_electricity2,
                        Properties.Resources.keen6_transporter_electricity3,
                        Properties.Resources.keen6_transporter_electricity4,
                    };
                }
                return _keen6TransportElectricitySprites;
            }
        }
        #endregion


        #endregion

        #region Enemies

        #region Keen 4

        #region Arachnut

        public static readonly Image ArachnutStunned = Properties.Resources.keen4_arachnut_stunned;

        private static Image[] _arachnutImages;

        public static Image[] ArachnutMoveImages
        {
            get
            {
                if (_arachnutImages == null)
                {
                    _arachnutImages = new Image[]
                    {
                        Properties.Resources.keen4_arachnut1,
                        Properties.Resources.keen4_arachnut2,
                        Properties.Resources.keen4_arachnut3,
                        Properties.Resources.keen4_arachnut4
                    };
                }
                return _arachnutImages;
            }
        }

        #endregion

        #region Berkeloid

        private static Image[] _berkeloidMoveLeftImages;

        public static Image[] BerkeloidMoveLeftImages
        {
            get
            {
                if (_berkeloidMoveLeftImages == null)
                {
                    _berkeloidMoveLeftImages = new Image[]
                    {
                        Properties.Resources.keen4_berkeloid_move_left1,
                        Properties.Resources.keen4_berkeloid_move_left2,
                        Properties.Resources.keen4_berkeloid_move_left3,
                        Properties.Resources.keen4_berkeloid_move_left4
                    };
                }
                return _berkeloidMoveLeftImages;
            }
        }

        private static Image[] _berkeloidMoveRightImages;

        public static Image[] BerkeloidMoveRightImages
        {
            get
            {
                if (_berkeloidMoveRightImages == null)
                {
                    _berkeloidMoveRightImages = new Image[]
                    {
                        Properties.Resources.keen4_berkeloid_move_right1,
                        Properties.Resources.keen4_berkeloid_move_right2,
                        Properties.Resources.keen4_berkeloid_move_right3,
                        Properties.Resources.keen4_berkeloid_move_right4
                    };
                }
                return _berkeloidMoveRightImages;
            }
        }

        private static Image[] _berkeloidThrowLeftImages;

        public static Image[] BerkeloidThrowLeftImages
        {
            get
            {
                if (_berkeloidThrowLeftImages == null)
                {
                    _berkeloidThrowLeftImages = new Image[]
                    {
                        Properties.Resources.keen4_berkeloid_throw_left1,
                        Properties.Resources.keen4_berkeloid_throw_left2
                    };
                }
                return _berkeloidThrowLeftImages;
            }
        }

        private static Image[] _berkeloidThrowRightImages;

        public static Image[] BerkeloidThrowRightImages
        {
            get
            {
                if (_berkeloidThrowRightImages == null)
                {
                    _berkeloidThrowRightImages = new Image[]
                    {
                        Properties.Resources.keen4_berkeloid_throw_right1,
                        Properties.Resources.keen4_berkeloid_throw_right2
                    };
                }
                return _berkeloidThrowRightImages;
            }
        }

        #endregion

        #region Blue Eagle

        private static Image[] _blueEagleWalkLeftImages;

        public static Image[] BlueEagleWalkLeftImages
        {
            get
            {
                if (_blueEagleWalkLeftImages == null)
                {
                    _blueEagleWalkLeftImages = new Image[]
                    {
                        Properties.Resources.keen4_blue_eagle_walk_left1,
                        Properties.Resources.keen4_blue_eagle_walk_left2,
                        Properties.Resources.keen4_blue_eagle_walk_left3,
                        Properties.Resources.keen4_blue_eagle_walk_left4
                    };
                }
                return _blueEagleWalkLeftImages;
            }
        }

        private static Image[] _blueEagleWalkRightImages;

        public static Image[] BlueEagleWalkRightImages
        {
            get
            {
                if (_blueEagleWalkRightImages == null)
                {
                    _blueEagleWalkRightImages = new Image[]
                    {
                        Properties.Resources.keen4_blue_eagle_walk_right1,
                        Properties.Resources.keen4_blue_eagle_walk_right2,
                        Properties.Resources.keen4_blue_eagle_walk_right3,
                        Properties.Resources.keen4_blue_eagle_walk_right4
                    };
                }
                return _blueEagleWalkRightImages;
            }
        }

        private static Image[] _blueEagleFlyImages;

        public static Image[] BlueEagleFlyImages
        {
            get
            {
                if (_blueEagleFlyImages == null)
                {
                    _blueEagleFlyImages = new Image[]
                    {
                        Properties.Resources.keen4_blue_eagle_fly1,
                        Properties.Resources.keen4_blue_eagle_fly2,
                        Properties.Resources.keen4_blue_eagle_fly3,
                        Properties.Resources.keen4_blue_eagle_fly4
                    };
                }
                return _blueEagleFlyImages;
            }
        }

        private static Image _blueEagleStunned;

        public static Image BlueEagleStunned
        {
            get
            {
                if (_blueEagleStunned == null)
                {
                    _blueEagleStunned = Properties.Resources.keen4_blue_eagle_stunned;
                }
                return _blueEagleStunned;
            }
        }

        #endregion

        #region Blue Eagle Egg

        private static Image _blueEagleEggIdle;

        public static Image BlueEagleEggIdle
        {
            get
            {
                if (_blueEagleEggIdle == null)
                {
                    _blueEagleEggIdle = Properties.Resources.keen4_blue_eagle_egg;
                }
                return _blueEagleEggIdle;
            }
        }

        private static Image[] _blueEagleEggHatchImages;

        public static Image[] BlueEagleEggHatchImages
        {
            get
            {
                if (_blueEagleEggHatchImages == null)
                {
                    _blueEagleEggHatchImages = new Image[]
                    {
                        Properties.Resources.keen4_blue_eagle_egg_hatch1,
                        Properties.Resources.keen4_blue_eagle_egg_hatch2
                    };
                }
                return _blueEagleEggHatchImages;
            }
        }

        #endregion

        #region Bounder

        private static Image[] _bounderBounceImages;

        public static Image[] BounderBounceImages
        {
            get
            {
                if (_bounderBounceImages == null)
                {
                    _bounderBounceImages = new Image[]
                    {
                        Properties.Resources.keen4_bounder1,
                        Properties.Resources.keen4_bounder2
                    };
                }
                return _bounderBounceImages;
            }
        }

        private static Image[] _bounderBounceLeftImages;

        public static Image[] BounderBounceLeftImages
        {
            get
            {
                if (_bounderBounceLeftImages == null)
                {
                    _bounderBounceLeftImages = new Image[]
                    {
                        Properties.Resources.keen4_bounder_bounceleft1,
                        Properties.Resources.keen4_bounder_bounceleft2
                    };
                }
                return _bounderBounceLeftImages;
            }
        }

        private static Image[] _bounderBounceRightImages;

        public static Image[] BounderBounceRightImages
        {
            get
            {
                if (_bounderBounceRightImages == null)
                {
                    _bounderBounceRightImages = new Image[]
                    {
                        Properties.Resources.keen4_bounder_bounceright1,
                        Properties.Resources.keen4_bounder_bounceright2
                    };
                }
                return _bounderBounceRightImages;
            }
        }

        private static Image[] _bounderStunnedImages;

        public static Image[] BounderStunnedImages
        {
            get
            {
                if (_bounderStunnedImages == null)
                {
                    _bounderStunnedImages = new Image[]
                    {
                        Properties.Resources.keen4_bounder_stun1,
                        Properties.Resources.keen4_bounder_stun2,
                        Properties.Resources.keen4_bounder_stun3,
                        Properties.Resources.keen4_bounder_stun4
                    };
                }
                return _bounderStunnedImages;
            }
        }

        #endregion

        #region Dopefish

        private static Image[] _dopefishMoveLeftImages;

        public static Image[] DopefishMoveLeftImages
        {
            get
            {
                if (_dopefishMoveLeftImages == null)
                {
                    _dopefishMoveLeftImages = new Image[]
                    {
                        Properties.Resources.keen4_dopefish_move_left1,
                        Properties.Resources.keen4_dopefish_move_left2
                    };
                }
                return _dopefishMoveLeftImages;
            }
        }

        private static Image[] _dopefishMoveRightImages;

        public static Image[] DopefishMoveRightImages
        {
            get
            {
                if (_dopefishMoveRightImages == null)
                {
                    _dopefishMoveRightImages = new Image[]
                    {
                        Properties.Resources.keen4_dopefish_move_right1,
                        Properties.Resources.keen4_dopefish_move_right2
                    };
                }
                return _dopefishMoveRightImages;
            }
        }

        private static Image _dopefishAttackLeft;

        public static Image DopefishAttackLeft
        {
            get
            {
                if (_dopefishAttackLeft == null)
                {
                    _dopefishAttackLeft = Properties.Resources.keen4_dopefish_attack_left;
                }
                return _dopefishAttackLeft;
            }
        }

        private static Image _dopefishAttackRight;

        public static Image DopefishAttackRight
        {
            get
            {
                if (_dopefishAttackRight == null)
                {
                    _dopefishAttackRight = Properties.Resources.keen4_dopefish_attack_right;
                }
                return _dopefishAttackRight;
            }
        }

        private static Image _dopefishLook;

        public static Image DopefishLook
        {
            get
            {
                if (_dopefishLook == null)
                {
                    _dopefishLook = Properties.Resources.keen4_dopefish_look;
                }
                return _dopefishLook;
            }
        }

        private static Image _dopefishFart;

        public static Image DopefishFart
        {
            get
            {
                if (_dopefishFart == null)
                {
                    _dopefishFart = Properties.Resources.keen4_dopefish_fart;
                }
                return _dopefishFart;
            }
        }

        #endregion

        #region Gnosticene Ancient

        private static Image[] _gnosticeneAncientJumpLeftImages;

        public static Image[] GnosticeneAncientJumpLeftImages
        {
            get
            {
                if (_gnosticeneAncientJumpLeftImages == null)
                {
                    _gnosticeneAncientJumpLeftImages = new Image[]
                    {
                        Properties.Resources.keen4_gnosticene_ancient_jump_left1,
                        Properties.Resources.keen4_gnosticene_ancient_jump_left2,
                        Properties.Resources.keen4_gnosticene_ancient_jump_left3
                    };
                }
                return _gnosticeneAncientJumpLeftImages;
            }
        }

        private static Image[] _gnosticeneAncientJumpRightImages;

        public static Image[] GnosticeneAncientJumpRightImages
        {
            get
            {
                if (_gnosticeneAncientJumpRightImages == null)
                {
                    _gnosticeneAncientJumpRightImages = new Image[]
                    {
                        Properties.Resources.keen4_gnosticene_ancient_jump_right1,
                        Properties.Resources.keen4_gnosticene_ancient_jump_right2,
                        Properties.Resources.keen4_gnosticene_ancient_jump_right3
                    };
                }
                return _gnosticeneAncientJumpRightImages;
            }
        }

        private static Image[] _gnosticeneAncientVanishImages;

        public static Image[] GnosticeneAncientVanishImages
        {
            get
            {
                if (_gnosticeneAncientVanishImages == null)
                {
                    _gnosticeneAncientVanishImages = new Image[]
                    {
                        Properties.Resources.keen4_gnosticene_ancient_vanish1,
                        Properties.Resources.keen4_gnosticene_ancient_vanish2,
                        Properties.Resources.keen4_gnosticene_ancient_vanish3,
                        Properties.Resources.keen4_gnosticene_ancient_vanish4
                    };
                }
                return _gnosticeneAncientVanishImages;
            }
        }

        private static Image[] _gnosticeneAncientStunImages;

        public static Image[] GnosticeneAncientStunImages
        {
            get
            {
                if (_gnosticeneAncientStunImages == null)
                {
                    _gnosticeneAncientStunImages = new Image[]
                    {
                        Properties.Resources.keen4_gnosticene_ancient_stun2,
                        Properties.Resources.keen4_gnosticene_ancient_stun3,
                        Properties.Resources.keen4_gnosticene_ancient_stun4
                    };
                }
                return _gnosticeneAncientStunImages;
            }
        }

        private static Image _gnosticeneAncientStunned;

        public static Image GnosticeneAncientStunned
        {
            get
            {
                if (_gnosticeneAncientStunned == null)
                {
                    _gnosticeneAncientStunned = Properties.Resources.keen4_gnosticene_ancient_stun1;
                }
                return _gnosticeneAncientStunned;
            }
        }

        private static Image _gnosticeneAncientLookLeft;

        public static Image GnosticeneAncientLookLeft
        {
            get
            {
                if (_gnosticeneAncientLookLeft == null)
                {
                    _gnosticeneAncientLookLeft = Properties.Resources.keen4_gnosticene_ancient_look_left;
                }
                return _gnosticeneAncientLookLeft;
            }
        }

        private static Image _gnosticeneAncientLookRight;

        public static Image GnosticeneAncientLookRight
        {
            get
            {
                if (_gnosticeneAncientLookRight == null)
                {
                    _gnosticeneAncientLookRight = Properties.Resources.keen4_gnosticene_ancient_look_right;
                }
                return _gnosticeneAncientLookRight;
            }
        }

        #endregion

        #region Gnosticene Ancient Item Destroyer

        private static Image[] _gnosticeneAncientItemDestroyerDustImages;

        public static Image[] GnosticeneAncientItemDestroyerDustImages
        {
            get
            {
                if (_gnosticeneAncientItemDestroyerDustImages == null)
                {
                    _gnosticeneAncientItemDestroyerDustImages = new Image[]
                    {
                        Properties.Resources.keen4_gnosticene_ancient_dust1,
                        Properties.Resources.keen4_gnosticene_ancient_dust2,
                        Properties.Resources.keen4_gnosticene_ancient_dust3,
                        Properties.Resources.keen4_gnosticene_ancient_dust4
                    };
                }
                return _gnosticeneAncientItemDestroyerDustImages;
            }
        }

        #endregion

        #region Inchworm

        private static Image[] _inchwormLeftImages = new Image[]
        {
            Properties.Resources.keen4_inchworm_left1,
            Properties.Resources.keen4_inchworm_left2
        };

        public static Image[] InchwormLeftImages
        {
            get
            {
                return _inchwormLeftImages;
            }
        }

        private static Image[] _inchwormRightImages = new Image[]
        {
            Properties.Resources.keen4_inchworm_right1,
            Properties.Resources.keen4_inchworm_right2
        };

        public static Image[] InchwormRightImages
        {
            get
            {
                return _inchwormRightImages;
            }
        }

        #endregion

        #region Keen 4 Sprite

        private static Image _keen4SpriteWaiting;

        public static Image Keen4SpriteWaiting
        {
            get
            {
                if (_keen4SpriteWaiting == null)
                {
                    _keen4SpriteWaiting = Properties.Resources.keen4_sprite_waiting;
                }
                return _keen4SpriteWaiting;
            }
        }

        private static Image _keen4SpriteLookLeft;

        public static Image Keen4SpriteLookLeft
        {
            get
            {
                if (_keen4SpriteLookLeft == null)
                {
                    _keen4SpriteLookLeft = Properties.Resources.keen4_sprite_look_left;
                }
                return _keen4SpriteLookLeft;
            }
        }

        private static Image _keen4SpriteLookRight;

        public static Image Keen4SpriteLookRight
        {
            get
            {
                if (_keen4SpriteLookRight == null)
                {
                    _keen4SpriteLookRight = Properties.Resources.keen4_sprite_look_right;
                }
                return _keen4SpriteLookRight;
            }
        }

        private static Image _keen4SpriteShootLeft;

        public static Image Keen4SpriteShootLeft
        {
            get
            {
                if (_keen4SpriteShootLeft == null)
                {
                    _keen4SpriteShootLeft = Properties.Resources.keen4_sprite_shoot_left;
                }
                return _keen4SpriteShootLeft;
            }
        }

        private static Image _keen4SpriteShootRight;

        public static Image Keen4SpriteShootRight
        {
            get
            {
                if (_keen4SpriteShootRight == null)
                {
                    _keen4SpriteShootRight = Properties.Resources.keen4_sprite_shoot_right;
                }
                return _keen4SpriteShootRight;
            }
        }

        #endregion

        #region Lick

        private static Image[] _lickFireLeftImages;

        public static Image[] LickFireLeftImages
        {
            get
            {
                if (_lickFireLeftImages == null)
                {
                    _lickFireLeftImages = new Image[]
                    {
                        Properties.Resources.keen4_lick_left_fire1,
                        Properties.Resources.keen4_lick_left_fire2,
                        Properties.Resources.keen4_lick_left_fire3
                    };
                }
                return _lickFireLeftImages;
            }
        }

        private static Image[] _lickFireRightImages;

        public static Image[] LickFireRightImages
        {
            get
            {
                if (_lickFireRightImages == null)
                {
                    _lickFireRightImages = new Image[]
                    {
                        Properties.Resources.keen4_lick_right_fire1,
                        Properties.Resources.keen4_lick_right_fire2,
                        Properties.Resources.keen4_lick_right_fire3
                    };
                }
                return _lickFireRightImages;
            }
        }

        private static Image[] _lickJumpLeftImages;

        public static Image[] LickJumpLeftImages
        {
            get
            {
                if (_lickJumpLeftImages == null)
                {
                    _lickJumpLeftImages = new Image[]
                    {
                        Properties.Resources.keen4_lick_left_jump1,
                        Properties.Resources.keen4_lick_left_jump2
                    };
                }
                return _lickJumpLeftImages;
            }
        }

        private static Image[] _lickJumpRightImages;

        public static Image[] LickJumpRightImages
        {
            get
            {
                if (_lickJumpRightImages == null)
                {
                    _lickJumpRightImages = new Image[]
                    {
                        Properties.Resources.keen4_lick_right_jump1,
                        Properties.Resources.keen4_lick_right_jump2
                    };
                }
                return _lickJumpRightImages;
            }
        }

        private static Image[] _lickStunImages;

        public static Image[] LickStunImages
        {
            get
            {
                if (_lickStunImages == null)
                {
                    _lickStunImages = new Image[]
                    {
                        Properties.Resources.keen4_lick_stun2,
                        Properties.Resources.keen4_lick_stun3,
                        Properties.Resources.keen4_lick_stun4
                    };
                }
                return _lickStunImages;
            }
        }

        private static Image _lickStunned;

        public static Image LickStunned
        {
            get
            {
                if (_lickStunned == null)
                {
                    _lickStunned = Properties.Resources.keen4_lick_stun1;
                }
                return _lickStunned;
            }
        }

        private static Image _lickFallLeft;

        public static Image LickFallLeft
        {
            get
            {
                if (_lickFallLeft == null)
                {
                    _lickFallLeft = Properties.Resources.keen4_lick_left_fall;
                }
                return _lickFallLeft;
            }
        }

        private static Image _lickFallRight;

        public static Image LickFallRight
        {
            get
            {
                if (_lickFallRight == null)
                {
                    _lickFallRight = Properties.Resources.keen4_lick_right_fall;
                }
                return _lickFallRight;
            }
        }

        private static Image _lickLandLeft;

        public static Image LickLandLeft
        {
            get
            {
                if (_lickLandLeft == null)
                {
                    _lickLandLeft = Properties.Resources.keen4_lick_left_land;
                }
                return _lickLandLeft;
            }
        }

        private static Image _lickLandRight;

        public static Image LickLandRight
        {
            get
            {
                if (_lickLandRight == null)
                {
                    _lickLandRight = Properties.Resources.keen4_lick_right_land;
                }
                return _lickLandRight;
            }
        }

        #endregion

        #region Mad Mushroom

        private static Image[] _madMushroomBounceLeftImages;

        public static Image[] MadMushroomBounceLeftImages
        {
            get
            {
                if (_madMushroomBounceLeftImages == null)
                {
                    _madMushroomBounceLeftImages = new Image[]
                    {
                        Properties.Resources.keen4_mad_mushroom_left1,
                        Properties.Resources.keen4_mad_mushroom_left2
                    };
                }
                return _madMushroomBounceLeftImages;
            }
        }

        private static Image[] _madMushroomBounceRightImages;

        public static Image[] MadMushroomBounceRightImages
        {
            get
            {
                if (_madMushroomBounceRightImages == null)
                {
                    _madMushroomBounceRightImages = new Image[]
                    {
                        Properties.Resources.keen4_mad_mushroom_right1,
                        Properties.Resources.keen4_mad_mushroom_right2
                    };
                }
                return _madMushroomBounceRightImages;
            }
        }

        #endregion

        #region Mimrock

        private static Image[] _mimrockWalkLeftImages;

        public static Image[] MimrockWalkLeftImages
        {
            get
            {
                if (_mimrockWalkLeftImages == null)
                {
                    _mimrockWalkLeftImages = new Image[]
                    {
                        Properties.Resources.keen4_mimrock_walk_left1,
                        Properties.Resources.keen4_mimrock_walk_left2,
                        Properties.Resources.keen4_mimrock_walk_left3,
                        Properties.Resources.keen4_mimrock_walk_left4
                    };
                }
                return _mimrockWalkLeftImages;
            }
        }

        private static Image[] _mimrockWalkRightImages;

        public static Image[] MimrockWalkRightImages
        {
            get
            {
                if (_mimrockWalkRightImages == null)
                {
                    _mimrockWalkRightImages = new Image[]
                    {
                        Properties.Resources.keen4_mimrock_walk_right1,
                        Properties.Resources.keen4_mimrock_walk_right2,
                        Properties.Resources.keen4_mimrock_walk_right3,
                        Properties.Resources.keen4_mimrock_walk_right4
                    };
                }
                return _mimrockWalkRightImages;
            }
        }

        private static Image[] _mimrockStunnedImages;

        public static Image[] MimrockStunnedImages
        {
            get
            {
                if (_mimrockStunnedImages == null)
                {
                    _mimrockStunnedImages = new Image[]
                    {
                        Properties.Resources.keen4_mimrock_stun1,
                        Properties.Resources.keen4_mimrock_stun2,
                        Properties.Resources.keen4_mimrock_stun3,
                        Properties.Resources.keen4_mimrock_stun4
                    };
                }
                return _mimrockStunnedImages;
            }
        }

        private static Image[] _mimrockFallLeftImages;

        public static Image[] MimrockFallLeftImages
        {
            get
            {
                if (_mimrockFallLeftImages == null)
                {
                    _mimrockFallLeftImages = new Image[]
                    {
                        Properties.Resources.keen4_mimrock_fall_left1,
                        Properties.Resources.keen4_mimrock_fall_left2
                    };
                }
                return _mimrockFallLeftImages;
            }
        }

        private static Image[] _mimrockFallRightImages;

        public static Image[] MimrockFallRightImages
        {
            get
            {
                if (_mimrockFallRightImages == null)
                {
                    _mimrockFallRightImages = new Image[]
                    {
                        Properties.Resources.keen4_mimrock_fall_right1,
                        Properties.Resources.keen4_mimrock_fall_right2
                    };
                }
                return _mimrockFallRightImages;
            }
        }

        private static Image _mimrockWait;

        public static Image MimrockWait
        {
            get
            {
                if (_mimrockWait == null)
                {
                    _mimrockWait = Properties.Resources.keen4_mimrock_wait;
                }
                return _mimrockWait;
            }
        }

        private static Image _mimrockJumpLeft;

        public static Image MimrockJumpLeft
        {
            get
            {
                if (_mimrockJumpLeft == null)
                {
                    _mimrockJumpLeft = Properties.Resources.keen4_mimrock_jump_left;
                }
                return _mimrockJumpLeft;
            }
        }

        private static Image _mimrockJumpRight;

        public static Image MimrockJumpRight
        {
            get
            {
                if (_mimrockJumpRight == null)
                {
                    _mimrockJumpRight = Properties.Resources.keen4_mimrock_jump_right;
                }
                return _mimrockJumpRight;
            }
        }

        #endregion

        #region Poison Slug

        private static Image[] _poisonSlugMoveLeftImages;

        public static Image[] PoisonSlugMoveLeftImages
        {
            get
            {
                if (_poisonSlugMoveLeftImages == null)
                {
                    _poisonSlugMoveLeftImages = new Image[]
                    {
                        Properties.Resources.keen4_slug_move_left1,
                        Properties.Resources.keen4_slug_move_left2
                    };
                }
                return _poisonSlugMoveLeftImages;
            }
        }

        private static Image[] _poisonSlugMoveRightImages;

        public static Image[] PoisonSlugMoveRightImages
        {
            get
            {
                if (_poisonSlugMoveRightImages == null)
                {
                    _poisonSlugMoveRightImages = new Image[]
                    {
                        Properties.Resources.keen4_slug_move_right1,
                        Properties.Resources.keen4_slug_move_right2
                    };
                }
                return _poisonSlugMoveRightImages;
            }
        }

        private static Image[] _poisonSlugStunned1Images;

        public static Image[] PoisonSlugStunned1Images
        {
            get
            {
                if (_poisonSlugStunned1Images == null)
                {
                    _poisonSlugStunned1Images = new Image[]
                    {
                        Properties.Resources.keen4_slug_stunned1_1,
                        Properties.Resources.keen4_slug_stunned1_2,
                        Properties.Resources.keen4_slug_stunned1_3,
                        Properties.Resources.keen4_slug_stunned1_4
                    };
                }
                return _poisonSlugStunned1Images;
            }
        }

        private static Image[] _poisonSlugStunned2Images;

        public static Image[] PoisonSlugStunned2Images
        {
            get
            {
                if (_poisonSlugStunned2Images == null)
                {
                    _poisonSlugStunned2Images = new Image[]
                    {
                        Properties.Resources.keen4_slug_stunned2_1,
                        Properties.Resources.keen4_slug_stunned2_2,
                        Properties.Resources.keen4_slug_stunned2_3,
                        Properties.Resources.keen4_slug_stunned2_4
                    };
                }
                return _poisonSlugStunned2Images;
            }
        }

        private static Image _poisonSlugPoopLeft;

        public static Image PoisonSlugPoopLeft
        {
            get
            {
                if (_poisonSlugPoopLeft == null)
                {
                    _poisonSlugPoopLeft = Properties.Resources.keen4_slug_poop_left;
                }
                return _poisonSlugPoopLeft;
            }
        }

        private static Image _poisonSlugPoopRight;

        public static Image PoisonSlugPoopRight
        {
            get
            {
                if (_poisonSlugPoopRight == null)
                {
                    _poisonSlugPoopRight = Properties.Resources.keen4_slug_poop_right;
                }
                return _poisonSlugPoopRight;
            }
        }

        #endregion

        #region Schoolfish

        private static Image[] _schoolFishLeftImages = new Image[]
        {
            Properties.Resources.keen4_schoolfish_left1,
            Properties.Resources.keen4_schoolfish_left2
        };

        public static Image[] SchoolFishLeftImages
        {
            get
            {
                return _schoolFishLeftImages;
            }
        }

        private static Image[] _schoolFishRightImages = new Image[]
        {
            Properties.Resources.keen4_schoolfish_right1,
            Properties.Resources.keen4_schoolfish_right2
        };

        public static Image[] SchoolFishRightImages
        {
            get
            {
                return _schoolFishRightImages;
            }
        }


        #endregion

        #region Sky Pest

        private static Image[] _skyPestFlyLeftImages;

        public static Image[] SkyPestFlyLeftImages
        {
            get
            {
                if (_skyPestFlyLeftImages == null)
                {
                    _skyPestFlyLeftImages = new Image[]
                    {
                        Properties.Resources.keen4_skypest_flyleft1,
                        Properties.Resources.keen4_skypest_flyleft2
                    };
                }
                return _skyPestFlyLeftImages;
            }
        }

        private static Image[] _skyPestFlyRightImages;

        public static Image[] SkyPestFlyRightImages
        {
            get
            {
                if (_skyPestFlyRightImages == null)
                {
                    _skyPestFlyRightImages = new Image[]
                    {
                        Properties.Resources.keen4_skypest_fly_right1,
                        Properties.Resources.keen4_skypest_fly_right2
                    };
                }
                return _skyPestFlyRightImages;
            }
        }

        private static Image[] _skyPestWaitImages;

        public static Image[] SkyPestWaitImages
        {
            get
            {
                if (_skyPestWaitImages == null)
                {
                    _skyPestWaitImages = new Image[]
                    {
                        Properties.Resources.keen4_skypest_wait,
                        Properties.Resources.keen4_skypest_wait_lick1,
                        Properties.Resources.keen4_skypest_wait_lick2,
                        Properties.Resources.keen4_skypest_wait_lick3,
                        Properties.Resources.keen4_skypest_wait_lick4,
                        Properties.Resources.keen4_skypest_wait_lick5,
                        Properties.Resources.keen4_skypest_wait_lick6,
                        Properties.Resources.keen4_skypest_wait_lick7
                    };
                }
                return _skyPestWaitImages;
            }
        }

        private static Image _skyPestDead;

        public static Image SkyPestDead
        {
            get
            {
                if (_skyPestDead == null)
                {
                    _skyPestDead = Properties.Resources.keen4_skypest_dead;
                }
                return _skyPestDead;
            }
        }

        #endregion

        #region Thunder Cloud

        private static Image _thunderCloudDormant;

        public static Image ThunderCloudDormant
        {
            get
            {
                if (_thunderCloudDormant == null)
                {
                    _thunderCloudDormant = Properties.Resources.keen4_thundercloud_dormant;
                }
                return _thunderCloudDormant;
            }
        }

        private static Image _thunderCloudThunder;

        public static Image ThunderCloudThunder
        {
            get
            {
                if (_thunderCloudThunder == null)
                {
                    _thunderCloudThunder = Properties.Resources.keen4_thundercloud_thunder;
                }
                return _thunderCloudThunder;
            }
        }

        private static Image _thunderCloudNoThunder;

        public static Image ThunderCloudNoThunder
        {
            get
            {
                if (_thunderCloudNoThunder == null)
                {
                    _thunderCloudNoThunder = Properties.Resources.keen4_thundercloud_no_thunder;
                }
                return _thunderCloudNoThunder;
            }
        }

        #endregion

        #region Wormmouth

        private static Image[] _wormmouthStunSprites;

        public static Image[] WormmouthStunSprites
        {
            get
            {
                if (_wormmouthStunSprites == null)
                {
                    _wormmouthStunSprites = new Image[]
                    {
                        Properties.Resources.keen4_wormmouth_stun2,
                        Properties.Resources.keen4_wormmouth_stun3,
                        Properties.Resources.keen4_wormmouth_stun4
                    };

                }
                return _wormmouthStunSprites;
            }
        }

        private static Image _wormmouthStunned;

        public static Image WormmouthStunned
        {
            get
            {
                if (_wormmouthStunned == null)
                {
                    _wormmouthStunned = Properties.Resources.keen4_wormmouth_stun1;
                }
                return _wormmouthStunned;
            }
        }

        private static Image _wormmouthMove;

        public static Image WormmouthMove
        {
            get
            {
                if (_wormmouthMove == null)
                {
                    _wormmouthMove = Properties.Resources.keen4_wormmouth_move;
                }
                return _wormmouthMove;
            }
        }

        private static Image[] _wormmouthAttackLeftImages;

        public static Image[] WormmouthAttackLeftImages
        {
            get
            {
                if (_wormmouthAttackLeftImages == null)
                {
                    _wormmouthAttackLeftImages = new Image[]
                    {
                        Properties.Resources.keen4_wormmouth_attack_left1,
                        Properties.Resources.keen4_wormmouth_attack_left2,
                        Properties.Resources.keen4_wormmouth_attack_left3
                    };
                }
                return _wormmouthAttackLeftImages;
            }
        }

        private static Image[] _wormmouthAttackRightImages;

        public static Image[] WormmouthAttackRightImages
        {
            get
            {
                if (_wormmouthAttackRightImages == null)
                {
                    _wormmouthAttackRightImages = new Image[]
                    {
                        Properties.Resources.keen4_wormmouth_attack_right1,
                        Properties.Resources.keen4_wormmouth_attack_right2,
                        Properties.Resources.keen4_wormmouth_attack_right3
                    };
                }
                return _wormmouthAttackRightImages;
            }
        }

        private static Image[] _wormmouthPeekLeftImages;

        public static Image[] WormmouthPeekLeftImages
        {
            get
            {
                if (_wormmouthPeekLeftImages == null)
                {
                    _wormmouthPeekLeftImages = new Image[]
                    {
                        Properties.Resources.keen4_wormmouth_peek_left1,
                        Properties.Resources.keen4_wormmouth_peek_left2
                    };
                }
                return _wormmouthPeekLeftImages;
            }
        }

        private static Image[] _wormmouthPeekRightImages;

        public static Image[] WormmouthPeekRightImages
        {
            get
            {
                if (_wormmouthPeekRightImages == null)
                {
                    _wormmouthPeekRightImages = new Image[]
                    {
                        Properties.Resources.keen4_wormmouth_peek_right1,
                        Properties.Resources.keen4_wormmouth_peek_right2
                    };
                }
                return _wormmouthPeekRightImages;
            }
        }

        #endregion
        #endregion

        #region Keen 5

        #region Korath Inhabitant
        private static Image[] _korathIWalkLeftImages;
        public static Image[] KorathIWalkLeftImages
        {
            get
            {
                if (_korathIWalkLeftImages == null)
                {
                    _korathIWalkLeftImages = new Image[]
                    {
                        Properties.Resources.keen5_korath_inhabitant_walk_left1,
                        Properties.Resources.keen5_korath_inhabitant_walk_left2,
                        Properties.Resources.keen5_korath_inhabitant_walk_left3,
                        Properties.Resources.keen5_korath_inhabitant_walk_left4
                    };
                }
                return _korathIWalkLeftImages;
            }
        }

        private static Image[] _korathIWalkRightImages;
        public static Image[] KorathIWalkRightImages
        {
            get
            {
                if (_korathIWalkRightImages == null)
                {
                    _korathIWalkRightImages = new Image[]
                    {
                        Properties.Resources.keen5_korath_inhabitant_walk_right1,
                        Properties.Resources.keen5_korath_inhabitant_walk_right2,
                        Properties.Resources.keen5_korath_inhabitant_walk_right3,
                        Properties.Resources.keen5_korath_inhabitant_walk_right4
                    };
                }
                return _korathIWalkRightImages;
            }
        }

        private static Image[] _korathIStunnedImages;
        public static Image[] KorathIStunnedImages
        {
            get
            {
                if (_korathIStunnedImages == null)
                {
                    _korathIStunnedImages = new Image[]
                    {
                        Properties.Resources.keen5_korath_inhabitant_stunned1,
                        Properties.Resources.keen5_korath_inhabitant_stunned2,
                        Properties.Resources.keen5_korath_inhabitant_stunned3,
                        Properties.Resources.keen5_korath_inhabitant_stunned4
                    };
                }
                return _korathIStunnedImages;
            }
        }

        private static Image _korathILook;

        public static Image KorathILook
        {
            get
            {
                if (_korathILook == null)
                {
                    _korathILook = Properties.Resources.keen5_korath_inhabitant_look;
                }
                return _korathILook;
            }
        }

        #endregion

        #region Keen 5 Control Panel (for little amptons)
        private static Image[] _keen5ControlPanelImages;

        public static Image[] Keen5ControlPanelImages
        {
            get
            {
                if (_keen5ControlPanelImages == null)
                {
                    _keen5ControlPanelImages = new Image[]
                    {
                         Properties.Resources.keen5_control_panel1,
                         Properties.Resources.keen5_control_panel2
                    };
                }
                return _keen5ControlPanelImages;
            }
        }

        private static Dictionary<int, Image> _keen5LittleAmptonCalibrationImages;

        public static Dictionary<int, Image> Keen5LittleAmptonCalibrationImages
        {
            get
            {
                if (_keen5LittleAmptonCalibrationImages == null)
                {
                    _keen5LittleAmptonCalibrationImages = new Dictionary<int, Image>()
                    {
                        { 0, Properties.Resources.keen5_little_ampton_calibrate1 },
                        { 1, Properties.Resources.keen5_little_ampton_calibrate1 },
                        { 2, Properties.Resources.keen5_little_ampton_calibrate1 },
                        { 3, Properties.Resources.keen5_little_ampton_calibrate1 },
                        { 4, Properties.Resources.keen5_little_ampton_calibrate2 },
                        { 5, Properties.Resources.keen5_little_ampton_calibrate2 },
                        { 6, Properties.Resources.keen5_little_ampton_calibrate2 },
                        { 7, Properties.Resources.keen5_little_ampton_calibrate2 },

                        { 8, Properties.Resources.keen5_little_ampton_calibrate1 },
                        { 9, Properties.Resources.keen5_little_ampton_calibrate1 },
                        { 10, Properties.Resources.keen5_little_ampton_calibrate1 },
                        { 11, Properties.Resources.keen5_little_ampton_calibrate1 },
                        { 12, Properties.Resources.keen5_little_ampton_calibrate2 },
                        { 13, Properties.Resources.keen5_little_ampton_calibrate2 },
                        { 14, Properties.Resources.keen5_little_ampton_calibrate2 },
                        { 15, Properties.Resources.keen5_little_ampton_calibrate2 },


                        { 16, Properties.Resources.keen5_little_ampton_calibrate1 },
                        { 17, Properties.Resources.keen5_little_ampton_calibrate1 },
                        { 18, Properties.Resources.keen5_little_ampton_calibrate1 },
                        { 19, Properties.Resources.keen5_little_ampton_calibrate1 },
                        { 20, Properties.Resources.keen5_little_ampton_calibrate2 },
                        { 21, Properties.Resources.keen5_little_ampton_calibrate2 },
                        { 22, Properties.Resources.keen5_little_ampton_calibrate2 },
                        { 23, Properties.Resources.keen5_little_ampton_calibrate2 },
                    };
                }
                return _keen5LittleAmptonCalibrationImages;
            }
        }
        #endregion

        #region Little Ampton

        private static Image[] _littleAmptonMoveLeftImages;

        public static Image[] LittleAmptonMoveLeftImages
        {
            get
            {
                if (_littleAmptonMoveLeftImages == null)
                {
                    _littleAmptonMoveLeftImages = new Image[]
                    {
                        Properties.Resources.keen5_little_ampton_left1,
                        Properties.Resources.keen5_little_ampton_left2,
                        Properties.Resources.keen5_little_ampton_left3,
                        Properties.Resources.keen5_little_ampton_left4
                    };
                }
                return _littleAmptonMoveLeftImages;
            }
        }

        private static Image[] _littleAmptonMoveRightImages;

        public static Image[] LittleAmptonMoveRightImages
        {
            get
            {
                if (_littleAmptonMoveRightImages == null)
                {
                    _littleAmptonMoveRightImages = new Image[]
                    {
                        Properties.Resources.keen5_little_ampton_right1,
                        Properties.Resources.keen5_little_ampton_right2,
                        Properties.Resources.keen5_little_ampton_right3,
                        Properties.Resources.keen5_little_ampton_right4
                    };
                }
                return _littleAmptonMoveRightImages;
            }
        }

        private static Image[] _littleAmptonStunnedImages;

        public static Image[] LittleAmptonStunnedImages
        {
            get
            {
                if (_littleAmptonStunnedImages == null)
                {
                    _littleAmptonStunnedImages = new Image[]
                    {
                        Properties.Resources.keen5_little_ampton_stunned1,
                        Properties.Resources.keen5_little_ampton_stunned2,
                        Properties.Resources.keen5_little_ampton_stunned3,
                        Properties.Resources.keen5_little_ampton_stunned4
                    };
                }
                return _littleAmptonStunnedImages;
            }
        }

        private static Image _littleAmptonPole;

        public static Image LittleAmptonPole
        {
            get
            {
                if (_littleAmptonPole == null)
                {
                    _littleAmptonPole = Properties.Resources.keen5_little_ampton_pole;
                }
                return _littleAmptonPole;
            }
        }

        private static Image _littleAmptonLook;

        public static Image LittleAmptonLook
        {
            get
            {
                if (_littleAmptonLook == null)
                {
                    _littleAmptonLook = Properties.Resources.keen5_little_ampton_look;
                }
                return _littleAmptonLook;
            }
        }

        #endregion

        #region Robo Red

        private static Image _roboRedLeft;

        public static Image RoboRedLeft
        {
            get
            {
                if (_roboRedLeft == null)
                {
                    _roboRedLeft = Properties.Resources.keen5_robo_red_left;
                }
                return _roboRedLeft;
            }
        }

        private static Image _roboRedRight;

        public static Image RoboRedRight
        {
            get
            {
                if (_roboRedRight == null)
                {
                    _roboRedRight = Properties.Resources.keen5_robo_red_right;
                }
                return _roboRedRight;
            }
        }

        #endregion

        #region Shelley

        private static Image[] _shelleyMoveLeftImages;

        public static Image[] ShelleyMoveLeftImages
        {
            get
            {
                if (_shelleyMoveLeftImages == null)
                {
                    _shelleyMoveLeftImages = new Image[]
                    {
                        Properties.Resources.keen5_shelley_left1,
                        Properties.Resources.keen5_shelley_left2,
                        Properties.Resources.keen5_shelley_left3,
                        Properties.Resources.keen5_shelley_left4
                    };
                }
                return _shelleyMoveLeftImages;
            }
        }

        private static Image[] _shelleyMoveRightImages;

        public static Image[] ShelleyMoveRightImages
        {
            get
            {
                if (_shelleyMoveRightImages == null)
                {
                    _shelleyMoveRightImages = new Image[]
                    {
                        Properties.Resources.keen5_shelley_right1,
                        Properties.Resources.keen5_shelley_right2,
                        Properties.Resources.keen5_shelley_right3,
                        Properties.Resources.keen5_shelley_right4
                    };
                }
                return _shelleyMoveRightImages;
            }
        }

        private static Image[] _shelleyJumpLeftImages;

        public static Image[] ShelleyJumpLeftImages
        {
            get
            {
                if (_shelleyJumpLeftImages == null)
                {
                    _shelleyJumpLeftImages = new Image[]
                    {
                        Properties.Resources.keen5_shelley_jump_left1,
                        Properties.Resources.keen5_shelley_jump_left2
                    };
                }
                return _shelleyJumpLeftImages;
            }
        }

        private static Image[] _shelleyJumpRightImages;

        public static Image[] ShelleyJumpRightImages
        {
            get
            {
                if (_shelleyJumpRightImages == null)
                {
                    _shelleyJumpRightImages = new Image[]
                    {
                        Properties.Resources.keen5_shelley_jump_right1,
                        Properties.Resources.keen5_shelley_jump_right2
                    };
                }
                return _shelleyJumpRightImages;
            }
        }

        #endregion

        #region Shikadi Master
        private static Image[] _shikadiMasterLookImages;

        public static Image[] ShikadiMasterLookImages
        {
            get
            {
                if (_shikadiMasterLookImages == null)
                {
                    _shikadiMasterLookImages = new Image[]
                    {
                        Properties.Resources.keen5_shikadi_master_look1,
                        Properties.Resources.keen5_shikadi_master_look2,
                        Properties.Resources.keen5_shikadi_master_look3,
                        Properties.Resources.keen5_shikadi_master_look4
                    };
                }
                return _shikadiMasterLookImages;
            }
        }

        private static Image[] _shikadiMasterTeleportImages;

        public static Image[] ShikadiMasterTeleportImages
        {
            get
            {
                if (_shikadiMasterTeleportImages == null)
                {
                    _shikadiMasterTeleportImages = new Image[]
                    {
                        Properties.Resources.keen5_shikadi_master_teleport1,
                        Properties.Resources.keen5_shikadi_master_teleport2
                    };
                }
                return _shikadiMasterTeleportImages;
            }
        }

        private static Image[] _energyBallImages;

        public static Image[] ShikadiMasterEnergyBallImages
        {
            get
            {
                if (_energyBallImages == null)
                {
                    _energyBallImages = new Image[]
                    {
                        Properties.Resources.keen5_shikadi_master_energy_ball1,
                        Properties.Resources.keen5_shikadi_master_energy_ball2,
                        Properties.Resources.keen5_shikadi_master_energy_ball3,
                        Properties.Resources.keen5_shikadi_master_energy_ball4
                    };
                }
                return _energyBallImages;
            }
        }

        private static Image[] _shockwaveImages;

        public static Image[] ShikadiMasterShockwaveImages
        {
            get
            {
                if (_shockwaveImages == null)
                {
                    _shockwaveImages = new Image[]
                    {
                        Properties.Resources.keen5_shikadi_master_shockwave1,
                        Properties.Resources.keen5_shikadi_master_shockwave2,
                        Properties.Resources.keen5_shikadi_master_shockwave3,
                        Properties.Resources.keen5_shikadi_master_shockwave4
                    };
                }
                return _shockwaveImages;
            }
        }

        private static Image _shikadiMasterShootLeft;

        public static Image ShikadiMasterShootLeft
        {
            get
            {
                if (_shikadiMasterShootLeft == null)
                {
                    _shikadiMasterShootLeft = Properties.Resources.keen5_shikadi_master_shoot_left;
                }
                return _shikadiMasterShootLeft;
            }
        }

        private static Image _shikadiMasterShootRight;

        public static Image ShikadiMasterShootRight
        {
            get
            {
                if (_shikadiMasterShootRight == null)
                {
                    _shikadiMasterShootRight = Properties.Resources.keen5_shikadi_master_shoot_right;
                }
                return _shikadiMasterShootRight;
            }
        }
        #endregion


        #region Shikadi Mine
        private static Image[] _shikadiMineSelfDestructImages;
        private static Image[] _shikadiMineExplodeImages;
        public static Image[] ShikadiMineSelfDestructImages
        {
            get
            {
                if (_shikadiMineSelfDestructImages == null)
                {
                    _shikadiMineSelfDestructImages = new Image[]
                    {
                        Properties.Resources.keen5_shikadi_mine_self_destruct_sequence1,
                        Properties.Resources.keen5_shikadi_mine_self_destruct_sequence2
                    };
                }
                return _shikadiMineSelfDestructImages;
            }
        }

        public static Image[] ShikadiMineExplodeImages
        {
            get
            {
                if (_shikadiMineExplodeImages == null)
                {
                    _shikadiMineExplodeImages = new Image[]
                    {
                        Properties.Resources.keen5_shikadi_mine_explode1,
                        Properties.Resources.keen5_shikadi_mine_explode2
                    };
                }
                return _shikadiMineExplodeImages;
            }
        }

        private static Image _shikadiMineIdle;

        public static Image ShikadiMineIdle
        {
            get
            {
                if (_shikadiMineIdle == null)
                {
                    _shikadiMineIdle = Properties.Resources.keen5_shikadi_mine;
                }
                return _shikadiMineIdle;
            }
        }

        private static Image _shikadiMineEyeIdle;

        public static Image ShikadiMineEyeIdle
        {
            get
            {
                if (_shikadiMineEyeIdle == null)
                {
                    _shikadiMineEyeIdle = Properties.Resources.keen5_shikadi_mine_eye;
                }
                return _shikadiMineEyeIdle;
            }
        }
        #endregion

        #region Shockshund
        private static Image[] _shockShundWalkLeftSprites;

        public static Image[] ShockShundWalkLeftSprites
        {
            get
            {
                if (_shockShundWalkLeftSprites == null)
                {
                    _shockShundWalkLeftSprites = new Image[]
                    {
                        Properties.Resources.keen5_shockshund_left1,
                        Properties.Resources.keen5_shockshund_left2,
                        Properties.Resources.keen5_shockshund_left3,
                        Properties.Resources.keen5_shockshund_left4
                    };
                }
                return _shockShundWalkLeftSprites;
            }
        }

        private static Image[] _shockShundWalkRightSprites;

        public static Image[] ShockShundWalkRightSprites
        {
            get
            {
                if (_shockShundWalkRightSprites == null)
                {
                    _shockShundWalkRightSprites = new Image[]
                    {
                        Properties.Resources.keen5_shockshund_right1,
                        Properties.Resources.keen5_shockshund_right2,
                        Properties.Resources.keen5_shockshund_right3,
                        Properties.Resources.keen5_shockshund_right4
                    };
                }
                return _shockShundWalkRightSprites;
            }
        }

        private static Image[] _shockShundLookSprites;

        public static Image[] ShockShundLookSprites
        {
            get
            {
                if (_shockShundLookSprites == null)
                {
                    _shockShundLookSprites = new Image[]
                    {
                        Properties.Resources.keen5_shockshund_look1,
                        Properties.Resources.keen5_shockshund_look2
                    };
                }
                return _shockShundLookSprites;
            }
        }

        private static Image[] _shockShundShootLeftSprites;

        public static Image[] ShockShundShootLeftSprites
        {
            get
            {
                if (_shockShundShootLeftSprites == null)
                {
                    _shockShundShootLeftSprites = new Image[]
                    {
                        Properties.Resources.keen5_shockshund_shoot_left1,
                        Properties.Resources.keen5_shockshund_shoot_left2
                    };
                }
                return _shockShundShootLeftSprites;
            }
        }

        private static Image[] _shockShundShootRightSprites;

        public static Image[] ShockShundShootRightSprites
        {
            get
            {
                if (_shockShundShootRightSprites == null)
                {
                    _shockShundShootRightSprites = new Image[]
                    {
                        Properties.Resources.keen5_shockshund_shoot_right1,
                        Properties.Resources.keen5_shockshund_shoot_right2
                    };
                }
                return _shockShundShootRightSprites;
            }
        }

        private static Image[] _shockShundStunnedSprites;

        public static Image[] ShockShundStunnedSprites
        {
            get
            {
                if (_shockShundStunnedSprites == null)
                {
                    _shockShundStunnedSprites = new Image[]
                    {
                        Properties.Resources.keen5_shockshund_stunned1,
                        Properties.Resources.keen5_shockshund_stunned2,
                        Properties.Resources.keen5_shockshund_stunned3,
                        Properties.Resources.keen5_shockshund_stunned4
                    };
                }
                return _shockShundStunnedSprites;
            }
        }

        private static Image _shockShundJumpLeft;

        public static Image ShockShundJumpLeft
        {
            get
            {
                if (_shockShundJumpLeft == null)
                {
                    _shockShundJumpLeft = Properties.Resources.keen5_shockshund_jump_left;
                }
                return _shockShundJumpLeft;
            }
        }

        private static Image _shockShundJumpRight;

        public static Image ShockShundJumpRight
        {
            get
            {
                if (_shockShundJumpRight == null)
                {
                    _shockShundJumpRight = Properties.Resources.keen5_shockshund_jump_right;
                }
                return _shockShundJumpRight;
            }
        }

        #endregion

        #region Slicestar

        private static Image _slicestarDefault;

        public static Image SlicestarDefault
        {
            get
            {
                if (_slicestarDefault == null)
                {
                    _slicestarDefault = Properties.Resources.keen5_slicestar;
                }
                return _slicestarDefault;
            }
        }

        private static Image _slicestarDestroyed;

        public static Image SlicestarDestroyed
        {
            get
            {
                if (_slicestarDestroyed == null)
                {
                    _slicestarDestroyed = Properties.Resources.keen5_slicestar_destroyed;
                }
                return _slicestarDestroyed;
            }
        }

        private static Image _slicestarHorizontal;

        public static Image SlicestarHorizontal
        {
            get
            {
                if (_slicestarHorizontal == null)
                {
                    _slicestarHorizontal = Properties.Resources.keen5_horizontal_slicestar;
                }
                return _slicestarHorizontal;
            }
        }

        private static Image _slicestarVertical;

        public static Image SlicestarVertical
        {
            get
            {
                if (_slicestarVertical == null)
                {
                    _slicestarVertical = Properties.Resources.keen5_vertical_slicestar;
                }
                return _slicestarVertical;
            }
        }

        #endregion

        #region Sparky

        private static Image[] _sparkyChangeDirectionImages;

        public static Image[] SparkyChangeDirectionImages
        {
            get
            {
                if (_sparkyChangeDirectionImages == null)
                {
                    _sparkyChangeDirectionImages = new Image[]
                    {
                        Properties.Resources.keen5_sparky_change_direction1,
                        Properties.Resources.keen5_sparky_change_direction2,
                        Properties.Resources.keen5_sparky_change_direction3
                    };
                }
                return _sparkyChangeDirectionImages;
            }
        }

        private static Image[] _sparkyMoveLeftImages;

        public static Image[] SparkyMoveLeftImages
        {
            get
            {
                if (_sparkyMoveLeftImages == null)
                {
                    _sparkyMoveLeftImages = new Image[]
                    {
                        Properties.Resources.keen5_sparky_left1,
                        Properties.Resources.keen5_sparky_left2,
                        Properties.Resources.keen5_sparky_left3,
                        Properties.Resources.keen5_sparky_left4
                    };
                }
                return _sparkyMoveLeftImages;
            }
        }

        private static Image[] _sparkyMoveRightImages;

        public static Image[] SparkyMoveRightImages
        {
            get
            {
                if (_sparkyMoveRightImages == null)
                {
                    _sparkyMoveRightImages = new Image[]
                    {
                        Properties.Resources.keen5_sparky_right1,
                        Properties.Resources.keen5_sparky_right2,
                        Properties.Resources.keen5_sparky_right3,
                        Properties.Resources.keen5_sparky_right4
                    };
                }
                return _sparkyMoveRightImages;
            }
        }

        private static Image[] _sparkyStunnedImages;

        public static Image[] SparkyStunnedImages
        {
            get
            {
                if (_sparkyStunnedImages == null)
                {
                    _sparkyStunnedImages = new Image[]
                    {
                        Properties.Resources.keen5_sparky_stunned1,
                        Properties.Resources.keen5_sparky_stunned2,
                        Properties.Resources.keen5_sparky_stunned3,
                        Properties.Resources.keen5_sparky_stunned4
                    };
                }
                return _sparkyStunnedImages;
            }
        }

        #endregion

        #region Sphereful

        private static Image[] _spherefulMoveImages;

        public static Image[] SpherefulMoveImages
        {
            get
            {
                if (_spherefulMoveImages == null)
                {
                    _spherefulMoveImages = new Image[]
                    {
                        Properties.Resources.keen5_sphereful1,
                        Properties.Resources.keen5_sphereful2,
                        Properties.Resources.keen5_sphereful3,
                        Properties.Resources.keen5_sphereful4
                    };
                }
                return _spherefulMoveImages;
            }
        }

        private static Image[] _spherefulOrbImages;

        public static Image[] SpherefulOrbImages
        {
            get
            {
                if (_spherefulOrbImages == null)
                {
                    _spherefulOrbImages = new Image[]
                    {
                        Properties.Resources.keen5_sphereful_orb1,
                        Properties.Resources.keen5_sphereful_orb2,
                        Properties.Resources.keen5_sphereful_orb3,
                        Properties.Resources.keen5_sphereful_orb4
                    };
                }
                return _spherefulOrbImages;
            }
        }

        #endregion

        #region Spindred
        private static Image[] _spindredImages;
        public static Image[] SpindredImages
        {
            get
            {
                if (_spindredImages == null)
                {
                    _spindredImages = new Image[]
                    {
                        Properties.Resources.keen5_spindred1,
                        Properties.Resources.keen5_spindred2,
                        Properties.Resources.keen5_spindred3,
                        Properties.Resources.keen5_spindred4
                    };
                }
                return _spindredImages;
            }
        }
        #endregion

        #region Spirogrip

        private static Image[] _spirogripRotateImages;

        public static Image[] SpirogripRotateImages
        {
            get
            {
                if (_spirogripRotateImages == null)
                {
                    _spirogripRotateImages = new Image[]
                    {
                        Properties.Resources.keen5_spirogrip_rotate1,
                        Properties.Resources.keen5_spirogrip_rotate2,
                        Properties.Resources.keen5_spirogrip_rotate3,
                        Properties.Resources.keen5_spirogrip_rotate4,
                        Properties.Resources.keen5_spirogrip_rotate5,
                        Properties.Resources.keen5_spirogrip_rotate6,
                        Properties.Resources.keen5_spirogrip_rotate7,
                        Properties.Resources.keen5_spirogrip_rotate8
                    };
                }
                return _spirogripRotateImages;
            }
        }

        private static Image _spirogripLeft;

        public static Image SpirogripLeft
        {
            get
            {
                if (_spirogripLeft == null)
                {
                    _spirogripLeft = Properties.Resources.keen5_spirogrip_left;
                }
                return _spirogripLeft;
            }
        }

        private static Image _spirogripRight;

        public static Image SpirogripRight
        {
            get
            {
                if (_spirogripRight == null)
                {
                    _spirogripRight = Properties.Resources.keen5_spirogrip_right;
                }
                return _spirogripRight;
            }
        }

        private static Image _spirogripUp;

        public static Image SpirogripUp
        {
            get
            {
                if (_spirogripUp == null)
                {
                    _spirogripUp = Properties.Resources.keen5_spirogrip_up;
                }
                return _spirogripUp;
            }
        }

        private static Image _spirogripDown;

        public static Image SpirogripDown
        {
            get
            {
                if (_spirogripDown == null)
                {
                    _spirogripDown = Properties.Resources.keen5_spirogrip_down;
                }
                return _spirogripDown;
            }
        }

        #endregion

        #region Shikadi
        private static Image[] _shikadiLookImages;

        public static Image[] ShikadiLookImages
        {
            get
            {
                if (_shikadiLookImages == null)
                {
                    _shikadiLookImages = new Image[]
                    {
                        Properties.Resources.keen5_standard_shikadi_look1,
                        Properties.Resources.keen5_standard_shikadi_look2,
                        Properties.Resources.keen5_standard_shikadi_look3,
                        Properties.Resources.keen5_standard_shikadi_look4,
                    };
                }
                return _shikadiLookImages;
            }
        }

        private static Image[] _shikadiWalkLeftImages;

        public static Image[] ShikadWalkLeftImages
        {
            get
            {
                if (_shikadiWalkLeftImages == null)
                {
                    _shikadiWalkLeftImages = new Image[]
                    {
                        Properties.Resources.keen5_standard_shikadi_walk_left1,
                        Properties.Resources.keen5_standard_shikadi_walk_left2,
                        Properties.Resources.keen5_standard_shikadi_walk_left3,
                        Properties.Resources.keen5_standard_shikadi_walk_left4
                    };
                }
                return _shikadiWalkLeftImages;
            }
        }

        private static Image[] _shikadiWalkRightImages;

        public static Image[] ShikadWalkRightImages
        {
            get
            {
                if (_shikadiWalkRightImages == null)
                {
                    _shikadiWalkRightImages = new Image[]
                    {
                        Properties.Resources.keen5_standard_shikadi_walk_right1,
                        Properties.Resources.keen5_standard_shikadi_walk_right2,
                        Properties.Resources.keen5_standard_shikadi_walk_right3,
                        Properties.Resources.keen5_standard_shikadi_walk_right4
                    };
                }
                return _shikadiWalkRightImages;
            }
        }

        private static Image[] _shikadiStunnedImages;

        public static Image[] ShikadiStunnedImages
        {
            get
            {
                if (_shikadiStunnedImages == null)
                {
                    _shikadiStunnedImages = new Image[]
                    {
                        Properties.Resources.keen5_standard_shikadi_stunned1,
                        Properties.Resources.keen5_standard_shikadi_stunned2,
                        Properties.Resources.keen5_standard_shikadi_stunned3,
                        Properties.Resources.keen5_standard_shikadi_stunned4
                    };
                }
                return _shikadiStunnedImages;
            }
        }

        private static Image _shikadiShootLeft;

        public static Image ShikadiShootLeft
        {
            get
            {
                if (_shikadiShootLeft == null)
                {
                    _shikadiShootLeft = Properties.Resources.keen5_standard_shikadi_shoot_left;
                }
                return _shikadiShootLeft;
            }
        }

        private static Image _shikadiShootRight;

        public static Image ShikadiShootRight
        {
            get
            {
                if (_shikadiShootRight == null)
                {
                    _shikadiShootRight = Properties.Resources.keen5_standard_shikadi_shoot_right;
                }
                return _shikadiShootRight;
            }
        }
        #endregion

        #region Volte Face

        private static Image[] _volteFaceMoveImages;

        public static Image[] VolteFaceMoveImages
        {
            get
            {
                if (_volteFaceMoveImages == null)
                {
                    _volteFaceMoveImages = new Image[]
                    {
                        Properties.Resources.keen5_volte_face1,
                        Properties.Resources.keen5_volte_face2,
                        Properties.Resources.keen5_volte_face3,
                        Properties.Resources.keen5_volte_face4
                    };
                }
                return _volteFaceMoveImages;
            }
        }

        private static Image _volteFaceStunned;

        public static Image VolteFaceStunned
        {
            get
            {
                if (_volteFaceStunned == null)
                {
                    _volteFaceStunned = Properties.Resources.keen5_volte_face_stunned;
                }
                return _volteFaceStunned;
            }
        }

        #endregion

        #endregion

        #region keen 6
        #region Keen 6 Babobba
        private static Image[] _babobbaStunnedImages;

        public static Image[] BabobbaStunnedImages
        {
            get
            {
                if (_babobbaStunnedImages == null)
                {
                    _babobbaStunnedImages = new Image[]
                    {
                        Properties.Resources.keen6_babobba_stunned1,
                        Properties.Resources.keen6_babobba_stunned2,
                        Properties.Resources.keen6_babobba_stunned3,
                        Properties.Resources.keen6_babobba_stunned4
                    };
                }
                return _babobbaStunnedImages;
            }
        }

        private static Image[] _babobbaSleepImages;

        public static Image[] BabobbaSleepImages
        {
            get
            {
                if (_babobbaSleepImages == null)
                {
                    _babobbaSleepImages = new Image[]
                    {
                        Properties.Resources.keen6_babobba_fall_asleep1,
                        Properties.Resources.keen6_babobba_fall_asleep2,
                        Properties.Resources.keen6_babobba_fall_asleep3,
                        Properties.Resources.keen6_babobba_fall_asleep4
                    };
                }
                return _babobbaSleepImages;
            }
        }

        private static Image _babobbaFallLeft;

        public static Image BabobbaFallLeft
        {
            get
            {
                if (_babobbaFallLeft == null)
                {
                    _babobbaFallLeft = Properties.Resources.keen6_babobba_fall_left;
                }
                return _babobbaFallLeft;
            }
        }

        private static Image _babobbaFallRight;

        public static Image BabobbaFallRight
        {
            get
            {
                if (_babobbaFallRight == null)
                {
                    _babobbaFallRight = Properties.Resources.keen6_babobba_fall_right;
                }
                return _babobbaFallRight;
            }
        }

        private static Image _babobbaJumpLeft;

        public static Image BabobbaJumpLeft
        {
            get
            {
                if (_babobbaJumpLeft == null)
                {
                    _babobbaJumpLeft = Properties.Resources.keen6_babobba_jump_left;
                }
                return _babobbaJumpLeft;
            }
        }

        private static Image _babobbaJumpRight;

        public static Image BabobbaJumpRight
        {
            get
            {
                if (_babobbaJumpRight == null)
                {
                    _babobbaJumpRight = Properties.Resources.keen6_babobba_jump_right;
                }
                return _babobbaJumpRight;
            }
        }

        private static Image _babobbaLandLeft;

        public static Image BabobbaLandLeft
        {
            get
            {
                if (_babobbaLandLeft == null)
                {
                    _babobbaLandLeft = Properties.Resources.keen6_babobba_land_left;
                }
                return _babobbaLandLeft;
            }
        }

        private static Image _babobbaLandRight;

        public static Image BabobbaLandRight
        {
            get
            {
                if (_babobbaLandRight == null)
                {
                    _babobbaLandRight = Properties.Resources.keen6_babobba_land_right;
                }
                return _babobbaLandRight;
            }
        }
        #endregion

        #region Keen 6 Bip Ship
        private static Image[] _bipShipTurnLeftImages;

        public static Image[] BipShipTurnLeftImages
        {
            get
            {
                if (_bipShipTurnLeftImages == null)
                {
                    _bipShipTurnLeftImages = new Image[]
                    {
                        Properties.Resources.keen6_bip_ship_turn_left1,
                        Properties.Resources.keen6_bip_ship_turn_left2,
                        Properties.Resources.keen6_bip_ship_turn_left3
                    };
                }
                return _bipShipTurnLeftImages;
            }
        }

        private static Image[] _bipShipTurnRightImages;

        public static Image[] BipShipTurnRightImages
        {
            get
            {
                if (_bipShipTurnRightImages == null)
                {
                    _bipShipTurnRightImages = new Image[]
                    {
                        Properties.Resources.keen6_bip_ship_turn_right1,
                        Properties.Resources.keen6_bip_ship_turn_right2,
                        Properties.Resources.keen6_bip_ship_turn_right3
                    };
                }
                return _bipShipTurnRightImages;
            }
        }

        private static Image[] _bipShipExplodeImages;

        public static Image[] BipShipExplodeImages
        {
            get
            {
                if (_bipShipExplodeImages == null)
                {
                    _bipShipExplodeImages = new Image[]
                    {
                        Properties.Resources.keen6_bip_ship_explosion1,
                        Properties.Resources.keen6_bip_ship_explosion2
                    };
                }
                return _bipShipExplodeImages;
            }
        }

        private static Image _bipShipLeft;

        public static Image BipShipLeft
        {
            get
            {
                if (_bipShipLeft == null)
                {
                    _bipShipLeft = Properties.Resources.keen6_bip_ship_left;
                }
                return _bipShipLeft;
            }
        }

        private static Image _bipShipRight;

        public static Image BipShipRight
        {
            get
            {
                if (_bipShipRight == null)
                {
                    _bipShipRight = Properties.Resources.keen6_bip_ship_right;
                }
                return _bipShipRight;
            }
        }

        private static Image _bipShipDestroyedLeft;

        public static Image BipShipDestroyedLeft
        {
            get
            {
                if (_bipShipDestroyedLeft == null)
                {
                    _bipShipDestroyedLeft = Properties.Resources.keen6_bip_ship_destroyed_left;
                }
                return _bipShipDestroyedLeft;
            }
        }

        private static Image _bipShipDestroyedRight;

        public static Image BipShipDestroyedRight
        {
            get
            {
                if (_bipShipDestroyedRight == null)
                {
                    _bipShipDestroyedRight = Properties.Resources.keen6_bip_ship_destroyed_right;
                }
                return _bipShipDestroyedRight;
            }
        }

        #endregion

        #region Keen 6 Bip

        private static Image[] _bipLeftImages;

        public static Image[] BipLeftImages
        {
            get
            {
                if (_bipLeftImages == null)
                {
                    _bipLeftImages = new Image[]
                    {
                        Properties.Resources.keen6_bip_left1,
                        Properties.Resources.keen6_bip_left2,
                        Properties.Resources.keen6_bip_left3,
                        Properties.Resources.keen6_bip_left4
                    };
                }
                return _bipLeftImages;
            }
        }

        private static Image[] _bipRightImages;

        public static Image[] BipRightImages
        {
            get
            {
                if (_bipRightImages == null)
                {
                    _bipRightImages = new Image[]
                    {
                        Properties.Resources.keen6_bip_right1,
                        Properties.Resources.keen6_bip_right2,
                        Properties.Resources.keen6_bip_right3,
                        Properties.Resources.keen6_bip_right4
                    };
                }
                return _bipRightImages;
            }
        }

        private static Image _bipLook;

        public static Image BipLook
        {
            get
            {
                if (_bipLook == null)
                {
                    _bipLook = Properties.Resources.keen6_bip_look;
                }
                return _bipLook;
            }
        }

        private static Image _bipSquashed;

        public static Image BipSquashed
        {
            get
            {
                if (_bipSquashed == null)
                {
                    _bipSquashed = Properties.Resources.keen6_bip_squashed;
                }
                return _bipSquashed;
            }
        }

        #endregion

        #region Keen 6 Bip Platform Operator

        private static Image _bipPlatformOperatorDown;

        public static Image BipPlatformOperatorDown
        {
            get
            {
                if (_bipPlatformOperatorDown == null)
                {
                    _bipPlatformOperatorDown = Properties.Resources.keen6_bip_platform_down;
                }
                return _bipPlatformOperatorDown;
            }
        }

        private static Image _bipPlatformOperatorUp;

        public static Image BipPlatformOperatorUp
        {
            get
            {
                if (_bipPlatformOperatorUp == null)
                {
                    _bipPlatformOperatorUp = Properties.Resources.keen6_bip_platform_up;
                }
                return _bipPlatformOperatorUp;
            }
        }

        private static Image _bipPlatformOperatorLeft;

        public static Image BipPlatformOperatorLeft
        {
            get
            {
                if (_bipPlatformOperatorLeft == null)
                {
                    _bipPlatformOperatorLeft = Properties.Resources.keen6_bip_platform_left;
                }
                return _bipPlatformOperatorLeft;
            }
        }

        private static Image _bipPlatformOperatorRight;

        public static Image BipPlatformOperatorRight
        {
            get
            {
                if (_bipPlatformOperatorRight == null)
                {
                    _bipPlatformOperatorRight = Properties.Resources.keen6_bip_platform_right;
                }
                return _bipPlatformOperatorRight;
            }
        }

        private static Image _bipPlatformOperatorUpLeft;

        public static Image BipPlatformOperatorUpLeft
        {
            get
            {
                if (_bipPlatformOperatorUpLeft == null)
                {
                    _bipPlatformOperatorUpLeft = Properties.Resources.keen6_bip_platform_up_left;
                }
                return _bipPlatformOperatorUpLeft;
            }
        }

        private static Image _bipPlatformOperatorUpRight;

        public static Image BipPlatformOperatorUpRight
        {
            get
            {
                if (_bipPlatformOperatorUpRight == null)
                {
                    _bipPlatformOperatorUpRight = Properties.Resources.keen6_bip_platform_up_right;
                }
                return _bipPlatformOperatorUpRight;
            }
        }

        private static Image _bipPlatformOperatorDownLeft;

        public static Image BipPlatformOperatorDownLeft
        {
            get
            {
                if (_bipPlatformOperatorDownLeft == null)
                {
                    _bipPlatformOperatorDownLeft = Properties.Resources.keen6_bip_platform_down_left;
                }
                return _bipPlatformOperatorDownLeft;
            }
        }

        private static Image _bipPlatformOperatorDownRight;

        public static Image BipPlatformOperatorDownRight
        {
            get
            {
                if (_bipPlatformOperatorDownRight == null)
                {
                    _bipPlatformOperatorDownRight = Properties.Resources.keen6_bip_platform_down_right;
                }
                return _bipPlatformOperatorDownRight;
            }
        }

        #endregion

        #region Keen 6 Blooglet Red

        private static Image[] _bloogletRedRightImages;

        public static Image[] BloogletRedRightImages
        {
            get
            {
                if (_bloogletRedRightImages == null)
                {
                    _bloogletRedRightImages = new Image[]
                    {
                        Properties.Resources.keen6_blooglet_red_right1,
                        Properties.Resources.keen6_blooglet_red_right2,
                        Properties.Resources.keen6_blooglet_red_right3,
                        Properties.Resources.keen6_blooglet_red_right4
                    };
                }
                return _bloogletRedRightImages;
            }
        }

        private static Image[] _bloogletRedLeftImages;

        public static Image[] BloogletRedLeftImages
        {
            get
            {
                if (_bloogletRedLeftImages == null)
                {
                    _bloogletRedLeftImages = new Image[]
                    {
                        Properties.Resources.keen6_blooglet_red_left1,
                        Properties.Resources.keen6_blooglet_red_left2,
                        Properties.Resources.keen6_blooglet_red_left3,
                        Properties.Resources.keen6_blooglet_red_left4
                    };
                }
                return _bloogletRedLeftImages;
            }
        }

        private static Image[] _bloogletRedStunnedImages;

        public static Image[] BloogletRedStunnedImages
        {
            get
            {
                if (_bloogletRedStunnedImages == null)
                {
                    _bloogletRedStunnedImages = new Image[]
                    {
                        Properties.Resources.keen6_blooglet_red_stunned1,
                        Properties.Resources.keen6_blooglet_red_stunned2,
                        Properties.Resources.keen6_blooglet_red_stunned3,
                        Properties.Resources.keen6_blooglet_red_stunned4
                    };
                }
                return _bloogletRedStunnedImages;
            }
        }

        #endregion

        #region Keen 6 Blooglet Blue

        private static Image[] _bloogletBlueRightImages;

        public static Image[] BloogletBlueRightImages
        {
            get
            {
                if (_bloogletBlueRightImages == null)
                {
                    _bloogletBlueRightImages = new Image[]
                    {
                        Properties.Resources.keen6_blooglet_blue_right1,
                        Properties.Resources.keen6_blooglet_blue_right2,
                        Properties.Resources.keen6_blooglet_blue_right3,
                        Properties.Resources.keen6_blooglet_blue_right4
                    };
                }
                return _bloogletBlueRightImages;
            }
        }

        private static Image[] _bloogletBlueLeftImages;

        public static Image[] BloogletBlueLeftImages
        {
            get
            {
                if (_bloogletBlueLeftImages == null)
                {
                    _bloogletBlueLeftImages = new Image[]
                    {
                        Properties.Resources.keen6_blooglet_blue_left1,
                        Properties.Resources.keen6_blooglet_blue_left2,
                        Properties.Resources.keen6_blooglet_blue_left3,
                        Properties.Resources.keen6_blooglet_blue_left4
                    };
                }
                return _bloogletBlueLeftImages;
            }
        }

        private static Image[] _bloogletBlueStunnedImages;

        public static Image[] BloogletBlueStunnedImages
        {
            get
            {
                if (_bloogletBlueStunnedImages == null)
                {
                    _bloogletBlueStunnedImages = new Image[]
                    {
                        Properties.Resources.keen6_blooglet_blue_stunned1,
                        Properties.Resources.keen6_blooglet_blue_stunned2,
                        Properties.Resources.keen6_blooglet_blue_stunned3,
                        Properties.Resources.keen6_blooglet_blue_stunned4
                    };
                }
                return _bloogletBlueStunnedImages;
            }
        }

        #endregion

        #region Keen 6 Blooglet Green

        private static Image[] _bloogletGreenRightImages;

        public static Image[] BloogletGreenRightImages
        {
            get
            {
                if (_bloogletGreenRightImages == null)
                {
                    _bloogletGreenRightImages = new Image[]
                    {
                        Properties.Resources.keen6_blooglet_green_right1,
                        Properties.Resources.keen6_blooglet_green_right2,
                        Properties.Resources.keen6_blooglet_green_right3,
                        Properties.Resources.keen6_blooglet_green_right4
                    };
                }
                return _bloogletGreenRightImages;
            }
        }

        private static Image[] _bloogletGreenLeftImages;

        public static Image[] BloogletGreenLeftImages
        {
            get
            {
                if (_bloogletGreenLeftImages == null)
                {
                    _bloogletGreenLeftImages = new Image[]
                    {
                        Properties.Resources.keen6_blooglet_green_left1,
                        Properties.Resources.keen6_blooglet_green_left2,
                        Properties.Resources.keen6_blooglet_green_left3,
                        Properties.Resources.keen6_blooglet_green_left4
                    };
                }
                return _bloogletGreenLeftImages;
            }
        }

        private static Image[] _bloogletGreenStunnedImages;

        public static Image[] BloogletGreenStunnedImages
        {
            get
            {
                if (_bloogletGreenStunnedImages == null)
                {
                    _bloogletGreenStunnedImages = new Image[]
                    {
                        Properties.Resources.keen6_blooglet_green_stunned1,
                        Properties.Resources.keen6_blooglet_green_stunned2,
                        Properties.Resources.keen6_blooglet_green_stunned3,
                        Properties.Resources.keen6_blooglet_green_stunned4
                    };
                }
                return _bloogletGreenStunnedImages;
            }
        }

        #endregion

        #region Keen 6 Blooglet Yellow

        private static Image[] _bloogletYellowRightImages;

        public static Image[] BloogletYellowRightImages
        {
            get
            {
                if (_bloogletYellowRightImages == null)
                {
                    _bloogletYellowRightImages = new Image[]
                    {
                        Properties.Resources.keen6_blooglet_yellow_right1,
                        Properties.Resources.keen6_blooglet_yellow_right2,
                        Properties.Resources.keen6_blooglet_yellow_right3,
                        Properties.Resources.keen6_blooglet_yellow_right4
                    };
                }
                return _bloogletYellowRightImages;
            }
        }

        private static Image[] _bloogletYellowLeftImages;

        public static Image[] BloogletYellowLeftImages
        {
            get
            {
                if (_bloogletYellowLeftImages == null)
                {
                    _bloogletYellowLeftImages = new Image[]
                    {
                        Properties.Resources.keen6_blooglet_yellow_left1,
                        Properties.Resources.keen6_blooglet_yellow_left2,
                        Properties.Resources.keen6_blooglet_yellow_left3,
                        Properties.Resources.keen6_blooglet_yellow_left4
                    };
                }
                return _bloogletYellowLeftImages;
            }
        }

        private static Image[] _bloogletYellowStunnedImages;

        public static Image[] BloogletYellowStunnedImages
        {
            get
            {
                if (_bloogletYellowStunnedImages == null)
                {
                    _bloogletYellowStunnedImages = new Image[]
                    {
                        Properties.Resources.keen6_blooglet_yellow_stunned1,
                        Properties.Resources.keen6_blooglet_yellow_stunned2,
                        Properties.Resources.keen6_blooglet_yellow_stunned3,
                        Properties.Resources.keen6_blooglet_yellow_stunned4
                    };
                }
                return _bloogletYellowStunnedImages;
            }
        }

        #endregion

        #region Keen 6 Bloog

        private static Image[] _bloogWalkLeftImages;

        public static Image[] BloogWalkLeftImages
        {
            get
            {
                if (_bloogWalkLeftImages == null)
                {
                    _bloogWalkLeftImages = new Image[]
                    {
                        Properties.Resources.keen6_bloog_left1,
                        Properties.Resources.keen6_bloog_left2,
                        Properties.Resources.keen6_bloog_left3,
                        Properties.Resources.keen6_bloog_left4
                    };
                }
                return _bloogWalkLeftImages;
            }
        }

        private static Image[] _bloogWalkRightImages;

        public static Image[] BloogWalkRightImages
        {
            get
            {
                if (_bloogWalkRightImages == null)
                {
                    _bloogWalkRightImages = new Image[]
                    {
                        Properties.Resources.keen6_bloog_right1,
                        Properties.Resources.keen6_bloog_right2,
                        Properties.Resources.keen6_bloog_right3,
                        Properties.Resources.keen6_bloog_right4
                    };
                }
                return _bloogWalkRightImages;
            }
        }

        private static Image[] _bloogStunnedImages;

        public static Image[] BloogStunnedImages
        {
            get
            {
                if (_bloogStunnedImages == null)
                {
                    _bloogStunnedImages = new Image[]
                    {
                        Properties.Resources.keen6_bloog_stunned1,
                        Properties.Resources.keen6_bloog_stunned2,
                        Properties.Resources.keen6_bloog_stunned3,
                        Properties.Resources.keen6_bloog_stunned4
                    };
                }
                return _bloogStunnedImages;
            }
        }

        #endregion

        #region Keen 6 Blooguard

        private static Image[] _blooguardWalkLeftImages;

        public static Image[] BlooguardWalkLeftImages
        {
            get
            {
                if (_blooguardWalkLeftImages == null)
                {
                    _blooguardWalkLeftImages = new Image[]
                    {
                        Properties.Resources.keen6_blooguard_left1,
                        Properties.Resources.keen6_blooguard_left2,
                        Properties.Resources.keen6_blooguard_left3,
                        Properties.Resources.keen6_blooguard_left4
                    };
                }
                return _blooguardWalkLeftImages;
            }
        }

        private static Image[] _blooguardWalkRightImages;

        public static Image[] BlooguardWalkRightImages
        {
            get
            {
                if (_blooguardWalkRightImages == null)
                {
                    _blooguardWalkRightImages = new Image[]
                    {
                        Properties.Resources.keen6_blooguard_right1,
                        Properties.Resources.keen6_blooguard_right2,
                        Properties.Resources.keen6_blooguard_right3,
                        Properties.Resources.keen6_blooguard_right4
                    };
                }
                return _blooguardWalkRightImages;
            }
        }

        private static Image[] _blooguardStunnedImages;

        public static Image[] BlooguardStunnedImages
        {
            get
            {
                if (_blooguardStunnedImages == null)
                {
                    _blooguardStunnedImages = new Image[]
                    {
                        Properties.Resources.keen6_blooguard_stunned1,
                        Properties.Resources.keen6_blooguard_stunned2,
                        Properties.Resources.keen6_blooguard_stunned3,
                        Properties.Resources.keen6_blooguard_stunned4
                    };
                }
                return _blooguardStunnedImages;
            }
        }


        private static Image[] _blooguardSmashLeftImages;

        public static Image[] BlooguardSmashLeftImages
        {
            get
            {
                if (_blooguardSmashLeftImages == null)
                {
                    _blooguardSmashLeftImages = new Image[]
                    {
                        Properties.Resources.keen6_blooguard_smash_left1,
                        Properties.Resources.keen6_blooguard_smash_left2,
                        Properties.Resources.keen6_blooguard_smash_left3
                    };
                }
                return _blooguardSmashLeftImages;
            }
        }

        private static Image[] _blooguardSmashRightImages;

        public static Image[] BlooguardSmashRightImages
        {
            get
            {
                if (_blooguardSmashRightImages == null)
                {
                    _blooguardSmashRightImages = new Image[]
                    {
                        Properties.Resources.keen6_blooguard_smash_right1,
                        Properties.Resources.keen6_blooguard_smash_right2,
                        Properties.Resources.keen6_blooguard_smash_right3
                    };
                }
                return _blooguardSmashRightImages;
            }
        }

        #endregion

        #region Keen 6 Bobba

        private static Image[] _bobbaFireBallImages;

        public static Image[] BobbaFireBallImages
        {
            get
            {
                if (_bobbaFireBallImages == null)
                {
                    _bobbaFireBallImages = new Image[]
                    {
                        Properties.Resources.keen6_bobba_fireball1,
                        Properties.Resources.keen6_bobba_fireball2,
                        Properties.Resources.keen6_bobba_fireball3,
                        Properties.Resources.keen6_bobba_fireball4
                    };
                }
                return _bobbaFireBallImages;
            }
        }

        private static Image _bobbaFallLeft;

        public static Image BobbaFallLeft
        {
            get
            {
                if (_bobbaFallLeft == null)
                {
                    _bobbaFallLeft = Properties.Resources.keen6_bobba_fall_left;
                }
                return _bobbaFallLeft;
            }
        }

        private static Image _bobbaFallRight;

        public static Image BobbaFallRight
        {
            get
            {
                if (_bobbaFallRight == null)
                {
                    _bobbaFallRight = Properties.Resources.keen6_bobba_fall_right;
                }
                return _bobbaFallRight;
            }
        }

        private static Image _bobbaJumpLeft;

        public static Image BobbaJumpLeft
        {
            get
            {
                if (_bobbaJumpLeft == null)
                {
                    _bobbaJumpLeft = Properties.Resources.keen6_bobba_jump_left;
                }
                return _bobbaJumpLeft;
            }
        }

        private static Image _bobbaJumpRight;

        public static Image BobbaJumpRight
        {
            get
            {
                if (_bobbaJumpRight == null)
                {
                    _bobbaJumpRight = Properties.Resources.keen6_bobba_jump_right;
                }
                return _bobbaJumpRight;
            }
        }

        private static Image _bobbaLandLeft;

        public static Image BobbaLandLeft
        {
            get
            {
                if (_bobbaLandLeft == null)
                {
                    _bobbaLandLeft = Properties.Resources.keen6_bobba_land_left;
                }
                return _bobbaLandLeft;
            }
        }

        private static Image _bobbaLandRight;

        public static Image BobbaLandRight
        {
            get
            {
                if (_bobbaLandRight == null)
                {
                    _bobbaLandRight = Properties.Resources.keen6_bobba_land_right;
                }
                return _bobbaLandRight;
            }
        }

        #endregion

        #region Keen 6 Gix

        private static Image[] _gixMoveLeftImages;

        public static Image[] GixMoveLeftImages
        {
            get
            {
                if (_gixMoveLeftImages == null)
                {
                    _gixMoveLeftImages = new Image[] {
                        Properties.Resources.keen6_gix_left1,
                        Properties.Resources.keen6_gix_left2,
                        Properties.Resources.keen6_gix_left3
                    };
                }
                return _gixMoveLeftImages;
            }
        }

        private static Image[] _gixMoveRightImages;

        public static Image[] GixMoveRightImages
        {
            get
            {
                if (_gixMoveRightImages == null)
                {
                    _gixMoveRightImages = new Image[] {
                        Properties.Resources.keen6_gix_right1,
                        Properties.Resources.keen6_gix_right2,
                        Properties.Resources.keen6_gix_right3
                    };
                }
                return _gixMoveRightImages;
            }
        }

        private static Image[] _gixSlideLeftImages;

        public static Image[] GixSlideLeftImages
        {
            get
            {
                if (_gixSlideLeftImages == null)
                {
                    _gixSlideLeftImages = new Image[] {
                        Properties.Resources.keen6_gix_slide_left1,
                        Properties.Resources.keen6_gix_slide_left2
                    };
                }
                return _gixSlideLeftImages;
            }
        }

        private static Image[] _gixSlideRightImages;

        public static Image[] GixSlideRightImages
        {
            get
            {
                if (_gixSlideRightImages == null)
                {
                    _gixSlideRightImages = new Image[] {
                        Properties.Resources.keen6_gix_slide_right1,
                        Properties.Resources.keen6_gix_slide_right2
                    };
                }
                return _gixSlideRightImages;
            }
        }

        private static Image _gixJumpLeft;

        public static Image GixJumpLeft
        {
            get
            {
                if (_gixJumpLeft == null)
                {
                    _gixJumpLeft = Properties.Resources.keen6_gix_jump_left;
                }
                return _gixJumpLeft;
            }
        }

        private static Image _gixJumpRight;

        public static Image GixJumpRight
        {
            get
            {
                if (_gixJumpRight == null)
                {
                    _gixJumpRight = Properties.Resources.keen6_gix_jump_right;
                }
                return _gixJumpRight;
            }
        }

        #endregion

        #region Keen 6 Flect

        private static Image[] _flectWalkLeftImages;

        public static Image[] FlectWalkLeftImages
        {
            get
            {
                if (_flectWalkLeftImages == null)
                {
                    _flectWalkLeftImages = new Image[]
                    {
                        Properties.Resources.keen6_flect_left1,
                        Properties.Resources.keen6_flect_left2,
                        Properties.Resources.keen6_flect_left3,
                        Properties.Resources.keen6_flect_left4,
                        Properties.Resources.keen6_flect_left5
                    };
                }
                return _flectWalkLeftImages;
            }
        }


        private static Image[] _flectWalkRightImages;

        public static Image[] FlectWalkRightImages
        {
            get
            {
                if (_flectWalkRightImages == null)
                {
                    _flectWalkRightImages = new Image[]
                    {
                        Properties.Resources.keen6_flect_right1,
                        Properties.Resources.keen6_flect_right2,
                        Properties.Resources.keen6_flect_right3,
                        Properties.Resources.keen6_flect_right4,
                        Properties.Resources.keen6_flect_right5
                    };
                }
                return _flectWalkRightImages;
            }
        }

        private static Image[] _flectStunnedImages;

        public static Image[] FlectStunnedImages
        {
            get
            {
                if (_flectStunnedImages == null)
                {
                    _flectStunnedImages = new Image[]
                    {
                        Properties.Resources.keen6_flect_stunned1,
                        Properties.Resources.keen6_flect_stunned2,
                        Properties.Resources.keen6_flect_stunned3,
                        Properties.Resources.keen6_flect_stunned4
                    };
                }
                return _flectStunnedImages;
            }
        }

        private static Image _flectLook;

        public static Image FlectLook
        {
            get
            {
                if (_flectLook == null)
                {
                    _flectLook = Properties.Resources.keen6_flect_look;
                }
                return _flectLook;
            }
        }

        #endregion

        #region Keen 6 Nospike

        private static Image[] _nospikePatrolLeftImages;

        public static Image[] NospikePatrolLeftImages
        {
            get
            {
                if (_nospikePatrolLeftImages == null)
                {
                    _nospikePatrolLeftImages = new Image[]
                    {
                        Properties.Resources.keen6_nospike_patrol_left1,
                        Properties.Resources.keen6_nospike_patrol_left2,
                        Properties.Resources.keen6_nospike_patrol_left3,
                        Properties.Resources.keen6_nospike_patrol_left4
                    };
                }
                return _nospikePatrolLeftImages;
            }
        }

        private static Image[] _nospikePatrolRightImages;

        public static Image[] NospikePatrolRightImages
        {
            get
            {
                if (_nospikePatrolRightImages == null)
                {
                    _nospikePatrolRightImages = new Image[]
                    {
                        Properties.Resources.keen6_nospike_patrol_right1,
                        Properties.Resources.keen6_nospike_patrol_right2,
                        Properties.Resources.keen6_nospike_patrol_right3,
                        Properties.Resources.keen6_nospike_patrol_right4
                    };
                }
                return _nospikePatrolRightImages;
            }
        }


        private static Image[] _nospikeChargeLeftImages;

        public static Image[] NospikeChargeLeftImages
        {
            get
            {
                if (_nospikeChargeLeftImages == null)
                {
                    _nospikeChargeLeftImages = new Image[]
                    {
                        Properties.Resources.keen6_nospike_charge_left1,
                        Properties.Resources.keen6_nospike_charge_left2,
                        Properties.Resources.keen6_nospike_charge_left3,
                        Properties.Resources.keen6_nospike_charge_left4
                    };
                }
                return _nospikeChargeLeftImages;
            }
        }

        private static Image[] _nospikeChargeRightImages;

        public static Image[] NospikeChargeRightImages
        {
            get
            {
                if (_nospikeChargeRightImages == null)
                {
                    _nospikeChargeRightImages = new Image[]
                    {
                        Properties.Resources.keen6_nospike_charge_right1,
                        Properties.Resources.keen6_nospike_charge_right2,
                        Properties.Resources.keen6_nospike_charge_right3,
                        Properties.Resources.keen6_nospike_charge_right4
                    };
                }
                return _nospikeChargeRightImages;
            }
        }

        private static Image[] _nospikeStunnedImages;

        public static Image[] NospikeStunnedImages
        {
            get
            {
                if (_nospikeStunnedImages == null)
                {
                    _nospikeStunnedImages = new Image[]{
                        Properties.Resources.keen6_nospike_stunned1,
                        Properties.Resources.keen6_nospike_stunned2,
                        Properties.Resources.keen6_nospike_stunned3,
                        Properties.Resources.keen6_nospike_stunned4
                    };
                }
                return _nospikeStunnedImages;
            }
        }

        private static Image _nospikeLook;

        public static Image NospikeLook
        {
            get
            {
                if (_nospikeLook == null)
                {
                    _nospikeLook = Properties.Resources.keen6_nospike_look;
                }
                return _nospikeLook;
            }
        }

        #endregion

        #region Keen 6 Nospike Question Mark

        private static Image _nospikeQuestionMark;

        public static Image NospikeQuestionMark
        {
            get
            {
                if (_nospikeQuestionMark == null)
                {
                    _nospikeQuestionMark = Properties.Resources.keen6_nospike_confused;
                }
                return _nospikeQuestionMark;
            }
        }

        #endregion

        #region Keen 6 Ceilick

        private static Image[] _ceilickAttackImages;

        public static Image[] CeilickAttackImages
        {
            get
            {
                if (_ceilickAttackImages == null)
                {
                    _ceilickAttackImages = new Image[]{
                        Properties.Resources.keen6_ceilick_tongue_attack1,
                        Properties.Resources.keen6_ceilick_tongue_attack2,
                        Properties.Resources.keen6_ceilick_tongue_attack3,
                        Properties.Resources.keen6_ceilick_tongue_attack4
                    };
                }
                return _ceilickAttackImages;
            }
        }


        private static Image[] _ceilickPeakImages;

        public static Image[] CeilickPeakImages
        {
            get
            {
                if (_ceilickPeakImages == null)
                {
                    _ceilickPeakImages = new Image[]{
                        Properties.Resources.keen6_ceilick_peak_head1,
                        Properties.Resources.keen6_ceilick_peak_head2,
                        Properties.Resources.keen6_ceilick_peak_head3,
                        Properties.Resources.keen6_ceilick_peak_head4,
                        Properties.Resources.keen6_ceilick_peak_head5,
                        Properties.Resources.keen6_ceilick_peak_head6,
                        Properties.Resources.keen6_ceilick_peak_head7
                    };
                }
                return _ceilickPeakImages;
            }
        }

        private static Image[] _ceilickStunnedImages;

        public static Image[] CeilickStunnedImages
        {
            get
            {
                if (_ceilickStunnedImages == null)
                {
                    _ceilickStunnedImages = new Image[]{
                        Properties.Resources.keen6_ceilick_stunned1,
                        Properties.Resources.keen6_ceilick_stunned2,
                        Properties.Resources.keen6_ceilick_stunned3,
                        Properties.Resources.keen6_ceilick_stunned4
                    };
                }
                return _ceilickStunnedImages;
            }
        }

        private static Image _ceilickTongueWaiting;

        public static Image CeilickTongueWaiting
        {
            get
            {
                if (_ceilickTongueWaiting == null)
                {
                    _ceilickTongueWaiting = Properties.Resources.keen6_ceilick_tongue_waiting;
                }
                return _ceilickTongueWaiting;
            }
        }

        #endregion

        #region Keen 6 Blorb
        private static Image[] _blorbImages;

        public static Image[] BlorbImages
        {
            get
            {
                if (_blorbImages == null)
                {
                    _blorbImages = new Image[]
                    {
                        Properties.Resources.keen6_blorb1,
                        Properties.Resources.keen6_blorb2
                    };
                }
                return _blorbImages;
            }
        }
        #endregion

        #region Keen 6 Orbatrix

        private static Image[] _orbatrixLookImages;

        public static Image[] OrbatrixLookImages
        {
            get
            {
                if (_orbatrixLookImages == null)
                {
                    _orbatrixLookImages = new Image[]
                    {
                        Properties.Resources.keen6_orbatrix_look1,
                        Properties.Resources.keen6_orbatrix_look2,
                        Properties.Resources.keen6_orbatrix_look3,
                        Properties.Resources.keen6_orbatrix_look4,
                    };
                }
                return _orbatrixLookImages;
            }
        }

        private static Image[] _orbatrixLookLeftImages;

        public static Image[] OrbatrixLookLeftImages
        {
            get
            {
                if (_orbatrixLookLeftImages == null)
                {
                    _orbatrixLookLeftImages = new Image[]
                    {
                        Properties.Resources.keen6_orbatrix_look_left1,
                        Properties.Resources.keen6_orbatrix_look_left2
                    };
                }
                return _orbatrixLookLeftImages;
            }
        }

        private static Image[] _orbatrixLookRightImages;

        public static Image[] OrbatrixLookRightImages
        {
            get
            {
                if (_orbatrixLookRightImages == null)
                {
                    _orbatrixLookRightImages = new Image[]
                    {
                        Properties.Resources.keen6_orbatrix_look_right1,
                        Properties.Resources.keen6_orbatrix_look_right2
                    };
                }
                return _orbatrixLookRightImages;
            }
        }

        private static Image[] _orbatrixAttackImages;

        public static Image[] OrbatrixAttackImages
        {
            get
            {
                if (_orbatrixAttackImages == null)
                {
                    _orbatrixAttackImages = new Image[]
                    {
                        Properties.Resources.keen6_orbatrix_attack1,
                        Properties.Resources.keen6_orbatrix_attack2,
                        Properties.Resources.keen6_orbatrix_attack3,
                        Properties.Resources.keen6_orbatrix_attack4,
                    };
                }
                return _orbatrixAttackImages;
            }
        }

        private static Image _orbatrixClose;

        public static Image OrbatrixClose
        {
            get
            {
                if (_orbatrixClose == null)
                {
                    _orbatrixClose = Properties.Resources.keen6_orbatrix_close;
                }
                return _orbatrixClose;
            }
        }

        #endregion

        #region Keen 6 Fleex

        private static Image[] _fleexLookImages;

        public static Image[] FleexLookImages
        {
            get
            {
                if (_fleexLookImages == null)
                {
                    _fleexLookImages = new Image[]
                    {
                        Properties.Resources.keen6_fleex_look1,
                        Properties.Resources.keen6_fleex_look2
                    };
                }
                return _fleexLookImages;
            }
        }


        private static Image[] _fleexRightImages;

        public static Image[] FleexRightImages
        {
            get
            {
                if (_fleexRightImages == null)
                {
                    _fleexRightImages = new Image[]
                    {
                        Properties.Resources.keen6_fleex_right1,
                        Properties.Resources.keen6_fleex_right2
                    };
                }
                return _fleexRightImages;
            }
        }


        private static Image[] _fleexLeftImages;

        public static Image[] FleexLeftImages
        {
            get
            {
                if (_fleexLeftImages == null)
                {
                    _fleexLeftImages = new Image[]
                    {
                        Properties.Resources.keen6_fleex_left1,
                        Properties.Resources.keen6_fleex_left2
                    };
                }
                return _fleexLeftImages;
            }
        }


        private static Image[] _fleexStunnedImages;

        public static Image[] FleexStunnedImages
        {
            get
            {
                if (_fleexStunnedImages == null)
                {
                    _fleexStunnedImages = new Image[]
                    {
                        Properties.Resources.keen6_fleex_stunned1,
                        Properties.Resources.keen6_fleex_stunned2,
                        Properties.Resources.keen6_fleex_stunned3,
                        Properties.Resources.keen6_fleex_stunned4
                    };
                }
                return _fleexStunnedImages;
            }
        }

        #endregion
        #endregion

        #endregion

        #region projectiles and explosions

        private static Image[] _keen5TeleporterLightningImages;

        public static Image[] Keen5TeleporterLightningImages
        {
            get
            {
                if (_keen5TeleporterLightningImages == null)
                {
                    _keen5TeleporterLightningImages = new Image[]
                    {
                        Properties.Resources.keen5_teleporter_electricity1,
                        Properties.Resources.keen5_teleporter_electricity2,
                    };
                }
                return _keen5TeleporterLightningImages;
            }
        }

        private static Image[] _rpgExplosionImages;

        public static Image[] RPGExplosionSprites
        {
            get
            {
                if (_rpgExplosionImages == null)
                {
                    _rpgExplosionImages = new Image[]
                    {
                        Properties.Resources.keen_stun_shot_hit1,
                        Properties.Resources.keen_stun_shot_hit1,
                        Properties.Resources.keen_stun_shot_hit1,
                        Properties.Resources.keen_stun_shot_hit2,
                    };
                }
                return _rpgExplosionImages;
            }
        }

        #region Keen Weapon Projectiles

        #region BFG Projectile

        private static Image[] _bfgProjectileShotImages;

        public static Image[] BFGProjectileShotImages
        {
            get
            {
                if (_bfgProjectileShotImages == null)
                {
                    _bfgProjectileShotImages = new Image[]
                    {
                        Properties.Resources.BFG_shot1,
                        Properties.Resources.BFG_shot2,
                        Properties.Resources.BFG_shot3,
                        Properties.Resources.BFG_shot4
                    };
                }
                return _bfgProjectileShotImages;
            }
        }

        #endregion

        #region Biome Projectile

        private static Image _biomeProjectileKeen4Cave;

        public static Image BiomeProjectileKeen4Cave
        {
            get
            {
                if (_biomeProjectileKeen4Cave == null)
                {
                    _biomeProjectileKeen4Cave = Keen4CaveFloorMiddle;
                }
                return _biomeProjectileKeen4Cave;
            }
        }

        private static Image _biomeProjectileKeen4Forest;

        public static Image BiomeProjectileKeen4Forest
        {
            get
            {
                if (_biomeProjectileKeen4Forest == null)
                {
                    _biomeProjectileKeen4Forest = Keen4ForestFloorMiddle;
                }
                return _biomeProjectileKeen4Forest;
            }
        }

        private static Image _biomeProjectileKeen4Mirage;

        public static Image BiomeProjectileKeen4Mirage
        {
            get
            {
                if (_biomeProjectileKeen4Mirage == null)
                {
                    _biomeProjectileKeen4Mirage = Keen4MirageFloorMiddle;
                }
                return _biomeProjectileKeen4Mirage;
            }
        }

        private static Image _biomeProjectileKeen4Pyramid;

        public static Image BiomeProjectileKeen4Pyramid
        {
            get
            {
                if (_biomeProjectileKeen4Pyramid == null)
                {
                    _biomeProjectileKeen4Pyramid = Keen4PyramidFloorMiddle;
                }
                return _biomeProjectileKeen4Pyramid;
            }
        }

        private static Image _biomeProjectileKeen5Black;

        public static Image BiomeProjectileKeen5Black
        {
            get
            {
                if (_biomeProjectileKeen5Black == null)
                {
                    _biomeProjectileKeen5Black = Keen5BlackFloorMiddle;
                }
                return _biomeProjectileKeen5Black;
            }
        }

        private static Image _biomeProjectileKeen5Green;

        public static Image BiomeProjectileKeen5Green
        {
            get
            {
                if (_biomeProjectileKeen5Green == null)
                {
                    _biomeProjectileKeen5Green = Keen5GreenFloorMiddle;
                }
                return _biomeProjectileKeen5Green;
            }
        }

        private static Image _biomeProjectileKeen5Red;

        public static Image BiomeProjectileKeen5Red
        {
            get
            {
                if (_biomeProjectileKeen5Red == null)
                {
                    _biomeProjectileKeen5Red = Keen5RedFloorMiddle;
                }
                return _biomeProjectileKeen5Red;
            }
        }

        private static Image _biomeProjectileKeen6Forest;

        public static Image BiomeProjectileKeen6Forest
        {
            get
            {
                if (_biomeProjectileKeen6Forest == null)
                {
                    _biomeProjectileKeen6Forest = Keen6ForestFloorMiddle;
                }
                return _biomeProjectileKeen6Forest;
            }
        }

        private static Image _biomeProjectileKeen6Industrial;

        public static Image BiomeProjectileKeen6Industrial
        {
            get
            {
                if (_biomeProjectileKeen6Industrial == null)
                {
                    _biomeProjectileKeen6Industrial = Keen6IndustrialFloorMiddle;
                }
                return _biomeProjectileKeen6Industrial;
            }
        }

        private static Image _biomeProjectileKeen6Dome;

        public static Image BiomeProjectileKeen6Dome
        {
            get
            {
                if (_biomeProjectileKeen6Dome == null)
                {
                    _biomeProjectileKeen6Dome = Keen6DomeFloorMiddle;
                }
                return _biomeProjectileKeen6Dome;
            }
        }

        private static Image _biomeProjectileKeen6Final;

        public static Image BiomeProjectileKeen6Final
        {
            get
            {
                if (_biomeProjectileKeen6Final == null)
                {
                    _biomeProjectileKeen6Final = Keen6EyeballPlatform;
                }
                return _biomeProjectileKeen6Final;
            }
        }

        #endregion

        #region Keen RPG Shot

        private static Image[] _keenRPGShotRightImages;

        public static Image[] KeenRPGShotRightImages
        {
            get
            {
                if (_keenRPGShotRightImages == null)
                {
                    _keenRPGShotRightImages = new Image[]
                    {
                        Properties.Resources.neural_stunner_rpg1,
                        Properties.Resources.neural_stunner_rpg2
                    };
                }
                return _keenRPGShotRightImages;
            }
        }

        private static Image[] _keenRPGShotLeftImages;

        public static Image[] KeenRPGShotLeftImages
        {
            get
            {
                if (_keenRPGShotLeftImages == null)
                {
                    _keenRPGShotLeftImages = new Image[]
                    {
                        Properties.Resources.neural_stunner_rpg1_left,
                        Properties.Resources.neural_stunner_rpg2_left
                    };
                }
                return _keenRPGShotLeftImages;
            }
        }

        private static Image[] _keenRPGShotUpImages;

        public static Image[] KeenRPGShotUpImages
        {
            get
            {
                if (_keenRPGShotUpImages == null)
                {
                    _keenRPGShotUpImages = new Image[]
                    {
                        Properties.Resources.neural_stunner_rpg1_up,
                        Properties.Resources.neural_stunner_rpg2_up
                    };
                }
                return _keenRPGShotUpImages;
            }
        }

        private static Image[] _keenRPGShotDownImages;

        public static Image[] KeenRPGShotDownImages
        {
            get
            {
                if (_keenRPGShotDownImages == null)
                {
                    _keenRPGShotDownImages = new Image[]
                    {
                        Properties.Resources.neural_stunner_rpg1_down,
                        Properties.Resources.neural_stunner_rpg2_down
                    };
                }
                return _keenRPGShotDownImages;
            }
        }

        #endregion

        #region Keen Stun Shot

        private static Image[] _keenStunShotImages;

        public static Image[] KeenStunShotImages
        {
            get
            {
                if (_keenStunShotImages == null)
                {
                    _keenStunShotImages = new Image[]
                    {
                        Properties.Resources.keen_stun_shot1,
                        Properties.Resources.keen_stun_shot2,
                        Properties.Resources.keen_stun_shot3,
                        Properties.Resources.keen_stun_shot4
                    };
                }
                return _keenStunShotImages;
            }
        }

        private static Image[] _keenStunShotHitImages;

        public static Image[] KeenStunShotHitImages
        {
            get
            {
                if (_keenStunShotHitImages == null)
                {
                    _keenStunShotHitImages = new Image[]
                    {
                        Properties.Resources.keen_stun_shot_hit1,
                        Properties.Resources.keen_stun_shot_hit2
                    };
                }
                return _keenStunShotHitImages;
            }
        }

        #endregion

        #region Snake Gun Shot

        private static Image[] _snakeGunShotHorizontalImages;

        public static Image[] SnakeGunShotHorizontalImages
        {
            get
            {
                if (_snakeGunShotHorizontalImages == null)
                {
                    _snakeGunShotHorizontalImages = new Image[]
                    {
                        Properties.Resources.snake_gun_shot_horizontal1,
                        Properties.Resources.snake_gun_shot_horizontal2,
                        Properties.Resources.snake_gun_shot_horizontal3,
                        Properties.Resources.snake_gun_shot_horizontal4
                    };
                }
                return _snakeGunShotHorizontalImages;
            }
        }

        private static Image[] _snakeGunShotVerticalImages;

        public static Image[] SnakeGunShotVerticalImages
        {
            get
            {
                if (_snakeGunShotVerticalImages == null)
                {
                    _snakeGunShotVerticalImages = new Image[]
                    {
                        Properties.Resources.snake_gun_shot_vertical1,
                        Properties.Resources.snake_gun_shot_vertical2,
                        Properties.Resources.snake_gun_shot_vertical3,
                        Properties.Resources.snake_gun_shot_vertical4
                    };
                }
                return _snakeGunShotVerticalImages;
            }
        }

        #endregion

        #endregion

        #region Keen 4 Projectiles

        #region Berkeloid Fire

        private static Image[] _berkeloidFireHitImages;

        public static Image[] BerkeloidFireHitImages
        {
            get
            {
                if (_berkeloidFireHitImages == null)
                {
                    _berkeloidFireHitImages = new Image[]
                    {
                        Properties.Resources.keen4_berkeloid_fire_hit1,
                        Properties.Resources.keen4_berkeloid_fire_hit2,
                        Properties.Resources.keen4_berkeloid_fire_hit3
                    };
                }
                return _berkeloidFireHitImages;
            }
        }

        private static Image _berkeloidFireIdle;

        public static Image BerkeloidFireIdle
        {
            get
            {
                if (_berkeloidFireIdle == null)
                {
                    _berkeloidFireIdle = Properties.Resources.keen4_berkeloid_fire;
                }
                return _berkeloidFireIdle;
            }
        }

        #endregion

        #region Dart

        private static Image[] _dartMoveDownImages;

        public static Image[] DartMoveDownImages
        {
            get
            {
                if (_dartMoveDownImages == null)
                {
                    _dartMoveDownImages = new Image[]
                    {
                        Properties.Resources.keen4_dart_down1,
                        Properties.Resources.keen4_dart_down2
                    };
                }
                return _dartMoveDownImages;
            }
        }

        private static Image[] _dartMoveUpImages;

        public static Image[] DartMoveUpImages
        {
            get
            {
                if (_dartMoveUpImages == null)
                {
                    _dartMoveUpImages = new Image[]
                    {
                        Properties.Resources.keen4_dart_up1,
                        Properties.Resources.keen4_dart_up2
                    };
                }
                return _dartMoveUpImages;
            }
        }

        private static Image[] _dartMoveLeftImages;

        public static Image[] DartMoveLeftImages
        {
            get
            {
                if (_dartMoveLeftImages == null)
                {
                    _dartMoveLeftImages = new Image[]
                    {
                        Properties.Resources.keen4_dart_left1,
                        Properties.Resources.keen4_dart_left2
                    };
                }
                return _dartMoveLeftImages;
            }
        }

        private static Image[] _dartMoveRightImages;

        public static Image[] DartMoveRightImages
        {
            get
            {
                if (_dartMoveRightImages == null)
                {
                    _dartMoveRightImages = new Image[]
                    {
                        Properties.Resources.keen4_dart_right1,
                        Properties.Resources.keen4_dart_right2
                    };
                }
                return _dartMoveRightImages;
            }
        }

        #endregion

        #region Fart Bubble

        private static Image _fartBubbleIdle;

        public static Image FartBubbleIdle
        {
            get
            {
                if (_fartBubbleIdle == null)
                {
                    _fartBubbleIdle = Properties.Resources.keen4_dopefish_fart_bubble;
                }
                return _fartBubbleIdle;
            }
        }

        #endregion

        #region Keen 4 Sprite Shot

        private static Image[] _keen4SpriteShotImages;

        public static Image[] Keen4SpriteShotImages
        {
            get
            {
                if (_keen4SpriteShotImages == null)
                {
                    _keen4SpriteShotImages = new Image[]
                    {
                        Properties.Resources.keen4_sprite_shot1,
                        Properties.Resources.keen4_sprite_shot2,
                        Properties.Resources.keen4_sprite_shot3,
                        Properties.Resources.keen4_sprite_shot4
                    };
                }
                return _keen4SpriteShotImages;
            }
        }

        #endregion

        #endregion

        #region Keen 5 Projectiles

        #region Fragment

        private static Image _shelleyShardLeft;

        public static Image ShelleyShardLeft
        {
            get
            {
                if (_shelleyShardLeft == null)
                {
                    _shelleyShardLeft = Properties.Resources.keen5_shelley_shard1;
                }
                return _shelleyShardLeft;
            }
        }

        private static Image _shelleyShardRight;

        public static Image ShelleyShardRight
        {
            get
            {
                if (_shelleyShardRight == null)
                {
                    _shelleyShardRight = Properties.Resources.keen5_shelley_shard2;
                }
                return _shelleyShardRight;
            }
        }

        private static Image _shikadiMineFragment;

        public static Image ShikadiMineFragment
        {
            get
            {
                if (_shikadiMineFragment == null)
                {
                    _shikadiMineFragment = Properties.Resources.keen5_shikadi_mine_fragment;
                }
                return _shikadiMineFragment;
            }
        }

        #endregion

        #region Laser Turret Shot

        private static Image[] _keen5LaserTurretShotImages;

        public static Image[] Keen5LaserTurretShotImages
        {
            get
            {
                if (_keen5LaserTurretShotImages == null)
                {
                    _keen5LaserTurretShotImages = new Image[]
                    {
                        Properties.Resources.keen5_turret_laser1,
                        Properties.Resources.keen5_turret_laser2,
                        Properties.Resources.keen5_turret_laser3,
                        Properties.Resources.keen5_turret_laser4
                    };
                }
                return _keen5LaserTurretShotImages;
            }
        }

        private static Image[] _keen5LaserTurretShotHitImages;

        public static Image[] Keen5LaserTurretShotHitImages
        {
            get
            {
                if (_keen5LaserTurretShotHitImages == null)
                {
                    _keen5LaserTurretShotHitImages = new Image[]
                    {
                        Properties.Resources.keen5_turret_laser_hit1,
                        Properties.Resources.keen5_turret_laser_hit2
                    };
                }
                return _keen5LaserTurretShotHitImages;
            }
        }

        #endregion

        #region Robo Red Shot

        private static Image[] _roboRedShotImages;

        public static Image[] RoboRedShotImages
        {
            get
            {
                if (_roboRedShotImages == null)
                {
                    _roboRedShotImages = new Image[]
                    {
                        Properties.Resources.keen5_robo_red_shot1,
                        Properties.Resources.keen5_robo_red_shot2
                    };
                }
                return _roboRedShotImages;
            }
        }

        private static Image[] _roboRedShotHitImages;

        public static Image[] RoboRedShotHitImages
        {
            get
            {
                if (_roboRedShotHitImages == null)
                {
                    _roboRedShotHitImages = new Image[]
                    {
                        Properties.Resources.keen5_robo_red_shot_hit1,
                        Properties.Resources.keen5_robo_red_shot_hit2
                    };
                }
                return _roboRedShotHitImages;
            }
        }

        #endregion

        #region Shelley Explosion

        private static Image[] _shelleyExplosionImages;

        public static Image[] ShelleyExplosionImages
        {
            get
            {
                if (_shelleyExplosionImages == null)
                {
                    _shelleyExplosionImages = new Image[]
                    {
                        Properties.Resources.keen5_shelley_explosion1,
                        Properties.Resources.keen5_shelley_explosion2,
                        Properties.Resources.keen5_shelley_explosion3,
                        Properties.Resources.keen5_shelley_explosion4
                    };
                }
                return _shelleyExplosionImages;
            }
        }

        #endregion

        #region Shikadi Shock

        private static Image[] _shikadiShockImages;

        public static Image[] ShikadiShockImages
        {
            get
            {
                if (_shikadiShockImages == null)
                {
                    _shikadiShockImages = new Image[]
                    {
                        Properties.Resources.keen5_standard_shikadi_electricity1
                    };
                }
                return _shikadiShockImages;
            }
        }

        private static Image[] _shikadiShockHitImages;

        public static Image[] ShikadiShockHitImages
        {
            get
            {
                if (_shikadiShockHitImages == null)
                {
                    _shikadiShockHitImages = new Image[]
                    {
                        Properties.Resources.keen5_standard_shikadi_electricity2
                    };
                }
                return _shikadiShockHitImages;
            }
        }

        #endregion

        #region Shockshund Shot

        private static Image[] _shockshundShotImages;

        public static Image[] ShockshundShotImages
        {
            get
            {
                if (_shockshundShotImages == null)
                {
                    _shockshundShotImages = new Image[]
                    {
                        Properties.Resources.keen5_shockshund_shot1,
                        Properties.Resources.keen5_shockshund_shot2
                    };
                }
                return _shockshundShotImages;
            }
        }

        private static Image[] _shockshundShotHitImages;

        public static Image[] ShockshundShotHitImages
        {
            get
            {
                if (_shockshundShotHitImages == null)
                {
                    _shockshundShotHitImages = new Image[]
                    {
                        Properties.Resources.keen5_shockshund_shot_hit1,
                        Properties.Resources.keen5_shockshund_shot_hit2
                    };
                }
                return _shockshundShotHitImages;
            }
        }

        #endregion

        #endregion

        #region Keen 6 Projectiles

        #region Babobba Fire Ball

        private static Image[] _babobbaFireBallImages;

        public static Image[] BabobbaFireBallImages
        {
            get
            {
                if (_babobbaFireBallImages == null)
                {
                    _babobbaFireBallImages = new Image[]
                    {
                        Properties.Resources.keen6_babobba_fire_ball1,
                        Properties.Resources.keen6_babobba_fire_ball2
                    };
                }
                return _babobbaFireBallImages;
            }
        }

        #endregion

        #region Bip Ship Debris

        private static Image _bipShipDebrisIdle;

        public static Image BipShipDebrisIdle
        {
            get
            {
                if (_bipShipDebrisIdle == null)
                {
                    _bipShipDebrisIdle = Properties.Resources.keen6_bip_ship_debris;
                }
                return _bipShipDebrisIdle;
            }
        }

        #endregion

        #region Bip Ship Shot

        private static Image _bipShipShotIdle;

        public static Image BipShipShotIdle
        {
            get
            {
                if (_bipShipShotIdle == null)
                {
                    _bipShipShotIdle = Properties.Resources.keen6_bip_ship_laser;
                }
                return _bipShipShotIdle;
            }
        }

        #endregion

        #endregion

        #region Keen Dreams Projectiles

        #region Boobus Bomb Explosion

        private static Image[] _boobusBombExplosionImages;

        public static Image[] BoobusBombExplosionImages
        {
            get
            {
                if (_boobusBombExplosionImages == null)
                {
                    _boobusBombExplosionImages = new Image[]
                    {
                        Properties.Resources.keen_dreams_boobus_bomb_explode1,
                        Properties.Resources.keen_dreams_boobus_bomb_explode2
                    };
                }
                return _boobusBombExplosionImages;
            }
        }

        #endregion

        #region Boobus Bomb Shot

        private static Image[] _boobusBombShotFlashImages;

        public static Image[] BoobusBombShotFlashImages
        {
            get
            {
                if (_boobusBombShotFlashImages == null)
                {
                    _boobusBombShotFlashImages = new Image[]
                    {
                        Properties.Resources.keen_dreams_boobus_bomb1,
                        Properties.Resources.keen_dreams_boobus_bomb2
                    };
                }
                return _boobusBombShotFlashImages;
            }
        }

        #endregion

        #endregion

        #endregion

        #region platforms

        #region keen 4 

        #region Keen 4 Secret Platform
        private static Image[] _keen4SecretPlatformImages;

        public static Image[] Keen4SecretPlatformImages
        {
            get
            {
                if (_keen4SecretPlatformImages == null)
                {
                    _keen4SecretPlatformImages = new Image[]
                    {
                        null,
                        Properties.Resources.keen4_secret_platform1,
                        Properties.Resources.keen4_secret_platform3,
                        Properties.Resources.keen4_secret_platform2

                    };
                }
                return _keen4SecretPlatformImages;
            }
        }
        #endregion

        private static Image[] _keen4MovingPlatformLeftImages;

        public static Image[] Keen4MovingPlatformLeftImages
        {
            get
            {
                if (_keen4MovingPlatformLeftImages == null)
                {
                    _keen4MovingPlatformLeftImages = new Image[]
                    {
                        Properties.Resources.keen4_platform_horizontal_left1,
                        Properties.Resources.keen4_platform_horizontal_left2
                    };
                }
                return _keen4MovingPlatformLeftImages;
            }
        }

        private static Image[] _keen4MovingPlatformRightImages;

        public static  Image[] Keen4MovingPlatformRightImages
        {
            get
            {
                if (_keen4MovingPlatformRightImages == null)
                {
                    _keen4MovingPlatformRightImages = new Image[]
                    {
                        Properties.Resources.keen4_platform_horizontal_right1,
                        Properties.Resources.keen4_platform_horizontal_right2
                    };
                }
                return _keen4MovingPlatformRightImages;
            }
        }
        #endregion

        #endregion

        #region Keen Weapons
        private static Image[] _weaponImages;

        public static Image[] WeaponImages
        {
            get
            {
                if (_weaponImages == null)
                {
                    _weaponImages = new Image[]
                    {
                        Properties.Resources.neural_stunner1,
                        Properties.Resources.neural_stunner_shotgun,
                        Properties.Resources.neural_stunner_smg_1,
                        Properties.Resources.neural_stunner_rocket_launcher1,
                        Properties.Resources.keen_dreams_boobus_bomb1,
                        Properties.Resources.neural_stunner_railgun1
                    };
                }
                return _weaponImages;
            }
        }
        #endregion

        #region Keen Weapon Generator
        private static Image[] _weaponGeneratorImages;

        public static Image[] WeaponGeneratorImages
        {
            get
            {
                if (_weaponGeneratorImages == null)
                {
                    _weaponGeneratorImages = new Image[]
                    {
                        Properties.Resources.random_item_generator_closed,
                        Properties.Resources.random_item_generator_open1,
                        Properties.Resources.random_item_generator_open2,
                        Properties.Resources.random_item_generator_open3,
                        Properties.Resources.random_item_generator_open4,
                        Properties.Resources.random_item_generator_open5
                    };
                }
                return _weaponGeneratorImages;
            }
        }
        #endregion

        #region Keen enemy spawner

        private static Image[] _enemySpawnerImages;

        public static Image[] EnemySpawnerImages
        {
            get
            {
                if (_enemySpawnerImages == null)
                {
                    _enemySpawnerImages = new Image[]{
                        Properties.Resources.enemy_spawner1,
                        Properties.Resources.enemy_spawner2,
                        Properties.Resources.enemy_spawner3
                    };
                }
                return _enemySpawnerImages;
            }
        }

        #endregion

        #region Keen Biome Changer
        private static Image[] _biomeChangerImages;
        public static Image[] BiomeChangerImages
        {
            get
            {
                if (_biomeChangerImages == null)
                {
                    _biomeChangerImages = new Image[]
                    {
                        Properties.Resources.keen5_quantum_dynamo_sphere1,
                        Properties.Resources.keen5_quantum_dynamo_sphere2,
                        Properties.Resources.keen5_quantum_dynamo_sphere3,
                        Properties.Resources.keen5_quantum_dynamo_sphere4,
                        Properties.Resources.keen5_quantum_dynamo_sphere5,
                        Properties.Resources.keen5_quantum_dynamo_sphere6,
                        Properties.Resources.keen5_quantum_dynamo_sphere7,
                        Properties.Resources.keen5_quantum_dynamo_sphere8,
                        Properties.Resources.keen5_quantum_dynamo_sphere9,
                        Properties.Resources.keen5_quantum_dynamo_sphere10,
                        Properties.Resources.keen5_quantum_dynamo_sphere11,
                        Properties.Resources.keen5_quantum_dynamo_sphere12
                    };
                }
                return _biomeChangerImages;
            }
        }
        #endregion

        #region Hill
        private static Image[] _hillSprites;
        public static Image[] HillSprites
        {
            get
            {
                if (_hillSprites == null)
                {
                    _hillSprites = new Image[]
                    {
                        Properties.Resources.mirage_hill1,
                        Properties.Resources.mirage_hill2,
                        Properties.Resources.mirage_hill3,
                        Properties.Resources.mirage_hill4
                    };
                }
                return _hillSprites;
            }
        }
        #endregion

        #region Miscellaneous

        #region Keen 5 Wire Pole
        private static Image[] _keen5WireImages;

        public static Image[] Keen5WireImages
        {
            get
            {
                if (_keen5WireImages == null)
                {
                    _keen5WireImages = new Image[]
                    {
                        Properties.Resources.keen5_wire1,
                        Properties.Resources.keen5_wire2,
                        Properties.Resources.keen5_wire3,
                        Properties.Resources.keen5_wire4,
                        Properties.Resources.keen5_wire5,
                    };
                }

                return _keen5WireImages;
            }
        }
        #endregion

        #region Power Generators
        private static Image[] _keen5PowerGenerator1Images;

        public static Image[] Keen5PowerGenerator1Images
        {
            get
            {
                if (_keen5PowerGenerator1Images == null)
                {
                    _keen5PowerGenerator1Images = new Image[]
                    {
                        Properties.Resources.keen5_omegamatic_first_machine1,
                        Properties.Resources.keen5_omegamatic_first_machine2,
                        Properties.Resources.keen5_omegamatic_first_machine3,
                        Properties.Resources.keen5_omegamatic_first_machine4,
                    };
                }
                return _keen5PowerGenerator1Images;
            }
        }

        private static Image[] _keen5PowerGenerator2Images;

        public static Image[] Keen5PowerGenerator2Images
        {
            get
            {
                if (_keen5PowerGenerator2Images == null)
                {
                    _keen5PowerGenerator2Images = new Image[]
                    {
                        Properties.Resources.keen5_omegamatic_second_machine1,
                        Properties.Resources.keen5_omegamatic_second_machine2,
                        Properties.Resources.keen5_omegamatic_second_machine3,
                        Properties.Resources.keen5_omegamatic_second_machine4,
                    };
                }
                return _keen5PowerGenerator2Images;
            }
        }

        private static Image[] _keen5PowerGenerator3Images;

        public static Image[] Keen5PowerGenerator3Images
        {
            get
            {
                if (_keen5PowerGenerator3Images == null)
                {
                    _keen5PowerGenerator3Images = new Image[]
                    {
                        Properties.Resources.keen5_omegamatic_third_machine1,
                        Properties.Resources.keen5_omegamatic_third_machine2,
                        Properties.Resources.keen5_omegamatic_third_machine3,
                        Properties.Resources.keen5_omegamatic_third_machine4,
                    };
                }
                return _keen5PowerGenerator3Images;
            }
        }

        private static Image[] _keen5PowerGenerator4Images;

        public static Image[] Keen5PowerGenerator4Images
        {
            get
            {
                if (_keen5PowerGenerator4Images == null)
                {
                    _keen5PowerGenerator4Images = new Image[]
                    {
                        Properties.Resources.keen5_omegamatic_fourth_machine1,
                        Properties.Resources.keen5_omegamatic_fourth_machine2,
                        Properties.Resources.keen5_omegamatic_fourth_machine3,
                        Properties.Resources.keen5_omegamatic_fourth_machine4,
                    };
                }
                return _keen5PowerGenerator4Images;
            }
        }

        private static Image[] _keen5PowerGenerator4SpinnerImages;

        public static Image[] Keen5PowerGenerator4SpinnerImages
        {
            get
            {
                if (_keen5PowerGenerator4SpinnerImages == null)
                {
                    _keen5PowerGenerator4SpinnerImages = new Image[]
                    {
                        Properties.Resources.keen5_omegamatic_fourth_machine_spinner1,
                        Properties.Resources.keen5_omegamatic_fourth_machine_spinner2,
                        Properties.Resources.keen5_omegamatic_fourth_machine_spinner3,
                    };
                }
                return _keen5PowerGenerator4SpinnerImages;
            }
        }
        #endregion

        private static Image[] _keen4CouncilMemberWalkLeftImages;

        public static Image[] Keen4CouncilMemberWalkLeftImages
        {
            get
            {
                if (_keen4CouncilMemberWalkLeftImages == null)
                {
                    _keen4CouncilMemberWalkLeftImages = new Image[]
                    {
                        Properties.Resources.keen4_council_member_left1,
                        Properties.Resources.keen4_council_member_left2,
                    };
                }
                return _keen4CouncilMemberWalkLeftImages;
            }
        }

        private static Image[] _keen4CouncilMemberWalkRightImages;

        public static Image[] Keen4CouncilMemberWalkRightImages
        {
            get
            {
                if (_keen4CouncilMemberWalkRightImages == null)
                {
                    _keen4CouncilMemberWalkRightImages = new Image[]
                    {
                        Properties.Resources.keen4_council_member_right1,
                        Properties.Resources.keen4_council_member_right2,
                    };
                }
                return _keen4CouncilMemberWalkRightImages;
            }
        }

        private static Image[] _mollyImages;

        public static Image[] MollyImages
        {
            get
            {
                if (_mollyImages == null)
                {
                    _mollyImages = new Image[]
                    {
                        Properties.Resources.keen6_molly1,
                        Properties.Resources.keen6_molly2
                    };
                }
                return _mollyImages;
            }
        }

        private static Image[] _princessLindseyImages;

        public static Image[] PrincessLindseyImages
        {
            get
            {
                if (_princessLindseyImages == null)
                {
                    _princessLindseyImages = new Image[]
                    {
                        Properties.Resources.princess_lindsey1,
                        Properties.Resources.princess_lindsey2,
                        Properties.Resources.princess_lindsey3,
                        Properties.Resources.princess_lindsey4,
                    };
                }
                return _princessLindseyImages;
            }
        }
        #endregion

        #region World Map Sprites

        #region Player Swimming
        private static Image[] _playerSwimUpImages;

        public static Image[] PlayerSwimUpImages
        {
            get
            {
                if (_playerSwimUpImages == null)
                {
                    _playerSwimUpImages = new Image[]
                    {
                        Properties.Resources.keen_swim_up1,
                        Properties.Resources.keen_swim_up2
                    };
                }
                return _playerSwimUpImages;
            }
        }

        private static Image[] _playerSwimDownImages;

        public static Image[] PlayerSwimDownImages
        {
            get
            {
                if (_playerSwimDownImages == null)
                {
                    _playerSwimDownImages = new Image[]
                    {
                        Properties.Resources.keen_swim_down1,
                        Properties.Resources.keen_swim_down2
                    };
                }
                return _playerSwimDownImages;
            }
        }

        private static Image[] _playerSwimLeftImages;

        public static Image[] PlayerSwimLeftImages
        {
            get
            {
                if (_playerSwimLeftImages == null)
                {
                    _playerSwimLeftImages = new Image[]
                    {
                        Properties.Resources.keen_swim_left1,
                        Properties.Resources.keen_swim_left2
                    };
                }
                return _playerSwimLeftImages;
            }
        }

        private static Image[] _playerSwimRightImages;

        public static Image[] PlayerSwimRightImages
        {
            get
            {
                if (_playerSwimRightImages == null)
                {
                    _playerSwimRightImages = new Image[]
                    {
                        Properties.Resources.keen_swim_right1,
                        Properties.Resources.keen_swim_right2
                    };
                }
                return _playerSwimRightImages;
            }
        }

        private static Image[] _playerSwimUpLeftImages;

        public static Image[] PlayerSwimUpLeftImages
        {
            get
            {
                if (_playerSwimUpLeftImages == null)
                {
                    _playerSwimUpLeftImages = new Image[]
                    {
                        Properties.Resources.keen_swim_up_left1,
                        Properties.Resources.keen_swim_up_left2
                    };
                }
                return _playerSwimUpLeftImages;
            }
        }

        private static Image[] _playerSwimUpRightImages;

        public static Image[] PlayerSwimUpRightImages
        {
            get
            {
                if (_playerSwimUpRightImages == null)
                {
                    _playerSwimUpRightImages = new Image[]
                    {
                        Properties.Resources.keen_swim_up_right1,
                        Properties.Resources.keen_swim_up_right2
                    };
                }
                return _playerSwimUpRightImages;
            }
        }

        private static Image[] _playerSwimDownLeftImages;

        public static Image[] PlayerSwimDownLeftImages
        {
            get
            {
                if (_playerSwimDownLeftImages == null)
                {
                    _playerSwimDownLeftImages = new Image[]
                    {
                        Properties.Resources.keen_swim_down_left1,
                        Properties.Resources.keen_swim_down_left2
                    };
                }
                return _playerSwimDownLeftImages;
            }
        }

        private static Image[] _playerSwimDownRightImages;

        public static Image[] PlayerSwimDownRightImages
        {
            get
            {
                if (_playerSwimDownRightImages == null)
                {
                    _playerSwimDownRightImages = new Image[]
                    {
                        Properties.Resources.keen_swim_down_right1,
                        Properties.Resources.keen_swim_down_right2
                    };
                }
                return _playerSwimDownRightImages;
            }
        }
        #endregion

        #region Player Moving
        private static Image[] _playerMoveUpImages;

        public static Image[] PlayerMoveUpImages
        {
            get
            {
                if (_playerMoveUpImages == null)
                {
                    _playerMoveUpImages = new Image[]
                    {
                        Properties.Resources.keen_move_up1,
                        Properties.Resources.keen_move_up2
                    };
                }
                return _playerMoveUpImages;
            }
        }

        private static Image[] _playerMoveDownImages;

        public static Image[] PlayerMoveDownImages
        {
            get
            {
                if (_playerMoveDownImages == null)
                {
                    _playerMoveDownImages = new Image[]
                    {
                        Properties.Resources.keen_move_down1,
                        Properties.Resources.keen_move_down2
                    };
                }
                return _playerMoveDownImages;
            }
        }

        private static Image[] _playerMoveLeftImages;

        public static Image[] PlayerMoveLeftImages
        {
            get
            {
                if (_playerMoveLeftImages == null)
                {
                    _playerMoveLeftImages = new Image[]
                    {
                        Properties.Resources.keen_move_left1,
                        Properties.Resources.keen_move_left2
                    };
                }
                return _playerMoveLeftImages;
            }
        }

        private static Image[] _playerMoveRightImages;

        public static Image[] PlayerMoveRightImages
        {
            get
            {
                if (_playerMoveRightImages == null)
                {
                    _playerMoveRightImages = new Image[]
                    {
                        Properties.Resources.keen_move_right1,
                        Properties.Resources.keen_move_right2
                    };
                }
                return _playerMoveRightImages;
            }
        }

        private static Image[] _playerMoveUpLeftImages;

        public static Image[] PlayerMoveUpLeftImages
        {
            get
            {
                if (_playerMoveUpLeftImages == null)
                {
                    _playerMoveUpLeftImages = new Image[]
                    {
                        Properties.Resources.keen_move_up_left1,
                        Properties.Resources.keen_move_up_left2
                    };
                }
                return _playerMoveUpLeftImages;
            }
        }

        private static Image[] _playerMoveUpRightImages;

        public static Image[] PlayerMoveUpRightImages
        {
            get
            {
                if (_playerMoveUpRightImages == null)
                {
                    _playerMoveUpRightImages = new Image[]
                    {
                        Properties.Resources.keen_move_up_right1,
                        Properties.Resources.keen_move_up_right2
                    };
                }
                return _playerMoveUpRightImages;
            }
        }

        private static Image[] _playerMoveDownLeftImages;

        public static Image[] PlayerMoveDownLeftImages
        {
            get
            {
                if (_playerMoveDownLeftImages == null)
                {
                    _playerMoveDownLeftImages = new Image[]
                    {
                        Properties.Resources.keen_move_down_left1,
                        Properties.Resources.keen_move_down_left2
                    };
                }
                return _playerMoveDownLeftImages;
            }
        }

        private static Image[] _playerMoveDownRightImages;

        public static Image[] PlayerMoveDownRightImages
        {
            get
            {
                if (_playerMoveDownRightImages == null)
                {
                    _playerMoveDownRightImages = new Image[]
                    {
                        Properties.Resources.keen_move_down_right1,
                        Properties.Resources.keen_move_down_right2
                    };
                }
                return _playerMoveDownRightImages;
            }
        }
        #endregion

        #region Level Entry

        public static readonly List<Image> KeenLevelEntryImages = new List<Image>()
        {
                Properties.Resources.Keen_level_entry1,
                Properties.Resources.Keen_level_entry2,
                Properties.Resources.Keen_level_entry3,
                Properties.Resources.Keen_level_entry4,
                Properties.Resources.Keen_level_entry6,
                Properties.Resources.Keen_level_entry7,
        };
        #endregion

        #endregion

        #region Characters

        #region Commander Keen

        private static Image[] _keenPogoRightSprites;

        public static Image[] KeenPogoRightSprites
        {
            get
            {
                if (_keenPogoRightSprites == null)
                {
                    _keenPogoRightSprites = new Image[]
                    {
                        Properties.Resources.keen_pogo_right1,
                        Properties.Resources.keen_pogo_right2
                    };
                }
                return _keenPogoRightSprites;
            }
        }

        private static Image[] _keenPogoLeftSprites;

        public static Image[] KeenPogoLeftSprites
        {
            get
            {
                if (_keenPogoLeftSprites == null)
                {
                    _keenPogoLeftSprites = new Image[]
                    {
                        Properties.Resources.keen_pogo_left1,
                        Properties.Resources.keen_pogo_left2
                    };
                }
                return _keenPogoLeftSprites;
            }
        }

        private static Image[] _keenRunRightSprites;

        public static Image[] KeenRunRightSprites
        {
            get
            {
                if (_keenRunRightSprites == null)
                {
                    _keenRunRightSprites = new Image[]
                    {
                        Properties.Resources.keen_run_right1,
                        Properties.Resources.keen_run_right2,
                        Properties.Resources.keen_run_right3,
                        Properties.Resources.keen_run_right4
                    };
                }
                return _keenRunRightSprites;
            }
        }

        private static Image[] _keenRunLeftSprites;

        public static Image[] KeenRunLeftSprites
        {
            get
            {
                if (_keenRunLeftSprites == null)
                {
                    _keenRunLeftSprites = new Image[]
                    {
                        Properties.Resources.keen_run_left1,
                        Properties.Resources.keen_run_left2,
                        Properties.Resources.keen_run_left3,
                        Properties.Resources.keen_run_left4
                    };
                }
                return _keenRunLeftSprites;
            }
        }

        private static Image[] _keenClimbRightSprites;

        public static Image[] KeenClimbRightSprites
        {
            get
            {
                if (_keenClimbRightSprites == null)
                {
                    _keenClimbRightSprites = new Image[]
                    {
                        Properties.Resources.keen_climb_right1,
                        Properties.Resources.keen_climb_right2,
                        Properties.Resources.keen_climb_right3,
                        Properties.Resources.keen_climb_right4
                    };
                }
                return _keenClimbRightSprites;
            }
        }

        private static Image[] _keenClimbLeftSprites;

        public static Image[] KeenClimbLeftSprites
        {
            get
            {
                if (_keenClimbLeftSprites == null)
                {
                    _keenClimbLeftSprites = new Image[]
                    {
                        Properties.Resources.keen_climb_left1,
                        Properties.Resources.keen_climb_left2,
                        Properties.Resources.keen_climb_left3,
                        Properties.Resources.keen_climb_left4
                    };
                }
                return _keenClimbLeftSprites;
            }
        }

        private static Image[] _keenClimbUpPoleLeftSprites;

        public static Image[] KeenClimbUpPoleLeftSprites
        {
            get
            {
                if (_keenClimbUpPoleLeftSprites == null)
                {
                    _keenClimbUpPoleLeftSprites = new Image[]
                    {
                        Properties.Resources.keen_pole_left1,
                        Properties.Resources.keen_pole_left2,
                        Properties.Resources.keen_pole_left3
                    };
                }
                return _keenClimbUpPoleLeftSprites;
            }
        }

        private static Image[] _keenClimbUpPoleRightSprites;

        public static Image[] KeenClimbUpPoleRightSprites
        {
            get
            {
                if (_keenClimbUpPoleRightSprites == null)
                {
                    _keenClimbUpPoleRightSprites = new Image[]
                    {
                        Properties.Resources.keen_pole_right1,
                        Properties.Resources.keen_pole_right2,
                        Properties.Resources.keen_pole_right3
                    };
                }
                return _keenClimbUpPoleRightSprites;
            }
        }

        private static Image[] _keenClimbDownPoleSprites;

        public static Image[] KeenClimbDownPoleSprites
        {
            get
            {
                if (_keenClimbDownPoleSprites == null)
                {
                    _keenClimbDownPoleSprites = new Image[]
                    {
                        Properties.Resources.keen_shimmy_down1,
                        Properties.Resources.keen_shimmy_down2,
                        Properties.Resources.keen_shimmy_down3,
                        Properties.Resources.keen_shimmy_down4
                    };
                }
                return _keenClimbDownPoleSprites;
            }
        }

        private static Image[] _keenLookDownSprites;

        public static Image[] KeenLookDownSprites
        {
            get
            {
                if (_keenLookDownSprites == null)
                {
                    _keenLookDownSprites = new Image[]
                    {
                        Properties.Resources.keen_look_down1,
                        Properties.Resources.keen_look_down2
                    };
                }
                return _keenLookDownSprites;
            }
        }

        private static Image[] _keenDoorEnterSprites;

        public static Image[] KeenDoorEnterSprites
        {
            get
            {
                if (_keenDoorEnterSprites == null)
                {
                    _keenDoorEnterSprites = new Image[]
                    {
                        Properties.Resources.keen_enter_door1,
                        Properties.Resources.keen_enter_door2,
                        Properties.Resources.keen_enter_door3,
                        Properties.Resources.keen_enter_door4,
                        Properties.Resources.keen_enter_door5
                    };
                }
                return _keenDoorEnterSprites;
            }
        }

        private static Image _keenShootUpAerial;

        public static Image KeenShootUpAerial
        {
            get
            {
                if (_keenShootUpAerial == null)
                {
                    _keenShootUpAerial = Properties.Resources.keen_shoot_up_aerial;
                }
                return _keenShootUpAerial;
            }
        }

        private static Image _keenShootDownAerial;

        public static Image KeenShootDownAerial
        {
            get
            {
                if (_keenShootDownAerial == null)
                {
                    _keenShootDownAerial = Properties.Resources.keen_shoot_down_aerial;
                }
                return _keenShootDownAerial;
            }
        }

        private static Image _keenShootRightAerial;

        public static Image KeenShootRightAerial
        {
            get
            {
                if (_keenShootRightAerial == null)
                {
                    _keenShootRightAerial = Properties.Resources.keen_shoot_right_aerial;
                }
                return _keenShootRightAerial;
            }
        }

        private static Image _keenShootLeftAerial;

        public static Image KeenShootLeftAerial
        {
            get
            {
                if (_keenShootLeftAerial == null)
                {
                    _keenShootLeftAerial = Properties.Resources.keen_shoot_left_aerial;
                }
                return _keenShootLeftAerial;
            }
        }

        private static Image _keenShootUp;

        public static Image KeenShootUp
        {
            get
            {
                if (_keenShootUp == null)
                {
                    _keenShootUp = Properties.Resources.keen_shoot_up;
                }
                return _keenShootUp;
            }
        }

        private static Image _keenShootLeft;

        public static Image KeenShootLeft
        {
            get
            {
                if (_keenShootLeft == null)
                {
                    _keenShootLeft = Properties.Resources.keen_shoot_left_standing;
                }
                return _keenShootLeft;
            }
        }

        private static Image _keenShootRight;

        public static Image KeenShootRight
        {
            get
            {
                if (_keenShootRight == null)
                {
                    _keenShootRight = Properties.Resources.keen_shoot_right_standing;
                }
                return _keenShootRight;
            }
        }

        private static Image _keenShootDownRightPole;

        public static Image KeenShootDownRightPole
        {
            get
            {
                if (_keenShootDownRightPole == null)
                {
                    _keenShootDownRightPole = Properties.Resources.keen_shoot_down_pole_right;
                }
                return _keenShootDownRightPole;
            }
        }

        private static Image _keenShootUpRightPole;

        public static Image KeenShootUpRightPole
        {
            get
            {
                if (_keenShootUpRightPole == null)
                {
                    _keenShootUpRightPole = Properties.Resources.keen_shoot_up_pole_right;
                }
                return _keenShootUpRightPole;
            }
        }

        private static Image _keenShootDownLeftPole;

        public static Image KeenShootDownLeftPole
        {
            get
            {
                if (_keenShootDownLeftPole == null)
                {
                    _keenShootDownLeftPole = Properties.Resources.keen_shoot_down_pole_left;
                }
                return _keenShootDownLeftPole;
            }
        }

        private static Image _keenShootUpLeftPole;

        public static Image KeenShootUpLeftPole
        {
            get
            {
                if (_keenShootUpLeftPole == null)
                {
                    _keenShootUpLeftPole = Properties.Resources.keen_shoot_up_pole_left;
                }
                return _keenShootUpLeftPole;
            }
        }

        private static Image _keenShootPoleLeft;

        public static Image KeenShootPoleLeft
        {
            get
            {
                if (_keenShootPoleLeft == null)
                {
                    _keenShootPoleLeft = Properties.Resources.keen_shoot_left_pole;
                }
                return _keenShootPoleLeft;
            }
        }

        private static Image _keenShootPoleRight;

        public static Image KeenShootPoleRight
        {
            get
            {
                if (_keenShootPoleRight == null)
                {
                    _keenShootPoleRight = Properties.Resources.keen_shoot_right_pole;
                }
                return _keenShootPoleRight;
            }
        }

        private static Image _keenLookUp;

        public static Image KeenLookUp
        {
            get
            {
                if (_keenLookUp == null)
                {
                    _keenLookUp = Properties.Resources.keen_look_up;
                }
                return _keenLookUp;
            }
        }

        public static Image KeenEnterDoor1
        {
            get
            {
                return KeenDoorEnterSprites[0];
            }
        }

        private static Image _keenStunned;

        public static Image KeenStunned
        {
            get
            {
                if (_keenStunned == null)
                {
                    _keenStunned = Properties.Resources.keen_stunned;
                }
                return _keenStunned;
            }
        }

        private static Image _keenStandRight;

        public static Image KeenStandRight
        {
            get
            {
                if (_keenStandRight == null)
                {
                    _keenStandRight = Properties.Resources.keen_stand_right;
                }
                return _keenStandRight;
            }
        }

        private static Image _keenStandLeft;

        public static Image KeenStandLeft
        {
            get
            {
                if (_keenStandLeft == null)
                {
                    _keenStandLeft = Properties.Resources.keen_stand_left;
                }
                return _keenStandLeft;
            }
        }

        private static Image _keenFallRight;

        public static Image KeenFallRight
        {
            get
            {
                if (_keenFallRight == null)
                {
                    _keenFallRight = Properties.Resources.keen_fall_right;
                }
                return _keenFallRight;
            }
        }

        private static Image _keenFallLeft;

        public static Image KeenFallLeft
        {
            get
            {
                if (_keenFallLeft == null)
                {
                    _keenFallLeft = Properties.Resources.keen_fall_left;
                }
                return _keenFallLeft;
            }
        }

        private static Image _keenJumpLeft1;

        public static Image KeenJumpLeft1
        {
            get
            {
                if (_keenJumpLeft1 == null)
                {
                    _keenJumpLeft1 = Properties.Resources.keen_jump_left1;
                }
                return _keenJumpLeft1;
            }
        }

        private static Image _keenJumpRight1;

        public static Image KeenJumpRight1
        {
            get
            {
                if (_keenJumpRight1 == null)
                {
                    _keenJumpRight1 = Properties.Resources.keen_jump_right1;
                }
                return _keenJumpRight1;
            }
        }

        private static Image _keenHangLeft;

        public static Image KeenHangLeft
        {
            get
            {
                if (_keenHangLeft == null)
                {
                    _keenHangLeft = Properties.Resources.keen_hang_left;
                }
                return _keenHangLeft;
            }
        }

        private static Image _keenHangRight;

        public static Image KeenHangRight
        {
            get
            {
                if (_keenHangRight == null)
                {
                    _keenHangRight = Properties.Resources.keen_hang_right;
                }
                return _keenHangRight;
            }
        }

        private static Image _keenDead1;

        public static Image KeenDead1
        {
            get
            {
                if (_keenDead1 == null)
                {
                    _keenDead1 = Properties.Resources.keen_dead1;
                }
                return _keenDead1;
            }
        }

        private static Image _keenDead2;

        public static Image KeenDead2
        {
            get
            {
                if (_keenDead2 == null)
                {
                    _keenDead2 = Properties.Resources.keen_dead2;
                }
                return _keenDead2;
            }
        }

        public static Image KeenPogoRight1
        {
            get
            {
                return KeenPogoRightSprites[0];
            }
        }

        public static Image KeenPogoRight2
        {
            get
            {
                return KeenPogoRightSprites[1];
            }
        }

        public static Image KeenPogoLeft1
        {
            get
            {
                return KeenPogoLeftSprites[0];
            }
        }

        public static Image KeenPogoLeft2
        {
            get
            {
                return KeenPogoLeftSprites[1];
            }
        }

        #endregion

        #region Baby Louie

        private static Image[] _babyLouiePogoRightSprites;

        public static Image[] BabyLouiePogoRightSprites
        {
            get
            {
                if (_babyLouiePogoRightSprites == null)
                {
                    _babyLouiePogoRightSprites = new Image[]
                    {
                        Properties.Resources.baby_louie_pogo_right1,
                        Properties.Resources.baby_louie_pogo_right2
                    };
                }
                return _babyLouiePogoRightSprites;
            }
        }

        private static Image[] _babyLouiePogoLeftSprites;

        public static Image[] BabyLouiePogoLeftSprites
        {
            get
            {
                if (_babyLouiePogoLeftSprites == null)
                {
                    _babyLouiePogoLeftSprites = new Image[]
                    {
                        Properties.Resources.baby_louie_pogo_left1,
                        Properties.Resources.baby_louie_pogo_left2
                    };
                }
                return _babyLouiePogoLeftSprites;
            }
        }

        private static Image[] _babyLouieRunRightSprites;

        public static Image[] BabyLouieRunRightSprites
        {
            get
            {
                if (_babyLouieRunRightSprites == null)
                {
                    _babyLouieRunRightSprites = new Image[]
                    {
                        Properties.Resources.baby_louie_run_right1,
                        Properties.Resources.baby_louie_run_right2,
                        Properties.Resources.baby_louie_run_right3,
                        Properties.Resources.baby_louie_run_right4
                    };
                }
                return _babyLouieRunRightSprites;
            }
        }

        private static Image[] _babyLouieRunLeftSprites;

        public static Image[] BabyLouieRunLeftSprites
        {
            get
            {
                if (_babyLouieRunLeftSprites == null)
                {
                    _babyLouieRunLeftSprites = new Image[]
                    {
                        Properties.Resources.baby_louie_run_left1,
                        Properties.Resources.baby_louie_run_left2,
                        Properties.Resources.baby_louie_run_left3,
                        Properties.Resources.baby_louie_run_left4
                    };
                }
                return _babyLouieRunLeftSprites;
            }
        }

        private static Image[] _babyLouieClimbRightSprites;

        public static Image[] BabyLouieClimbRightSprites
        {
            get
            {
                if (_babyLouieClimbRightSprites == null)
                {
                    _babyLouieClimbRightSprites = new Image[]
                    {
                        Properties.Resources.baby_louie_wall_climb_right1,
                        Properties.Resources.baby_louie_wall_climb_right2,
                        Properties.Resources.baby_louie_wall_climb_right3,
                        Properties.Resources.baby_louie_wall_climb_right4
                    };
                }
                return _babyLouieClimbRightSprites;
            }
        }

        private static Image[] _babyLouieClimbLeftSprites;

        public static Image[] BabyLouieClimbLeftSprites
        {
            get
            {
                if (_babyLouieClimbLeftSprites == null)
                {
                    _babyLouieClimbLeftSprites = new Image[]
                    {
                        Properties.Resources.baby_louie_wall_climb_left1,
                        Properties.Resources.baby_louie_wall_climb_left2,
                        Properties.Resources.baby_louie_wall_climb_left3,
                        Properties.Resources.baby_louie_wall_climb_left4
                    };
                }
                return _babyLouieClimbLeftSprites;
            }
        }

        private static Image[] _babyLouieClimbUpPoleRightSprites;

        public static Image[] BabyLouieClimbUpPoleRightSprites
        {
            get
            {
                if (_babyLouieClimbUpPoleRightSprites == null)
                {
                    _babyLouieClimbUpPoleRightSprites = new Image[]
                    {
                        Properties.Resources.baby_louie_pole_left1,
                        Properties.Resources.baby_louie_pole_left2,
                        Properties.Resources.baby_louie_pole_left3
                    };
                }
                return _babyLouieClimbUpPoleRightSprites;
            }
        }

        private static Image[] _babyLouieClimbUpPoleLeftSprites;

        public static Image[] BabyLouieClimbUpPoleLeftSprites
        {
            get
            {
                if (_babyLouieClimbUpPoleLeftSprites == null)
                {
                    _babyLouieClimbUpPoleLeftSprites = new Image[]
                    {
                        Properties.Resources.baby_louie_pole_right1,
                        Properties.Resources.baby_louie_pole_right2,
                        Properties.Resources.baby_louie_pole_right3
                    };
                }
                return _babyLouieClimbUpPoleLeftSprites;
            }
        }

        private static Image[] _babyLouieClimbDownPoleSprites;

        public static Image[] BabyLouieClimbDownPoleSprites
        {
            get
            {
                if (_babyLouieClimbDownPoleSprites == null)
                {
                    _babyLouieClimbDownPoleSprites = new Image[]
                    {
                        Properties.Resources.baby_louie_shimmy_down1,
                        Properties.Resources.baby_louie_shimmy_down2,
                        Properties.Resources.baby_louie_shimmy_down3,
                        Properties.Resources.baby_louie_shimmy_down4
                    };
                }
                return _babyLouieClimbDownPoleSprites;
            }
        }

        private static Image[] _babyLouieLookDownSprites;

        public static Image[] BabyLouieLookDownSprites
        {
            get
            {
                if (_babyLouieLookDownSprites == null)
                {
                    var duckImage = Properties.Resources.baby_louie_duck;
                    _babyLouieLookDownSprites = new Image[]
                    {
                        duckImage,
                        duckImage
                    };
                }
                return _babyLouieLookDownSprites;
            }
        }

        private static Image[] _babyLouieDoorEnterSprites;

        public static Image[] BabyLouieDoorEnterSprites
        {
            get
            {
                if (_babyLouieDoorEnterSprites == null)
                {
                    _babyLouieDoorEnterSprites = new Image[]
                    {
                        Properties.Resources.baby_louie_walk_through_door1,
                        Properties.Resources.baby_louie_walk_through_door2,
                        Properties.Resources.baby_louie_walk_through_door3,
                        Properties.Resources.baby_louie_walk_through_door4,
                        Properties.Resources.baby_louie_walk_through_door5
                    };
                }
                return _babyLouieDoorEnterSprites;
            }
        }

        private static Image _babyLouieShootUpAerial;

        public static Image BabyLouieShootUpAerial
        {
            get
            {
                if (_babyLouieShootUpAerial == null)
                {
                    _babyLouieShootUpAerial = Properties.Resources.baby_louie_shoot_up_aerial;
                }
                return _babyLouieShootUpAerial;
            }
        }

        private static Image _babyLouieShootDownAerial;

        public static Image BabyLouieShootDownAerial
        {
            get
            {
                if (_babyLouieShootDownAerial == null)
                {
                    _babyLouieShootDownAerial = Properties.Resources.baby_louie_shoot_down_aerial;
                }
                return _babyLouieShootDownAerial;
            }
        }

        private static Image _babyLouieShootRightAerial;

        public static Image BabyLouieShootRightAerial
        {
            get
            {
                if (_babyLouieShootRightAerial == null)
                {
                    _babyLouieShootRightAerial = Properties.Resources.baby_louie_shoot_right_aerial;
                }
                return _babyLouieShootRightAerial;
            }
        }

        private static Image _babyLouieShootLeftAerial;

        public static Image BabyLouieShootLeftAerial
        {
            get
            {
                if (_babyLouieShootLeftAerial == null)
                {
                    _babyLouieShootLeftAerial = Properties.Resources.baby_louie_shoot_left_aerial;
                }
                return _babyLouieShootLeftAerial;
            }
        }

        private static Image _babyLouieShootUp;

        public static Image BabyLouieShootUp
        {
            get
            {
                if (_babyLouieShootUp == null)
                {
                    _babyLouieShootUp = Properties.Resources.baby_louie_shoot_up_standing;
                }
                return _babyLouieShootUp;
            }
        }

        private static Image _babyLouieShootLeft;

        public static Image BabyLouieShootLeft
        {
            get
            {
                if (_babyLouieShootLeft == null)
                {
                    _babyLouieShootLeft = Properties.Resources.baby_louie_shoot_left_standing;
                }
                return _babyLouieShootLeft;
            }
        }

        private static Image _babyLouieShootRight;

        public static Image BabyLouieShootRight
        {
            get
            {
                if (_babyLouieShootRight == null)
                {
                    _babyLouieShootRight = Properties.Resources.baby_louie_shoot_right_standing;
                }
                return _babyLouieShootRight;
            }
        }

        private static Image _babyLouieShootDownRightPole;

        public static Image BabyLouieShootDownRightPole
        {
            get
            {
                if (_babyLouieShootDownRightPole == null)
                {
                    _babyLouieShootDownRightPole = Properties.Resources.baby_louie_shoot_down_pole_right;
                }
                return _babyLouieShootDownRightPole;
            }
        }

        private static Image _babyLouieShootUpRightPole;

        public static Image BabyLouieShootUpRightPole
        {
            get
            {
                if (_babyLouieShootUpRightPole == null)
                {
                    _babyLouieShootUpRightPole = Properties.Resources.baby_louie_shoot_up_pole_right;
                }
                return _babyLouieShootUpRightPole;
            }
        }

        private static Image _babyLouieShootDownLeftPole;

        public static Image BabyLouieShootDownLeftPole
        {
            get
            {
                if (_babyLouieShootDownLeftPole == null)
                {
                    _babyLouieShootDownLeftPole = Properties.Resources.baby_louie_shoot_down_pole_left;
                }
                return _babyLouieShootDownLeftPole;
            }
        }

        private static Image _babyLouieShootUpLeftPole;

        public static Image BabyLouieShootUpLeftPole
        {
            get
            {
                if (_babyLouieShootUpLeftPole == null)
                {
                    _babyLouieShootUpLeftPole = Properties.Resources.baby_louie_shoot_up_pole_left;
                }
                return _babyLouieShootUpLeftPole;
            }
        }

        private static Image _babyLouieShootPoleLeft;

        public static Image BabyLouieShootPoleLeft
        {
            get
            {
                if (_babyLouieShootPoleLeft == null)
                {
                    _babyLouieShootPoleLeft = Properties.Resources.baby_louie_shoot_left_pole;
                }
                return _babyLouieShootPoleLeft;
            }
        }

        private static Image _babyLouieShootPoleRight;

        public static Image BabyLouieShootPoleRight
        {
            get
            {
                if (_babyLouieShootPoleRight == null)
                {
                    _babyLouieShootPoleRight = Properties.Resources.baby_louie_shoot_right_pole;
                }
                return _babyLouieShootPoleRight;
            }
        }

        private static Image _babyLouieLookUp;

        public static Image BabyLouieLookUp
        {
            get
            {
                if (_babyLouieLookUp == null)
                {
                    _babyLouieLookUp = Properties.Resources.baby_louie_look_up;
                }
                return _babyLouieLookUp;
            }
        }

        public static Image BabyLouieEnterDoor1
        {
            get
            {
                return BabyLouieDoorEnterSprites[0];
            }
        }

        public static Image BabyLouieStunned
        {
            get
            {
                return BabyLouieDead1;
            }
        }

        private static Image _babyLouieStandRight;

        public static Image BabyLouieStandRight
        {
            get
            {
                if (_babyLouieStandRight == null)
                {
                    _babyLouieStandRight = Properties.Resources.baby_louie_stand_right;
                }
                return _babyLouieStandRight;
            }
        }

        private static Image _babyLouieStandLeft;

        public static Image BabyLouieStandLeft
        {
            get
            {
                if (_babyLouieStandLeft == null)
                {
                    _babyLouieStandLeft = Properties.Resources.baby_louie_stand_left;
                }
                return _babyLouieStandLeft;
            }
        }

        private static Image _babyLouieFallRight;

        public static Image BabyLouieFallRight
        {
            get
            {
                if (_babyLouieFallRight == null)
                {
                    _babyLouieFallRight = Properties.Resources.baby_louie_fall_right;
                }
                return _babyLouieFallRight;
            }
        }

        private static Image _babyLouieFallLeft;

        public static Image BabyLouieFallLeft
        {
            get
            {
                if (_babyLouieFallLeft == null)
                {
                    _babyLouieFallLeft = Properties.Resources.baby_louie_fall_left;
                }
                return _babyLouieFallLeft;
            }
        }

        private static Image _babyLouieJumpLeft1;

        public static Image BabyLouieJumpLeft1
        {
            get
            {
                if (_babyLouieJumpLeft1 == null)
                {
                    _babyLouieJumpLeft1 = Properties.Resources.baby_louie_jump_left1;
                }
                return _babyLouieJumpLeft1;
            }
        }

        private static Image _babyLouieJumpRight1;

        public static Image BabyLouieJumpRight1
        {
            get
            {
                if (_babyLouieJumpRight1 == null)
                {
                    _babyLouieJumpRight1 = Properties.Resources.baby_louie_jump_right1;
                }
                return _babyLouieJumpRight1;
            }
        }

        private static Image _babyLouieHangLeft;

        public static Image BabyLouieHangLeft
        {
            get
            {
                if (_babyLouieHangLeft == null)
                {
                    _babyLouieHangLeft = Properties.Resources.baby_louie_wall_hang_left;
                }
                return _babyLouieHangLeft;
            }
        }

        private static Image _babyLouieHangRight;

        public static Image BabyLouieHangRight
        {
            get
            {
                if (_babyLouieHangRight == null)
                {
                    _babyLouieHangRight = Properties.Resources.baby_louie_wall_hang_right;
                }
                return _babyLouieHangRight;
            }
        }

        private static Image _babyLouieDead1;

        public static Image BabyLouieDead1
        {
            get
            {
                if (_babyLouieDead1 == null)
                {
                    _babyLouieDead1 = Properties.Resources.baby_louie_dead1;
                }
                return _babyLouieDead1;
            }
        }

        private static Image _babyLouieDead2;

        public static Image BabyLouieDead2
        {
            get
            {
                if (_babyLouieDead2 == null)
                {
                    _babyLouieDead2 = Properties.Resources.baby_louie_dead2;
                }
                return _babyLouieDead2;
            }
        }

        #endregion

        #region Council Page

        private static Image[] _councilPagePogoRightSprites;

        public static Image[] CouncilPagePogoRightSprites
        {
            get
            {
                if (_councilPagePogoRightSprites == null)
                {
                    _councilPagePogoRightSprites = new Image[]
                    {
                        Properties.Resources.council_page_pogo_right1,
                        Properties.Resources.council_page_pogo_right2
                    };
                }
                return _councilPagePogoRightSprites;
            }
        }

        private static Image[] _councilPagePogoLeftSprites;

        public static Image[] CouncilPagePogoLeftSprites
        {
            get
            {
                if (_councilPagePogoLeftSprites == null)
                {
                    _councilPagePogoLeftSprites = new Image[]
                    {
                        Properties.Resources.council_page_pogo_left1,
                        Properties.Resources.council_page_pogo_left2
                    };
                }
                return _councilPagePogoLeftSprites;
            }
        }

        private static Image[] _councilPageRunRightSprites;

        public static Image[] CouncilPageRunRightSprites
        {
            get
            {
                if (_councilPageRunRightSprites == null)
                {
                    _councilPageRunRightSprites = new Image[]
                    {
                        Properties.Resources.council_page_run_right1,
                        Properties.Resources.council_page_run_right2,
                        Properties.Resources.council_page_run_right3,
                        Properties.Resources.council_page_run_right4
                    };
                }
                return _councilPageRunRightSprites;
            }
        }

        private static Image[] _councilPageRunLeftSprites;

        public static Image[] CouncilPageRunLeftSprites
        {
            get
            {
                if (_councilPageRunLeftSprites == null)
                {
                    _councilPageRunLeftSprites = new Image[]
                    {
                        Properties.Resources.council_page_run_left1,
                        Properties.Resources.council_page_run_left2,
                        Properties.Resources.council_page_run_left3,
                        Properties.Resources.council_page_run_left4
                    };
                }
                return _councilPageRunLeftSprites;
            }
        }

        private static Image[] _councilPageClimbRightSprites;

        public static Image[] CouncilPageClimbRightSprites
        {
            get
            {
                if (_councilPageClimbRightSprites == null)
                {
                    _councilPageClimbRightSprites = new Image[]
                    {
                        Properties.Resources.council_page_wall_climb_right1,
                        Properties.Resources.council_page_wall_climb_right2,
                        Properties.Resources.council_page_wall_climb_right3,
                        Properties.Resources.council_page_wall_climb_right4
                    };
                }
                return _councilPageClimbRightSprites;
            }
        }

        private static Image[] _councilPageClimbLeftSprites;

        public static Image[] CouncilPageClimbLeftSprites
        {
            get
            {
                if (_councilPageClimbLeftSprites == null)
                {
                    _councilPageClimbLeftSprites = new Image[]
                    {
                        Properties.Resources.council_page_wall_climb_left1,
                        Properties.Resources.council_page_wall_climb_left2,
                        Properties.Resources.council_page_wall_climb_left3,
                        Properties.Resources.council_page_wall_climb_left4
                    };
                }
                return _councilPageClimbLeftSprites;
            }
        }

        private static Image[] _councilPageClimbUpPoleRightSprites;

        public static Image[] CouncilPageClimbUpPoleRightSprites
        {
            get
            {
                if (_councilPageClimbUpPoleRightSprites == null)
                {
                    _councilPageClimbUpPoleRightSprites = new Image[]
                    {
                        Properties.Resources.council_page_pole_left1,
                        Properties.Resources.council_page_pole_left2,
                        Properties.Resources.council_page_pole_left3
                    };
                }
                return _councilPageClimbUpPoleRightSprites;
            }
        }

        private static Image[] _councilPageClimbUpPoleLeftSprites;

        public static Image[] CouncilPageClimbUpPoleLeftSprites
        {
            get
            {
                if (_councilPageClimbUpPoleLeftSprites == null)
                {
                    _councilPageClimbUpPoleLeftSprites = new Image[]
                    {
                        Properties.Resources.council_page_pole_right1,
                        Properties.Resources.council_page_pole_right2,
                        Properties.Resources.council_page_pole_right3
                    };
                }
                return _councilPageClimbUpPoleLeftSprites;
            }
        }

        private static Image[] _councilPageClimbDownPoleSprites;

        public static Image[] CouncilPageClimbDownPoleSprites
        {
            get
            {
                if (_councilPageClimbDownPoleSprites == null)
                {
                    _councilPageClimbDownPoleSprites = new Image[]
                    {
                        Properties.Resources.council_page_shimmy_down1,
                        Properties.Resources.council_page_shimmy_down2,
                        Properties.Resources.council_page_shimmy_down3,
                        Properties.Resources.council_page_shimmy_down4
                    };
                }
                return _councilPageClimbDownPoleSprites;
            }
        }

        private static Image[] _councilPageLookDownSprites;

        public static Image[] CouncilPageLookDownSprites
        {
            get
            {
                if (_councilPageLookDownSprites == null)
                {
                    var duckImage = Properties.Resources.council_page_duck;
                    _councilPageLookDownSprites = new Image[]
                    {
                        duckImage,
                        duckImage
                    };
                }
                return _councilPageLookDownSprites;
            }
        }

        private static Image[] _councilPageDoorEnterSprites;

        public static Image[] CouncilPageDoorEnterSprites
        {
            get
            {
                if (_councilPageDoorEnterSprites == null)
                {
                    _councilPageDoorEnterSprites = new Image[]
                    {
                        Properties.Resources.council_page_walk_through_door1,
                        Properties.Resources.council_page_walk_through_door2,
                        Properties.Resources.council_page_walk_through_door3,
                        Properties.Resources.council_page_walk_through_door4,
                        Properties.Resources.council_page_walk_through_door5
                    };
                }
                return _councilPageDoorEnterSprites;
            }
        }

        private static Image _councilPageShootUpAerial;

        public static Image CouncilPageShootUpAerial
        {
            get
            {
                if (_councilPageShootUpAerial == null)
                {
                    _councilPageShootUpAerial = Properties.Resources.council_page_shoot_up_aerial;
                }
                return _councilPageShootUpAerial;
            }
        }

        private static Image _councilPageShootDownAerial;

        public static Image CouncilPageShootDownAerial
        {
            get
            {
                if (_councilPageShootDownAerial == null)
                {
                    _councilPageShootDownAerial = Properties.Resources.council_page_shoot_down_aerial;
                }
                return _councilPageShootDownAerial;
            }
        }

        private static Image _councilPageShootRightAerial;

        public static Image CouncilPageShootRightAerial
        {
            get
            {
                if (_councilPageShootRightAerial == null)
                {
                    _councilPageShootRightAerial = Properties.Resources.council_page_shoot_right_aerial;
                }
                return _councilPageShootRightAerial;
            }
        }

        private static Image _councilPageShootLeftAerial;

        public static Image CouncilPageShootLeftAerial
        {
            get
            {
                if (_councilPageShootLeftAerial == null)
                {
                    _councilPageShootLeftAerial = Properties.Resources.council_page_shoot_left_aerial;
                }
                return _councilPageShootLeftAerial;
            }
        }

        private static Image _councilPageShootUp;

        public static Image CouncilPageShootUp
        {
            get
            {
                if (_councilPageShootUp == null)
                {
                    _councilPageShootUp = Properties.Resources.council_page_shoot_up_standing;
                }
                return _councilPageShootUp;
            }
        }

        private static Image _councilPageShootLeft;

        public static Image CouncilPageShootLeft
        {
            get
            {
                if (_councilPageShootLeft == null)
                {
                    _councilPageShootLeft = Properties.Resources.council_page_shoot_left_standing;
                }
                return _councilPageShootLeft;
            }
        }

        private static Image _councilPageShootRight;

        public static Image CouncilPageShootRight
        {
            get
            {
                if (_councilPageShootRight == null)
                {
                    _councilPageShootRight = Properties.Resources.council_page_shoot_right_standing;
                }
                return _councilPageShootRight;
            }
        }

        private static Image _councilPageShootDownRightPole;

        public static Image CouncilPageShootDownRightPole
        {
            get
            {
                if (_councilPageShootDownRightPole == null)
                {
                    _councilPageShootDownRightPole = Properties.Resources.council_page_shoot_down_pole_right;
                }
                return _councilPageShootDownRightPole;
            }
        }

        private static Image _councilPageShootUpRightPole;

        public static Image CouncilPageShootUpRightPole
        {
            get
            {
                if (_councilPageShootUpRightPole == null)
                {
                    _councilPageShootUpRightPole = Properties.Resources.council_page_shoot_up_pole_right;
                }
                return _councilPageShootUpRightPole;
            }
        }

        private static Image _councilPageShootDownLeftPole;

        public static Image CouncilPageShootDownLeftPole
        {
            get
            {
                if (_councilPageShootDownLeftPole == null)
                {
                    _councilPageShootDownLeftPole = Properties.Resources.council_page_shoot_down_pole_left;
                }
                return _councilPageShootDownLeftPole;
            }
        }

        private static Image _councilPageShootUpLeftPole;

        public static Image CouncilPageShootUpLeftPole
        {
            get
            {
                if (_councilPageShootUpLeftPole == null)
                {
                    _councilPageShootUpLeftPole = Properties.Resources.council_page_shoot_up_pole_left;
                }
                return _councilPageShootUpLeftPole;
            }
        }

        private static Image _councilPageShootPoleLeft;

        public static Image CouncilPageShootPoleLeft
        {
            get
            {
                if (_councilPageShootPoleLeft == null)
                {
                    _councilPageShootPoleLeft = Properties.Resources.council_page_shoot_left_pole;
                }
                return _councilPageShootPoleLeft;
            }
        }

        private static Image _councilPageShootPoleRight;

        public static Image CouncilPageShootPoleRight
        {
            get
            {
                if (_councilPageShootPoleRight == null)
                {
                    _councilPageShootPoleRight = Properties.Resources.council_page_shoot_right_pole;
                }
                return _councilPageShootPoleRight;
            }
        }

        private static Image _councilPageLookUp;

        public static Image CouncilPageLookUp
        {
            get
            {
                if (_councilPageLookUp == null)
                {
                    _councilPageLookUp = Properties.Resources.council_page_look_up;
                }
                return _councilPageLookUp;
            }
        }

        public static Image CouncilPageEnterDoor1
        {
            get
            {
                return CouncilPageDoorEnterSprites[0];
            }
        }

        public static Image CouncilPageStunned
        {
            get
            {
                return CouncilPageDead1;
            }
        }

        private static Image _councilPageStandRight;

        public static Image CouncilPageStandRight
        {
            get
            {
                if (_councilPageStandRight == null)
                {
                    _councilPageStandRight = Properties.Resources.council_page_stand_right;
                }
                return _councilPageStandRight;
            }
        }

        private static Image _councilPageStandLeft;

        public static Image CouncilPageStandLeft
        {
            get
            {
                if (_councilPageStandLeft == null)
                {
                    _councilPageStandLeft = Properties.Resources.council_page_stand_left;
                }
                return _councilPageStandLeft;
            }
        }

        private static Image _councilPageFallRight;

        public static Image CouncilPageFallRight
        {
            get
            {
                if (_councilPageFallRight == null)
                {
                    _councilPageFallRight = Properties.Resources.council_page_fall_right;
                }
                return _councilPageFallRight;
            }
        }

        private static Image _councilPageFallLeft;

        public static Image CouncilPageFallLeft
        {
            get
            {
                if (_councilPageFallLeft == null)
                {
                    _councilPageFallLeft = Properties.Resources.council_page_fall_left;
                }
                return _councilPageFallLeft;
            }
        }

        private static Image _councilPageJumpLeft1;

        public static Image CouncilPageJumpLeft1
        {
            get
            {
                if (_councilPageJumpLeft1 == null)
                {
                    _councilPageJumpLeft1 = Properties.Resources.council_page_jump_left1;
                }
                return _councilPageJumpLeft1;
            }
        }

        private static Image _councilPageJumpRight1;

        public static Image CouncilPageJumpRight1
        {
            get
            {
                if (_councilPageJumpRight1 == null)
                {
                    _councilPageJumpRight1 = Properties.Resources.council_page_jump_right1;
                }
                return _councilPageJumpRight1;
            }
        }

        private static Image _councilPageHangLeft;

        public static Image CouncilPageHangLeft
        {
            get
            {
                if (_councilPageHangLeft == null)
                {
                    _councilPageHangLeft = Properties.Resources.council_page_wall_hang_left;
                }
                return _councilPageHangLeft;
            }
        }

        private static Image _councilPageHangRight;

        public static Image CouncilPageHangRight
        {
            get
            {
                if (_councilPageHangRight == null)
                {
                    _councilPageHangRight = Properties.Resources.council_page_wall_hang_right;
                }
                return _councilPageHangRight;
            }
        }

        private static Image _councilPageDead1;

        public static Image CouncilPageDead1
        {
            get
            {
                if (_councilPageDead1 == null)
                {
                    _councilPageDead1 = Properties.Resources.council_page_dead1;
                }
                return _councilPageDead1;
            }
        }

        private static Image _councilPageDead2;

        public static Image CouncilPageDead2
        {
            get
            {
                if (_councilPageDead2 == null)
                {
                    _councilPageDead2 = Properties.Resources.council_page_dead2;
                }
                return _councilPageDead2;
            }
        }

        #endregion

        #region K Chirps

        private static Image[] _kChirpsPogoRightSprites;

        public static Image[] KChirpsPogoRightSprites
        {
            get
            {
                if (_kChirpsPogoRightSprites == null)
                {
                    _kChirpsPogoRightSprites = new Image[]
                    {
                        Properties.Resources.keen_dreams_pogo_right1,
                        Properties.Resources.keen_dreams_pogo_right2
                    };
                }
                return _kChirpsPogoRightSprites;
            }
        }

        private static Image[] _kChirpsPogoLeftSprites;

        public static Image[] KChirpsPogoLeftSprites
        {
            get
            {
                if (_kChirpsPogoLeftSprites == null)
                {
                    _kChirpsPogoLeftSprites = new Image[]
                    {
                        Properties.Resources.keen_dreams_pogo_left1,
                        Properties.Resources.keen_dreams_pogo_left2
                    };
                }
                return _kChirpsPogoLeftSprites;
            }
        }

        private static Image[] _kChirpsRunRightSprites;

        public static Image[] KChirpsRunRightSprites
        {
            get
            {
                if (_kChirpsRunRightSprites == null)
                {
                    _kChirpsRunRightSprites = new Image[]
                    {
                        Properties.Resources.keen_dreams_run_right1,
                        Properties.Resources.keen_dreams_run_right2,
                        Properties.Resources.keen_dreams_run_right3,
                        Properties.Resources.keen_dreams_run_right4
                    };
                }
                return _kChirpsRunRightSprites;
            }
        }

        private static Image[] _kChirpsRunLeftSprites;

        public static Image[] KChirpsRunLeftSprites
        {
            get
            {
                if (_kChirpsRunLeftSprites == null)
                {
                    _kChirpsRunLeftSprites = new Image[]
                    {
                        Properties.Resources.keen_dreams_run_left1,
                        Properties.Resources.keen_dreams_run_left2,
                        Properties.Resources.keen_dreams_run_left3,
                        Properties.Resources.keen_dreams_run_left4
                    };
                }
                return _kChirpsRunLeftSprites;
            }
        }

        private static Image[] _kChirpsClimbRightSprites;

        public static Image[] KChirpsClimbRightSprites
        {
            get
            {
                if (_kChirpsClimbRightSprites == null)
                {
                    _kChirpsClimbRightSprites = new Image[]
                    {
                        Properties.Resources.keen_dreams_wall_climb_right1,
                        Properties.Resources.keen_dreams_wall_climb_right2,
                        Properties.Resources.keen_dreams_wall_climb_right3,
                        Properties.Resources.keen_dreams_wall_climb_right4
                    };
                }
                return _kChirpsClimbRightSprites;
            }
        }

        private static Image[] _kChirpsClimbLeftSprites;

        public static Image[] KChirpsClimbLeftSprites
        {
            get
            {
                if (_kChirpsClimbLeftSprites == null)
                {
                    _kChirpsClimbLeftSprites = new Image[]
                    {
                        Properties.Resources.keen_dreams_wall_climb_left1,
                        Properties.Resources.keen_dreams_wall_climb_left2,
                        Properties.Resources.keen_dreams_wall_climb_left3,
                        Properties.Resources.keen_dreams_wall_climb_left4
                    };
                }
                return _kChirpsClimbLeftSprites;
            }
        }

        private static Image[] _kChirpsClimbUpPoleRightSprites;

        public static Image[] KChirpsClimbUpPoleRightSprites
        {
            get
            {
                if (_kChirpsClimbUpPoleRightSprites == null)
                {
                    _kChirpsClimbUpPoleRightSprites = new Image[]
                    {
                        Properties.Resources.keen_dreams_pole_left1,
                        Properties.Resources.keen_dreams_pole_left2,
                        Properties.Resources.keen_dreams_pole_left3
                    };
                }
                return _kChirpsClimbUpPoleRightSprites;
            }
        }

        private static Image[] _kChirpsClimbUpPoleLeftSprites;

        public static Image[] KChirpsClimbUpPoleLeftSprites
        {
            get
            {
                if (_kChirpsClimbUpPoleLeftSprites == null)
                {
                    _kChirpsClimbUpPoleLeftSprites = new Image[]
                    {
                        Properties.Resources.keen_dreams_pole_right1,
                        Properties.Resources.keen_dreams_pole_right2,
                        Properties.Resources.keen_dreams_pole_right3
                    };
                }
                return _kChirpsClimbUpPoleLeftSprites;
            }
        }

        private static Image[] _kChirpsClimbDownPoleSprites;

        public static Image[] KChirpsClimbDownPoleSprites
        {
            get
            {
                if (_kChirpsClimbDownPoleSprites == null)
                {
                    _kChirpsClimbDownPoleSprites = new Image[]
                    {
                        Properties.Resources.keen_dreams_shimmy_down1,
                        Properties.Resources.keen_dreams_shimmy_down2,
                        Properties.Resources.keen_dreams_shimmy_down3,
                        Properties.Resources.keen_dreams_shimmy_down4
                    };
                }
                return _kChirpsClimbDownPoleSprites;
            }
        }

        private static Image[] _kChirpsLookDownSprites;

        public static Image[] KChirpsLookDownSprites
        {
            get
            {
                if (_kChirpsLookDownSprites == null)
                {
                    var duckImage = Properties.Resources.keen_dreams_duck;
                    _kChirpsLookDownSprites = new Image[]
                    {
                        duckImage,
                        duckImage
                    };
                }
                return _kChirpsLookDownSprites;
            }
        }

        private static Image[] _kChirpsDoorEnterSprites;

        public static Image[] KChirpsDoorEnterSprites
        {
            get
            {
                if (_kChirpsDoorEnterSprites == null)
                {
                    _kChirpsDoorEnterSprites = new Image[]
                    {
                        Properties.Resources.keen_dreams_walk_through_door1,
                        Properties.Resources.keen_dreams_walk_through_door2,
                        Properties.Resources.keen_dreams_walk_through_door3,
                        Properties.Resources.keen_dreams_walk_through_door4,
                        Properties.Resources.keen_dreams_walk_through_door5
                    };
                }
                return _kChirpsDoorEnterSprites;
            }
        }

        private static Image _kChirpsShootUpAerial;

        public static Image KChirpsShootUpAerial
        {
            get
            {
                if (_kChirpsShootUpAerial == null)
                {
                    _kChirpsShootUpAerial = Properties.Resources.keen_dreams_shoot_up_aerial;
                }
                return _kChirpsShootUpAerial;
            }
        }

        private static Image _kChirpsShootDownAerial;

        public static Image KChirpsShootDownAerial
        {
            get
            {
                if (_kChirpsShootDownAerial == null)
                {
                    _kChirpsShootDownAerial = Properties.Resources.keen_dreams_shoot_down_aerial;
                }
                return _kChirpsShootDownAerial;
            }
        }

        private static Image _kChirpsShootRightAerial;

        public static Image KChirpsShootRightAerial
        {
            get
            {
                if (_kChirpsShootRightAerial == null)
                {
                    _kChirpsShootRightAerial = Properties.Resources.keen_dreams_shoot_right_aerial;
                }
                return _kChirpsShootRightAerial;
            }
        }

        private static Image _kChirpsShootLeftAerial;

        public static Image KChirpsShootLeftAerial
        {
            get
            {
                if (_kChirpsShootLeftAerial == null)
                {
                    _kChirpsShootLeftAerial = Properties.Resources.keen_dreams_shoot_left_aerial;
                }
                return _kChirpsShootLeftAerial;
            }
        }

        private static Image _kChirpsShootUp;

        public static Image KChirpsShootUp
        {
            get
            {
                if (_kChirpsShootUp == null)
                {
                    _kChirpsShootUp = Properties.Resources.keen_dreams_shoot_up_standing;
                }
                return _kChirpsShootUp;
            }
        }

        private static Image _kChirpsShootLeft;

        public static Image KChirpsShootLeft
        {
            get
            {
                if (_kChirpsShootLeft == null)
                {
                    _kChirpsShootLeft = Properties.Resources.keen_dreams_shoot_left_standing;
                }
                return _kChirpsShootLeft;
            }
        }

        private static Image _kChirpsShootRight;

        public static Image KChirpsShootRight
        {
            get
            {
                if (_kChirpsShootRight == null)
                {
                    _kChirpsShootRight = Properties.Resources.keen_dreams_shoot_right_standing;
                }
                return _kChirpsShootRight;
            }
        }

        private static Image _kChirpsShootDownRightPole;

        public static Image KChirpsShootDownRightPole
        {
            get
            {
                if (_kChirpsShootDownRightPole == null)
                {
                    _kChirpsShootDownRightPole = Properties.Resources.keen_dreams_shoot_down_pole_right;
                }
                return _kChirpsShootDownRightPole;
            }
        }

        private static Image _kChirpsShootUpRightPole;

        public static Image KChirpsShootUpRightPole
        {
            get
            {
                if (_kChirpsShootUpRightPole == null)
                {
                    _kChirpsShootUpRightPole = Properties.Resources.keen_dreams_shoot_up_pole_right;
                }
                return _kChirpsShootUpRightPole;
            }
        }

        private static Image _kChirpsShootDownLeftPole;

        public static Image KChirpsShootDownLeftPole
        {
            get
            {
                if (_kChirpsShootDownLeftPole == null)
                {
                    _kChirpsShootDownLeftPole = Properties.Resources.keen_dreams_shoot_down_pole_left;
                }
                return _kChirpsShootDownLeftPole;
            }
        }

        private static Image _kChirpsShootUpLeftPole;

        public static Image KChirpsShootUpLeftPole
        {
            get
            {
                if (_kChirpsShootUpLeftPole == null)
                {
                    _kChirpsShootUpLeftPole = Properties.Resources.keen_dreams_shoot_up_pole_left;
                }
                return _kChirpsShootUpLeftPole;
            }
        }

        private static Image _kChirpsShootPoleLeft;

        public static Image KChirpsShootPoleLeft
        {
            get
            {
                if (_kChirpsShootPoleLeft == null)
                {
                    _kChirpsShootPoleLeft = Properties.Resources.keen_dreams_shoot_left_pole;
                }
                return _kChirpsShootPoleLeft;
            }
        }

        private static Image _kChirpsShootPoleRight;

        public static Image KChirpsShootPoleRight
        {
            get
            {
                if (_kChirpsShootPoleRight == null)
                {
                    _kChirpsShootPoleRight = Properties.Resources.keen_dreams_shoot_right_pole;
                }
                return _kChirpsShootPoleRight;
            }
        }

        private static Image _kChirpsLookUp;

        public static Image KChirpsLookUp
        {
            get
            {
                if (_kChirpsLookUp == null)
                {
                    _kChirpsLookUp = Properties.Resources.keen_dreams_look_up;
                }
                return _kChirpsLookUp;
            }
        }

        public static Image KChirpsEnterDoor1
        {
            get
            {
                return KChirpsDoorEnterSprites[0];
            }
        }

        public static Image KChirpsStunned
        {
            get
            {
                return KChirpsDead1;
            }
        }

        private static Image _kChirpsStandRight;

        public static Image KChirpsStandRight
        {
            get
            {
                if (_kChirpsStandRight == null)
                {
                    _kChirpsStandRight = Properties.Resources.keen_dreams_stand_right;
                }
                return _kChirpsStandRight;
            }
        }

        private static Image _kChirpsStandLeft;

        public static Image KChirpsStandLeft
        {
            get
            {
                if (_kChirpsStandLeft == null)
                {
                    _kChirpsStandLeft = Properties.Resources.keen_dreams_stand_left;
                }
                return _kChirpsStandLeft;
            }
        }

        private static Image _kChirpsFallRight;

        public static Image KChirpsFallRight
        {
            get
            {
                if (_kChirpsFallRight == null)
                {
                    _kChirpsFallRight = Properties.Resources.keen_dreams_fall_right;
                }
                return _kChirpsFallRight;
            }
        }

        private static Image _kChirpsFallLeft;

        public static Image KChirpsFallLeft
        {
            get
            {
                if (_kChirpsFallLeft == null)
                {
                    _kChirpsFallLeft = Properties.Resources.keen_dreams_fall_left;
                }
                return _kChirpsFallLeft;
            }
        }

        private static Image _kChirpsJumpLeft1;

        public static Image KChirpsJumpLeft1
        {
            get
            {
                if (_kChirpsJumpLeft1 == null)
                {
                    _kChirpsJumpLeft1 = Properties.Resources.keen_dreams_jump_left1;
                }
                return _kChirpsJumpLeft1;
            }
        }

        private static Image _kChirpsJumpRight1;

        public static Image KChirpsJumpRight1
        {
            get
            {
                if (_kChirpsJumpRight1 == null)
                {
                    _kChirpsJumpRight1 = Properties.Resources.keen_dreams_jump_right1;
                }
                return _kChirpsJumpRight1;
            }
        }

        private static Image _kChirpsHangLeft;

        public static Image KChirpsHangLeft
        {
            get
            {
                if (_kChirpsHangLeft == null)
                {
                    _kChirpsHangLeft = Properties.Resources.keen_dreams_wall_hang_left;
                }
                return _kChirpsHangLeft;
            }
        }

        private static Image _kChirpsHangRight;

        public static Image KChirpsHangRight
        {
            get
            {
                if (_kChirpsHangRight == null)
                {
                    _kChirpsHangRight = Properties.Resources.keen_dreams_wall_hang_right;
                }
                return _kChirpsHangRight;
            }
        }

        private static Image _kChirpsDead1;

        public static Image KChirpsDead1
        {
            get
            {
                if (_kChirpsDead1 == null)
                {
                    _kChirpsDead1 = Properties.Resources.keen_dreams_dead1;
                }
                return _kChirpsDead1;
            }
        }

        private static Image _kChirpsDead2;

        public static Image KChirpsDead2
        {
            get
            {
                if (_kChirpsDead2 == null)
                {
                    _kChirpsDead2 = Properties.Resources.keen_dreams_dead2;
                }
                return _kChirpsDead2;
            }
        }

        #endregion

        #region Loco Yorp

        private static Image[] _locoYorpPogoRightSprites;

        public static Image[] LocoYorpPogoRightSprites
        {
            get
            {
                if (_locoYorpPogoRightSprites == null)
                {
                    _locoYorpPogoRightSprites = new Image[]
                    {
                        Properties.Resources.yorp_pogo_right1,
                        Properties.Resources.yorp_pogo_right2
                    };
                }
                return _locoYorpPogoRightSprites;
            }
        }

        private static Image[] _locoYorpPogoLeftSprites;

        public static Image[] LocoYorpPogoLeftSprites
        {
            get
            {
                if (_locoYorpPogoLeftSprites == null)
                {
                    _locoYorpPogoLeftSprites = new Image[]
                    {
                        Properties.Resources.yorp_pogo_left1,
                        Properties.Resources.yorp_pogo_left2
                    };
                }
                return _locoYorpPogoLeftSprites;
            }
        }

        private static Image[] _locoYorpRunRightSprites;

        public static Image[] LocoYorpRunRightSprites
        {
            get
            {
                if (_locoYorpRunRightSprites == null)
                {
                    _locoYorpRunRightSprites = new Image[]
                    {
                        Properties.Resources.yorp_run_right1,
                        Properties.Resources.yorp_run_right2,
                        Properties.Resources.yorp_run_right3,
                        Properties.Resources.yorp_run_right4
                    };
                }
                return _locoYorpRunRightSprites;
            }
        }

        private static Image[] _locoYorpRunLeftSprites;

        public static Image[] LocoYorpRunLeftSprites
        {
            get
            {
                if (_locoYorpRunLeftSprites == null)
                {
                    _locoYorpRunLeftSprites = new Image[]
                    {
                        Properties.Resources.yorp_run_left1,
                        Properties.Resources.yorp_run_left2,
                        Properties.Resources.yorp_run_left3,
                        Properties.Resources.yorp_run_left4
                    };
                }
                return _locoYorpRunLeftSprites;
            }
        }

        private static Image[] _locoYorpClimbRightSprites;

        public static Image[] LocoYorpClimbRightSprites
        {
            get
            {
                if (_locoYorpClimbRightSprites == null)
                {
                    _locoYorpClimbRightSprites = new Image[]
                    {
                        Properties.Resources.yorp_wall_climb_right1,
                        Properties.Resources.yorp_wall_climb_right2,
                        Properties.Resources.yorp_wall_climb_right3,
                        Properties.Resources.yorp_wall_climb_right4
                    };
                }
                return _locoYorpClimbRightSprites;
            }
        }

        private static Image[] _locoYorpClimbLeftSprites;

        public static Image[] LocoYorpClimbLeftSprites
        {
            get
            {
                if (_locoYorpClimbLeftSprites == null)
                {
                    _locoYorpClimbLeftSprites = new Image[]
                    {
                        Properties.Resources.yorp_wall_climb_left1,
                        Properties.Resources.yorp_wall_climb_left2,
                        Properties.Resources.yorp_wall_climb_left3,
                        Properties.Resources.yorp_wall_climb_left4
                    };
                }
                return _locoYorpClimbLeftSprites;
            }
        }

        private static Image[] _locoYorpClimbUpPoleRightSprites;

        public static Image[] LocoYorpClimbUpPoleRightSprites
        {
            get
            {
                if (_locoYorpClimbUpPoleRightSprites == null)
                {
                    _locoYorpClimbUpPoleRightSprites = new Image[]
                    {
                        Properties.Resources.yorp_pole_climb_left1,
                        Properties.Resources.yorp_pole_climb_left2,
                        Properties.Resources.yorp_pole_climb_left3
                    };
                }
                return _locoYorpClimbUpPoleRightSprites;
            }
        }

        private static Image[] _locoYorpClimbUpPoleLeftSprites;

        public static Image[] LocoYorpClimbUpPoleLeftSprites
        {
            get
            {
                if (_locoYorpClimbUpPoleLeftSprites == null)
                {
                    _locoYorpClimbUpPoleLeftSprites = new Image[]
                    {
                        Properties.Resources.yorp_pole_climb_right1,
                        Properties.Resources.yorp_pole_climb_right2,
                        Properties.Resources.yorp_pole_climb_right3
                    };
                }
                return _locoYorpClimbUpPoleLeftSprites;
            }
        }

        private static Image[] _locoYorpClimbDownPoleSprites;

        public static Image[] LocoYorpClimbDownPoleSprites
        {
            get
            {
                if (_locoYorpClimbDownPoleSprites == null)
                {
                    _locoYorpClimbDownPoleSprites = new Image[]
                    {
                        Properties.Resources.yorp_shimmy_down1,
                        Properties.Resources.yorp_shimmy_down2,
                        Properties.Resources.yorp_shimmy_down3,
                        Properties.Resources.yorp_shimmy_down4
                    };
                }
                return _locoYorpClimbDownPoleSprites;
            }
        }

        private static Image[] _locoYorpLookDownSprites;

        public static Image[] LocoYorpLookDownSprites
        {
            get
            {
                if (_locoYorpLookDownSprites == null)
                {
                    var duckImage = Properties.Resources.yorp_duck;
                    _locoYorpLookDownSprites = new Image[]
                    {
                        duckImage,
                        duckImage
                    };
                }
                return _locoYorpLookDownSprites;
            }
        }

        private static Image[] _locoYorpDoorEnterSprites;

        public static Image[] LocoYorpDoorEnterSprites
        {
            get
            {
                if (_locoYorpDoorEnterSprites == null)
                {
                    _locoYorpDoorEnterSprites = new Image[]
                    {
                        Properties.Resources.yorp_walk_through_door1,
                        Properties.Resources.yorp_walk_through_door2,
                        Properties.Resources.yorp_walk_through_door3,
                        Properties.Resources.yorp_walk_through_door4,
                        Properties.Resources.yorp_walk_through_door5
                    };
                }
                return _locoYorpDoorEnterSprites;
            }
        }

        private static Image _locoYorpShootUpAerial;

        public static Image LocoYorpShootUpAerial
        {
            get
            {
                if (_locoYorpShootUpAerial == null)
                {
                    _locoYorpShootUpAerial = Properties.Resources.yorp_shoot_up_aerial;
                }
                return _locoYorpShootUpAerial;
            }
        }

        private static Image _locoYorpShootDownAerial;

        public static Image LocoYorpShootDownAerial
        {
            get
            {
                if (_locoYorpShootDownAerial == null)
                {
                    _locoYorpShootDownAerial = Properties.Resources.yorp_shoot_down_aerial;
                }
                return _locoYorpShootDownAerial;
            }
        }

        private static Image _locoYorpShootRightAerial;

        public static Image LocoYorpShootRightAerial
        {
            get
            {
                if (_locoYorpShootRightAerial == null)
                {
                    _locoYorpShootRightAerial = Properties.Resources.yorp_shoot_right_aerial;
                }
                return _locoYorpShootRightAerial;
            }
        }

        private static Image _locoYorpShootLeftAerial;

        public static Image LocoYorpShootLeftAerial
        {
            get
            {
                if (_locoYorpShootLeftAerial == null)
                {
                    _locoYorpShootLeftAerial = Properties.Resources.yorp_shoot_left_aerial;
                }
                return _locoYorpShootLeftAerial;
            }
        }

        private static Image _locoYorpShootUp;

        public static Image LocoYorpShootUp
        {
            get
            {
                if (_locoYorpShootUp == null)
                {
                    _locoYorpShootUp = Properties.Resources.yorp_shoot_up_standing;
                }
                return _locoYorpShootUp;
            }
        }

        private static Image _locoYorpShootLeft;

        public static Image LocoYorpShootLeft
        {
            get
            {
                if (_locoYorpShootLeft == null)
                {
                    _locoYorpShootLeft = Properties.Resources.yorp_shoot_left_standing;
                }
                return _locoYorpShootLeft;
            }
        }

        private static Image _locoYorpShootRight;

        public static Image LocoYorpShootRight
        {
            get
            {
                if (_locoYorpShootRight == null)
                {
                    _locoYorpShootRight = Properties.Resources.yorp_shoot_right_standing;
                }
                return _locoYorpShootRight;
            }
        }

        private static Image _locoYorpShootDownRightPole;

        public static Image LocoYorpShootDownRightPole
        {
            get
            {
                if (_locoYorpShootDownRightPole == null)
                {
                    _locoYorpShootDownRightPole = Properties.Resources.yorp_shoot_down_pole_right;
                }
                return _locoYorpShootDownRightPole;
            }
        }

        private static Image _locoYorpShootUpRightPole;

        public static Image LocoYorpShootUpRightPole
        {
            get
            {
                if (_locoYorpShootUpRightPole == null)
                {
                    _locoYorpShootUpRightPole = Properties.Resources.yorp_shoot_up_pole_right;
                }
                return _locoYorpShootUpRightPole;
            }
        }

        private static Image _locoYorpShootDownLeftPole;

        public static Image LocoYorpShootDownLeftPole
        {
            get
            {
                if (_locoYorpShootDownLeftPole == null)
                {
                    _locoYorpShootDownLeftPole = Properties.Resources.yorp_shoot_down_pole_left;
                }
                return _locoYorpShootDownLeftPole;
            }
        }

        private static Image _locoYorpShootUpLeftPole;

        public static Image LocoYorpShootUpLeftPole
        {
            get
            {
                if (_locoYorpShootUpLeftPole == null)
                {
                    _locoYorpShootUpLeftPole = Properties.Resources.yorp_shoot_up_pole_left;
                }
                return _locoYorpShootUpLeftPole;
            }
        }

        private static Image _locoYorpShootPoleLeft;

        public static Image LocoYorpShootPoleLeft
        {
            get
            {
                if (_locoYorpShootPoleLeft == null)
                {
                    _locoYorpShootPoleLeft = Properties.Resources.yorp_shoot_left_pole;
                }
                return _locoYorpShootPoleLeft;
            }
        }

        private static Image _locoYorpShootPoleRight;

        public static Image LocoYorpShootPoleRight
        {
            get
            {
                if (_locoYorpShootPoleRight == null)
                {
                    _locoYorpShootPoleRight = Properties.Resources.yorp_shoot_right_pole;
                }
                return _locoYorpShootPoleRight;
            }
        }

        private static Image _locoYorpLookUp;

        public static Image LocoYorpLookUp
        {
            get
            {
                if (_locoYorpLookUp == null)
                {
                    _locoYorpLookUp = Properties.Resources.yorp_look_up;
                }
                return _locoYorpLookUp;
            }
        }

        public static Image LocoYorpEnterDoor1
        {
            get
            {
                return LocoYorpDoorEnterSprites[0];
            }
        }

        public static Image LocoYorpStunned
        {
            get
            {
                return LocoYorpDead1;
            }
        }

        private static Image _locoYorpStandRight;

        public static Image LocoYorpStandRight
        {
            get
            {
                if (_locoYorpStandRight == null)
                {
                    _locoYorpStandRight = Properties.Resources.yorp_right_standing;
                }
                return _locoYorpStandRight;
            }
        }

        private static Image _locoYorpStandLeft;

        public static Image LocoYorpStandLeft
        {
            get
            {
                if (_locoYorpStandLeft == null)
                {
                    _locoYorpStandLeft = Properties.Resources.yorp_left_standing;
                }
                return _locoYorpStandLeft;
            }
        }

        private static Image _locoYorpFallRight;

        public static Image LocoYorpFallRight
        {
            get
            {
                if (_locoYorpFallRight == null)
                {
                    _locoYorpFallRight = Properties.Resources.yorp_fall_right;
                }
                return _locoYorpFallRight;
            }
        }

        private static Image _locoYorpFallLeft;

        public static Image LocoYorpFallLeft
        {
            get
            {
                if (_locoYorpFallLeft == null)
                {
                    _locoYorpFallLeft = Properties.Resources.yorp_fall_left;
                }
                return _locoYorpFallLeft;
            }
        }

        private static Image _locoYorpJumpLeft1;

        public static Image LocoYorpJumpLeft1
        {
            get
            {
                if (_locoYorpJumpLeft1 == null)
                {
                    _locoYorpJumpLeft1 = Properties.Resources.yorp_jump_left1;
                }
                return _locoYorpJumpLeft1;
            }
        }

        private static Image _locoYorpJumpRight1;

        public static Image LocoYorpJumpRight1
        {
            get
            {
                if (_locoYorpJumpRight1 == null)
                {
                    _locoYorpJumpRight1 = Properties.Resources.yorp_jump_right1;
                }
                return _locoYorpJumpRight1;
            }
        }

        private static Image _locoYorpHangLeft;

        public static Image LocoYorpHangLeft
        {
            get
            {
                if (_locoYorpHangLeft == null)
                {
                    _locoYorpHangLeft = Properties.Resources.yorp_wall_hang_left;
                }
                return _locoYorpHangLeft;
            }
        }

        private static Image _locoYorpHangRight;

        public static Image LocoYorpHangRight
        {
            get
            {
                if (_locoYorpHangRight == null)
                {
                    _locoYorpHangRight = Properties.Resources.yorp_wall_hang_right;
                }
                return _locoYorpHangRight;
            }
        }

        private static Image _locoYorpDead1;

        public static Image LocoYorpDead1
        {
            get
            {
                if (_locoYorpDead1 == null)
                {
                    _locoYorpDead1 = Properties.Resources.yorp_dead1;
                }
                return _locoYorpDead1;
            }
        }

        private static Image _locoYorpDead2;

        public static Image LocoYorpDead2
        {
            get
            {
                if (_locoYorpDead2 == null)
                {
                    _locoYorpDead2 = Properties.Resources.yorp_dead2;
                }
                return _locoYorpDead2;
            }
        }

        #endregion

        #region Mortimer Mcmire

        private static Image[] _mortimerMcmirePogoRightSprites;

        public static Image[] MortimerMcmirePogoRightSprites
        {
            get
            {
                if (_mortimerMcmirePogoRightSprites == null)
                {
                    _mortimerMcmirePogoRightSprites = new Image[]
                    {
                        Properties.Resources.mm_pogo_right1,
                        Properties.Resources.mm_pogo_right2
                    };
                }
                return _mortimerMcmirePogoRightSprites;
            }
        }

        private static Image[] _mortimerMcmirePogoLeftSprites;

        public static Image[] MortimerMcmirePogoLeftSprites
        {
            get
            {
                if (_mortimerMcmirePogoLeftSprites == null)
                {
                    _mortimerMcmirePogoLeftSprites = new Image[]
                    {
                        Properties.Resources.mm_pogo_left1,
                        Properties.Resources.mm_pogo_left2
                    };
                }
                return _mortimerMcmirePogoLeftSprites;
            }
        }

        private static Image[] _mortimerMcmireRunRightSprites;

        public static Image[] MortimerMcmireRunRightSprites
        {
            get
            {
                if (_mortimerMcmireRunRightSprites == null)
                {
                    _mortimerMcmireRunRightSprites = new Image[]
                    {
                        Properties.Resources.mm_run_right1,
                        Properties.Resources.mm_run_right2,
                        Properties.Resources.mm_run_right3,
                        Properties.Resources.mm_run_right4
                    };
                }
                return _mortimerMcmireRunRightSprites;
            }
        }

        private static Image[] _mortimerMcmireRunLeftSprites;

        public static Image[] MortimerMcmireRunLeftSprites
        {
            get
            {
                if (_mortimerMcmireRunLeftSprites == null)
                {
                    _mortimerMcmireRunLeftSprites = new Image[]
                    {
                        Properties.Resources.mm_run_left1,
                        Properties.Resources.mm_run_left2,
                        Properties.Resources.mm_run_left3,
                        Properties.Resources.mm_run_left4
                    };
                }
                return _mortimerMcmireRunLeftSprites;
            }
        }

        private static Image[] _mortimerMcmireClimbRightSprites;

        public static Image[] MortimerMcmireClimbRightSprites
        {
            get
            {
                if (_mortimerMcmireClimbRightSprites == null)
                {
                    _mortimerMcmireClimbRightSprites = new Image[]
                    {
                        Properties.Resources.mm_wall_climb_right1,
                        Properties.Resources.mm_wall_climb_right2,
                        Properties.Resources.mm_wall_climb_right3,
                        Properties.Resources.mm_wall_climb_right4
                    };
                }
                return _mortimerMcmireClimbRightSprites;
            }
        }

        private static Image[] _mortimerMcmireClimbLeftSprites;

        public static Image[] MortimerMcmireClimbLeftSprites
        {
            get
            {
                if (_mortimerMcmireClimbLeftSprites == null)
                {
                    _mortimerMcmireClimbLeftSprites = new Image[]
                    {
                        Properties.Resources.mm_wall_climb_left1,
                        Properties.Resources.mm_wall_climb_left2,
                        Properties.Resources.mm_wall_climb_left3,
                        Properties.Resources.mm_wall_climb_left4
                    };
                }
                return _mortimerMcmireClimbLeftSprites;
            }
        }

        private static Image[] _mortimerMcmireClimbUpPoleRightSprites;

        public static Image[] MortimerMcmireClimbUpPoleRightSprites
        {
            get
            {
                if (_mortimerMcmireClimbUpPoleRightSprites == null)
                {
                    _mortimerMcmireClimbUpPoleRightSprites = new Image[]
                    {
                        Properties.Resources.mm_pole_left1,
                        Properties.Resources.mm_pole_left2,
                        Properties.Resources.mm_pole_left3
                    };
                }
                return _mortimerMcmireClimbUpPoleRightSprites;
            }
        }

        private static Image[] _mortimerMcmireClimbUpPoleLeftSprites;

        public static Image[] MortimerMcmireClimbUpPoleLeftSprites
        {
            get
            {
                if (_mortimerMcmireClimbUpPoleLeftSprites == null)
                {
                    _mortimerMcmireClimbUpPoleLeftSprites = new Image[]
                    {
                        Properties.Resources.mm_pole_right1,
                        Properties.Resources.mm_pole_right2,
                        Properties.Resources.mm_pole_right3
                    };
                }
                return _mortimerMcmireClimbUpPoleLeftSprites;
            }
        }

        private static Image[] _mortimerMcmireClimbDownPoleSprites;

        public static Image[] MortimerMcmireClimbDownPoleSprites
        {
            get
            {
                if (_mortimerMcmireClimbDownPoleSprites == null)
                {
                    _mortimerMcmireClimbDownPoleSprites = new Image[]
                    {
                        Properties.Resources.mm_shimmy_down1,
                        Properties.Resources.mm_shimmy_down2,
                        Properties.Resources.mm_shimmy_down3,
                        Properties.Resources.mm_shimmy_down4
                    };
                }
                return _mortimerMcmireClimbDownPoleSprites;
            }
        }

        private static Image[] _mortimerMcmireLookDownSprites;

        public static Image[] MortimerMcmireLookDownSprites
        {
            get
            {
                if (_mortimerMcmireLookDownSprites == null)
                {
                    var duckImage = Properties.Resources.mm_duck;
                    _mortimerMcmireLookDownSprites = new Image[]
                    {
                        duckImage,
                        duckImage
                    };
                }
                return _mortimerMcmireLookDownSprites;
            }
        }

        private static Image[] _mortimerMcmireDoorEnterSprites;

        public static Image[] MortimerMcmireDoorEnterSprites
        {
            get
            {
                if (_mortimerMcmireDoorEnterSprites == null)
                {
                    _mortimerMcmireDoorEnterSprites = new Image[]
                    {
                        Properties.Resources.mm_walk_through_door1,
                        Properties.Resources.mm_walk_through_door2,
                        Properties.Resources.mm_walk_through_door3,
                        Properties.Resources.mm_walk_through_door4,
                        Properties.Resources.mm_walk_through_door5
                    };
                }
                return _mortimerMcmireDoorEnterSprites;
            }
        }

        private static Image _mortimerMcmireShootUpAerial;

        public static Image MortimerMcmireShootUpAerial
        {
            get
            {
                if (_mortimerMcmireShootUpAerial == null)
                {
                    _mortimerMcmireShootUpAerial = Properties.Resources.mm_shoot_up_aerial;
                }
                return _mortimerMcmireShootUpAerial;
            }
        }

        private static Image _mortimerMcmireShootDownAerial;

        public static Image MortimerMcmireShootDownAerial
        {
            get
            {
                if (_mortimerMcmireShootDownAerial == null)
                {
                    _mortimerMcmireShootDownAerial = Properties.Resources.mm_shoot_down_aerial;
                }
                return _mortimerMcmireShootDownAerial;
            }
        }

        private static Image _mortimerMcmireShootRightAerial;

        public static Image MortimerMcmireShootRightAerial
        {
            get
            {
                if (_mortimerMcmireShootRightAerial == null)
                {
                    _mortimerMcmireShootRightAerial = Properties.Resources.mm_shoot_right_aerial;
                }
                return _mortimerMcmireShootRightAerial;
            }
        }

        private static Image _mortimerMcmireShootLeftAerial;

        public static Image MortimerMcmireShootLeftAerial
        {
            get
            {
                if (_mortimerMcmireShootLeftAerial == null)
                {
                    _mortimerMcmireShootLeftAerial = Properties.Resources.mm_shoot_left_aerial;
                }
                return _mortimerMcmireShootLeftAerial;
            }
        }

        private static Image _mortimerMcmireShootUp;

        public static Image MortimerMcmireShootUp
        {
            get
            {
                if (_mortimerMcmireShootUp == null)
                {
                    _mortimerMcmireShootUp = Properties.Resources.mm_shoot_up_standing;
                }
                return _mortimerMcmireShootUp;
            }
        }

        private static Image _mortimerMcmireShootLeft;

        public static Image MortimerMcmireShootLeft
        {
            get
            {
                if (_mortimerMcmireShootLeft == null)
                {
                    _mortimerMcmireShootLeft = Properties.Resources.mm_shoot_left_standing;
                }
                return _mortimerMcmireShootLeft;
            }
        }

        private static Image _mortimerMcmireShootRight;

        public static Image MortimerMcmireShootRight
        {
            get
            {
                if (_mortimerMcmireShootRight == null)
                {
                    _mortimerMcmireShootRight = Properties.Resources.mm_shoot_right_standing;
                }
                return _mortimerMcmireShootRight;
            }
        }

        private static Image _mortimerMcmireShootDownRightPole;

        public static Image MortimerMcmireShootDownRightPole
        {
            get
            {
                if (_mortimerMcmireShootDownRightPole == null)
                {
                    _mortimerMcmireShootDownRightPole = Properties.Resources.mm_shoot_down_pole_right;
                }
                return _mortimerMcmireShootDownRightPole;
            }
        }

        private static Image _mortimerMcmireShootUpRightPole;

        public static Image MortimerMcmireShootUpRightPole
        {
            get
            {
                if (_mortimerMcmireShootUpRightPole == null)
                {
                    _mortimerMcmireShootUpRightPole = Properties.Resources.mm_shoot_up_pole_right;
                }
                return _mortimerMcmireShootUpRightPole;
            }
        }

        private static Image _mortimerMcmireShootDownLeftPole;

        public static Image MortimerMcmireShootDownLeftPole
        {
            get
            {
                if (_mortimerMcmireShootDownLeftPole == null)
                {
                    _mortimerMcmireShootDownLeftPole = Properties.Resources.mm_shoot_down_pole_left;
                }
                return _mortimerMcmireShootDownLeftPole;
            }
        }

        private static Image _mortimerMcmireShootUpLeftPole;

        public static Image MortimerMcmireShootUpLeftPole
        {
            get
            {
                if (_mortimerMcmireShootUpLeftPole == null)
                {
                    _mortimerMcmireShootUpLeftPole = Properties.Resources.mm_shoot_up_pole_left;
                }
                return _mortimerMcmireShootUpLeftPole;
            }
        }

        private static Image _mortimerMcmireShootPoleLeft;

        public static Image MortimerMcmireShootPoleLeft
        {
            get
            {
                if (_mortimerMcmireShootPoleLeft == null)
                {
                    _mortimerMcmireShootPoleLeft = Properties.Resources.mm_shoot_left_pole;
                }
                return _mortimerMcmireShootPoleLeft;
            }
        }

        private static Image _mortimerMcmireShootPoleRight;

        public static Image MortimerMcmireShootPoleRight
        {
            get
            {
                if (_mortimerMcmireShootPoleRight == null)
                {
                    _mortimerMcmireShootPoleRight = Properties.Resources.mm_shoot_right_pole;
                }
                return _mortimerMcmireShootPoleRight;
            }
        }

        private static Image _mortimerMcmireLookUp;

        public static Image MortimerMcmireLookUp
        {
            get
            {
                if (_mortimerMcmireLookUp == null)
                {
                    _mortimerMcmireLookUp = Properties.Resources.mm_look_up;
                }
                return _mortimerMcmireLookUp;
            }
        }

        public static Image MortimerMcmireEnterDoor1
        {
            get
            {
                return MortimerMcmireDoorEnterSprites[0];
            }
        }

        public static Image MortimerMcmireStunned
        {
            get
            {
                return MortimerMcmireDead1;
            }
        }

        private static Image _mortimerMcmireStandRight;

        public static Image MortimerMcmireStandRight
        {
            get
            {
                if (_mortimerMcmireStandRight == null)
                {
                    _mortimerMcmireStandRight = Properties.Resources.mm_stand_right;
                }
                return _mortimerMcmireStandRight;
            }
        }

        private static Image _mortimerMcmireStandLeft;

        public static Image MortimerMcmireStandLeft
        {
            get
            {
                if (_mortimerMcmireStandLeft == null)
                {
                    _mortimerMcmireStandLeft = Properties.Resources.mm_stand_left;
                }
                return _mortimerMcmireStandLeft;
            }
        }

        private static Image _mortimerMcmireFallRight;

        public static Image MortimerMcmireFallRight
        {
            get
            {
                if (_mortimerMcmireFallRight == null)
                {
                    _mortimerMcmireFallRight = Properties.Resources.mm_fall_right;
                }
                return _mortimerMcmireFallRight;
            }
        }

        private static Image _mortimerMcmireFallLeft;

        public static Image MortimerMcmireFallLeft
        {
            get
            {
                if (_mortimerMcmireFallLeft == null)
                {
                    _mortimerMcmireFallLeft = Properties.Resources.mm_fall_left;
                }
                return _mortimerMcmireFallLeft;
            }
        }

        private static Image _mortimerMcmireJumpLeft1;

        public static Image MortimerMcmireJumpLeft1
        {
            get
            {
                if (_mortimerMcmireJumpLeft1 == null)
                {
                    _mortimerMcmireJumpLeft1 = Properties.Resources.mm_jump_left1;
                }
                return _mortimerMcmireJumpLeft1;
            }
        }

        private static Image _mortimerMcmireJumpRight1;

        public static Image MortimerMcmireJumpRight1
        {
            get
            {
                if (_mortimerMcmireJumpRight1 == null)
                {
                    _mortimerMcmireJumpRight1 = Properties.Resources.mm_jump_right1;
                }
                return _mortimerMcmireJumpRight1;
            }
        }

        private static Image _mortimerMcmireHangLeft;

        public static Image MortimerMcmireHangLeft
        {
            get
            {
                if (_mortimerMcmireHangLeft == null)
                {
                    _mortimerMcmireHangLeft = Properties.Resources.mm_wall_hang_left;
                }
                return _mortimerMcmireHangLeft;
            }
        }

        private static Image _mortimerMcmireHangRight;

        public static Image MortimerMcmireHangRight
        {
            get
            {
                if (_mortimerMcmireHangRight == null)
                {
                    _mortimerMcmireHangRight = Properties.Resources.mm_wall_hang_right;
                }
                return _mortimerMcmireHangRight;
            }
        }

        private static Image _mortimerMcmireDead1;

        public static Image MortimerMcmireDead1
        {
            get
            {
                if (_mortimerMcmireDead1 == null)
                {
                    _mortimerMcmireDead1 = Properties.Resources.mm_dead1;
                }
                return _mortimerMcmireDead1;
            }
        }

        private static Image _mortimerMcmireDead2;

        public static Image MortimerMcmireDead2
        {
            get
            {
                if (_mortimerMcmireDead2 == null)
                {
                    _mortimerMcmireDead2 = Properties.Resources.mm_dead2;
                }
                return _mortimerMcmireDead2;
            }
        }

        #endregion

        #region Oracle Elder

        private static Image[] _oracleElderPogoRightSprites;

        public static Image[] OracleElderPogoRightSprites
        {
            get
            {
                if (_oracleElderPogoRightSprites == null)
                {
                    _oracleElderPogoRightSprites = new Image[]
                    {
                        Properties.Resources.oracle_elder_pogo_right1,
                        Properties.Resources.oracle_elder_pogo_right2
                    };
                }
                return _oracleElderPogoRightSprites;
            }
        }

        private static Image[] _oracleElderPogoLeftSprites;

        public static Image[] OracleElderPogoLeftSprites
        {
            get
            {
                if (_oracleElderPogoLeftSprites == null)
                {
                    _oracleElderPogoLeftSprites = new Image[]
                    {
                        Properties.Resources.oracle_elder_pogo_left1,
                        Properties.Resources.oracle_elder_pogo_left2
                    };
                }
                return _oracleElderPogoLeftSprites;
            }
        }

        private static Image[] _oracleElderRunRightSprites;

        public static Image[] OracleElderRunRightSprites
        {
            get
            {
                if (_oracleElderRunRightSprites == null)
                {
                    _oracleElderRunRightSprites = new Image[]
                    {
                        Properties.Resources.oracle_elder_run_right1,
                        Properties.Resources.oracle_elder_run_right2,
                        Properties.Resources.oracle_elder_run_right3,
                        Properties.Resources.oracle_elder_run_right4
                    };
                }
                return _oracleElderRunRightSprites;
            }
        }

        private static Image[] _oracleElderRunLeftSprites;

        public static Image[] OracleElderRunLeftSprites
        {
            get
            {
                if (_oracleElderRunLeftSprites == null)
                {
                    _oracleElderRunLeftSprites = new Image[]
                    {
                        Properties.Resources.oracle_elder_run_left1,
                        Properties.Resources.oracle_elder_run_left2,
                        Properties.Resources.oracle_elder_run_left3,
                        Properties.Resources.oracle_elder_run_left4
                    };
                }
                return _oracleElderRunLeftSprites;
            }
        }

        private static Image[] _oracleElderClimbRightSprites;

        public static Image[] OracleElderClimbRightSprites
        {
            get
            {
                if (_oracleElderClimbRightSprites == null)
                {
                    _oracleElderClimbRightSprites = new Image[]
                    {
                        Properties.Resources.oracle_elder_wall_climb_right1,
                        Properties.Resources.oracle_elder_wall_climb_right2,
                        Properties.Resources.oracle_elder_wall_climb_right3,
                        Properties.Resources.oracle_elder_wall_climb_right4
                    };
                }
                return _oracleElderClimbRightSprites;
            }
        }

        private static Image[] _oracleElderClimbLeftSprites;

        public static Image[] OracleElderClimbLeftSprites
        {
            get
            {
                if (_oracleElderClimbLeftSprites == null)
                {
                    _oracleElderClimbLeftSprites = new Image[]
                    {
                        Properties.Resources.oracle_elder_wall_climb_left1,
                        Properties.Resources.oracle_elder_wall_climb_left2,
                        Properties.Resources.oracle_elder_wall_climb_left3,
                        Properties.Resources.oracle_elder_wall_climb_left4
                    };
                }
                return _oracleElderClimbLeftSprites;
            }
        }

        private static Image[] _oracleElderClimbUpPoleRightSprites;

        public static Image[] OracleElderClimbUpPoleRightSprites
        {
            get
            {
                if (_oracleElderClimbUpPoleRightSprites == null)
                {
                    _oracleElderClimbUpPoleRightSprites = new Image[]
                    {
                        Properties.Resources.oracle_elder_pole_left1,
                        Properties.Resources.oracle_elder_pole_left2,
                        Properties.Resources.oracle_elder_pole_left3
                    };
                }
                return _oracleElderClimbUpPoleRightSprites;
            }
        }

        private static Image[] _oracleElderClimbUpPoleLeftSprites;

        public static Image[] OracleElderClimbUpPoleLeftSprites
        {
            get
            {
                if (_oracleElderClimbUpPoleLeftSprites == null)
                {
                    _oracleElderClimbUpPoleLeftSprites = new Image[]
                    {
                        Properties.Resources.oracle_elder_pole_right1,
                        Properties.Resources.oracle_elder_pole_right2,
                        Properties.Resources.oracle_elder_pole_right3
                    };
                }
                return _oracleElderClimbUpPoleLeftSprites;
            }
        }

        private static Image[] _oracleElderClimbDownPoleSprites;

        public static Image[] OracleElderClimbDownPoleSprites
        {
            get
            {
                if (_oracleElderClimbDownPoleSprites == null)
                {
                    _oracleElderClimbDownPoleSprites = new Image[]
                    {
                        Properties.Resources.oracle_elder_shimmy_down1,
                        Properties.Resources.oracle_elder_shimmy_down2,
                        Properties.Resources.oracle_elder_shimmy_down3,
                        Properties.Resources.oracle_elder_shimmy_down4
                    };
                }
                return _oracleElderClimbDownPoleSprites;
            }
        }

        private static Image[] _oracleElderLookDownSprites;

        public static Image[] OracleElderLookDownSprites
        {
            get
            {
                if (_oracleElderLookDownSprites == null)
                {
                    var duckImage = Properties.Resources.oracle_elder_duck;
                    _oracleElderLookDownSprites = new Image[]
                    {
                        duckImage,
                        duckImage
                    };
                }
                return _oracleElderLookDownSprites;
            }
        }

        private static Image[] _oracleElderDoorEnterSprites;

        public static Image[] OracleElderDoorEnterSprites
        {
            get
            {
                if (_oracleElderDoorEnterSprites == null)
                {
                    _oracleElderDoorEnterSprites = new Image[]
                    {
                        Properties.Resources.oracle_elder_walk_through_door1,
                        Properties.Resources.oracle_elder_walk_through_door2,
                        Properties.Resources.oracle_elder_walk_through_door3,
                        Properties.Resources.oracle_elder_walk_through_door4,
                        Properties.Resources.oracle_elder_walk_through_door5
                    };
                }
                return _oracleElderDoorEnterSprites;
            }
        }

        private static Image _oracleElderShootUpAerial;

        public static Image OracleElderShootUpAerial
        {
            get
            {
                if (_oracleElderShootUpAerial == null)
                {
                    _oracleElderShootUpAerial = Properties.Resources.oracle_elder_shoot_up_aerial;
                }
                return _oracleElderShootUpAerial;
            }
        }

        private static Image _oracleElderShootDownAerial;

        public static Image OracleElderShootDownAerial
        {
            get
            {
                if (_oracleElderShootDownAerial == null)
                {
                    _oracleElderShootDownAerial = Properties.Resources.oracle_elder_shoot_down_aerial;
                }
                return _oracleElderShootDownAerial;
            }
        }

        private static Image _oracleElderShootRightAerial;

        public static Image OracleElderShootRightAerial
        {
            get
            {
                if (_oracleElderShootRightAerial == null)
                {
                    _oracleElderShootRightAerial = Properties.Resources.oracle_elder_shoot_right_aerial;
                }
                return _oracleElderShootRightAerial;
            }
        }

        private static Image _oracleElderShootLeftAerial;

        public static Image OracleElderShootLeftAerial
        {
            get
            {
                if (_oracleElderShootLeftAerial == null)
                {
                    _oracleElderShootLeftAerial = Properties.Resources.oracle_elder_shoot_left_aerial;
                }
                return _oracleElderShootLeftAerial;
            }
        }

        private static Image _oracleElderShootUp;

        public static Image OracleElderShootUp
        {
            get
            {
                if (_oracleElderShootUp == null)
                {
                    _oracleElderShootUp = Properties.Resources.oracle_elder_shoot_up_standing;
                }
                return _oracleElderShootUp;
            }
        }

        private static Image _oracleElderShootLeft;

        public static Image OracleElderShootLeft
        {
            get
            {
                if (_oracleElderShootLeft == null)
                {
                    _oracleElderShootLeft = Properties.Resources.oracle_elder_shoot_left_standing;
                }
                return _oracleElderShootLeft;
            }
        }

        private static Image _oracleElderShootRight;

        public static Image OracleElderShootRight
        {
            get
            {
                if (_oracleElderShootRight == null)
                {
                    _oracleElderShootRight = Properties.Resources.oracle_elder_shoot_right_standing;
                }
                return _oracleElderShootRight;
            }
        }

        private static Image _oracleElderShootDownRightPole;

        public static Image OracleElderShootDownRightPole
        {
            get
            {
                if (_oracleElderShootDownRightPole == null)
                {
                    _oracleElderShootDownRightPole = Properties.Resources.oracle_elder_shoot_down_pole_right;
                }
                return _oracleElderShootDownRightPole;
            }
        }

        private static Image _oracleElderShootUpRightPole;

        public static Image OracleElderShootUpRightPole
        {
            get
            {
                if (_oracleElderShootUpRightPole == null)
                {
                    _oracleElderShootUpRightPole = Properties.Resources.oracle_elder_shoot_up_pole_right;
                }
                return _oracleElderShootUpRightPole;
            }
        }

        private static Image _oracleElderShootDownLeftPole;

        public static Image OracleElderShootDownLeftPole
        {
            get
            {
                if (_oracleElderShootDownLeftPole == null)
                {
                    _oracleElderShootDownLeftPole = Properties.Resources.oracle_elder_shoot_down_pole_left;
                }
                return _oracleElderShootDownLeftPole;
            }
        }

        private static Image _oracleElderShootUpLeftPole;

        public static Image OracleElderShootUpLeftPole
        {
            get
            {
                if (_oracleElderShootUpLeftPole == null)
                {
                    _oracleElderShootUpLeftPole = Properties.Resources.oracle_elder_shoot_up_pole_left;
                }
                return _oracleElderShootUpLeftPole;
            }
        }

        private static Image _oracleElderShootPoleLeft;

        public static Image OracleElderShootPoleLeft
        {
            get
            {
                if (_oracleElderShootPoleLeft == null)
                {
                    _oracleElderShootPoleLeft = Properties.Resources.oracle_elder_shoot_left_pole;
                }
                return _oracleElderShootPoleLeft;
            }
        }

        private static Image _oracleElderShootPoleRight;

        public static Image OracleElderShootPoleRight
        {
            get
            {
                if (_oracleElderShootPoleRight == null)
                {
                    _oracleElderShootPoleRight = Properties.Resources.oracle_elder_shoot_right_pole;
                }
                return _oracleElderShootPoleRight;
            }
        }

        private static Image _oracleElderLookUp;

        public static Image OracleElderLookUp
        {
            get
            {
                if (_oracleElderLookUp == null)
                {
                    _oracleElderLookUp = Properties.Resources.oracle_elder_look_up;
                }
                return _oracleElderLookUp;
            }
        }

        public static Image OracleElderEnterDoor1
        {
            get
            {
                return OracleElderDoorEnterSprites[0];
            }
        }

        public static Image OracleElderStunned
        {
            get
            {
                return OracleElderDead1;
            }
        }

        private static Image _oracleElderStandRight;

        public static Image OracleElderStandRight
        {
            get
            {
                if (_oracleElderStandRight == null)
                {
                    _oracleElderStandRight = Properties.Resources.oracle_elder_stand_right;
                }
                return _oracleElderStandRight;
            }
        }

        private static Image _oracleElderStandLeft;

        public static Image OracleElderStandLeft
        {
            get
            {
                if (_oracleElderStandLeft == null)
                {
                    _oracleElderStandLeft = Properties.Resources.oracle_elder_stand_left;
                }
                return _oracleElderStandLeft;
            }
        }

        private static Image _oracleElderFallRight;

        public static Image OracleElderFallRight
        {
            get
            {
                if (_oracleElderFallRight == null)
                {
                    _oracleElderFallRight = Properties.Resources.oracle_elder_fall_right;
                }
                return _oracleElderFallRight;
            }
        }

        private static Image _oracleElderFallLeft;

        public static Image OracleElderFallLeft
        {
            get
            {
                if (_oracleElderFallLeft == null)
                {
                    _oracleElderFallLeft = Properties.Resources.oracle_elder_fall_left;
                }
                return _oracleElderFallLeft;
            }
        }

        private static Image _oracleElderJumpLeft1;

        public static Image OracleElderJumpLeft1
        {
            get
            {
                if (_oracleElderJumpLeft1 == null)
                {
                    _oracleElderJumpLeft1 = Properties.Resources.oracle_elder_jump_left1;
                }
                return _oracleElderJumpLeft1;
            }
        }

        private static Image _oracleElderJumpRight1;

        public static Image OracleElderJumpRight1
        {
            get
            {
                if (_oracleElderJumpRight1 == null)
                {
                    _oracleElderJumpRight1 = Properties.Resources.oracle_elder_jump_right1;
                }
                return _oracleElderJumpRight1;
            }
        }

        private static Image _oracleElderHangLeft;

        public static Image OracleElderHangLeft
        {
            get
            {
                if (_oracleElderHangLeft == null)
                {
                    _oracleElderHangLeft = Properties.Resources.oracle_elder_wall_hang_left;
                }
                return _oracleElderHangLeft;
            }
        }

        private static Image _oracleElderHangRight;

        public static Image OracleElderHangRight
        {
            get
            {
                if (_oracleElderHangRight == null)
                {
                    _oracleElderHangRight = Properties.Resources.oracle_elder_wall_hang_right;
                }
                return _oracleElderHangRight;
            }
        }

        private static Image _oracleElderDead1;

        public static Image OracleElderDead1
        {
            get
            {
                if (_oracleElderDead1 == null)
                {
                    _oracleElderDead1 = Properties.Resources.oracle_elder_dead1;
                }
                return _oracleElderDead1;
            }
        }

        private static Image _oracleElderDead2;

        public static Image OracleElderDead2
        {
            get
            {
                if (_oracleElderDead2 == null)
                {
                    _oracleElderDead2 = Properties.Resources.oracle_elder_dead2;
                }
                return _oracleElderDead2;
            }
        }

        #endregion

        #region Princess Indi

        private static Image[] _princessIndiPogoRightSprites;

        public static Image[] PrincessIndiPogoRightSprites
        {
            get
            {
                if (_princessIndiPogoRightSprites == null)
                {
                    _princessIndiPogoRightSprites = new Image[]
                    {
                        Properties.Resources.princess_indi_pogo_right1,
                        Properties.Resources.princess_indi_pogo_right2
                    };
                }
                return _princessIndiPogoRightSprites;
            }
        }

        private static Image[] _princessIndiPogoLeftSprites;

        public static Image[] PrincessIndiPogoLeftSprites
        {
            get
            {
                if (_princessIndiPogoLeftSprites == null)
                {
                    _princessIndiPogoLeftSprites = new Image[]
                    {
                        Properties.Resources.princess_indi_pogo_left1,
                        Properties.Resources.princess_indi_pogo_left2
                    };
                }
                return _princessIndiPogoLeftSprites;
            }
        }

        private static Image[] _princessIndiRunRightSprites;

        public static Image[] PrincessIndiRunRightSprites
        {
            get
            {
                if (_princessIndiRunRightSprites == null)
                {
                    _princessIndiRunRightSprites = new Image[]
                    {
                        Properties.Resources.princess_indi_run_right1,
                        Properties.Resources.princess_indi_run_right2,
                        Properties.Resources.princess_indi_run_right3,
                        Properties.Resources.princess_indi_run_right4
                    };
                }
                return _princessIndiRunRightSprites;
            }
        }

        private static Image[] _princessIndiRunLeftSprites;

        public static Image[] PrincessIndiRunLeftSprites
        {
            get
            {
                if (_princessIndiRunLeftSprites == null)
                {
                    _princessIndiRunLeftSprites = new Image[]
                    {
                        Properties.Resources.princess_indi_run_left1,
                        Properties.Resources.princess_indi_run_left2,
                        Properties.Resources.princess_indi_run_left3,
                        Properties.Resources.princess_indi_run_left4
                    };
                }
                return _princessIndiRunLeftSprites;
            }
        }

        private static Image[] _princessIndiClimbRightSprites;

        public static Image[] PrincessIndiClimbRightSprites
        {
            get
            {
                if (_princessIndiClimbRightSprites == null)
                {
                    _princessIndiClimbRightSprites = new Image[]
                    {
                        Properties.Resources.princess_indi_wall_climb_right1,
                        Properties.Resources.princess_indi_wall_climb_right2,
                        Properties.Resources.princess_indi_wall_climb_right3,
                        Properties.Resources.princess_indi_wall_climb_right4
                    };
                }
                return _princessIndiClimbRightSprites;
            }
        }

        private static Image[] _princessIndiClimbLeftSprites;

        public static Image[] PrincessIndiClimbLeftSprites
        {
            get
            {
                if (_princessIndiClimbLeftSprites == null)
                {
                    _princessIndiClimbLeftSprites = new Image[]
                    {
                        Properties.Resources.princess_indi_wall_climb_left1,
                        Properties.Resources.princess_indi_wall_climb_left2,
                        Properties.Resources.princess_indi_wall_climb_left3,
                        Properties.Resources.princess_indi_wall_climb_left4
                    };
                }
                return _princessIndiClimbLeftSprites;
            }
        }

        private static Image[] _princessIndiClimbUpPoleRightSprites;

        public static Image[] PrincessIndiClimbUpPoleRightSprites
        {
            get
            {
                if (_princessIndiClimbUpPoleRightSprites == null)
                {
                    _princessIndiClimbUpPoleRightSprites = new Image[]
                    {
                        Properties.Resources.princess_indi_pole_left1,
                        Properties.Resources.princess_indi_pole_left2,
                        Properties.Resources.princess_indi_pole_left3
                    };
                }
                return _princessIndiClimbUpPoleRightSprites;
            }
        }

        private static Image[] _princessIndiClimbUpPoleLeftSprites;

        public static Image[] PrincessIndiClimbUpPoleLeftSprites
        {
            get
            {
                if (_princessIndiClimbUpPoleLeftSprites == null)
                {
                    _princessIndiClimbUpPoleLeftSprites = new Image[]
                    {
                        Properties.Resources.princess_indi_pole_right1,
                        Properties.Resources.princess_indi_pole_right2,
                        Properties.Resources.princess_indi_pole_right3
                    };
                }
                return _princessIndiClimbUpPoleLeftSprites;
            }
        }

        private static Image[] _princessIndiClimbDownPoleSprites;

        public static Image[] PrincessIndiClimbDownPoleSprites
        {
            get
            {
                if (_princessIndiClimbDownPoleSprites == null)
                {
                    _princessIndiClimbDownPoleSprites = new Image[]
                    {
                        Properties.Resources.princess_indi_shimmy_down1,
                        Properties.Resources.princess_indi_shimmy_down2,
                        Properties.Resources.princess_indi_shimmy_down3,
                        Properties.Resources.princess_indi_shimmy_down4
                    };
                }
                return _princessIndiClimbDownPoleSprites;
            }
        }

        private static Image[] _princessIndiLookDownSprites;

        public static Image[] PrincessIndiLookDownSprites
        {
            get
            {
                if (_princessIndiLookDownSprites == null)
                {
                    var duckImage = Properties.Resources.princess_indi_duck;
                    _princessIndiLookDownSprites = new Image[]
                    {
                        duckImage,
                        duckImage
                    };
                }
                return _princessIndiLookDownSprites;
            }
        }

        private static Image[] _princessIndiDoorEnterSprites;

        public static Image[] PrincessIndiDoorEnterSprites
        {
            get
            {
                if (_princessIndiDoorEnterSprites == null)
                {
                    _princessIndiDoorEnterSprites = new Image[]
                    {
                        Properties.Resources.princess_indi_walk_through_door1,
                        Properties.Resources.princess_indi_walk_through_door2,
                        Properties.Resources.princess_indi_walk_through_door3,
                        Properties.Resources.princess_indi_walk_through_door4,
                        Properties.Resources.princess_indi_walk_through_door5
                    };
                }
                return _princessIndiDoorEnterSprites;
            }
        }

        private static Image _princessIndiShootUpAerial;

        public static Image PrincessIndiShootUpAerial
        {
            get
            {
                if (_princessIndiShootUpAerial == null)
                {
                    _princessIndiShootUpAerial = Properties.Resources.princess_indi_shoot_up_aerial;
                }
                return _princessIndiShootUpAerial;
            }
        }

        private static Image _princessIndiShootDownAerial;

        public static Image PrincessIndiShootDownAerial
        {
            get
            {
                if (_princessIndiShootDownAerial == null)
                {
                    _princessIndiShootDownAerial = Properties.Resources.princess_indi_shoot_down_aerial;
                }
                return _princessIndiShootDownAerial;
            }
        }

        private static Image _princessIndiShootRightAerial;

        public static Image PrincessIndiShootRightAerial
        {
            get
            {
                if (_princessIndiShootRightAerial == null)
                {
                    _princessIndiShootRightAerial = Properties.Resources.princess_indi_shoot_right_aerial;
                }
                return _princessIndiShootRightAerial;
            }
        }

        private static Image _princessIndiShootLeftAerial;

        public static Image PrincessIndiShootLeftAerial
        {
            get
            {
                if (_princessIndiShootLeftAerial == null)
                {
                    _princessIndiShootLeftAerial = Properties.Resources.princess_indi_shoot_left_aerial;
                }
                return _princessIndiShootLeftAerial;
            }
        }

        private static Image _princessIndiShootUp;

        public static Image PrincessIndiShootUp
        {
            get
            {
                if (_princessIndiShootUp == null)
                {
                    _princessIndiShootUp = Properties.Resources.princess_indi_shoot_up_standing;
                }
                return _princessIndiShootUp;
            }
        }

        private static Image _princessIndiShootLeft;

        public static Image PrincessIndiShootLeft
        {
            get
            {
                if (_princessIndiShootLeft == null)
                {
                    _princessIndiShootLeft = Properties.Resources.princess_indi_shoot_left_standing;
                }
                return _princessIndiShootLeft;
            }
        }

        private static Image _princessIndiShootRight;

        public static Image PrincessIndiShootRight
        {
            get
            {
                if (_princessIndiShootRight == null)
                {
                    _princessIndiShootRight = Properties.Resources.princess_indi_shoot_right_standing;
                }
                return _princessIndiShootRight;
            }
        }

        private static Image _princessIndiShootDownRightPole;

        public static Image PrincessIndiShootDownRightPole
        {
            get
            {
                if (_princessIndiShootDownRightPole == null)
                {
                    _princessIndiShootDownRightPole = Properties.Resources.princess_indi_shoot_down_pole_right;
                }
                return _princessIndiShootDownRightPole;
            }
        }

        private static Image _princessIndiShootUpRightPole;

        public static Image PrincessIndiShootUpRightPole
        {
            get
            {
                if (_princessIndiShootUpRightPole == null)
                {
                    _princessIndiShootUpRightPole = Properties.Resources.princess_indi_shoot_up_pole_right;
                }
                return _princessIndiShootUpRightPole;
            }
        }

        private static Image _princessIndiShootDownLeftPole;

        public static Image PrincessIndiShootDownLeftPole
        {
            get
            {
                if (_princessIndiShootDownLeftPole == null)
                {
                    _princessIndiShootDownLeftPole = Properties.Resources.princess_indi_shoot_down_pole_left;
                }
                return _princessIndiShootDownLeftPole;
            }
        }

        private static Image _princessIndiShootUpLeftPole;

        public static Image PrincessIndiShootUpLeftPole
        {
            get
            {
                if (_princessIndiShootUpLeftPole == null)
                {
                    _princessIndiShootUpLeftPole = Properties.Resources.princess_indi_shoot_up_pole_left;
                }
                return _princessIndiShootUpLeftPole;
            }
        }

        private static Image _princessIndiShootPoleLeft;

        public static Image PrincessIndiShootPoleLeft
        {
            get
            {
                if (_princessIndiShootPoleLeft == null)
                {
                    _princessIndiShootPoleLeft = Properties.Resources.princess_indi_shoot_left_pole;
                }
                return _princessIndiShootPoleLeft;
            }
        }

        private static Image _princessIndiShootPoleRight;

        public static Image PrincessIndiShootPoleRight
        {
            get
            {
                if (_princessIndiShootPoleRight == null)
                {
                    _princessIndiShootPoleRight = Properties.Resources.princess_indi_shoot_right_pole;
                }
                return _princessIndiShootPoleRight;
            }
        }

        private static Image _princessIndiLookUp;

        public static Image PrincessIndiLookUp
        {
            get
            {
                if (_princessIndiLookUp == null)
                {
                    _princessIndiLookUp = Properties.Resources.princess_indi_look_up;
                }
                return _princessIndiLookUp;
            }
        }

        public static Image PrincessIndiEnterDoor1
        {
            get
            {
                return PrincessIndiDoorEnterSprites[0];
            }
        }

        public static Image PrincessIndiStunned
        {
            get
            {
                return PrincessIndiDead1;
            }
        }

        private static Image _princessIndiStandRight;

        public static Image PrincessIndiStandRight
        {
            get
            {
                if (_princessIndiStandRight == null)
                {
                    _princessIndiStandRight = Properties.Resources.princess_indi_standing_right;
                }
                return _princessIndiStandRight;
            }
        }

        private static Image _princessIndiStandLeft;

        public static Image PrincessIndiStandLeft
        {
            get
            {
                if (_princessIndiStandLeft == null)
                {
                    _princessIndiStandLeft = Properties.Resources.princess_indi_standing_left;
                }
                return _princessIndiStandLeft;
            }
        }

        private static Image _princessIndiFallRight;

        public static Image PrincessIndiFallRight
        {
            get
            {
                if (_princessIndiFallRight == null)
                {
                    _princessIndiFallRight = Properties.Resources.princess_indi_fall_right;
                }
                return _princessIndiFallRight;
            }
        }

        private static Image _princessIndiFallLeft;

        public static Image PrincessIndiFallLeft
        {
            get
            {
                if (_princessIndiFallLeft == null)
                {
                    _princessIndiFallLeft = Properties.Resources.princess_indi_fall_left;
                }
                return _princessIndiFallLeft;
            }
        }

        private static Image _princessIndiJumpLeft1;

        public static Image PrincessIndiJumpLeft1
        {
            get
            {
                if (_princessIndiJumpLeft1 == null)
                {
                    _princessIndiJumpLeft1 = Properties.Resources.princess_indi_jump_left1;
                }
                return _princessIndiJumpLeft1;
            }
        }

        private static Image _princessIndiJumpRight1;

        public static Image PrincessIndiJumpRight1
        {
            get
            {
                if (_princessIndiJumpRight1 == null)
                {
                    _princessIndiJumpRight1 = Properties.Resources.princess_indi_jump_right1;
                }
                return _princessIndiJumpRight1;
            }
        }

        private static Image _princessIndiHangLeft;

        public static Image PrincessIndiHangLeft
        {
            get
            {
                if (_princessIndiHangLeft == null)
                {
                    _princessIndiHangLeft = Properties.Resources.princess_indi_wall_hang_left;
                }
                return _princessIndiHangLeft;
            }
        }

        private static Image _princessIndiHangRight;

        public static Image PrincessIndiHangRight
        {
            get
            {
                if (_princessIndiHangRight == null)
                {
                    _princessIndiHangRight = Properties.Resources.princess_indi_wall_hang_right;
                }
                return _princessIndiHangRight;
            }
        }

        private static Image _princessIndiDead1;

        public static Image PrincessIndiDead1
        {
            get
            {
                if (_princessIndiDead1 == null)
                {
                    _princessIndiDead1 = Properties.Resources.princess_indi_dead1;
                }
                return _princessIndiDead1;
            }
        }

        private static Image _princessIndiDead2;

        public static Image PrincessIndiDead2
        {
            get
            {
                if (_princessIndiDead2 == null)
                {
                    _princessIndiDead2 = Properties.Resources.princess_indi_dead2;
                }
                return _princessIndiDead2;
            }
        }

        #endregion



        #endregion

        #region Levels

        #region keen 6
        private static Image[] _bloogwaterCrossingImages;

        public static Image[] BloogwaterCrossingImages
        {
            get
            {
                if (_bloogwaterCrossingImages == null)
                {
                    _bloogwaterCrossingImages = new Image[]
                    {
                        Properties.Resources.keen6_world_map_bloogwater_crossing1,
                        Properties.Resources.keen6_world_map_bloogwater_crossing2,
                        Properties.Resources.keen6_world_map_bloogwater_crossing3,
                    };
                }
                return _bloogwaterCrossingImages;
            }
        }
        #endregion

        #endregion
    }
}
