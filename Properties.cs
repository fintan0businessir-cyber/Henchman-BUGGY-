using CupheadModdingTemplate;
using Rewired;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.Bindings;

namespace CupheadModdingTemplate;

public class HenchMan
{
    Vector2 pos;
    DevilLevelHand arm;
    string Projectile;
    bool right = true;
    Level levelinstance;
    bool spawned = false;
    bool donecr = false;
    bool Three = false;
    bool PlatformUp = false;
    GameObject plat1;
    GameObject plat2;
    GameObject plat3;

    GameObject FallingPlat1;
    GameObject FallingPlat2;
    GameObject FallingPlat3;
    GameObject FallingPlat4;
    GameObject FallingPlat5;
    GameObject FallingPlat6;
    GameObject FallingPlat7;
    GameObject FallingPlat8;

    FlowerLevelFlower cagney;
    int CagneyShot = 0;
    //arm.animator.SetTrigger("OnAttack");
    public void Init()
    {
        On.Level.Awake += Level;
        On.Level.CreatePlayers += ChangeSpawn;
        On.DevilLevelHand.move_cr += Move;
        On.DevilLevelHand.Fire += Fire;
        On.MouseLevelCherryBombProjectile.FixedUpdate += CherryBombFixedUpdate;
        On.MountainPlatformingLevelDragonSpawner.Start += SpawnerStore;
        On.FlowerLevelFlower.SpawnProjectile += CagneyShoot;
        On.FlowerLevelFlower.SpawnBullets += BigCagneyBullets;
        On.FlowerLevelFlower.OnPotHandsComplete += CagneyEnd;
    }


    public void Fire(On.DevilLevelHand.orig_Fire orig, DevilLevelHand Self)
    {
        PlayerManager.GetPlayer(PlayerId.PlayerOne).stats.Health = 9;
        Self.SFXAttack(); //RE-INCLUDE LATER JUST CHCKING IF IT CAUSES ISSUES
        if (Prefabs.spawner == null)
        {
            Plugin.Log("spawner is null");
        }
        switch (Projectile)
        {
            case "WernerBomb":
                Vector2 velocity;
                switch (UnityEngine.Random.Range(0, 3))
                {
                    case 0:
                        velocity = right ? new Vector2(-950f, 1100f) : new Vector2(950f, 1100f);
                        break;
                    case 1:
                        velocity = right ? new Vector2(-500f, 1100f) : new Vector2(500f, 1100f);
                        break;
                    default:
                        velocity = right ? new Vector2(-100f, 1100f) : new Vector2(100f, 1100f);
                        break;
                }
                spawned = true;
                MouseLevelCherryBombProjectile bomb = Prefabs.wernerBomb.Create(Self.bulletRoot.position, velocity, 2600, 1000);

                break;
            case "WernerBullet":
                float angle = MathUtils.DirectionToAngle(new Vector2(PlayerManager.GetPlayer(PlayerId.PlayerOne).transform.position.x - Self.bulletRoot.transform.position.x, PlayerManager.GetPlayer(PlayerId.PlayerOne).transform.position.y - Self.bulletRoot.transform.position.y));
                Prefabs.wernerbullet.Create(Self.bulletRoot.transform.position, angle, !Three ? new Vector2(3f, 3f) : new Vector2(1,1), !Three ? 900 : 300);
                break;

            case "Bison":
                spawned = true;
                Prefabs.bison.Create(Self.bulletRoot.transform.position, 350, FrogsLevelBisonBullet.Direction.Down, 100, 0);
                break;
            case "Regular":
                switch (UnityEngine.Random.Range(0, 3))
                {
                    case 0:
                        Self.bulletPinkPrefab.Create(Self.bulletRoot.transform.position, 0, -300);
                        break;

                    default:
                        Self.bulletPrefab.Create(Self.bulletRoot.transform.position, 0, -500);
                        break;
                }
                break;
            case "WernerBombAim":
                velocity = new Vector2(PlayerManager.GetPlayer(PlayerId.PlayerOne).transform.position.x-Self.bulletRoot.position.x, 1100);
                MouseLevelCherryBombProjectile bomb1 = Prefabs.wernerBomb.Create(Self.bulletRoot.position, velocity, 2600, 1000);
                break;
            default:
                break;
        }
    }





