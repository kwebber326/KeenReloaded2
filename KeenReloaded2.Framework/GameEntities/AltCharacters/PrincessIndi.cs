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
    public class PrincessIndi : CommanderKeen
    {
        public PrincessIndi(SpaceHashGrid grid, Rectangle hitbox, Direction direction) : base(hitbox, grid, direction)
        {
            Initialize();
        }

        public PrincessIndi(SpaceHashGrid grid, Rectangle hitbox, Direction direction, int lives, long points)
           : base(hitbox, grid, direction, lives, points)
        {
            Initialize();
        }

        private void Initialize()
        {
            _keenPogoRightSprites = SpriteSheet.SpriteSheet.PrincessIndiPogoRightSprites;

            _keenPogoRight1 = _keenPogoRightSprites[0];
            _keenPogoRight2 = _keenPogoRightSprites[1];

            _keenPogoLeftSprites = SpriteSheet.SpriteSheet.PrincessIndiPogoLeftSprites;

            _keenPogoLeft1 = _keenPogoLeftSprites[0];
            _keenPogoLeft2 = _keenPogoLeftSprites[1];

            _keenRunRightSprites = SpriteSheet.SpriteSheet.PrincessIndiRunRightSprites;

            _keenRunLeftSprites = SpriteSheet.SpriteSheet.PrincessIndiRunLeftSprites;

            _keenClimbRightSprites = SpriteSheet.SpriteSheet.PrincessIndiClimbRightSprites;

            _keenClimbLeftSprites = SpriteSheet.SpriteSheet.PrincessIndiClimbLeftSprites;

            _keenClimbUpPoleRightSprites = SpriteSheet.SpriteSheet.PrincessIndiClimbUpPoleRightSprites;

            _keenClimbUpPoleLeftSprites = SpriteSheet.SpriteSheet.PrincessIndiClimbUpPoleLeftSprites;

            _keenClimbDownPoleSprites = SpriteSheet.SpriteSheet.PrincessIndiClimbDownPoleSprites;

            _keenLookDownSprites = SpriteSheet.SpriteSheet.PrincessIndiLookDownSprites;

            _keenDoorEnterSprites = SpriteSheet.SpriteSheet.PrincessIndiDoorEnterSprites;

            _keenShootUpAerial = SpriteSheet.SpriteSheet.PrincessIndiShootUpAerial;
            _keenShootDownAerial = SpriteSheet.SpriteSheet.PrincessIndiShootDownAerial;
            _keenShootRightAerial = SpriteSheet.SpriteSheet.PrincessIndiShootRightAerial;
            _keenShootLeftAerial = SpriteSheet.SpriteSheet.PrincessIndiShootLeftAerial;

            _keenShootUp = SpriteSheet.SpriteSheet.PrincessIndiShootUp;
            _keenShootLeft = SpriteSheet.SpriteSheet.PrincessIndiShootLeft;
            _keenShootRight = SpriteSheet.SpriteSheet.PrincessIndiShootRight;

            _keenShootDownRightPole = SpriteSheet.SpriteSheet.PrincessIndiShootDownRightPole;
            _keenShootUpRightPole = SpriteSheet.SpriteSheet.PrincessIndiShootUpRightPole;
            _keenShootDownLeftPole = SpriteSheet.SpriteSheet.PrincessIndiShootDownLeftPole;
            _keenShootUpLeftPole = SpriteSheet.SpriteSheet.PrincessIndiShootUpLeftPole;
            _keenShootPoleLeft = SpriteSheet.SpriteSheet.PrincessIndiShootPoleLeft;
            _keenShootPoleRight = SpriteSheet.SpriteSheet.PrincessIndiShootPoleRight;

            _keenLookUp = SpriteSheet.SpriteSheet.PrincessIndiLookUp;
            _keenEnterDoor1 = SpriteSheet.SpriteSheet.PrincessIndiEnterDoor1;
            _keenStunned = SpriteSheet.SpriteSheet.PrincessIndiStunned;
            _keenStandright = SpriteSheet.SpriteSheet.PrincessIndiStandRight;
            _keenStandLeft = SpriteSheet.SpriteSheet.PrincessIndiStandLeft;
            _keenFallRight = SpriteSheet.SpriteSheet.PrincessIndiFallRight;
            _keenFallLeft = SpriteSheet.SpriteSheet.PrincessIndiFallLeft;
            _keenJumpLeft1 = SpriteSheet.SpriteSheet.PrincessIndiJumpLeft1;
            _keenJumpRight1 = SpriteSheet.SpriteSheet.PrincessIndiJumpRight1;
            _keenHangLeft = SpriteSheet.SpriteSheet.PrincessIndiHangLeft;
            _keenHangRight = SpriteSheet.SpriteSheet.PrincessIndiHangRight;

            _keenDead1 = SpriteSheet.SpriteSheet.PrincessIndiDead1;
            _keenDead2 = SpriteSheet.SpriteSheet.PrincessIndiDead2;

            this.UpdateSprite();
        }
    }
}
