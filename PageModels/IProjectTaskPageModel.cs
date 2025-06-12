using CommunityToolkit.Mvvm.Input;
using EpiApp.Models;

namespace EpiApp.PageModels
{
    public interface IProjectTaskPageModel
    {
        IAsyncRelayCommand<ProjectTask> NavigateToTaskCommand { get; }
        bool IsBusy { get; }
    }
}