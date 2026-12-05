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
    public class CouncilPage : CommanderKeen
    {
        public CouncilPage(SpaceHashGrid grid, Rectangle hitbox, Direction direction) : base(hitbox, grid, direction)
        {
            Initialize();
        }

        public CouncilPage(SpaceHashGrid grid, Rectangle hitbox, Direction direction, int lives, long points) : base(hitbox, grid, direction, lives, points)
        {
            Initialize();
        }

        private void Initialize()
        {
            _keenPogoRightSprites = SpriteSheet.SpriteSheet.CouncilPagePogoRightSprites;

            _keenPogoRight1 = _keenPogoRightSprites[0];
            _keenPogoRight2 = _keenPogoRightSprites[1];

            _keenPogoLeftSprites = SpriteSheet.SpriteSheet.CouncilPagePogoLeftSprites;

            _keenPogoLeft1 = _keenPogoLeftSprites[0];
            _keenPogoLeft2 = _keenPogoLeftSprites[1];

            _keenRunRightSprites = SpriteSheet.SpriteSheet.CouncilPageRunRightSprites;

            _keenRunLeftSprites = SpriteSheet.SpriteSheet.CouncilPageRunLeftSprites;

            _keenClimbRightSprites = SpriteSheet.SpriteSheet.CouncilPageClimbRightSprites;

            _keenClimbLeftSprites = SpriteSheet.SpriteSheet.CouncilPageClimbLeftSprites;

            _keenClimbUpPoleRightSprites = SpriteSheet.SpriteSheet.CouncilPageClimbUpPoleRightSprites;

            _keenClimbUpPoleLeftSprites = SpriteSheet.SpriteSheet.CouncilPageClimbUpPoleLeftSprites;

            _keenClimbDownPoleSprites = SpriteSheet.SpriteSheet.CouncilPageClimbDownPoleSprites;

            _keenLookDownSprites = SpriteSheet.SpriteSheet.CouncilPageLookDownSprites;

            _keenDoorEnterSprites = SpriteSheet.SpriteSheet.CouncilPageDoorEnterSprites;

            _keenShootUpAerial = SpriteSheet.SpriteSheet.CouncilPageShootUpAerial;
            _keenShootDownAerial = SpriteSheet.SpriteSheet.CouncilPageShootDownAerial;
            _keenShootRightAerial = SpriteSheet.SpriteSheet.CouncilPageShootRightAerial;
            _keenShootLeftAerial = SpriteSheet.SpriteSheet.CouncilPageShootLeftAerial;

            _keenShootUp = SpriteSheet.SpriteSheet.CouncilPageShootUp;
            _keenShootLeft = SpriteSheet.SpriteSheet.CouncilPageShootLeft;
            _keenShootRight = SpriteSheet.SpriteSheet.CouncilPageShootRight;

            _keenShootDownRightPole = SpriteSheet.SpriteSheet.CouncilPageShootDownRightPole;
            _keenShootUpRightPole = SpriteSheet.SpriteSheet.CouncilPageShootUpRightPole;
            _keenShootDownLeftPole = SpriteSheet.SpriteSheet.CouncilPageShootDownLeftPole;
            _keenShootUpLeftPole = SpriteSheet.SpriteSheet.CouncilPageShootUpLeftPole;
            _keenShootPoleLeft = SpriteSheet.SpriteSheet.CouncilPageShootPoleLeft;
            _keenShootPoleRight = SpriteSheet.SpriteSheet.CouncilPageShootPoleRight;

            _keenLookUp = SpriteSheet.SpriteSheet.CouncilPageLookUp;
            _keenEnterDoor1 = SpriteSheet.SpriteSheet.CouncilPageEnterDoor1;
            _keenStunned = SpriteSheet.SpriteSheet.CouncilPageStunned;
            _keenStandright = SpriteSheet.SpriteSheet.CouncilPageStandRight;
            _keenStandLeft = SpriteSheet.SpriteSheet.CouncilPageStandLeft;
            _keenFallRight = SpriteSheet.SpriteSheet.CouncilPageFallRight;
            _keenFallLeft = SpriteSheet.SpriteSheet.CouncilPageFallLeft;
            _keenJumpLeft1 = SpriteSheet.SpriteSheet.CouncilPageJumpLeft1;
            _keenJumpRight1 = SpriteSheet.SpriteSheet.CouncilPageJumpRight1;
            _keenHangLeft = SpriteSheet.SpriteSheet.CouncilPageHangLeft;
            _keenHangRight = SpriteSheet.SpriteSheet.CouncilPageHangRight;

            _keenDead1 = SpriteSheet.SpriteSheet.CouncilPageDead1;
            _keenDead2 = SpriteSheet.SpriteSheet.CouncilPageDead2;

            this.UpdateSprite();
        }
    }
}
