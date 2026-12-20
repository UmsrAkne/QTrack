using System.Collections.ObjectModel;
using System.Diagnostics;
using QTrack.Models;

namespace QTrack.ViewModels
{
    // ReSharper disable once ClassNeverInstantiated.Global
    public class IssueDetailViewModel : BindableBase, ITabViewModels
    {
        private Issue? issue;
        private Issue? selectedItem;

        public IssueDetailViewModel()
        {
            SetDummyData();
        }

        public Issue? Issue { get => issue; set => SetProperty(ref issue, value); }

        public ObservableCollection<Issue>? LinkedIssues { get; set; } = new ();

        public Issue? SelectedItem { get => selectedItem; set => SetProperty(ref selectedItem, value); }

        public string Header { get; set; } = "test issue detail";

        [Conditional("DEBUG")]
        private void SetDummyData()
        {
            for (var i = 0; i < 5; i++)
            {
                var testIssue = new Issue
                {
                    Summary = "testTitle" + i,
                    Description = "testDescription" + i,
                };

                LinkedIssues?.Add(testIssue);
            }
        }
    }
}