    //MOVE MOVE MOVE MOVE MOVE MOVE MOVE MOVE MOVE MOVE MOVE MOVE 
    public IEnumerator Updatepos(SpriteRenderer self)
    {
        for (; ; )
        {
            pos = self.transform.position;
            yield return CupheadTime.FixedDelta;
        }
    }
    public IEnumerator Move(On.DevilLevelHand.orig_move_cr orig, DevilLevelHand Self)
    {
        bool clone = false;
        yield return CupheadTime.WaitForSeconds(Self, 1f);
        SpriteRenderer self = Self.demonSprite;

        if (Three)
        {
            clone = true;
            goto StartThree;

        }

        self.transform.position = new Vector2(1030, 720);
        levelinstance.StartCoroutine(Updatepos(self));
        yield return CupheadTime.FixedDelta;
        donecr = false;
        arm.StartCoroutine(StartMove(self));
        while (!donecr)
        {
            yield return CupheadTime.FixedDelta;
        }
        spawned = false;
        donecr = false;
        arm.StartCoroutine(ShootBomb()); 
        while (!donecr)
        {
            yield return CupheadTime.FixedDelta;
        }
        donecr = false;
        arm.StartCoroutine(MoveUp(self));
        while (!donecr)
        {
            yield return CupheadTime.FixedDelta;
        }
        donecr = false;
        spawned = false;
        arm.StartCoroutine(ShootBomb());
        while (!donecr)
        {
            yield return CupheadTime.FixedDelta;
        }
        donecr = false;
        yield return CupheadTime.WaitForSeconds(arm, 3);
        arm.StartCoroutine(SpawnGoopies());
        arm.StartCoroutine(MoveUp(self));
        while (!donecr)
        {
            yield return CupheadTime.FixedDelta;
        }
        donecr = false;
        arm.StartCoroutine(ShootBullets());
        while (!donecr)
        {
            yield return CupheadTime.FixedDelta;
        }
        donecr = false;
        arm.StartCoroutine(ChangePlatform(self));
        levelinstance.StartCoroutine(Dinosaurs());
        while (!donecr)
        {
            yield return CupheadTime.FixedDelta;
        }
        donecr = false;
        Three = true;
        yield return CupheadTime.WaitForSeconds(levelinstance, 3f);
        levelinstance.StartCoroutine(HigherPlat());

        yield return CupheadTime.WaitForSeconds(levelinstance, 1f);//works if deleted

        DevilLevelHand Clone1 = Prefabs.devilArm.InstantiatePrefab<DevilLevelHand>();
        DevilLevelHand Clone2 = Prefabs.devilArm.InstantiatePrefab<DevilLevelHand>();
        
        Clone1.Awake();
        string String = "Hello";
        Clone1.StartPattern(new LevelProperties.Devil.Hands(10000, new MinMax(-100000, 10000), 0, new MinMax(0, 0), 0, new MinMax(0, 0), new MinMax(0, 0), String));
        Clone1.SpawnIn();
        Clone2.Awake();
        Clone2.StartPattern(new LevelProperties.Devil.Hands(10000, new MinMax(-100000, 10000), 0, new MinMax(0, 0), 0, new MinMax(0, 0), new MinMax(0, 0), String));
        Clone2.SpawnIn();

        for (int i = 0; i < 60; i++)
        {
            self.transform.AddPosition(0, -6, 0);
            yield return CupheadTime.FixedDelta;
        }

        self.transform.SetPosition(500 + 500, 0 + 300);
        Clone1.demonSprite.transform.SetPosition(-250 + 500, (433 / 2) + 300);
        Clone2.demonSprite.transform.SetPosition(-250 + 500, (-433 / 2) + 300);

        self.transform.SetScale(0.7f, 0.7f);
        Clone1.demonSprite.transform.SetScale(0.7f, 0.7f);
        Clone2.demonSprite.transform.SetScale(0.7f, 0.7f);

        DevilLevelBombExplosion Bomb1 = Prefabs.explosion.InstantiatePrefab<DevilLevelBombExplosion>();
        Bomb1.transform.SetScale(0.55f, 0.55f);
        Bomb1.GetComponent<SpriteRenderer>().sortingOrder = self.sortingOrder + 1;
        Plugin.Log(self.sortingOrder);
        Bomb1.transform.position = self.transform.position;
        DevilLevelBombExplosion Bomb2 = Prefabs.explosion.InstantiatePrefab<DevilLevelBombExplosion>();
        Bomb2.transform.SetScale(0.55f, 0.55f);
        Bomb2.GetComponent<SpriteRenderer>().sortingOrder = self.sortingOrder + 1;
        Bomb2.transform.position = Clone1.demonSprite.transform.position;
        DevilLevelBombExplosion Bomb3 = Prefabs.explosion.InstantiatePrefab<DevilLevelBombExplosion>();
        Bomb3.transform.SetScale(0.55f, 0.55f);
        Bomb3.GetComponent<SpriteRenderer>().sortingOrder = self.sortingOrder + 1;
        Bomb3.transform.position = Clone2.demonSprite.transform.position;

    StartThree:

        yield return CupheadTime.WaitForSeconds(Self, 1f);
        arm.StartCoroutine(Triple(Self));

        

        while (!donecr)
        {
            yield return null;
        }
        donecr = false;

        if (clone)
        {
            self.transform.position = new Vector3(3000, 0, 0);
            //Self.Die();
            while (true)
            {
                Plugin.Log("Still here");
                yield return CupheadTime.WaitForSeconds(Self, 1);
                self.transform.position = new Vector3(3000, 0);
            }
        }

        DevilLevelBombExplosion Bomb4 = Prefabs.explosion.InstantiatePrefab<DevilLevelBombExplosion>();
        Bomb4.transform.SetScale(0.55f, 0.55f);
        Bomb4.GetComponent<SpriteRenderer>().sortingOrder = self.sortingOrder + 1;
        Bomb4.transform.position = new Vector2(500, 300);
        self.transform.SetPosition(-700, 400);
        self.transform.SetScale(1, 1);
        cagney = Prefabs.Cagney;
        levelinstance.StartCoroutine(CagneyEnter());
        while (!donecr)
        {
            yield return null;
        }
        donecr = false;
        self.transform.Rotate(new Vector2(0, 1), 180);
        Self.animator.speed = 1.5f;
        Self.StartCoroutine(MoveInFromLeft(self));
        while (!donecr)
        {
            yield return null;
        }
        donecr = false;
        levelinstance.StartCoroutine(CagneyAttack());
        Self.StartCoroutine(ShootTwo(Self));
        yield return CupheadTime.WaitForSeconds(Self, 17f);
        donecr = true;
        yield return null;
        donecr = false;
        levelinstance.StartCoroutine(FallingPlatforms());
        levelinstance.StartCoroutine(SpawnPlane());
    }


























































