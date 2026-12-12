using System;
using System.Collections.Generic;
using System.Linq;

namespace MapPlus.Explorer;

internal enum ExplorerRisk
{
    Safe,
    Caution,
    Dangerous
}

internal enum ExplorerMode
{
    Plain,
    VoidGlimpse,
    Cinematic
}

internal enum ExplorerKind
{
    Flashback,
    Cutscene,
    Chase,
    Void,
    Tent,
    BossRoom,
    Room,
    Unknown
}

internal sealed class ExplorerLevelMeta
{
    public ExplorerLevelMeta(string id, ExplorerKind kind, string nameFr, string nameEn, ExplorerRisk risk, string noteFr, string noteEn, ExplorerMode mode = ExplorerMode.Plain, string? checkpoint = null)
    {
        Id = id;
        Kind = kind;
        NameFr = nameFr;
        NameEn = nameEn;
        Risk = risk;
        NoteFr = noteFr;
        NoteEn = noteEn;
        Mode = mode;
        Checkpoint = checkpoint;
    }

    public string Id { get; }

    public ExplorerKind Kind { get; }

    public string NameFr { get; }

    public string NameEn { get; }

    public ExplorerRisk Risk { get; }

    public string NoteFr { get; }

    public string NoteEn { get; }

    public ExplorerMode Mode { get; }

    public string? Checkpoint { get; }
}

internal static class ExplorerCatalog
{
    public const string TrainCinematicId = "TrainLeaveCinematic";

    private const string FlashbackTear = "Quitter un flashback fait collecter sa larme ; la troisième larme déclenche le Void Glimpse. ";
    private const string FlashbackTearEn = "Leaving a flashback collects its tear; the third tear triggers the Void Glimpse. ";

    public static IReadOnlyList<ExplorerLevelMeta> All { get; } = new List<ExplorerLevelMeta>
    {
        new("Prod_Flashback_Violin", ExplorerKind.Flashback, "Violon", "Violin", ExplorerRisk.Caution,
            FlashbackTear + "Vous reviendrez aux Vaults (V11), quel que soit votre point de départ. Interface masquée, sauvegarde aux sanctuaires désactivée.",
            FlashbackTearEn + "You return to the Vaults (V11) whatever your starting point. HUD hidden, shrine saving disabled.",
            checkpoint: "cp_Prod_Flashback_Violin_Checkpoint"),
        new("Prod_Flashback_Painting", ExplorerKind.Flashback, "Peinture", "Painting", ExplorerRisk.Caution,
            FlashbackTear + "Vous reviendrez au Carnaval (C01), quel que soit votre point de départ. Interface masquée, sauvegarde aux sanctuaires désactivée.",
            FlashbackTearEn + "You return to the Carnival (C01) whatever your starting point. HUD hidden, shrine saving disabled.",
            checkpoint: "cp_Prod_Flashback_Painting_Checkpoint"),
        new("Prod_Flashback_Photoshop", ExplorerKind.Flashback, "Photoshop", "Photoshop", ExplorerRisk.Caution,
            FlashbackTear + "Vous reviendrez à la Fonderie (F28), quel que soit votre point de départ. Interface masquée, sauvegarde aux sanctuaires désactivée.",
            FlashbackTearEn + "You return to the Foundry (F28) whatever your starting point. HUD hidden, shrine saving disabled.",
            checkpoint: "cp_Prod_Flashback_Photoshop_Checkpoint"),
        new("Prod_Flashback_Photoalbum", ExplorerKind.Flashback, "Album photo (contenu coupé)", "Photoalbum (cut content)", ExplorerRisk.Caution,
            "Contenu jamais atteint dans le jeu normal : il peut être incomplet ou cassé. Sortie vers l'Académie (A07), où une scène post-flashback peut donner un objet.",
            "Never reachable in the normal game: it may be incomplete or broken. Exits to the Academy (A07), where an after-flashback scene may give an item.",
            checkpoint: "cp_Prod_Flashback_Photoalbum_Checkpoint"),
        new("Prod_A_NemesisChase", ExplorerKind.Chase, "Poursuite de Némésis", "Nemesis chase", ExplorerRisk.Caution,
            "Couloir de poursuite mortel. Mourir y utilise le flux de réapparition de la poursuite, le compteur de tentatives du boss peut être modifié. Niveau lourd en mémoire.",
            "Lethal chase corridor. Dying uses the chase respawn flow and the boss attempt counter may be changed. Heavy level (memory).",
            checkpoint: "cp_Prod_A_NemesisChase_Spawn"),
        new("Prod_C90", ExplorerKind.BossRoom, "Salle du Joker", "Joker room", ExplorerRisk.Caution,
            "Arène de boss : le combat peut se lancer ou la salle peut être dans un état inattendu.",
            "Boss arena: the fight may start or the room may be in an unexpected state."),
        new("Prod_C91", ExplorerKind.Room, "Salle d'apprentissage du pogo", "Pogo lesson room", ExplorerRisk.Safe,
            "Salle normale dessinée dans la salle C02 sur la carte.",
            "Regular room drawn inside room C02 on the map."),
        new("Prod_C93", ExplorerKind.Tent, "Tente secrète (coffre)", "Secret tent (chest)", ExplorerRisk.Safe,
            "Tente dynamique du Carnaval : vous entrez par la porte gauche, la sortie dépend de l'état de la tente.",
            "Dynamic Carnival tent: you enter through the left door, the exit depends on the tent state.",
            checkpoint: "cp_Prod_C93_LeftInside"),
        new("Prod_C94", ExplorerKind.BossRoom, "Salle du Joker invisible (bis)", "Invisible Joker room (encore)", ExplorerRisk.Caution,
            "Arène de boss (bis) : le combat peut se lancer ou la salle peut être dans un état inattendu.",
            "Boss arena (encore): the fight may start or the room may be in an unexpected state."),
        new("Prod_C95", ExplorerKind.Tent, "Tente de la jongleuse (ballons)", "Juggler tent (balloons)", ExplorerRisk.Caution,
            "Tente dynamique du Carnaval avec un boss : vous entrez par la porte gauche.",
            "Dynamic Carnival tent with a boss: you enter through the left door.",
            checkpoint: "cp_Prod_C95_LeftInside"),
        new("Prod_C96", ExplorerKind.BossRoom, "Salle de la jongleuse (bis)", "Juggler room (encore)", ExplorerRisk.Caution,
            "Arène de boss (bis) : le combat peut se lancer ou la salle peut être dans un état inattendu.",
            "Boss arena (encore): the fight may start or the room may be in an unexpected state."),
        new("Prod_F03", ExplorerKind.Room, "Extérieur de la Fonderie", "Foundry outside", ExplorerRisk.Safe,
            "Salle normale dessinée dans la salle F01 sur la carte.",
            "Regular room drawn inside room F01 on the map."),
        new("Prod_Flashback_IntroCutscene", ExplorerKind.Cutscene, "Introduction d'une nouvelle partie", "New game intro", ExplorerRisk.Dangerous,
            "Lance la vidéo d'introduction puis vous renvoie au réveil du prologue (P01) : votre position de sauvegarde peut revenir au début du jeu.",
            "Plays the intro video then sends you to the prologue wake-up (P01): your saved position can end up back at the start of the game.",
            checkpoint: "cp_Prod_Flashback_IntroCutscene_Checkpoint"),
        new("Prod_Flashback_Cinematic", ExplorerKind.Cutscene, "Hôte de cinématiques", "Cinematic host", ExplorerRisk.Dangerous,
            "Ce niveau n'est qu'un lecteur vidéo. Seule la cinématique du départ du train est lancée ; elle vous téléporte ensuite à sa destination et peut modifier l'état de l'histoire.",
            "This level is only a video player. Only the train departure cinematic is played; it then teleports you to its destination and may change story state.",
            ExplorerMode.Cinematic, "cp_Prod_Flashback_Cinematic_Checkpoint"),
        new("Prod_Flashback_Credits", ExplorerKind.Cutscene, "Générique de fin", "End credits", ExplorerRisk.Dangerous,
            "Lance le générique de fin : cela peut déclencher la fin du jeu, des succès de fin ou une sortie vers le menu.",
            "Plays the end credits: this can trigger the end of the game, ending achievements or an exit to the menu.",
            checkpoint: "cp_Prod_Flashback_Credits_Checkpoint"),
        new("Prod_Void_Glimpse", ExplorerKind.Void, "Aperçu du Vide (Void Glimpse)", "Void Glimpse", ExplorerRisk.Dangerous,
            "Applique l'effet InVoidGlimpse (pas de pinceau, pas de dash ni de double saut), masque l'interface et ajoute une avancée de quête du Sommet à la sortie. Retour au sanctuaire de J04.",
            "Applies the InVoidGlimpse effect (no brush, no dash or double jump), hides the HUD and adds a Peak quest progress on exit. You return to the J04 shrine.",
            ExplorerMode.VoidGlimpse, "cp_Prod_Void_Glimpse_Start")
    };

