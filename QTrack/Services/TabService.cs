using System.Collections.ObjectModel;
using QTrack.ViewModels;

namespace QTrack.Services
{
    public class TabService : BindableBase
    {
        private ITabViewModels? selectedTab;

        public ITabViewModels? SelectedTab { get => selectedTab; set => SetProperty(ref selectedTab, value); }

        public ObservableCollection<ITabViewModels> Tabs { get; set; } = new ();

        public void AddTab(ITabViewModels tab)
        {
            Tabs.Add(tab);
        }
    }
}