    public IEnumerator SpawnPlane()
    {
        //AbstractPlayerController player = PlayerManager.GetPlayer(PlayerId.PlayerOne);//IF DOESN'T SUCCEED, INSTANTIATE MUGMAN AT START OF LEVEL AND MOVE OFFSCREEN
        //DevilLevelBombExplosion Bomb1 = Prefabs.explosion.InstantiatePrefab<DevilLevelBombExplosion>();// CONSIDER HAVING CAMERA CALCULATE POSITION WITH DEMON AS PLAYER 2
        //Bomb1.transform.SetScale(0.55f, 0.55f);
        //Bomb1.GetComponent<SpriteRenderer>().sortingOrder = 1000;
        //Bomb1.transform.position = player.transform.position;
        //yield return CupheadTime.WaitForSeconds(levelinstance, 1);

        //EventManager.Instance.Raise(PlayerEvent<PlayerStatsManager.DeathEvent>.Shared(player.id));
        //PlayerData.Data.Die(player.id);

        //Vector2 v = arm.bulletRoot.position;
        //levelinstance.players[0] = AbstractPlayerController.Create(PlayerId.PlayerOne, v, PlayerMode.Plane);
        //Plugin.Log("Player Join Successful");
        //player = PlayerManager.GetPlayer(PlayerId.PlayerOne);
        //player.LevelInit(PlayerId.PlayerOne);
        return null;
    }


