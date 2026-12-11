using Constance;

namespace MapPlus.Teleport;

internal sealed class MapScreen
{
    private MapScreen(CConUiPanel_Journal journal, CConUiJournalPage_Map page)
    {
        Journal = journal;
        Page = page;
    }

    public CConUiPanel_Journal Journal { get; }

    public CConUiJournalPage_Map Page { get; }

    public CConUiJournalPage_MapMicro Micro => Page.micro;

    public CConUiMapRoot MapRoot => Page.MapRoot;

    public static MapScreen? TryGet(IConSceneRegistry registry)
    {
        if (registry.UiPanelManager.GetTopPanel(onlyInteractable: true) is not CConUiPanel_Journal journal)
        {
            return null;
        }
        if (journal._openedPage != IConUiPanel_Journal.PageType.Map)
        {
            return null;
        }
        CConUiJournalPage_Map page = journal.GetPage<CConUiJournalPage_Map>(IConUiPanel_Journal.PageType.Map);
        if (!page || !page.OnMicro || page.RunningZoomAnimation)
        {
            return null;
        }
        return new MapScreen(journal, page);
    }
}
