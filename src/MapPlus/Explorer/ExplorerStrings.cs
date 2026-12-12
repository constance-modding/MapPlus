using System;
using ConstanceKit;

namespace MapPlus.Explorer;

internal static class ExplorerStrings
{
    public const string Title = "explorer.title";
    public const string Subtitle = "explorer.subtitle";
    public const string Hint = "explorer.hint";
    public const string ListFooter = "explorer.listFooter";
    public const string ConfirmGeneral = "explorer.confirm.general";
    public const string ConfirmDangerous = "explorer.confirm.dangerous";
    public const string ConfirmSave = "explorer.confirm.save";
    public const string ConfirmYes = "explorer.confirm.yes";
    public const string ConfirmNo = "explorer.confirm.no";
    public const string ConfirmFooter = "explorer.confirm.footer";
    public const string Unavailable = "explorer.unavailable";
    public const string NoCheckpoint = "explorer.noCheckpoint";

    public static string Kind(ExplorerKind kind) => "explorer.kind." + kind;

    public static string Risk(ExplorerRisk risk) => "explorer.risk." + risk;

    public static string Name(string id) => "explorer.name." + id;

    public static string Note(string id) => "explorer.note." + id;

    public static void Register(LangTable lang)
    {
        lang.Add(Title, "Explorateur", "Explorer");
        lang.Add(Subtitle, "Niveaux absents de la carte. Pour la curiosité : visiter un niveau modifie votre sauvegarde.", "Levels missing from the map. For curiosity only: visiting a level changes your save.");
        lang.Add(Hint, "[L] / [R3] Explorateur", "[L] / [R3] Explorer");
        lang.Add(ListFooter, "Entrée / A : choisir     Échap / B : retour", "Enter / A: select     Esc / B: back");
        lang.Add(ConfirmGeneral, "Visiter ce niveau le marque comme visité dans votre sauvegarde et peut modifier votre pourcentage de complétion.", "Visiting this level marks it as visited in your save and may change your completion percentage.");
        lang.Add(ConfirmDangerous, "DANGEREUX : cela peut bloquer la partie, relancer le prologue ou déclencher la fin du jeu.", "DANGEROUS: this can softlock the game, restart the prologue or trigger the end of the game.");
        lang.Add(ConfirmSave, "Sauvegardez à un sanctuaire avant de continuer.", "Save at a shrine before continuing.");
        lang.Add(ConfirmYes, "Y aller", "Go");
        lang.Add(ConfirmNo, "Annuler", "Cancel");
        lang.Add(ConfirmFooter, "Entrée / A : valider     Échap / B : annuler", "Enter / A: confirm     Esc / B: cancel");
        lang.Add(Unavailable, "Explorateur indisponible pour le moment.", "Explorer is not available right now.");
        lang.Add(NoCheckpoint, "Aucun point de passage trouvé pour ce niveau.", "No checkpoint found for this level.");

        lang.Add(Risk(ExplorerRisk.Safe), "Sûr", "Safe");
        lang.Add(Risk(ExplorerRisk.Caution), "Prudence", "Caution");
        lang.Add(Risk(ExplorerRisk.Dangerous), "Danger", "Dangerous");

        lang.Add(Kind(ExplorerKind.Flashback), "Flashback", "Flashback");
        lang.Add(Kind(ExplorerKind.Cutscene), "Cinématique", "Cutscene");
        lang.Add(Kind(ExplorerKind.Chase), "Poursuite", "Chase");
        lang.Add(Kind(ExplorerKind.Void), "Vide", "Void");
        lang.Add(Kind(ExplorerKind.Tent), "Tente", "Tent");
        lang.Add(Kind(ExplorerKind.BossRoom), "Arène", "Arena");
        lang.Add(Kind(ExplorerKind.Room), "Salle", "Room");
        lang.Add(Kind(ExplorerKind.Unknown), "Niveau inconnu", "Unknown level");

        ExplorerLevelMeta unknown = ExplorerCatalog.Get("unknown");
        lang.Add(Note("unknown"), unknown.NoteFr, unknown.NoteEn);

        foreach (ExplorerLevelMeta meta in ExplorerCatalog.All)
        {
            lang.Add(Name(meta.Id), meta.NameFr, meta.NameEn);
            lang.Add(Note(meta.Id), meta.NoteFr, meta.NoteEn);
        }
    }
}