    public IEnumerator FallingPlatforms()
    {
        while (plat1.transform.position.y > -1500)
        {
            plat1.transform.AddPosition(0, -3);
            yield return null;
        }
    }


    public IEnumerator ShootTwo(DevilLevelHand self)
    {
        while (!donecr)
        {
            Projectile = "WernerBombAim";
            self.animator.SetTrigger("OnAttack");
            yield return CupheadTime.FixedDelta;
        }
    }

    public IEnumerator MoveInFromLeft(SpriteRenderer self)
    {
        while (self.transform.position.x < 0)
        {
            self.transform.AddPosition(9, 0);
            yield return CupheadTime.FixedDelta;
        }
        donecr = true;
    }

    public void BigCagneyBullets(On.FlowerLevelFlower.orig_SpawnBullets orig, FlowerLevelFlower self)
    {
        self.bulletSpawns.Clear();
        for (int i = 0; i < self.properties.CurrentState.bullets.numberOfProjectiles; i++)
        {
            self.bulletSpawns.Add(self.bulletSeedPrefab.GetComponent<FlowerLevelSeedBullet>().Create(Vector2.zero));
            Vector3 position = self.bottomProjectileSpawnPoint.position + (self.topProjectileSpawnPoint.position - self.bottomProjectileSpawnPoint.position) / (float)(self.properties.CurrentState.bullets.numberOfProjectiles - 1) * (float)i;
            self.bulletSpawns[self.bulletSpawns.Count - 1].transform.position = position;
            self.bulletSpawns[self.bulletSpawns.Count - 1].transform.SetScale(2.5f, 2.5f);
        }
        self.StartCoroutine(self.spawnBullets_cr());
    }

    public IEnumerator CagneyAttack()
    {
        FlowerLevelFlower cagney = Prefabs.Cagney;
        cagney.animator.SetTrigger("OnIntroEnded");
        yield return CupheadTime.WaitForSeconds(cagney, 1.5f);
        cagney.attackCount = 0;
        cagney.attackCountTarget = 6;
        cagney.attackCharge = 0.5f;
        cagney.animator.SetBool("PotHandsAttack", true);
        yield return CupheadTime.WaitForSeconds(cagney, 0.2f);
        cagney.animator.SetTrigger("OnAttackChargeComplete");
        cagney.OpenPotHands();
    }

    public IEnumerator CagneyEnter()
    {
        while (Prefabs.Cagney.transform.position.y < -500)
        {
            Prefabs.Cagney.transform.AddPosition(0, 8);
            if (plat2.transform.position.y < -100)
            {
                plat2.transform.AddPosition(0, 2);
            }
            yield return null;
        }
        donecr = true;
    }

