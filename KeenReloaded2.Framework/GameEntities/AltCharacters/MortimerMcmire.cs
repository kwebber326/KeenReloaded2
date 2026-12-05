using KeenReloaded.Framework;
using KeenReloaded2.Framework.Enums;
using KeenReloaded2.Framework.GameEntities.Players;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KeenReloaded2.Framework.GameEntities.AltCharacters
{
    public class MortimerMcMire : CommanderKeen
    {
        public MortimerMcMire(SpaceHashGrid grid, Rectangle hitbox, Direction direction) : base(hitbox, grid, direction)
        {
            Initialize();
        }

        public MortimerMcMire(SpaceHashGrid grid, Rectangle hitbox, Direction direction, int lives, long points) : base(hitbox, grid, direction, lives, points)
        {
            Initialize();
        }

        private void Initialize()
        {
            _keenPogoRightSprites = SpriteSheet.SpriteSheet.MortimerMcmirePogoRightSprites;

            _keenPogoRight1 = _keenPogoRightSprites[0];
            _keenPogoRight2 = _keenPogoRightSprites[1];

            _keenPogoLeftSprites = SpriteSheet.SpriteSheet.MortimerMcmirePogoLeftSprites;

            _keenPogoLeft1 = _keenPogoLeftSprites[0];
            _keenPogoLeft2 = _keenPogoLeftSprites[1];

            _keenRunRightSprites = SpriteSheet.SpriteSheet.MortimerMcmireRunRightSprites;

            _keenRunLeftSprites = SpriteSheet.SpriteSheet.MortimerMcmireRunLeftSprites;

            _keenClimbRightSprites = SpriteSheet.SpriteSheet.MortimerMcmireClimbRightSprites;

            _keenClimbLeftSprites = SpriteSheet.SpriteSheet.MortimerMcmireClimbLeftSprites;

            _keenClimbUpPoleRightSprites = SpriteSheet.SpriteSheet.MortimerMcmireClimbUpPoleRightSprites;

            _keenClimbUpPoleLeftSprites = SpriteSheet.SpriteSheet.MortimerMcmireClimbUpPoleLeftSprites;

            _keenClimbDownPoleSprites = SpriteSheet.SpriteSheet.MortimerMcmireClimbDownPoleSprites;

            _keenLookDownSprites = SpriteSheet.SpriteSheet.MortimerMcmireLookDownSprites;

            _keenDoorEnterSprites = SpriteSheet.SpriteSheet.MortimerMcmireDoorEnterSprites;

            _keenShootUpAerial = SpriteSheet.SpriteSheet.MortimerMcmireShootUpAerial;
            _keenShootDownAerial = SpriteSheet.SpriteSheet.MortimerMcmireShootDownAerial;
            _keenShootRightAerial = SpriteSheet.SpriteSheet.MortimerMcmireShootRightAerial;
            _keenShootLeftAerial = SpriteSheet.SpriteSheet.MortimerMcmireShootLeftAerial;

            _keenShootUp = SpriteSheet.SpriteSheet.MortimerMcmireShootUp;
            _keenShootLeft = SpriteSheet.SpriteSheet.MortimerMcmireShootLeft;
            _keenShootRight = SpriteSheet.SpriteSheet.MortimerMcmireShootRight;

            _keenShootDownRightPole = SpriteSheet.SpriteSheet.MortimerMcmireShootDownRightPole;
            _keenShootUpRightPole = SpriteSheet.SpriteSheet.MortimerMcmireShootUpRightPole;
            _keenShootDownLeftPole = SpriteSheet.SpriteSheet.MortimerMcmireShootDownLeftPole;
            _keenShootUpLeftPole = SpriteSheet.SpriteSheet.MortimerMcmireShootUpLeftPole;
            _keenShootPoleLeft = SpriteSheet.SpriteSheet.MortimerMcmireShootPoleLeft;
            _keenShootPoleRight = SpriteSheet.SpriteSheet.MortimerMcmireShootPoleRight;

            _keenLookUp = SpriteSheet.SpriteSheet.MortimerMcmireLookUp;
            _keenEnterDoor1 = SpriteSheet.SpriteSheet.MortimerMcmireEnterDoor1;
            _keenStunned = SpriteSheet.SpriteSheet.MortimerMcmireStunned;
            _keenStandright = SpriteSheet.SpriteSheet.MortimerMcmireStandRight;
            _keenStandLeft = SpriteSheet.SpriteSheet.MortimerMcmireStandLeft;
            _keenFallRight = SpriteSheet.SpriteSheet.MortimerMcmireFallRight;
            _keenFallLeft = SpriteSheet.SpriteSheet.MortimerMcmireFallLeft;
            _keenJumpLeft1 = SpriteSheet.SpriteSheet.MortimerMcmireJumpLeft1;
            _keenJumpRight1 = SpriteSheet.SpriteSheet.MortimerMcmireJumpRight1;
            _keenHangLeft = SpriteSheet.SpriteSheet.MortimerMcmireHangLeft;
            _keenHangRight = SpriteSheet.SpriteSheet.MortimerMcmireHangRight;

            _keenDead1 = SpriteSheet.SpriteSheet.MortimerMcmireDead1;
            _keenDead2 = SpriteSheet.SpriteSheet.MortimerMcmireDead2;

            this.UpdateSprite();
        }
    }
}