    private static readonly Dictionary<string, ExplorerLevelMeta> ById = All.ToDictionary(m => m.Id, StringComparer.Ordinal);

    public static bool TryGet(string id, out ExplorerLevelMeta meta)
    {
        return ById.TryGetValue(id, out meta!);
    }

    public static ExplorerLevelMeta Get(string id)
    {
        return ById.TryGetValue(id, out ExplorerLevelMeta? meta)
            ? meta
            : new ExplorerLevelMeta(id, ExplorerKind.Unknown, id, id, ExplorerRisk.Caution,
                "Niveau inconnu de Map+ : son comportement n'est pas documenté.",
                "Level unknown to Map+: its behavior is not documented.");
    }

    public static int Order(string id)
    {
        for (int i = 0; i < All.Count; i++)
        {
            if (All[i].Id == id)
            {
                return i;
            }
        }
        return int.MaxValue;
    }

    public static bool IsOffMap(bool visibleOnMap, bool combinedWithOtherLevel, bool hasMapLevel)
    {
        return !visibleOnMap || combinedWithOtherLevel || !hasMapLevel;
    }

    public static string? PickCheckpoint(string levelId, IEnumerable<string> ownedTransitionCheckpoints)
    {
        if (ById.TryGetValue(levelId, out ExplorerLevelMeta? meta) && meta.Checkpoint is not null)
        {
            return meta.Checkpoint;
        }

        List<string> owned = ownedTransitionCheckpoints.ToList();
        string? best = owned.FirstOrDefault(c => c.EndsWith("LeftInside", StringComparison.Ordinal))
            ?? owned.FirstOrDefault(c => c.EndsWith("Inside", StringComparison.Ordinal))
            ?? owned.FirstOrDefault(c => c.IndexOf("Exit", StringComparison.Ordinal) < 0)
            ?? owned.FirstOrDefault();
        if (best is not null)
        {
            return best;
        }
        return levelId.IndexOf("Flashback", StringComparison.Ordinal) >= 0 ? $"cp_{levelId}_Checkpoint" : null;
    }
}