    public IEnumerator HigherPlat()
    {
        while (plat2.transform.position.y < -250)
        {
            plat2.transform.AddPosition(7, 7);
            yield return CupheadTime.FixedDelta;
        }
    }
    public IEnumerator Triple(DevilLevelHand Self)
    {
        
        SpriteRenderer self = Self.demonSprite;


        bool onright = true;
        bool clone = false;
        if (self.transform.position.x < 500)
        {
            self.transform.Rotate(new Vector3(0, 1, 0), 180, Space.Self);
            onright = false;
            clone = true;
        }
        Projectile = "WernerBullet";
        Self.animator.speed = 0.5f;
        for (int i = 0; i < 600; i++)
        {
            if (self.transform.position.y > -50)
            {
                Self.animator.SetTrigger("OnAttack");
            }
            double Degrees = Math.Acos((self.transform.position.x -500)/ 500); //120 is 2PI/3 Radians
            
            if (self.transform.position.y < 300)
            {
                Degrees = (2 * Math.PI) - Degrees;
            }
            Degrees += Math.PI / 135;

            self.transform.position = new Vector2((500 * (float)Math.Cos(Degrees)) + 500, (250 * (float)Math.Sin(Degrees)) + 300);//used to be 500 instead of 250

            if ((self.transform.position.x < 500 && onright) || (self.transform.position.x > 500 && !onright))
            {
                self.transform.Rotate(new Vector3(0, 1, 0), 180, Space.Self);
                onright = !onright;
            }

            yield return CupheadTime.FixedDelta;
        }
        yield return CupheadTime.WaitForSeconds(Self, 0.5f);

        float MoveX = (self.transform.position.x - 500) / 50;
        float MoveY = (self.transform.position.y - 300) / 50;

        while (self.transform.position.x < 495 || self.transform.position.x > 505)
        {
            self.transform.AddPosition(-MoveX, -MoveY);

            yield return CupheadTime.FixedDelta;
        }

        self.transform.position = new Vector2(500, 300);

        donecr = true;
    }
    public IEnumerator Dinosaurs()
    {
        MountainPlatformingLevelElevatorHandler.elevatorIsMoving = true;
        yield return CupheadTime.WaitForSeconds(levelinstance, 2);
        Prefabs.spawner.spawnIndex = 0;
        if (Prefabs.spawner == null)
        {
            Plugin.Log("Spawner is null");
        }
        


        MountainPlatformingLevelDragon middlePrefab = Prefabs.spawner.dragonMiddlePrefab;
        MountainPlatformingLevelDragon sidePrefab = Prefabs.spawner.dragonSidePrefab;


        //middlePrefab.Properties.dragonFlyProjectileSpeed = 800;
   

        MountainPlatformingLevelDragon dragon = UnityEngine.Object.Instantiate<MountainPlatformingLevelDragon>(middlePrefab);
        dragon.Init(new Vector3(0, 900, 0), new Vector3(125, 450, 0));
        yield return CupheadTime.WaitForSeconds(levelinstance, 1);
        MountainPlatformingLevelDragon dragon1 = UnityEngine.Object.Instantiate<MountainPlatformingLevelDragon>(sidePrefab);
        dragon1.Init(new Vector3(350, 900, 0), new Vector3(600, 400, 0));
        yield return CupheadTime.WaitForSeconds(levelinstance, 1);
        MountainPlatformingLevelDragon dragon2 = UnityEngine.Object.Instantiate<MountainPlatformingLevelDragon>(sidePrefab);
        dragon2.Init(new Vector3(-350, 900, 0), new Vector3(-350, 400, 0));
        dragon2.transform.Rotate(new Vector3(0, 1, 0), 180, Space.Self);
        yield return CupheadTime.WaitForSeconds(levelinstance, 1);
        MountainPlatformingLevelDragon dragon3 = UnityEngine.Object.Instantiate<MountainPlatformingLevelDragon>(sidePrefab);
        dragon3.Init(new Vector3(350, 900, 0), new Vector3(600, 400, 0));
        yield return CupheadTime.WaitForSeconds(levelinstance, 1);
        MountainPlatformingLevelDragon dragon4 = UnityEngine.Object.Instantiate<MountainPlatformingLevelDragon>(sidePrefab);
        dragon4.Init(new Vector3(-350, 900, 0), new Vector3(-350, 400, 0));
        dragon4.transform.Rotate(new Vector3(0, 1, 0), 180, Space.Self);
        MountainPlatformingLevelDragon dragon5 = UnityEngine.Object.Instantiate<MountainPlatformingLevelDragon>(middlePrefab);
        dragon5.Init(new Vector3(0, 900, 0), new Vector3(125, 450, 0));
    }
    public IEnumerator ChangePlatform(SpriteRenderer self)
    {
        while (self.transform.position.y > 100)
        {
            self.transform.AddPosition(0, -5);
            yield return CupheadTime.FixedDelta;
        }
        Projectile = "Bison";
        arm.animator.SetTrigger("OnAttack");
        yield return CupheadTime.WaitForSeconds(arm, 0.5f);
        levelinstance.StartCoroutine(LowerPlatform());
        spawned = false;
        for (int i = 0; i < 4; i++)
        {
            while (!spawned)
            {
                arm.animator.SetTrigger("OnAttack");
                yield return CupheadTime.FixedDelta;
            }
            spawned = false;
        }
        donecr = true;

    }

