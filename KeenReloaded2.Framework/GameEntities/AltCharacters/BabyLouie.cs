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
    public class BabyLouie : CommanderKeen
    {
        public BabyLouie(SpaceHashGrid grid, Rectangle hitbox, Direction direction) : base(hitbox, grid, direction)
        {
            Initialize();
        }

        public BabyLouie(SpaceHashGrid grid, Rectangle hitbox, Direction direction, int lives, long points) :
            base(hitbox, grid, direction, lives, points)
        {
            Initialize();
        }

        private void Initialize()
        {
            _keenPogoRightSprites = SpriteSheet.SpriteSheet.BabyLouiePogoRightSprites;

            _keenPogoRight1 = _keenPogoRightSprites[0];
            _keenPogoRight2 = _keenPogoRightSprites[1];

            _keenPogoLeftSprites = SpriteSheet.SpriteSheet.BabyLouiePogoLeftSprites;

            _keenPogoLeft1 = _keenPogoLeftSprites[0];
            _keenPogoLeft2 = _keenPogoLeftSprites[1];

            _keenRunRightSprites = SpriteSheet.SpriteSheet.BabyLouieRunRightSprites;

            _keenRunLeftSprites = SpriteSheet.SpriteSheet.BabyLouieRunLeftSprites;

            _keenClimbRightSprites = SpriteSheet.SpriteSheet.BabyLouieClimbRightSprites;

            _keenClimbLeftSprites = SpriteSheet.SpriteSheet.BabyLouieClimbLeftSprites;

            _keenClimbUpPoleRightSprites = SpriteSheet.SpriteSheet.BabyLouieClimbUpPoleRightSprites;

            _keenClimbUpPoleLeftSprites = SpriteSheet.SpriteSheet.BabyLouieClimbUpPoleLeftSprites;

            _keenClimbDownPoleSprites = SpriteSheet.SpriteSheet.BabyLouieClimbDownPoleSprites;

            _keenLookDownSprites = SpriteSheet.SpriteSheet.BabyLouieLookDownSprites;

            _keenDoorEnterSprites = SpriteSheet.SpriteSheet.BabyLouieDoorEnterSprites;

            _keenShootUpAerial = SpriteSheet.SpriteSheet.BabyLouieShootUpAerial;
            _keenShootDownAerial = SpriteSheet.SpriteSheet.BabyLouieShootDownAerial;
            _keenShootRightAerial = SpriteSheet.SpriteSheet.BabyLouieShootRightAerial;
            _keenShootLeftAerial = SpriteSheet.SpriteSheet.BabyLouieShootLeftAerial;

            _keenShootUp = SpriteSheet.SpriteSheet.BabyLouieShootUp;
            _keenShootLeft = SpriteSheet.SpriteSheet.BabyLouieShootLeft;
            _keenShootRight = SpriteSheet.SpriteSheet.BabyLouieShootRight;

            _keenShootDownRightPole = SpriteSheet.SpriteSheet.BabyLouieShootDownRightPole;
            _keenShootUpRightPole = SpriteSheet.SpriteSheet.BabyLouieShootUpRightPole;
            _keenShootDownLeftPole = SpriteSheet.SpriteSheet.BabyLouieShootDownLeftPole;
            _keenShootUpLeftPole = SpriteSheet.SpriteSheet.BabyLouieShootUpLeftPole;
            _keenShootPoleLeft = SpriteSheet.SpriteSheet.BabyLouieShootPoleLeft;
            _keenShootPoleRight = SpriteSheet.SpriteSheet.BabyLouieShootPoleRight;

            _keenLookUp = SpriteSheet.SpriteSheet.BabyLouieLookUp;
            _keenEnterDoor1 = SpriteSheet.SpriteSheet.BabyLouieEnterDoor1;
            _keenStunned = SpriteSheet.SpriteSheet.BabyLouieStunned;
            _keenStandright = SpriteSheet.SpriteSheet.BabyLouieStandRight;
            _keenStandLeft = SpriteSheet.SpriteSheet.BabyLouieStandLeft;
            _keenFallRight = SpriteSheet.SpriteSheet.BabyLouieFallRight;
            _keenFallLeft = SpriteSheet.SpriteSheet.BabyLouieFallLeft;
            _keenJumpLeft1 = SpriteSheet.SpriteSheet.BabyLouieJumpLeft1;
            _keenJumpRight1 = SpriteSheet.SpriteSheet.BabyLouieJumpRight1;
            _keenHangLeft = SpriteSheet.SpriteSheet.BabyLouieHangLeft;
            _keenHangRight = SpriteSheet.SpriteSheet.BabyLouieHangRight;

            _keenDead1 = SpriteSheet.SpriteSheet.BabyLouieDead1;
            _keenDead2 = SpriteSheet.SpriteSheet.BabyLouieDead2;

            this.UpdateSprite();
        }
    }
}
