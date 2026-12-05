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
    public class Locoyorp : CommanderKeen
    {
        public Locoyorp(SpaceHashGrid grid, Rectangle hitbox, Direction direction) : base(hitbox, grid, direction)
        {
            Initialize();
        }

        public Locoyorp(SpaceHashGrid grid, Rectangle hitbox, Direction direction, int lives, long points) : base(hitbox, grid, direction, lives, points)
        {
            Initialize();
        }

        private void Initialize()
        {
            _keenPogoRightSprites = SpriteSheet.SpriteSheet.LocoYorpPogoRightSprites;

            _keenPogoRight1 = _keenPogoRightSprites[0];
            _keenPogoRight2 = _keenPogoRightSprites[1];

            _keenPogoLeftSprites = SpriteSheet.SpriteSheet.LocoYorpPogoLeftSprites;

            _keenPogoLeft1 = _keenPogoLeftSprites[0];
            _keenPogoLeft2 = _keenPogoLeftSprites[1];

            _keenRunRightSprites = SpriteSheet.SpriteSheet.LocoYorpRunRightSprites;

            _keenRunLeftSprites = SpriteSheet.SpriteSheet.LocoYorpRunLeftSprites;

            _keenClimbRightSprites = SpriteSheet.SpriteSheet.LocoYorpClimbRightSprites;

            _keenClimbLeftSprites = SpriteSheet.SpriteSheet.LocoYorpClimbLeftSprites;

            _keenClimbUpPoleRightSprites = SpriteSheet.SpriteSheet.LocoYorpClimbUpPoleRightSprites;

            _keenClimbUpPoleLeftSprites = SpriteSheet.SpriteSheet.LocoYorpClimbUpPoleLeftSprites;

            _keenClimbDownPoleSprites = SpriteSheet.SpriteSheet.LocoYorpClimbDownPoleSprites;

            _keenLookDownSprites = SpriteSheet.SpriteSheet.LocoYorpLookDownSprites;

            _keenDoorEnterSprites = SpriteSheet.SpriteSheet.LocoYorpDoorEnterSprites;

            _keenShootUpAerial = SpriteSheet.SpriteSheet.LocoYorpShootUpAerial;
            _keenShootDownAerial = SpriteSheet.SpriteSheet.LocoYorpShootDownAerial;
            _keenShootRightAerial = SpriteSheet.SpriteSheet.LocoYorpShootRightAerial;
            _keenShootLeftAerial = SpriteSheet.SpriteSheet.LocoYorpShootLeftAerial;

            _keenShootUp = SpriteSheet.SpriteSheet.LocoYorpShootUp;
            _keenShootLeft = SpriteSheet.SpriteSheet.LocoYorpShootLeft;
            _keenShootRight = SpriteSheet.SpriteSheet.LocoYorpShootRight;

            _keenShootDownRightPole = SpriteSheet.SpriteSheet.LocoYorpShootDownRightPole;
            _keenShootUpRightPole = SpriteSheet.SpriteSheet.LocoYorpShootUpRightPole;
            _keenShootDownLeftPole = SpriteSheet.SpriteSheet.LocoYorpShootDownLeftPole;
            _keenShootUpLeftPole = SpriteSheet.SpriteSheet.LocoYorpShootUpLeftPole;
            _keenShootPoleLeft = SpriteSheet.SpriteSheet.LocoYorpShootPoleLeft;
            _keenShootPoleRight = SpriteSheet.SpriteSheet.LocoYorpShootPoleRight;

            _keenLookUp = SpriteSheet.SpriteSheet.LocoYorpLookUp;
            _keenEnterDoor1 = SpriteSheet.SpriteSheet.LocoYorpEnterDoor1;
            _keenStunned = SpriteSheet.SpriteSheet.LocoYorpStunned;
            _keenStandright = SpriteSheet.SpriteSheet.LocoYorpStandRight;
            _keenStandLeft = SpriteSheet.SpriteSheet.LocoYorpStandLeft;
            _keenFallRight = SpriteSheet.SpriteSheet.LocoYorpFallRight;
            _keenFallLeft = SpriteSheet.SpriteSheet.LocoYorpFallLeft;
            _keenJumpLeft1 = SpriteSheet.SpriteSheet.LocoYorpJumpLeft1;
            _keenJumpRight1 = SpriteSheet.SpriteSheet.LocoYorpJumpRight1;
            _keenHangLeft = SpriteSheet.SpriteSheet.LocoYorpHangLeft;
            _keenHangRight = SpriteSheet.SpriteSheet.LocoYorpHangRight;

            _keenDead1 = SpriteSheet.SpriteSheet.LocoYorpDead1;
            _keenDead2 = SpriteSheet.SpriteSheet.LocoYorpDead2;

            this.UpdateSprite();
        }
    }
}
