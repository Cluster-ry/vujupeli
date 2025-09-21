using Titeenipeli.Common.Database;
using Titeenipeli.Common.Database.Schema;
using Titeenipeli.Common.Enums;
using Titeenipeli.Options;
using Titeenipeli.Services;

namespace Titeenipeli.Helpers;

public static class DbFiller
{
    public static void Initialize(ApiDbContext dbContext, GameOptions gameOptions, bool isDevelopment)
    {
        const bool isPerformanceTest = false;

        if (!dbContext.CtfFlags.Any())
        {
            dbContext.AddRange(GetCtfFlags());
            dbContext.SaveChanges();
        }

        if (!dbContext.Guilds.Any())
        {
            List<Guild> guilds = [];
            
            // Guilds but skip nobody
            var guildNames = Enum.GetValues<GuildName>().Skip(1).ToList();

            guilds.AddRange(
                from GuildName name in guildNames
                select new Guild
                {
                    Name = name,
                    ActiveCtfFlags = null,
                    BaseRateLimit = gameOptions.PixelsPerMinutePerGuild,
                    PixelBucketSize = gameOptions.InitialPixelBucketSize,
                    FogOfWarDistance = gameOptions.FogOfWarDistance
                }
            );

            dbContext.Guilds.AddRange(guilds);

            dbContext.SaveChanges();
        }


        List<User> defaultUsers = [];

        if (isDevelopment)
        {
            var testUser = new User
            {
                Code = "test",
                Guild = dbContext.Guilds.FirstOrDefault() ?? throw new InvalidOperationException(),
                SpawnX = 5,
                SpawnY = 5,
                PixelBucket = gameOptions.InitialPixelBucket,
                PowerUps = [],
                TelegramId = "0",
                FirstName = "",
                LastName = "",
                Username = "",
            };

            var testOpponent = new User
            {
                Code = "opponent",
                Guild = dbContext.Guilds.FirstOrDefault() ??
                        throw new InvalidOperationException(),
                SpawnX = 3,
                SpawnY = 2,
                PixelBucket = gameOptions.InitialPixelBucket,
                PowerUps = [],
                TelegramId = "1",
                FirstName = "",
                LastName = "",
                Username = ""
            };

            defaultUsers.AddRange([testUser, testOpponent]);
        }

        if (isPerformanceTest)
        {
            defaultUsers = GetPerformanceTestUsers(dbContext, gameOptions);
        }


        var god = new User
        {
            Code = "God",
            Guild = new Guild { Name = GuildName.Nobody },
            SpawnX = -10,
            SpawnY = -10,
            PowerUps = [],
            AuthenticationToken = "MHrVvoXYtTrSaxfMAYvzaKAmLiXemiLP",
            TelegramId = "99",
            FirstName = "God",
            LastName = "",
            Username = "God",
            IsGod = true
        };

        defaultUsers.Add(god);

        if (!dbContext.Users.Any())
        {
            dbContext.Users.AddRange(defaultUsers);
            dbContext.SaveChanges();
        }

        if (!dbContext.PowerUps.Any())
        {
            var powerUpService = new PowerupService(gameOptions);
            foreach (var powerUp in Enum.GetValues<PowerUps>())
            {
                dbContext.PowerUps.Add(
                    new PowerUp
                    {
                        PowerId = (int)powerUp,
                        Name = powerUp.ToString(),
                        Directed = powerUpService.GetByEnum(powerUp)?.Directed ?? false
                    }
                );
            }
        }

        if (dbContext.Map.Any())
        {
            dbContext.SaveChanges();
            return;
        }


        for (int x = 0; x < gameOptions.Width; x++)
        {
            for (int y = 0; y < gameOptions.Height; y++)
            {
                dbContext.Map.Add(
                    new Pixel
                    {
                        X = x,
                        Y = y,
                        User = null
                    }
                );
            }
        }

        dbContext.SaveChanges();

        if (isDevelopment)
        {
            var users = dbContext.Users.ToList();

            foreach (var user in users)
            {
                var spawn = dbContext.Map.FirstOrDefault(pixel =>
                    pixel.X == user.SpawnX && pixel.Y == user.SpawnY
                );

                if (spawn != null)
                {
                    spawn.User = user;
                }
            }
        }

        dbContext.SaveChanges();
    }


