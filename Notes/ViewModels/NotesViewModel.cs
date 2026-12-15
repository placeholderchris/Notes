using CommunityToolkit.Mvvm.Input;
using Notes.Models;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace Notes.ViewModels;

internal class NotesViewModel : IQueryAttributable
{
    public ObservableCollection<ViewModels.NoteViewModel> AllNotes { get; }
    public ICommand NewCommand { get; }
    public ICommand SelectNoteCommand { get; }

    public NotesViewModel()
    {
        AllNotes = new ObservableCollection<ViewModels.NoteViewModel>(Models.Note.LoadAll().Select(n => new NoteViewModel(n)));
        NewCommand = new AsyncRelayCommand(NewNoteAsync);
        SelectNoteCommand = new AsyncRelayCommand<ViewModels.NoteViewModel>(SelectNoteAsync);
    }

    private async Task NewNoteAsync()
    {
        await Shell.Current.GoToAsync(nameof(Views.NotePage));
    }

    private async Task SelectNoteAsync(ViewModels.NoteViewModel note)
    {
        if (note != null)
            await Shell.Current.GoToAsync($"{nameof(Views.NotePage)}?load={note.Identifier}");
    }

    void IQueryAttributable.ApplyQueryAttributes(
    IDictionary<string, object> query)
    {
        if (query.TryGetValue("deleted", out object? deletedValue))
        {
            string noteId = deletedValue.ToString();

            var matchedNote = AllNotes.FirstOrDefault(
                n => n.Identifier == noteId);

            if (matchedNote != null)
                AllNotes.Remove(matchedNote);
        }

        if (query.TryGetValue("saved", out object? savedValue))
        {
            string noteId = savedValue.ToString();

            var matchedNote = AllNotes.FirstOrDefault(
                n => n.Identifier == noteId);

            if (matchedNote != null)
            {
                matchedNote.Reload();
                AllNotes.Move(AllNotes.IndexOf(matchedNote), 0);
            }
            else
            {
                AllNotes.Insert(0,
                    new NoteViewModel(Models.Note.Load(noteId)));
            }
        }
    }


}