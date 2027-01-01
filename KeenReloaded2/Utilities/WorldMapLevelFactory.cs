using KeenReloaded.Framework;
using KeenReloaded2.Constants;
using KeenReloaded2.Entities;
using KeenReloaded2.Entities.ReferenceData;
using KeenReloaded2.Framework.Enums;
using KeenReloaded2.Framework.GameEntities.Tiles.CustomTiles;
using KeenReloaded2.Framework.GameEntities.WorldMapEntities;
using KeenReloaded2.Framework.GameEntities.WorldMapEntities.Transporters;
using KeenReloaded2.Framework.SpriteSheet;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;

namespace KeenReloaded2.Utilities
{
    public static class WorldMapLevelFactory
    {
        private static string[] _worldMapSongs;

        public static string[] WorldMapSongs
        {
            get
            {
                if (_worldMapSongs == null)
                {
                    _worldMapSongs = FileIOUtility.LoadWavFormatSongs().ToArray();
                }
                return _worldMapSongs;
            }
        }
        public static MapMakerObject GetWorldMapLevelObject(string file, string currentDirectory)
        {
            Image img = ImageToObjectCreationFactory.GetImageFromFile(file);
            Rectangle area = new Rectangle(0, 0, img.Width, img.Height);
            string imgName = FileIOUtility.ExtractFileNameFromPath(file);
            img.Tag = file;

            List<MapMakerObjectProperty> properties = new List<MapMakerObjectProperty>()
                    {
                          new MapMakerObjectProperty()
                         {
                             DisplayName = "Display Area:",
                             PropertyName  = GeneralGameConstants.AREA_PROPERTY_NAME,
                             DataType = typeof(Rectangle),
                             Value = area
                         },
                         new MapMakerObjectProperty()
                         {
                             PropertyName = GeneralGameConstants.SPACE_HASH_GRID_PROPERTY_NAME,
                             DataType = typeof(SpaceHashGrid),
                             Value = null,
                             IsIgnoredInMapData = true,
                             Hidden = true
                         },
                         new MapMakerObjectProperty()
                         {
                             DisplayName = "ZIndex:",
                             DataType = typeof(int),
                             Value = 10,
                             PropertyName = "zIndex"
                         },
                           new MapMakerObjectProperty()
                         {
                             PropertyName = "sprite",
                             DataType = typeof(Image),
                             Value = img,
                             Hidden = true,
                             IsIgnoredInMapData = true
                         },
                         new MapMakerObjectProperty()
                         {
                             PropertyName = "levelName",
                             DisplayName = "Level:",
                             DataType = typeof(string),
                             Value = string.Empty
                         },
                         new MapMakerObjectProperty()
                         {
                             PropertyName = "levelEntryText",
                             DisplayName = "Entry Text:",
                             DataType = typeof(string),
                             Value = string.Empty
                         },
                         new MapMakerObjectProperty()
                         {
                             PropertyName = "episode",
                             DataType = typeof(string),
                             Hidden = true,
                             Value = string.Empty
                         },
                         new MapMakerObjectProperty()
                         {
                             PropertyName = GeneralGameConstants.MUSIC_PROPERTY_NAME,
                             DataType = typeof(string),
                             DisplayName = "Music:",
                             PossibleValues = WorldMapSongs,
                             Value = string.Empty
                         },
                         new MapMakerObjectProperty()
                         {
                             PropertyName = GeneralGameConstants.ACTIVATION_ID_PROPERTY_NAME,
                             DataType = typeof(Guid),
                             DisplayName = "Id:",
                             Readonly = true,
                             Value = new Guid()
                         },
                         new MapMakerObjectProperty()
                         {
                             PropertyName = "entryPoints",
                             DataType = typeof(Rectangle[]),
                             Value = new Rectangle[0],
                             Hidden = true,
                         }
                    };

            string folder = imgName.Substring(0, imgName.LastIndexOf("_"));
            string animationImagesPath = Path.Combine(currentDirectory, folder);
            animationImagesPath = animationImagesPath.Replace(Environment.CurrentDirectory + "\\", "");
            List<MapMakerObjectProperty> animatedWorldMapProperties = new List<MapMakerObjectProperty>() {
                new MapMakerObjectProperty()
                {
                    PropertyName = "imagesPath",
                    DataType = typeof(string),
                    Value = animationImagesPath,
                    IsIgnoredInMapData = true,
                    Hidden = true
                },

                new MapMakerObjectProperty()
                {
                    PropertyName = "animationDelay",
                    DisplayName = "Animation Delay:",
                    DataType = typeof(int),
                    Value = 200,
                },
                new MapMakerObjectProperty()
                {
                    PropertyName = "animationStartIndex",
                    DisplayName = "Animation Start Index:",
                    DataType = typeof(int),
                    Value = 0,
                },
                new MapMakerObjectProperty()
                {
                    PropertyName = "key",
                    DataType = typeof(string),
                    Value = folder,
                    Hidden = true,
                    IsIgnoredInMapData = true
                }
            };

            MapMakerObject obj = null;
            if (imgName.Contains("keen4_cave_mountains_c1"))
            {
                properties.Add(new MapMakerObjectProperty()
                {
                    PropertyName = "hitboxes",
                    DataType = typeof(Rectangle[]),
                    Value = new Rectangle[]
                    {
                        new Rectangle(0, 0, img.Width / 3, img.Height),
                        new Rectangle(0, 0, img.Width, img.Height / 2),
                        new Rectangle(img.Width/ 3, img.Height - img.Height / 5, 16, 22),
                        new Rectangle(95, 52, 30, 32)
                    },
                    Hidden = true
                });
                var entryPointProp = properties.FirstOrDefault(p => p.PropertyName == "entryPoints");
                if (entryPointProp != null)
                    entryPointProp.Value = new Rectangle[]
                    {
                        new Rectangle(0, 60, 60, 32)
                    };

                var episodeProp = properties.FirstOrDefault(p => p.PropertyName == "episode");
                if (episodeProp != null) episodeProp.Value = GeneralGameConstants.Episodes.EPISODE_4;

                properties.Add(new MapMakerObjectProperty()
                {
                    PropertyName = "foregroundAreas",
                    DisplayName = "Foreground Areas:",
                    DataType = typeof(Rectangle[]),
                    Value = new Rectangle[]
                    {
                        new Rectangle(0, 0, img.Width / 2, img.Height),
                        new Rectangle(0, 0, img.Width, img.Height / 2)
                    },
                    Hidden = true
                });
                obj = new MapMakerObject(typeof(ForeGroundMultiHitboxWorldMapLevel),
                    file, false, properties.ToArray());
            }
            else if (imgName.Contains("keen4_crystal_cave_c1"))
            {
                properties.Add(new MapMakerObjectProperty()
                {
                    PropertyName = "hitboxes",
                    DisplayName = "Hitboxes:",
                    DataType = typeof(Rectangle[]),
                    Value = new Rectangle[]
                    {
                        new Rectangle(0, 0, img.Width / 3, img.Height),
                        new Rectangle(img.Width / 2, 0, img.Width / 2, img.Height / 2),
                        new Rectangle(img.Width - img.Width / 3, img.Height / 2, img.Width / 3, img.Height / 2),
                    },
                    Hidden = true
                });

                var entryPointProp = properties.FirstOrDefault(p => p.PropertyName == "entryPoints");
                if (entryPointProp != null)
                    entryPointProp.Value = new Rectangle[]
                    {
                        new Rectangle(0, 30, 60, 62)
                    };

                var episodeProp = properties.FirstOrDefault(p => p.PropertyName == "episode");
                if (episodeProp != null) episodeProp.Value = GeneralGameConstants.Episodes.EPISODE_4;

                properties.Add(new MapMakerObjectProperty()
                {
                    PropertyName = "foregroundAreas",
                    DisplayName = "Foreground Areas:",
                    DataType = typeof(Rectangle[]),
                    Value = new Rectangle[]
                    {
                        new Rectangle(0, 0, img.Width / 2, img.Height),
                        new Rectangle(img.Width / 2, 0, img.Width / 2, img.Height / 2),
                        new Rectangle(img.Width - img.Width / 3, img.Height / 2, img.Width / 3, img.Height / 2),
                        new Rectangle(46, 35, 30, 11),
                        new Rectangle(49,47, 9, 6),
                        new Rectangle(49, 53, 8, 3),
                        new Rectangle(50, 57, 3, 2),
                        new Rectangle(53, 56, 3, 4),
                        new Rectangle(44, 43, 15, 16)
                    },
                    Hidden = true
                });
                obj = new MapMakerObject(typeof(ForeGroundMultiHitboxWorldMapLevel),
                    file, false, properties.ToArray());
            }
            else if (imgName.Contains("keen4_level_fire_c2"))
            {
                properties.Add(new MapMakerObjectProperty()
                {
                    PropertyName = "hitboxes",
                    DisplayName = "Hitboxes:",
                    DataType = typeof(Rectangle[]),
                    Value = new Rectangle[]
                    {
                        new Rectangle(2, 2, 77, 26),
                        new Rectangle(2, 26, 48, 38),
                        new Rectangle(50, 54, 17, 9)
                    },
                    Hidden = true
                });

                var entryPointProp = properties.FirstOrDefault(p => p.PropertyName == "entryPoints");
                if (entryPointProp != null)
                    entryPointProp.Value = new Rectangle[]
                    {
                        new Rectangle(48, 30, 21, 24),
                        new Rectangle(74, 37, 13, 24)
                    };

                var episodeProp = properties.FirstOrDefault(p => p.PropertyName == "episode");
                if (episodeProp != null) episodeProp.Value = GeneralGameConstants.Episodes.EPISODE_4;

                properties.Add(new MapMakerObjectProperty()
                {
                    PropertyName = "foregroundAreas",
                    DisplayName = "Foreground Areas:",
                    DataType = typeof(Rectangle[]),
                    Value = new Rectangle[0],
                    Hidden = true
                });
                properties.AddRange(animatedWorldMapProperties);

                obj = new MapMakerObject(typeof(AnimatedForegroundMultiHitboxWorldMapLevel),
                    file, false, properties.ToArray());
            }
            else if (imgName.Contains("keen4_level_village2_c1"))
            {
                properties.Add(new MapMakerObjectProperty()
                {
                    PropertyName = "hitboxes",
                    DisplayName = "Hitboxes:",
                    DataType = typeof(Rectangle[]),
                    Value = new Rectangle[]
                    {
                        new Rectangle(0, 0, img.Width / 3, img.Height),
                        new Rectangle(img.Width - img.Width / 3, 0, img.Width / 3, img.Height)
                    },
                    Hidden = true
                });

                var entryPointProp = properties.FirstOrDefault(p => p.PropertyName == "entryPoints");
                if (entryPointProp != null)
                    entryPointProp.Value = new Rectangle[]
                    {
                        new Rectangle(30, 0, 30, 64)
                    };

                var episodeProp = properties.FirstOrDefault(p => p.PropertyName == "episode");
                if (episodeProp != null) episodeProp.Value = GeneralGameConstants.Episodes.EPISODE_4;

                obj = new MapMakerObject(typeof(MultiHitBoxWorldMapLevel), file, false,
                    properties.ToArray());
            }
            else if (imgName.Contains("keen4_mirage_c2"))
            {
                properties.Add(new MapMakerObjectProperty()
                {
                    PropertyName = "hitboxes",
                    DisplayName = "Hitboxes:",
                    DataType = typeof(Rectangle[]),
                    Value = new Rectangle[]
                   {
                        new Rectangle(0, 0, img.Width / 3, img.Height),
                        new Rectangle(img.Width / 2, 0, img.Width / 2, img.Height / 2),
                        new Rectangle(img.Width - img.Width / 3, img.Height / 2, img.Width / 3, img.Height / 2)
                   },
                    Hidden = true
                });

                var entryPointProp = properties.FirstOrDefault(p => p.PropertyName == "entryPoints");
                if (entryPointProp != null)
                    entryPointProp.Value = new Rectangle[]
                    {
                        new Rectangle(0, 30, 60, 62)
                    };

                var episodeProp = properties.FirstOrDefault(p => p.PropertyName == "episode");
                if (episodeProp != null) episodeProp.Value = GeneralGameConstants.Episodes.EPISODE_4;

                properties.Add(new MapMakerObjectProperty()
                {
                    PropertyName = "foregroundAreas",
                    DisplayName = "Foreground Areas:",
                    DataType = typeof(Rectangle[]),
                    Value = new Rectangle[]
                    {
                        new Rectangle(29, 45, 21, 1)
                    },
                    Hidden = true
                });
                properties.AddRange(animatedWorldMapProperties);

                obj = new MapMakerObject(typeof(Keen4MirageWorldMapLevel),
                    file, false, properties.ToArray());
            }
            else if (imgName.Contains("keen4_oasis_c1"))
            {
                properties.Add(new MapMakerObjectProperty()
                {
                    PropertyName = "hitboxes",
                    DisplayName = "Hitboxes:",
                    DataType = typeof(Rectangle[]),
                    Value = new Rectangle[]
                    {
                        new Rectangle(0, 0, img.Width / 3, img.Height),
                        new Rectangle(img.Width / 2, 0, img.Width / 2, img.Height / 2),
                        new Rectangle(img.Width - img.Width / 3, img.Height / 2, img.Width / 3, img.Height / 2)
                    },
                    Hidden = true
                });

                var entryPointProp = properties.FirstOrDefault(p => p.PropertyName == "entryPoints");
                if (entryPointProp != null)
                    entryPointProp.Value = new Rectangle[]
                    {
                        new Rectangle(0, 0, 96, 80)
                    };

                var episodeProp = properties.FirstOrDefault(p => p.PropertyName == "episode");
                if (episodeProp != null) episodeProp.Value = GeneralGameConstants.Episodes.EPISODE_4;

                properties.Add(new MapMakerObjectProperty()
                {
                    PropertyName = "foregroundAreas",
                    DisplayName = "Foreground Areas:",
                    DataType = typeof(Rectangle[]),
                    Value = new Rectangle[]
                    {
                        new Rectangle(41, 45, 11, 7),
                        new Rectangle(25,41, 15, 13),
                        new Rectangle(26, 51, 13, 6),
                        new Rectangle(50, 50, 4, 3),
                        new Rectangle(54, 50, 4, 4),
                        new Rectangle(58, 53, 3, 4),
                        new Rectangle(60, 56, 4, 3),
                        new Rectangle(60, 58, 6, 3),
                        new Rectangle(52, 43, 4, 4),
                        new Rectangle(49, 45, 5, 3)
                    },
                    Hidden = true
                });

                obj = new MapMakerObject(typeof(ForeGroundMultiHitboxWorldMapLevel),
                    file, false, properties.ToArray());
            }
            else if (imgName.Contains("keen4_pyramid_eye_c1"))
            {
                properties.Add(new MapMakerObjectProperty()
                {
                    PropertyName = "hitboxes",
                    DisplayName = "Hitboxes:",
                    DataType = typeof(Rectangle[]),
                    Value = new Rectangle[]
                    {
                        new Rectangle(0, 0, img.Width / 3, img.Height),
                        new Rectangle(img.Width / 2, 0, img.Width / 2, img.Height / 2),
                        new Rectangle(img.Width - img.Width / 3, img.Height / 2, img.Width / 3, img.Height / 2)
                    },
                    Hidden = true
                });

                var entryPointProp = properties.FirstOrDefault(p => p.PropertyName == "entryPoints");
                if (entryPointProp != null)
                    entryPointProp.Value = new Rectangle[]
                    {
                        new Rectangle(27, 46, 39, 19)
                    };

                var episodeProp = properties.FirstOrDefault(p => p.PropertyName == "episode");
                if (episodeProp != null) episodeProp.Value = GeneralGameConstants.Episodes.EPISODE_4;

                properties.Add(new MapMakerObjectProperty()
                {
                    PropertyName = "foregroundAreas",
                    DisplayName = "Foreground Areas:",
                    DataType = typeof(Rectangle[]),
                    Value = new Rectangle[]
                    {
                        new Rectangle(0, 0, 96, 63),
                        new Rectangle(0, 0, 32, 14),
                        new Rectangle(63, 62, 32, 14)
                    },
                    Hidden = true
                });

                obj = new MapMakerObject(typeof(ForeGroundMultiHitboxWorldMapLevel),
                    file, false, properties.ToArray());
            }
            else if (imgName.Contains("keen4_pyramid_forbidden_c1"))
            {
                properties.Add(new MapMakerObjectProperty()
                {
                    PropertyName = "hitboxes",
                    DisplayName = "Hitboxes:",
                    DataType = typeof(Rectangle[]),
                    Value = new Rectangle[]
                    {
                        new Rectangle(0, 0, img.Width / 3, img.Height),
                        new Rectangle(img.Width / 2, 0, img.Width / 2, img.Height / 2),
                        new Rectangle(img.Width - img.Width / 3, img.Height / 2, img.Width / 3, img.Height / 2)
                    },
                    Hidden = true
                });

                var entryPointProp = properties.FirstOrDefault(p => p.PropertyName == "entryPoints");
                if (entryPointProp != null)
                    entryPointProp.Value = new Rectangle[]
                    {
                        new Rectangle(27, 46, 39, 19)
                    };

                var episodeProp = properties.FirstOrDefault(p => p.PropertyName == "episode");
                if (episodeProp != null) episodeProp.Value = GeneralGameConstants.Episodes.EPISODE_4;

                properties.Add(new MapMakerObjectProperty()
                {
                    PropertyName = "foregroundAreas",
                    DisplayName = "Foreground Areas:",
                    DataType = typeof(Rectangle[]),
                    Value = new Rectangle[]
                    {
                        new Rectangle(0, 0, 96, 63),
                        new Rectangle(0, 0, 32, 14),
                        new Rectangle(63, 62, 32, 14)
                    },
                    Hidden = true
                });

                obj = new MapMakerObject(typeof(ForeGroundMultiHitboxWorldMapLevel),
                    file, false, properties.ToArray());
            }
            else if (imgName.Contains("keen4_pyramid_moon_c1"))
            {
                properties.Add(new MapMakerObjectProperty()
                {
                    PropertyName = "hitboxes",
                    DisplayName = "Hitboxes:",
                    DataType = typeof(Rectangle[]),
                    Value = new Rectangle[]
                    {
                       new Rectangle(0,0, 32, 68),
                       new Rectangle(31, 0, 32, 36),
                       new Rectangle(63, 0, 31, 68)
                    },
                    Hidden = true
                });

                var entryPointProp = properties.FirstOrDefault(p => p.PropertyName == "entryPoints");
                if (entryPointProp != null)
                    entryPointProp.Value = new Rectangle[]
                    {
                        new Rectangle(30, 38, 34, 15)
                    };

                var episodeProp = properties.FirstOrDefault(p => p.PropertyName == "episode");
                if (episodeProp != null) episodeProp.Value = GeneralGameConstants.Episodes.EPISODE_4;

                properties.Add(new MapMakerObjectProperty()
                {
                    PropertyName = "foregroundAreas",
                    DisplayName = "Foreground Areas:",
                    DataType = typeof(Rectangle[]),
                    Value = new Rectangle[]
                    {
                        new Rectangle(24, 0, 48, 53)
                    },
                    Hidden = true
                });

                obj = new MapMakerObject(typeof(ForeGroundMultiHitboxWorldMapLevel),
                    file, false, properties.ToArray());
            }
            else if (imgName.Contains("keen4_sand_yego_c1"))
            {
                properties.Add(new MapMakerObjectProperty()
                {
                    PropertyName = "hitboxes",
                    DisplayName = "Hitboxes:",
                    DataType = typeof(Rectangle[]),
                    Value = new Rectangle[]
                    {
                        new Rectangle(8, 6, 75, 18),
                        new Rectangle(3, 30, 13, 12),
                        new Rectangle(74, 32, 17, 11),
                        new Rectangle(0, 45, 31, 20),
                        new Rectangle(64, 44, 31, 20)
                    },
                    Hidden = true
                });

                var entryPointProp = properties.FirstOrDefault(p => p.PropertyName == "entryPoints");
                if (entryPointProp != null)
                    entryPointProp.Value = new Rectangle[]
                    {
                        new Rectangle(15, 27, 96, 64)
                    };

                var episodeProp = properties.FirstOrDefault(p => p.PropertyName == "episode");
                if (episodeProp != null) episodeProp.Value = GeneralGameConstants.Episodes.EPISODE_4;

                properties.Add(new MapMakerObjectProperty()
                {
                    PropertyName = "foregroundAreas",
                    DisplayName = "Foreground Areas:",
                    DataType = typeof(Rectangle[]),
                    Value = new Rectangle[]
                    {
                        new Rectangle(24, 31, 2, 14),
                        new Rectangle(27, 28, 7, 19),
                        new Rectangle(32, 32, 5, 14),
                        new Rectangle(36, 28, 9, 19),
                        new Rectangle(35, 33, 5, 14),
                        new Rectangle(50, 28, 8, 19),
                        new Rectangle(58, 33, 2, 14),
                        new Rectangle(60, 28, 7, 19),
                        new Rectangle(67, 33, 3, 13),
                        new Rectangle(24, 34, 46, 12)
                    },
                    Hidden = true
                });

                obj = new MapMakerObject(typeof(ForeGroundMultiHitboxWorldMapLevel),
                    file, false, properties.ToArray());
            }
            else if (imgName.Contains("keen4_small_village_c1"))
            {
                properties.Add(new MapMakerObjectProperty()
                {
                    PropertyName = "hitboxes",
                    DisplayName = "Hitboxes:",
                    DataType = typeof(Rectangle[]),
                    Value = new Rectangle[]
                    {
                        new Rectangle(0, 0, 10, 48),
                        new Rectangle(8, 11, 16, 15),
                        new Rectangle(8, 26, 41, 22),
                        new Rectangle(32, 34, 11, 2)
                    },
                    Hidden = true
                });

                var entryPointProp = properties.FirstOrDefault(p => p.PropertyName == "entryPoints");
                if (entryPointProp != null)
                    entryPointProp.Value = new Rectangle[]
                    {
                        new Rectangle(23, 0, 48, 25),
                        new Rectangle(48, 24, 23, 24)
                    };

                var episodeProp = properties.FirstOrDefault(p => p.PropertyName == "episode");
                if (episodeProp != null) episodeProp.Value = GeneralGameConstants.Episodes.EPISODE_4;

                properties.Add(new MapMakerObjectProperty()
                {
                    PropertyName = "foregroundAreas",
                    DisplayName = "Foreground Areas:",
                    DataType = typeof(Rectangle[]),
                    Value = new Rectangle[0],
                    Hidden = true
                });

                obj = new MapMakerObject(typeof(ForeGroundMultiHitboxWorldMapLevel),
                    file, false, properties.ToArray());
            }
            else if (imgName.Contains("keen4_small_village_c1"))
            {
                properties.Add(new MapMakerObjectProperty()
                {
                    PropertyName = "hitboxes",
                    DisplayName = "Hitboxes:",
                    DataType = typeof(Rectangle[]),
                    Value = new Rectangle[]
                    {
                        new Rectangle(0, 0, img.Width / 3, img.Height),
                        new Rectangle(img.Width / 2, 0, img.Width / 2, img.Height / 2),
                        new Rectangle(img.Width - img.Width / 3, img.Height / 2, img.Width / 3, img.Height / 2)
                    },
                    Hidden = true
                });

                var entryPointProp = properties.FirstOrDefault(p => p.PropertyName == "entryPoints");
                if (entryPointProp != null)
                    entryPointProp.Value = new Rectangle[]
                    {
                        new Rectangle(0, 60, 60, 32)
                    };

                var episodeProp = properties.FirstOrDefault(p => p.PropertyName == "episode");
                if (episodeProp != null) episodeProp.Value = GeneralGameConstants.Episodes.EPISODE_4;

                properties.Add(new MapMakerObjectProperty()
                {
                    PropertyName = "foregroundAreas",
                    DisplayName = "Foreground Areas:",
                    DataType = typeof(Rectangle[]),
                    Value = new Rectangle[]
                    {
                        new Rectangle(0, 0, img.Width / 2, img.Height),
                        new Rectangle(img.Width / 2, 0, img.Width / 2, img.Height / 2),
                        new Rectangle(img.Width - img.Width / 3, img.Height / 2, img.Width / 3, img.Height / 2)
                    },
                    Hidden = true
                });

                obj = new MapMakerObject(typeof(ForeGroundMultiHitboxWorldMapLevel),
                    file, false, properties.ToArray());
            }
            else if (imgName.Contains("keen4_tar_isle_c2"))
            {
                properties.Add(new MapMakerObjectProperty()
                {
                    PropertyName = "hitboxes",
                    DisplayName = "Hitboxes:",
                    DataType = typeof(Rectangle[]),
                    Value = new Rectangle[]
                    {
                            new Rectangle(2, 40, 94, 87),
                            new Rectangle(10, 22, 13, 15),
                            new Rectangle(86, 32, 6, 7)
                    },
                    Hidden = true
                });

                var entryPointProp = properties.FirstOrDefault(p => p.PropertyName == "entryPoints");
                if (entryPointProp != null)
                    entryPointProp.Value = new Rectangle[]
                    {
                        new Rectangle(25, 21, 53, 22)
                    };

                var episodeProp = properties.FirstOrDefault(p => p.PropertyName == "episode");
                if (episodeProp != null) episodeProp.Value = GeneralGameConstants.Episodes.EPISODE_4;

                properties.Add(new MapMakerObjectProperty()
                {
                    PropertyName = "foregroundAreas",
                    DisplayName = "Foreground Areas:",
                    DataType = typeof(Rectangle[]),
                    Value = new Rectangle[0],
                    Hidden = true
                });
                properties.AddRange(animatedWorldMapProperties);

                obj = new MapMakerObject(typeof(AnimatedForegroundMultiHitboxWorldMapLevel),
                    file, false, properties.ToArray());
            }
            else if (imgName.Contains("keen4_underground_c1"))
            {
                properties.Add(new MapMakerObjectProperty()
                {
                    PropertyName = "hitboxes",
                    DisplayName = "Hitboxes:",
                    DataType = typeof(Rectangle[]),
                    Value = new Rectangle[]
                    {
                        new Rectangle(0, 0, 159, 25),
                        new Rectangle(0, 24, 98, 17),
                        new Rectangle(0, 41, 58, 20),
                        new Rectangle(68, 92, 90, 22),
                        new Rectangle(85, 83, 73, 11),
                        new Rectangle(108, 76, 53, 11),
                        new Rectangle(151, 0, 7, 115)
                    },
                    Hidden = true
                });

                var entryPointProp = properties.FirstOrDefault(p => p.PropertyName == "entryPoints");
                if (entryPointProp != null)
                    entryPointProp.Value = new Rectangle[]
                    {
                        new Rectangle(80, 16, 77, 68)
                    };

                var episodeProp = properties.FirstOrDefault(p => p.PropertyName == "episode");
                if (episodeProp != null) episodeProp.Value = GeneralGameConstants.Episodes.EPISODE_4;

                properties.Add(new MapMakerObjectProperty()
                {
                    PropertyName = "foregroundAreas",
                    DisplayName = "Foreground Areas:",
                    DataType = typeof(Rectangle[]),
                    Value = new Rectangle[]
                    {
                        new Rectangle(126, 0, 32, 20),
                        new Rectangle(135, 22, 23, 7),
                        new Rectangle(139, 28, 19, 6),
                        new Rectangle(139, 48, 19, 67),
                        new Rectangle(84, 86, 75, 29),
                        new Rectangle(98, 74, 61, 13),
                        new Rectangle(112, 68, 10, 7),
                        new Rectangle(133, 57, 16, 16)
                    },
                    Hidden = true
                });

                obj = new MapMakerObject(typeof(ForeGroundMultiHitboxWorldMapLevel),
                    file, false, properties.ToArray());
            }
            else if (imgName.Contains("keen4_village_c1"))
            {
                properties.Add(new MapMakerObjectProperty()
                {
                    PropertyName = "hitboxes",
                    DisplayName = "Hitboxes:",
                    DataType = typeof(Rectangle[]),
                    Value = new Rectangle[]
                    {
                        new Rectangle(0, 0, 33, 80),
                        new Rectangle(64, 0, 48, 80),
                        new Rectangle(32, 66, 31, 12)
                    },
                    Hidden = true
                });

                var entryPointProp = properties.FirstOrDefault(p => p.PropertyName == "entryPoints");
                if (entryPointProp != null)
                    entryPointProp.Value = new Rectangle[]
                    {
                        new Rectangle(34, 16, 32, 48)
                    };

                var episodeProp = properties.FirstOrDefault(p => p.PropertyName == "episode");
                if (episodeProp != null) episodeProp.Value = GeneralGameConstants.Episodes.EPISODE_4;

                properties.Add(new MapMakerObjectProperty()
                {
                    PropertyName = "foregroundAreas",
                    DisplayName = "Foreground Areas:",
                    DataType = typeof(Rectangle[]),
                    Value = new Rectangle[0],
                    Hidden = true
                });

                properties.Add(new MapMakerObjectProperty()
                {
                    PropertyName = "orientation",
                    DisplayName = "Orientation:",
                    DataType = typeof(Orientation),
                    Value = Orientation.NORMAL,
                    PossibleValues = Enum.GetNames(typeof(Orientation)),
                });

                obj = new MapMakerObject(typeof(Keen4GatedVillageWorldMapLevel),
                    file, false, properties.ToArray());
            }
            else if (imgName.Contains("keen4_well_of_wishes_c1"))
            {
                properties.Add(new MapMakerObjectProperty()
                {
                    PropertyName = "hitboxes",
                    DisplayName = "Hitboxes:",
                    DataType = typeof(Rectangle[]),
                    Value = new Rectangle[]
                    {
                        new Rectangle(15, 10, 63, 31),
                        new Rectangle(50, 48, 25, 9),
                        new Rectangle(48, 56, 5, 10)
                    },
                    Hidden = true
                });

                var entryPointProp = properties.FirstOrDefault(p => p.PropertyName == "entryPoints");
                if (entryPointProp != null)
                    entryPointProp.Value = new Rectangle[]
                    {
                        new Rectangle(35, 32, 32, 15),
                        new Rectangle(20, 38, 30, 21)
                    };

                var episodeProp = properties.FirstOrDefault(p => p.PropertyName == "episode");
                if (episodeProp != null) episodeProp.Value = GeneralGameConstants.Episodes.EPISODE_4;

                properties.Add(new MapMakerObjectProperty()
                {
                    PropertyName = "foregroundAreas",
                    DisplayName = "Foreground Areas:",
                    DataType = typeof(Rectangle[]),
                    Value = new Rectangle[0],
                    Hidden = true
                });

                obj = new MapMakerObject(typeof(ForeGroundMultiHitboxWorldMapLevel),
                    file, false, properties.ToArray());
            }
            else if (imgName.Contains("keen5_jet_fuel_exhaust_c2"))
            {
                properties.Add(new MapMakerObjectProperty()
                {
                    PropertyName = "hitboxes",
                    DisplayName = "Hitboxes:",
                    DataType = typeof(Rectangle[]),
                    Value = new Rectangle[]
                    {
                            new Rectangle(24, 0, 124, 100),
                            new Rectangle(146, 72, 194, 26),
                            new Rectangle(216, 0, 124, 16),
                            new Rectangle(312, 0, 28, 90),
                            new Rectangle(153, 76, 117, 17),
                            new Rectangle(271,79,14,17),
                            new Rectangle(285, 82, 13, 17),
                            new Rectangle(298, 85, 12, 16)
                    },
                    Hidden = true
                });

                var entryPointProp = properties.FirstOrDefault(p => p.PropertyName == "entryPoints");
                if (entryPointProp != null)
                    entryPointProp.Value = new Rectangle[]
                    {
                        new Rectangle(150,16, 158, 40),
                        new Rectangle(150, 0, 64, 16)
                    };

                var episodeProp = properties.FirstOrDefault(p => p.PropertyName == "episode");
                if (episodeProp != null) episodeProp.Value = GeneralGameConstants.Episodes.EPISODE_5;

                properties.Add(new MapMakerObjectProperty()
                {
                    PropertyName = "foregroundAreas",
                    DisplayName = "Foreground Areas:",
                    DataType = typeof(Rectangle[]),
                    Value = new Rectangle[0],
                    Hidden = true
                });
                properties.AddRange(animatedWorldMapProperties);

                obj = new MapMakerObject(typeof(AnimatedForegroundMultiHitboxWorldMapLevel),
                    file, false, properties.ToArray());
            }
            else if (imgName.Contains("keen5_hallway_vertical") && imgName.Contains("c1"))
            {
                properties.Add(new MapMakerObjectProperty()
                {
                    PropertyName = "hitboxes",
                    DisplayName = "Hitboxes:",
                    DataType = typeof(Rectangle[]),
                    Value = new Rectangle[]
                      {
                                new Rectangle(0, 0, 32, 86),
                                new Rectangle(0, 67, 19, 111),
                                new Rectangle(0, 181, 32, 40),
                                new Rectangle(95, 0, 32, 86),
                                new Rectangle(108, 67, 20, 86),
                                new Rectangle(96,151, 32,70),
                      },
                    Hidden = true
                });

                var entryPointProp = properties.FirstOrDefault(p => p.PropertyName == "entryPoints");
                if (entryPointProp != null)
                    entryPointProp.Value = new Rectangle[]
                    {
                        new Rectangle(21, 1, 80, 220)
                    };

                var episodeProp = properties.FirstOrDefault(p => p.PropertyName == "episode");
                if (episodeProp != null) episodeProp.Value = GeneralGameConstants.Episodes.EPISODE_5;

                properties.Add(new MapMakerObjectProperty()
                {
                    PropertyName = "foregroundAreas",
                    DisplayName = "Foreground Areas:",
                    DataType = typeof(Rectangle[]),
                    Value = new Rectangle[]
                    {
                        new Rectangle(45, 15, 37, 146),
                        new Rectangle(31, 21, 10, 142),
                        new Rectangle(37, 19, 10, 144),
                        new Rectangle(82, 21, 10, 142),
                        new Rectangle(29, 26, 4, 52),
                        new Rectangle(31, 117, 10, 48),
                        new Rectangle(85, 117, 10, 48),
                        new Rectangle(27, 119, 10, 52),
                        new Rectangle(89, 117, 6, 54),
                        new Rectangle(22, 122, 9, 60),
                        new Rectangle(16, 126, 16, 56),
                        new Rectangle(92, 117, 10, 58),
                        new Rectangle(100, 121, 6, 52),
                        new Rectangle(19, 91, 8, 6),
                        new Rectangle(27, 96, 2, 4),
                        new Rectangle(31, 100, 2, 2),
                        new Rectangle(22, 99, 2, 2),
                        new Rectangle(24, 101, 2, 2),
                        new Rectangle(19, 115, 2, 2),
                        new Rectangle(22, 118, 2, 2),
                        new Rectangle(98, 94, 2, 2),
                        new Rectangle(102, 96, 2, 2),
                        new Rectangle(99,97, 4, 2),
                        new Rectangle(98, 100, 4, 2),
                        new Rectangle(95, 102, 2, 2),
                        new Rectangle(93, 103, 2, 2),
                        new Rectangle(105, 117, 2, 2),
                        new Rectangle(103, 119, 2, 2),
                    },
                    Hidden = true
                });

                obj = new MapMakerObject(typeof(ForeGroundMultiHitboxWorldMapLevel),
                    file, false, properties.ToArray());
            }
            else if (imgName.Contains("keen5_world_map_sphere_right_c1"))
            {
                properties.Add(new MapMakerObjectProperty()
                {
                    PropertyName = "hitboxes",
                    DisplayName = "Hitboxes:",
                    DataType = typeof(Rectangle[]),
                    Value = new Rectangle[]
                   {
                        new Rectangle(155, 71, 11, 36),
                        new Rectangle(116, 55, 114, 16),
                        new Rectangle(134, 105, 162, 33),
                        new Rectangle(235, 73, 61, 5)
                   },
                    Hidden = true
                });

                var entryPointProp = properties.FirstOrDefault(p => p.PropertyName == "entryPoints");
                if (entryPointProp != null)
                    entryPointProp.Value = new Rectangle[]
                    {
                        new Rectangle(157, 71, 74, 64)
                    };

                var episodeProp = properties.FirstOrDefault(p => p.PropertyName == "episode");
                if (episodeProp != null) episodeProp.Value = GeneralGameConstants.Episodes.EPISODE_5;

                properties.Add(new MapMakerObjectProperty()
                {
                    PropertyName = "foregroundAreas",
                    DisplayName = "Foreground Areas:",
                    DataType = typeof(Rectangle[]),
                    Value = new Rectangle[]
                    {
                        new Rectangle(144, 71, 73, 52),
                        new Rectangle(215, 87, 5, 15),
                        new Rectangle(221, 91, 4, 12),
                        new Rectangle(225, 96, 5, 8),
                        new Rectangle(232, 101, 4, 4),
                        new Rectangle(211, 93, 14, 13)
                    },
                    Hidden = true
                });

                obj = new MapMakerObject(typeof(ForeGroundMultiHitboxWorldMapLevel),
                    file, false, properties.ToArray());
            }
            else if (imgName.Contains("keen5_world_map_sphere_left_c1"))
            {
                properties.Add(new MapMakerObjectProperty()
                {
                    PropertyName = "hitboxes",
                    DisplayName = "Hitboxes:",
                    DataType = typeof(Rectangle[]),
                    Value = new Rectangle[]
                   {
                        new Rectangle(0, 98, 117, 5),
                        new Rectangle(116, 98, 16, 64),
                        new Rectangle(0, 131, 136, 30),
                   },
                    Hidden = true
                });

                var entryPointProp = properties.FirstOrDefault(p => p.PropertyName == "entryPoints");
                if (entryPointProp != null)
                    entryPointProp.Value = new Rectangle[]
                    {
                        new Rectangle(15, 103, 118, 27)
                    };

                var episodeProp = properties.FirstOrDefault(p => p.PropertyName == "episode");
                if (episodeProp != null) episodeProp.Value = GeneralGameConstants.Episodes.EPISODE_5;

                properties.Add(new MapMakerObjectProperty()
                {
                    PropertyName = "foregroundAreas",
                    DisplayName = "Foreground Areas:",
                    DataType = typeof(Rectangle[]),
                    Value = new Rectangle[]
                    {
                        new Rectangle(48, 97, 74, 34),
                        new Rectangle(42, 112, 6, 19),
                        new Rectangle(39, 115, 4, 16),
                        new Rectangle(34, 119, 4, 14),
                        new Rectangle(232, 101, 4, 4),
                        new Rectangle(211, 93, 14, 13),
                        new Rectangle(30, 123, 4, 8)
                    },
                    Hidden = true
                });

                obj = new MapMakerObject(typeof(ForeGroundMultiHitboxWorldMapLevel),
                    file, false, properties.ToArray());
            }
            else if (imgName.Contains("keen5_world_map_sphere_up_c1"))
            {
                properties.Add(new MapMakerObjectProperty()
                {
                    PropertyName = "hitboxes",
                    DisplayName = "Hitboxes:",
                    DataType = typeof(Rectangle[]),
                    Value = new Rectangle[]
                   {
                        new Rectangle(58, 0, 32, 67),
                        new Rectangle(58, 56, 130, 3),
                        new Rectangle(154, 0, 32, 67),
                   },
                    Hidden = true
                });

                var entryPointProp = properties.FirstOrDefault(p => p.PropertyName == "entryPoints");
                if (entryPointProp != null)
                    entryPointProp.Value = new Rectangle[]
                    {
                        new Rectangle(89, 8, 64, 48)
                    };

                var episodeProp = properties.FirstOrDefault(p => p.PropertyName == "episode");
                if (episodeProp != null) episodeProp.Value = GeneralGameConstants.Episodes.EPISODE_5;

                properties.Add(new MapMakerObjectProperty()
                {
                    PropertyName = "foregroundAreas",
                    DisplayName = "Foreground Areas:",
                    DataType = typeof(Rectangle[]),
                    Value = new Rectangle[]
                    {
                        new Rectangle(90, 5, 14, 2),
                        new Rectangle(141, 5, 14, 2),
                        new Rectangle(88, 7, 71, 52)
                    },
                    Hidden = true
                });

                obj = new MapMakerObject(typeof(ForeGroundMultiHitboxWorldMapLevel),
                    file, false, properties.ToArray());
            }
            else if (imgName.Contains("keen5_world_map_sphere_down_c1"))
            {
                properties.Add(new MapMakerObjectProperty()
                {
                    PropertyName = "hitboxes",
                    DisplayName = "Hitboxes:",
                    DataType = typeof(Rectangle[]),
                    Value = new Rectangle[]
                   {
                        new Rectangle(62, 160, 32, 121),
                        new Rectangle(65, 150, 126, 8),
                        new Rectangle(158, 137, 32, 144),
                   },
                    Hidden = true
                });

                var entryPointProp = properties.FirstOrDefault(p => p.PropertyName == "entryPoints");
                if (entryPointProp != null)
                    entryPointProp.Value = new Rectangle[]
                    {
                        new Rectangle(62, 107, 129, 92)
                    };

                var episodeProp = properties.FirstOrDefault(p => p.PropertyName == "episode");
                if (episodeProp != null) episodeProp.Value = GeneralGameConstants.Episodes.EPISODE_5;

                properties.Add(new MapMakerObjectProperty()
                {
                    PropertyName = "foregroundAreas",
                    DisplayName = "Foreground Areas:",
                    DataType = typeof(Rectangle[]),
                    Value = new Rectangle[]
                    {
                        new Rectangle(62, 99, 129, 98),
                        new Rectangle(62, 200, 47, 4),
                        new Rectangle(77, 203, 24, 4),
                        new Rectangle(76, 208, 2, 6),
                        new Rectangle(136, 196, 58, 4),
                        new Rectangle(144, 199, 48, 4),
                        new Rectangle(150, 204, 41, 4),
                        new Rectangle(157, 208, 35, 8),
                        new Rectangle(71, 196, 37, 5)
                    },
                    Hidden = true
                });

                obj = new MapMakerObject(typeof(ForeGroundMultiHitboxWorldMapLevel),
                    file, false, properties.ToArray());
            }
            else if (imgName.Contains("keen5_world_map_barrier_level_horizontal_c1"))
            {
                properties.Add(new MapMakerObjectProperty()
                {
                    PropertyName = "hitboxes",
                    DisplayName = "Hitboxes:",
                    DataType = typeof(Rectangle[]),
                    Value = new Rectangle[]
                    {
                        new Rectangle(10, 0, 12, 62),
                    },
                    Hidden = true
                });

                var entryPointProp = properties.FirstOrDefault(p => p.PropertyName == "entryPoints");
                if (entryPointProp != null)
                    entryPointProp.Value = new Rectangle[]
                    {
                        new Rectangle(0, 0, 10, 62),
                        new Rectangle(20, 0, 10, 62)
                    };

                var episodeProp = properties.FirstOrDefault(p => p.PropertyName == "episode");
                if (episodeProp != null) episodeProp.Value = GeneralGameConstants.Episodes.EPISODE_5;

                properties.Add(new MapMakerObjectProperty()
                {
                    PropertyName = "foregroundAreas",
                    DisplayName = "Foreground Areas:",
                    DataType = typeof(Rectangle[]),
                    Value = new Rectangle[0],
                    Hidden = true
                });

                properties.Add(new MapMakerObjectProperty()
                {
                    PropertyName = "isActive",
                    DataType = typeof(bool),
                    Value = true,
                    Hidden = true
                });

                obj = new MapMakerObject(typeof(BarrierLevel),
                    file, false, properties.ToArray());
            }
            else if (imgName.Contains("keen5_world_map_barrier_level_vertical_c1"))
            {
                properties.Add(new MapMakerObjectProperty()
                {
                    PropertyName = "hitboxes",
                    DisplayName = "Hitboxes:",
                    DataType = typeof(Rectangle[]),
                    Value = new Rectangle[]
                    {
                        new Rectangle(0, 8, 60, 10),
                    },
                    Hidden = true
                });

                var entryPointProp = properties.FirstOrDefault(p => p.PropertyName == "entryPoints");
                if (entryPointProp != null)
                    entryPointProp.Value = new Rectangle[]
                    {
                        new Rectangle(0, 0, 60, 8),
                        new Rectangle(0, 18, 60, 8)
                    };

                var episodeProp = properties.FirstOrDefault(p => p.PropertyName == "episode");
                if (episodeProp != null) episodeProp.Value = GeneralGameConstants.Episodes.EPISODE_5;

                properties.Add(new MapMakerObjectProperty()
                {
                    PropertyName = "foregroundAreas",
                    DisplayName = "Foreground Areas:",
                    DataType = typeof(Rectangle[]),
                    Value = new Rectangle[0],
                    Hidden = true
                });

                properties.Add(new MapMakerObjectProperty()
                {
                    PropertyName = "isActive",
                    DataType = typeof(bool),
                    Value = true,
                    Hidden = true
                });

                obj = new MapMakerObject(typeof(BarrierLevel),
                    file, false, properties.ToArray());
            }
            else if (imgName.Contains("keen5_world_map_corridor_c1"))
            {
                properties.Add(new MapMakerObjectProperty()
                {
                    PropertyName = "hitboxes",
                    DisplayName = "Hitboxes:",
                    DataType = typeof(Rectangle[]),
                    Value = new Rectangle[]
                    {
                        new Rectangle(0, 0, 159, 36),
                        new Rectangle(0, 115, 160, 12)
                    },
                    Hidden = true
                });

                var entryPointProp = properties.FirstOrDefault(p => p.PropertyName == "entryPoints");
                if (entryPointProp != null)
                    entryPointProp.Value = new Rectangle[]
                    {
                        new Rectangle(0, 30, 160, 86),
                    };

                var episodeProp = properties.FirstOrDefault(p => p.PropertyName == "episode");
                if (episodeProp != null) episodeProp.Value = GeneralGameConstants.Episodes.EPISODE_5;

                properties.Add(new MapMakerObjectProperty()
                {
                    PropertyName = "foregroundAreas",
                    DisplayName = "Foreground Areas:",
                    DataType = typeof(Rectangle[]),
                    Value = new Rectangle[]
                    {
                        new Rectangle(2, 15, 140, 14),
                        new Rectangle(0, 29, 140, 10),
                        new Rectangle(0, 39, 128, 15),
                        new Rectangle(0, 53, 36, 74),
                        new Rectangle(95, 53, 42, 74),
                        new Rectangle(0, 104, 138, 24),
                        new Rectangle(37, 55, 6, 46),
                        new Rectangle(38, 96, 56, 6),
                        new Rectangle(38, 56, 6, 28),
                          new Rectangle(38, 56, 4, 46),
                          new Rectangle(46, 56, 2, 2),
                          new Rectangle(52, 56, 6, 2),
                          new Rectangle(52, 56, 4, 4),
                          new Rectangle(38, 58, 8, 2),
                          new Rectangle(50, 58, 4, 4),
                          new Rectangle(48, 60, 2, 6),
                          new Rectangle(46, 62, 6, 2),
                          new Rectangle(38, 64, 10, 4),
                          new Rectangle(38, 64, 8, 6),
                          new Rectangle(68, 64, 2, 2),
                          new Rectangle(66, 66, 2, 2),
                          new Rectangle(64, 68, 2, 2),
                          new Rectangle(62, 70, 2, 2),
                          new Rectangle(58, 72, 4, 2),
                          new Rectangle(58, 72, 2, 4),
                          new Rectangle(50, 74, 2, 2),
                          new Rectangle(54, 74, 4, 4),
                          new Rectangle(48, 76, 2, 2),
                          new Rectangle(52, 76, 4, 6),
                          new Rectangle(46, 78, 2, 2),
                          new Rectangle(50, 78, 2, 8),
                          new Rectangle(38, 80, 8, 2),
                          new Rectangle(48, 80, 6, 4),
                          new Rectangle(60, 80, 2, 2),
                          new Rectangle(92, 80, 2, 6),
                          new Rectangle(46, 82, 4, 6),
                          new Rectangle(58, 82, 2, 2),
                          new Rectangle(90, 82, 4, 4),
                          new Rectangle(44, 84, 4, 6),
                          new Rectangle(56, 84, 2, 2),
                          new Rectangle(88, 84, 4, 4),
                          new Rectangle(38, 86, 6, 16),
                          new Rectangle(38, 86, 8, 6),
                          new Rectangle(54, 86, 2, 2),
                          new Rectangle(86, 86, 4, 4),
                          new Rectangle(52, 88, 2, 2),
                          new Rectangle(80, 88, 2, 2),
                          new Rectangle(84, 88, 2, 6),
                          new Rectangle(50, 90, 2, 2),
                          new Rectangle(78, 90, 2, 2),
                          new Rectangle(82, 90, 6, 2),
                          new Rectangle(92, 90, 2, 2),
                          new Rectangle(48, 92, 2, 2),
                          new Rectangle(76, 92, 2, 2),
                          new Rectangle(80, 92, 4, 10),
                          new Rectangle(90, 92, 2, 2),
                          new Rectangle(46, 94, 2, 8),
                          new Rectangle(74, 94, 2, 8),
                          new Rectangle(78, 94, 6, 8),
                          new Rectangle(88, 94, 2, 8),
                          new Rectangle(38, 96, 56, 6),
                    },
                    Hidden = true
                });

                obj = new MapMakerObject(typeof(ForeGroundMultiHitboxWorldMapLevel),
                    file, false, properties.ToArray());
            }
            else if (imgName.Contains("keen5_world_map_secret_level_c1"))
            {
                properties.Add(new MapMakerObjectProperty()
                {
                    PropertyName = "hitboxes",
                    DisplayName = "Hitboxes:",
                    DataType = typeof(Rectangle[]),
                    Value = new Rectangle[]
                   {
                        new Rectangle(198, 45, 60, 23),
                        new Rectangle(198, 147, 60, 12),
                        new Rectangle(88, 119, 78, 104),
                        new Rectangle(71, 142, 24, 81),
                        new Rectangle(66, 117, 25, 10),
                        new Rectangle(20, 69, 28, 24),
                        new Rectangle(3, 96, 59, 63),
                        new Rectangle(25, 160, 46, 14),
                        new Rectangle(165, 147, 178, 76),
                        new Rectangle(198, 73, 64, 18),
                   },
                    Hidden = true
                });

                var entryPointProp = properties.FirstOrDefault(p => p.PropertyName == "entryPoints");
                if (entryPointProp != null)
                    entryPointProp.Value = new Rectangle[]
                    {
                        new Rectangle(262, 63, 26, 82),
                        new Rectangle(175, 69, 25, 60)
                    };

                var episodeProp = properties.FirstOrDefault(p => p.PropertyName == "episode");
                if (episodeProp != null) episodeProp.Value = GeneralGameConstants.Episodes.EPISODE_5;

                properties.Add(new MapMakerObjectProperty()
                {
                    PropertyName = "foregroundAreas",
                    DisplayName = "Foreground Areas:",
                    DataType = typeof(Rectangle[]),
                    Value = new Rectangle[]
                    {
                        new Rectangle(198, 74, 66, 75),
                    },
                    Hidden = true
                });

                properties.Add(new MapMakerObjectProperty()
                {
                    PropertyName = "isActive",
                    DataType = typeof(bool),
                    Value = true,
                    Hidden = true
                });

                properties.Add(new MapMakerObjectProperty()
                {
                    PropertyName = "barrierHitbox",
                    DataType = typeof(Rectangle),
                    Value = new Rectangle(198, 65, 76, 94),
                    Hidden = true
                });

                obj = new MapMakerObject(typeof(Keen5SecretLevel),
                    file, false, properties.ToArray());
            }
            else if (imgName.Contains("keen6_world_map_bloogwater_crossing_c2"))
            {
                var hitboxesForCollision = new Rectangle[]
                   {
                        new Rectangle(0, 64, 28, 64),
                        new Rectangle(32, 90, 34, 38),
                        new Rectangle(64, 0, 64, 28),
                        new Rectangle(99, 28, 28, 34),
                        new Rectangle(46, 46, 34, 28),
                        new Rectangle(73, 36, 20, 30)
                   };
                properties.Add(new MapMakerObjectProperty()
                {
                    PropertyName = "hitboxes",
                    DisplayName = "Hitboxes:",
                    DataType = typeof(Rectangle[]),
                    Value = hitboxesForCollision,
                    Hidden = true
                });

                var entryPointProp = properties.FirstOrDefault(p => p.PropertyName == "entryPoints");
                if (entryPointProp != null)
                    entryPointProp.Value = new Rectangle[]
                    {
                        new Rectangle(34, 36, 60, 58),
                    };

                var episodeProp = properties.FirstOrDefault(p => p.PropertyName == "episode");
                if (episodeProp != null) episodeProp.Value = GeneralGameConstants.Episodes.EPISODE_6;

                properties.Add(new MapMakerObjectProperty()
                {
                    PropertyName = "foregroundAreas",
                    DisplayName = "Foreground Areas:",
                    DataType = typeof(Rectangle[]),
                    Value = new Rectangle[0],
                    Hidden = true
                });

                properties.Add(new MapMakerObjectProperty()
                {
                    PropertyName = "isActive",
                    DataType = typeof(bool),
                    Value = true,
                    Hidden = true
                });

                properties.Add(new MapMakerObjectProperty()
                {
                    PropertyName = "spriteSheet",
                    DataType = typeof(Image[]),
                    Value = SpriteSheet.BloogwaterCrossingImages,
                    Hidden = true,
                    IsIgnoredInMapData = true
                });

                properties.Add(new MapMakerObjectProperty()
                {
                    PropertyName = "updateDelay",
                    DisplayName = "Animation Delay:",
                    DataType = typeof(int),
                    Value = 2,
                });

                properties.Add(new MapMakerObjectProperty()
                {
                    PropertyName = "hitboxesToRemove",
                    DataType = typeof(Rectangle[]),
                    Value = new Rectangle[] {
                        hitboxesForCollision[4],
                        hitboxesForCollision.Last()
                    },
                    Hidden = true,
                    IsIgnoredInMapData = true
                });

                obj = new MapMakerObject(typeof(AnimatedBarrierLevel),
                    file, false, properties.ToArray());
            }
            else if (imgName.Contains("keen6_world_map_dome_c1"))
            {
                properties.Add(new MapMakerObjectProperty()
                {
                    PropertyName = "hitboxes",
                    DisplayName = "Hitboxes:",
                    DataType = typeof(Rectangle[]),
                    Value = new Rectangle[]
                   {
                        new Rectangle(13, 59, 19, 36),
                        new Rectangle(0, 96, 16, 46),
                        new Rectangle(64, 96, 40, 64),
                        new Rectangle(102, 98, 59, 29),
                        new Rectangle(102, 128, 43, 30),
                        new Rectangle(18, 57, 134, 24),
                        new Rectangle(44, 150, 60, 10)
                   },
                    Hidden = true
                });

                var entryPointProp = properties.FirstOrDefault(p => p.PropertyName == "entryPoints");
                if (entryPointProp != null)
                    entryPointProp.Value = new Rectangle[]
                    {
                        new Rectangle(16, 82, 132, 64)
                    };

                var episodeProp = properties.FirstOrDefault(p => p.PropertyName == "episode");
                if (episodeProp != null) episodeProp.Value = GeneralGameConstants.Episodes.EPISODE_6;

                properties.Add(new MapMakerObjectProperty()
                {
                    PropertyName = "foregroundAreas",
                    DisplayName = "Foreground Areas:",
                    DataType = typeof(Rectangle[]),
                    Value = new Rectangle[]
                    {
                        new Rectangle(16, 116, 12, 8),
                        new Rectangle(16, 128, 12, 6),
                        new Rectangle(16, 134, 8, 4),
                        new Rectangle(23, 108, 2, 2),
                        new Rectangle(46, 74, 94, 76),
                        new Rectangle(46, 148, 60, 12),
                        new Rectangle(13, 91, 17, 13),
                        new Rectangle(19, 80, 32, 16),
                        //dome cap
                        new Rectangle(64, 0, 36, 4),
                        new Rectangle(56, 4, 52, 4),
                        new Rectangle(50, 8, 64, 4),
                        new Rectangle(40, 12, 84, 4),
                        new Rectangle(40, 16, 90, 8),
                        new Rectangle(34, 24, 96, 10),
                        new Rectangle(32, 34, 100, 4),
                        new Rectangle(26, 38, 112, 4),
                        new Rectangle(24, 42, 118, 12),
                        new Rectangle(20, 54, 122, 4),
                        new Rectangle(18, 58, 126, 2)
                    },
                    Hidden = true
                });

                obj = new MapMakerObject(typeof(ForeGroundMultiHitboxWorldMapLevel),
                    file, false, properties.ToArray());
            }
            else if (imgName.Contains("keen6_world_map_emerald_city_c1"))
            {
                properties.Add(new MapMakerObjectProperty()
                {
                    PropertyName = "hitboxes",
                    DisplayName = "Hitboxes:",
                    DataType = typeof(Rectangle[]),
                    Value = new Rectangle[]
                    {
                       new Rectangle(0, 114, 96, 2),
                    },
                    Hidden = true
                });

                var entryPointProp = properties.FirstOrDefault(p => p.PropertyName == "entryPoints");
                if (entryPointProp != null)
                    entryPointProp.Value = new Rectangle[]
                    {
                       new Rectangle(6, 21, 81, 81),
                    };

                var episodeProp = properties.FirstOrDefault(p => p.PropertyName == "episode");
                if (episodeProp != null) episodeProp.Value = GeneralGameConstants.Episodes.EPISODE_6;

                properties.Add(new MapMakerObjectProperty()
                {
                    PropertyName = "foregroundAreas",
                    DisplayName = "Foreground Areas:",
                    DataType = typeof(Rectangle[]),
                    Value = new Rectangle[]
                    {
                        new Rectangle(0, 0, 96, 116),
                    },
                    Hidden = true
                });

                obj = new MapMakerObject(typeof(ForeGroundMultiHitboxWorldMapLevel),
                    file, false, properties.ToArray());
            }
            else if (imgName.Contains("keen6_world_map_management_district_c1"))
            {
                properties.Add(new MapMakerObjectProperty()
                {
                    PropertyName = "hitboxes",
                    DisplayName = "Hitboxes:",
                    DataType = typeof(Rectangle[]),
                    Value = Array.Empty<Rectangle>(),
                    Hidden = true
                });

                var entryPointProp = properties.FirstOrDefault(p => p.PropertyName == "entryPoints");
                if (entryPointProp != null)
                    entryPointProp.Value = new Rectangle[]
                    {
                       new Rectangle(0, 0, img.Width, img.Height),
                    };

                var episodeProp = properties.FirstOrDefault(p => p.PropertyName == "episode");
                if (episodeProp != null) episodeProp.Value = GeneralGameConstants.Episodes.EPISODE_6;

                properties.Add(new MapMakerObjectProperty()
                {
                    PropertyName = "foregroundAreas",
                    DisplayName = "Foreground Areas:",
                    DataType = typeof(Rectangle[]),
                    Value = new Rectangle[]
                    {
                        new Rectangle(0, 0, img.Width, img.Height),
                    },
                    Hidden = true
                });

                obj = new MapMakerObject(typeof(ForeGroundMultiHitboxWorldMapLevel),
                    file, false, properties.ToArray());
            }
            else if (imgName.Contains("keen6_world_map_final_level_c1"))
            {
                properties.Add(new MapMakerObjectProperty()
                {
                    PropertyName = "hitboxes",
                    DisplayName = "Hitboxes:",
                    DataType = typeof(Rectangle[]),
                    Value = new Rectangle[]
                    {
                        //ceiling, 32 pixels above the top of the entry way
                        new Rectangle(16, 42, 98, 10),
                        //left side
                        new Rectangle(14, 52, 44, 28),
                        new Rectangle(2, 80, 32, 70),
                        new Rectangle(14, 150, 44, 10),
                        //right side
                        new Rectangle(112, 52, 6, 28),
                        new Rectangle(122, 80, 4, 68)
                    },
                    Hidden = true
                });

                var entryPointProp = properties.FirstOrDefault(p => p.PropertyName == "entryPoints");
                if (entryPointProp != null)
                    entryPointProp.Value = new Rectangle[]
                    {
                        //inside of the dome, above the entry way
                        new Rectangle(58, 52, 54, 28),
                        //entry way
                        new Rectangle(32, 80, 90, 68),
                        new Rectangle(32, 148, 66, 10)
                    };

                var episodeProp = properties.FirstOrDefault(p => p.PropertyName == "episode");
                if (episodeProp != null) episodeProp.Value = GeneralGameConstants.Episodes.EPISODE_6;

                properties.Add(new MapMakerObjectProperty()
                {
                    PropertyName = "foregroundAreas",
                    DisplayName = "Foreground Areas:",
                    DataType = typeof(Rectangle[]),
                    Value = new Rectangle[]
                    {
                        //everything above the entry way, including the dome cap
                        new Rectangle(0, 0, 128, 84),
                        //left side of the entry way
                        new Rectangle(0, 84, 82, 2),
                        new Rectangle(0, 86, 80, 4),
                        new Rectangle(0, 90, 78, 2),
                        new Rectangle(0, 92, 76, 4),
                        new Rectangle(0, 96, 74, 4),
                        new Rectangle(0, 100, 72, 6),
                        new Rectangle(0, 106, 70, 4),
                        new Rectangle(0, 110, 68, 6),
                        new Rectangle(0, 116, 66, 6),
                        new Rectangle(0, 122, 64, 6),
                        new Rectangle(0, 128, 62, 8),
                        new Rectangle(0, 136, 60, 10),
                        new Rectangle(0, 146, 58, 14),
                        //right side of the entry way
                        new Rectangle(114, 84, 14, 2),
                        new Rectangle(116, 86, 12, 8),
                        new Rectangle(118, 94, 10, 8),
                        new Rectangle(120, 102, 8, 12),
                        new Rectangle(122, 114, 6, 20),
                        new Rectangle(118, 134, 10, 10),
                        new Rectangle(116, 144, 10, 2),
                        new Rectangle(114, 146, 8, 2),
                        //upper teeth
                        new Rectangle(86, 84, 10, 10),
                        new Rectangle(86, 94, 8, 4),
                        new Rectangle(86, 98, 6, 2),
                        new Rectangle(104, 84, 6, 10),
                        new Rectangle(102, 94, 6, 2),
                        //lower tooth
                        new Rectangle(80, 144, 2, 4),
                        new Rectangle(78, 148, 4, 4),
                        new Rectangle(76, 152, 6, 2),
                        new Rectangle(74, 154, 8, 2),
                        new Rectangle(72, 156, 10, 2)
                    },
                    Hidden = true
                });

                obj = new MapMakerObject(typeof(ForeGroundMultiHitboxWorldMapLevel),
                    file, false, properties.ToArray());
            }
            else if (imgName.Contains("keen6_world_map_space_station_c1"))
            {
                properties.Add(new MapMakerObjectProperty()
                {
                    PropertyName = "hitboxes",
                    DisplayName = "Hitboxes:",
                    DataType = typeof(Rectangle[]),
                    Value = new Rectangle[]
                    {
                        new Rectangle(74, 69, 112, 79),
                        new Rectangle(44, 77, 31, 19),
                        new Rectangle(62, 120, 36, 20)
                    },
                    Hidden = true
                });

                var entryPointProp = properties.FirstOrDefault(p => p.PropertyName == "entryPoints");
                if (entryPointProp != null)
                    entryPointProp.Value = new Rectangle[]
                    {
                       new Rectangle(23, 96, 79, 34),
                       new Rectangle(49, 81, 33, 16)
                    };

                var episodeProp = properties.FirstOrDefault(p => p.PropertyName == "episode");
                if (episodeProp != null) episodeProp.Value = GeneralGameConstants.Episodes.EPISODE_6;

                properties.Add(new MapMakerObjectProperty()
                {
                    PropertyName = "foregroundAreas",
                    DisplayName = "Foreground Areas:",
                    DataType = typeof(Rectangle[]),
                    Value = new Rectangle[]
                      {
                          //antenna and the tops of the bars where they converge
                          new Rectangle(114, 0, 16, 24),
                          new Rectangle(114, 0, 10, 40),
                          new Rectangle(114, 0, 18, 4),
                          new Rectangle(114, 0, 12, 38),
                          new Rectangle(114, 0, 8, 42),
                          new Rectangle(114, 0, 4, 48),
                          new Rectangle(114, 4, 20, 10),
                          new Rectangle(114, 6, 22, 6),
                          new Rectangle(112, 8, 8, 38),
                          new Rectangle(108, 10, 24, 6),
                          new Rectangle(110, 10, 2, 7),
                          new Rectangle(112, 18, 20, 6),
                          //red bars
                          new Rectangle(132, 20, 24, 18),
                          new Rectangle(138, 20, 4, 20),
                          new Rectangle(92, 22, 4, 2),
                          new Rectangle(96, 22, 16, 44),
                          new Rectangle(142, 22, 26, 20),
                          new Rectangle(150, 22, 14, 44),
                          new Rectangle(150, 22, 16, 40),
                          new Rectangle(150, 22, 12, 48),
                          new Rectangle(78, 24, 94, 12),
                          new Rectangle(168, 24, 2, 36),
                          new Rectangle(66, 26, 108, 10),
                          new Rectangle(172, 26, 2, 38),
                          new Rectangle(56, 28, 24, 12),
                          new Rectangle(56, 28, 6, 22),
                          new Rectangle(56, 28, 10, 16),
                          new Rectangle(52, 30, 20, 12),
                          new Rectangle(48, 32, 42, 6),
                          new Rectangle(50, 32, 4, 54),
                          new Rectangle(44, 34, 14, 46),
                          new Rectangle(46, 34, 2, 48),
                          new Rectangle(174, 34, 2, 34),
                          new Rectangle(42, 36, 22, 10),
                          new Rectangle(42, 36, 2, 40),
                          new Rectangle(150, 36, 30, 22),
                          new Rectangle(38, 38, 6, 30),
                          new Rectangle(40, 38, 2, 34),
                          new Rectangle(92, 38, 14, 98),
                          new Rectangle(170, 38, 14, 24),
                          new Rectangle(34, 40, 26, 18),
                          new Rectangle(36, 40, 2, 24),
                          new Rectangle(90, 40, 2, 84),
                          new Rectangle(176, 40, 12, 70),
                          new Rectangle(176, 40, 10, 72),
                          new Rectangle(86, 42, 30, 10),
                          new Rectangle(86, 42, 4, 78),
                          new Rectangle(146, 42, 44, 2),
                          new Rectangle(84, 44, 22, 74),
                          new Rectangle(176, 44, 16, 58),
                          new Rectangle(82, 46, 32, 10),
                          new Rectangle(176, 46, 18, 50),
                          new Rectangle(80, 48, 4, 54),
                          new Rectangle(176, 48, 20, 38),
                          new Rectangle(78, 50, 6, 48),
                          new Rectangle(76, 54, 32, 28),
                          new Rectangle(148, 58, 12, 16),
                          new Rectangle(48, 72, 12, 12),
                          new Rectangle(172, 90, 18, 16),
                          new Rectangle(168, 102, 16, 18),
                          new Rectangle(166, 106, 12, 16),
                          new Rectangle(160, 116, 14, 12),
                          new Rectangle(92, 122, 16, 14),
                          new Rectangle(154, 122, 6, 14),
                          new Rectangle(146, 124, 20, 10),
                          new Rectangle(148, 124, 6, 12)
                      },
                    Hidden = true
                });

                obj = new MapMakerObject(typeof(ForeGroundMultiHitboxWorldMapLevel),
                    file, false, properties.ToArray());
            }
            else if (imgName.Contains("keen6_dome_of_darkness1_c2"))
            {
                properties.Add(new MapMakerObjectProperty()
                {
                    PropertyName = "hitboxes",
                    DisplayName = "Hitboxes:",
                    DataType = typeof(Rectangle[]),
                    Value = new Rectangle[]
                    {
                            new Rectangle(64, 167, 53, 9),
                            new Rectangle(116, 157, 28, 17),
                            new Rectangle(32, 78, 128, 15),
                            new Rectangle(20, 98, 5, 65),
                            new Rectangle(27, 87, 33, 6),
                            new Rectangle(143, 59, 5, 111)
                    },
                    Hidden = true
                });

                var entryPointProp = properties.FirstOrDefault(p => p.PropertyName == "entryPoints");
                if (entryPointProp != null)
                    entryPointProp.Value = new Rectangle[]
                    {
                        new Rectangle(25, 93, 123, 73)
                    };

                var episodeProp = properties.FirstOrDefault(p => p.PropertyName == "episode");
                if (episodeProp != null) episodeProp.Value = GeneralGameConstants.Episodes.EPISODE_6;

                properties.Add(new MapMakerObjectProperty()
                {
                    PropertyName = "foregroundAreas",
                    DisplayName = "Foreground Areas:",
                    DataType = typeof(Rectangle[]),
                    Value = new Rectangle[]
                    {
                        new Rectangle(0, 0, 192, 112),
                        new Rectangle(0, 93, 26, 85),
                        new Rectangle(64, 120, 128, 58),
                        new Rectangle(56, 115, 6, 7),
                        new Rectangle(57, 122, 6, 12),
                        new Rectangle(55, 109, 106, 13),
                        new Rectangle(25, 100, 17, 16),
                        new Rectangle(24, 113, 8, 17),
                        new Rectangle(25, 117, 5, 23),
                        new Rectangle(28, 114, 10, 14)
                    },
                    Hidden = true
                });
                properties.AddRange(animatedWorldMapProperties);

                obj = new MapMakerObject(typeof(AnimatedForegroundMultiHitboxWorldMapLevel),
                    file, false, properties.ToArray());
            }
            else if (imgName.Contains("keen6_world_map_factory_c1"))
            {
                properties.Add(new MapMakerObjectProperty()
                {
                    PropertyName = "hitboxes",
                    DisplayName = "Hitboxes:",
                    DataType = typeof(Rectangle[]),
                    Value = new Rectangle[]
                   {
                        new Rectangle(0, 26, 66, 96),
                        new Rectangle(95, 27, 65, 95),
                        new Rectangle(55, 94, 8, 92),
                        new Rectangle(97, 94, 8, 92),
                        new Rectangle(0, 154, 64, 32),
                        new Rectangle(96, 154, 64, 32)
                   },
                    Hidden = true
                });

                var entryPointProp = properties.FirstOrDefault(p => p.PropertyName == "entryPoints");
                if (entryPointProp != null)
                    entryPointProp.Value = new Rectangle[]
                    {
                       new Rectangle(64, 146, 32, 40)
                    };

                var episodeProp = properties.FirstOrDefault(p => p.PropertyName == "episode");
                if (episodeProp != null) episodeProp.Value = GeneralGameConstants.Episodes.EPISODE_6;

                properties.Add(new MapMakerObjectProperty()
                {
                    PropertyName = "foregroundAreas",
                    DisplayName = "Foreground Areas:",
                    DataType = typeof(Rectangle[]),
                    Value = new Rectangle[]
                      {
                         new Rectangle(0, 0, 160, 92)
                      },
                    Hidden = true
                });

                properties.Add(new MapMakerObjectProperty()
                {
                    PropertyName = "removableHitboxes",
                    Hidden = true,
                    DataType = typeof(Rectangle[]),
                    Value = new Rectangle[]
                    {
                        new Rectangle(64, 122, 32, 24)
                    }
                });

                obj = new MapMakerObject(typeof(HitBoxRemovingWorldMapLevel),
                    file, false, properties.ToArray());
            }
            else if (imgName.Contains("keen6_world_map_bloog_skyscraper_c1"))
            {
                properties.Add(new MapMakerObjectProperty()
                {
                    PropertyName = "hitboxes",
                    DisplayName = "Hitboxes:",
                    DataType = typeof(Rectangle[]),
                    Value = new Rectangle[]
                    {
                        new Rectangle(0, 84, 160, 94),
                        new Rectangle(0, 189, 64, 59),
                        new Rectangle(96, 156, 64, 92)
                    },
                    Hidden = true
                });

                var entryPointProp = properties.FirstOrDefault(p => p.PropertyName == "entryPoints");
                if (entryPointProp != null)
                    entryPointProp.Value = new Rectangle[]
                    {
                       new Rectangle(64, 95, 31, 120),
                    };

                var episodeProp = properties.FirstOrDefault(p => p.PropertyName == "episode");
                if (episodeProp != null) episodeProp.Value = GeneralGameConstants.Episodes.EPISODE_6;

                properties.Add(new MapMakerObjectProperty()
                {
                    PropertyName = "foregroundAreas",
                    DisplayName = "Foreground Areas:",
                    DataType = typeof(Rectangle[]),
                    Value = new Rectangle[]
                    {
                        new Rectangle(0, 0, 160, 216),
                    },
                    Hidden = true
                });

                obj = new MapMakerObject(typeof(ForeGroundMultiHitboxWorldMapLevel),
                    file, false, properties.ToArray());
            }

            return obj;
        }