    public static void Clear(ApiDbContext dbContext)
    {
        dbContext.Database.EnsureDeleted();
    }

    private static List<CtfFlag> GetCtfFlags()
    {
        return
        [
            new CtfFlag
            {
                // TOBE Hidden
                Token = "#Mulberry-Conceal-Handsfree-Coastal-Squiggle",
                Powerup = new PowerUp
                {
                    PowerId = (int)PowerUps.Binary,
                    Name = nameof(PowerUps.Binary),
                    Directed = true,
                }
            },
            new CtfFlag
            {
                // From Titeenipeli.Bot
                Token = "#404_COMMAND_NOT_FOUND",
                Powerup = new PowerUp
                {
                    PowerId = (int)PowerUps.Binary,
                    Name = nameof(PowerUps.Binary),
                    Directed = true,
                }
            },
            new CtfFlag
            {
                // From Titeenipeli.Bot
                Token = "#ULIULIUU_RUUSU",
                Powerup = new PowerUp
                {
                    PowerId = (int)PowerUps.Ruusu,
                    Name = nameof(PowerUps.Ruusu),
                    Directed = false,
                }
            },
            new CtfFlag
            {
                // From CtfController
                Token = "#GET_FLAG_CAPTURED",
                Powerup = new PowerUp
                {
                    PowerId = (int)PowerUps.Siika,
                    Name = nameof(PowerUps.Siika),
                    Directed = true,
                }
            },
            new CtfFlag
            {
                // From CtfController
                Token = "#CtfAreFun",
                Powerup = new PowerUp
                {
                    PowerId = (int)PowerUps.Heart,
                    Name = nameof(PowerUps.Heart),
                    Directed = false,
                }
            },
            new CtfFlag
            {
                // From MapController
                Token = "#HOW_TO_PLACE_PIXELS", 
                BaserateMultiplier = 1.2f
            },
            new CtfFlag
            {
                // From looking at titeenipeli25 repository
                Token = "#TÄLLÄ_EI_SAA_POWER_UPIA",
                Powerup = new PowerUp
                {
                    PowerId = (int)PowerUps.Dino,
                    Name = nameof(PowerUps.Dino),
                    Directed = false,
                }
            },
            new CtfFlag
            {
                // From looking at titeenipeli25 repository
                Token = "#TÄLLÄ_SAA",
                Powerup = new PowerUp
                {
                    PowerId = (int)PowerUps.Bottle,
                    Name = nameof(PowerUps.Bottle),
                    Directed = true,
                }
            },
            new CtfFlag
            {
                //TOBE Hidden
                Token = "#Outbreak-Hesitant-Splice-Relish-Hurray",
                Powerup = new PowerUp
                {
                    PowerId = (int)PowerUps.SpaceInvader,
                    Name = nameof(PowerUps.SpaceInvader),
                    Directed = false,
                }
            },
            new CtfFlag
            {
                // From looking at titeenipeli25 repository
                Token = "#OH_YOU_FOUND_THIS?",
                Powerup = new PowerUp
                {
                    PowerId = (int)PowerUps.SpaceInvader,
                    Name = nameof(PowerUps.SpaceInvader),
                    Directed = false,
                }
            },
            new CtfFlag
            {
                // From fun meme
                // TOBE Hidden
                Token = "#VOIPOJATMITKAJAMIT", 
                FogOfWarIncrease = 1
            },
            new CtfFlag
            {
                //TOBE Hidden
                Token = "#Defacing-Compound-Overdress-Moving-Voucher", 
                BucketSizeIncrease = 3
            },
            new CtfFlag
            {
                //TOBE Hidden
                Token = "#Mandarin-Oppressor-Hut-Maroon-Selection",
                Powerup = new PowerUp
                {
                    PowerId = (int)PowerUps.IsoL,
                    Name = nameof(PowerUps.IsoL),
                    Directed = true,
                }
            },
            new CtfFlag
            {
                //TOBE Hidden
                Token = "#Dangle-Bust-Washer-Resume-Scruffy",
                Powerup = new PowerUp
                {
                    PowerId = (int)PowerUps.Bottle,
                    Name = nameof(PowerUps.Bottle),
                    Directed = false,
                }
            },
            new CtfFlag
            {
                //TOBE Hidden
                Token = "#Shrouded-Exonerate-Ducktail-Taste-Chlorine",
                Powerup = new PowerUp
                {
                    PowerId = (int)PowerUps.Gem,
                    Name = nameof(PowerUps.Gem),
                    Directed = false,
                }
            },
            new CtfFlag
            {
                //TOBE Hidden
                Token = "#Elective-Uncolored-Bootie-Expectant-Amendment", 
                BucketSizeIncrease = 10
            },
            new CtfFlag
            {
                //TOBE Hidden
                Token = "#Unhappy-Schilling-Upside-Sitter-Undying",
                Powerup = new PowerUp
                {
                    PowerId = (int)PowerUps.Star,
                    Name = nameof(PowerUps.Star),
                    Directed = true,
                }
            },
            new CtfFlag
            {
                //TOBE Hidden
                Token = "#Robbing-Delete-Copier-Hypnoses-Atop",
                Powerup = new PowerUp
                {
                    PowerId = (int)PowerUps.Heart,
                    Name = nameof(PowerUps.Heart),
                    Directed = false,
                }
            },
            new CtfFlag
            {
                //TOBE Hidden
                Token = "#Unfair-Hydration-Thirsty-Dealer-Quench",
                Powerup = new PowerUp
                {
                    PowerId = (int)PowerUps.Siika,
                    Name = nameof(PowerUps.Siika),
                    Directed = true,
                }
            },
            new CtfFlag
            {
                //TOBE Hidden
                Token = "#Encore-Excavate-Overhang-Flaky-False", 
                BaserateMultiplier = 1.1f
            },
            new CtfFlag
            {
                //TOBE Hidden
                Token = "#Certainly-Dyslexic-Bronzing-Wispy-Exuberant", 
                BaserateMultiplier = 1.1f
            },
            new CtfFlag
            {
                //TOBE Hidden
                Token = "#Perky-Cannabis-Movable-Handprint-Anger",
                Powerup = new PowerUp
                {
                    PowerId = (int)PowerUps.Bottle,
                    Name = nameof(PowerUps.Bottle),
                    Directed = true,
                }
            },
            new CtfFlag
            {
                //TOBE Hidden
                Token = "#Angling-Jaws-Construct-Direction-Champion",
                Powerup = new PowerUp
                {
                    PowerId = (int)PowerUps.Dino,
                    Name = nameof(PowerUps.Dino),
                    Directed = false,
                }
            },
            new CtfFlag
            {
                //TOBE Hidden
                Token = "#Cherisher-Bubbling-Ignore-Wispy-Prideful",
                Powerup = new PowerUp
                {
                    PowerId = (int)PowerUps.Gem,
                    Name = nameof(PowerUps.Gem),
                    Directed = false,
                }
            },
            new CtfFlag
            {
                //TOBE Hidden
                Token = "#Delighted-Lazily-Marsupial-Aggregate-Armhole", 
                BucketSizeIncrease = 5
            },
            new CtfFlag
            {
                //TOBE Hidden
                Token = "#Mule-Dimmer-Overfull-Amenity-Strongly", 
                BaserateMultiplier = 1.3f
            },
            new CtfFlag
            {
                //TOBE Hidden
                Token = "#Junkie-Kindle-Shout-Blunderer-Buffed",
                Powerup = new PowerUp
                {
                    PowerId = (int)PowerUps.SpaceInvader,
                    Name = nameof(PowerUps.SpaceInvader),
                    Directed = false,
                }
            },
            new CtfFlag
            {
                //TOBE Hidden
                Token = "#Stencil-Plutonium-Untruth-Polyester-Jam",
                Powerup = new PowerUp
                {
                    PowerId = (int)PowerUps.Binary,
                    Name = nameof(PowerUps.Binary),
                    Directed = false,
                }
            },
            new CtfFlag
            {
                //TOBE Hidden
                Token = "#Lethargy-Shadiness-Thicken-Handgrip-Angriness",
                Powerup = new PowerUp
                {
                    PowerId = (int)PowerUps.Binary,
                    Name = nameof(PowerUps.Binary),
                    Directed = true,
                }
            },
            new CtfFlag
            {
                //TOBE Hidden
                Token = "#Gibberish-Squall-Nursery-Unequal-Product", 
                BucketSizeIncrease = 5
            },
            new CtfFlag
            {
                //TOBE Hidden
                Token = "#Unlikable-Excavator-Handbag-Attain-Zoning",
                BaserateMultiplier = 1.5f
            },
            new CtfFlag
            {
                //TOBE Hidden
                Token = "#Wharf-Cussed-Monetize-Armband-Smoked",
                FogOfWarIncrease = 1
            },
            new CtfFlag
            {
                //TOBE Hidden
                Token = "#VELHONSAUVA",
                Powerup = new PowerUp
                {
                    PowerId = (int)PowerUps.Titeenikirves,
                    Name = nameof(PowerUps.Titeenikirves),
                    Directed = true,
                }
            },
            new CtfFlag
            {
                //TOBE Hidden
                Token = "#Wharf-Cussed-Monetize-Armband-Smoked",
                Powerup = new PowerUp
                {
                    PowerId = (int)PowerUps.Star,
                    Name = nameof(PowerUps.Star),
                    Directed = false,
                }
            },
            new CtfFlag
            {
                //TOBE Hidden
                Token = "#Switch-Eraser-Gently-Composure-Creature",
                Powerup = new PowerUp
                {
                    PowerId = (int)PowerUps.Gem,
                    Name = nameof(PowerUps.Gem),
                    Directed = false,
                }
            },
            new CtfFlag
            {
                //TOBE Hidden
                Token = "#Camper-Busload-Edition-Dismay-Delay",
                Powerup = new PowerUp
                {
                    PowerId = (int)PowerUps.Heart,
                    Name = nameof(PowerUps.Heart),
                    Directed = false,
                }
            },
        ];
    }

