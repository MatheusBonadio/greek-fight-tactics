using System.Collections.Generic;

namespace Game.UI
{
    public static class SystemMenus
    {
        public const string Continue = "continue";
        public const string NewGame = "new_game";
        public const string Options = "options";
        public const string Credits = "credits";
        public const string Quit = "quit";
        public const string Resume = "resume";
        public const string Save = "save";
        public const string Compendium = "compendium";
        public const string MainMenu = "main_menu";
        public const string PauseTitleKey = "system.pause_title";

        private const string LabelPrefix = "system.";

        public static string LabelKey(string id) => LabelPrefix + id;

        public static MenuListModel Main(bool hasSave, bool canQuit = true)
        {
            var entries = new List<MenuEntry>
            {
                Entry(Continue, hasSave),
                Entry(NewGame),
                Entry(Options),
                Entry(Credits)
            };

            if (canQuit)
            {
                entries.Add(Entry(Quit));
            }

            return new MenuListModel(entries);
        }

        public static MenuListModel Pause() => new(new[]
        {
            Entry(Resume),
            Entry(Save),
            Entry(Options),
            Entry(Compendium),
            Entry(MainMenu)
        });

        private static MenuEntry Entry(string id, bool enabled = true) => new(id, LabelKey(id), enabled);
    }
}
