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
    public class KChirps : CommanderKeen
    {
        public KChirps(SpaceHashGrid grid, Rectangle hitbox, Direction direction) : base(hitbox, grid, direction)
        {
            Initialize();
        }

        public KChirps(SpaceHashGrid grid, Rectangle hitbox, Direction direction, int lives, long points) : base(hitbox, grid, direction, lives, points)
        {
            Initialize();
        }

        private void Initialize()
        {
            _keenPogoRightSprites = SpriteSheet.SpriteSheet.KChirpsPogoRightSprites;

            _keenPogoRight1 = _keenPogoRightSprites[0];
            _keenPogoRight2 = _keenPogoRightSprites[1];

            _keenPogoLeftSprites = SpriteSheet.SpriteSheet.KChirpsPogoLeftSprites;

            _keenPogoLeft1 = _keenPogoLeftSprites[0];
            _keenPogoLeft2 = _keenPogoLeftSprites[1];

            _keenRunRightSprites = SpriteSheet.SpriteSheet.KChirpsRunRightSprites;

            _keenRunLeftSprites = SpriteSheet.SpriteSheet.KChirpsRunLeftSprites;

            _keenClimbRightSprites = SpriteSheet.SpriteSheet.KChirpsClimbRightSprites;

            _keenClimbLeftSprites = SpriteSheet.SpriteSheet.KChirpsClimbLeftSprites;

            _keenClimbUpPoleRightSprites = SpriteSheet.SpriteSheet.KChirpsClimbUpPoleRightSprites;

            _keenClimbUpPoleLeftSprites = SpriteSheet.SpriteSheet.KChirpsClimbUpPoleLeftSprites;

            _keenClimbDownPoleSprites = SpriteSheet.SpriteSheet.KChirpsClimbDownPoleSprites;

            _keenLookDownSprites = SpriteSheet.SpriteSheet.KChirpsLookDownSprites;

            _keenDoorEnterSprites = SpriteSheet.SpriteSheet.KChirpsDoorEnterSprites;

            _keenShootUpAerial = SpriteSheet.SpriteSheet.KChirpsShootUpAerial;
            _keenShootDownAerial = SpriteSheet.SpriteSheet.KChirpsShootDownAerial;
            _keenShootRightAerial = SpriteSheet.SpriteSheet.KChirpsShootRightAerial;
            _keenShootLeftAerial = SpriteSheet.SpriteSheet.KChirpsShootLeftAerial;

            _keenShootUp = SpriteSheet.SpriteSheet.KChirpsShootUp;
            _keenShootLeft = SpriteSheet.SpriteSheet.KChirpsShootLeft;
            _keenShootRight = SpriteSheet.SpriteSheet.KChirpsShootRight;

            _keenShootDownRightPole = SpriteSheet.SpriteSheet.KChirpsShootDownRightPole;
            _keenShootUpRightPole = SpriteSheet.SpriteSheet.KChirpsShootUpRightPole;
            _keenShootDownLeftPole = SpriteSheet.SpriteSheet.KChirpsShootDownLeftPole;
            _keenShootUpLeftPole = SpriteSheet.SpriteSheet.KChirpsShootUpLeftPole;
            _keenShootPoleLeft = SpriteSheet.SpriteSheet.KChirpsShootPoleLeft;
            _keenShootPoleRight = SpriteSheet.SpriteSheet.KChirpsShootPoleRight;

            _keenLookUp = SpriteSheet.SpriteSheet.KChirpsLookUp;
            _keenEnterDoor1 = SpriteSheet.SpriteSheet.KChirpsEnterDoor1;
            _keenStunned = SpriteSheet.SpriteSheet.KChirpsStunned;
            _keenStandright = SpriteSheet.SpriteSheet.KChirpsStandRight;
            _keenStandLeft = SpriteSheet.SpriteSheet.KChirpsStandLeft;
            _keenFallRight = SpriteSheet.SpriteSheet.KChirpsFallRight;
            _keenFallLeft = SpriteSheet.SpriteSheet.KChirpsFallLeft;
            _keenJumpLeft1 = SpriteSheet.SpriteSheet.KChirpsJumpLeft1;
            _keenJumpRight1 = SpriteSheet.SpriteSheet.KChirpsJumpRight1;
            _keenHangLeft = SpriteSheet.SpriteSheet.KChirpsHangLeft;
            _keenHangRight = SpriteSheet.SpriteSheet.KChirpsHangRight;

            _keenDead1 = SpriteSheet.SpriteSheet.KChirpsDead1;
            _keenDead2 = SpriteSheet.SpriteSheet.KChirpsDead2;

            this.UpdateSprite();
        }
    }
}