    private static List<User> GetPerformanceTestUsers(ApiDbContext dbContext, GameOptions gameOptions)
    {
        var guildNames = Enum.GetValues<GuildName>().ToList();
        guildNames = guildNames.Skip(1).ToList();

        int id = 1;
        List<User> testUsers = [];
        foreach (var guildName in guildNames)
        {
            for (int i = 1; i < 40; i += 2)
            {
                int x;
                int y = 1;

                if ((int)guildName <= 5)
                {
                    x = i + ((int)guildName - 1) * 40;
                }
                else
                {
                    x = i + ((int)guildName - 6) * 40;
                    y = 199;
                }

                var user = new User
                {
                    Code = "test_" + id,
                    Guild =
                        dbContext.Guilds.FirstOrDefault(guild => guild.Name == guildName)
                        ?? throw new InvalidOperationException(),
                    SpawnX = x,
                    SpawnY = y,
                    PixelBucket = gameOptions.InitialPixelBucket,
                    PowerUps = [],
                    TelegramId = id.ToString(),
                    FirstName = "",
                    LastName = "",
                    Username = ""
                };

                testUsers.Add(user);
                id = ++id;
            }

            for (int i = 2; i < 40; i += 2)
            {
                int x;
                int y;

                if ((int)guildName <= 5)
                {
                    x = i + ((int)guildName - 1) * 40;
                    y = 3;
                }
                else
                {
                    x = i + ((int)guildName - 6) * 40;
                    y = 197;
                }

                var user = new User
                {
                    Code = "test_" + id,
                    Guild =
                        dbContext.Guilds.FirstOrDefault(guild => guild.Name == guildName)
                        ?? throw new InvalidOperationException(),
                    SpawnX = x,
                    SpawnY = y,
                    PixelBucket = gameOptions.InitialPixelBucket,
                    PowerUps = [],
                    TelegramId = id.ToString(),
                    FirstName = "",
                    LastName = "",
                    Username = ""
                };

                testUsers.Add(user);
                id = ++id;
            }
        }

        return testUsers;
    }
}
