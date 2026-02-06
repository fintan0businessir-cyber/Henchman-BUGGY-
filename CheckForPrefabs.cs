using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace CupheadModdingTemplate
{
    class CheckForPrefabs
    {
        public static void Check(Level self)
        {
            if (!(self.CurrentLevel is Levels.Devil))
            {
                if (Prefabs.devilArm == null)
                {
                    Plugin.Log("Devil Arm prefab is missing! Loading prefabs...");
                    new HenchMan().Load(self, Levels.Devil);
                }

                //////////////////////////
                if (!(self.CurrentLevel is Levels.Mouse))
                {
                    if (Prefabs.wernerBomb == null)
                    {
                        Plugin.Log("Mouse prefab is missing! Loading prefabs...");
                        new HenchMan().Load(self, Levels.Mouse);
                    }

                    ////////////////////////////////
                    if (!(self.CurrentLevel is Levels.Slime))
                    {
                        if (Prefabs.goopy == null)
                        {
                            new HenchMan().Load(self, Levels.Slime);
                        }
                        if (!(self.CurrentLevel is Levels.Frogs))
                        {
                            if(Prefabs.bison == null)
                            {
                                new HenchMan().Load(self, Levels.Frogs);
                            }
                            //////////////////////////////////////////////
                            if (!(self.CurrentLevel is Levels.Pirate))
                            {
                                if (Prefabs.shark == null)
                                {
                                    new HenchMan().Load(self, Levels.Pirate);
                                }

                                if (!(self.CurrentLevel is Levels.Flower))
                                {
                                    if (Prefabs.Cagney == null)
                                    {
                                        new HenchMan().Load(self, Levels.Flower);
                                    }


                                    ////////OOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOO
                                }
                                else
                                {
                                    if (Prefabs.Cagney == null)
                                    {
                                        CagneyAwake((FlowerLevel)self);
                                    }
                                }
                            }
                            else
                            {
                                if (Prefabs.shark == null)
                                {
                                    PirateAwake((PirateLevel)self);
                                }
                            }
                            }
                        else
                        {
                            if (Prefabs.bison == null)
                            {
                                FrogsAwake((FrogsLevel)self);
                            }
                        }
                    }
                    else
                    {
                        if (Prefabs.goopy == null)
                        {
                            GoopyAwake((SlimeLevel)self);
                        }
                    }
                }
                else
                {
                    if (Prefabs.wernerBomb == null)
                    {
                        MouseAwake((MouseLevel)self);
                    }
                }
            }

            else
            {
                if (Prefabs.devilArm == null)
                {
                    DevilAwake((DevilLevel)self);
                }
            }
        }

        public static void PirateAwake(PirateLevel self)
        {
            Prefabs.shark = self.prefabs.shark;
            GameObject.DontDestroyOnLoad(self.prefabs.shark);
            new HenchMan().Load(self, Levels.Flower);
        }
        public static void DevilAwake(DevilLevel self)
        {
            Prefabs.devilArm = self.giantHead.hands[1];
            GameObject.DontDestroyOnLoad(self.giantHead.hands[1]);
            Prefabs.explosion = self.giantHead.bombPrefab.explosionPrefab;
            GameObject.DontDestroyOnLoad(self.giantHead.bombPrefab.explosionPrefab);
            new HenchMan().Load(self, Levels.Mouse);
        }

        public static void MouseAwake(MouseLevel self)
        {
            Prefabs.wernerBomb = self.mouseCan.cherryBombPrefab;
            GameObject.DontDestroyOnLoad(self.mouseCan.cherryBombPrefab);
            Prefabs.wernerbullet = self.mouseCan.catapultProjectilePrefab;
            GameObject.DontDestroyOnLoad(self.mouseCan.catapultProjectilePrefab);
            new HenchMan().Load(self, Levels.Frogs);
        }

        public static void GoopyAwake(SlimeLevel self)
        {
            Prefabs.goopy = self.smallSlime;
            Prefabs.goopy.transform.position = new Vector2(-1000, 1999);
            GameObject.DontDestroyOnLoad (self.smallSlime);
            new HenchMan().Load(self, Levels.Slime);
        }

        public static void FrogsAwake(FrogsLevel self)
        {
            Prefabs.bison = self.morphed.bisonBullet;
            GameObject.DontDestroyOnLoad(self.morphed.bisonBullet);
            new HenchMan().Load(self, Levels.Pirate);
        }

        public static void CagneyAwake(FlowerLevel self)
        {
            Prefabs.Cagney = self.flower;
            Prefabs.CagneyLevel = self;
            GameObject.DontDestroyOnLoad(self);//plat3 = GameObject.Find("mg_single_platform_medium_3");
            GameObject.Destroy(GameObject.Find("LevelCamera"));
            GameObject.Destroy(GameObject.Find("AudioManager"));
            GameObject.Destroy(GameObject.Find("Colliders"));
            GameObject.Destroy(GameObject.Find("Clouds"));
            GameObject.Destroy(GameObject.Find("Sky_sea"));
            GameObject.Destroy(GameObject.Find("Background"));
            GameObject.Destroy(GameObject.Find("Foreground"));
            GameObject.Destroy(GameObject.Find("Platforms"));
            //GameObject.Destroy(GameObject.Find("Colliders"));
            self.flower.transform.SetPosition(1150, -2500, 0);
            self.flower.transform.SetScale(2.5f, 2.5f);
            new HenchMan().Load(self, Levels.Platforming_Level_3_2);
        }
    }
}
