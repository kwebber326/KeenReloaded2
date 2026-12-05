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
    public class OracleElder : CommanderKeen
    {
        public OracleElder(Rectangle area, SpaceHashGrid grid, Direction direction) : base(area, grid, direction)
        {
            Initialize();
        }

        public OracleElder(SpaceHashGrid grid, Rectangle area, Direction direction, int lives, long points) : base(area, grid, direction, lives, points)
        {
            Initialize();
        }

        private void Initialize()
        {
            _keenPogoRightSprites = SpriteSheet.SpriteSheet.OracleElderPogoRightSprites;

            _keenPogoRight1 = _keenPogoRightSprites[0];
            _keenPogoRight2 = _keenPogoRightSprites[1];

            _keenPogoLeftSprites = SpriteSheet.SpriteSheet.OracleElderPogoLeftSprites;

            _keenPogoLeft1 = _keenPogoLeftSprites[0];
            _keenPogoLeft2 = _keenPogoLeftSprites[1];

            _keenRunRightSprites = SpriteSheet.SpriteSheet.OracleElderRunRightSprites;

            _keenRunLeftSprites = SpriteSheet.SpriteSheet.OracleElderRunLeftSprites;

            _keenClimbRightSprites = SpriteSheet.SpriteSheet.OracleElderClimbRightSprites;

            _keenClimbLeftSprites = SpriteSheet.SpriteSheet.OracleElderClimbLeftSprites;

            _keenClimbUpPoleRightSprites = SpriteSheet.SpriteSheet.OracleElderClimbUpPoleRightSprites;

            _keenClimbUpPoleLeftSprites = SpriteSheet.SpriteSheet.OracleElderClimbUpPoleLeftSprites;

            _keenClimbDownPoleSprites = SpriteSheet.SpriteSheet.OracleElderClimbDownPoleSprites;

            _keenLookDownSprites = SpriteSheet.SpriteSheet.OracleElderLookDownSprites;

            _keenDoorEnterSprites = SpriteSheet.SpriteSheet.OracleElderDoorEnterSprites;

            _keenShootUpAerial = SpriteSheet.SpriteSheet.OracleElderShootUpAerial;
            _keenShootDownAerial = SpriteSheet.SpriteSheet.OracleElderShootDownAerial;
            _keenShootRightAerial = SpriteSheet.SpriteSheet.OracleElderShootRightAerial;
            _keenShootLeftAerial = SpriteSheet.SpriteSheet.OracleElderShootLeftAerial;

            _keenShootUp = SpriteSheet.SpriteSheet.OracleElderShootUp;
            _keenShootLeft = SpriteSheet.SpriteSheet.OracleElderShootLeft;
            _keenShootRight = SpriteSheet.SpriteSheet.OracleElderShootRight;

            _keenShootDownRightPole = SpriteSheet.SpriteSheet.OracleElderShootDownRightPole;
            _keenShootUpRightPole = SpriteSheet.SpriteSheet.OracleElderShootUpRightPole;
            _keenShootDownLeftPole = SpriteSheet.SpriteSheet.OracleElderShootDownLeftPole;
            _keenShootUpLeftPole = SpriteSheet.SpriteSheet.OracleElderShootUpLeftPole;
            _keenShootPoleLeft = SpriteSheet.SpriteSheet.OracleElderShootPoleLeft;
            _keenShootPoleRight = SpriteSheet.SpriteSheet.OracleElderShootPoleRight;

            _keenLookUp = SpriteSheet.SpriteSheet.OracleElderLookUp;
            _keenEnterDoor1 = SpriteSheet.SpriteSheet.OracleElderEnterDoor1;
            _keenStunned = SpriteSheet.SpriteSheet.OracleElderStunned;
            _keenStandright = SpriteSheet.SpriteSheet.OracleElderStandRight;
            _keenStandLeft = SpriteSheet.SpriteSheet.OracleElderStandLeft;
            _keenFallRight = SpriteSheet.SpriteSheet.OracleElderFallRight;
            _keenFallLeft = SpriteSheet.SpriteSheet.OracleElderFallLeft;
            _keenJumpLeft1 = SpriteSheet.SpriteSheet.OracleElderJumpLeft1;
            _keenJumpRight1 = SpriteSheet.SpriteSheet.OracleElderJumpRight1;
            _keenHangLeft = SpriteSheet.SpriteSheet.OracleElderHangLeft;
            _keenHangRight = SpriteSheet.SpriteSheet.OracleElderHangRight;

            _keenDead1 = SpriteSheet.SpriteSheet.OracleElderDead1;
            _keenDead2 = SpriteSheet.SpriteSheet.OracleElderDead2;

            this.UpdateSprite();
        }
    }
}