        public static MapMakerObject GetWorldMapStructure(string file)
        {
            Image img = ImageToObjectCreationFactory.GetImageFromFile(file);
            Rectangle area = new Rectangle(0, 0, img.Width, img.Height);
            string imgName = FileIOUtility.ExtractFileNameFromPath(file);
            img.Tag = file;
            MapMakerObject obj = null;

            List<MapMakerObjectProperty> properties = new List<MapMakerObjectProperty>()
                    {
                          new MapMakerObjectProperty()
                         {
                             DisplayName = "Display Area:",
                             PropertyName  = GeneralGameConstants.AREA_PROPERTY_NAME,
                             DataType = typeof(Rectangle),
                             Value = area
                         },
                         new MapMakerObjectProperty()
                         {
                             PropertyName = GeneralGameConstants.SPACE_HASH_GRID_PROPERTY_NAME,
                             DataType = typeof(SpaceHashGrid),
                             Value = null,
                             IsIgnoredInMapData = true,
                             Hidden = true
                         },
                         new MapMakerObjectProperty()
                         {
                             DisplayName = "ZIndex:",
                             DataType = typeof(int),
                             Value = 10,
                             PropertyName = "zIndex"
                         },
                         new MapMakerObjectProperty()
                         {
                             PropertyName = "collisionType",
                             DataType = typeof(CollisionType),
                             Value = CollisionType.BLOCK,
                             Hidden = true,
                         },
                         new MapMakerObjectProperty()
                         {
                             PropertyName = "imageFile",
                             DataType = typeof(string),
                             Value = file,
                             Hidden = true,
                             IsIgnoredInMapData = true
                         }
                    };

            MapMakerObjectProperty hitBoxListProp = new MapMakerObjectProperty()
            {
                PropertyName = "hitboxes",
                DataType = typeof(Rectangle[]),
                Value = null,
                Hidden = true
            };

            properties.Add(hitBoxListProp);

            if (file.Contains("keen5_world_map_corner_top_left"))
            {
                hitBoxListProp.Value = new Rectangle[]
                {
                    new Rectangle(0, 0, 8, 64),
                    new Rectangle(8, 0, 8, 40),
                    new Rectangle(16, 0, 8, 32),
                    new Rectangle(24, 0, 8, 16)
                };

                obj = new MapMakerObject(typeof(CustomStructure), file, false,
                    properties.ToArray());
            }
            else if (file.Contains("keen5_world_map_corner_top_right"))
            {
                hitBoxListProp.Value = new Rectangle[]
                {
                    new Rectangle(0, 0, 8, 16),
                    new Rectangle(8, 0, 8, 32),
                    new Rectangle(16, 0, 8, 40),
                    new Rectangle(24, 0, 8, 64),
                };

                obj = new MapMakerObject(typeof(CustomStructure), file, false,
                    properties.ToArray());
            }
            else if (file.Contains("keen5_world_map_corner_bottom_right"))
            {
                hitBoxListProp.Value = new Rectangle[]
               {
                    new Rectangle(13, 0, 32, 44),
               };

                obj = new MapMakerObject(typeof(CustomStructure), file, false,
                    properties.ToArray());
            }
            else if (file.Contains("keen5_world_map_corner_bottom_left"))
            {
                hitBoxListProp.Value = new Rectangle[]
               {
                    new Rectangle(0, 0, 30, 44),
               };

                obj = new MapMakerObject(typeof(CustomStructure), file, false,
                    properties.ToArray());
            }
            else if (file.Contains("keen5_world_map_circle_quadrant_top_right"))
            {
                hitBoxListProp.Value = new Rectangle[]
                {
                     new Rectangle(0, 0, 32, 37),
                     new Rectangle(34, 12, 21, 30),
                     new Rectangle(55, 21, 23, 31),
                     new Rectangle(78, 29, 19, 34),
                     new Rectangle(97, 38, 10, 46),
                     new Rectangle(108, 43, 11, 47),
                     new Rectangle(119, 51, 11, 46),
                     new Rectangle(130, 60, 11, 55),
                     new Rectangle(140, 68, 10, 61),
                     new Rectangle(150, 79, 17, 113),
                     new Rectangle(170, 105, 12, 88),
                     new Rectangle(182, 154, 15, 38)
                };

                obj = new MapMakerObject(typeof(CustomStructure), file, false,
                    properties.ToArray());
            }
            else if (file.Contains("keen5_world_map_circle_quadrant_top_left"))
            {
                hitBoxListProp.Value = new Rectangle[]
                {
                     new Rectangle(163, 0, 32, 38),
                     new Rectangle(142, 11, 21, 36),
                     new Rectangle(121, 17, 21, 35),
                     new Rectangle(100, 32, 22, 33),
                     new Rectangle(80, 47, 20, 34),
                     new Rectangle(59, 62, 22, 38),
                     new Rectangle(42, 80, 17, 49),
                     new Rectangle(22, 94, 22, 60),
                     new Rectangle(4, 151, 25, 29),
                     new Rectangle(11, 124, 10, 34),
                     new Rectangle(2, 153, 12, 33),
                };

                obj = new MapMakerObject(typeof(CustomStructure), file, false,
                    properties.ToArray());
            }
            else if (file.Contains("keen5_world_map_circle_quadrant_bottom_left"))
            {
                hitBoxListProp.Value = new Rectangle[]
                {
                     new Rectangle(0, 0, 44, 30),
                     new Rectangle(3, 30, 46, 23),
                     new Rectangle(9, 53, 50, 16),
                     new Rectangle(17, 72, 53, 16),
                     new Rectangle(27, 87, 61, 12),
                     new Rectangle(36, 99, 66, 15),
                     new Rectangle(78, 144, 69, 13),
                     new Rectangle(66, 128, 99, 12),
                     new Rectangle(76, 141, 119, 12),
                     new Rectangle(98, 153, 98, 13),
                     new Rectangle(126, 167, 69, 10),
                     new Rectangle(164, 177, 32, 11),
                     new Rectangle(44, 102, 67, 15),
                     new Rectangle(62, 118, 77, 11)
                };

                obj = new MapMakerObject(typeof(CustomStructure), file, false,
                    properties.ToArray());
            }
            else if (file.Contains("keen5_world_map_circle_quadrant_bottom_right"))
            {
                hitBoxListProp.Value = new Rectangle[]
                {
                     new Rectangle(0, 137, 32, 51),
                     new Rectangle(31, 130, 19, 49),
                     new Rectangle(49, 123, 23, 45),
                     new Rectangle(71, 114, 21, 48),
                     new Rectangle(90, 105, 25, 41),
                     new Rectangle(105, 91, 26, 43),
                     new Rectangle(121, 72, 28, 44),
                     new Rectangle(135, 53, 30, 44),
                     new Rectangle(145, 25, 40, 48),
                     new Rectangle(151, 0, 46, 32)
                };

                obj = new MapMakerObject(typeof(CustomStructure), file, false,
                    properties.ToArray());
            }
            else if (file.Contains("keen6_world_map_planet_rock_edge_top_left_narrow"))
            {
                hitBoxListProp.Value = new Rectangle[]
                {
                    new Rectangle(30, 0, 2, 4),
                    new Rectangle(24, 4, 8, 4),
                    new Rectangle(20, 8, 12, 4),
                    new Rectangle(18, 12, 14, 4),
                    new Rectangle(12, 16, 20, 4),
                    new Rectangle(8, 20, 24, 4),
                    new Rectangle(4, 24, 28, 4),
                    new Rectangle(0, 28, 32, 4)
                };

                obj = new MapMakerObject(typeof(CustomStructure), file, false,
                    properties.ToArray());
            }
            else if (file.Contains("keen6_world_map_planet_ground_corner_bottom_left"))
            {
                hitBoxListProp.Value = new Rectangle[]
                {
                    new Rectangle(0, 0, 6, 4),
                    new Rectangle(0, 4, 12, 4),
                    new Rectangle(0, 8, 16, 4),
                    new Rectangle(0, 12, 20, 4),
                    new Rectangle(0, 16, 22, 4),
                    new Rectangle(0, 20, 26, 4),
                    new Rectangle(0, 24, 30, 4),
                    new Rectangle(0, 28, 32, 4)
                };

                obj = new MapMakerObject(typeof(CustomStructure), file, false,
                    properties.ToArray());
            }
            else if (file.Contains("keen6_world_map_planet_ground_corner_bottom_right"))
            {
                hitBoxListProp.Value = new Rectangle[]
                {
                    new Rectangle(24, 0, 8, 4),
                    new Rectangle(20, 4, 12, 4),
                    new Rectangle(16, 8, 16, 4),
                    new Rectangle(12, 12, 20, 4),
                    new Rectangle(8, 16, 24, 8),
                    new Rectangle(0, 24, 32, 8)
                };

                obj = new MapMakerObject(typeof(CustomStructure), file, false,
                    properties.ToArray());
            }
            else if (file.Contains("keen6_world_map_planet_ground_corner_top_left"))
            {
                hitBoxListProp.Value = new Rectangle[]
                {
                    new Rectangle(0, 0, 32, 4),
                    new Rectangle(0, 4, 28, 4),
                    new Rectangle(0, 8, 24, 4),
                    new Rectangle(0, 12, 22, 4),
                    new Rectangle(0, 16, 18, 4),
                    new Rectangle(0, 20, 12, 4),
                    new Rectangle(0, 24, 10, 4),
                    new Rectangle(0, 28, 4, 4)
                };

                obj = new MapMakerObject(typeof(CustomStructure), file, false,
                    properties.ToArray());
            }
            else if (file.Contains("keen6_world_map_planet_ground_corner_top_right"))
            {
                hitBoxListProp.Value = new Rectangle[]
                {
                    new Rectangle(0, 0, 32, 4),
                    new Rectangle(4, 4, 28, 4),
                    new Rectangle(6, 8, 26, 4),
                    new Rectangle(12, 12, 20, 4),
                    new Rectangle(14, 16, 18, 4),
                    new Rectangle(20, 20, 12, 4),
                    new Rectangle(22, 24, 10, 4),
                    new Rectangle(28, 28, 4, 4)
                };

                obj = new MapMakerObject(typeof(CustomStructure), file, false,
                    properties.ToArray());
            }
            else if (file.Contains("keen6_world_map_planet_ground_wide_corner_bottom_left"))
            {
                hitBoxListProp.Value = new Rectangle[]
                {
                    new Rectangle(0, 0, 8, 4),
                    new Rectangle(0, 4, 18, 4),
                    new Rectangle(0, 8, 30, 4),
                    new Rectangle(0, 12, 34, 4),
                    new Rectangle(0, 16, 40, 4),
                    new Rectangle(0, 20, 50, 4),
                    new Rectangle(0, 24, 58, 4),
                    new Rectangle(0, 28, 64, 4)
                };

                obj = new MapMakerObject(typeof(CustomStructure), file, false,
                    properties.ToArray());
            }
            else if (file.Contains("keen6_world_map_planet_ground_wide_corner_bottom_right"))
            {
                hitBoxListProp.Value = new Rectangle[]
                {
                    new Rectangle(56, 0, 8, 4),
                    new Rectangle(44, 4, 20, 4),
                    new Rectangle(40, 8, 24, 4),
                    new Rectangle(32, 12, 32, 4),
                    new Rectangle(24, 16, 40, 4),
                    new Rectangle(14, 20, 50, 4),
                    new Rectangle(8, 24, 56, 4),
                    new Rectangle(0, 28, 64, 4)
                };

                obj = new MapMakerObject(typeof(CustomStructure), file, false,
                    properties.ToArray());
            }
            else if (file.Contains("keen6_world_map_planet_ground_wide_corner_top_left"))
            {
                hitBoxListProp.Value = new Rectangle[]
                {
                    new Rectangle(0, 0, 64, 4),
                    new Rectangle(0, 4, 62, 4),
                    new Rectangle(0, 8, 50, 4),
                    new Rectangle(0, 12, 44, 4),
                    new Rectangle(0, 16, 38, 4),
                    new Rectangle(0, 20, 28, 4),
                    new Rectangle(0, 24, 20, 4),
                    new Rectangle(0, 28, 12, 4)
                };

                obj = new MapMakerObject(typeof(CustomStructure), file, false,
                    properties.ToArray());
            }
            else if (file.Contains("keen6_world_map_planet_ground_wide_corner_top_right"))
            {
                hitBoxListProp.Value = new Rectangle[]
                {
                    new Rectangle(0, 0, 64, 4),
                    new Rectangle(8, 4, 56, 4),
                    new Rectangle(14, 8, 50, 4),
                    new Rectangle(24, 12, 40, 4),
                    new Rectangle(30, 16, 34, 4),
                    new Rectangle(38, 20, 26, 4),
                    new Rectangle(48, 24, 16, 4),
                    new Rectangle(54, 28, 10, 4)
                };

                obj = new MapMakerObject(typeof(CustomStructure), file, false,
                    properties.ToArray());
            }
            else if (file.Contains("keen6_world_map_planet_rock_edge_top_left"))
            {
                hitBoxListProp.Value = new Rectangle[]
                {
                    new Rectangle(56, 0, 8, 4),
                    new Rectangle(48, 4, 16, 4),
                    new Rectangle(40, 8, 24, 4),
                    new Rectangle(32, 12, 32, 4),
                    new Rectangle(24, 16, 40, 4),
                    new Rectangle(16, 20, 48, 4),
                    new Rectangle(8, 24, 56, 4),
                    new Rectangle(4, 28, 60, 4)
                };

                obj = new MapMakerObject(typeof(CustomStructure), file, false,
                    properties.ToArray());
            }
            else if (file.Contains("keen6_world_map_tree"))
            {

                Rectangle baseOfTree = new Rectangle(0, img.Height - 10, img.Width, 10);
                hitBoxListProp.Value = new Rectangle[]
                {
                    baseOfTree
                };

                Rectangle foreground = new Rectangle(0, 0, img.Width, img.Height);

                var foregroundList = new Rectangle[]
                {
                    foreground
                };
                MapMakerObjectProperty foregroundProp = new MapMakerObjectProperty()
                {
                    PropertyName = "foregroundAreas",
                    Hidden = true,
                    DataType = typeof(Rectangle[]),
                    Value = foregroundList
                };

                properties.Add(foregroundProp);

                obj = new MapMakerObject(typeof(UpdatableCustomStructure), file, false,
                      properties.ToArray());
            }

            return obj;
        }