    public IEnumerator LowerPlatform()
    {
        while (plat1.transform.position.y > -600)
        {
            plat1.transform.AddPosition(0, -7);
            plat2.transform.AddPosition(0, -7);
            plat3.transform.AddPosition(0, -7);
            yield return CupheadTime.FixedDelta;
        }
    }

    public IEnumerator ShootBullets()
    {
        Projectile = "WernerBullet";
        for (int i = 0; i < 16; i++)
        {
            arm.animator.SetTrigger("OnAttack");
            yield return CupheadTime.WaitForSeconds(arm, 0.4f);
        }
        donecr = true;
    }
    public IEnumerator SpawnGoopies()
    {
        DevilLevelBombExplosion Bomb1 = Prefabs.explosion.InstantiatePrefab<DevilLevelBombExplosion>();
        DevilLevelBombExplosion Bomb2 = Prefabs.explosion.InstantiatePrefab<DevilLevelBombExplosion>();
        
        Bomb1.transform.SetScale(0.7f, 0.7f);
        Bomb2.transform.SetScale(0.7f, 0.7f);
        Bomb1.transform.position = new Vector2(-350, 100);
        Bomb2.transform.position = new Vector2(650, 100);

        Bomb1.Start();
        Bomb2.Start();

        yield return CupheadTime.WaitForSeconds(Bomb1, 0.1f);

        SlimeLevelSlime Goopy1 = Prefabs.goopy.InstantiatePrefab<SlimeLevelSlime>();
        SlimeLevelSlime Goopy2 = Prefabs.goopy.InstantiatePrefab<SlimeLevelSlime>();

        Goopy1.transform.position = new Vector2(-350, 60);
        Goopy2.transform.position = new Vector2(650, 60);

        Goopy1.StartCoroutine(Goopy_cr(Goopy1));
        Goopy2.StartCoroutine(Goopy_cr(Goopy2));

    }


    public IEnumerator Goopy_cr(SlimeLevelSlime self)
    {
        while (self.transform.position.x == 3000)
        {
            yield return CupheadTime.FixedDelta;
        }
        bool left = self.transform.position.x == -350;
        if (left)
        {
            self.transform.Rotate(new Vector2(0, 1), 180, Space.Self);
            self.facingDirection = SlimeLevelSlime.Direction.Right;
        }
        else
        {
            self.facingDirection = SlimeLevelSlime.Direction.Left;
        }
            for (int i = 0; i < 5; i++)
            {
                self.animator.SetTrigger("Jump");
                yield return self.animator.WaitForAnimationToStart(self, "Jump_Squish_Loop", false);
                self.SmallJumpAudio();
                yield return CupheadTime.WaitForSeconds(self, 0.3f);
                self.animator.SetTrigger("Continue");
                yield return self.animator.WaitForAnimationToStart(self, "Up", false);
                self.velocityY = 2800;
                self.gravity = 7800;
                self.inAir = true;
                bool goingUp = true;
                while (goingUp || self.transform.position.y > 60)
                {
                    self.velocityY -= self.gravity * CupheadTime.FixedDelta * self.hitPauseCoefficient();
                    float VelocityX = left ? 720 : -720;

                    if (i == 2)
                    {
                        VelocityX = 0;
                    }

                    self.transform.AddPosition(VelocityX * CupheadTime.FixedDelta * self.hitPauseCoefficient(), self.velocityY * CupheadTime.FixedDelta * self.hitPauseCoefficient(), 0f);

                    if (self.velocityY < 0f && goingUp)
                    {
                        if (i == 2 && left)
                        {
                            self.transform.Rotate(new Vector2(0, 1), 180, Space.Self);
                        }
                        if (i == 2)
                        {
                            self.Turn();
                            left = !left;
                        }
                        goingUp = false;
                        self.animator.SetTrigger("Apex");

                    }
                    yield return CupheadTime.FixedDelta;
                }
                self.transform.SetPosition(null, 60, null);
                self.inAir = false;
                self.dustPrefab.Create(self.transform.position);
                self.animator.SetTrigger("Land");
                yield return CupheadTime.WaitForSeconds(self, 0.1f);
            }

        DevilLevelBombExplosion Bomb = Prefabs.explosion.InstantiatePrefab<DevilLevelBombExplosion>();

        Bomb.transform.SetScale(0.7f, 0.7f);
        Bomb.transform.position = self.transform.position;
        Bomb.Start();
        self.transform.SetPosition(2000, 0);
        GameObject.Destroy(self);

    }
    public IEnumerator MoveUp(SpriteRenderer self)
    {
        while (pos.y < 950)
        {
            self.transform.SetPosition(pos.x, pos.y +6);
            yield return CupheadTime.FixedDelta;
        }
        right = pos.x != 1030;
        Plugin.Log(right);
        float newX = right ? 1030 : -760;
        Plugin.Log(newX);
        self.transform.SetPosition(newX,pos.y);
        self.transform.Rotate(new Vector3(0, 1, 0), 180, Space.Self);
        yield return CupheadTime.FixedDelta;
        while (pos.y > 350)
        {
            self.transform.SetPosition(pos.x, pos.y - 6);
            yield return CupheadTime.FixedDelta;
        }
        donecr = true;
    }