        public static MapMakerObject GetWorldMapInteractiveTile(string file)
        {
            Image img = ImageToObjectCreationFactory.GetImageFromFile(file);
            Rectangle area = new Rectangle(0, 0, img.Width, img.Height);
            string imgName = FileIOUtility.ExtractFileNameFromPath(file);
            img.Tag = file;
            MapMakerObject obj = null;

            List<MapMakerObjectProperty> properties = new List<MapMakerObjectProperty>()
                    {
                          new MapMakerObjectProperty()
                         {
                             DisplayName = "Display Area:",
                             PropertyName  = GeneralGameConstants.AREA_PROPERTY_NAME,
                             DataType = typeof(Rectangle),
                             Value = area
                         },
                         new MapMakerObjectProperty()
                         {
                             PropertyName = GeneralGameConstants.SPACE_HASH_GRID_PROPERTY_NAME,
                             DataType = typeof(SpaceHashGrid),
                             Value = null,
                             IsIgnoredInMapData = true,
                             Hidden = true
                         },
                         new MapMakerObjectProperty()
                         {
                             DisplayName = "ZIndex:",
                             DataType = typeof(int),
                             Value = 10,
                             PropertyName = "zIndex"
                         },
                         new MapMakerObjectProperty()
                         {
                             PropertyName = GeneralGameConstants.ACTIVATION_ID_PROPERTY_NAME,
                             DataType = typeof(Guid),
                             Value = Guid.NewGuid(),
                             Readonly = true
                         },
                         new MapMakerObjectProperty()
                         {
                             PropertyName = "isActive",
                             DataType = typeof(bool),
                             Value = true,
                             DisplayName = "Active:"
                         }
                    };

            List<MapMakerObjectProperty> transporterExtraProps =
                new List<MapMakerObjectProperty>()
                {
                    new MapMakerObjectProperty()
                    {
                        PropertyName = "destinationX",
                        DisplayName = "Destination X:",
                        DataType = typeof(int),
                        Value = 0,
                    },
                    new MapMakerObjectProperty()
                    {
                        PropertyName = "destinationY",
                        DisplayName = "Destination Y:",
                        DataType = typeof(int),
                        Value = 0,
                    }
                };

            if (imgName.Contains("random_item_generator_closed_world_map"))
            {
                properties.AddRange(transporterExtraProps);

                obj = new MapMakerObject(typeof(Keen5DoorTransporter),
                    file, false, properties.ToArray());
            }
            else if (imgName.Contains("world_map_teleporter"))
            {
                properties.AddRange(transporterExtraProps);
                properties.RemoveAll(p =>
                  p.PropertyName == GeneralGameConstants.ACTIVATION_ID_PROPERTY_NAME
                  || p.PropertyName == "isActive");
                obj = new MapMakerObject(typeof(Keen5SpaceshipTeleporter),
                    file, false, properties.ToArray());
            }

            return obj;
        }
    }
}