    public IEnumerator StartMove(SpriteRenderer self)
    {

        while (self.transform.position.y > 350)//WAS POS.X
        {
            Plugin.Log("Real X position: " + self.transform.position.x.ToString() + " pos.x: " + pos.x.ToString());
            Plugin.Log("Real Y position: " + self.transform.position.y.ToString() + " pos.y: " + pos.y.ToString());
            self.transform.SetPosition(pos.x, pos.y - 4);
            yield return CupheadTime.FixedDelta;
        }
        donecr = true;
    }

    public IEnumerator ShootBomb()
    {
        //141 frames total per loop
        for (int f = 0; f < 2; f++)
        {
            arm.animator.speed = 2;
            while (!spawned)
            {
                Projectile = "WernerBomb";
                arm.animator.SetTrigger("OnAttack");
                Plugin.Log("Waiting for spawn");
                yield return CupheadTime.FixedDelta;
            }

            arm.animator.speed = 0f;
            for (int i = 0; i < 4; i++)
            {
                for (int j = 0; j < 6; j++)
                {
                    yield return CupheadTime.FixedDelta;
                }
                arm.Fire();
            }
            spawned = false;
        }
        arm.animator.speed = 2;
        donecr = true;
    }


//SPAWN SPAWN SPAWN SPAWN SPAWN SPAWN SPAWN SPAWN 
public void ChangeSpawn(On.Level.orig_CreatePlayers orig, Level self)
    {
        self.PlayersCreated = true;
        foreach (AbstractPlayerController abstractPlayerController in UnityEngine.Object.FindObjectsOfType<AbstractPlayerController>())
        {
            UnityEngine.Object.Destroy(abstractPlayerController.gameObject);
        }
        self.players = new AbstractPlayerController[2];
        self.BlockChaliceCharm = new bool[2];
        self.BlockChaliceCharm[0] = self.blockChalice;
        self.BlockChaliceCharm[1] = self.blockChalice;
        if (self.playerMode == PlayerMode.Custom)
        {
            return;
        }
        self.players[0] = AbstractPlayerController.Create(PlayerId.PlayerOne, new Vector2(250,300), self.playerMode);

        self.players[1] = AbstractPlayerController.Create(PlayerId.PlayerTwo, self.players[0].center, self.playerMode);
        self.players[1].LevelJoin(self.players[0].center);
    }
    public void Level(On.Level.orig_Awake orig, Level self)
    {
        orig(self);

        levelinstance = self;
        try
        {
            Prefabs.Cagney.transform.SetPosition(1150, -2500, 0);
        }
        catch
        {
            Plugin.Log("Cagney is null");
        }
        CagneyShot = 0;
        right = true;
        Three = false;
        CheckForPrefabs.Check(self);
        if (self.CurrentLevel is Levels.Platforming_Level_3_2)
        {
            RidgeAwake(self);
        }
        }

    public void RidgeAwake(Level self)
    {
        GameObject.Destroy(GameObject.Find("MinerSpawner"));
        GameObject.Destroy(GameObject.Find("Flamer"));
        GameObject.Destroy(GameObject.Find("mg_single_platform_6"));
        GameObject.Destroy(GameObject.Find("mg_single_platform_large_1"));
        GameObject.Destroy(GameObject.Find("Scale"));

        plat1 = GameObject.Find("mg_single_platform_medium_1");
        plat2 = GameObject.Find("mg_single_platform_medium_2");
        plat3 = GameObject.Find("mg_single_platform_medium_3");
        plat1.transform.SetPosition(-350, -250);
        plat2.transform.SetPosition(150, -250);
        plat3.transform.SetPosition(650, -250);

        //self.bounds.right = 1000; INCLUDE LATER

        self.StartCoroutine(henchman_cr());
    }

    public IEnumerator henchman_cr()
    {
        if (Prefabs.devilArm == null)
        {
            Plugin.Log("Devil Arm prefab is missing! Cannot spawn henchman.");
            yield break;
        }
        Prefabs.devilArm.transform.SetPosition(10000, 0);
        arm = Prefabs.devilArm.InstantiatePrefab<DevilLevelHand>();
        arm.Awake();
        string String = "Hello";
        arm.StartPattern(new LevelProperties.Devil.Hands(10000, new MinMax(-100000, 10000), 0, new MinMax(0,0), 0, new MinMax(0,0), new MinMax(0,0), String));
        arm.SpawnIn();
        yield return CupheadTime.FixedDelta;
    }
    public void Load(Level caller, Levels level)
    {
        caller.StartCoroutine(waitAndLoad_cr(level));
    }

    // Token: 0x06000007 RID: 7 RVA: 0x00002877 File Offset: 0x00000A77
    public static IEnumerator waitAndLoad_cr(Levels level)
    {
        while (SceneLoader.currentlyLoading)
        {
            yield return CupheadTime.FixedDelta;
        }
        SceneLoader.CurrentLevel = level;
        SceneLoader.LoadScene(LevelProperties.GetLevelScene(level), SceneLoader.Transition.Fade, SceneLoader.Transition.Fade);
    }

    public void CherryBombFixedUpdate(On.MouseLevelCherryBombProjectile.orig_FixedUpdate orig, MouseLevelCherryBombProjectile self)
    {
        orig(self);
        if (self.state == MouseLevelCherryBombProjectile.State.Moving)
        {
            if ((self.transform.position.y < 100 && plat2.transform.position.y < -200) || (self.transform.position.y < 250 && plat2.transform.position.y > -200))
            {
                self.state = MouseLevelCherryBombProjectile.State.Dead;
                self.animator.SetTrigger("OnExplode");
                return;
            }
        }
    }

    public void SpawnerStore(On.MountainPlatformingLevelDragonSpawner.orig_Start orig, MountainPlatformingLevelDragonSpawner self)
    {
        orig(self);
        Prefabs.spawner = self;
    }

    public void CagneyShoot(On.FlowerLevelFlower.orig_SpawnProjectile orig, FlowerLevelFlower self)
    {
        CagneyShot++;
        if (CagneyShot < 6)
        {
            self.SpawnBullets();
        }
        if (CagneyShot == 1)
        {
            self.StartCoroutine(LowerCagney(self));
        }
        
    }

    public void CagneyEnd(On.FlowerLevelFlower.orig_OnPotHandsComplete orig, FlowerLevelFlower self)
    {
        orig(self);

    }

    public IEnumerator LowerCagney(FlowerLevelFlower self)
    {
        while (CagneyShot < 6)
        {
            yield return null;
        }
        //yield return CupheadTime.WaitForSeconds(self, 1f);
        self.animator.Play("Phase One Death");
        yield return CupheadTime.WaitForSeconds(self, 0.5f);
        while (self.transform.position.y > -2000)
        {
            self.transform.AddPosition(0, -8);
            yield return null;
        }
    }

}
